namespace BlockWatch;

/// <summary>Where the clock is relative to one scheduled block.</summary>
public enum LeavePhase
{
    /// <summary>Not yet time to go - counting down to the leave time.</summary>
    Waiting,

    /// <summary>Time to go - counting down to the start of the block itself.</summary>
    TimeToLeave,

    /// <summary>The block has started, so there is nothing left to count down to.</summary>
    BlockStarted,
}

/// <summary>A snapshot of the trip to one block at one instant.</summary>
/// <param name="Phase">Where we are relative to the block.</param>
/// <param name="Remaining">Time left in the current phase, counting down to zero.</param>
public readonly record struct LeaveStatus(LeavePhase Phase, TimeSpan Remaining);

/// <summary>
/// One block to leave for: when it starts, and when to set off for it. Pure time math
/// with no clock of its own, for the same reasons as <see cref="BlockSchedule"/>.
/// </summary>
/// <param name="BlockStart">The instant the block starts.</param>
/// <param name="LeadTime">How long before that to leave.</param>
public sealed record LeaveSchedule(DateTime BlockStart, TimeSpan LeadTime)
{
    /// <summary>The instant to set off.</summary>
    public DateTime LeaveAt => BlockStart - LeadTime;

    /// <summary>
    /// The next block starting at <paramref name="start"/>: today if that is still ahead,
    /// otherwise tomorrow. Only the block's own start decides the day. If just the leave
    /// time has gone by, the block is still today and you are simply running late for it.
    /// </summary>
    public static LeaveSchedule Next(DateTime now, TimeOnly start, TimeSpan leadTime)
    {
        DateTime blockStart = now.Date + start.ToTimeSpan();
        if (blockStart <= now)
        {
            blockStart = blockStart.AddDays(1);
        }

        return new LeaveSchedule(blockStart, leadTime);
    }

    /// <summary>Phase and countdown at <paramref name="now"/>.</summary>
    public LeaveStatus StatusAt(DateTime now)
    {
        if (now < LeaveAt)
        {
            return new LeaveStatus(LeavePhase.Waiting, LeaveAt - now);
        }

        return now < BlockStart
            ? new LeaveStatus(LeavePhase.TimeToLeave, BlockStart - now)
            : new LeaveStatus(LeavePhase.BlockStarted, TimeSpan.Zero);
    }
}
