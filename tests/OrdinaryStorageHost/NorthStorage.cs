using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private void CheckNorthMenu(StarterStoryReply reply)
    {
        var menu=reply.Menu!;
        Check(reply.Accepted&&menu.NpcKey==OrdinaryStorageNpcIdentity.NorthKey&&menu.SourceSpawnId==24852&&menu.SourceEntryId==2319,"north menu complete identity");
        Check(menu.Tasks.All(t=>t.FromNpcKey!=menu.NpcKey&&t.ToNpcKey!=menu.NpcKey&&!t.CanAccept&&!t.CanFinish),"north service has no synthetic quest or aliased task endpoint");
        bool Decode(StarterStoryReply r)=>StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(r)),out _);
        Check(Decode(reply),"exact north menu accepted by production client");
        Check(!Decode(reply with{Menu=menu with{SourceSpawnId=24881}}),"north menu cannot borrow west spawnId");
        Check(!Decode(reply with{Menu=menu with{SourceEntryId=2318}}),"north menu cannot borrow west entryId");
    }
    private async Task NorthWorldContract(TrainingHostFixture fixture,TrainingHostWire client,string gender,bool enabled)
    {
        var world=await TrainingHostFixture.World(client);
        Check(world.Npcs.Count==(enabled?17:15),"finite normal world count with storage mode:"+enabled);
        Check(world.Npcs.Count(n=>n.Key==OrdinaryStorageNpcIdentity.NorthKey)==(enabled?1:0),"north only when actual storage service enabled");
        Check(!world.Npcs.Any(n=>n.Key==(gender=="female"?"mens-clothing":"womens-clothing")),"gender shop policy preserved");
        Check(WireJson.Encode(world).Length<FrameCodec.MaxPayload,"17 NPC snapshot remains within existing wire byte budget");
        bool Decode(AdventureWorldState w)=>AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(w)),out _);
        Check(Decode(world),"production world accepted");
        await EastWorldContract(fixture,client,world,enabled);
        // Existing base-five validation previously admitted renamed/re-keyed actors.
        // Both15 and16 snapshots must reject complete-identity corruption.
        foreach(var bounded in enabled?new[]{world,world with{Npcs=world.Npcs.Where(n=>n.Key!=OrdinaryStorageNpcIdentity.EastKey).ToArray()},world with{Npcs=world.Npcs.Where(n=>n.Key!=OrdinaryStorageNpcIdentity.NorthKey&&n.Key!=OrdinaryStorageNpcIdentity.EastKey).ToArray()}}:new[]{world})
        {
            var basics=bounded.Npcs.Where(n=>n.Key is "yesou" or "weapons" or "wang-ye-wei" or "xia-jie" or "li-feng-shou").ToArray();
            Check(basics.Length==5&&Decode(bounded),"base-five exact identities valid in count"+bounded.Npcs.Count);
            foreach(var original in basics)
            {
                var other=basics.First(n=>n.Key!=original.Key);
                AdventureWorldState Changed(AdventureVisibleNpc altered)=>bounded with{Npcs=bounded.Npcs.Select(n=>n.Key==original.Key?altered:n).ToArray()};
                Check(!Decode(Changed(original with{Key="unknown-"+original.Key})),"base unknown key rejected:"+bounded.Npcs.Count+":"+original.Key);
                Check(!Decode(Changed(original with{Name="错误"+original.Name})),"base unknown name rejected:"+bounded.Npcs.Count+":"+original.Key);
                Check(!Decode(Changed(original with{ModelResource=other.ModelResource})),"base mismatched model rejected:"+bounded.Npcs.Count+":"+original.Key);
                Check(!Decode(Changed(original with{ModelResource=other.ModelResource,Position=other.Position,HeadingDegrees=other.HeadingDegrees})),"base cannot borrow another valid model/anchor:"+bounded.Npcs.Count+":"+original.Key);
            }
        }
        if(!enabled)
        {
            var state=await StoryState(client);
            await Reject(fixture,client,StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey=OrdinaryStorageNpcIdentity.NorthKey,ExpectedRevision=state.State!.Revision},"starter_npc_unsupported");
            return;
        }
        var north=world.Npcs.Single(n=>n.Key==OrdinaryStorageNpcIdentity.NorthKey);
        var west=world.Npcs.Single(n=>n.Key==OrdinaryStorageNpcIdentity.WestKey);
        Check(OrdinaryStorageNpcIdentity.IsNorthDisplay(north)&&north.InteractionImplemented,"exact north identity and service interaction");
        Check(north.ModelResource==west.ModelResource&&StarterTownNpcAssets.SourceSpawnId(north)==24852&&StarterTownNpcAssets.SourceSpawnId(west)==24881,"same model retains two distinct source spawn identities");
        Check(fixture.Navigation.TryPlan(AdventureNavigation.NewSpawn,north.Position.X,north.Position.Z,out var plan,out var code)&&plan is not null,"real bounded native navigation plan to north:"+code);
        AdventureWorldState Replace(AdventureVisibleNpc value)=>world with{Npcs=world.Npcs.Select(n=>n.Key==north.Key?value:n).ToArray()};
        Check(!Decode(world with{Npcs=world.Npcs.Append(north with{Key="unknown18"}).ToArray()}),"eighteenth NPC rejected");
        Check(!Decode(Replace(north with{Key="unknown-north"})),"unregistered north identity rejected");
        Check(!Decode(Replace(north with{Key=west.Key})),"duplicate keeper key rejected");
        Check(!Decode(Replace(north with{Name=west.Name})),"wrong north display name rejected");
        Check(!Decode(Replace(north with{Position=west.Position})),"wrong north display anchor rejected");
        Check(!Decode(Replace(north with{ModelResource="npc_10115"})),"wrong north model rejected");
        Check(!Decode(Replace(north with{HeadingDegrees=270})),"wrong north heading rejected");
        Check(Decode(world with{Npcs=world.Npcs.Where(n=>n.Key!=north.Key&&n.Key!=OrdinaryStorageNpcIdentity.EastKey).ToArray()}),"existing15 NPC wire remains accepted");
    }
}
