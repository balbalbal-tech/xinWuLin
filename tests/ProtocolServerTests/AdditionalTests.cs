using System.Text;
using System.Text.Json;
using Jianxia2.Shared;

static class AdditionalTests
{
    private static PlayerState Self(WorldSnapshot s)=>s.Players.Single(p=>p.Id==s.SelfId);
    public static async Task ConcurrentLootOwnership()
    {
        var rules=Fixture.QuietRules with{MonsterSpawns=[new(1,0,0)],MonsterHp=20,MonsterAggroRange=0,MonsterRespawnMs=60000};
        await using var f=new Fixture(rules);await f.Start();await using var a=await f.Peer();await using var b=await f.Peer();await a.Register("racer_a");await b.Register("racer_b");uint aid=await a.Create("拾取甲方"),bid=await b.Create("拾取乙方");var sa=await a.Select(aid);var sb=await b.Select(bid);uint foreign=Self(sb).Inventory.Single(i=>i.Kind=="consumable").InstanceId;
        Check.Error(await a.Action(Op.UseItem,new UseItemRequest{InstanceId=foreign}),"item_not_usable","Another account's inventory instance is not usable");uint foreignSword=Self(sb).Inventory.Single(i=>i.Equipped).InstanceId;Check.Error(await a.Action(Op.Equip,new EquipRequest{InstanceId=foreignSword}),"item_not_equippable","Another account's weapon cannot be equipped");
        Check.Success(await a.Action(Op.Cast,new CastRequest{TargetId=sa.Monsters.Single().Id}),"Create contested loot");sa=await a.Fresh(s=>s.Loot.Count==1);uint loot=sa.Loot.Single().Id;
        var responses=await Task.WhenAll(a.Action(Op.Pickup,new PickupRequest{LootId=loot}),b.Action(Op.Pickup,new PickupRequest{LootId=loot}));Check.Equal(1,responses.Count(r=>r.Success),"Concurrent pickup has exactly one winner");Check.Equal(1,responses.Count(r=>r.Error=="loot_missing"),"Concurrent pickup has exactly one rejected loser");sa=await a.Fresh(s=>s.Loot.Count==0);sb=await b.Fresh();Check.Equal(5,Self(sa).Gold+Self(sb).Gold,"Concurrent pickup conserves total gold across private owner snapshots");Check.Equal(0,sa.Loot.Count,"Contested pile removed atomically");
    }
    public static async Task LimitsAndNulls()
    {
        await using var f=new Fixture(Fixture.QuietRules with{MaxPlayers=1});await f.Start();await using var a=await f.Peer();await using var b=await f.Peer();
        await a.Stream.WriteAsync(FrameCodec.Encode(Op.Ping,Encoding.UTF8.GetBytes("{\"requestId\":null}")));Check.True((await a.Wait(p=>p.Opcode==Op.Pong)).Json<ActionResult>().Success,"Null request ID ping handled safely");
        await a.Stream.WriteAsync(FrameCodec.EncodeJson(Op.Ping,new EmptyRequest{RequestId=new string('x',65)}));Check.Error((await a.Wait(p=>p.Opcode==Op.Result)).Json<ActionResult>(),"request_id_too_long","Request ID length bound");
        await a.Register("limits_a");uint aid=await a.Create("容量甲方");await a.Select(aid);await b.Register("limits_b");uint bid=await b.Create("容量乙方");Check.Error(await b.Action(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=bid}),"world_full","World capacity enforced");
        Check.Success(await a.Action(Op.Logout,new EmptyRequest()),"Leave full world");await b.Select(bid);var s=await b.Fresh();Check.Equal(1,s.Players.Count,"World slot reusable after logout");Check.Equal(bid,s.Players.Single().Id,"New player occupies released slot");
        // Auth attempts use format-invalid local synthetic data to avoid expensive hashing.
        for(int i=0;i<10;i++){var r=(await a.Request(Op.AuthLogin,new AuthRequest{Username="x",Password="x"})).Json<AuthResult>();if(i<9)Check.Equal("invalid_credentials_format",r.Error,"Bad credential format rejection");else Check.Equal("auth_rate_limited",r.Error,"Per-peer authentication attempts capped");}
        await a.DisposeAsync();await using var flood=await f.Peer();var batch=Enumerable.Range(0,61).SelectMany(i=>FrameCodec.EncodeJson(Op.Ping,new EmptyRequest{RequestId="flood"+i})).ToArray();await flood.Stream.WriteAsync(batch);await Check.Throws<IOException>(async()=>{await flood.Wait(_=>false,3000);},"Packet flood is disconnected");Check.True((await b.Request(Op.Ping,new EmptyRequest())).Json<ActionResult>().Success,"Flood affects only offending peer");
    }
    public static async Task ConvertedSourceMap()
    {
        string? target=null;for(DirectoryInfo? d=new(AppContext.BaseDirectory);d!=null;d=d.Parent)if(File.Exists(Path.Combine(d.FullName,"client","assets","maps","10001_wulingmeng","map.json"))){target=d.FullName;break;}
        Check.True(target!=null,"Converted source map artifact is available");using var document=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(target!,"client","assets","maps","10001_wulingmeng","map.json")));var root=document.RootElement;Check.Equal(10001,root.GetProperty("id").GetInt32(),"Source map ID");Check.Equal("10997606fbcb870f23762487239e6a5fa9f7db72",root.GetProperty("sourceCommit").GetString(),"Pinned source commit");var nav=root.GetProperty("navigation");Check.Equal("source-road-collider-triangles",nav.GetProperty("kind").GetString(),"Navigation derives from actual source road colliders");Check.True(!nav.GetProperty("sourceBinaryNavMeshDecoded").GetBoolean(),"No false claim to decode binary Unity navmesh");
        var vertices=nav.GetProperty("vertices").EnumerateArray().Select(x=>x.GetSingle()).ToArray();var indices=nav.GetProperty("indices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();Check.Equal(418,indices.Length/3,"Converted source road triangle count");
        Vec3 V(int i)=>new(vertices[i*2],0,vertices[i*2+1]);
        static bool InTriangle(Vec3 p,Vec3 a,Vec3 b,Vec3 c){double den=(b.Z-c.Z)*(a.X-c.X)+(c.X-b.X)*(a.Z-c.Z);if(Math.Abs(den)<1e-9)return false;double u=((b.Z-c.Z)*(p.X-c.X)+(c.X-b.X)*(p.Z-c.Z))/den;double v=((c.Z-a.Z)*(p.X-c.X)+(a.X-c.X)*(p.Z-c.Z))/den;return u>=-1e-6&&v>=-1e-6&&u+v<=1.000001;}
        var rules=WireJson.Decode<GameRules>(File.ReadAllBytes(Path.Combine(target!,"server","data","game_rules.json"))) with{MonsterSpawns=[]};Vec3 destination=rules.Spawn;bool found=false;
        for(int i=0;i<indices.Length;i+=3){var a=V(indices[i]);var b=V(indices[i+1]);var c=V(indices[i+2]);if(!InTriangle(rules.Spawn,a,b,c))continue;var center=new Vec3((a.X+b.X+c.X)/3,0,(a.Z+b.Z+c.Z)/3);destination=new(rules.Spawn.X+(center.X-rules.Spawn.X)*.1f,0,rules.Spawn.Z+(center.Z-rules.Spawn.Z)*.1f);if(Vec3.Distance(destination,rules.Spawn)>.2f){found=true;break;}}
        Check.True(found,"Configured spawn lies within a nondegenerate original road triangle");await using var f=new Fixture(rules,"{\"navigation\":"+nav.GetRawText()+"}");await f.Start();await using var p=await f.Peer();await p.Register("sourcemap");uint id=await p.Create("武陵源客");var s=await p.Select(id);Check.Equal(rules.Spawn,Self(s).Position,"Spawn retained on actual source road");Check.Equal(10001u,s.MapId,"Source world ID over TCP");Check.Success(await p.Action(Op.Move,new MoveRequest{Target=destination}),"Source-road destination accepted");s=await p.Fresh(x=>!Self(x).Moving&&Vec3.Distance(Self(x).Position,destination)<.02f,4000);Check.Near(destination.X,Self(s).Position.X,.01f,"Movement on actual road X");Check.Near(destination.Z,Self(s).Position.Z,.01f,"Movement on actual road Z");
    }
}
