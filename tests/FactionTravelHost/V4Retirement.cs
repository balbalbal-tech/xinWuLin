using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
internal sealed partial class TravelSuite
{
    private async Task PrepareRealIdleWholeContext(HostFixture f,Wire w)
    {
        await f.WalkNpc(w,"martial-teacher");
        foreach(int skill in new[]{35,36})
        {
            var state=(await w.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
            var opened=(await w.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill==35?null:skill,Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision})).Json<OrdinaryCombatReply>();
            Check(opened.Accepted,"v4 actual lesson menu "+skill);var s=opened.State!;
            var learned=(await w.Call(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{LessonSkillId=skill==35?null:skill,Generation=s.Generation,MovementSession=s.MovementSession,
                PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision})).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.Saved,"v4 actual learned skill "+skill);
        }
        var active=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();var dead=active.RabbitTargets.First(t=>t.Hp==0);
        await f.Walk(w,dead.Position);active=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();dead=active.RabbitTargets.Single(t=>t.EntityId==dead.EntityId);
        var denied=(await w.Call(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CasterGeneration=active.Generation,CastSequence=active.NextCastSequence,ExpectedRevision=active.Revision,
            SkillId=36,SkillLevel=1,TargetId=dead.EntityId,TargetGeneration=dead.Generation,TargetRevision=dead.Revision,RabbitTarget=dead.RabbitTarget,
            MovementSession=active.MovementSession,PositionRevision=active.PositionRevision})).Json<ActiveSkillReply>();
        Check(!denied.Accepted&&denied.Code=="active_target_dead"&&f.Host.ActiveSkills!.HasWholeProposalContext(id)&&f.Host.ActiveSkills.TravelIdle(id),
            "v4 existing dead rabbit rejection creates actual idle whole runtime context without resurrecting target or injecting skill");
    }
    private async Task PostPublicationExpiry()
    {
        foreach(bool returnLeg in new[]{false,true})
        {
            await using var f=New("v4-published-expiry-"+returnLeg);await f.Host.StartAsync();Wire w=await f.Login();
            await using var control=await Wire.Connect(f.Host.Port); // unauthenticated Ping only; cannot expire a gameplay identity
            var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                await Ready(w);await PrepareRealIdleWholeContext(f,w);await f.WalkNpc(w,FactionTravelContract.Guide);
                var q=await Open(w,FactionTravelContract.Guide);
                if(returnLeg)
                {
                    Check((await w.Call(FactionTravelOp.Commit,q)).Json<FactionTravelReply>().Accepted,"v4 return setup real departure");
                    var next=await Resume(f,q.OperationId);await w.DisposeAsync();w=next;var state=await State(w);
                    q=new(){OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,
                        ExpectedPlayerRevision=state.PlayerRevision,MovementSession=state.MovementSession,MenuToken=state.MapLoadToken};
                }
                int readsAfterPublication=0;bool completed=false,retired=false;
                await f.Gate(control,()=>
                {
                    f.Clock.BeforeUtcRead=()=>
                    {
                        if(f.Host.Store.WholeTransitionUnpublished||FactionTravelPolicy.Last(f.Host.Store.State.AdventurePlayers[id])?.Data.Request.OperationId!=q.OperationId)return;
                        // Canonical position/journal is still BEFORE during every transaction fence.
                        // This is the first clock read only AFTER complete durable publication.
                        f.Clock.BeforeUtcRead=null;readsAfterPublication++;f.Clock.Advance(2*60*60*1000+1);
                    };
                    f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);};
                });
                await w.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="v4-queued-old-state"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await w.SendOnly(FactionTravelOp.Commit,q with{RequestId="v4-post-publication-commit"});
                for(int n=0;n<100&&!completed;n++)
                {
                    await f.Gate(control,()=>{completed=FactionTravelPolicy.Last(f.Host.Store.State.AdventurePlayers[id])?.Data.Request.OperationId==q.OperationId;
                        retired=!f.Host.ActiveSkills!.HasWholeProposalContext(id);});
                    if(!completed)await Task.Delay(10);
                }
                Check(completed&&readsAfterPublication==1&&!f.Host.UnpublishedRecoveryRequired,"v4 expiry is after complete successful publication, not a final-fence failure");
                int destination=returnLeg?100:204;Membership(f,destination,"v4 expiry durable destination");
                var durable=f.Disk;release.TrySetResult();var reply=(await w.Receive("v4-post-publication-commit")).Json<FactionTravelReply>();
                Check(!reply.Accepted&&reply.State is null&&reply.Code=="not_selected","v4 expired owner only receives actor-free response without assuming uncommitted");
                bool leaked=w.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="v4-queued-old-state");
                Console.WriteLine($"OBSERVE post-publication expiry return={returnLeg}: oldQueuedStateLeaked={leaked}, idleWholeContextRetired={retired}, fatal={f.Host.UnpublishedRecoveryRequired}");
                Check(!leaked&&retired,"v4 successful commit always retires old peer queue and idle whole context despite expired owner");
                f.Host.AfterOutboundCheckForTest=null;
                await using var login=await f.Login();var current=await State(login,q.OperationId);
                Check(current.QueriedOperationCommitted&&current.GsMap==destination&&current.Phase=="loading","v4 fresh normal login discovers already committed operation and durable destination");
                Check(durable.SequenceEqual(f.Disk),"v4 expired peer cleanup and fresh selection cannot overwrite successful durable travel");
                Membership(f,destination,"v4 fresh login destination");
            }
            finally{f.Clock.BeforeUtcRead=null;release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;await w.DisposeAsync();}
        }
    }
}
