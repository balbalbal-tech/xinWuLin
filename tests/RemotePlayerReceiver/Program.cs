using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
PlayerCreateBody Body(bool moving=false){var b=new PlayerCreateBody {Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=new(10,0,10),Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="另一个真实玩家",CreateConfigId=1011,HasPlayerNavPath=moving}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);if(moving)b.Player.PlayerNavPath=new(){TargetPosition=new(14,0,10),MovePathIndex=7,Points=[new(14,0,10)]};return b;}
Packet Create(PlayerCreateBody b)=>MobileWorldCodec.EncodeCreateObject(new(other,b),hero);
var scope=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);
scope.Receive(Create(Body()));var entry=scope.Registry.FindController(other)!;Check(scope.Project(entry).Asset==OrdinaryAssetContract.Male1011,"finite1011 remote asset");
Packet Motion(ushort op,Vector3f p,uint index=0){var w=new PacketWriter();w.Guid(other);w.U32(123);w.Vec3(p);w.Vec3(new(1,0,0));if(op==47){w.Vec3(new(14,0,10));w.F32(0);w.U32(index);w.U32(1);w.Vec3(new(14,0,10));}else if(op==48)w.U32(index);return new(op,w.ToArray());}
scope.ReceiveRemoteMotion(Motion(47,new(10,0,10)));scope.AdvanceStopCorrections(.25f);Check(scope.Project(entry).Position.X>10&&scope.Project(entry).Moving,"47 advances actual remote path with NEW fast turn");
var before=scope.Project(entry).Position;scope.ReceiveRemoteMotion(Motion(48,new(11,0,10)));Check(scope.Project(entry).Position==before,"48 does not snap");
try{scope.ReceiveRemoteMotion(Motion(48,new(11,0,10),99));throw new Exception("bad count accepted");}catch(InvalidDataException){Check(scope.Project(entry).Position==before,"bad48 atomic");}
scope.ReceiveRemoteMotion(Motion(49,new(11,0,10)));scope.AdvanceStopCorrections(.5f);Check(!scope.Project(entry).Moving&&scope.Project(entry).Position==new Vector3f(11,0,10),"49 smoothstop completes");
scope.Receive(Create(Body(true)));Check(ReferenceEquals(entry,scope.Registry.FindController(other))&&scope.Project(entry).Moving,"moving82 restores remaining path without47");scope.AdvanceStopCorrections(.25f);Check(scope.Project(entry).Position.X>10,"moving82 advances");
var bad=Body();bad.Player.CreateConfigId=9999;try{scope.Receive(Create(bad));throw new Exception("asset accepted");}catch(InvalidDataException){Check(ReferenceEquals(entry,scope.Registry.FindController(other)),"bad asset no replacement");}
var third=ObjGuid.Create(99,11);try{scope.Receive(MobileWorldCodec.EncodeCreateObject(new(third,Body()),hero));throw new Exception("capacity accepted");}catch(InvalidOperationException){Check(scope.Registry.Count==1,"remote capacity1");}
scope.Receive(MobileWorldCodec.EncodeRemoveObject(other));Check(!entry.Alive&&scope.Registry.Count==0,"83 retires");scope.Receive(Create(Body()));Check(!ReferenceEquals(entry.CreationIdentity,scope.Registry.FindController(other)!.CreationIdentity),"sameGUID freshcreation");scope.Retire();Check(!scope.Registry.Active,"map retirement");
using var facade=new MobileBootstrapClient(requireGodotPresentation:true,enableOrdinaryCreature:true,enableRepeatedPath:true,enableTwoPlayer:true);Check(facade.EnableTwoPlayer,"exact capability constructed");
try{using var invalid=new MobileBootstrapClient(requireGodotPresentation:true,enableOrdinaryCreature:true,enableRepeatedPath:true,enableTwoPlayer:true,enableCrossMap:true);throw new Exception("cross accepted");}catch(ArgumentException){Check(true,"crossmap conflict");}
Console.WriteLine($"PASS {checks} remote-player targeted checks");
