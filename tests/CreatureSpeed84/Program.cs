using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int count=0;void Check(bool ok,string n){if(!ok)throw new Exception(n);count++;Console.WriteLine("PASS "+n);}
var npc=ObjGuid.Create(24849,10);
Packet Speed(ObjGuid guid,float speed){return AttributeCodec.Encode(new(84,guid,ObjectPropertyType.Creature,new[]{new AttributeValue(9,unchecked((uint)BitConverter.SingleToInt32Bits(speed)))},new byte[]{0,2,0,0}));}
Packet Stop(){var w=new PacketWriter();w.Guid(npc);w.Vec3(new(1,0,0));w.Vec3(new(1,0,0));return new(217,w.ToArray());}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));}
SingleThread.Run(async()=>{
foreach(bool repeated in new[]{false,true})await using(var f=await OrdinaryRepeatedFixture.Open(repeated:repeated)){
 await Enter(f);var s=f.Client.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var identity=e.CreationIdentity;
 await Deliver(f,Speed(npc,20));Check(e.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(20)&&ReferenceEquals(identity,e.CreationIdentity),"rawbits and same creation");
 var w=new PacketWriter();w.Guid(npc);w.Vec3(default);w.Vec3(new(1,0,0));await Deliver(f,new(64,w.ToArray()));await Deliver(f,Stop());await Deliver(f,Speed(npc,0));s.AdvanceStopCorrections(.03f);
 Check(Math.Abs(s.Project(e).Position.X-.6f)<.0001f,"active217 keeps captured20 despite84zero");s.AdvanceStopCorrections(.03f);Check(!e.StopCorrectionActive,"captured20 completes");
 await Deliver(f,new(64,w.ToArray()));await Deliver(f,Stop());s.AdvanceStopCorrections(.1f);Check(Math.Abs(s.Project(e).Position.X-1f/3)<.0001f,"next217 reads updated zero then source distance floor");
 await Deliver(f,Speed(ObjGuid.Create(999,10),10));Check(s.Registry.Count==1,"unknown noop");
 await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));Check(e.Snapshot().Body.Values32[9]==0&&ReferenceEquals(identity,e.CreationIdentity),"82 resets overlay same entry");
 await Deliver(f,Speed(npc,-0f));Check(e.Snapshot().Body.Values32[9]==unchecked((int)0x80000000),"negativezero rawbits preserved");
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));await Deliver(f,Speed(npc,5));Check(!e.Alive&&s.Registry.Count==0,"83 removes recipient");
}
foreach(string fault in new[]{"negative","nan","infinity","slot","padding","trailing","truncated"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);var e=f.Client.OrdinaryScope!.Registry.FindController(npc)!;var p=Speed(npc,fault=="negative"?-1:fault=="nan"?float.NaN:fault=="infinity"?float.PositiveInfinity:20);
 if(fault=="slot")p=AttributeCodec.Encode(new(84,npc,ObjectPropertyType.Creature,new[]{new AttributeValue(4,1),new AttributeValue(9,unchecked((uint)BitConverter.SingleToInt32Bits(20)))},new byte[]{16,2,0,0}));
 if(fault=="padding")p.Payload[11]=128;
 if(fault=="trailing")p=new(84,p.Payload.Concat(new byte[]{1}).ToArray());
 if(fault=="truncated")p=new(84,p.Payload[..^1]);
 await Deliver(f,p);Check(f.Client.Phase==MobileBootstrapPhase.Failed&&e.Snapshot().Body.Values32[9]==0,"atomic reject "+fault);
}
});Console.WriteLine($"PASS {count} targeted checks; synthetic TCP, no producer/engine claim");
