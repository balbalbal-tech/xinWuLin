using Jianxia2.Shared;

internal sealed partial class RecoverySuite
{
    private async Task<OrdinaryCombatLearnRequest> OpenLesson(Wire wire,int? skill)
    {
        var state=(await wire.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
        var reply=(await wire.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill,Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision})).Json<OrdinaryCombatReply>();
        Check(reply.Accepted&&reply.State!.CanLearn,"actual contact lesson opens:"+skill+":"+reply.Code);var s=reply.State!;
        return new(){RequestId=Guid.NewGuid().ToString("N"),LessonSkillId=skill,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,
            LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision};
    }
    private async Task Lessons()
    {
        byte[] first;long learnedAt;
        await using(var f=New("learn35"))
        {
            await f.Host.StartAsync();await using var wire=await f.Login();await f.WalkNpc(wire,"martial-teacher");
            var learned=(await wire.Call(OrdinaryCombatOp.Learn,await OpenLesson(wire,null))).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.Saved&&learned.State!.Learned.Select(x=>x.Id).SequenceEqual(new[]{35}),"real source35 lesson after actual282");
            Check(!f.Host.UnpublishedRecoveryRequired,"healthy35 host still live");first=f.Disk;learnedAt=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        }
        foreach(string branch in new[]{"normal","before","after"})
        {
            var f=New("learn36-"+branch,first,learnedAt);await f.Host.StartAsync();byte[]? durable=null;
            await using(var wire=await f.Login())
            {
                var intent=await OpenLesson(wire,36);string old=f.Live;
                if(branch=="before")await f.Gate(wire,()=>f.Host.Store.BeforeReplace=()=>throw new IOException("gs36_definite_pre_replace"));
                if(branch=="after")await f.Gate(wire,()=>f.Host.Store.AfterSecondLessonReplace=()=>throw new IOException("gs36_after_replace"));
                var packet=await wire.Call(OrdinaryCombatOp.Learn,intent);
                if(branch=="after")
                {
                    ColdError(packet,"actual36 correlated reply");durable=f.Disk;
                    Check(f.Host.UnpublishedRecoveryRequired&&f.Host.Store.SecondLessonUnpublished&&f.Live==old,"actual36 old memory retained and fatal gate latched");
                    Check(!f.Host.Store.State.ActiveSkills[id].Learned.ContainsKey(36),"live owner not partially promoted");
                    ColdError(await wire.Call(OrdinaryCombatOp.Learn,intent),"actual36 exact request cannot replay stale memory");
                    ColdError(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest()),"actual36 stale skill read blocked");
                }
                else
                {
                    if(branch=="before")
                    {
                        var rejected=packet.Json<OrdinaryCombatReply>();Check(!rejected.Accepted&&!f.Host.UnpublishedRecoveryRequired&&f.Live==old,"gs36 definite pre-replace rejected without fatal latch");
                        await f.Gate(wire,()=>f.Host.Store.BeforeReplace=null);packet=await wire.Call(OrdinaryCombatOp.Learn,intent);
                    }
                    var learned=packet.Json<OrdinaryCombatReply>();
                    Check(learned.Accepted&&learned.Saved&&learned.State!.Learned.Select(x=>x.Id).SequenceEqual(new[]{35,36}),"gs36 healthy inline publish and dirty retry "+branch+":"+learned.Code);
                    Check(!f.Host.UnpublishedRecoveryRequired&&!f.Host.Store.SecondLessonUnpublished,"temporary second marker not permanently latched "+branch);
                    var replay=(await wire.Call(OrdinaryCombatOp.Learn,intent)).Json<OrdinaryCombatReply>();Check(replay.Accepted&&replay.WasReplay,"actual36 exact replay "+branch);
                    if(branch=="normal")await HealthyWholeCast(f,wire);
                }
            }
            if(branch=="after")
            {
                await FaultDispose(f);Check(durable!.SequenceEqual(f.Disk),"actual36 disconnect/dispose preserves durable lesson");
                await using var cold=New("learn36-cold",durable,learnedAt);await cold.Host.StartAsync();await using var w=await cold.Login();
                Check((await w.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>().Learned.Select(x=>x.Id).SequenceEqual(new[]{35,36}),"actual36 cold restart owns exactly both lessons");
            }
            else await f.DisposeAsync();
        }
        await RetainedRetryBoundary(first,learnedAt);
    }
    private async Task HealthyWholeCast(HostFixture f,Wire wire)
    {
        var state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
        await f.Walk(wire,state.Target!.Position);
        state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();var target=state.Target!;
        var cast=(await wire.Call(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CasterGeneration=state.Generation,CastSequence=state.NextCastSequence,ExpectedRevision=state.Revision,
            SkillId=36,SkillLevel=1,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,
            MovementSession=state.MovementSession,PositionRevision=state.PositionRevision})).Json<ActiveSkillReply>();
        Check(cast.Accepted&&cast.Saved,"healthy actual36 whole cast accepted:"+cast.Code);
        f.Clock.Advance(600);await Task.Delay(260);
        state=(await wire.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
        Check(state.Saved&&state.PendingCastId==""&&!f.Host.UnpublishedRecoveryRequired,"whole root/child scheduler normal inline publication not latched");
        Check(!f.Host.Store.WholeTransitionUnpublished,"healthy whole publication cleared transient marker");
    }
}
