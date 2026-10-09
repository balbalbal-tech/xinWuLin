using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private void CheckEastMenu(StarterStoryReply reply)
    {
        var menu=reply.Menu!;
        Check(reply.Accepted&&menu.NpcKey==OrdinaryStorageNpcIdentity.EastKey&&menu.SourceSpawnId==24866&&menu.SourceEntryId==1445,"east menu complete identity");
        Check(menu.Tasks.All(t=>t.FromNpcKey!=menu.NpcKey&&t.ToNpcKey!=menu.NpcKey&&!t.CanAccept&&!t.CanFinish),"east service cannot alias a quest endpoint");
        bool Decode(StarterStoryReply r)=>StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(r)),out _);
        Check(Decode(reply),"exact east menu accepted by production client");
        foreach(uint id in new uint[]{24881,24852})Check(!Decode(reply with{Menu=menu with{SourceSpawnId=id}}),"east cannot borrow keeper spawn:"+id);
        foreach(uint id in new uint[]{2318,2319})Check(!Decode(reply with{Menu=menu with{SourceEntryId=id}}),"east cannot borrow keeper entry:"+id);
    }
    private async Task EastWorldContract(TrainingHostFixture fixture,TrainingHostWire client,AdventureWorldState world,bool enabled)
    {
        Check(world.Npcs.Count(n=>n.Key==OrdinaryStorageNpcIdentity.EastKey)==(enabled?1:0),"east only with real storage service");
        var story=await StoryState(client);
        if(!enabled)
        {
            await Reject(fixture,client,StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey=OrdinaryStorageNpcIdentity.EastKey,ExpectedRevision=story.State!.Revision},"starter_npc_unsupported");
            return;
        }
        var east=world.Npcs.Single(n=>n.Key==OrdinaryStorageNpcIdentity.EastKey);
        Check(OrdinaryStorageNpcIdentity.IsEastDisplay(east)&&east.InteractionImplemented,"east exact tuple and service capability");
        Check(world.Npcs.Where(n=>OrdinaryStorageNpcIdentity.IsKeeperKey(n.Key)).Select(StarterTownNpcAssets.SourceSpawnId).Order().SequenceEqual(new uint[]{24852,24866,24881}),"three same-model keepers retain distinct identities");
        Check(fixture.Navigation.TryPlan(AdventureNavigation.NewSpawn,east.Position.X,east.Position.Z,out var plan,out var code)&&plan is not null,"native bounded path to east:"+code);
        Check(!east.CanContact,"remote east remains out of contact before genuine walking");
        await Reject(fixture,client,StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey=east.Key,ExpectedRevision=story.State!.Revision},"starter_npc_contact_required");
        bool Decode(AdventureWorldState w)=>AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(w)),out _);
        AdventureWorldState Replace(AdventureVisibleNpc n)=>world with{Npcs=world.Npcs.Select(x=>x.Key==east.Key?n:x).ToArray()};
        foreach(var wrong in new[]{east with{Key="unknown-east"},east with{Name="物品保管人"},east with{ModelResource="npc_10115"},east with{Position=OrdinaryStorageNpcIdentity.NorthPosition},east with{HeadingDegrees=270},east with{Key=OrdinaryStorageNpcIdentity.NorthKey}})
            Check(!Decode(Replace(wrong)),"east malformed or borrowed identity rejected");
        Check(Decode(world with{Npcs=world.Npcs.Where(n=>n.Key!=east.Key).ToArray()}),"prior16 north world remains compatible");
        Check(Decode(world with{Npcs=world.Npcs.Where(n=>n.Key!=east.Key&&n.Key!=OrdinaryStorageNpcIdentity.NorthKey).ToArray()}),"prior15 world remains compatible");
        Check(!Decode(world with{Npcs=world.Npcs.Append(east with{Key="unknown18"}).ToArray()}),"hard18th NPC rejection");
    }
}
