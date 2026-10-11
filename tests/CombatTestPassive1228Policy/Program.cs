using Jianxia2.BusinessHost.CombatTestPassive;
using P = Jianxia2.BusinessHost.CombatTestPassive.SelectedPassive1228;

internal static class Program
{
    private static int checks;
    private static readonly PassiveOwner Owner = new(7,1);
    private static readonly string Op = new('a',32);
    private static void Check(bool value,string name)
    {if(!value)throw new InvalidOperationException(name);checks++;System.Console.WriteLine("PASS "+name);}
    private static void Reject(Action action,string code,string name)
    {try{action();}catch(PassivePolicyFailure e){Check(e.Code==code,name);return;}throw new InvalidOperationException("accepted "+name);}
    private static PassiveContext Context(int hp=3000,int weapon=2) => new(Owner,"town",100,60,0,0,1,true,weapon,hp,3000,10,10,4,true);
    private static PassiveSelection Request(PassiveState s,string? op=null) => new(op??Op,1228,1,s.Sequence,s.Context.ActorRevision,s.Context.PlayerRevision,s.Context.CombatReceiptCount);
    private static PassiveProposal Select(PassiveState s,long frame=0) => P.Select(s,Owner,s.Context.MapEpoch,Request(s),frame);
    private static PassiveProposal Boundary(PassiveState s,PassiveBoundaryKind kind,PassiveContext after,long frame=0) =>
        P.ObserveBoundary(s,Owner,s.Context.MapEpoch,new(kind,s.Context,after),frame);
    private static PassiveContext CommandAfter(PassiveState s) => s.Context with
    {ActorRevision=s.Context.ActorRevision+1,PlayerRevision=s.Context.PlayerRevision+1,CombatReceiptCount=s.Context.CombatReceiptCount+1};
    private static PassiveProposal Depart(PassiveState s,long frame=0) => Boundary(s,PassiveBoundaryKind.TravelOut,
        CommandAfter(s) with {Map=105,MapEpoch="field1"},frame);
    private static PassiveProposal Equip(PassiveState s,int weapon,long frame=0) => Boundary(s,weapon==-1?PassiveBoundaryKind.Unequip:PassiveBoundaryKind.Equip,
        CommandAfter(s) with {WeaponType=weapon},frame);
    private static PassiveProposal Wound(PassiveState s,int hp,long frame=0) => Boundary(s,PassiveBoundaryKind.Cast,CommandAfter(s) with{Hp=hp},frame);
    private static PassiveState Field(bool selected=true,int weapon=12,int hp=3000)
    {var s=P.Begin(Context(hp,weapon));if(selected)s=Select(s).State;return Depart(s).State;}
    private static PassiveProposal Tick(PassiveState s,long frame=180) => P.Tick(s,Owner,s.Context.MapEpoch,frame);
    private static void Run()
    {
        var initial=P.Begin(Context());var request=Request(initial);var selected=Select(initial);
        Check(!initial.Selected && selected.State.Selected,"selection_is_explicit_immutable_proposal");
        Check(P.ActiveReason(initial)=="not_selected","learn_all_alone_no_passive_activation");
        Check(P.ActiveReason(selected.State)=="field105_required","town_never_regenerates");
        Check(selected.State.Context.ActorRevision==11 && selected.State.Context.CombatReceiptCount==4,"selection_separate_revision_not_old_receipt");
        Check(P.Select(selected.State,Owner,"town",request,0).Replay,"same_selection_nonce_is_idempotent");
        Check(P.Select(selected.State,Owner,"town",request,0).Entry is null,"same_nonce_emits_no_new_record");
        Reject(()=>P.Select(selected.State,Owner,"town",request with {SkillLevel=2},0),"selection_operation_conflict","same_nonce_changed_body_rejected");
        Reject(()=>P.Select(initial,Owner,"town",request with {SkillId=21},0),"unregistered_passive_or_level","other_passive_rejected");
        Reject(()=>P.Select(initial,Owner,"town",request with {SkillLevel=2},0),"unregistered_passive_or_level","higher_level_not_inherited");
        Reject(()=>P.Select(initial,Owner,"town",request with {ExpectedPlayerRevision=9},0),"selection_revision_stale","selection_cas_rejected");
        Reject(()=>P.Select(initial,new(7,2),"town",request,0),"stale_owner_or_epoch","stale_generation_rejected");
        Reject(()=>P.Select(initial,new(8,1),"town",request,0),"stale_owner_or_epoch","different_owner_rejected");
        Reject(()=>P.Select(initial,Owner,"old-town",request,0),"stale_owner_or_epoch","stale_epoch_rejected");
        Reject(()=>Select(selected.State),"selection_operation_conflict","reacquired_nonce_body_cannot_reselect");
        Reject(()=>P.Select(selected.State,Owner,"town",Request(selected.State,new('b',32)),0),"one_selected_passive","new_nonce_cannot_stack_same_selected_passive");
        var noPrereq=P.Begin(Context() with{PrerequisiteKnown=false});
        Reject(()=>Select(noPrereq),"selection_source_gate","actual_prerequisite_required");
        var unlearned=P.Begin(Context() with{Learned1228=0});
        Reject(()=>Select(unlearned),"selection_source_gate","actual_learned_level_required");
        Reject(()=>P.Begin(Context() with{Sect=28}),"explicit_test_profile","does_not_rewrite_real_faction");
        Reject(()=>P.Begin(Context() with{Level=40}),"explicit_test_profile","first_policy_exact_level60");
        Reject(()=>P.Begin(Context() with{MaxHp=9000}),"hp_or_weapon_domain","first_policy_exact_source_maxhp");
        var selectedField=Field();
        Reject(()=>P.Select(selectedField,Owner,"field1",Request(selectedField,new('b',32)),0),"selection_source_gate","field_cannot_fake_npc_selection");
        var notSelected=Field(false,hp:2945);var noHeal=Tick(notSelected);
        Check(noHeal.Tick()==0 && noHeal.Entry!.Tick!.Reason=="not_selected","unselected_wounded_no_heal");
        Check(noHeal.State.Context.Hp==2945 && noHeal.State.Context.PlayerRevision==notSelected.Context.PlayerRevision,"inactive_tick_no_hp_revision");
        var sword=Field(weapon:2,hp:2945);var swordTick=Tick(sword);
        Check(swordTick.Tick()==0 && swordTick.Entry!.Tick!.Reason=="flute_type12_required","wrong_weapon_no_heal");
        Check(P.ActiveReason(Field())=="","actual_flute_active");
        var full=Field();var fullTick=Tick(full);
        Check(fullTick.Tick()==0 && fullTick.State.Context.Hp==3000,"full_hp_no_healing");
        Check(fullTick.Entry!.Tick!.Reason=="full_hp_no_heal" && fullTick.State.Context.PlayerRevision==full.Context.PlayerRevision,"full_hp_no_false_canonical_mutation");
        Check(fullTick.Entry.Tick.PointContribution==25 && fullTick.Entry.Tick.PercentContribution==1,"full_hp_still_reports_source_contributions");
        var missingOne=Field(hp:2999);var one=Tick(missingOne);
        Check(one.Tick()==1 && one.State.Context.Hp==3000,"missing_one_actually_heals_only_one");
        Check(one.Entry!.Tick!.AfterPoint==3024 && one.Entry.Tick.AfterPercent==3054,"point_then_percent_intermediate_values_preserved");
        Check(one.Entry.Tick.PercentDelta==30 && one.Entry.Tick.PointContribution==25,"level1_unclamped_contribution55");
        var missing55=Field(hp:2945);var fiftyFive=Tick(missing55);
        Check(fiftyFive.Tick()==55 && fiftyFive.State.Context.Hp==3000,"missing55_proves_full55");
        var missing100=Field(hp:2900);var capped=Tick(missing100);
        Check(capped.Tick()==55 && capped.State.Context.Hp==2955,"large_gap_single_period_is55");
        Check(missing100.Context.Hp==2900,"proposal_does_not_publish_hp_before_host_save");
        Check(capped.State.Context.PlayerRevision==missing100.Context.PlayerRevision+1 && capped.State.Context.ActorRevision==missing100.Context.ActorRevision+1,"one_heal_one_canonical_revision");
        Check(capped.State.Context.CombatReceiptCount==missing100.Context.CombatReceiptCount,"tick_does_not_forge_old_command_receipt");
        var dup=Tick(capped.State);Check(dup.Replay && dup.Entry is null && dup.State==capped.State,"same_tick_no_double_heal");
        var second=Tick(capped.State,360);Check(second.Tick()==45 && second.State.Context.Hp==3000,"next_unique_period_clamps_remaining45");
        Reject(()=>Tick(second.State,180),"tick_order_or_duplicate_history","old_tick_not_replayed_after_new_period");
        Reject(()=>Tick(missing100,179),"tick_order_or_duplicate_history","early_tick_rejected");
        Reject(()=>Tick(missing100,360),"tick_order_or_duplicate_history","skipped_period_rejected");
        Reject(()=>Equip(missing100,2,180),"due_tick_must_precede_command","same_frame_due_tick_orders_before_command");
        var swap=Equip(capped.State,2,180);Check(swap.State.LastFrame==180 && P.ActiveReason(swap.State)=="flute_type12_required","same_frame_weapon_invalidation_immediate");
        Check(Tick(swap.State,360).Tick()==0,"wrong_weapon_next_period_zero_heal");
        var unequip=Equip(capped.State,-1,180);Check(P.ActiveReason(unequip.State)=="flute_type12_required","unequip_invalidates_without_wait");
        var back=Equip(swap.State,12,180);Check(P.NextTickFrame(back.State)==360,"reequip_does_not_reset_global_phase");
        Check(Tick(back.State,360).Tick()==45,"reequip_has_one_contribution_not_stacked");
        var dead=Wound(Field(),0).State;Check(P.ActiveReason(dead)=="dead" && Tick(dead).Tick()==0,"real_dead_context_never_resurrects");
        var dueOffline=Boundary(missing100,PassiveBoundaryKind.Disconnect,missing100.Context with{Online=false},180);
        Check(dueOffline.State.Context.Hp==2900 && dueOffline.Entry!.SkippedDueThroughFrame==180,"disconnect_at_due_frame_skips_uncommitted_heal");
        Check(P.NextTickFrame(dueOffline.State)==360,"skipped_period_cannot_catch_up_after_disconnect");
        var dueRetire=Boundary(missing100,PassiveBoundaryKind.Retire,missing100.Context with{Online=false},180);
        Check(dueRetire.State.Retired && dueRetire.State.Context.Hp==2900 && dueRetire.Entry!.SkippedDueThroughFrame==180,"retirement_never_delayed_for_heal");
        var off=Boundary(capped.State,PassiveBoundaryKind.Disconnect,capped.State.Context with{Online=false},180).State;
        Check(P.ActiveReason(off)=="offline","same_frame_disconnect_immediate");
        Reject(()=>Tick(off,360),"offline_tick_forbidden","offline_periods_are_not_processed_as_ticks");
        var reconnected=Boundary(off,PassiveBoundaryKind.Reconnect,off.Context with{Online=true},900);
        var online=reconnected.State;
        Check(reconnected.Entry!.SkippedDueThroughFrame==900 && online.Context.Hp==2955,"long_offline_reconnect_directly_skips_periods_without_heal");
        Check(P.NextTickFrame(online)==1080 && online.Context.Hp==2955,"reconnect_no_catchup_or_phase_reset");
        Check(Tick(online,1080).Tick()==45,"reconnect_next_period_once");
        var returned=Boundary(capped.State,PassiveBoundaryKind.TravelReturn,CommandAfter(capped.State) with{Map=100,MapEpoch="town2",Hp=3000},180).State;
        Check(!returned.Selected && P.ActiveReason(returned)=="not_selected","return_retires_selected_passive");
        Reject(()=>P.Tick(returned,Owner,"field1",360),"stale_owner_or_epoch","old_map_callback_rejected");
        var retired=Boundary(capped.State,PassiveBoundaryKind.Retire,capped.State.Context with{Online=false},180).State;
        Check(retired.Retired && !retired.Selected,"owner_retirement_clears_selection");
        Reject(()=>Tick(retired,360),"stale_owner_or_epoch","retired_owner_cannot_tick");
        Reject(()=>Boundary(capped.State,PassiveBoundaryKind.Move,capped.State.Context with{Hp=2999},180),"boundary_hp_change","move_cannot_invent_healing");
        Reject(()=>Equip(capped.State,2,179),"frame_rewind","boundary_time_rewind_rejected");
        Reject(()=>Boundary(capped.State,PassiveBoundaryKind.Equip,CommandAfter(capped.State) with{Owner=new(7,2)},180),"boundary_immutable_identity","boundary_cannot_replace_generation");
        Check(P.NextTickFrame(P.Begin(Context(),179))==180,"saved_phase_preserved");
        var time=new ManualTime();var clock=new PassiveAcceptedClock(time,0);
        Check(clock.Observe()==0,"test_clock_initial_zero");time.Advance(TimeSpan.FromMilliseconds(9999));
        Check(clock.Observe()==179,"fake_time_before_period");time.Advance(TimeSpan.FromMilliseconds(1));
        Check(clock.Observe()==180,"fake_time_10seconds_180frames");time.Advance(TimeSpan.FromHours(5));
        var resumedClock=new PassiveAcceptedClock(time,180);Check(resumedClock.Observe()==180,"restart_uses_saved_epoch_not_offline_walltime");
        time.Advance(TimeSpan.FromSeconds(10));Check(resumedClock.Observe()==360,"restart_next_actual_period_only");
        time.Advance(TimeSpan.FromSeconds(-1));Reject(()=>resumedClock.Observe(),"clock_rewind","monotonic_time_rewind_rejected");
        ReplayTests();
        CapacityTests();
    }
    private static void ReplayTests()
    {
        var start=P.Begin(Context());var state=start;List<PassiveEntry> entries=[];List<PassiveBoundary> verified=[];
        void Keep(PassiveProposal p){state=p.State;entries.Add(p.Entry!);if(p.Entry!.Boundary is {} b)verified.Add(b);}
        Keep(Select(state));Keep(Depart(state));Keep(Wound(state,2900));Keep(Equip(state,12));Keep(Tick(state));
        Keep(Equip(state,2,180));Keep(Tick(state,360));Keep(Equip(state,12,360));Keep(Tick(state,540));
        Keep(Boundary(state,PassiveBoundaryKind.TravelReturn,CommandAfter(state) with{Map=100,MapEpoch="town2",Hp=3000},540));
        var replay=P.Replay(start,entries,verified.Contains);Check(P.Digest(replay)==P.Digest(state),"full_selected_tick_command_replay_equal");
        Check(entries.Select(x=>x.Sequence).SequenceEqual(Enumerable.Range(1,entries.Count).Select(x=>(long)x)),"journal_sequence_strict");
        Check(entries.Zip(entries.Skip(1),(a,b)=>b.Frame>=a.Frame).All(x=>x),"same_frame_events_nondecreasing_not_strict");
        Check(entries.Count(x=>x.Kind=="tick")==3,"three_tick_records_distinct_from_commands");
        var cut=P.Replay(start,entries.Take(5).ToArray(),verified.Contains);
        Check(P.Digest(P.Replay(cut,entries.Skip(5).ToArray(),verified.Contains))==P.Digest(state),"checkpoint_restore_replay_same_state");
        Reject(()=>P.Replay(start,entries,_=>false),"external_boundary_not_verified","replay_requires_external_source_ledger_join");
        var missing=entries.Where((_,i)=>i!=3).ToArray();Reject(()=>P.Replay(start,missing,verified.Contains),"journal_order_or_before","missing_boundary_rejected");
        var twice=entries.Take(5).Concat(new[]{entries[4]}).ToArray();Reject(()=>P.Replay(start,twice,verified.Contains),"journal_order_or_before","duplicate_tick_record_rejected");
        var changed=entries.ToArray();changed[4]=changed[4] with {Tick=changed[4].Tick! with{ActualHeal=56}};
        Reject(()=>P.Replay(start,changed,verified.Contains),"journal_recomputation_mismatch","tampered_heal_rejected");
        changed=entries.ToArray();changed[4]=changed[4] with{AfterCombatReceiptCount=999};
        Reject(()=>P.Replay(start,changed,verified.Contains),"journal_order_or_before","wrong_command_anchor_rejected");
        changed=entries.ToArray();changed[4]=changed[4] with{AfterDigest=new('0',64)};
        Reject(()=>P.Replay(start,changed,verified.Contains),"journal_recomputation_mismatch","tampered_after_state_rejected");
        Reject(()=>P.Replay(start with{PolicyId="old-v1"},entries,verified.Contains),"policy_version","old_policy_not_silently_upgraded");
        var oldRequest=Request(start);var afterReturn=state;
        var oldReplay=P.Select(afterReturn,Owner,"town2",oldRequest,540);
        Check(oldReplay.Replay && !oldReplay.State.Selected,"old_selection_replay_cannot_reactivate_after_return");
    }
    private static void CapacityTests()
    {
        var state=Field();
        while(state.Sequence<P.NormalEntryLimit)state=Tick(state,P.NextTickFrame(state)).State;
        Check(state.Sequence==252 && P.ActiveReason(state)=="journal_capacity","normal_production_stops_before_reserved_terminal_budget");
        Reject(()=>Tick(state,P.NextTickFrame(state)),"normal_budget_reserved","capacity_tick_cannot_heal_or_consume_reserve");
        Reject(()=>Equip(state,2,state.LastFrame),"normal_budget_reserved","capacity_equip_cannot_consume_return_reserve");
        long due=P.NextTickFrame(state);
        var returned=Boundary(state,PassiveBoundaryKind.TravelReturn,CommandAfter(state) with{Map=100,MapEpoch="town-cap",Hp=3000},due);
        Check(returned.State.Retired && returned.State.Context.Map==100 && returned.State.Sequence<=P.MaximumEntries,"reserved_normal_return_succeeds_at_due_period");
        Check(returned.Entry!.SkippedDueThroughFrame==due,"reserved_return_records_skipped_uncommitted_period");
        var off=Boundary(state,PassiveBoundaryKind.Disconnect,state.Context with{Online=false},due).State;
        Check(off.Retired && !off.Selected,"capacity_disconnect_immediately_retires_passive_component");
        var reconnect=Boundary(off,PassiveBoundaryKind.Reconnect,off.Context with{Online=true},due+720);
        Check(reconnect.Replay && reconnect.Entry is null,"terminal_component_reconnect_consumes_no_reserved_entries");
        var lateReturn=Boundary(off,PassiveBoundaryKind.TravelReturn,CommandAfter(off) with{Map=100,MapEpoch="town-late",Hp=3000,Online=true},due+720);
        Check(lateReturn.State.Context.Map==100 && lateReturn.State.Retired && lateReturn.State.Sequence<=P.MaximumEntries,"passive_retirement_does_not_block_verified_normal_host_return");
        var retired=Boundary(state,PassiveBoundaryKind.Retire,state.Context with{Online=false},due).State;
        var again=Boundary(retired,PassiveBoundaryKind.Retire,retired.Context,due);
        Check(again.Replay && again.Entry is null && again.State.Sequence==retired.Sequence,"repeated_terminal_observation_is_bounded_noop");
    }
    private static int Tick(this PassiveProposal p)=>p.Entry?.Tick?.ActualHeal??0;
    public static int Main()
    {try{Run();System.Console.WriteLine($"PASS selected_passive1228_checks={checks}");return 0;}
     catch(Exception e){System.Console.Error.WriteLine("FAIL "+e.GetType().Name+":"+e.Message);return 1;}}
    private sealed class ManualTime : TimeProvider
    {
        private long ticks;
        public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
        public override long GetTimestamp()=>ticks;
        public void Advance(TimeSpan amount)=>ticks=checked(ticks+amount.Ticks);
    }
}
