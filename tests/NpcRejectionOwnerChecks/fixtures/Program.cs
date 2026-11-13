using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using Phase=Jianxia2.Client.Business.NewRecordedTaskNavigationIntent.Phase;

// Synthetic DTO/context values, not admitted server, source-catalog, auth or store state.
static class Program
{
    sealed class Clock:TimeProvider
    {
        public long Milliseconds;
        public int Reads;
        public override long TimestampFrequency=>1000;
        public override long GetTimestamp(){Reads++;return Milliseconds;}
    }
    sealed record NavCase(NewRecordedTaskNavigationIntent Nav,NewRecordedQuestJournalContext Owner,NewRecordedQuestLogReply Reply);
    sealed record Case(Clock Clock,RejectDispatchHarness View,NewConfiguredNpcReadRequest Old,NavCase Navigation);
    static readonly string Source=new('a',64),Deployment=new('b',64),Aggregate=new('c',64);
    static readonly Phase[] ActivePhases=[Phase.GuideApproach,Phase.TravelStarted,Phase.TravelAttempted,Phase.AwaitEntry,Phase.FreshRead,Phase.NpcApproach,Phase.LandmarkApproach,Phase.ArrivalRead,Phase.KillApproach];
    static void Need(bool value,string message){if(!value)throw new Exception(message);}
    static NavCase Navigation(Clock clock,Phase phase)
    {
        var nav=new NewRecordedTaskNavigationIntent(clock);
        bool travel=phase is Phase.GuideApproach or Phase.TravelStarted or Phase.TravelAttempted;
        var owner=new NewRecordedQuestJournalContext(new object(),1,1,new("unit-character",1,travel?2u:1u,7,9,1));
        uint quest=phase is Phase.LandmarkApproach or Phase.ArrivalRead?1206u:phase==Phase.KillApproach?1205u:1204u;
        string primitive=quest==1206?"Guide":quest==1205?"Kill":"Talk";int target=quest==1205?3:1;
        var row=new NewRecordedQuestLogRow(quest,primitive,"Accepted",0,target,Source,false,"synthetic recorded fact");
        var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,1,1,true,"observed-recorded-quests",
            new(owner.Owner,0,Aggregate,Deployment),[row]);
        if(phase==Phase.None)return new(nav,owner,reply);
        Need(NewRecordedQuestLogProtocol.ReplyShape(reply),"synthetic_reply_shape");
        Need(nav.Start(owner,reply,Source,Deployment,travel?"fixture-portal":"",quest),"real_nav_start");
        if(travel)
        {
            if(phase!=Phase.GuideApproach)
            {
                var request=new NewConfiguredWorldTravelRequest(owner.Owner.MapEpoch,owner.Owner.WorldRevision,"fixture-portal");
                Need(nav.BeginTravel(request),"real_begin_travel");
                if(phase==Phase.TravelAttempted)Need(nav.Dispatch(request),"real_dispatch");
            }
        }
        else if(phase!=Phase.AwaitEntry)
        {
            var request=new NewRecordedQuestLogRequest(1,NewRecordedQuestLogProtocol.Mode,2,3,owner.Owner);
            Need(nav.BindRead(request),"real_bind_read");
            reply=reply with{RequestId=request.RequestId,ViewGeneration=request.ViewGeneration};
            if(phase!=Phase.FreshRead)
            {
                Need(nav.AcceptRead(reply),"real_accept_read");
                if(phase==Phase.KillApproach)Need(nav.BeginKill(),"real_begin_kill");
                else if(phase is Phase.LandmarkApproach or Phase.ArrivalRead)
                {
                    Need(nav.BeginLandmark(),"real_begin_landmark");
                    if(phase==Phase.ArrivalRead)Need(nav.BindArrivalRead(new(1,NewRecordedQuestLogProtocol.Mode,3,4,owner.Owner)),"real_bind_arrival_read");
                }
            }
        }
        Need(nav.Stage==phase && nav.Active,"real_phase_reached_without_private_setter");
        return new(nav,owner,reply);
    }
    static NewConfiguredWorldPosition Position()=>new(1,1_000_001,7,9,0,0);
    static NewConfiguredEntityState Entity()=>new(new(1,2,1,3,0,"synthetic NPC","Npc",0,0,0,0,"unit-boundary",false,null,null,null,null,"fixture","not-a-catalog-row"),1,true);
    static Case Setup(bool candidate,Phase phase=Phase.None,bool keepOriginal=false,bool replacePending=false)
    {
        var clock=new Clock();var state=new NewConfiguredNpcReadClientState(clock);var old=state.Open(Position(),Entity());
        if(!keepOriginal)state.Cancel();
        if(replacePending)_=state.Open(Position(),Entity());
        Need(phase==Phase.None||state.Pending is null,"navigation_premise_requires_no_npc_pending");
        var nav=Navigation(clock,phase);
        RejectDispatchHarness view=candidate?new CandidateRejectDispatch(state,nav.Nav):new BeforeRejectDispatch(state,nav.Nav);
        if(phase==Phase.None)view.status.Text="later_status";
        return new(clock,view,old,nav);
    }
    static NewConfiguredWorldRejected Rejected(Case c,long? id,string code="npc_old_failure",long? epoch=null)=>new(code,epoch??c.Old.MapEpoch,c.Old.Revision,id);
    static void NoNpcSideEffects(Case c)=>Need(c.View.NpcCloseCalls==0&&c.View.GenericContinuationCalls==0&&c.View.npcClient.Pending is null&&c.View.npcClient.Menu is null,"no_npc_side_effects");
    static void Main(string[] args)
    {
        Need(args.Length==0,"no_external_inputs");
        int checks=0;void Check(string label){checks++;Console.WriteLine("CHECK "+label);}
        {
            var before=Setup(false,Phase.AwaitEntry);var after=Setup(true,Phase.AwaitEntry);
            long beforeGen=before.Navigation.Nav.Generation,afterGen=after.Navigation.Nav.Generation;
            before.View.Receive(Rejected(before,before.Old.RequestId));after.View.Receive(Rejected(after,after.Old.RequestId));
            Need(!before.Navigation.Nav.Active&&before.View.NavigationCancelCalls==1&&before.Navigation.Nav.Generation==beforeGen+1,"before_reproduces_wrong_owner_cancel");
            Need(after.Navigation.Nav.Stage==Phase.AwaitEntry&&after.View.NavigationCancelCalls==0&&after.Navigation.Nav.Generation==afterGen,"candidate_preserves_new_navigation");
            Need(before.View.status.Text=="navigation_waiting"&&after.View.status.Text=="navigation_waiting","neither_stale_npc_branch_rewrites_status");
            NoNpcSideEffects(before);NoNpcSideEffects(after);
        }
        Check("before_repro_candidate_preserves_new_navigation");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,replacePending:true);var pending=c.View.npcClient.Pending;
            Need(pending is not null&&pending.RequestId>c.Old.RequestId,"new_npc_sequence");
            c.View.Receive(Rejected(c,c.Old.RequestId));
            Need(c.View.npcClient.Pending==pending&&c.View.NpcCloseCalls==0&&c.View.status.Text=="later_status"&&c.View.NavigationCancelCalls==0,"stale_id_keeps_new_pending");
        }
        Check("older_id_keeps_new_npc_pending_and_status");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,keepOriginal:true);var pending=c.View.npcClient.Pending;
            c.View.Receive(Rejected(c,c.Old.RequestId,epoch:c.Old.MapEpoch+1));
            Need(c.View.npcClient.Pending==pending&&c.View.NpcCloseCalls==0&&c.View.status.Text=="later_status","wrong_epoch_keeps_pending");
        }
        Check("wrong_epoch_keeps_owned_npc_pending");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,keepOriginal:true);
            c.View.Receive(Rejected(c,c.Old.RequestId,"owned_failure"));
            Need(c.View.npcClient.Pending is null&&c.View.npcClient.Menu is null&&c.View.NpcCloseCalls==1&&c.View.NavigationCancelCalls==0&&
                c.View.status.Text=="NPC操作未完成（需重新点击）：owned_failure","matched_npc_failure_unchanged");
        }
        Check("matched_npc_failure_retains_close_and_notice");
        foreach(var phase in ActivePhases)foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,phase);long generation=c.Navigation.Nav.Generation;
            c.View.Receive(Rejected(c,null,phase is Phase.TravelStarted or Phase.TravelAttempted?"configured_world_stale_scope":"configured_world_no_path"));
            Need(!c.Navigation.Nav.Active&&c.Navigation.Nav.Stage==Phase.None&&c.Navigation.Nav.Generation==generation+1&&
                c.View.NavigationCancelCalls==1&&c.View.GenericContinuationCalls==1&&c.View.NpcCloseCalls==0,"untagged_owned_failure_still_cancels_all_phases");
            Need(c.View.Trace.SequenceEqual(new[]{"navigation_cancel","npc_observer","guide_observer","generic_continuation"}),"untagged_original_order");
        }
        Check("untagged_failures_cancel_all_nine_real_navigation_phases");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,keepOriginal:true);c.Clock.Milliseconds=30001;int reads=c.Clock.Reads;
            c.View.Receive(Rejected(c,c.Old.RequestId,"late_owned_failure"));
            Need(c.View.NpcCloseCalls==1&&c.View.npcClient.Pending is null&&c.Clock.Reads==reads&&
                c.View.status.Text=="NPC操作未完成（需重新点击）：late_owned_failure","reject_does_not_add_expire_or_clock");
        }
        Check("matching_reject_retains_no_expiry_clock_semantics");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,keepOriginal:true);var value=Rejected(c,c.Old.RequestId);
            c.View.Receive(value);c.View.status.Text="newer_status";c.View.Receive(value);
            Need(c.View.NpcCloseCalls==1&&c.View.status.Text=="newer_status"&&c.View.NavigationCancelCalls==0,"duplicate_does_not_overwrite_newer_status");
        }
        Check("duplicate_after_reject_keeps_later_status");
        foreach(var phase in ActivePhases)foreach(long id in new long[]{0,1,99})
        {
            var c=Setup(true,phase);var owner=c.Navigation.Nav.Owner;var fact=c.Navigation.Nav.SelectedFact;
            long generation=c.Navigation.Nav.Generation,read=c.Navigation.Nav.ReadId,view=c.Navigation.Nav.ReadView,travel=c.Navigation.Nav.TravelRevision;
            c.View.Receive(Rejected(c,id,epoch:99));
            Need(c.Navigation.Nav.Stage==phase&&c.Navigation.Nav.Generation==generation&&ReferenceEquals(owner,c.Navigation.Nav.Owner)&&
                ReferenceEquals(fact,c.Navigation.Nav.SelectedFact)&&c.Navigation.Nav.ReadId==read&&c.Navigation.Nav.ReadView==view&&c.Navigation.Nav.TravelRevision==travel&&
                c.View.NavigationCancelCalls==0&&c.View.status.Text=="navigation_waiting","all_tagged_failures_stay_in_npc_branch");
            Need(c.View.Trace.SequenceEqual(new[]{"npc_observer","guide_observer"}),"tagged_no_pre_cancel");
            NoNpcSideEffects(c);
        }
        Check("tagged_zero_stale_wrong_epoch_preserve_all_nine_phases");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate,Phase.FreshRead);long generation=c.Navigation.Nav.Generation;
            var rejected=c.Navigation.Reply with{Accepted=false,Code="read_not_confirmed",Scope=null,Rows=Array.Empty<NewRecordedQuestLogRow>()};
            Need(!c.Navigation.Nav.AcceptRead(rejected)&&!c.Navigation.Nav.Active&&c.Navigation.Nav.Generation==generation+1,"typed_journal_rejection_keeps_real_cancel");
            Need(c.View.Trace.Count==0,"typed_journal_does_not_use_world_rejected_prefix");
        }
        Check("typed_fresh_read_failure_retains_real_navigation_cancel");
        foreach(bool candidate in new[]{false,true})
        {
            var c=Setup(candidate);c.View.Receive(Rejected(c,null,"player_dead_actions_disabled"));
            Need(c.View.NavigationCancelCalls==0&&c.View.GenericContinuationCalls==1&&c.View.NpcCloseCalls==0,"untagged_inactive_behavior_unchanged");
            Need(c.View.Trace.SequenceEqual(new[]{"npc_observer","guide_observer","generic_continuation"}),"inactive_original_order");
        }
        Check("untagged_inactive_path_keeps_generic_continuation");
        Need(checks==10,"exact_group_count");
        Console.WriteLine("PASS 10 controlled before/candidate rejection-owner groups; real State and navigation transitions; not Main or transport execution");
    }
}
