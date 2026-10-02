using System.Diagnostics;
using System.Text;
using Jianxia2.Shared;

static class NetworkTests
{
    private static PlayerState Self(WorldSnapshot s)=>s.Players.Single(p=>p.Id==s.SelfId);
    public static async Task ProtocolRobustness()
    {
        await using var f=new Fixture();await f.Start();await using var p=await f.Peer();
        var fragmented=FrameCodec.EncodeJson(Op.Ping,new EmptyRequest{RequestId="fragment"});
        foreach(byte b in fragmented)await p.Stream.WriteAsync(new byte[]{b});
        var pong=await p.Wait(p=>p.Opcode==Op.Pong&&p.Json<ActionResult>().RequestId=="fragment");Check.True(pong.Json<ActionResult>().Success,"Bytewise TCP ping succeeds");
        var batch=Enumerable.Range(0,3).SelectMany(i=>FrameCodec.EncodeJson(Op.Ping,new EmptyRequest{RequestId="batch"+i})).ToArray();await p.Stream.WriteAsync(batch);
        for(int i=0;i<3;i++){string id="batch"+i;Check.True((await p.Wait(p=>p.Opcode==Op.Pong&&p.Json<ActionResult>().RequestId==id)).Json<ActionResult>().Success,"Coalesced TCP ping "+i);}
        var json=Encoding.UTF8.GetBytes("{\"version\":1,\"requestId\":\"max\"}");var max=Enumerable.Repeat((byte)' ',FrameCodec.MaxPayload).ToArray();json.CopyTo(max,0);await p.Stream.WriteAsync(FrameCodec.Encode(Op.Ping,max));Check.True((await p.Wait(p=>p.Opcode==Op.Pong&&p.Json<ActionResult>().RequestId=="max")).Json<ActionResult>().Success,"Maximum frame over TCP");
        foreach(string bad in new[]{"{","null","[]","{\"version\":\"oops\"}"}){await p.Stream.WriteAsync(FrameCodec.Encode(Op.Ping,Encoding.UTF8.GetBytes(bad)));var result=(await p.Wait(p=>p.Opcode==Op.Result)).Json<ActionResult>();Check.Error(result,"malformed_payload","Invalid JSON rejected");}
        Check.Error(await p.Action(Op.Move,new MoveRequest()),"authentication_required","Unauthenticated world command");
        Check.Error(await p.Action(Op.Ping,new EmptyRequest{Version=2}),"unsupported_version","Unsupported protocol version");
        await p.Stream.WriteAsync(FrameCodec.Encode(1,new LegacyWriter().I32(1).ToArray()));var legacy=await p.Wait(p=>p.Opcode==2);Check.Equal(0,new LegacyReader(legacy.Payload).I32(),"Recovered hello version 1");
        await p.Stream.WriteAsync(FrameCodec.Encode(1,new LegacyWriter().I32(2).ToArray()));legacy=await p.Wait(p=>p.Opcode==2);Check.Equal(1,new LegacyReader(legacy.Payload).I32(),"Recovered hello incompatible version");
        await p.Register("protocol");var cid=await p.Create("协议角色");await p.Select(cid);
        Check.Error(await p.Action(65000,new EmptyRequest()),"unsupported_opcode","Unknown versioned opcode");
        foreach(string number in new[]{"NaN","\"NaN\"","1e400"})
        {
            string id="badfloat"+Guid.NewGuid().ToString("N");string raw="{\"version\":1,\"requestId\":\""+id+"\",\"target\":{\"x\":"+number+",\"y\":0,\"z\":0}}";
            await p.Stream.WriteAsync(FrameCodec.Encode(Op.Move,Encoding.UTF8.GetBytes(raw)));var bad=(await p.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestOpcode==Op.Move)).Json<ActionResult>();Check.True(!bad.Success&&bad.Error is "malformed_payload" or "invalid_destination","Nonfinite coordinate rejected");
        }
        var s=await p.Fresh();Check.Equal(new Vec3(),Self(s).Position,"Malformed coordinates do not mutate position");
        await using var broken=await f.Peer();await broken.Stream.WriteAsync(new byte[]{3,0,1,0});await Check.Throws<IOException>(async()=>{await broken.Wait(_=>false,2000);},"Invalid total closes TCP peer");
        Check.True((await p.Request(Op.Ping,new EmptyRequest())).Json<ActionResult>().Success,"Malformed peer does not kill listener");
    }
    public static async Task AccountsSessionsPersistence()
    {
        await using var f=new Fixture();await f.Start();var a=await f.Peer();await using var b=await f.Peer();
        var aa=await a.Register("alice");var aId=await a.Create("青山客");var ac=await a.Create("流水客");Check.True(aId!=ac,"Distinct owned character identities");
        var dup=(await b.Request(Op.AuthRegister,new AuthRequest{Username="alice",Password=Fixture.Password})).Json<AuthResult>();Check.True(!dup.Success&&dup.Error=="account_exists","Duplicate registration rejected");
        var bad=(await b.Request(Op.AuthLogin,new AuthRequest{Username="alice",Password="wrong-passphrase"})).Json<AuthResult>();Check.True(!bad.Success&&bad.Error=="invalid_credentials","Wrong password rejected");Check.Equal("",bad.Token,"Bad password never issues token");
        Check.Error(await b.Action(Op.CharacterList,new EmptyRequest()),"authentication_required","Failed login not authenticated");
        await b.Register("bob");var bId=await b.Create("白云客");Check.Error(await b.Action(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}),"character_not_owned","Foreign character ID rejected");
        var list=(await b.Request(Op.CharacterList,new EmptyRequest())).Json<CharacterListResult>();Check.Equal(1,list.Characters.Count,"Account-scoped list count");Check.Equal(bId,list.Characters.Single().Id,"List excludes other account characters");
        await a.Select(aId);await b.Select(bId);var world=await a.Fresh(s=>s.Players.Count==2);Check.True(world.Players.Select(p=>p.Id).Order().SequenceEqual(new[]{aId,bId}.Order()),"Two-account world presence");
        Check.Success(await a.Action(Op.CharacterLeave,new EmptyRequest()),"Leave world while preserving account session");var leaveList=(await a.Request(Op.CharacterList,new EmptyRequest())).Json<CharacterListResult>();Check.True(leaveList.Success&&leaveList.Characters.Count==2,"Character list remains authenticated after leaving world");Check.Error(await a.Action(Op.Move,new MoveRequest{Target=new(1,0,0)}),"character_required","Leaving world removes movement authority");world=await b.Fresh(s=>s.Players.Count==1);Check.Equal(bId,world.Players.Single().Id,"Leave world removes player from other client presence");await a.Select(aId);world=await a.Fresh(s=>s.Players.Count==2);Check.Equal(aId,world.SelfId,"Leaving world permits selecting again without password login");
        await a.DisposeAsync();world=await b.Fresh(s=>s.Players.Count==1);Check.Equal(bId,world.Players.Single().Id,"Disconnect removes only departed player");
        await using var resumed=await f.Peer();var rr=(await resumed.Request(Op.AuthResume,new ResumeRequest{Token=aa.Token})).Json<AuthResult>();Check.True(rr.Success,"Disconnected session resumes");Check.Equal("alice",rr.Username,"Resumed identity");Check.Equal(2,rr.Characters.Count,"Resume restores own character list");await resumed.Select(aId);
        await using var replacement=await f.Peer();var repl=(await replacement.Request(Op.AuthResume,new ResumeRequest{Token=aa.Token})).Json<AuthResult>();Check.True(repl.Success,"Second resumed connection authenticates");await replacement.Select(aId);Check.Error(await resumed.Action(Op.Move,new MoveRequest{Target=new(1,0,0)}),"character_required","Replaced connection loses world authority");
        world=await replacement.Fresh();Check.Equal(2,world.Players.Count,"Replacement cannot duplicate character");
        Check.Success(await replacement.Action(Op.Logout,new EmptyRequest()),"Logout");await using var expired=await f.Peer();var er=(await expired.Request(Op.AuthResume,new ResumeRequest{Token=aa.Token})).Json<AuthResult>();Check.True(!er.Success&&er.Error=="invalid_session","Logout invalidates session ticket");
        var login=(await replacement.Request(Op.AuthLogin,new AuthRequest{Username="alice",Password=Fixture.Password})).Json<AuthResult>();Check.True(login.Success,"Password login");var before=await replacement.Select(ac);var blade=Self(before).Inventory.Single(i=>i.DefinitionId=="iron_blade");Check.Success(await replacement.Action(Op.Equip,new EquipRequest{InstanceId=blade.InstanceId}),"Persist equipped inventory");
        Check.Success(await replacement.Action(Op.Quest,new QuestRequest{Action="accept"}),"Persist quest state");Check.Success(await replacement.Action(Op.Move,new MoveRequest{Target=new(2,0,0)}),"Persist moved position");before=await replacement.Fresh(s=>!Self(s).Moving&&Math.Abs(Self(s).Position.X-2)<.02f,3000);var saved=Self(before);
        await replacement.DisposeAsync();await b.DisposeAsync();await resumed.DisposeAsync();await expired.DisposeAsync();
        var savedText=File.ReadAllText(Path.Combine(f.Root,"data","state.json"));Check.True(!savedText.Contains(Fixture.Password),"Save does not contain plaintext password");Check.True(!savedText.Contains(login.Token),"Session bearer token not persisted");Check.True(savedText.Contains("passwordHash")&&savedText.Contains("salt"),"Save contains password hash and salt");
        await f.Restart();await using var after=await f.Peer();er=(await after.Request(Op.AuthResume,new ResumeRequest{Token=login.Token})).Json<AuthResult>();Check.True(!er.Success&&er.Error=="invalid_session","New process invalidates memory session tickets");
        login=(await after.Request(Op.AuthLogin,new AuthRequest{Username="alice",Password=Fixture.Password})).Json<AuthResult>();Check.True(login.Success,"Password account persists across new GameServer");Check.Equal(2,login.Characters.Count,"All owned characters persist");var restored=Self(await after.Select(ac));Check.Equal(saved.Position,restored.Position,"Position persisted");Check.Equal(saved.Gold,restored.Gold,"Gold persisted");Check.Equal(saved.Level,restored.Level,"Level persisted");Check.Equal(saved.Quest,restored.Quest,"Quest persisted");Check.Equal(saved.Attack,restored.Attack,"Equipped attack persisted");Check.Equal(blade.InstanceId,restored.Inventory.Single(i=>i.Equipped).InstanceId,"Equipment identity persisted");Check.Equal(5,restored.Inventory.Single(i=>i.Kind=="consumable").Quantity,"Inventory count persisted");
    }
    public static async Task MovementChat()
    {
        await using var f=new Fixture();await f.Start();await using var a=await f.Peer();await using var b=await f.Peer();await a.Register("mover");var aId=await a.Create("游侠甲");await b.Register("watcher");var bId=await b.Create("游侠乙");await a.Select(aId);await b.Select(bId);
        var start=await a.Fresh();Check.Error(await a.Action(Op.Move,new MoveRequest{Target=new(999,0,0)}),"invalid_destination","World X bound checked");Check.Error(await a.Action(Op.Move,new MoveRequest{Target=new(0,999,0)}),"invalid_destination","Invalid vertical coordinate checked");
        Check.Success(await a.Action(Op.Move,new MoveRequest{Target=new(10,0,0)}),"Legal destination accepted");var during=await a.Fresh(s=>Self(s).Position.X>0);var me=Self(during);Check.True(me.Position.X<10,"Destination does not teleport player");Check.True(me.Moving,"Authoritative moving state");Check.Near(5,me.MoveSpeed,.001f,"Server advertises authoritative movement speed");Check.True(me.Position.X<=5*.05f*(during.Tick-start.Tick+1)+.01f,"Displacement bounded by tick speed");
        var observer=await b.Fresh(s=>s.Players.Single(p=>p.Id==aId).Position.X>0);Check.True(observer.Players.Single(p=>p.Id==aId).Moving,"Movement fanout to other account");var end=await a.Fresh(s=>!Self(s).Moving&&Self(s).Position.X>=9.99f,4000);Check.Near(10,Self(end).Position.X,.01f,"Movement reaches target");Check.Near(0,Self(end).Position.Z,.01f,"Movement preserves uncommanded axis");
        Check.Success(await a.Action(Op.ChatSend,new ChatRequest{Text="  江湖相见  "}),"Chat accepted");var line=(await b.Wait(p=>p.Opcode==Op.ChatBroadcast)).Json<ChatLine>();Check.Equal(aId,line.CharacterId,"Chat author identity server-owned");Check.Equal("游侠甲",line.Name,"Chat author name server-owned");Check.Equal("江湖相见",line.Text,"Chat trim and payload");Check.True(line.Sequence>0&&line.UnixMilliseconds>0,"Chat sequence and timestamp assigned");
        Check.Error(await a.Action(Op.ChatSend,new ChatRequest{Text="too soon"}),"chat_rate_limited","Chat cooldown enforced");Check.Error(await a.Action(Op.ChatSend,new ChatRequest{Text=new string('x',201)}),"invalid_chat","Chat size limit");Check.Error(await a.Action(Op.ChatSend,new ChatRequest{Text="bad\nline"}),"invalid_chat","Chat control characters rejected");
        var chat=await b.Fresh(s=>s.Chat.Count>0);Check.Equal(1,chat.Chat.Count,"Rejected chat has no broadcast/history mutation");Check.Equal(line.Sequence,chat.Chat.Single().Sequence,"Broadcast retained in snapshot");
    }
}
