using System.Text.Json;
using Jianxia2.Server;
using Jianxia2.Shared;

var root=Path.GetFullPath(args.FirstOrDefault()??".");
var cases=new (string Name,Func<Task> Run)[]{("native source population, creation, authority and restart",NativePopulation),("native strict configuration and save separation",StrictConfiguration),("native quest source dialogue, authority and durable claims",()=>NativeQuestTests.DialogueAndClaims(root)),("native quest storage failure rollback",()=>NativeQuestTests.StorageRollback(root)),("native quest Exp overflow rollback",()=>NativeQuestTests.ExperienceOverflow(root))};
int failed=0;
foreach(var test in cases){try{await test.Run();Console.WriteLine("PASS "+test.Name);}catch(Exception ex){failed++;Console.WriteLine("FAIL "+test.Name+": "+ex);}}
Console.WriteLine($"RESULT {cases.Length-failed}/{cases.Length} scenarios, {Check.Assertions} assertions");return failed==0?0:1;
ServerOptions Configure(ServerOptions o)=>o with{UnityRuntime=true,UnityDataDirectory=Path.Combine(root,"server/data"),CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json")};
async Task NativePopulation()
{
    await using var f=new Fixture(){ConfigureOptions=Configure};await f.Start();
    uint character,item;
    await using(var peer=await f.Peer())
    {
        var auth=await peer.Register("native_population");Check.Equal("unity-source",auth.RuntimeMode,"pre-world mode declared");
        Check.Error(await peer.Action(Op.CharacterCreate,new CharacterCreateRequest{Name="RejectedRole",AppearanceId=1012}),"native_role_not_enabled","unverified role rejected");
        character=await peer.Create("OriginalRole");var snapshot=await peer.Select(character);var own=snapshot.Players.Single(p=>p.Id==character);
        Check.Equal("unity-source",snapshot.RuntimeMode,"world source mode");Check.Equal((uint)10001,snapshot.MapId,"source map1 mapping");
        Check.Equal(new Vec3(-21.231700897216797f,0,-29.521089553833008f),own.Position,"exact source birth");
        Check.Equal((uint)1011,own.NativeRoleId,"native role");Check.Equal((uint)1,own.CareerId,"native career");Check.Equal((uint)1,own.BodyType,"native m1 size");
        Check.True(own.BodyModels.Select(m=>m.ModelId).SequenceEqual(new uint[]{1135,1136,1137,1138}),"four exact native body parts");
        Check.Equal(0,own.NextLevelExperience,"no fabricated level curve");Check.Equal(0L,own.NativeExperience,"native Exp starts0");Check.Equal(0,own.Gold,"no fake starter gold");
        Check.Equal("native_combat_host_unavailable",own.CombatStatus,"combat explicit blocker");Check.Equal(0,own.Skills.Count,"no demo skills in native mode");
        Check.Equal(1,own.Inventory.Count,"one original item");var blade=own.Inventory.Single();item=blade.InstanceId;
        Check.Equal((uint)1001,blade.NativeItemId,"source item id");Check.Equal("戒刀",blade.Name,"source item name");Check.Equal(1,blade.Quantity,"source quantity");Check.True(!blade.Equipped,"not auto equipped");
        Check.Equal((uint)10001,blade.IconId,"source icon id");Check.Equal("wea_bla_003a0",blade.IconSprite,"exact icon resource join");Check.Equal("UI_Item",blade.IconAtlas,"exact icon atlas");
        Check.Equal((uint)3009,blade.ModelId,"source item model");Check.Equal("res://assets/characters/wea_knife_5.gltf",blade.ModelPath,"exact weapon resource");Check.Equal((uint)2,blade.HandType,"exact hand attachment");
        Check.Equal(0,blade.AttackBonus,"no invented stat transplant");Check.Equal(0,snapshot.Monsters.Count,"no demo monster population");Check.Equal(0,snapshot.Loot.Count,"no fake loot");
        VerifyPopulation(snapshot,1,3);
        Check.Error(await peer.Action(Op.Interact,new InteractRequest{NpcId=900000}),"npc_missing","demo NPC absent");
        Check.Error(await peer.Action(Op.Interact,new InteractRequest{NpcId=24849}),"npc_wrong_map","cross-map NPC rejected");
        Check.Error(await peer.Action(Op.Interact,new InteractRequest{NpcId=13154}),"out_of_range","range authority from source best distance");
        Check.Error(await peer.Action(Op.Equip,new EquipRequest{InstanceId=uint.MaxValue}),"item_not_equippable","foreign item rejected");
        Check.Success(await peer.Action(Op.Equip,new EquipRequest{InstanceId=item}),"original item equip");
        Check.Error(await peer.Action(Op.Cast,new CastRequest{TargetId=13154}),"native_combat_host_unavailable","no fake combat");
        Check.Error(await peer.Action(Op.ShopBuy,new ShopBuyRequest{NpcId=24834,DefinitionId="starter_sword",Quantity=1}),"native_service_host_unavailable","name never authorizes shop");
        Check.Error(await peer.Action(Op.SkillUpgrade,new SkillUpgradeRequest{SkillId="strike"}),"native_learning_cost_unresolved","no guessed/free learning");
        Check.Error(await peer.Action(Op.Quest,new QuestRequest()),"unknown_quest","no demo quest");
        Check.Success(await peer.Action(Op.Travel,new TravelRequest{MapId=10025}),"explicit reconstruction travel for source-map inspection");
        var quanzhou=await peer.Fresh(s=>s.MapId==10025);VerifyPopulation(quanzhou,25,65);
        Check.True(WireJson.Encode(quanzhou).Length<=FrameCodec.MaxPayload,"all native NPCs fit real TCP frame");
        var elder=quanzhou.Npcs.Single(n=>n.Id==24849);Check.Equal((uint)4075,elder.ModelId,"elder model");Check.Equal("stand_176",elder.DefaultAnimation,"elder original idle");Check.Equal(270f,elder.HeadingDegrees,"elder heading");Check.Equal((uint)3035,elder.RightProp!.ModelId,"elder spear prop");
        Check.Equal((uint)3064,quanzhou.Npcs.Single(n=>n.Id==24883).RightProp!.ModelId,"traveler box prop");
        Check.True(quanzhou.Npcs.Single(n=>n.Id==24834).Functions.Any(x=>x.Type==8&&!x.Supported),"shop source function preserved blocked");
        await Task.Delay(1100);Check.Success(await peer.Action(Op.Travel,new TravelRequest{MapId=10001}),"return birth map");
        var back=await peer.Fresh(s=>s.MapId==10001);var npc=back.Npcs.Single(n=>n.Id==13154);
        Check.Success(await peer.Action(Op.Move,new MoveRequest{Target=npc.Position}),"real TCP walk to source NPC");
        await peer.Fresh(s=>s.Players.Single(p=>p.Id==character).Position==npc.Position&&!s.Players.Single(p=>p.Id==character).Moving,8000);
        var dialogue=await peer.Request(Op.Interact,new InteractRequest{NpcId=npc.Id});Check.Equal(Op.NpcDialogue,dialogue.Opcode,"original NPC dialogue");Check.Equal(npc.Name,dialogue.Json<NpcDialogue>().Title,"original NPC name");
    }
    await f.Restart();
    await using(var peer=await f.Peer())
    {
        var auth=(await peer.Request(Op.AuthLogin,new AuthRequest{Username="native_population",Password=Fixture.Password})).Json<AuthResult>();Check.True(auth.Success,"native restart login");
        var snapshot=await peer.Select(character);var own=snapshot.Players.Single(p=>p.Id==character);Check.True(own.Inventory.Single().Equipped,"equip persisted across restart");Check.Equal(item,own.Inventory.Single().InstanceId,"original item instance persisted");
        Check.Equal(snapshot.Npcs.Single(n=>n.Id==13154).Position,own.Position,"source position persisted without spawn projection");
        Check.Equal(0L,own.NativeExperience,"restart no phantom reward");VerifyPopulation(snapshot,1,3);
        Check.Success(await peer.Action(Op.Logout,new EmptyRequest()),"logout");
        var login=(await peer.Request(Op.AuthLogin,new AuthRequest{Username="native_population",Password=Fixture.Password})).Json<AuthResult>();Check.True(login.Success,"same TCP relog");
        var again=await peer.Select(character);Check.Equal(own.Position,again.Players.Single(p=>p.Id==character).Position,"relogin exact position");
    }
}
void VerifyPopulation(WorldSnapshot actual,uint sourceMap,int expectedCount)
{
    using var data=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"server/data/unity_npcs.json")));
    var expected=data.RootElement.GetProperty("npcs").EnumerateArray().Where(n=>n.GetProperty("spawn").GetProperty("map_id").GetUInt32()==sourceMap).ToArray();
    Check.Equal(expectedCount,actual.Npcs.Count,"complete native population");Check.Equal(expectedCount,actual.Npcs.Select(n=>n.Id).Distinct().Count(),"spawn IDs unique");Check.Equal(expectedCount,actual.Npcs.Select(n=>n.SourceKey).Distinct().Count(),"neutral source keys unique");
    foreach(var row in expected)
    {
        var spawn=row.GetProperty("spawn");uint id=spawn.GetProperty("spawnId").GetUInt32();var npc=actual.Npcs.Single(n=>n.Id==id);
        Check.Equal(sourceMap,npc.SourceMapId,"exact source map");Check.Equal(row.GetProperty("name").GetString(),npc.Name,"exact source name");
        Check.Equal(new Vec3(spawn.GetProperty("x").GetSingle(),spawn.GetProperty("y").GetSingle(),spawn.GetProperty("z").GetSingle()),npc.Position,"exact source XYZ, no navigation projection");
        Check.Equal(spawn.GetProperty("o").GetSingle(),npc.HeadingDegrees,"exact source heading");Check.Equal(row.GetProperty("prototype").GetProperty("modelId").GetUInt32(),npc.ModelId,"exact source model");
    }
}
async Task StrictConfiguration()
{
    await using var f=new Fixture();await f.Start();await using(var peer=await f.Peer()){await peer.Register("demo_isolation");await peer.Create("DemoFixture");}
    await f.Server.StopAsync();
    await Check.Throws<InvalidDataException>(()=>{_ = new GameServer(Configure(new(){DataDirectory=Path.Combine(f.Root,"data")}));return Task.CompletedTask;},"demo save never silently adopted");
    await Check.Throws<InvalidDataException>(()=>{_ = new GameServer(new(){UnityRuntime=true,UnityDataDirectory="/missing-native-inputs",DataDirectory=Path.Combine(f.Root,"missing")});return Task.CompletedTask;},"missing source data strict failure");
    await Check.Throws<InvalidDataException>(()=>{_ = new GameServer(new(){UnityRuntime=true,UnityDataDirectory=Path.Combine(root,"server/data"),DataDirectory=Path.Combine(f.Root,"missing-catalog")});return Task.CompletedTask;},"missing native navigation catalog strict failure");
}
