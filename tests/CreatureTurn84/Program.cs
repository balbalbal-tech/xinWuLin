using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool b,string s){if(!b)throw new Exception(s);n++;Console.WriteLine("PASS "+s);}
var npc=ObjGuid.Create(24849,10);
Packet Attr(float? speed,float? turn,ObjGuid? id=null){var v=new List<AttributeValue>();byte mask=0;if(speed.HasValue){mask|=2;v.Add(new(9,unchecked((uint)BitConverter.SingleToInt32Bits(speed.Value))));}if(turn.HasValue){mask|=4;v.Add(new(10,unchecked((uint)BitConverter.SingleToInt32Bits(turn.Value))));}return AttributeCodec.Encode(new(84,id??npc,ObjectPropertyType.Creature,v,new byte[]{0,mask,0,0}));}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();var b=OrdinaryRepeatedFixture.Npc();b.Locatable.Position=default;b.Values32[9]=BitConverter.SingleToInt32Bits(4);await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,b),OrdinaryRepeatedFixture.HeroGuid));}
SingleThread.Run(async()=>{
 await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);var s=f.Client.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var identity=e.CreationIdentity;
 await Deliver(f,Attr(2,90));var b=e.Snapshot().Body;
 Check(b.Values32[9]==BitConverter.SingleToInt32Bits(2)&&b.Values32[10]==BitConverter.SingleToInt32Bits(90),"paired raw9/10 applied");
 Check(ReferenceEquals(identity,e.CreationIdentity),"same creation");
 var w=new PacketWriter();w.Guid(npc);w.Vec3(default);w.Vec3(new(-1,0,0));w.Vec3(new(0,float.MaxValue,0));w.Vec3(new(0,0,1));w.F32(0);w.U32(0);w.U32(1);w.Vec3(new(0,0,1));await Deliver(f,new(215,w.ToArray()));
 s.AdvanceStopCorrections(.5f);Check(Math.Abs(e.Snapshot().Body.Locatable.Direction.X+.7071067f)<.0001,"84 turn90 drives live path half turn");
 await Deliver(f,Attr(null,180));s.AdvanceStopCorrections(.25f);Check(Math.Abs(e.Snapshot().Body.Locatable.Direction.Z-1)<.0001,"turn-only update affects next path frame");
 await Deliver(f,Attr(null,BitConverter.Int32BitsToSingle(unchecked((int)0x80000000))));Check(e.Snapshot().Body.Values32[10]==unchecked((int)0x80000000),"negative zero rawbits preserved");
 await Deliver(f,Attr(1,2,ObjGuid.Create(999,10)));Check(s.Registry.Count==1,"unknown no creation");
 var original=OrdinaryRepeatedFixture.Npc();await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,original),OrdinaryRepeatedFixture.HeroGuid));Check(e.Snapshot().Body.Values32[10]==original.Values32[10],"82 clears turn overlay");
 }
 foreach(var invalid in new[]{float.NaN,float.PositiveInfinity,-1f})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);var e=f.Client.OrdinaryScope!.Registry.FindController(npc)!;await Deliver(f,Attr(2,invalid));
 Check(f.Client.Phase==MobileBootstrapPhase.Failed&&e.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(4)&&e.Snapshot().Body.Values32[10]==0,"invalid second value atomic "+invalid);
 }
});
Console.WriteLine($"PASS {n} targeted checks; synthetic TCP/manual delta only");
