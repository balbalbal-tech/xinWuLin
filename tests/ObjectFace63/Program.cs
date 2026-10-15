using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException || e is TargetInvocationException { InnerException: InvalidDataException or ProtocolException }){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
Packet Create(bool moving=true){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=new(0,0,0),Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,HasPlayerNavPath=moving,PlayerNavPath=moving?new(){TargetPosition=new(10,0,0),MovePathIndex=7,Points=[new(10,0,0)]}:new()}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
Packet Face(Vector3f dir)=>MobileWorldCodec.EncodeObjectFace(new(other,dir));
var wire=Face(new(3,4,5));Check(wire.Payload.Length==20&&MobileWorldCodec.DecodeObjectFace(wire).Direction==new Vector3f(3,4,5),"63 exact20 preserves full Vec3");
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
const BindingFlags all=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var t=typeof(MobileBootstrapClient);
var owner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,all,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",all)!.SetValue(client,owner);t.GetProperty("EnteredMap")!.SetValue(client,new PlayerEnterMap(hero,inst,default,new(1,0,0)));t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.InMap);
var scope=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);t.GetProperty("RemotePlayerScope")!.SetValue(client,scope);scope.Receive(Create());var registry=scope.Registry;var e=registry.FindController(other)!;var identity=e.CreationIdentity;
void Receive(Packet p)=>t.GetMethod("HandleWorld",all)!.Invoke(client,[p]);
Receive(Face(new(0,5,-2)));Check(scope.Project(e).HeadingDegrees==180&&e.PathMoving&&e.PathCount==7&&ReferenceEquals(identity,e.CreationIdentity),"facade63 projects XZ direction preserving path cursor creation");
Check(e.Snapshot().Body.Locatable.Direction==new Vector3f(1,0,0),"63 leaves netDirection unchanged");registry.AdvanceStopCorrections(.1f);Check(Math.Abs(scope.Project(e).HeadingDegrees!.Value-90)<.001&&e.PathCount==7,"next path step overrides face normally");
Receive(Face(default));Check(scope.Project(e).HeadingDegrees==0,"zero direction uses identity not270");Receive(Face(new(0,-9,0)));Check(scope.Project(e).HeadingDegrees==0,"vertical direction flattened before LookRotation identity");
Receive(Face(new(.000001f,0,0)));Check(scope.Project(e).HeadingDegrees==0&&e.LastUnappliedFaceDirection is null,"original Vector3 equality skips near-zero before presentation support test");
Receive(Face(new(1,0,0)));Receive(Face(new(.000001f,0,0)));Check(scope.Project(e).HeadingDegrees==90&&e.LastUnappliedFaceDirection==new Vector3f(.000001f,0,0)&&client.Phase==MobileBootstrapPhase.InMap,"unverified tiny change is recorded without disconnect or invented rotation");
Receive(Face(new(1,0,.000001f)));Check(scope.Project(e).HeadingDegrees==90,"Vector3 original squared epsilon comparison retains equivalent direction");
Receive(MobileWorldCodec.EncodePlayerTurn(new(other,0,-90)));Receive(Face(new(0,2,0)));Check(scope.Project(e).HeadingDegrees==0,"51 then63 shares presentation direction and zero identity");Receive(Face(new(1,0,0)));
var valid=Face(new(0,0,-1));Reject(()=>Receive(new(63,valid.Payload.Concat(new byte[]{1}).ToArray())),"trailing byte atomically rejected");Check(scope.Project(e).HeadingDegrees==90,"malformed leaves old heading");Reject(()=>MobileWorldCodec.EncodeObjectFace(new(other,new(float.NaN,0,0))),"nonfinite NEW bound");
Reject(()=>Receive(MobileWorldCodec.EncodeObjectFace(new(hero,new(0,0,1)))),"Hero AutoWay effects not silently bypassed");
registry.ApplyStopCorrection(other,new(2,0,0),new(1,0,0));Receive(valid);Check(e.StopCorrectionActive&&e.StopTarget==new Vector3f(2,0,0)&&!e.PathMoving,"63 preserves49 Smooth correction");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(other));Check(!registry.ReceiveObjectFace(valid)&&!e.Alive,"removed unknown GUID no recreation");scope.Receive(Create(false));Check(scope.Project(registry.FindController(other)!).HeadingDegrees==90,"new82 has no previous face overlay");
var npc=ObjGuid.Create(24849,10);var nb=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Direction=new(-1,0,0)},Unit=new(){CharPrototypeId=1116}};var nr=new New_DecodedOrdinaryRegistry(hero,1);var ne=nr.Receive82(MobileWorldCodec.EncodeCreateObject(new(npc,nb),hero));nr.ReceiveObjectFace(MobileWorldCodec.EncodeObjectFace(new(npc,new(0,8,0))));Check(ne.PathHeadingDegrees==0&&!ne.PathDriven&&ne.Snapshot().Body.Locatable.Direction==new Vector3f(-1,0,0),"static NPC face does not create path or mutate net state");
registry.Retire();Reject(()=>registry.ReceiveObjectFace(valid),"retired scope rejects63");
Console.WriteLine($"PASS {n} Object63 checks");
