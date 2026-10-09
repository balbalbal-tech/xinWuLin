using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

internal sealed partial class TravelSuite
{
    private async Task<AdventureWorldState> CheckXuanmingWorld(Wire wire,string stage)
    {
        var world=(await wire.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();
        Check(world.GsMap==204&&world.ClientMap==10007&&world.Npcs.Count==3,"three real Shaolin World actors "+stage);
        Check(world.Npcs.Select(n=>n.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{FactionTravelContract.JingYuan,FactionTravelContract.XuanCi,XuanmingPresence.Key}),"finite original NPC identities "+stage);
        Check(world.Npcs.Single(n=>n.Key==XuanmingPresence.Key)==XuanmingPresence.Visible,"exact Xuanming display and false contact/interaction "+stage);
        if(stage=="arrival_far")Check(AdventureNavigation.Distance(world.Movement!.Position,XuanmingPresence.Visible.Position)>1,"arrival is not Xuanming contact witness");
        return world;
    }
    private async Task CheckXuanmingNearAndDenied(HostFixture fixture,Wire wire,bool quest283Enabled)
    {
        await fixture.Walk(wire,XuanmingPresence.Visible.Position);
        var world=await CheckXuanmingWorld(wire,"near_original_visual");
        Check(AdventureNavigation.Distance(world.Movement!.Position,XuanmingPresence.Visible.Position)<=.401,"actual wire movement reaches source visual point neighborhood");
        var movement=world.Movement??throw new InvalidOperationException("World movement is required");
        var state=await State(wire);byte[] disk=fixture.Disk;
        var denied=(await wire.Call(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=XuanmingPresence.Key,
            Generation=state.Generation,ExpectedPlayerRevision=state.PlayerRevision,MovementSession=state.MovementSession})).Json<FactionTravelReply>();
        Check(!denied.Accepted&&denied.Code=="invalid_request"&&denied.State?.Menu is null,"Xuanming cannot open travel despite nearby visual presence");
        Check(fixture.Disk.AsSpan().SequenceEqual(disk),"Xuanming refusal never mutates durable gameplay");
        if(!quest283Enabled)return;
        var quest=(await wire.Call(Quest283Op.StateRequest,new Quest283StateRequest())).Json<Quest283Reply>();
        Check(quest.Accepted&&quest.State?.Enabled==true,"real Quest283 registration enabled for wrong-target tests");
        var open=(await wire.Call(Quest283Op.Open,new Quest283OpenRequest{NpcKey=XuanmingPresence.Key,
            Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,
            ExpectedPositionRevision=movement.PositionRevision,MovementSession=state.MovementSession,MapEpoch=state.MapEpoch})).Json<Quest283Reply>();
        Check(!open.Accepted&&open.Code=="quest283_request_invalid"&&open.State is null,"Xuanming cannot mint Quest283 menu");
        Check(fixture.Disk.AsSpan().SequenceEqual(disk),"wrong Quest283 NPC Open leaves durable bytes unchanged");
        // Commit has no NPC field. It cannot encode Xuanming as a legal action,
        // nor can failed Open supply a server-owned Finish menu capability.
        var commit=new Quest283CommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=XuanmingPresence.Key,MenuToken=new('e',64),
            Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,
            ExpectedPositionRevision=movement.PositionRevision,MovementSession=state.MovementSession,MapEpoch=state.MapEpoch};
        var badAction=(await wire.Call(Quest283Op.Commit,commit)).Json<Quest283Reply>();
        Check(!badAction.Accepted&&badAction.Code=="quest283_request_invalid"&&badAction.State is null,"Xuanming is not a Quest283 Commit action");
        Check(fixture.Disk.AsSpan().SequenceEqual(disk),"invalid Xuanming Commit leaves durable bytes unchanged");
        var noMenu=(await wire.Call(Quest283Op.Commit,commit with{OperationId=Guid.NewGuid().ToString("N"),Action=Quest283Contract.Finish})).Json<Quest283Reply>();
        Check(!noMenu.Accepted&&noMenu.Code=="quest283_menu_stale","refused Xuanming Open cannot authorize a Finish Commit");
        Check(fixture.Disk.AsSpan().SequenceEqual(disk),"unauthorized Finish Commit leaves durable bytes unchanged");
    }
}
