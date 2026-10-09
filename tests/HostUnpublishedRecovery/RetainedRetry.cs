using Jianxia2.Shared;

internal sealed partial class RecoverySuite
{
    private async Task RetainedRetryBoundary(byte[] first,long learnedAt)
    {
        var f=New("retained-whole-retry",first,learnedAt);await f.Host.StartAsync();byte[] durable;
        await using(var wire=await f.Login())
        {
            var learned=(await wire.Call(OrdinaryCombatOp.Learn,await OpenLesson(wire,36))).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.Saved,"retained branch actual36 learned");
            var state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
            // The genuine completed282 input has no living rabbits. A real,
            // rejected request to an existing dead rabbit still selects the host's
            // existing whole-session mode before target validation. No resurrection
            // or persisted fixture mutation is used. The following real practice
            // cast then exercises the SAME retained whole retry owner/scheduler.
            ActiveSkillCastRequest Intent(ActiveSkillState current,ActiveSkillTarget target)=>new(){CasterGeneration=current.Generation,CastSequence=current.NextCastSequence,ExpectedRevision=current.Revision,
                SkillId=36,SkillLevel=1,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,RabbitTarget=target.RabbitTarget,
                MovementSession=current.MovementSession,PositionRevision=current.PositionRevision};
            var dead=state.RabbitTargets.First(t=>t.Hp==0);await f.Walk(wire,dead.Position);
            state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();dead=state.RabbitTargets.Single(t=>t.EntityId==dead.EntityId);
            var denied=(await wire.Call(ActiveSkillOp.Cast,Intent(state,dead))).Json<ActiveSkillReply>();
            Check(!denied.Accepted&&denied.Code=="active_target_dead"&&f.Host.ActiveSkills!.HasWholeProposalContext(id),"actual dead-target denial selects existing whole session without granting a cast");
            state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();await f.Walk(wire,state.Target!.Position);
            state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
            var cast=(await wire.Call(ActiveSkillOp.Cast,Intent(state,state.Target!))).Json<ActiveSkillReply>();
            Check(cast.Accepted&&cast.Saved,"retained branch actual practice whole cast:"+cast.Code);
            var retained=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            await f.Gate(wire,()=>
            {
                f.Host.Store.BeforeReplace=()=>throw new IOException("retained_root_pre_replace");
                f.Host.AfterLifecycleTickBoundaryForTest=()=>{if(f.Host.ActiveSkills!.RetainedWholeProposal is not null)retained.TrySetResult();};
            });
            f.Clock.Advance(300);await retained.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Check(!f.Host.UnpublishedRecoveryRequired&&!f.Host.Store.WholeTransitionUnpublished,"definite impact failure retained without fatal mode");
            string old=f.Live;byte[] before=f.Disk;
            var boundary=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);int afterReplaceCalls=0;
            await f.Gate(wire,()=>
            {
                f.Host.Store.BeforeReplace=null;
                f.Host.Store.AfterWholeTransitionReplace=()=>{afterReplaceCalls++;throw new IOException("retained_retry_after_replace");};
                f.Host.AfterLifecycleTickBoundaryForTest=()=>
                {
                    if(!f.Host.Store.WholeTransitionUnpublished)return;
                    // Read at this SAME tick boundary, before another request or
                    // the next 100ms tick can accidentally latch recovery for us.
                    boundary.TrySetResult(f.Host.UnpublishedRecoveryRequired);
                };
            });
            bool latchedAtBoundary=await boundary.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Check(afterReplaceCalls==1&&latchedAtBoundary,"retained retry false-continue latches at same tick boundary");
            durable=f.Disk;Check(old==f.Live&&!before.SequenceEqual(durable),"retained retry leaves old diagnostic memory and complete durable after");
            ColdError(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest()),"retained fault explicit response");
            f.Host.AfterLifecycleTickBoundaryForTest=null;
        }
        await FaultDispose(f);Check(durable.SequenceEqual(f.Disk),"retained fault no shutdown rollback");
        Console.WriteLine("PASS retained whole retry after-replace early-continue boundary");
    }
}
