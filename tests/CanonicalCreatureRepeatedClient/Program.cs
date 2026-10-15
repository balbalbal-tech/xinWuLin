using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
var checks=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks.Add(name);Console.WriteLine("PASS "+name);}
SingleThread.Run(async()=>{
using var navDoc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
var nav=NavigationMesh.FromJson(navDoc.RootElement);var npc=ObjGuid.Create(24849,10);
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"geometry owner complete");Check((await f.Read()).Opcode==45,"unchanged45");await f.EnterHero();f.Client.RepeatedPath!.SetNavigation(nav);}
async Task Npc(OrdinaryRepeatedFixture f){await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));await f.WaitIncoming();f.Client.Pump();}
async Task Speed(OrdinaryRepeatedFixture f){await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(17,23,4)));await f.WaitIncoming();f.Client.Pump();var ack=await f.Read();Check(ack.Opcode==57&&MobileWorldCodec.DecodeSpeedAcknowledgment(new(ack.Opcode,ack.Payload))==new MobileSpeedAcknowledgment(17,23),"original56 creates ordered exact57");}
await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);var c=f.Client;var r=c.RepeatedPath!;var scope=c.OrdinaryScope!;
 Check(!r.CanClick&&!c.RequestRepeatedPath(new(22,0,30)),"movement blocked before56");await Npc(f);
 Check(scope.Registry.Count==1&&ReferenceEquals(c.RepeatedPath,r)&&!r.CanClick,"NPC82 admitted afterHero before56 and57");await Speed(f);
 Check(r.CanClick&&c.RequestRepeatedPath(new(22,0,30)),"combined clickA");var a=await f.Read();Check(a.Opcode==47,"clickA emits47");
 var old=r.ActiveOperation!;Check(c.RequestRepeatedPath(new(20,0,32)),"combined replacementB");var b=await f.Read();Check(b.Opcode==47,"replacementB emits47 without invented49A");
 Check(!r.TryComplete(old)&&r.ActiveOperation is not null,"old completion cannot stopB");Check(c.RequestRepeatedStop(),"Space stops currentB");var stop=await f.Read();Check(stop.Opcode==49&&!MobileWorldCodec.DecodeStopRequest(new(stop.Opcode,stop.Payload)).IsKeepServerMoving,"Space original49 keepservermoving false");
 Check(c.RequestRepeatedPath(r.Motion.Position),"zero path accepted");Check((await f.Read()).Opcode==47&&(await f.Read()).Opcode==49,"zero path47 then49 FIFO");
 Check(c.RequestRepeatedPath(new(22,0,30)),"click before NPC removal");await f.Read();await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();
 Check(ReferenceEquals(r,c.RepeatedPath)&&r.ActiveOperation is not null&&scope.Registry.Count==0,"Creature83 leaves Hero movement owner intact");Check(c.RequestRepeatedStop(),"Space remains usable afterCreature83");await f.Read();await Npc(f);
 Check(c.RequestRepeatedPath(new(22,0,30)),"click before43");await f.Read();await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);
 Check(r.IsRetired&&c.RepeatedPath is null&&c.TransitionMotion is {Moving:false}&&ReferenceEquals(scope,c.OrdinaryScope)&&scope.Registry.Count==1,"43 freezes Hero and retains NPCscope");
 Check(!c.RequestRepeatedPath(new(22,0,30))&&!c.RequestRepeatedStop(),"43 disables movement input");await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(npc));await f.WaitIncoming();c.Pump();Check(scope.Registry.Count==0,"43 admits Creature83");
 await f.SendWorld(MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);
 Check(!scope.Registry.Active&&!ReferenceEquals(scope,c.OrdinaryScope)&&c.RepeatedPath is null,"sameinstance44 retires old combined scopes");c.CompleteMapLoad(c.ScopeEpoch);await f.Read();await f.EnterHero();c.RepeatedPath!.SetNavigation(nav);Check(!ReferenceEquals(r,c.RepeatedPath)&&!c.RepeatedPath.CanClick,"new map creates fresh movement awaiting56");await Speed(f);
 var fresh=c.RepeatedPath;var next=c.OrdinaryScope!;f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(fresh!.IsRetired&&!next.Registry.Active&&c.RepeatedPath is null&&c.OrdinaryScope is null,"EOF retires both owners");
}
foreach(var mode in new[]{MobileBootstrapClient.OrdinaryCreatureRuntimeMode,"new-mobile-repeated-v1"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 var id=f.Client.SendControl(Op.AuthRegister,new AuthRequest{Username="fixture",Password="fixture_only"});await f.Read();await f.Send(Op.AuthResult,new AuthResult{RequestId=id,RuntimeMode=mode,Success=true});await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);Check(f.Client.Failure=="mobile_runtime_profile_mismatch","combined rejects mismatched exactauth "+mode);
}
await using(var f=await OrdinaryRepeatedFixture.Open(repeated:false)){
 var id=f.Client.SendControl(Op.AuthRegister,new AuthRequest{Username="fixture",Password="fixture_only"});await f.Read();await f.Send(Op.AuthResult,new AuthResult{RequestId=id,RuntimeMode=MobileBootstrapClient.OrdinaryCreatureRepeatedRuntimeMode,Success=true});await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);Check(true,"oldstatic rejects new combined server");
}
foreach(bool hp in new[]{false,true}){try{using var bad=new MobileBootstrapClient(true,enableOnePath:!hp,enableOwnerHpAdmission:hp,enableOrdinaryCreature:true,enableRepeatedPath:hp);throw new Exception("invalid capability accepted");}catch(ArgumentException){Check(true,"onepath/HP conflicts remain "+hp);}}
foreach(string bad in new[]{"early56","duplicate56","owner49"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 if(bad=="early56"){await f.Authenticate();await f.Loading();}else{await Enter(f);await Speed(f);}
 if(bad=="owner49")await f.SendWorld(MobileWorldCodec.EncodeStopNotification(new(OrdinaryRepeatedFixture.HeroGuid,17,new(20,0,30),new(0,0,1))));else await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(17,23,4)));
 await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);Check(f.Client.OrdinaryScope is null&&f.Client.RepeatedPath is null,"invalid movement retires both "+bad);
}
});
Console.WriteLine($"PASS {checks.Count} checks");if(args.Length==1)File.WriteAllText(args[0],JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,syntheticPeer=true}));
