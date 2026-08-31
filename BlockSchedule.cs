namespace BlockWatch;

/// <summary>Which half of the block cycle the clock is currently in.</summary>
public enum BlockPhase
{
    /// <summary>x:00-x:04, x:15-x:19, x:30-x:34, x:45-x:49 - blocks can be selected.</summary>
    SelectionWindow,

    /// <summary>x:04-x:15, x:19-x:30, x:34-x:45, x:49-x:00 - waiting for the next window.</summary>
    BetweenBlocks,
}

/// <summary>A snapshot of the schedule at one instant.</summary>
/// <param name="Phase">Which half of the cycle we are in.</param>
/// <param name="Remaining">Time left in the current phase, counting down to zero.</param>
public readonly record struct BlockStatus(BlockPhase Phase, TimeSpan Remaining);

/// <summary>
/// The fixed 15-minute block cycle, expressed relative to the top of each hour. Every
/// cycle opens a 4-minute selection window, alerts one minute in, then sits idle for the
/// remaining 11 minutes. Pure time math with no clock of its own so it can be unit tested
/// and so the UI can drive it from a single timer tick.
/// </summary>
public static class BlockSchedule
{
    /// <summary>Cycle length: windows repeat at x:00, x:15, x:30 and x:45.</summary>
    public static readonly TimeSpan Cycle = TimeSpan.FromMinutes(15);

    /// <summary>How long a selection window stays open once the cycle turns over.</summary>
    public static readonly TimeSpan WindowLength = TimeSpan.FromMinutes(4);


    /// <summary>The x:00 / x:15 / x:30 / x:45 boundary at or before <paramref name="now"/>.</summary>
    public static DateTime CycleStart(DateTime now)
    {
        DateTime hour = now.Date.AddHours(now.Hour);
        long cycles = (now - hour).Ticks / Cycle.Ticks;
        return hour.AddTicks(cycles * Cycle.Ticks);
    }

    /// <summary>The instant the current selection window closes (x:04, x:19, x:34, x:49).</summary>
    public static DateTime WindowEnd(DateTime now) => CycleStart(now) + WindowLength;

    /// <summary>The instant the next selection window opens.</summary>
    public static DateTime NextWindowStart(DateTime now) => CycleStart(now) + Cycle;

    /// <summary>
    /// The alert instant belonging to the cycle <paramref name="now"/> falls in, whether
    /// or not it has passed yet. Used as the identity of an alert so each one fires
    /// exactly once. This is the moment the window opens - x:00, x:15, x:30, x:45. It
    /// used to sit a minute later, on the theory that selections need a moment to appear;
    /// in practice that just meant being a minute late to a window only four minutes long.
    /// </summary>
    public static DateTime AlertTimeFor(DateTime now) => CycleStart(now);

    /// <summary>Phase and countdown at <paramref name="now"/>.</summary>
    public static BlockStatus StatusAt(DateTime now)
    {
        DateTime windowEnd = WindowEnd(now);
        return now < windowEnd
            ? new BlockStatus(BlockPhase.SelectionWindow, windowEnd - now)
            : new BlockStatus(BlockPhase.BetweenBlocks, NextWindowStart(now) - now);
    }
}
