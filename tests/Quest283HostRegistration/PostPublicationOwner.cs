using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task ActualIdleWholeContext(HostFixture f,Wire w)
    {
        await Learn(f,w,35);await Learn(f,w,36);
        var s=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();var dead=s.RabbitTargets.First(t=>t.Hp==0);
        await f.Walk(w,dead.Position);s=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();dead=s.RabbitTargets.Single(t=>t.EntityId==dead.EntityId);
        var r=(await w.Call(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CasterGeneration=s.Generation,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,
            SkillId=36,SkillLevel=1,TargetId=dead.EntityId,TargetGeneration=dead.Generation,TargetRevision=dead.Revision,RabbitTarget=dead.RabbitTarget,
            MovementSession=s.MovementSession,PositionRevision=s.PositionRevision})).Json<ActiveSkillReply>();
        Check(!r.Accepted&&r.Code=="active_target_dead"&&f.Host.ActiveSkills!.HasWholeProposalContext(id)&&f.Host.ActiveSkills.TravelIdle(id),
            "actual learned35/36 and existing dead-target denial establish idle runtime context without synthetic skill or resurrection");
    }
    private async Task PostPublicationOwner()
    {
        List<bool> protectedCases=[];
        foreach(bool finish in new[]{false,true})foreach(int expireRead in new[]{1,2,3})
        {
            await using var f=New("post-publication-owner-"+finish+"-read"+expireRead);await f.Host.StartAsync();Wire w=await f.Login();await using var control=await Wire.Connect(f.Host.Port);
            var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                await Ready(w);await ActualIdleWholeContext(f,w);await f.WalkNpc(w,"yesou");
                if(finish){var accepted=await Quest(f,w,Quest283Action.Accept);Check(accepted.Result.Accepted,"post-owner finish actual accept");w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");}
                var intent=await OpenIntent(f,w,finish?"xuan-ci":"yesou");string rpc=Guid.NewGuid().ToString("N");int expiryReads=0,publicationReads=0;bool published=false;
                bool IsPublished()=>!f.Host.Store.WholeTransitionUnpublished&&new[]{f.Host.Store.State.AdventurePlayers[id].Quest283?.Acceptance,f.Host.Store.State.AdventurePlayers[id].Quest283?.Completion}
                    .Any(q=>q?.Data.Request.RequestId==intent.OperationId);
                await f.Gate(control,()=>
                {
                    f.Clock.BeforeUtcRead=()=>{if(!IsPublished()||++publicationReads!=expireRead)return;f.Clock.BeforeUtcRead=null;expiryReads++;f.Clock.Advance(2*60*60*1000+1);};
                    f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);};
                });
                await w.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="quest283-old-queued-state"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await w.SendOnly(Quest283Op.Commit,intent with{RequestId=rpc});
                for(int i=0;i<100&&!published;i++){await f.Gate(control,()=>published=IsPublished());if(!published)await Task.Delay(10);}
                Check(published&&expiryReads==1&&!f.Host.UnpublishedRecoveryRequired,"ticket expires strictly after canonical successful publication, not inside final transaction fence");
                byte[] disk=f.Disk;release.TrySetResult();var reply=(await w.Receive(rpc)).Json<Quest283Reply>();
                bool actorFree=!reply.Accepted&&reply.State is null&&reply.Code=="not_selected"&&reply.OperationId==intent.OperationId;
                bool leaked=w.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="quest283-old-queued-state");
                bool retired=f.Host.ActiveSkills?.HasWholeProposalContext(id)!=true;
                Console.WriteLine("OWNER_POSTPUBLICATION finish="+finish+" utcRead="+expireRead+" oldQueuedStateLeaked="+leaked+" actorFree="+actorFree+" accepted="+reply.Accepted+" hasState="+(reply.State is not null)+" idleRetired="+retired+" hostFatal="+f.Host.UnpublishedRecoveryRequired);
                protectedCases.Add(!leaked&&retired&&actorFree);f.Host.AfterOutboundCheckForTest=null;
                var follow=(await w.Call(Quest283Op.StateRequest,new Quest283StateRequest())).Json<Quest283Reply>();
                Check(!follow.Accepted&&follow.State is null&&follow.Code=="session_expired_or_revoked","retired expired peer receives explicit actor-free refusal instead of silent waiting");
                await using var current=await f.Login();await Ready(current);var state=await QuestState(current);
                Check((finish?state.CompletionOperationId:state.AcceptanceOperationId)==intent.OperationId,"fresh authenticated selection observes already committed operation");
                Check(f.Disk.SequenceEqual(disk),"single-peer retirement and new selection do not overwrite durable result");
            }
            finally{f.Clock.BeforeUtcRead=null;release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;await w.DisposeAsync();}
        }
        Check(protectedCases.All(x=>x),"postpublication UTC reads1-2-3 never emit expired owner state or old queued frames");
    }
}
