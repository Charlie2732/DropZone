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

    /// <summary>How long after game over a tap cannot yet start a new game (feature 009).</summary>
    public static readonly TimeSpan RestartLock = TimeSpan.FromSeconds(1);

    private static readonly TimeSpan IntroDuration = SplashDuration + TitleFadeDuration;

    private readonly SoundDirector _sound = new();
    private bool _wasGameOver;

    /// <summary>Time since the game ended, at most <see cref="RestartLock"/>.</summary>
    private TimeSpan _sinceOver;

    /// <summary>The help panel paused a running game, so closing it must resume.</summary>
    private bool _pausedByHelp;

    /// <summary>The gesture panel paused a running game, so closing it must resume.</summary>
    private bool _pausedByGuide;

    /// <summary>Time spent on the splash and title fade, at most <see cref="IntroDuration"/>.</summary>
    private TimeSpan _intro;

    public GameSession(FallingBlockGame? game = null) => Game = game ?? new FallingBlockGame();

    public Screen Screen { get; private set; } = Screen.Splash;

    /// <summary>The title screen is fully shown, so <see cref="Start"/> counts.</summary>
    public bool TitleReady => _intro >= IntroDuration;

    public FallingBlockGame Game { get; }

    public bool Muted => _sound.Muted;

    /// <summary>Contract C61: the game has been over long enough for a tap to start a new one.</summary>
    public bool CanTapRestart => Screen == Screen.Game && Game.IsGameOver && _sinceOver >= RestartLock;

    /// <summary>The home screen help panel is shown (feature 008, research.md R4).</summary>
    public bool HelpOpen { get; private set; }

    /// <summary>Contract C51–C52: shows the panel, pausing a running game. Not on the splash.</summary>
    public IReadOnlyList<AudioCommand> OpenHelp()
    {
        if (HelpOpen || GuideOpen || Screen == Screen.Splash)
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

    /// <summary>The panel explaining the gestures is shown (feature 009, research.md R7).</summary>
    public bool GuideOpen { get; private set; }

    /// <summary>Contract C64: shows the gesture panel over the game, pausing it if it runs.</summary>
    public IReadOnlyList<AudioCommand> OpenGuide()
    {
        if (GuideOpen || HelpOpen || Screen != Screen.Game)
        {
            return [];
        }

        var commands = TogglePauseIf(Game.Status == GameStatus.Running);
        _pausedByGuide = commands.Count > 0;
        GuideOpen = true;
        return commands;
    }

    /// <summary>Contract C64: hides the panel, resuming only a game the panel paused.</summary>
    public IReadOnlyList<AudioCommand> CloseGuide()
    {
        if (!GuideOpen)
        {
            return [];
        }

        GuideOpen = false;
        var commands = TogglePauseIf(_pausedByGuide);
        _pausedByGuide = false;
        return commands;
    }

    /// <summary>A panel covers the screen, so nothing behind it acts.</summary>
    public bool PanelOpen => HelpOpen || GuideOpen;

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
        if (PanelOpen || Screen != Screen.Title || !TitleReady)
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
        if (Screen != Screen.Game)
        {
            return new SessionUpdate(false, []);
        }

        var wasOver = Game.IsGameOver;
        var changed = Game.Advance(elapsed); // refuses negative time before it is counted below
        if (wasOver)
        {
            var left = RestartLock - _sinceOver;
            _sinceOver += elapsed < left ? elapsed : left;
        }

        if (!changed)
        {
            return new SessionUpdate(false, []);
        }

        var commands = new List<AudioCommand>(_sound.OnLocks(Game.TakeLockEvents()));

        if (Game.IsGameOver && !_wasGameOver)
        {
            commands.AddRange(_sound.OnGameOver());
        }

        commands.AddRange(_sound.OnLevel(Game.Level)); // nothing once the music has stopped

        _wasGameOver = Game.IsGameOver;
        return new SessionUpdate(true, commands);
    }

    public IReadOnlyList<AudioCommand> Restart()
    {
        if (PanelOpen || Screen != Screen.Game)
        {
            return [];
        }

        NewGame();
        return _sound.OnRestart();
    }

    /// <summary>Contract C27: pauses a running game or resumes a paused one; nothing at game over.</summary>
    public IReadOnlyList<AudioCommand> TogglePause()
    {
        if (PanelOpen || Screen != Screen.Game)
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

    /// <summary>The commands that bring a freshly loaded audio player up to date.</summary>
    public IReadOnlyList<AudioCommand> ReplaySound() => _sound.Replay();

    private void NewGame()
    {
        Game.Restart(); // also drops lock events not yet played
        _wasGameOver = false;
        _sinceOver = TimeSpan.Zero;
    }
}

/// <summary>What <see cref="GameSession.Advance"/> did.</summary>
/// <param name="Changed">Something visible changed.</param>
/// <param name="Commands">What the audio player should do now.</param>
public readonly record struct SessionUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands);
