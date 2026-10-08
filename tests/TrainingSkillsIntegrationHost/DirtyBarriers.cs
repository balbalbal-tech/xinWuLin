using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;

internal sealed partial class TrainingSkillsSuite
{
    private async Task<CombatSkillState> PassiveUntil(MergedHostWire c,Func<CombatSkillState,bool> predicate)
    {for(int i=0;i<100;i++){var s=await Passive(c);if(predicate(s))return s;await Task.Delay(40);}throw new TimeoutException("passive shared producer scheduler");}
    private async Task AssertReadOnlyTrainingBarrier(MergedHostFixture f,MergedHostWire c,StarterTrainingAttackRequest intent,uint id,string producer)
    {
        string held=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);int writes=0;bool isTrainingPacket=false;
        var oldFault=f.Host.Store.BeforeReplace;
        f.Host.Store.BeforeReplace=()=>{if(isTrainingPacket)writes++;oldFault?.Invoke();};
        f.Host.BeforeLifecycleTick=()=>isTrainingPacket=false;
        f.Host.BeforeHandle=packet=>isTrainingPacket=packet.Opcode is StarterTrainingOp.StateRequest or StarterTrainingOp.Attack or StarterStoryOp.StateRequest;
        try
        {
            var state=await Read<StarterTrainingReply>(c,StarterTrainingOp.StateRequest,new EmptyRequest());
            Check(!state.Accepted&&!state.Saved&&state.Code=="starter_existing_save_pending"&&state.State is null,producer+" dirty barrier prevents training capability creation");
            var attack=await Read<StarterTrainingReply>(c,StarterTrainingOp.Attack,intent);
            Check(!attack.Accepted&&!attack.Saved&&attack.Code=="starter_existing_save_pending",producer+" dirty barrier denies273 attack before mutation");
            var story=await StoryState(c);Check(!story.Accepted&&!story.Saved&&story.Code=="starter_existing_save_pending",producer+" dirty barrier also preserves preexisting story dispatch contract");
            Check(writes==0,producer+" blocked story/training requests never checkpoint another producer");
            Check(held==f.StateJson()&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),producer+" accepted unsaved prefix and old disk are unchanged by rejected273 requests");
            Check(f.Host.Store.State.AdventurePlayers[id].StarterTraining is{Hits.Count:0,Deaths.Count:0},producer+" dirty rejection grants no training hit death or reward");
        }
        finally{f.Host.BeforeHandle=null;f.Host.BeforeLifecycleTick=null;f.Host.Store.BeforeReplace=oldFault;}
    }
    private async Task ProbePassiveTrainingBarrier(MergedHostFixture f,MergedHostWire ordinary,MergedHostWire passive,uint ordinaryId,uint passiveId)
    {
        // This operator-only QA fixture arranges a source-regeneration deficit;
        // it never touches ordinary characterHP, position, task progress or EXP.
        await Mutate(f,passive,()=>{f.Host.Store.State.AdventurePlayers[passiveId].Hp=95;f.Host.Store.Save();});
        var before=await Passive(passive);var ordinaryMovement=await MergedHostFixture.State(ordinary);
        var passiveMovement=await MergedHostFixture.State(passive);var intent=TrainingIntent(await Training(ordinary));
        await f.Fault(passive,true);byte[] disk=File.ReadAllBytes(f.StoreFile);
        f.Clock.Advance(TimeSpan.FromSeconds(10));var unsaved=await PassiveUntil(passive,s=>s.Hp==100&&!s.Saved);
        Check(unsaved.LastHealFrame>before.LastHealFrame&&unsaved.LastHealFrame%180==0&&unsaved.PlayerRevision==before.PlayerRevision+1,"real shared180 frame applies and retains one unsaved passive HP revision");
        Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"failed passive shared frame keeps exact prior persisted snapshot");
        await AssertReadOnlyTrainingBarrier(f,ordinary,intent,ordinaryId,"passive");
        await f.Fault(passive,false);var recovered=await PassiveUntil(passive,s=>s.Saved&&s.Hp==100);
        var after=await MergedHostFixture.State(ordinary);var passiveAfter=await MergedHostFixture.State(passive);
        Check(after.PositionRevision==ordinaryMovement.PositionRevision&&after.Position==ordinaryMovement.Position,"foreign passive HP revision never advances training owner's position revision");
        Check(passiveAfter.Position==passiveMovement.Position&&passiveAfter.PositionRevision==recovered.PlayerRevision,"own passive HP revision synchronizes stopped movement without moving it");
        Check(recovered.PlayerRevision==unsaved.PlayerRevision&&recovered.Revision==unsaved.Revision&&recovered.GlobalRandomSeed==unsaved.GlobalRandomSeed,"passive recovery does not reapply HP or redraw RNG");
        Check((await Training(ordinary)).Targets.All(t=>t.Hp==30),"training capability can refresh after passive checkpoint recovery");
        Passed("passive-shared-frame-unsaved-prefix-readonly273-barrier-recovery-and-revision-isolation");
    }
    private async Task<ActiveSkillCastRequest> ProbeActiveTrainingBarrier(MergedHostFixture f,MergedHostWire ordinary,MergedHostWire active,uint ordinaryId,uint activeId)
    {
        var intent=TrainingIntent(await Training(ordinary));var cast=CastIntent(await Active(active)) with{RequestId="joint-active-pending-cold"};
        await f.Fault(active,true);byte[] disk=File.ReadAllBytes(f.StoreFile);
        var unsaved=await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,cast);
        Check(unsaved.Accepted&&!unsaved.Saved&&unsaved.State is{Gas:8,Target.Hp:71}&&unsaved.State.PendingCastId.Length>0,"actual active cast retains accepted debit and pending receipt under failed write");
        Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"failed active cast keeps prior disk before training requests");
        await AssertReadOnlyTrainingBarrier(f,ordinary,intent,ordinaryId,"active");
        string prefix=JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[activeId],BusinessStore.Json);
        await f.Fault(active,false);var recovered=await Until(active,s=>s.Saved&&s.PendingCastId.Length>0);
        Check(recovered.Gas==8&&recovered.Target!.Hp==71&&prefix==JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[activeId],BusinessStore.Json),"active pending prefix recovered unchanged before273 hits");
        Check((await Training(ordinary)).Targets.All(t=>t.Hp==30),"273 capability reacquires after active save recovery");
        Passed("active-accepted-unsaved-prefix-readonly273-barrier-and-recovery-with-pending-cast");
        return cast;
    }
}
