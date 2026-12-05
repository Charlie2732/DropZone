using DropZone.Core.Audio;
using Microsoft.JSInterop;

namespace DropZone.Web.Audio;

/// <summary>
/// Thin wrapper over <c>wwwroot/js/audio.js</c> (contracts/audio-interop.md). It holds no rules:
/// <see cref="SoundDirector"/> decides what to play. Audio errors never reach the player (FR-021).
/// </summary>
public sealed class AudioPlayer(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? _module;

    /// <summary>True once the module loaded and Web Audio is available.</summary>
    public bool IsAvailable { get; private set; }

    public async Task<bool> InitAsync()
    {
        try
        {
            _module ??= await js.InvokeAsync<IJSObjectReference>("import", "./js/audio.js");
            IsAvailable = await _module.InvokeAsync<bool>("init");
        }
        catch (Exception e) when (IsAudioFailure(e))
        {
            IsAvailable = false;
        }

        return IsAvailable;
    }

    /// <summary>
    /// Renders the song with this track number in chunks and streams them to the player (research.md R8). Rendering yields
    /// between chunks, so the game keeps running; small chunks keep each pause in the game loop short.
    /// The first <paramref name="headSeconds"/> can play as soon as they arrive, while the rest is still
    /// being rendered; the seamless loop takes over where they end (contracts/audio-interop.md). A
    /// <paramref name="pause"/> between chunks leaves the game more time (feature 010).
    /// </summary>
    public async Task LoadMusicAsync(
        int track, Song song, int chunkSamples = Synthesizer.SampleRate / 4, int headSeconds = 6, TimeSpan pause = default)
    {
        if (!IsAvailable)
        {
            return;
        }

        var total = song.LengthSteps * Synthesizer.SamplesPerStep(song);
        var head = Math.Min(total, headSeconds * Synthesizer.SampleRate);
        await foreach (var chunk in Synthesizer.RenderSongChunks(song, chunkSamples))
        {
            await CallAsync("appendMusic", track, PcmBuffer.ToPcm16(chunk), Synthesizer.SampleRate, total, head);
            if (!IsAvailable)
            {
                return;
            }

            if (pause > TimeSpan.Zero)
            {
                await Task.Delay(pause);
            }
        }
    }

    /// <summary>Renders every <see cref="SoundEffect"/> and hands it to the player (research.md R5).</summary>
    public async Task LoadEffectsAsync()
    {
        foreach (var effect in Enum.GetValues<SoundEffect>())
        {
            if (!IsAvailable)
            {
                return;
            }

            var buffer = Synthesizer.RenderEffect(effect);
            await CallAsync("loadEffect", effect.ToString(), buffer.ToPcm16(), buffer.SampleRate);
        }
    }

    public async Task SendAsync(IEnumerable<AudioCommand> commands)
    {
        foreach (var command in commands)
        {
            await SendAsync(command);
        }
    }

    public Task SendAsync(AudioCommand command) => command switch
    {
        AudioCommand.StartMusic start => CallAsync("startMusic", start.Track),
        AudioCommand.StopMusic => CallAsync("stopMusic"),
        AudioCommand.PauseAudio => CallAsync("pauseAudio"),
        AudioCommand.ResumeAudio => CallAsync("resumeAudio"),
        AudioCommand.PlayEffect play => CallAsync("playEffect", play.Effect.ToString()),
        AudioCommand.SetMuted mute => CallAsync("setMuted", mute.Muted),
        _ => throw new ArgumentOutOfRangeException(nameof(command), command, null),
    };

    private async Task CallAsync(string identifier, params object?[] args)
    {
        if (!IsAvailable || _module is null)
        {
            return;
        }

        try
        {
            await _module.InvokeVoidAsync(identifier, args);
        }
        catch (Exception e) when (IsAudioFailure(e))
        {
            // Silent by design (FR-021): a sound that fails to play must not break the game.
        }
    }

    private static bool IsAudioFailure(Exception e) =>
        e is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException;

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The page is already gone.
            }
        }
    }
}
