using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
var npc=ObjGuid.Create(24849,10);
Packet Relocate(ObjGuid guid,Vector3f pos,Vector3f dir){var w=new PacketWriter();w.Guid(guid);w.Vec3(pos);w.Vec3(dir);return new(64,w.ToArray());}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();}
async Task Create(OrdinaryRepeatedFixture f)=>await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));
SingleThread.Run(async()=>{
foreach(bool repeated in new[]{false,true})await using(var f=await OrdinaryRepeatedFixture.Open(repeated:repeated)){
 await Enter(f);await Create(f);var c=f.Client;var s=c.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var identity=e.CreationIdentity;var movement=c.RepeatedPath;
 foreach(var pair in new[]{(new Vector3f(0,0,1),0f),(new Vector3f(1,0,0),90f),(new Vector3f(0,0,-1),180f),(new Vector3f(-1,0,0),-90f)}){
  await Deliver(f,Relocate(npc,new(25,2,35),pair.Item1));var p=s.Project(e);Check(p.Position==new Vector3f(25,2,35)&&Math.Abs(p.HeadingDegrees!.Value-pair.Item2)<.001f,"64 source position/cardinal heading "+pair.Item2);
 }
 Check(ReferenceEquals(e,s.Registry.FindController(npc))&&ReferenceEquals(identity,e.CreationIdentity)&&ReferenceEquals(movement,c.RepeatedPath),"entry creation and Hero unchanged");
 Check(e.Snapshot().Body.Values64[3]==75&&!e.Snapshot().Body.Unit.IsDead&&!e.Snapshot().Body.Unit.Move.IsMoving,"relocate no HP/dead/path side effects");
 await Deliver(f,Relocate(ObjGuid.Create(999,10),new(30,0,40),new(1,0,0)));Check(s.Registry.Count==1&&s.Project(e).Position==new Vector3f(25,2,35),"unknown no creation");
 await Create(f);Check(!e.HasRelocation&&s.Project(e).HeadingDegrees is null&&s.Project(e).Position==OrdinaryRepeatedFixture.Npc().Locatable.Position,"82 reset overlay preserves original facing");
 await Deliver(f,MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await Deliver(f,Relocate(npc,new(31,0,41),new(2,0,0)));Check(s.Project(e).Position.X==31&&s.Project(e).HeadingDegrees==90,"43 scope retains64 with nonunit direction");
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));await Deliver(f,Relocate(npc,new(40,0,40),new(1,0,0)));Check(!e.Alive&&s.Registry.Count==0,"83 then64 noop");
 await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));await Deliver(f,Relocate(npc,new(50,0,50),new(1,0,0)));Check(!s.Registry.Active&&c.OrdinaryScope!.Registry.Count==0&&c.Phase==MobileBootstrapPhase.Loading,"44 retires old coordinate");
 f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(c.OrdinaryScope is null,"EOF retires");
}
foreach(string fault in new[]{"zero","vertical","nan","infinity","short","trailing","82direction"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f);var p=Relocate(npc,new(1,0,2),new(1,0,0));
 if(fault=="zero")p=Relocate(npc,new(1,0,2),default);
 if(fault=="vertical")p=Relocate(npc,new(1,0,2),new(1,1,0));
 if(fault=="nan")p=Relocate(npc,new(float.NaN,0,2),new(1,0,0));
 if(fault=="infinity")p=Relocate(npc,new(1,0,2),new(float.PositiveInfinity,0,0));
 if(fault=="short")p=new(64,p.Payload[..^1]);
 if(fault=="trailing")p=new(64,p.Payload.Concat(new byte[]{0}).ToArray());
 if(fault=="82direction"){var b=OrdinaryRepeatedFixture.Npc();b.Locatable.Direction=new(1,0,0);p=MobileWorldCodec.EncodeCreateObject(new(npc,b),OrdinaryRepeatedFixture.HeroGuid);}
 await Deliver(f,p);Check(f.Client.Phase==MobileBootstrapPhase.Failed,"strict domain "+fault);
}
await using(var f=await OrdinaryRepeatedFixture.Open(ordinary:false)){await Enter(f);await Deliver(f,Relocate(npc,new(1,0,2),new(1,0,0)));Check(f.Client.Phase==MobileBootstrapPhase.Failed,"nonordinary keeps64 rejection");}
});
Console.WriteLine($"PASS {count} targeted checks; synthetic loopback; no producer claim");
