using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
var checks=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);Console.WriteLine("PASS "+name);}
async Task Enter(MapTransitionFixture f){await f.Authenticate();await f.Loading();Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"initial load ready");var p=await f.Read();Check(p.Opcode==45&&p.Payload.Length==0,"original empty45 only");await f.EnterHero();}
var load=MobileWorldCodec.EncodeLoadMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance,new(20,0,30,0)));
foreach(bool leaveFirst in new[]{false,true}) await using(var f=await MapTransitionFixture.Open()){
 await Enter(f);var c=f.Client;var old=c.Presentation.Hero;long epoch=c.ScopeEpoch;long connection=c.ConnectionGeneration;long auth=c.AuthenticationGeneration;
 if(leaveFirst){await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);Check(ReferenceEquals(old,c.Presentation.Hero)&&c.Objects.Count==1&&c.ScopeEpoch==epoch,"43 retains old entity and scope");}
 for(int cycle=0;cycle<3;cycle++){
  await f.SendWorld(load);await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);
  Check(c.ScopeEpoch==++epoch&&c.Objects.Count==0&&c.Presentation.Hero is null,"44 creates new local scope and deletes entities even sameinstance");
  Check(!c.CompleteMapLoad(epoch-1),"retired callback cannot emit45");
  await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(MapTransitionFixture.HeroGuid));await f.WaitIncoming();c.Pump();Check(c.Phase==MobileBootstrapPhase.Loading,"decoded83 sees empty loading entity set");
  Check(c.CompleteMapLoad(epoch)&&!c.CompleteMapLoad(epoch),"current callback emits45 once");var p=await f.Read();Check(p.Opcode==45&&p.Payload.Length==0,"transition keeps empty45 schema");await f.EnterHero();
  Check(c.ConnectionGeneration==connection&&c.AuthenticationGeneration==auth&&c.Phase==MobileBootstrapPhase.InMap,"same connection auth owner survives transition");Check(!ReferenceEquals(old,c.Presentation.Hero),"same GUID creation is fresh");old=c.Presentation.Hero;
 }
}
foreach(string bad in new[]{"44-loading","44-awaiting","42-early","82-early","wrong-owner","wrong-instance","malformed83","unknown"}) await using(var f=await MapTransitionFixture.Open()){
 await Enter(f);var c=f.Client;if(bad is not ("wrong-owner" or "wrong-instance")){await f.SendWorld(load);await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);}
 if(bad=="44-awaiting"){c.CompleteMapLoad(c.ScopeEpoch);await f.Read();}
 var packet=bad switch{
 "42-early"=>MobileWorldCodec.EncodeEnterMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance,MapTransitionFixture.Position,new(0,0,1))),
 "82-early"=>MobileWorldCodec.EncodeCreateObject(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Hero()),MapTransitionFixture.HeroGuid),
 "wrong-owner"=>MobileWorldCodec.EncodeLoadMap(new(ObjGuid.Create(88,11),MapTransitionFixture.Instance,new(20,0,30,0))),
 "wrong-instance"=>MobileWorldCodec.EncodeLoadMap(new(MapTransitionFixture.HeroGuid,InstGuid.Create(2,25,1),new(20,0,30,0))),
 "malformed83"=>new Jianxia2.MobileWorldProtocol.Packet(83,[1]),
 "unknown"=>new Jianxia2.MobileWorldProtocol.Packet(999,[]),_=>load};
 await f.SendWorld(packet);await f.WaitIncoming();c.Pump();Check(c.Phase==MobileBootstrapPhase.Failed,"bounded failure "+bad);
}
await using(var f=await MapTransitionFixture.Open()){
 await Enter(f);var c=f.Client;await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);
 string id=c.SendControl(Op.CharacterLeave,new EmptyRequest());Check(c.Phase==MobileBootstrapPhase.Leaving&&c.Presentation.Map is null,"user may cancel AwaitingLoad");var p=await f.Read();Check(p.Opcode==Op.CharacterLeave,"cancel retains original control schema");
 await f.Send(Op.Result,new ActionResult{RequestId=id,RequestOpcode=Op.CharacterLeave,Success=true});await f.Until(()=>c.Phase==MobileBootstrapPhase.Authenticated);await f.SendWorld(load);await f.Until(()=>c.Phase==MobileBootstrapPhase.Failed);Check(c.Failure=="mobile_load_owner_or_phase","local leave clears selected world owner");
}
foreach(bool prefix43 in new[]{false,true}) await using(var f=await MapTransitionFixture.Open()){
 await Enter(f);var c=f.Client;if(prefix43){await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(MapTransitionFixture.HeroGuid,MapTransitionFixture.Instance)));await f.Until(()=>c.Phase==MobileBootstrapPhase.AwaitingLoad);}else{await f.SendWorld(load);await f.Until(()=>c.Phase==MobileBootstrapPhase.Loading);}
 long retired=c.ScopeEpoch;f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(c.Presentation.Map is null&&c.HeroGuid==default&&!c.CompleteMapLoad(retired),"actual EOF clears transition owner "+prefix43);
}
if(args.Length==1)File.WriteAllText(args[0],JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks}));
Console.WriteLine($"PASS {checks.Count} checks");
