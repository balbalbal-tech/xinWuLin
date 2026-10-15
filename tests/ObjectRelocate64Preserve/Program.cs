using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action a,string label){try{a();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException || e is TargetInvocationException {InnerException:ProtocolException or InvalidDataException or InvalidOperationException}){Check(true,label);return;}throw new Exception(label);}
var hero=ObjGuid.Create(77,11);var remote=ObjGuid.Create(88,11);var npc=ObjGuid.Create(24849,10);var instance=InstGuid.Create(1,25,1);
Packet Relocate(ObjGuid guid,Vector3f p,Vector3f d){var w=new PacketWriter();w.Guid(guid);w.Vec3(p);w.Vec3(d);return new(64,w.ToArray());}
Packet CreateRemote(bool moving=true){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,HasPlayerNavPath=moving,PlayerNavPath=moving?new(){TargetPosition=new(10,0,0),MovePathIndex=7,Points=[new(10,0,0)]}:new()}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(remote,b),hero);}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;var type=typeof(MobileBootstrapClient);
void Set(string name,object value)=>type.GetProperty(name,flags)!.SetValue(client,value);
void Receive(Packet packet)=>type.GetMethod("HandleWorld",flags)!.Invoke(client,[packet]);
var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
type.GetField("_worldOwner",flags)!.SetValue(client,owner);type.GetField("_selectingCharacter",flags)!.SetValue(client,77u);Set("EnteredMap",new PlayerEnterMap(hero,instance,default,new(1,0,0)));Set("Phase",MobileBootstrapPhase.InMap);
var scope=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);Set("RemotePlayerScope",scope);scope.Receive(CreateRemote());var entry=scope.Registry.FindController(remote)!;var identity=entry.CreationIdentity;
var packet=Relocate(remote,new(4,0,0),new(0,0,1));Check(packet.Payload.Length==32,"64 exact guid plus twoVec3 body");Receive(packet);
Check(scope.Project(entry).Position==new Vector3f(4,0,0)&&scope.Project(entry).HeadingDegrees==0,"facade routes remote64 and applies transform immediately");
Check(entry.PathMoving&&entry.PathCount==7&&ReferenceEquals(identity,entry.CreationIdentity),"64 preserves active route cursor and creation");
scope.Registry.AdvanceStopCorrections(.25f);Check(Math.Abs(scope.Project(entry).Position.X-5)<.00001f&&entry.PathMoving&&entry.PathCount==7,"next actual route frame advances from relocated position");
Check(scope.Project(entry).HeadingDegrees==90,"continuing route may update64 facing on next frame");
var snapshot=entry.Snapshot();Check(snapshot.Body.Locatable.Position.X==5&&snapshot.Body is PlayerCreateBody {Player.HasPlayerNavPath:true},"serialized snapshot retains continued remote path");
var stop=new PacketWriter();stop.Guid(remote);stop.U32(0);stop.Vec3(new(10,0,0));stop.Vec3(new(1,0,0));scope.ReceiveRemoteMotion(new(49,stop.ToArray()));
Check(entry.StopCorrectionActive&&!entry.PathMoving,"existing49 starts its smooth correction");
Receive(Relocate(remote,new(2,0,0),new(0,0,-1)));Check(entry.StopCorrectionActive&&entry.StopTarget==new Vector3f(10,0,0),"64 does not clear pending original smooth target");
scope.Registry.AdvanceStopCorrections(.05f);Check(scope.Project(entry).Position.X>2&&scope.Project(entry).Position.X<10&&entry.StopCorrectionActive,"smooth frame continues from new64 position");
Check(scope.Project(entry).HeadingDegrees==180,"smooth uses new64 netDirection rather than restoring old direction");
var before=scope.Project(entry).Position;Receive(Relocate(ObjGuid.Create(999,11),new(3,0,0),new(1,0,0)));Check(scope.Registry.Count==1&&scope.Project(entry).Position==before,"unknown remote fullGUID is decoded no-op");
Reject(()=>Receive(new(64,packet.Payload[..^1])),"short64 rejects before mutation");Reject(()=>Receive(new(64,packet.Payload.Concat(new byte[]{0}).ToArray())),"trailing64 rejects before mutation");
Reject(()=>Receive(Relocate(remote,new(float.NaN,0,0),new(1,0,0))),"nonfinite64 rejected");Reject(()=>Receive(Relocate(remote,new(0,2,0),new(1,0,0))),"remote preserves existing horizontal path domain");
Reject(()=>Receive(Relocate(remote,new(float.MaxValue,0,0),new(1,0,0))),"retained path rejects finite but unsupported huge position");
Reject(()=>Receive(Relocate(hero,default,new(1,0,0))),"Hero AutoWay side effects are not silently bypassed");
Check(scope.Project(entry).Position==before&&entry.StopCorrectionActive,"rejected64 leaves state intact");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(remote));Receive(packet);Check(!entry.Alive&&scope.Registry.Count==0,"83 then64 cannot revive remote entry");
scope.Receive(CreateRemote(false));var recreated=scope.Registry.FindController(remote)!;Check(!ReferenceEquals(entry,recreated)&&!recreated.HasRelocation&&!recreated.StopCorrectionActive,"replacement82 has no old relocation or smooth owner");
Receive(MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Receive(Relocate(remote,new(6,0,0),new(-1,0,0)));Check(scope.Project(recreated).Position.X==6,"43 retains current old-map remote64 until44 retirement");
Receive(MobileWorldCodec.EncodeLoadMap(new(hero,instance,default)));Check(!scope.Registry.Active&&client.RemotePlayerScope!.Registry.Count==0,"44 retires old actor registry");
Receive(Relocate(remote,new(7,0,0),new(1,0,0)));Check(client.RemotePlayerScope!.Registry.Count==0,"64 during new loading does not seed an actor cache");
Reject(()=>scope.ApplyRelocate(remote,default,new(1,0,0)),"retired scope rejects writes");
// Canonical NPC regression: same original64 must retain an already admitted route.
var np=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(1,0,0),LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=1116,Move=new(){IsMoving=true,MovePathIndex=2,TargetPosition=new(10,0,0),Points=[new(10,0,0)]}},Creature=new(){SpawnId=24849}};
np.Values32[4]=80;np.Values32[9]=BitConverter.SingleToInt32Bits(4);
var nr=new New_DecodedOrdinaryRegistry(hero,1,true);var ne=nr.Receive82(MobileWorldCodec.EncodeCreateObject(new(npc,np),hero));nr.ApplyRelocate(npc,new(4,0,0),new(0,0,1));
Check(ne.PathMoving&&ne.PathCount==2,"canonical NPC64 also retains original route");nr.AdvanceStopCorrections(.25f);Check(ne.Snapshot().Body.Locatable.Position.X>4&&ne.PathMoving,"canonical NPC route progresses after64");
var staticBody=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(-1,0,0),ModelId=4075,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=1116},Creature=new(){SpawnId=24849,NameOverride="野叟"}};
staticBody.Values32[4]=80;staticBody.Values32[24]=3035;
var staticScope=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.CanonicalCreatureV1);staticScope.Receive(MobileWorldCodec.EncodeCreateObject(new(npc,staticBody),hero));var staticEntry=staticScope.Registry.FindController(npc)!;
staticScope.ApplyRelocate(npc,new(25,2,35),new(0,0,-1));Check(staticScope.Project(staticEntry).Position==new Vector3f(25,2,35)&&staticScope.Project(staticEntry).HeadingDegrees==180,"static canonical serialized-position domain retained");
staticScope.Registry.AdvanceStopCorrections(.25f);Check(staticScope.Project(staticEntry).HeadingDegrees==180&&!staticEntry.PathMoving,"idle64 direction persists without synthesizing a route");
Console.WriteLine($"PASS {checks} object64 preserve checks");
