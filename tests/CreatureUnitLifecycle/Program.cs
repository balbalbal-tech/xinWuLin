using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
var npc=ObjGuid.Create(24849,10);
Packet Dead(ObjGuid guid,bool killer=false){var w=new PacketWriter();w.Guid(guid);w.String16("消息");if(killer){w.Guid(OrdinaryRepeatedFixture.HeroGuid);w.String16("侠士");}return new(171,w.ToArray());}
Packet Revive(ObjGuid guid){var w=new PacketWriter();w.Guid(guid);return new(172,w.ToArray());}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();}
async Task Create(OrdinaryRepeatedFixture f)=>await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));
SingleThread.Run(async()=>{
foreach(bool repeated in new[]{false,true})await using(var f=await OrdinaryRepeatedFixture.Open(repeated:repeated)){
 await Enter(f);await Create(f);var c=f.Client;var s=c.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var token=e.CreationIdentity;var movement=c.RepeatedPath;
 await Deliver(f,Dead(npc));Check(s.Project(e).Dead&&e.Snapshot().Body.Values64[3]==75,"171 sets explicit render dead without HP change");
 Check(ReferenceEquals(e,s.Registry.FindController(npc))&&ReferenceEquals(token,e.CreationIdentity)&&ReferenceEquals(movement,c.RepeatedPath)&&!e.Snapshot().Body.Unit.Move.IsMoving,"same creation and stationary state");
 await Deliver(f,Revive(npc));Check(!s.Project(e).Dead&&e.Snapshot().Body.Values64[3]==75,"172 clears only dead");
 await Deliver(f,Dead(npc,true));Check(s.Project(e).Dead,"optional killer tuple accepted");
 await Deliver(f,Dead(ObjGuid.Create(998,10),true));await Deliver(f,Revive(ObjGuid.Create(998,10)));Check(s.Registry.Count==1,"unknown lifecycle does not create");
 await Create(f);Check(!s.Project(e).Dead&&ReferenceEquals(token,e.CreationIdentity),"82 resets dead overlay without recreation");
 await Deliver(f,MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await Deliver(f,Dead(npc));Check(c.Phase==MobileBootstrapPhase.AwaitingLoad&&s.Project(e).Dead,"43 retains lifecycle target");
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));await Deliver(f,Revive(npc));Check(!e.Alive&&s.Registry.Count==0,"83 then lifecycle no-op");
 await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));await Deliver(f,Dead(npc,true));Check(!s.Registry.Active&&c.OrdinaryScope!.Registry.Count==0&&c.Phase==MobileBootstrapPhase.Loading,"44 empty scope ignores lifecycle");
 c.CompleteMapLoad(c.ScopeEpoch);await f.Read();await Deliver(f,Revive(npc));Check(c.Phase==MobileBootstrapPhase.AwaitingEnter,"before42 empty scope no-op");
 f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(c.OrdinaryScope is null,"EOF retires");
}
foreach(string fault in new[]{"missingString","partialKiller","missingKillerString","trailing","reviveTrailing","unknownTruncated"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f);var w=new PacketWriter();w.Guid(fault=="unknownTruncated"?ObjGuid.Create(999,10):npc);
 if(fault!="missingString")w.String16(null);
 if(fault=="partialKiller")w.U8(1);
 if(fault=="missingKillerString")w.Guid(OrdinaryRepeatedFixture.HeroGuid);
 if(fault=="trailing"){w.Guid(default);w.String16(null);w.U8(1);}
 if(fault=="unknownTruncated")w.U16(500);
 var p=fault=="reviveTrailing"?new Packet(172,w.ToArray()):new Packet(171,w.ToArray());
 await Deliver(f,p);Check(f.Client.Phase==MobileBootstrapPhase.Failed,"strict malformed "+fault);
}
await using(var f=await OrdinaryRepeatedFixture.Open(ordinary:false)){await Enter(f);await Deliver(f,Dead(npc));Check(f.Client.Phase==MobileBootstrapPhase.Failed,"nonordinary retains171 rejection");}
});
Console.WriteLine($"PASS {count} targeted checks; synthetic loopback; receiver only");
