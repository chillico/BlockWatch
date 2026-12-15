using System.Globalization;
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

    /// <summary>
    /// The block being counted down to in Leave mode. Fixed when the countdown starts
    /// rather than worked out on each tick: "the next 2:30 PM" would jump to tomorrow the
    /// moment the block began, and the countdown would never end.
    /// </summary>
    private LeaveSchedule? _leave;

    /// <summary>Whether the alert for <see cref="_leave"/> has been used up.</summary>
    private bool _leaveAlerted;

    // Leave mode can be hours out, and h:mm:ss does not fit at the size m:ss is drawn.
    private readonly Font _selectionClockFont;
    private readonly Font _leaveClockFont = new("Consolas", 38F, FontStyle.Bold);

    private bool _running;

    private bool LeaveMode => _settings.Mode == AppMode.Leave;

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

        _selectionClockFont = lblCountdown.Font;

        _loadingSettings = true;
        rdoLeave.Checked = LeaveMode;
        rdoSelection.Checked = !LeaveMode;
        TimeOnly start = _settings.BlockStart;
        cboHour.SelectedIndex = (start.Hour + 11) % 12;
        cboMinute.SelectedIndex = start.Minute / 15;
        cboAmPm.SelectedIndex = start.Hour / 12;
        numLead.Value = Math.Clamp(_settings.LeadMinutes, numLead.Minimum, numLead.Maximum);
        _loadingSettings = false;

        ApplyMode();
    }

    /// <summary>The block start time showing in the three dropdowns.</summary>
    private TimeOnly EnteredBlockStart => new(
        (cboHour.SelectedIndex + 1) % 12 + cboAmPm.SelectedIndex * 12,
        cboMinute.SelectedIndex * 15);

    private TimeSpan EnteredLeadTime => TimeSpan.FromMinutes((double)numLead.Value);

    // Both radio buttons change together, so listening to one of them is enough.
    private void Mode_CheckedChanged(object? sender, EventArgs e)
    {
        if (_loadingSettings)
        {
            return;
        }

        _settings.Mode = rdoLeave.Checked ? AppMode.Leave : AppMode.Selection;
        _settings.Save();
        ApplyMode();
    }

    /// <summary>
    /// Lay the window out for the current mode. Always lands stopped: the two modes count
    /// down to unrelated things, so a running countdown has nothing to carry across.
    /// </summary>
    private void ApplyMode()
    {
        bool leave = LeaveMode;

        layout.SuspendLayout();
        rdoSelection.ForeColor = leave ? Color.Black : Color.White;
        rdoLeave.ForeColor = leave ? Color.White : Color.Black;
        lblDetail.Visible = leave;
        pnlLeave.Visible = leave;
        lblCountdown.Font = leave ? _leaveClockFont : _selectionClockFont;
        lblChime.Text = leave ? "Chime when it's time to leave" : "Chime when selection window opens";

        _loadingSettings = true;
        chkChime.Checked = leave ? _settings.LeaveChimeEnabled : _settings.ChimeEnabled;
        chkFlash.Checked = leave ? _settings.LeaveFlashTaskbarEnabled : _settings.FlashTaskbarEnabled;
        _loadingSettings = false;

        _look = null;   // the same look is coloured slightly differently in each mode
        Stop();
        layout.ResumeLayout();
    }

    private void BtnStartStop_Click(object? sender, EventArgs e)
    {
        if (_running)
        {
            Stop();
        }
        else
        {
            Start(DateTime.Now);
        }
    }

    private void Start(DateTime now)
    {
        if (LeaveMode)
        {
            StartLeave(now);
            return;
        }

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

    private void StartLeave(DateTime now)
    {
        _leave = LeaveSchedule.Next(now, EnteredBlockStart, EnteredLeadTime);

        // As above: if it is already time to leave, the green window says so to someone
        // who is looking right at it.
        _leaveAlerted = now >= _leave.LeaveAt;

        _running = true;
        tickTimer.Start();
        Tick(now);
    }

    private void Stop()
    {
        _running = false;
        tickTimer.Stop();
        _lastAlert = null;
        _leave = null;
        RenderStopped();
    }

    private void AlertOption_CheckedChanged(object? sender, EventArgs e)
    {
        if (_loadingSettings)
        {
            return;
        }

        if (LeaveMode)
        {
            _settings.LeaveChimeEnabled = chkChime.Checked;
            _settings.LeaveFlashTaskbarEnabled = chkFlash.Checked;
        }
        else
        {
            _settings.ChimeEnabled = chkChime.Checked;
            _settings.FlashTaskbarEnabled = chkFlash.Checked;
        }

        _settings.Save();
    }

    private void LeaveOption_Changed(object? sender, EventArgs e)
    {
        if (_loadingSettings)
        {
            return;
        }

        _settings.BlockStart = EnteredBlockStart;
        _settings.LeadMinutes = (int)numLead.Value;
        _settings.Save();

        // A change made mid-countdown takes effect straight away, exactly as if Start had
        // been pressed with the new values - including not sounding the alert, so stepping
        // through the dropdowns past a time that is already due stays quiet.
        if (_running)
        {
            StartLeave(DateTime.Now);
        }
        else
        {
            RenderStopped();
        }
    }

    private void TickTimer_Tick(object? sender, EventArgs e) => Tick(DateTime.Now);

    private void Tick(DateTime now)
    {
        if (_leave != null)
        {
            TickLeave(_leave, now);
            return;
        }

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

        bool open = status.Phase == BlockPhase.SelectionWindow;
        RenderRunning(open, open ? "Selection Ends in..." : "Selection Opens in...", status.Remaining);
    }

    private void TickLeave(LeaveSchedule leave, DateTime now)
    {
        LeaveStatus status = leave.StatusAt(now);
        if (status.Phase == LeavePhase.BlockStarted)
        {
            Stop();
            return;
        }

        bool go = status.Phase == LeavePhase.TimeToLeave;
        if (go && !_leaveAlerted)
        {
            _leaveAlerted = true;
            RaiseAlert();
        }

        // Compared against today on every tick, so "tomorrow" drops off at midnight.
        lblDetail.Text = go
            ? $"until your {FormatTime(leave.BlockStart)} block starts"
            : DescribeBlock(leave, tomorrow: leave.BlockStart.Date > now.Date);
        RenderRunning(go, go ? "Time to leave!" : "Leave in...", status.Remaining);
    }

    private static string DescribeBlock(LeaveSchedule leave, bool tomorrow) =>
        $"{(tomorrow ? "Tomorrow" : "Block")} at {FormatTime(leave.BlockStart)}  \u00b7  leave by {FormatTime(leave.LeaveAt)}";

    /// <summary>h:mm AM/PM whatever the system locale, to match the dropdowns.</summary>
    private static string FormatTime(DateTime time) => time.ToString("h:mm tt", CultureInfo.InvariantCulture);

    private void RenderStopped()
    {
        ApplyLook(Look.Stopped);
        lblPhase.Text = "Stopped";
        lblCountdown.Text = "--:--";
        btnStartStop.Text = "Start";
        Text = "BlockWatch";

        // Nothing ticks while stopped, so this does not say which day: that is settled
        // when Start is pressed, and a "tomorrow" worked out now could go stale.
        lblDetail.Text = DescribeBlock(
            LeaveSchedule.Next(DateTime.Now, EnteredBlockStart, EnteredLeadTime), tomorrow: false);
    }

    private void RenderRunning(bool open, string phase, TimeSpan remaining)
    {
        string clock = FormatCountdown(remaining);

        ApplyLook(open ? Look.Open : Look.Waiting);
        lblPhase.Text = phase;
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
        lblDetail.ForeColor = text;

        // In Leave mode the stopped window is where the block gets entered, so its form
        // fields stay at full strength instead of greying out with the clock.
        Color optionText = LeaveMode && look == Look.Stopped ? WaitingText : text;
        lblBlockStart.ForeColor = optionText;
        lblColon.ForeColor = optionText;
        lblLead.ForeColor = optionText;
        lblChime.ForeColor = optionText;
        lblFlash.ForeColor = optionText;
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
    /// m:ss, or h:mm:ss from an hour up. Rounded up so the clock reads its full starting
    /// value on the boundary tick and only shows 0:00 as the phase actually ends.
    /// </summary>
    private static string FormatCountdown(TimeSpan remaining)
    {
        int seconds = Math.Max(0, (int)Math.Ceiling(remaining.TotalSeconds));
        return seconds >= 3600
            ? $"{seconds / 3600}:{seconds / 60 % 60:00}:{seconds % 60:00}"
            : $"{seconds / 60}:{seconds % 60:00}";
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
