using System.Media;
using System.Runtime.InteropServices;

namespace BlockWatch;

public partial class MainForm : Form
{
    // An open window fills the whole form with green rather than just tinting the text.
    // The app lives in the corner of a side monitor, and peripheral vision picks up a
    // large block of colour far more reliably than it picks up coloured glyphs. The green
    // is bright rather than deep for the same reason - peripheral vision keys off
    // luminance, and a vivid fill also lands black text at ~7:1 contrast, better than
    // either text colour managed against the darker green.
    private static readonly Color OpenBack = Color.FromArgb(0, 176, 80);
    private static readonly Color OpenText = Color.Black;

    private static readonly Color WaitingBack = SystemColors.Control;
    private static readonly Color WaitingText = Color.FromArgb(40, 40, 40);
    private static readonly Color IdleText = Color.Gray;

    /// <summary>The three visual states the window can be painted in.</summary>
    private enum Look { Stopped, Waiting, Open }

    /// <summary>
    /// The look currently painted. Render runs several times a second; repainting the
    /// form's colours on every tick is wasted work and a flicker risk, so the colour
    /// changes are applied only when the phase actually turns over.
    /// </summary>
    private Look? _look;

    // Swapped into the titlebar and taskbar button as the phase changes, so the schedule
    // is readable at a glance even when the window is minimized behind something else.
    private readonly Icon? _iconOpen;
    private readonly Icon? _iconWaiting;
    private readonly Icon? _iconStopped;

    private readonly SoundPlayer? _chime = LoadChime();

    private readonly AppSettings _settings = AppSettings.Load();

    /// <summary>
    /// Set while the checkboxes are being populated from the saved settings, so restoring
    /// a value does not immediately write it straight back out again.
    /// </summary>
    private bool _loadingSettings;

    /// <summary>
    /// The alert instant most recently sounded, so each x:01 / x:16 / x:31 / x:46 fires
    /// exactly once no matter how many times the timer ticks inside that cycle.
    /// </summary>
    private DateTime? _lastAlert;

    private bool _running;

    public MainForm()
    {
        InitializeComponent();

        // The three state icons, embedded as resources (the green one is also the
        // csproj's <ApplicationIcon>, so Explorer and the taskbar agree on the app's
        // identity). ApplicationIcon alone only covers the executable - without loading
        // one here the form keeps WinForms' own default glyph.
        _iconOpen = LoadIcon("BlockWatch.ico");
        _iconWaiting = LoadIcon("BlockWatch-waiting.ico");
        _iconStopped = LoadIcon("BlockWatch-stopped.ico");

        _loadingSettings = true;
        chkChime.Checked = _settings.ChimeEnabled;
        chkFlash.Checked = _settings.FlashTaskbarEnabled;
        _loadingSettings = false;

        Render(running: false, status: default);
    }

    private void BtnStartStop_Click(object? sender, EventArgs e)
    {
        if (_running)
        {
            Stop();
        }
        else
        {
            Start();
        }
    }

    private void Start()
    {
        DateTime now = DateTime.Now;

        // Mark this cycle's alert spent. Pressing Start should never fire an alert at you
        // - the phase label and countdown already say whether selection is open, and you
        // are looking right at them. Alerts exist for the time you are not. (The alert
        // instant is now the window opening, which is always at or before now, so this
        // always suppresses exactly the cycle in progress and no more.)
        _lastAlert = BlockSchedule.AlertTimeFor(now);

        _running = true;
        tickTimer.Start();
        Tick(now);
    }

    private void Stop()
    {
        _running = false;
        tickTimer.Stop();
        _lastAlert = null;
        Render(running: false, status: default);
    }

    private void AlertOption_CheckedChanged(object? sender, EventArgs e)
    {
        if (_loadingSettings)
        {
            return;
        }

        _settings.ChimeEnabled = chkChime.Checked;
        _settings.FlashTaskbarEnabled = chkFlash.Checked;
        _settings.Save();
    }

    private void TickTimer_Tick(object? sender, EventArgs e) => Tick(DateTime.Now);

    private void Tick(DateTime now)
    {
        BlockStatus status = BlockSchedule.StatusAt(now);

        // Fire anywhere between the alert instant and the close of that window, not just
        // during the x:01 minute itself - so a tick lost to a busy machine or a resume
        // from sleep still gets the reminder out while the window is genuinely open.
        DateTime alert = BlockSchedule.AlertTimeFor(now);
        if (status.Phase == BlockPhase.SelectionWindow && now >= alert && _lastAlert != alert)
        {
            _lastAlert = alert;
            RaiseAlert();
        }

        Render(running: true, status);
    }

    private void Render(bool running, BlockStatus status)
    {
        if (!running)
        {
            ApplyLook(Look.Stopped);
            lblPhase.Text = "Stopped";
            lblCountdown.Text = "--:--";
            btnStartStop.Text = "Start";
            Text = "BlockWatch";
            return;
        }

        bool open = status.Phase == BlockPhase.SelectionWindow;
        string clock = FormatCountdown(status.Remaining);

        ApplyLook(open ? Look.Open : Look.Waiting);
        lblPhase.Text = open ? "Selection Ends in..." : "Selection Opens in...";
        lblCountdown.Text = clock;
        btnStartStop.Text = "Stop";

        // Mirrored into the title so the countdown is still readable from the taskbar
        // when the window is minimized behind whatever you are actually working in.
        Text = $"BlockWatch - {clock}";
    }

    private void ApplyLook(Look look)
    {
        if (_look == look)
        {
            return;
        }

        _look = look;

        Color back = look == Look.Open ? OpenBack : WaitingBack;
        Color text = look switch
        {
            Look.Open => OpenText,
            Look.Waiting => WaitingText,
            _ => IdleText,
        };

        // The labels have no BackColor of their own, so they inherit the panel's - which
        // is what lets a single assignment repaint the whole face of the window. The
        // button keeps its system chrome deliberately: it should stay legible as a
        // control rather than dissolve into the green.
        Icon? icon = look switch
        {
            Look.Open => _iconOpen,
            Look.Waiting => _iconWaiting,
            _ => _iconStopped,
        };
        if (icon != null)
        {
            Icon = icon;
        }

        BackColor = back;
        layout.BackColor = back;
        lblPhase.ForeColor = text;
        lblCountdown.ForeColor = text;
        lblChime.ForeColor = text;
        lblFlash.ForeColor = text;
    }

    /// <summary>
    /// Load one of the embedded state icons by file name, or null if it is missing - a
    /// missing icon leaves the previous one in place rather than taking the app down.
    /// </summary>
    private static Icon? LoadIcon(string fileName)
    {
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        string? name = Array.Find(
            assembly.GetManifestResourceNames(),
            n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
        if (name == null)
        {
            return null;
        }

        using Stream? stream = assembly.GetManifestResourceStream(name);
        return stream == null ? null : new Icon(stream);
    }

    /// <summary>
    /// m:ss, rounded up so the clock reads its full starting value on the boundary tick
    /// and only shows 0:00 as the phase actually ends.
    /// </summary>
    private static string FormatCountdown(TimeSpan remaining)
    {
        int seconds = Math.Max(0, (int)Math.Ceiling(remaining.TotalSeconds));
        return $"{seconds / 60}:{seconds % 60:00}";
    }

    /// <summary>
    /// Raise the reminder. The window turning green is the alert that always happens and
    /// on its own is usually enough; these two are the opt-in backups for when it is not -
    /// the chime for when the monitor is out of view, the flash for when the window is
    /// minimized or behind something.
    /// </summary>
    private void RaiseAlert()
    {
        if (chkFlash.Checked)
        {
            FlashTaskbar();
        }

        if (chkChime.Checked)
        {
            PlayChime();
        }
    }

    /// <summary>
    /// Play the built-in chime. Deliberately NOT a Windows system sound: SystemSounds
    /// plays whatever the user's sound scheme maps the event to, which on a default
    /// install is a soft 2.4-second ambient cue and on a machine with sounds switched off
    /// is silence. The embedded WAV sounds the same on every machine and is audible over
    /// headphones. SoundPlayer.Play returns immediately and plays on its own thread, so
    /// this never blocks the countdown.
    /// </summary>
    private void PlayChime()
    {
        if (_chime != null)
        {
            _chime.Play();
        }
        else
        {
            // Only if the embedded resource somehow went missing - better a quiet sound
            // than no alert at all.
            SystemSounds.Exclamation.Play();
        }
    }

    /// <summary>
    /// Load the chime once at startup and keep it. The MemoryStream has to stay alive for
    /// the life of the player, which holding the SoundPlayer in a field takes care of.
    /// </summary>
    private static SoundPlayer? LoadChime()
    {
        try
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            string? name = Array.Find(
                assembly.GetManifestResourceNames(),
                n => n.EndsWith("chime.wav", StringComparison.OrdinalIgnoreCase));
            if (name == null)
            {
                return null;
            }

            using Stream? stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
            {
                return null;
            }

            var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            buffer.Position = 0;

            var player = new SoundPlayer(buffer);
            player.Load();
            return player;
        }
        catch
        {
            return null;   // fall back to the system sound rather than failing to start
        }
    }

    private void FlashTaskbar()
    {
        var info = new FLASHWINFO
        {
            cbSize = (uint)Marshal.SizeOf<FLASHWINFO>(),
            hwnd = Handle,
            dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG,
            uCount = uint.MaxValue,
            dwTimeout = 0,
        };
        FlashWindowEx(ref info);
    }

    private const uint FLASHW_ALL = 0x00000003;
    private const uint FLASHW_TIMERNOFG = 0x0000000C;

    [StructLayout(LayoutKind.Sequential)]
    private struct FLASHWINFO
    {
        public uint cbSize;
        public IntPtr hwnd;
        public uint dwFlags;
        public uint uCount;
        public uint dwTimeout;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);
}
