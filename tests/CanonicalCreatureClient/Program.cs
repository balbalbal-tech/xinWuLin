using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
var checks=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);Console.WriteLine("PASS "+name);}
var npc=ObjGuid.Create(24849,10);
async Task Enter(OrdinaryCreatureFixture f){await f.Authenticate();await f.Loading();Check(f.Client.OrdinaryScope is { Registry.Active:true },"44 creates live ordinary scope");Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"same owner completes map");var p=await f.Read();Check(p.Opcode==45&&p.Payload.Length==0,"existing empty45 schema");await f.EnterHero();}
async Task SendNpc(OrdinaryCreatureFixture f,CreatureCreateBody? b=null){await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(npc,b??OrdinaryCreatureFixture.Npc()),OrdinaryCreatureFixture.HeroGuid));await f.WaitIncoming();f.Client.Pump();}
await using(var f=await OrdinaryCreatureFixture.Open()){
 await Enter(f);var c=f.Client;var scope=c.OrdinaryScope!;await SendNpc(f);var e=scope.Registry.FindController(npc)!;
 Check(c.Phase==MobileBootstrapPhase.InMap&&scope.Registry.Count==1&&c.Objects.Count==1,"Creature uses sole registry and Hero remains separate");
 Check(e.Snapshot().Body.Values64[3]==75&&e.Snapshot().Body.Locatable.SpawnElapsedMilliseconds==1234&&e.Snapshot().Body.Locatable.LifeTimeMilliseconds==-1,"actual nonzero stats and age/lifetime raw preserved");
 var creation=e.CreationIdentity;var refresh=OrdinaryCreatureFixture.Npc();refresh.Values64[3]=60;refresh.Locatable.SpawnElapsedMilliseconds=2000;await SendNpc(f,refresh);
 Check(ReferenceEquals(e,scope.Registry.FindController(npc))&&ReferenceEquals(creation,e.CreationIdentity)&&e.RefreshCount==1&&e.Snapshot().Body.Values64[3]==60,"refresh changes snapshot not creation");
 Check(e.ConfigureCount==1&&e.PostInitCount==1,"refresh does not configure/postinit again");
 await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(!e.Alive&&scope.Registry.Count==0,"83 retires exact entry");await SendNpc(f);
 Check(!ReferenceEquals(creation,scope.Registry.FindController(npc)!.CreationIdentity),"sameGUID83/82 creates fresh identity");
 await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);
 Check(ReferenceEquals(scope,c.OrdinaryScope)&&scope.Registry.Count==1,"43 keeps ordinary scope");
 await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(scope.Registry.Count==0&&c.Phase==MobileBootstrapPhase.AwaitingLoad,"43 followed83 deletes old entity");
 await f.SendWorld(MobileWorldCodec.EncodeLoadMap(new(OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance,new(20,0,30,0))));await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);
 Check(!scope.Registry.Active&&!ReferenceEquals(scope,c.OrdinaryScope),"sameinstance44 replaces scope");
 foreach(bool ready in new[]{false,true}){if(ready){c.CompleteMapLoad(c.ScopeEpoch);await f.Read();}await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(c.Phase==(ready?MobileBootstrapPhase.AwaitingEnter:MobileBootstrapPhase.Loading)&&c.OrdinaryScope!.Registry.Count==0,"83 loading/awaiting empty noop "+ready);}
}
foreach(string mode in new[]{"before42","beforeHero","direction","lifetime0","lifetime1","weapons","master","wrongguid","wronginstance","remoteplayer","malformed83"})await using(var f=await OrdinaryCreatureFixture.Open()){
 await f.Authenticate();await f.Loading();var c=f.Client;
 if(mode!="before42"){c.CompleteMapLoad(c.ScopeEpoch);await f.Read();if(mode=="beforeHero"){await f.SendWorld(MobileWorldCodec.EncodeEnterMap(new(OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance,OrdinaryCreatureFixture.Position,new(0,0,1))));await f.Until(()=>c.Phase==MobileBootstrapPhase.InMap);}else await f.EnterHero();}
 var b=OrdinaryCreatureFixture.Npc();if(mode=="direction")b.Locatable.Direction=new(0,0,1);if(mode=="lifetime0")b.Locatable.LifeTimeMilliseconds=0;if(mode=="lifetime1")b.Locatable.LifeTimeMilliseconds=1;if(mode=="weapons")b.Values32[24]=9999;if(mode=="master")b.Locatable.MasterGuid=OrdinaryCreatureFixture.HeroGuid;if(mode=="wronginstance")b.Locatable.InstanceGuidConsumedDiscarded=InstGuid.Create(2,25,1);
 if(mode=="malformed83")await f.SendBytes(83,new byte[1]);
 else if(mode=="remoteplayer")await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(88,11),new PlayerCreateBody()),OrdinaryCreatureFixture.HeroGuid));
 else await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(mode=="wrongguid"?ObjGuid.Create(24850,10):npc,b),OrdinaryCreatureFixture.HeroGuid));
 await f.Until(()=>c.Phase==MobileBootstrapPhase.Failed);Check(c.OrdinaryScope is null&&c.Objects.Count==0,"reject and retire "+mode);
}
foreach(string close in new[]{"eof","leave","logout","dispose"})await using(var f=await OrdinaryCreatureFixture.Open()){
 await Enter(f);await SendNpc(f);var c=f.Client;var scope=c.OrdinaryScope!;
 if(close=="eof"){f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);}else if(close=="leave")c.SendControl(Op.CharacterLeave,new EmptyRequest());else if(close=="logout")c.SendControl(Op.Logout,new EmptyRequest());else c.Dispose();
 Check(!scope.Registry.Active&&c.OrdinaryScope is null,"local scope retirement "+close);
}
await using(var f=await OrdinaryCreatureFixture.Open(false)){
 await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();await SendNpc(f);Check(f.Client.Phase==MobileBootstrapPhase.Failed,"legacy bootstrap does not admit canonical tuple");
}
await using(var f=await OrdinaryCreatureFixture.Open()){
 var id=f.Client.SendControl(Op.AuthRegister,new AuthRequest { Username="synthetic",Password="synthetic" });await f.Read();await f.Send(Op.AuthResult,new AuthResult { RequestId=id,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Success=true });await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);Check(f.Client.Failure=="mobile_runtime_profile_mismatch","exact auth profile required");
}
try{using var bad=new MobileBootstrapClient(true,enableOnePath:true,enableOrdinaryCreature:true);throw new Exception("profile conflict accepted");}catch(ArgumentException){Check(true,"conflicting movement profile rejected");}
var body=OrdinaryCreatureFixture.Npc();try{New_OrdinaryRenderProjection.Project(new(npc,body),OrdinaryCreatureFixture.HeroGuid,OrdinaryCreatureFixture.Instance);throw new Exception("old preview admission broadened");}catch(InvalidDataException){Check(true,"default ordinary preview keeps old age/lifetime restriction");}
Console.WriteLine($"PASS {checks.Count} checks");if(args.Length==1)File.WriteAllText(args[0],JsonSerializer.Serialize(new{status="PASS",syntheticPeer=true,checks=checks.Count,passed=checks}));
