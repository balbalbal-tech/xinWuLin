namespace Jianxia2.Server.GS.EventCenterCalendar;

/// <summary>Already-produced original localtime view. Reads remain fresh; no clock is sampled here.</summary>
public interface IExternal_LocalTimeView { int ReadInt32(int byteOffset); }
public interface IExternal_EventCalendarDispatch
{
    // Must qualify the actual same EventCenter and complete general Fire graph.
    void RequireGeneralFireReady();
    // Resolve this name against the current actual registry on each call, then dispatch.
    // IDs are deliberately not stored in this timer. First original argument is null Player.
    void ResolveAndFire(string eventName, ReadOnlySpan<int> rawArguments);
}

/// <summary>Process-static .data at 1e983e0/e4/e8, separate from EventCenter instance fields.</summary>
public sealed class Recovered_EventCalendarProcessState
{
    internal int Second = -1, Minute = -1, Day = -1;
    public (int Second, int Minute, int Day) Inspect() => (Second, Minute, Day);
}

/// <summary>Actual singleton clock fields +b0/+b4/+b8, initially zero from singleton .bss.
/// Not a constructor claim for arbitrary native EventCenter allocations.</summary>
public sealed class Recovered_EventCenterCalendar
{
    private readonly Recovered_EventCalendarProcessState process;
    private readonly IExternal_EventCalendarDispatch dispatch;
    private uint timeAtB0, dateAtB4, ticksAtB8;
    private bool busy;
    public Recovered_EventCenterCalendar(Recovered_EventCalendarProcessState process, IExternal_EventCalendarDispatch dispatch)
    {
        this.process = process ?? throw new ArgumentNullException(nameof(process));
        this.dispatch = dispatch ?? throw new ArgumentNullException(nameof(dispatch));
    }
    public (uint Time, uint Date, uint TickChanges) Inspect() => (timeAtB0, dateAtB4, ticksAtB8);
    private void Fire(string name, params int[] values) => dispatch.ResolveAndFire(name, values);
    public void AdvanceAtD6ec8a(IExternal_LocalTimeView tm)
    {
        ArgumentNullException.ThrowIfNull(tm);
        if (busy) throw new InvalidOperationException("NEW caller-synchronized domain rejects reentrant calendar advance.");
        dispatch.RequireGeneralFireReady(); // NEW preflight: no source mutation on incomplete graph
        busy = true;
        try
        {
            unchecked
            {
                if (tm.ReadInt32(0) == process.Second) return;
                process.Second = tm.ReadInt32(0);
                ++ticksAtB8;
                Fire("event_server_tick", (int)ticksAtB8);
                if (ticksAtB8 % 60 == 0) Fire("event_server_tick_minute", (int)(ticksAtB8 / 60));
                if (ticksAtB8 % 3600 == 0) Fire("event_server_tick_hour", (int)(ticksAtB8 / 3600));
                int h = tm.ReadInt32(8), m = tm.ReadInt32(4), s = tm.ReadInt32(0);
                timeAtB0 = (uint)(h * 10000 + m * 100 + s);
                if (tm.ReadInt32(4) == process.Minute) return;
                process.Minute = tm.ReadInt32(4);
                int minuteArgument = tm.ReadInt32(4), hourArgument = tm.ReadInt32(8);
                Fire("event_server_time", hourArgument, minuteArgument);
                if (tm.ReadInt32(8) != 0) return;
                if (tm.ReadInt32(12) == process.Day) return;
                process.Day = tm.ReadInt32(12);
                int year = tm.ReadInt32(20), month = tm.ReadInt32(16), day = tm.ReadInt32(12);
                dateAtB4 = (uint)(year * 10000 + (month + 1) * 100 + 19000000 + day);
                Fire("event_server_new_day", (int)dateAtB4);
                if (tm.ReadInt32(24) == 1)
                {
                    int yearPart = tm.ReadInt32(20) * 100 + 190000;
                    int firstYday = tm.ReadInt32(28), secondYday = tm.ReadInt32(28);
                    int week = yearPart + (firstYday - secondYday % 7) / 7 + 1;
                    Fire("event_server_new_week", week);
                }
                if (tm.ReadInt32(12) != 1) return;
                Fire("event_server_new_month", (int)(dateAtB4 / 100));
                if (tm.ReadInt32(16) != 0) return;
                Fire("event_server_new_year", (int)(dateAtB4 / 10000));
            }
        }
        finally { busy = false; }
    }
}
