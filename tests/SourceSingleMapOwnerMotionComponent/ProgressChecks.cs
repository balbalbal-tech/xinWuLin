using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

internal static class ProgressChecks
{
    internal static void Run(MobileRepeatedPathState live,NavigationMesh navigation,MobileSpeedSettings speed,SourceOwnerMotionScope scope,Vector3f target,Action<bool,string> check,Action<Action,string> reject)
    {
        var initial=live.Motion;
        MobileRepeatedPathState New()
        {
            var state=new MobileRepeatedPathState(live.HeroGuid,initial.Position,initial.Direction);
            state.SetNavigation(navigation);state.InstallSourceOwnerMotion(scope,2,true);state.Install(speed);state.DrainActions();state.AcknowledgmentQueued();
            check(state.TryWalk(target) is not null,"progress_probe_actual_nav_goal");state.DrainActions();return state;
        }
        double dx=target.X-initial.Position.X,dz=target.Z-initial.Position.Z,length=Math.Sqrt(dx*dx+dz*dz);dx/=length;dz/=length;
        var origin=new SourceOwnerPoint(initial.Position.X,initial.Position.Z);var facing=new SourceOwnerPoint(dx,dz);
        SourceOwnerMotionProgress Sample(ulong seq,SourceOwnerPoint point)=>new(scope,1,seq,seq,checked((long)seq*56),point,facing,seq,seq);
        var one=Sample(1,new(origin.X+dx*.05,origin.Z+dz*.05));
        check(SourceOwnerProgressCodec.Decode(SourceOwnerProgressCodec.Encode(one))==one,"progress_v2_exact125_roundtrip");
        check(SourceOwnerMotionCodec.Version==1&&SourceOwnerProgressCodec.Version==2&&SourceOwnerProgressCodec.Opcode==2976,"progress_preserves_v1_codec_identity");
        reject(()=>SourceOwnerProgressCodec.Decode(SourceOwnerProgressCodec.Encode(one)[..124]),"progress_truncated_frame_refused");
        var bad=SourceOwnerProgressCodec.Encode(one);bad[0]=1;reject(()=>SourceOwnerProgressCodec.Decode(bad),"progress_v1_as_v2_refused");
        reject(()=>SourceOwnerProgressCodec.Encode(one with{Facing=new(0,0)}),"progress_zero_facing_refused");
        var state=New();state.AdvanceConfirmed(10);check(state.Motion.Position==initial.Position&&state.Motion.Moving,"progress_no_sample_no_prediction_but_goal_still_moving");
        check(!state.ApplySourceOwnerProgress(one with{Scope=scope with{Lease=Guid.NewGuid()}})&&!state.ApplySourceOwnerProgress(one with{Operation=2}),"progress_foreign_epoch_intent_ignored");
        check(state.ApplySourceOwnerProgress(one),"progress_first_actual_sample_accepted");
        var held=state.Motion;int pending=state.ConfirmedSampleCount;
        check(!state.ApplySourceOwnerProgress(one)&&state.Motion==held&&state.ConfirmedSampleCount==pending,"progress_duplicate_no_mutation");
        reject(()=>state.ApplySourceOwnerProgress(one with{Sequence=3,Frame=3,DurableRevision=3}),"progress_sequence_gap_refused");
        reject(()=>state.ApplySourceOwnerProgress(one with{Sequence=2,DurableRevision=2}),"progress_nonincreasing_frame_refused");
        reject(()=>state.ApplySourceOwnerProgress(one with{Sequence=2,Frame=2}),"progress_nonincreasing_commit_refused");
        reject(()=>state.ApplySourceOwnerProgress(one with{Sequence=2,Frame=2,DurableRevision=2,RuntimeRevision=0}),"progress_invalid_runtime_revision_refused");
        reject(()=>state.ApplySourceOwnerProgress(one with{Sequence=2,Frame=2,DurableRevision=2,Position=new(origin.X+20,origin.Z)}),"progress_impossible_step_refused");
        check(state.Motion==held&&state.ConfirmedSampleCount==pending,"progress_rejections_leave_buffer_unchanged");
        state.AdvanceConfirmed(.02);var between=state.Motion.Position;
        double along=(between.X-origin.X)*dx+(between.Z-origin.Z)*dz;
        check(along>0&&along<.05,"progress_interpolates_only_confirmed_edge");
        state.AdvanceConfirmed(10);var arrived=state.Motion.Position;state.AdvanceConfirmed(10);
        check(state.Motion.Position==arrived&&Math.Abs(arrived.X-one.Position.X)<.0001&&Math.Abs(arrived.Z-one.Position.Z)<.0001,"progress_empty_buffer_holds_without_extrapolation");
        check(!state.ApplySourceOwnerProgress(one with{Sequence=1,Frame=100,Position=origin}),"progress_old_sequence_does_not_rewind");
        var two=Sample(2,new(one.Position.X-dz*.05,one.Position.Z+dx*.05));
        if(!navigation.ContainsSegment(new((float)one.Position.X,0,(float)one.Position.Z),new((float)two.Position.X,0,(float)two.Position.Z)))
            two=Sample(2,new(one.Position.X+dz*.05,one.Position.Z-dx*.05));
        check(navigation.ContainsSegment(new((float)one.Position.X,0,(float)one.Position.Z),new((float)two.Position.X,0,(float)two.Position.Z)),"progress_corner_uses_real_pinned_nav");
        var corner=New();corner.ApplySourceOwnerProgress(one);corner.ApplySourceOwnerProgress(two);corner.AdvanceConfirmed(.02);
        var beforeCorner=corner.Motion.Position;
        check(Math.Abs((beforeCorner.X-origin.X)*(-dz)+(beforeCorner.Z-origin.Z)*dx)<.0001,"progress_never_chords_over_unconsumed_corner");
        corner.AdvanceConfirmed(.125);check(corner.SourceOwnerPresentationSettled,"progress_consumes_adjacent_edges_in_order");
        var capped=New();for(ulong i=1;i<=64;i++)capped.ApplySourceOwnerProgress(Sample(i,origin));
        reject(()=>capped.ApplySourceOwnerProgress(Sample(65,origin)),"progress_65th_unconsumed_sample_refused");
        check(capped.ConfirmedSampleCount==64,"progress_bound_preserves_existing_samples");
        capped.Retire();check(capped.ConfirmedSampleCount==0&&capped.LastConfirmedProgress is null&&!capped.ApplySourceOwnerProgress(one),"progress_disconnect_discards_buffer_and_rejects_old_frames");
        var terminal=new SourceOwnerMotionTerminal(scope,1,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,one.Position,1,1);
        var terminalProbe=New();reject(()=>terminalProbe.ApplySourceOwnerTerminal(terminal),"progress_terminal_without_durable_sample_refused");
        terminalProbe.ApplySourceOwnerProgress(one);check(terminalProbe.ApplySourceOwnerTerminal(terminal),"progress_matching_terminal_after_commit_accepted");
        check(terminalProbe.Motion.Position==initial.Position&&!terminalProbe.SourceOwnerPresentationSettled&&terminalProbe.Motion.Moving,"progress_terminal_never_teleports_render_position");
        terminalProbe.AdvanceConfirmed(.125);check(terminalProbe.SourceOwnerPresentationSettled&&!terminalProbe.Motion.Moving,"progress_terminal_drains_confirmed_remainder_then_idle");
        var stopProbe=New();stopProbe.ApplySourceOwnerProgress(one);check(stopProbe.RequestStop()&&stopProbe.Motion.Moving,"progress_explicit_stop_does_not_preemptively_idle");
        stopProbe.AdvanceConfirmed(.125);check(stopProbe.Motion.Moving,"progress_stop_waits_for_actual_terminal_even_between_samples");
        var stopped=terminal with{Reason=SourceOwnerTerminalReason.ExplicitStopCommandConsumed};
        check(stopProbe.ApplySourceOwnerTerminal(stopped)&&!stopProbe.Motion.Moving,"progress_stop_idle_only_after_terminal_and_buffer");
        check(!terminalProbe.ApplySourceOwnerTerminal(terminal),"progress_terminal_replay_ignored");
    }
}
