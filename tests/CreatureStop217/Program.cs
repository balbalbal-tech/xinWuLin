using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
var npc=ObjGuid.Create(24849,10);
Packet Transform(ushort opcode,ObjGuid guid,Vector3f pos,Vector3f dir){var w=new PacketWriter();w.Guid(guid);w.Vec3(pos);w.Vec3(dir);return new(opcode,w.ToArray());}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();}
async Task Create(OrdinaryRepeatedFixture f,float speed=0){var b=OrdinaryRepeatedFixture.Npc();b.Values32[9]=BitConverter.SingleToInt32Bits(speed);await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,b),OrdinaryRepeatedFixture.HeroGuid));}
SingleThread.Run(async()=>{
Check(BitConverter.SingleToInt32Bits(2.1474836E+09f)==0x4f000000,"exact original float sentinel bits");
foreach(bool repeated in new[]{false,true})await using(var f=await OrdinaryRepeatedFixture.Open(repeated:repeated)){
 await Enter(f);await Create(f);var c=f.Client;var s=c.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var id=e.CreationIdentity;var hero=c.RepeatedPath;
 await Deliver(f,Transform(64,npc,default,new(0,0,1)));await Deliver(f,Transform(217,npc,new(3,0,0),new(2,0,0)));
 Check(e.StopCorrectionActive&&e.StopTarget==new Vector3f(3,0,0)&&e.Snapshot().Body.Locatable.Position==default,"217 sets target without snapping");
 Check(e.Snapshot().Body.Locatable.Direction==new Vector3f(1,0,0)&&s.Project(e).HeadingDegrees==90,"direction normalized immediately");
 s.AdvanceStopCorrections(.1f);Check(Math.Abs(s.Project(e).Position.X-1)<.0001f&&e.StopCorrectionActive,"distance/.3 stop advance");
 s.AdvanceStopCorrections(.21f);Check(s.Project(e).Position==new Vector3f(3,0,0)&&!e.StopCorrectionActive,"completion exact target no overshoot");
 Check(ReferenceEquals(id,e.CreationIdentity)&&ReferenceEquals(hero,c.RepeatedPath)&&!e.Snapshot().Body.Unit.Move.IsMoving&&e.Snapshot().Body.Values64[3]==75,"same creation Hero HP and no Run");
 await Deliver(f,Transform(217,npc,new(6,0,0),new(0,2147483648f,0)));Check(e.Snapshot().Body.Locatable.Direction==new Vector3f(1,0,0),"sentinel preserves old direction");
 s.AdvanceStopCorrections(.1f);float old=s.Project(e).Position.X;await Deliver(f,Transform(217,npc,new(-2,0,0),new(-1,0,0)));Check(s.Project(e).Position.X==old&&e.StopTarget!.Value.X==-2,"replacement rebases current position");
 s.AdvanceStopCorrections(.31f);Check(s.Project(e).Position.X==-2&&!e.StopCorrectionActive,"replacement completes");
 await Deliver(f,Transform(217,npc,new(5,0,0),new(0,0,1)));await Deliver(f,Transform(64,npc,new(10,0,0),new(1,0,0)));s.AdvanceStopCorrections(1);Check(s.Project(e).Position.X==10&&!e.StopCorrectionActive,"NEW64 supersedes correction");
 await Deliver(f,Transform(217,npc,new(20,0,0),new(1,0,0)));await Create(f,20);Check(!e.StopCorrectionActive&&!e.HasRelocation,"NEW82 resets correction same entry");
 await Deliver(f,Transform(64,npc,default,new(0,0,1)));await Deliver(f,Transform(217,npc,new(1,0,0),new(1,0,0)));s.AdvanceStopCorrections(.06f);Check(s.Project(e).Position.X==1&&!e.StopCorrectionActive,"rawF32 speed exceeds distance/.3");
 var w=new PacketWriter();w.Guid(npc);w.String16(null);await Deliver(f,new(171,w.ToArray()));await Deliver(f,Transform(217,npc,new(4,0,0),new(1,0,0)));s.AdvanceStopCorrections(.31f);Check(s.Project(e).Dead&&s.Project(e).Position.X==4,"dead does not skip stop smoothing");
 await Deliver(f,Transform(217,ObjGuid.Create(999,10),new(7,0,0),new(1,0,0)));Check(s.Registry.Count==1,"unknown noop");
 await Deliver(f,Transform(217,npc,new(8,0,0),new(1,0,0)));await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));s.AdvanceStopCorrections(1);Check(!e.Alive&&s.Registry.Count==0,"83 oldentry cannot advance");
 await Create(f);Check(!ReferenceEquals(e.CreationIdentity,s.Registry.FindController(npc)!.CreationIdentity)&&!s.Registry.FindController(npc)!.StopCorrectionActive,"rebuild has no old target");
 f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(!s.Registry.Active,"EOF retires correction owner");
}
foreach(string fault in new[]{"zero","belowSentinel","nan","speed","trailing"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f,fault=="speed"?-1:0);var p=Transform(217,npc,new(1,0,2),new(1,0,0));
 if(fault=="zero")p=Transform(217,npc,new(1,0,2),default);
 if(fault=="belowSentinel")p=Transform(217,npc,new(1,0,2),new(0,MathF.BitDecrement(2147483648f),0));
 if(fault=="nan")p=Transform(217,npc,new(float.NaN,0,2),new(1,0,0));
 if(fault=="trailing")p=new(217,p.Payload.Concat(new byte[]{0}).ToArray());
 await Deliver(f,p);Check(f.Client.Phase==MobileBootstrapPhase.Failed,"bounded guard "+fault);
}
});
Console.WriteLine($"PASS {count} targeted checks; synthetic loopback/manual presentation delta; no producer or engine claim");
