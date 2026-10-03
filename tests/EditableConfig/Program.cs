using Jianxia2.Server;
using Jianxia2.Shared;

// The Python runner builds this against a named archived server/shared commit,
// not a concurrently changing worktree. Both fixtures use fresh private saves.
if(args.Length!=3)throw new ArgumentException("Expected repository asset root, original data, edited data");
string root=Path.GetFullPath(args[0]),baseline=Path.GetFullPath(args[1]),edited=Path.GetFullPath(args[2]);
Fixture NewFixture(string data)=>new(){ConfigureOptions=o=>o with{UnityRuntime=true,UnityDataDirectory=data,CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json")}};
PlayerState Own(WorldSnapshot snapshot)=>snapshot.Players.Single(p=>p.Id==snapshot.SelfId);
QuestRequest Quest(string action,uint npc,string token="")=>new(){QuestId="1201",Action=action,NpcId=npc,DialogueToken=token};

await using(var f=NewFixture(baseline))
{
    await f.Start();await using var peer=await f.Peer();await peer.Register("csv_original");uint id=await peer.Create("OriginalCsvProof");
    var snapshot=await peer.Select(id);var own=Own(snapshot);var npc=snapshot.Npcs.Single(n=>n.Id==13154);
    Check.Equal("少林方丈玄慈",npc.Name,"baseline NPC name");Check.Equal(1f,npc.InteractionRadius,"baseline radius");
    Check.Equal(180f,npc.HeadingDegrees,"baseline heading");Check.Equal(-23.374500274658203f,npc.Position.X,"baseline position");
    Check.Equal("戒刀",own.Inventory.Single().Name,"baseline item name");Check.Equal(1,own.Inventory.Single().RequiredLevel,"baseline item requirement");
    Check.Equal(70,own.Quests.Single(q=>q.NativeQuestId==1201).RewardExperience,"baseline Exp70");
    Check.Error(await peer.Action(Op.Interact,new InteractRequest{NpcId=13154}),"out_of_range","baseline radius prevents interaction from birth");
    Check.Success(await peer.Action(Op.Equip,new EquipRequest{InstanceId=own.Inventory.Single().InstanceId}),"baseline level1 weapon can equip");
    Console.WriteLine("PASS source-only fixture: original values and original interaction/equipment authority");
}

await using(var f=NewFixture(edited))
{
    await f.Start();uint id;
    await using(var peer=await f.Peer())
    {
        await peer.Register("csv_edited");id=await peer.Create("EditedCsvProof");
        var snapshot=await peer.Select(id);var own=Own(snapshot);var npc=snapshot.Npcs.Single(n=>n.Id==13154);
        Check.Equal("配置验证方丈",npc.Name,"CSV NPC name appears over real TCP");Check.Equal(8f,npc.InteractionRadius,"CSV interaction radius reaches runtime");
        Check.Equal(-23.25f,npc.Position.X,"CSV X reaches runtime without projection");Check.Equal(91.5f,npc.HeadingDegrees,"CSV heading reaches runtime");
        Check.Equal((uint)13154,npc.SourceSpawnId,"original spawn ID retained");Check.Equal((uint)1001,npc.SourceEntryId,"original prototype ID retained");
        Check.Equal("配置验证戒刀",own.Inventory.Single().Name,"CSV item name reaches inventory");Check.Equal(2,own.Inventory.Single().RequiredLevel,"CSV item requirement reaches inventory");
        Check.Error(await peer.Action(Op.Equip,new EquipRequest{InstanceId=own.Inventory.Single().InstanceId}),"level_required","CSV level2 requirement changes server authority");
        var q=own.Quests.Single(q=>q.NativeQuestId==1201);Check.Equal("配置验证任务",q.Name,"CSV quest name reaches runtime");Check.Equal(77,q.RewardExperience,"CSV NEW Exp77 visible");
        var third=own.Quests.Single(q=>q.NativeQuestId==1203);Check.Equal("native_condition_8_unresolved",third.BlockedReason,"condition8 remains blocked");
        Check.Equal(0,own.Skills.Count,"display edits do not invent a skill host");
        var dialogue=await peer.Request(Op.Interact,new InteractRequest{NpcId=13154});
        Check.Equal(Op.NpcDialogue,dialogue.Opcode,"CSV radius enables actual interaction from unchanged birth");
        Check.Equal("配置验证方丈",dialogue.Json<NpcDialogue>().Title,"CSV name reaches actual dialogue");
        Check.Success(await peer.Action(Op.Quest,Quest("accept",13154)),"CSV radius permits server acceptance");
        var verifier=snapshot.Npcs.Single(n=>n.Id==13420).Position;
        Check.Success(await peer.Action(Op.Move,new MoveRequest{Target=verifier}),"walk unchanged original navigation to original verifier");
        await peer.Fresh(s=>Own(s).Position==verifier&&!Own(s).Moving,8000);
        var finish=(await peer.Request(Op.Interact,new InteractRequest{NpcId=13420})).Json<NpcDialogue>();
        Check.Equal((uint)1201200,finish.Lines.Single().Id,"original dialogue preserved");
        Check.Success(await peer.Action(Op.Quest,Quest("talk",13420,finish.DialogueToken)),"original token-bound completion");
        Check.Success(await peer.Action(Op.Quest,Quest("claim",13420)),"claim compiled NEW reward through server");
        Check.Equal(77L,Own(await peer.Fresh()).NativeExperience,"CSV reward changes actual durable experience ledger");
        Check.Error(await peer.Action(Op.Quest,Quest("claim",13420)),"quest_already_claimed","edited reward still exactly once");
    }
    await f.Restart();
    await using(var peer=await f.Peer())
    {
        var login=(await peer.Request(Op.AuthLogin,new AuthRequest{Username="csv_edited",Password=Fixture.Password})).Json<AuthResult>();
        Check.True(login.Success,"compiled data restart login");var own=Own(await peer.Select(id));
        Check.Equal(77L,own.NativeExperience,"NEW configured Exp77 persists through actual restart");
        Check.True(own.Quests.Single(q=>q.NativeQuestId==1201).Claimed,"claim marker persists with configured reward");
        Check.Equal("配置验证戒刀",own.Inventory.Single().Name,"configured inventory persists");
    }
    Console.WriteLine("PASS edited-CSV fixture: names, position, range authority, equipment requirement, reward claim and restart");
}
Console.WriteLine($"RESULT 2/2 scenarios, {Check.Assertions} assertions");
