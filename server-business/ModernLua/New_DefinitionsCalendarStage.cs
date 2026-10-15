using Jianxia2.Server.GS.EventCenterCalendar;

namespace Jianxia2.BusinessScripts;

/// <summary>Same real definitions owner and caller-owned process state. General Fire
/// remains unavailable; initialization watch counts never authorize this stage.</summary>
public sealed class New_DefinitionsCalendarStage
{
    private readonly PlayerEventDefinitions definitions;
    private readonly Recovered_EventCenterCalendar calendar;
    private static readonly HashSet<string> Names = new(StringComparer.Ordinal)
    {
        "event_server_tick", "event_server_tick_minute", "event_server_tick_hour", "event_server_time",
        "event_server_new_day", "event_server_new_week", "event_server_new_month", "event_server_new_year"
    };
    public New_DefinitionsCalendarStage(PlayerEventDefinitions definitions, Recovered_EventCalendarProcessState process)
    {
        this.definitions = definitions ?? throw new ArgumentNullException(nameof(definitions));
        calendar = new(process, new Dispatch(this));
    }
    public PlayerEventDefinition ResolveCurrentDefinition(string name)
    {
        if (!Names.Contains(name)) throw new ArgumentOutOfRangeException(nameof(name));
        // Inspect revalidates this actual initialized VM/registry, including ID agreement.
        return definitions.Inspect().Single(x => x.Name == name);
    }
    public (uint Time,uint Date,uint TickChanges) Inspect() => calendar.Inspect();
    public void Advance(IExternal_LocalTimeView originalTm) => calendar.AdvanceAtD6ec8a(originalTm);
    private void RequireReady()
    {
        if (!definitions.WatchersLoaded)
            throw new NotSupportedException("Calendar requires the complete same-owner watcher/module graph.");
        throw new NotSupportedException("General D6D774 dispatch is not restored; calendar cannot run in Host.");
    }
    private sealed class Dispatch(New_DefinitionsCalendarStage stage) : IExternal_EventCalendarDispatch
    {
        public void RequireGeneralFireReady() => stage.RequireReady();
        public void ResolveAndFire(string eventName, ReadOnlySpan<int> rawArguments)
        {
            stage.RequireReady();
            _ = stage.ResolveCurrentDefinition(eventName);
            throw new NotSupportedException("General D6D774 executor is mandatory.");
        }
    }
}
