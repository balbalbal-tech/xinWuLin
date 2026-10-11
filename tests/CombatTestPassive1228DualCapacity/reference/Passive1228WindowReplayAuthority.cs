using System.Diagnostics.CodeAnalysis;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// One replay cursor for one immutable independently verified source interval.
// Recreate for each Append/Replay; do not retain it across failed transactions.
internal sealed class Passive1228WindowReplayAuthority:ICombatTestPassive1228ReplayAuthority
{
    private readonly StoredPassive1228AuthorityWindow window;
    private readonly Passive1228SourceFact[] projected;
    private readonly Dictionary<long,PassiveEntry> matched=[];
    private int cursor;
    private bool complete;
    internal Passive1228WindowReplayAuthority(StoredPassive1228AuthorityWindow supplied,
        IPassive1228IndependentSource source,Passive1228SourceView view)
    {
        window=Passive1228AuthorityWindow.VerifyIndependent(supplied,source,view);
        projected=window.Facts.Where(f=>f.Kind is Passive1228SourceFactKind.Selection or Passive1228SourceFactKind.Boundary).ToArray();
    }
    internal byte[] CopyVerifiedWindowBytes()=>Passive1228AuthorityWindow.EncodeCandidate(window);
    public PassiveContext ReadInitialCanonicalContext()=>window.Initial.PassiveContext;
    public long ReadInitialSavedAcceptedFrame()=>window.Initial.AcceptedFrame;
    public long ReadFinalSavedAcceptedFrame()=>window.Final.AcceptedFrame;
    public PassiveContext ReadFinalCanonicalContext()=>window.Final.PassiveContext;
    public void ValidateSavedNpcSelection(PassiveEntry entry)
    {
        var fact=Next(entry,Passive1228SourceFactKind.Selection);
        Need(entry.Kind=="select"&&entry.Selection==fact.Selection&&entry.Boundary is null&&entry.Tick is null,"selection_identity");
        CommitMatch(fact,entry);
    }
    public PassiveContext ReplaySavedBoundary(PassiveEntry entry)
    {
        var fact=Next(entry,Passive1228SourceFactKind.Boundary);
        Need(entry.Kind=="boundary"&&entry.Selection is null&&entry.Tick is null&&entry.Boundary is not null&&
            entry.Boundary.Kind==fact.BoundaryKind&&entry.Boundary.Before==fact.PassiveBefore&&entry.Boundary.After==fact.PassiveAfter,"boundary_identity");
        CommitMatch(fact,entry);return fact.PassiveAfter!;
    }
    private Passive1228SourceFact Next(PassiveEntry entry,Passive1228SourceFactKind kind)
    {
        Need(!complete&&cursor<projected.Length,"unexpected_or_reused_replay");var fact=projected[cursor];
        Need(entry is not null&&fact.Kind==kind&&entry.Frame==fact.Reference.AcceptedFrame&&
            entry.Caller==fact.PassiveBefore!.Owner&&entry.ExpectedEpoch==fact.PassiveBefore.MapEpoch&&
            entry.AfterCombatReceiptCount==fact.PassiveBefore.CombatReceiptCount,"source_order_frame_owner_epoch");return fact;
    }
    private void CommitMatch(Passive1228SourceFact fact,PassiveEntry entry)
    {Need(matched.TryAdd(fact.Reference.SourceOrdinal,entry),"duplicate_source_consumption");cursor++;}
    public void CompleteSavedReplay(IReadOnlyList<PassiveEntry> entries,PassiveState finalState)
    {
        Need(!complete&&cursor==projected.Length&&entries is not null,"unconsumed_source_projection");
        var state=SelectedPassive1228.Begin(window.Initial.PassiveContext,window.Initial.AcceptedFrame);
        var host=window.Initial.HostContext;int index=0;
        void ConsumeTicks(long through)
        {
            while(index<entries.Count&&entries[index].Kind=="tick"&&entries[index].Frame<=through)
            {
                state=SelectedPassive1228.Replay(state,[entries[index]],_=>false);index++;
                // HP-only policy update. Every physical movement value/session is retained.
                host=host with{Context=state.Context};
            }
        }
        foreach(var fact in window.Facts)
        {
            if(fact.Kind==Passive1228SourceFactKind.ClockCheckpoint)
            {
                // Only an independently recorded clock source may authorize ticks.
                // Ordinary commands need an earlier Clock fact for every due prefix.
                ConsumeTicks(fact.Reference.AcceptedFrame);
                Need(state.Retired||!state.Context.Online||fact.Reference.AcceptedFrame<SelectedPassive1228.NextTickFrame(state),"clock_missing_due_prefix");
                continue;
            }
            Need(fact.HostBefore==host&&fact.PassiveBefore==state.Context,"independent_before_context_chain");
            if(fact.Kind==Passive1228SourceFactKind.HostOnlyLifecycle)
            {
                Need(state.Retired&&fact.PassiveAfter==state.Context,"host_only_requires_prior_retirement");
                VerifyHostOnly(fact);host=fact.HostAfter!;continue;
            }
            Need(index<entries.Count&&matched.TryGetValue(fact.Reference.SourceOrdinal,out var entry)&&entry==entries[index],"source_projection_sequence");
            state=SelectedPassive1228.Replay(state,[entries[index]],b=>b.Kind==fact.BoundaryKind&&b.Before==fact.PassiveBefore&&b.After==fact.PassiveAfter);
            index++;
            Need(state.Context==fact.PassiveAfter,"independent_after_context_chain");host=fact.HostAfter!;
        }
        // The final anchor bounds the interval; it is not an extra source fact
        // that may authorize otherwise unaccounted trailing tick entries.
        Need(index==entries.Count&&state==finalState&&state.Context==window.Final.PassiveContext&&host==window.Final.HostContext,"final_complete_source_anchor");
        Need(state.Retired||!state.Context.Online||window.Final.AcceptedFrame<SelectedPassive1228.NextTickFrame(state),"final_due_prefix");
        complete=true;
    }
    private static void VerifyHostOnly(Passive1228SourceFact f)
    {
        var before=f.HostBefore!;var after=f.HostAfter!;var b=before.Context;var a=after.Context;
        Need(a.ActorRevision>=b.ActorRevision&&a.PlayerRevision>=b.PlayerRevision&&
            a==(b with{Online=a.Online,ActorRevision=a.ActorRevision,PlayerRevision=a.PlayerRevision}),"host_only_no_hidden_hp_equipment_map_or_receipts");
        Need(after.Movement.Session!=before.Movement.Session||after.Movement.Sequence>=before.Movement.Sequence,"host_only_movement_sequence");
        if(f.BoundaryKind==PassiveBoundaryKind.Reconnect)Need(a.Online&&(!b.Online||before.AuthenticationSession!=after.AuthenticationSession),"host_only_reconnect");
        else Need(!a.Online&&before.AuthenticationSession==after.AuthenticationSession,"host_only_disconnect_or_retire");
    }
    private static void Need([DoesNotReturnIf(false)]bool value,string code)=>Passive1228AuthorityWindow.Need(value,code);
}
