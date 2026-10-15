using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool b,string s){if(!b)throw new Exception(s);n++;Console.WriteLine("PASS "+s);}
var npc=ObjGuid.Create(24849,10);var west=new Vector3f(-1,0,0);var none=new Vector3f(0,float.MaxValue,0);
Packet Path(ushort op,Vector3f net,uint count,Vector3f[] points,ObjGuid? id=null,Vector3f? face=null){var w=new PacketWriter();w.Guid(id??npc);w.Vec3(net);w.Vec3(west);if(op==215){w.Vec3(face??none);w.Vec3(points.LastOrDefault());w.F32(0);}w.U32(count);if(op==215){w.U32((uint)points.Length);foreach(var p in points)w.Vec3(p);}return new(op,w.ToArray());}
Packet Transform(ushort op,Vector3f target){var w=new PacketWriter();w.Guid(npc);w.Vec3(target);w.Vec3(west);return new(op,w.ToArray());}
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();}
CreatureCreateBody Body(bool moving=false,float turn=0){var b=OrdinaryRepeatedFixture.Npc();b.Locatable.Position=default;b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values32[10]=BitConverter.SingleToInt32Bits(turn);if(moving)b.Unit.Move=new(){IsMoving=true,FacePosition=new(-1,0,0),TargetPosition=new(-1,0,0),MovePathIndex=17,Points=[new(-1,0,0)]};return b;}
async Task Create(OrdinaryRepeatedFixture f,bool moving=false,float turn=0)=>await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,Body(moving,turn)),OrdinaryRepeatedFixture.HeroGuid));
SingleThread.Run(async()=>{
 await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f,true);var s=f.Client.OrdinaryScope!;var e=s.Registry.FindController(npc)!;var id=e.CreationIdentity;
 Check(e.PathMoving&&e.PathCount==17,"unknown moving82 restores remaining path count without215");s.AdvanceStopCorrections(.1f);Check(Math.Abs(s.Project(e).Position.X+.4f)<.0001,"82 no initial smooth correction");
 await Deliver(f,AttributeCodec.Encode(new(84,npc,ObjectPropertyType.Creature,new[]{new AttributeValue(9,unchecked((uint)BitConverter.SingleToInt32Bits(2)))},new byte[]{0,2,0,0})));s.AdvanceStopCorrections(.1f);Check(Math.Abs(s.Project(e).Position.X+.6f)<.0001,"84 speed affects active path next frame");
 var dead=new PacketWriter();dead.Guid(npc);dead.String16(null);await Deliver(f,new(171,dead.ToArray()));var before=s.Project(e).Position;s.AdvanceStopCorrections(1);Check(s.Project(e).Position==before&&!s.Project(e).Moving,"dead freezes path and run state");await Deliver(f,Path(216,before,17,[]));Check(f.Client.Phase==MobileBootstrapPhase.InMap,"dead216 accepted");var revive=new PacketWriter();revive.Guid(npc);await Deliver(f,new(172,revive.ToArray()));s.AdvanceStopCorrections(1);Check(s.Project(e).Position==new Vector3f(-1,0,0)&&!e.PathMoving,"revive resumes completes and idle");
 await Create(f);Check(ReferenceEquals(id,e.CreationIdentity)&&!e.PathMoving,"82 refresh same entry clears previous path");await Deliver(f,Path(215,new(-.2f,0,0),10,[new(-1,0,0)]));s.AdvanceStopCorrections(.1f);Check(Math.Abs(s.Project(e).Position.X+.46666667f)<.0001,"215 source correction scale formula");
 await Create(f);await Deliver(f,Path(215,default,10,[new(-1,0,0),new(-2,0,0)]));s.AdvanceStopCorrections(.3f);Check(Math.Abs(s.Project(e).Position.X+1.2f)<.0001&&e.PathCount==11,"multi segment distance and cursor");await Deliver(f,Path(216,new(-1.3f,0,0),11,[]));Check(e.PathCount==11,"216 current segment sync");
 await Deliver(f,Transform(64,default));Check(!e.PathMoving,"NEW64 cancels path");await Deliver(f,Path(215,default,0,[new(0,0,1)]));s.AdvanceStopCorrections(.5f);Check(s.Project(e).Position==default,"turnspeed0 never instant turns");
 await Create(f,false,90);await Deliver(f,Path(215,default,0,[new(0,0,1)]));s.AdvanceStopCorrections(.5f);Check(s.Project(e).Position==default&&Math.Abs(e.Snapshot().Body.Locatable.Direction.X+.7071067f)<.0001,"slot10 source half turn");s.AdvanceStopCorrections(.6f);Check(Math.Abs(s.Project(e).Position.Z-.4f)<.0001,"remaining turn time feeds path");
 await Deliver(f,Transform(217,new(2,0,0)));Check(!e.PathMoving&&e.StopCorrectionActive,"217 cancels path and starts stop correction");
 await Deliver(f,Path(215,default,0,[new(-1,0,0)],ObjGuid.Create(999,10)));Check(s.Registry.Count==1,"unknown215 full decode noop");await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));s.AdvanceStopCorrections(1);Check(!e.Alive&&s.Registry.Count==0,"83 retires movement");
 }
 await using(var f=await OrdinaryRepeatedFixture.Open(walk:false)){await Enter(f);await Create(f,true);Check(f.Client.Phase==MobileBootstrapPhase.Failed,"old profile rejects moving82");}
 foreach(string bad in new[]{"empty","nan","count","trailing"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f);var e=f.Client.OrdinaryScope!.Registry.FindController(npc)!;var packet=Path(215,default,0,[new(-1,0,0)]);
 if(bad=="empty")packet=Path(215,default,0,[]);if(bad=="nan")packet=Path(215,default,0,[new(float.NaN,0,0)]);if(bad=="count")packet=Path(216,default,99,[]);if(bad=="trailing")packet=new(215,packet.Payload.Concat(new byte[]{0}).ToArray());await Deliver(f,packet);Check(f.Client.Phase==MobileBootstrapPhase.Failed&&!e.PathMoving,"atomic bounded reject "+bad);
 }
});Console.WriteLine($"PASS {n} targeted checks; synthetic TCP/manual render delta; no server/visual claim");
