using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost;
if(args.Length!=3)throw new ArgumentException("source-npc-data maps-pak fresh-output");
string data=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);if(Directory.Exists(output))throw new InvalidOperationException("fresh_output_required");Directory.CreateDirectory(output);
int assertions=0;List<string> scenarios=[];
void Check(bool x,string label){assertions++;if(!x)throw new Exception("assertion_failed:"+label);}
void Throws<T>(Action a,string label)where T:Exception{try{a();}catch(T){assertions++;return;}throw new Exception("missing_exception:"+label);}
async Task Test(string name,Func<Task> run){if(Environment.GetEnvironmentVariable("BUSINESS_TEST_FILTER") is string filter&&!name.Contains(filter,StringComparison.Ordinal))return;await run();scenarios.Add(name);Console.WriteLine("PASS "+name);}
string Dir(string name)=>Path.Combine(output,name);
// Per-run isolated fixture secret: never print, persist in plaintext, or reuse for manual UI accounts.
string Password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
BusinessNpcIdentity npc=new(NpcLearningService.LiFengShou.Token.Key,1);
ImportedActor ImportActor(string account,string name,bool learned=true)=>new(){Account=account,Name=name,AuthorizedBusinessNpcs=[npc.Key],Level=learned?90:20,Map=100,X=1607,Y=2970,Skills=learned?[new(3,79,79,0)]:[],Economy=new(){Cash=10400000,ForgetTask1941=0,Skill3Recipes=learned?[501,502]:[]},Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}};
TrustedCharacterImport Import(params ImportedActor[] entries)=>new(){Version=1,ProvenanceKind="new-test-fixture",ProvenanceDescription="Explicit isolated test vectors; not original GS initial values",Characters=entries.ToList()};
async Task<string> RegisterDirectory(string name)
{
    string path=Dir(name);await using(var server=new BusinessServer(new(data,path,maps,0))){await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);
        Check((await a.Call(Op.AuthRegister,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>().Success,"real local account A registered");Check((await b.Call(Op.AuthRegister,new AuthRequest{Username="bobby",Password=Password})).Json<AuthResult>().Success,"real local account B registered");}
    return path;
}
async Task<string> Prepared(string name,bool learned=true){var path=await RegisterDirectory(name);using(var store=new BusinessStore(path))store.Import(Import(ImportActor("alice","甲角色",learned),ImportActor("bobby","乙角色",learned)));return path;}
async Task LoginSelect(Client client,string account,uint id){Check((await client.Call(Op.AuthLogin,new AuthRequest{Username=account,Password=Password})).Json<AuthResult>().Success,"password authentication");Check((await client.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"owned character selected");}
async Task<BusinessDialogue> Open(Client c){var r=(await c.Call(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=npc})).Json<BusinessResult>();Check(r.ScriptSucceeded&&r.Saved&&r.Dialogue is not null,"source dialogue open");return r.Dialogue!;}
BusinessChooseRequest Choice(BusinessDialogue d,string text)=>new(){Npc=npc,Session=d.Session,Revision=d.Revision,Option=d.Options.Single(o=>o.Text==text).Token};
async Task<BusinessResult> Choose(Client c,BusinessDialogue d,string text)=>(await c.Call(BusinessOp.NpcChoose,Choice(d,text))).Json<BusinessResult>();
async Task<BusinessActorState> State(Client c)=>(await c.Call(BusinessOp.StateRequest,new EmptyRequest())).Json<BusinessActorState>();

await Test("actual-authentication-with-no-default-character",async()=>{
    string path=Dir("auth");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var c=await Client.Connect(server.Port);
    Check((await c.Call(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=npc})).Json<ActionResult>().Error=="authentication_required","no anonymous business");
    Check(!(await c.Call(Op.AuthLogin,new AuthRequest{Username="missing",Password=Password})).Json<AuthResult>().Success,"absent account denied");
    var reg=(await c.Call(Op.AuthRegister,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>();Check(reg.Success&&reg.Characters.Count==0,"registration creates no invented gameplay");
    Check((await c.Call(Op.CharacterCreate,new CharacterCreateRequest{Name="不猜初值"})).Json<ActionResult>().Error=="trusted_character_import_required","production initial state missing explicit");
    Check((await c.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1})).Json<ActionResult>().Error=="character_not_owned","arbitrary character not authentication");
    Check((await c.Call(Op.AuthRegister,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>().Error=="account_exists","duplicate account denied");
    Check((await c.Call(Op.AuthLogin,new AuthRequest{Username="alice",Password="wrong-temporary-password"})).Json<AuthResult>().Error=="invalid_credentials","password checked");
    string file=File.ReadAllText(Path.Combine(path,"business-world.json"));Check(!file.Contains(Password)&&file.Contains("PasswordHash")&&server.Store.State.Accounts["alice"].Iterations==210000,"only salted PBKDF2 stored");
    Throws<IOException>(()=>new BusinessStore(path),"live server import owner excluded");
});
await Test("trusted-offline-import-atomic-ownership-and-explicit-fields",async()=>{
    string path=await RegisterDirectory("import");using var store=new BusinessStore(path);string file=Path.Combine(path,"business-world.json");byte[] original=File.ReadAllBytes(file);
    var first=ImportActor("alice","有效角色");var missing=ImportActor("nobody","不存在账号");Throws<InvalidDataException>(()=>store.Import(Import(first,missing)),"whole batch refuses unknown account");Check(original.SequenceEqual(File.ReadAllBytes(file))&&store.State.Characters.Count==0,"failed batch no partial commit");
    store.BeforeReplace=()=>throw new IOException("injected import replace failure");Throws<IOException>(()=>store.Import(Import(first)),"import file failure");Check(original.SequenceEqual(File.ReadAllBytes(file))&&store.State.Characters.Count==0,"metadata and gameplay remain together old snapshot");store.BeforeReplace=null;
    var ids=store.Import(Import(first));Check(ids.SequenceEqual(new uint[]{1})&&store.State.Characters[1].Account=="alice"&&store.State.Gameplay.Actors[1].Economy!.Cash==10400000,"one combined snapshot actor ownership");
    byte[] accepted=File.ReadAllBytes(file);Throws<InvalidDataException>(()=>store.Import(Import(first)),"duplicate character name no overwrite");Check(accepted.SequenceEqual(File.ReadAllBytes(file)),"existing progress not overwritten");
    string incomplete="{\"Version\":1,\"ProvenanceKind\":\"new-test-fixture\",\"ProvenanceDescription\":\"missing explicit travel\",\"Characters\":[{\"Account\":\"alice\",\"Name\":\"缺失角色\",\"Level\":20,\"Map\":100,\"X\":1607,\"Y\":2970,\"Skills\":[],\"Economy\":null}]}";
    Throws<JsonException>(()=>JsonSerializer.Deserialize<TrustedCharacterImport>(incomplete,BusinessStore.Json),"absent field is not a guessed initial value");
});
await Test("real-session-ownership-and-hostile-wire-fields",async()=>{
    string path=await Prepared("ownership");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);await LoginSelect(b,"bobby",2);
    Check((await a.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=2})).Json<ActionResult>().Error=="character_not_owned","cannot select other account");
    Check((await State(a)).CharacterId==1&&(await State(b)).CharacterId==2,"failed selection keeps own identity");
    var station=await State(a);Check(station.PresentationStation==new BusinessPresentationStation(BusinessPresentationContract.StationId,1,BusinessPresentationContract.ConfigurationSha256)&&station.GsMap==100&&station.X==1607&&station.Y==2970,"NEW finite presentation descriptor preserves original GS position");
    var view=await Open(a);string json=JsonSerializer.Serialize(Choice(view,"送我去桑耕地图") with{RequestId="injected-owner"},WireJson.Options);json=json[..^1]+",\"playerId\":2}";var injected=await a.Raw(BusinessOp.NpcChoose,json);
    Check(injected.Json<ActionResult>().Error=="malformed_payload","client playerId injection rejected");
    Check((await b.Call(BusinessOp.NpcChoose,Choice(view,"送我去桑耕地图"))).Json<ActionResult>().Error=="invalid_dialogue_identity_or_revision","capability cannot cross account");
    string duplicate="{\"version\":1,\"requestId\":\"duplicate\",\"requestId\":\"ambiguous\"}";Check((await a.Raw(BusinessOp.StateRequest,duplicate)).Json<ActionResult>().Error=="duplicate_json_key","duplicate fields rejected");
    Check((await a.Call(Op.Move,new MoveRequest{Target=new(1607,0,2970)})).Json<ActionResult>().Error=="operation_unavailable_in_business_profile","legacy movement cannot inject business position");
});
await Test("source-learning-through-real-owned-tcp-and-reload",async()=>{
    string path=await Prepared("learning",false);string token;
    await using(var server=new BusinessServer(new(data,path,maps,0))){await server.StartAsync();await using var a=await Client.Connect(server.Port);var auth=(await a.Call(Op.AuthLogin,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>();token=auth.Token;await a.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});var root=await Open(a);var confirm=(await Choose(a,root,"学习桑耕技能")).Dialogue!;var done=await Choose(a,confirm,"是的，我要学");var state=await State(a);Check(done.ScriptSucceeded&&done.Saved&&state.Skills.Single().Level==1&&state.Skills.Single().Maximum==79&&state.InitializationProvenance=="new-test-fixture","server source learning visible");
        await a.Call(BusinessOp.EventsRequest,new BusinessEventsRequest{After=0});Check(a.Events.Any(e=>e.Text=="你学会了生活技能：桑耕")&&a.Events.All(e=>!e.Text.Contains("乙角色")),"own exact decoded messages only");}
    await using(var reload=new BusinessServer(new(data,path,maps,0))){await reload.StartAsync();await using var a=await Client.Connect(reload.Port);Check(!(await a.Call(Op.AuthResume,new ResumeRequest{Token=token})).Json<AuthResult>().Success,"ephemeral ticket invalid after restart");await LoginSelect(a,"alice",1);Check((await State(a)).Skills.Single().Level==1,"password relog keeps one authoritative state");}
});
await Test("mastery-forgetting-idempotency-and-owned-state",async()=>{
    string path=await Prepared("economy");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);
    var root=await Open(a);var confirmation=(await Choose(a,root,"进阶大师级桑耕技能")).Dialogue!;var request=Choice(confirmation,"同意") with{RequestId="economic-once"};var first=(await a.Call(BusinessOp.NpcChoose,request)).Json<BusinessResult>();var second=(await a.Call(BusinessOp.NpcChoose,request)).Json<BusinessResult>();var upgraded=await State(a);
    Check(first==second&&upgraded.Cash==400000&&upgraded.Skills.Single().Maximum==99,"same request returns exact result no extra debit");
    var conflict=await a.Call(BusinessOp.NpcChoose,request with{Option=new string('0',32)});Check(conflict.Json<ActionResult>().Error=="request_id_payload_conflict"&&(await State(a)).Cash==400000,"request ID payload conflict no mutation");
    var learned=await Open(a);var forget=(await Choose(a,learned,"遗忘桑耕技能")).Dialogue!;Check((await Choose(a,forget,"是，我心意已决。")).Saved,"forget source executed");var forgotten=await State(a);Check(forgotten.Cash==0&&forgotten.ForgetTask1941==1&&forgotten.Recipes!.Count==0&&forgotten.Skills.Count==0,"exact debit counter recipe state through wire");
    var disk=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,"business-world.json")));Check(disk.RootElement.GetProperty("Characters").GetProperty("1").GetProperty("Account").GetString()=="alice"&&disk.RootElement.GetProperty("Gameplay").GetProperty("Actors").GetProperty("1").GetProperty("Economy").GetProperty("Cash").GetInt64()==0,"identity and economy same saved document");
});
await Test("source-transfer-state-without-fabricated-3D-snapshot",async()=>{
    string path=await Prepared("transfer");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);
    var root=await Open(a);var places=(await Choose(a,root,"送我去桑耕地图")).Dialogue!;var confirm=(await Choose(a,places,"前往盈民村(中级)")).Dialogue!;var result=await Choose(a,confirm,"我要去");var state=await State(a);
    Check(result.ScriptSucceeded&&result.Saved&&(state.GsMap,state.X,state.Y)==(718,1708,3405)&&state.FightState==0&&!state.CanContactLiFengShou,"source tuple shown as GS state");Check(a.Observed.All(p=>p.Opcode!=Op.WorldSnapshot),"no mismatched legacy map snapshot");Check(state.PresentationStation is null,"no presentation binding after source transfer");
    Check((await a.Call(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=npc})).Json<ActionResult>().Error=="npc_contact_context_unverified","no cross-map contact");await a.Call(BusinessOp.EventsRequest,new BusinessEventsRequest());Check(a.Events.TakeLast(4).Select(e=>e.Kind).SequenceEqual(new[]{"interaction-cleared","party-left","fight-state","world-changed"}),"ordered player event channel");
});
await Test("replacement-logout-disconnect-revoke-old-dialogues",async()=>{
    string path=await Prepared("replacement");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var old=await Client.Connect(server.Port);await LoginSelect(old,"alice",1);var view=await Open(old);
    await using var current=await Client.Connect(server.Port);var auth=(await current.Call(Op.AuthLogin,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>();await current.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});
    Check((await old.Call(BusinessOp.NpcChoose,Choice(view,"送我去桑耕地图"))).Json<ActionResult>().Error=="character_required","replaced peer cannot act");Check((await current.Call(BusinessOp.NpcChoose,Choice(view,"送我去桑耕地图"))).Json<ActionResult>().Error=="invalid_dialogue_identity_or_revision","old capability not inherited");
    var currentView=await Open(current);await current.Call(Op.Logout,new EmptyRequest());Check((await current.Call(BusinessOp.NpcChoose,Choice(currentView,"送我去桑耕地图"))).Json<ActionResult>().Error=="authentication_required","logout drops identity and choice");await using var resume=await Client.Connect(server.Port);Check(!(await resume.Call(Op.AuthResume,new ResumeRequest{Token=auth.Token})).Json<AuthResult>().Success,"logout revokes ticket");
    await LoginSelect(resume,"alice",1);var disconnectedView=await Open(resume);await resume.DisposeAsync();await Task.Delay(50);await using var again=await Client.Connect(server.Port);await LoginSelect(again,"alice",1);Check((await again.Call(BusinessOp.NpcChoose,Choice(disconnectedView,"送我去桑耕地图"))).Json<ActionResult>().Error=="invalid_dialogue_identity_or_revision","disconnect cleanup capability revoked");
});
await Test("unsaved-business-prefix-later-shared-checkpoint-is-explicit",async()=>{
    string path=await Prepared("save-fault");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);await LoginSelect(b,"bobby",2);
    var root=await Open(a);var confirm=(await Choose(a,root,"进阶大师级桑耕技能")).Dialogue!;server.Store.BeforeReplace=()=>throw new IOException("injected disk replacement");var result=await Choose(a,confirm,"同意");Check(result.ScriptSucceeded&&!result.Saved&&!(await State(a)).Saved&&(await State(a)).Cash==400000,"unsaved memory truth visible");
    using(var disk=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(path,"business-world.json"))))Check(disk.RootElement.GetProperty("Gameplay").GetProperty("Actors").GetProperty("1").GetProperty("Economy").GetProperty("Cash").GetInt64()==10400000,"failed write preserves old combined disk");
    server.Store.BeforeReplace=null;await Open(b);Check((await State(a)).Saved&&server.Store.State.Gameplay.Actors[1].Economy!.Cash==400000,"B success persists earlier A effects explicitly");
});
await Test("source-failure-prefix-survives-network-host-exception",async()=>{
    string path=await Prepared("host-fault");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);var root=await Open(a);var confirm=(await Choose(a,root,"进阶大师级桑耕技能")).Dialogue!;
    server.Npc.BeforeHostCall=call=>{if(call.Operation==28)throw new IOException("injected max failure");};var result=await Choose(a,confirm,"同意");var state=await State(a);Check(!result.ScriptSucceeded&&result.Saved&&state.Cash==400000&&state.Skills.Single().Maximum==79,"debit precedes failed max exactly no compensation");server.Npc.BeforeHostCall=null;
});
await Test("network-state-excludes-credentials-and-other-players",async()=>{
    string path=await Prepared("privacy");await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);await LoginSelect(b,"bobby",2);await Open(b);await Open(a);await a.Call(BusinessOp.EventsRequest,new BusinessEventsRequest());
    string wire=string.Join('\n',a.Observed.Select(p=>Encoding.UTF8.GetString(p.Payload)));Check(!wire.Contains("bobby")&&!wire.Contains("乙角色")&&!wire.Contains("PasswordHash")&&!wire.Contains("Salt")&&!wire.Contains(Password),"no private global state or credentials in response");
    var wrongVersion=await a.Raw(BusinessOp.StateRequest,"{\"version\":9,\"requestId\":\"bad-version\"}");Check(wrongVersion.Json<ActionResult>().Error=="unsupported_version","protocol version rejected");
});
await Test("explicit-npc-grant-and-exact-test-station-required",async()=>{
    string path=await RegisterDirectory("station-grants");var noGrant=ImportActor("alice","无授权角色");noGrant.AuthorizedBusinessNpcs=[];var wrongStation=ImportActor("bobby","远处角色");wrongStation.X=1608;
    using(var store=new BusinessStore(path))store.Import(Import(noGrant,wrongStation));await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);await LoginSelect(b,"bobby",2);
    Check((await a.Call(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=npc})).Json<ActionResult>().Error=="npc_contact_context_unverified","same source point without explicit imported grant refused");
    Check((await b.Call(BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=npc})).Json<ActionResult>().Error=="npc_contact_context_unverified","grant alone without exact station refused");Check(!(await State(a)).CanContactLiFengShou&&!(await State(b)).CanContactLiFengShou,"UI receives capability truth");Check((await State(a)).PresentationStation is null&&(await State(b)).PresentationStation is null,"no presentation without grant and exact source station");
});

await Test("null-and-quoted-number-requests-stay-malformed-and-owned",async()=>{
    string path=await Prepared("strict-wire");await using(var server=new BusinessServer(new(data,path,maps,0))){await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);var view=await Open(a);
        foreach(string field in new[]{"session","option"}){var obj=JsonSerializer.SerializeToNode(Choice(view,"送我去桑耕地图") with{RequestId="null-"+field},WireJson.Options)!;obj[field]=null;Check((await a.Raw(BusinessOp.NpcChoose,obj.ToJsonString())).Json<ActionResult>().Error=="malformed_payload","explicit null string rejected without peer task fault");}
        foreach(var spec in new[]{(Op.CharacterSelect,"{\"version\":1,\"requestId\":\"quoted-id\",\"characterId\":\"1\"}"),(BusinessOp.EventsRequest,"{\"version\":1,\"requestId\":\"quoted-after\",\"after\":\"0\"}")})Check((await a.Raw(spec.Item1,spec.Item2)).Json<ActionResult>().Error=="malformed_payload","quoted integer is not a typed integer");
        var choice=JsonSerializer.SerializeToNode(Choice(view,"送我去桑耕地图") with{RequestId="quoted-revision"},WireJson.Options)!;choice["revision"]=view.Revision.ToString();Check((await a.Raw(BusinessOp.NpcChoose,choice.ToJsonString())).Json<ActionResult>().Error=="malformed_payload","quoted revision refused");Check((await Choose(a,view,"送我去桑耕地图")).ScriptSucceeded,"malformed requests leave legitimate session usable");}
    using var reopened=new BusinessStore(path);Check(reopened.State.Characters.Count==2,"clean shutdown released store after null negatives");
});
await Test("active-ticket-expiration-before-cache-and-shared-revocation",async()=>{
    string path=await Prepared("expiry");var time=new ManualClock();await using var server=new BusinessServer(new(data,path,maps,0),time);await server.StartAsync();await using var a=await Client.Connect(server.Port);
    var auth=(await a.Call(Op.AuthLogin,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>();await a.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});var request=new EmptyRequest{RequestId="cached-state"};await a.Call(BusinessOp.StateRequest,request);time.Advance(TimeSpan.FromHours(2));
    Check((await a.Call(BusinessOp.StateRequest,request)).Json<ActionResult>().Error=="session_expired_or_revoked","active ticket checked before returning cached authority");Check(!(await a.Call(Op.AuthResume,new ResumeRequest{Token=auth.Token})).Json<AuthResult>().Success,"expired resume refused");
    var current=(await a.Call(Op.AuthLogin,new AuthRequest{Username="alice",Password=Password})).Json<AuthResult>();await using var b=await Client.Connect(server.Port);Check((await b.Call(Op.AuthResume,new ResumeRequest{Token=current.Token})).Json<AuthResult>().Success,"valid shared ticket resume");await b.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});var menu=await Open(b);await a.Call(Op.Logout,new EmptyRequest());
    Check((await b.Call(BusinessOp.NpcChoose,Choice(menu,"送我去桑耕地图"))).Json<ActionResult>().Error=="session_expired_or_revoked","other endpoint logout revokes active ticket authority");Check(!server.Npc.HasOwnedInteraction(new(1,1)),"revocation detached current owned menu");
});
await Test("unexpected-peer-fault-shutdown-still-releases-all-owners",async()=>{
    for(int attempt=0;attempt<12;attempt++){
    string path=await Prepared("faulted-peer-"+attempt);var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);server.BeforeHandle=_=>throw new ArithmeticException("isolated unexpected peer fault");
    try{await a.Call(Op.Ping,new EmptyRequest());throw new Exception("expected peer disconnect");}catch(IOException){assertions++;}
    try{await server.DisposeAsync();throw new Exception("expected observable task fault");}catch(ArithmeticException){assertions++;}
    using var reopened=new BusinessStore(path);Check(reopened.State.Characters.Count==2,"fault propagated but canonical store lease released");
    }
});

await Test("accept-fault-with-active-peer-still-joins-before-owner-release",async()=>{
    string path=await Prepared("accept-fault");var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);await Open(a);
    server.AfterAccept=()=>throw new ArithmeticException("isolated unexpected accept fault");await using var rejected=await Client.Connect(server.Port);
    try{await rejected.Call(Op.Ping,new EmptyRequest());throw new Exception("expected accept-side disconnect");}catch(IOException){assertions++;}
    try{await server.DisposeAsync();throw new Exception("expected observable accept fault");}catch(ArithmeticException ex){Check(ex.Message=="isolated unexpected accept fault","original accept error preserved");}
    using var reopened=new BusinessStore(path);Check(reopened.State.Characters.Count==2,"active peer drained before canonical lease reopens");
});

await Test("legacy-default-authentication-and-save-mode-preserved",async()=>{
    string path=Dir("legacy-auth");uint character;
    await using(var legacy=new Jianxia2.Server.GameServer(new(){Port=0,DataDirectory=path}))
    {
        await legacy.StartAsync();await using var c=await Client.Connect(legacy.Port);
        var auth=(await c.Call(Op.AuthRegister,new AuthRequest{Username="legacytest",Password=Password})).Json<AuthResult>();Check(auth.Success&&auth.RuntimeMode=="demo-fixture","old default remains explicit demo profile");
        Check(!(await c.Call(Op.AuthLogin,new AuthRequest{Username="legacytest",Password="incorrect-test-password"})).Json<AuthResult>().Success,"legacy wrong password still rejected");
        Check((await c.Call(Op.AuthLogin,new AuthRequest{Username="legacytest",Password=Password})).Json<AuthResult>().Success,"shared credential routine keeps old login");
        var created=(await c.Call(Op.CharacterCreate,new CharacterCreateRequest{Name="历史测试"})).Json<CharacterListResult>();character=created.Characters.Single().Id;Check(character==10001&&created.Characters.Single().MapId==10001&&created.Characters.Single().Level==1,"old demo creation fields not silently migrated");
    }
    await using(var reload=new Jianxia2.Server.GameServer(new(){Port=0,DataDirectory=path}))
    {await reload.StartAsync();await using var c=await Client.Connect(reload.Port);var result=(await c.Call(Op.AuthLogin,new AuthRequest{Username="legacytest",Password=Password})).Json<AuthResult>();Check(result.Success&&result.Characters.Single().Id==character,"legacy password and owned character reload");}
    Check(File.Exists(Path.Combine(path,"state.json"))&&!File.Exists(Path.Combine(path,"business-world.json")),"legacy and business schemas remain separate");
});
await Test("terminal-source-say-message-is-not-lost-at-protocol-boundary",async()=>{
    string path=await Prepared("terminal-say",false);await using var server=new BusinessServer(new(data,path,maps,0));await server.StartAsync();await using var a=await Client.Connect(server.Port);await LoginSelect(a,"alice",1);var view=await Open(a);var confirm=(await Choose(a,view,"学习桑耕技能")).Dialogue!;var cancelled=await Choose(a,confirm,"让我再考虑考虑");Check(cancelled.Dialogue is null&&cancelled.ScriptSucceeded,"source closes menu after Say without options");await a.Call(BusinessOp.EventsRequest,new BusinessEventsRequest());
    Check(a.Events.Any(e=>e.Kind=="Say"&&e.ChoiceCount==0&&e.Text.Contains("想清楚再来吧"))&&a.Events.All(e=>e.CharacterId==1),"full terminal source text and explicit owner delivered");Check((await State(a)).Skills.Count==0,"cancel did not grant a skill");
});

await Test("training-arithmetic-source-vectors-and-new-domain",()=>{assertions+=TrainingArithmeticChecks.Run();return Task.CompletedTask;});
await Test("training-authority-snapshot-and-actual-tcp",async()=>{assertions+=await TrainingHostChecks.Run(data,maps,Dir("training"));});
await Test("training-active-reload-start-failure-and-near-budget",async()=>{assertions+=await TrainingLifecycleChecks.Run(data,maps,Dir("training-lifecycle"));});
string report=JsonSerializer.Serialize(new{scenarios=scenarios.Count,assertions,passed=scenarios,transport="actual loopback TCP",auth="isolated actual local registration and PBKDF2 login",initialState="explicit trusted offline NEW fixtures only"},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"report.json"),report);Console.WriteLine(report);

sealed class Client:IAsyncDisposable
{
    private readonly TcpClient _client=new();private NetworkStream Stream=>_client.GetStream();private bool _disposed;
    public List<Packet> Observed{get;}=[];public List<Jianxia2.Shared.BusinessEvent> Events{get;}=[];
    public static async Task<Client> Connect(int port){var c=new Client();await c._client.ConnectAsync("127.0.0.1",port);return c;}
    public async Task<Packet> Call(ushort op,Versioned value){if(value.RequestId.Length==0)value=value with{RequestId=Guid.NewGuid().ToString("N")};return await Send(op,WireJson.Encode((object)value),value.RequestId);}
    public async Task<Packet> Raw(ushort op,string text){using var d=JsonDocument.Parse(text);string id=d.RootElement.TryGetProperty("requestId",out var p)?p.GetString()??"":"";return await Send(op,Encoding.UTF8.GetBytes(text),id);}
    private async Task<Packet> Send(ushort op,byte[] bytes,string id)
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(10));await FrameCodec.WriteAsync(Stream,op,bytes,timeout.Token);
        for(;;){var p=await FrameCodec.ReadAsync(Stream,timeout.Token)??throw new IOException("server disconnected");Observed.Add(p);if(p.Opcode==BusinessOp.Event)Events.Add(p.Json<Jianxia2.Shared.BusinessEvent>());using var json=JsonDocument.Parse(p.Payload);string rid=json.RootElement.GetProperty("requestId").GetString()??"";
            if(rid==id||(rid==""&&p.Opcode==Op.Result&&p.Json<ActionResult>().RequestOpcode==op&&p.Json<ActionResult>().Error is "duplicate_json_key" or "unsupported_version"))return p;
        }
    }
    public ValueTask DisposeAsync(){if(!_disposed){_disposed=true;_client.Dispose();}return ValueTask.CompletedTask;}
}

sealed class ManualClock:TimeProvider {private DateTimeOffset _now=DateTimeOffset.Parse("2026-10-05T00:00:00Z");private long _ticks;public override DateTimeOffset GetUtcNow()=>_now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>_ticks;public void Advance(TimeSpan t){_now+=t;_ticks+=(long)t.TotalMilliseconds;}}
