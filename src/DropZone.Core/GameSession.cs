using DropZone.Core.Audio;

namespace DropZone.Core;

/// <summary>
/// One visit to the page (feature 004, research.md R1): which screen is shown, the game, and the sound that
/// follows from what happens. Pure: the page supplies input and time and plays the returned commands.
/// </summary>
public sealed class GameSession
{
    public static readonly TimeSpan SplashDuration = TimeSpan.FromSeconds(3);
    public static readonly TimeSpan TitleFadeDuration = TimeSpan.FromSeconds(1);

    private static readonly TimeSpan IntroDuration = SplashDuration + TitleFadeDuration;

    private readonly SoundDirector _sound = new();
    private bool _wasGameOver;

    /// <summary>The help panel paused a running game, so closing it must resume.</summary>
    private bool _pausedByHelp;

    /// <summary>Time spent on the splash and title fade, at most <see cref="IntroDuration"/>.</summary>
    private TimeSpan _intro;

    public GameSession(FallingBlockGame? game = null) => Game = game ?? new FallingBlockGame();

    public Screen Screen { get; private set; } = Screen.Splash;

    /// <summary>The title screen is fully shown, so <see cref="Start"/> counts.</summary>
    public bool TitleReady => _intro >= IntroDuration;

    public FallingBlockGame Game { get; }

    public bool Muted => _sound.Muted;

    /// <summary>The home screen help panel is shown (feature 008, research.md R4).</summary>
    public bool HelpOpen { get; private set; }

    /// <summary>Contract C51–C52: shows the panel, pausing a running game. Not on the splash.</summary>
    public IReadOnlyList<AudioCommand> OpenHelp()
    {
        if (HelpOpen || Screen == Screen.Splash)
        {
            return [];
        }

        var commands = TogglePauseIf(Screen == Screen.Game && Game.Status == GameStatus.Running);
        _pausedByHelp = Screen == Screen.Game && Game.IsPaused && commands.Count > 0;
        HelpOpen = true;
        return commands;
    }

    /// <summary>Contract C51–C52: hides the panel, resuming only a game the panel paused.</summary>
    public IReadOnlyList<AudioCommand> CloseHelp()
    {
        if (!HelpOpen)
        {
            return [];
        }

        HelpOpen = false;
        var commands = TogglePauseIf(_pausedByHelp);
        _pausedByHelp = false;
        return commands;
    }

    private IReadOnlyList<AudioCommand> TogglePauseIf(bool condition) => condition ? TogglePause() : [];

    /// <summary>Contract C25: moves the splash and title fade forward.</summary>
    /// <returns><c>true</c> if <see cref="Screen"/> or <see cref="TitleReady"/> changed.</returns>
    public bool AdvanceIntro(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "Elapsed time cannot be negative.");
        }

        if (Screen == Screen.Game || TitleReady)
        {
            return false;
        }

        var screen = Screen;
        var left = IntroDuration - _intro;
        _intro += elapsed < left ? elapsed : left;

        if (_intro >= SplashDuration)
        {
            Screen = Screen.Title;
        }

        return Screen != screen || TitleReady;
    }

    /// <summary>Contract C26: from a ready title, begins a new game and its music.</summary>
    public IReadOnlyList<AudioCommand> Start()
    {
        if (HelpOpen || Screen != Screen.Title || !TitleReady)
        {
            return [];
        }

        Screen = Screen.Game;
        NewGame();
        return _sound.OnGameStart();
    }

    /// <summary>Contract C28: moves the game forward and reports the sound that follows.</summary>
    public SessionUpdate Advance(TimeSpan elapsed)
    {
        if (Screen != Screen.Game || !Game.Advance(elapsed))
        {
            return new SessionUpdate(false, []);
        }

        var commands = new List<AudioCommand>(_sound.OnLocks(Game.TakeLockEvents()));

        if (Game.IsGameOver && !_wasGameOver)
        {
            commands.AddRange(_sound.OnGameOver());
        }

        _wasGameOver = Game.IsGameOver;
        return new SessionUpdate(true, commands);
    }

    public IReadOnlyList<AudioCommand> Restart()
    {
        if (HelpOpen || Screen != Screen.Game)
        {
            return [];
        }

        NewGame();
        return _sound.OnRestart();
    }

    /// <summary>Contract C27: pauses a running game or resumes a paused one; nothing at game over.</summary>
    public IReadOnlyList<AudioCommand> TogglePause()
    {
        if (HelpOpen || Screen != Screen.Game)
        {
            return [];
        }

        if (Game.Pause())
        {
            return _sound.OnPause();
        }

        return Game.Resume() ? _sound.OnResume() : [];
    }

    public IReadOnlyList<AudioCommand> ToggleMute() => _sound.ToggleMute();

    /// <summary>
    /// Contract C33: the touch controller's START. Pauses or resumes, and begins a new game when this one is
    /// over; nothing outside the game screen.
    /// </summary>
    public IReadOnlyList<AudioCommand> PressStart() => Game.IsGameOver ? Restart() : TogglePause();

    /// <summary>The commands that bring a freshly loaded audio player up to date.</summary>
    public IReadOnlyList<AudioCommand> ReplaySound() => _sound.Replay();

    private void NewGame()
    {
        Game.Restart(); // also drops lock events not yet played
        _wasGameOver = false;
    }
}

/// <summary>What <see cref="GameSession.Advance"/> did.</summary>
/// <param name="Changed">Something visible changed.</param>
/// <param name="Commands">What the audio player should do now.</param>
public readonly record struct SessionUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands);
