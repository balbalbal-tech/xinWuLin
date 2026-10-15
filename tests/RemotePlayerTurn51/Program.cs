using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException || e is TargetInvocationException { InnerException: InvalidDataException or ProtocolException }){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
Packet Create(bool moving=true){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=new(0,0,0),Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,HasPlayerNavPath=moving,PlayerNavPath=moving?new(){TargetPosition=new(10,0,0),MovePathIndex=7,Points=[new(10,0,0)]}:new()}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
var packet=MobileWorldCodec.EncodePlayerTurn(new(other,0xFEEDBEEF,-135));var decoded=MobileWorldCodec.DecodePlayerTurn(packet);
Check(packet.Payload.Length==16&&decoded.AngleY==-135&&decoded.IgnoredU32==0xFEEDBEEF,"51 exact16 and raw ignoredU32 signed yaw");
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
const BindingFlags all=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var t=typeof(MobileBootstrapClient);
var owner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,all,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",all)!.SetValue(client,owner);t.GetProperty("EnteredMap")!.SetValue(client,new PlayerEnterMap(hero,inst,default,new(1,0,0)));t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.InMap);
var scope=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);t.GetProperty("RemotePlayerScope")!.SetValue(client,scope);scope.Receive(Create());var registry=scope.Registry;var e=registry.FindController(other)!;var identity=e.CreationIdentity;
void Receive(Packet p)=>t.GetMethod("HandleWorld",all)!.Invoke(client,[p]);
Receive(packet);Check(scope.Project(e).HeadingDegrees==-135&&e.PathCount==7&&e.PathMoving&&ReferenceEquals(identity,e.CreationIdentity),"actual facade51 projects immediate yaw and preserves path creation");
Check(e.Snapshot().Body.Locatable.Direction==new Vector3f(1,0,0)&&e.Snapshot().Body.Locatable.Position==default,"51 leaves network transform unchanged");
registry.AdvanceStopCorrections(.1f);Check(Math.Abs(e.Snapshot().Body.Locatable.Position.X-.4f)<.0001&&Math.Abs(scope.Project(e).HeadingDegrees!.Value-90)<.001,"next original path step overrides presentation yaw without restarting cursor");
Receive(packet);Reject(()=>Receive(new(51,packet.Payload.Concat(new byte[]{0}).ToArray())),"complete tail validation");Check(scope.Project(e).HeadingDegrees==-135,"invalid51 leaves heading atomic");
Reject(()=>MobileWorldCodec.EncodePlayerTurn(new(other,0,float.NaN)),"NEW finite-angle bound");
Reject(()=>Receive(MobileWorldCodec.EncodePlayerTurn(new(hero,0,180))),"Hero control not admitted");
registry.ApplyStopCorrection(other,new(2,0,0),new(1,0,0));var target=e.StopTarget;Receive(packet);Check(e.StopCorrectionActive&&e.StopTarget==target&&!e.PathMoving,"51 preserves captured49 Smooth stop");
scope.Receive(Create(false));Receive(packet);registry.AdvanceStopCorrections(.1f);Check(scope.Project(e).HeadingDegrees==-135,"idle heading persists through positional Smooth correction");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(other));Check(!registry.ReceivePlayerTurn(packet)&&!e.Alive,"83 then51 no recreation");scope.Receive(Create(false));var fresh=registry.FindController(other)!;Check(!ReferenceEquals(identity,fresh.CreationIdentity)&&scope.Project(fresh).HeadingDegrees==90,"sameGUID new82 inherits no old yaw");
t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.Loading);Reject(()=>Receive(packet),"new map loading does not accept old51");registry.Retire();Reject(()=>registry.ReceivePlayerTurn(packet),"retired scope rejects51");
Console.WriteLine($"PASS {n} Player51 checks");
