using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Shared;
using MP=Jianxia2.MobileWorldProtocol.Packet;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException or ProtocolException){denied=true;}Check(denied,label);}
object? Call(MobileBootstrapClient c,string name,params object?[] args)
{try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(c,args);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
void Field(MobileBootstrapClient c,string name,object? v)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(c,v);
object? Read(MobileBootstrapClient c,string name)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(c);
Jianxia2.Shared.Packet Wire(MP p)=>new(p.Opcode,p.Payload);
var flags=new[]{"--mobile-repeated-v1",MobileFemaleProfileLaunchOptions.Flag,MobileFemaleProfileLaunchOptions.EquipmentFlag,MobileFemaleProfileLaunchOptions.TwoPlayerFlag};
Check(MobileFemaleProfileLaunchOptions.Parse(flags,true,true)&&MobileFemaleProfileLaunchOptions.TwoPlayer(flags,true),"exact pair flag admits only the explicit female equipment profile");
foreach(var bad in new[]{flags.Skip(2).ToArray(),flags.Append(MobileFemaleProfileLaunchOptions.TwoPlayerFlag).ToArray(),flags.Append("--mobile-two-player-v1").ToArray(),flags.Append("--mobile-combat-practice").ToArray(),flags.Select(x=>x==MobileFemaleProfileLaunchOptions.TwoPlayerFlag?x+"=false":x).ToArray()})
 Reject(()=>MobileFemaleProfileLaunchOptions.Parse(bad,true,true),"malformed duplicate or mixed pair flags rejected");
MobileBootstrapClient Client(bool pair=true)=>new(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true,femaleTwoPlayer:pair);
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleTwoPlayer:true),"pair cannot replace actual female parents");
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true,femaleTwoPlayer:true,enableTwoPlayer:true),"old male raw TwoPlayer flag remains incompatible");
void Auth(MobileBootstrapClient c,string runtime)
{
 ((Dictionary<string,ushort>)Read(c,"_pending")!).Add("auth",Op.AuthRegister);
 Call(c,"HandleControl",new Jianxia2.Shared.Packet(Op.AuthResult,WireJson.Encode(new AuthResult{RequestId="auth",Success=true,RuntimeMode=runtime,FemaleProfileAccepted=true,FemaleEquipmentAccepted=true})),0L);
}
using var owner=Client();Auth(owner,MobileBootstrapClient.FemaleTwoPlayerRuntimeMode);
Check(owner.Phase==MobileBootstrapPhase.Authenticated&&owner.FemaleTwoPlayer&&owner.EnableTwoPlayer&&!owner.EnableOrdinaryCreature&&!owner.EnableCombatPractice,"exact auth runtime enables one remote presentation lane without ordinary/combat capabilities");
using var single=Client(false);Auth(single,MobileBootstrapClient.FemaleTwoPlayerRuntimeMode);
Check(single.Phase==MobileBootstrapPhase.Failed&&single.Failure=="mobile_runtime_profile_mismatch","old single-female client rejects pair runtime");
using var wrongPair=Client();Auth(wrongPair,MobileFemaleEquipmentCatalog.RuntimeMode);
Check(wrongPair.Phase==MobileBootstrapPhase.Failed,"pair client rejects old single runtime");
var hero=ObjGuid.Create(41,11);var other=ObjGuid.Create(42,11);var map=InstGuid.Create(1,25,1);var pos=new Vector3f(1,0,2);
Field(owner,"_selectingCharacter",hero.Uid);Field(owner,"_selectionAccepted",true);Field(owner,"<Phase>k__BackingField",MobileBootstrapPhase.Selecting);
Call(owner,"HandleWorld",MobileWorldCodec.EncodeLoadMap(new(hero,map,new(pos.X,0,pos.Z,0))));
Check(owner.RemotePlayerScope is{AllowFemalePlayer:true,AllowEquipment:true,AdmissionPolicy:OrdinaryAdmissionPolicy.RemotePlayerV1}&&owner.OrdinaryScope is{AdmissionPolicy:OrdinaryAdmissionPolicy.CanonicalCreatureV1},"actual44 creates one remote female scope and separate canonical elder scope");
Field(owner,"<Phase>k__BackingField",MobileBootstrapPhase.AwaitingEnter);Call(owner,"HandleWorld",MobileWorldCodec.EncodeEnterMap(new(hero,map,pos,new(0,0,1))));
var ownBody=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=pos,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=10212,Name="女侠甲"}};
ownBody.Values32[4]=1;ownBody.Values64[3]=ownBody.Values64[4]=100;ownBody.Hero.Inventory.BagCapacity=64;
Call(owner,"HandleWorld",MobileWorldCodec.EncodeCreateObject(new(hero,ownBody),hero));
PlayerCreateBody Body(uint cfg=10212)
{var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(2,0,2),Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=cfg,Name="女侠乙"}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values64[3]=90;b.Values64[4]=100;return b;}
MP Create(ObjGuid id,uint cfg=10212)=>MobileWorldCodec.EncodeCreateObject(new(id,Body(cfg)),hero);
Call(owner,"HandleWorld",Create(other));var scope=owner.RemotePlayerScope!;var old=scope.Registry.FindController(other)!;
Check(scope.Project(old).Asset==OrdinaryAssetContract.Female10212&&owner.Presentation.Hero?.AppearanceId==10212&&owner.EquipmentState!.Items.Count==0,"real82 remote10212 is independent from own Hero and empty private bag");
Reject(()=>Call(owner,"HandleWorld",Create(ObjGuid.Create(43,11))),"remote registry capacity remains exactly one");
Reject(()=>New_OrdinaryRenderProjection.Project(new(other,Body()),hero,map,OrdinaryAdmissionPolicy.RemotePlayerV1,allowPath:true,allowEquipment:true),"old male projection rejects female without the new profile gate");
Reject(()=>New_OrdinaryRenderProjection.Project(new(other,Body(1011)),hero,map,OrdinaryAdmissionPolicy.RemotePlayerV1,allowPath:true,allowEquipment:true,allowFemalePlayer:true),"pair profile rejects male identity rather than assigning female assets");
ItemInSlot Item(ObjGuid id,int ordinal,uint slot=10)
{var e=MobileFemaleEquipmentCatalog.FindOrdinal(ordinal)!;uint guid=MobileFemaleEquipmentCatalog.WireGuid(id.Uid,ordinal);return new(){Slot=slot,Item=new(){TypeId=e.Type,Count=1,Guid=guid,SerialNumber=guid,Owner=id.Uid,Creator=id.Uid}};}
MP Reload(ObjGuid id,params ItemInSlot[] list)=>MobileWorldCodec.EncodeEquipmentReload(new(id,list));
Call(owner,"HandleWorld",Reload(other,Item(other,1)));
Check(ReferenceEquals(old,scope.Registry.FindController(other))&&scope.Project(old).VisibleEquipment!.Single().Item.TypeId==1012&&owner.EquipmentState!.Items.Count==0,"real417 replaces only current remote visible equipment");
Reject(()=>Call(owner,"HandleWorld",Reload(other,Item(hero,1))),"remote417 rejects another character inventory identity");
Reject(()=>Call(owner,"HandleWorld",Reload(other,Item(other,1,2))),"remote417 cannot equip arbitrary slot");
Call(owner,"HandleWorld",AttributeCodec.Encode(AttributeCodec.CreateMasked(85,other,ObjectPropertyType.Player,[new(3,60),new(4,100)])));
Check(scope.Project(old).Health64==60&&owner.Presentation.Hero?.Hp==100,"Player85 routes to remote ratio without changing own Hero HP");
var move=new PacketWriter();move.Guid(other);move.U32(0);move.Vec3(new(2,0,2));move.Vec3(new(0,0,1));move.Vec3(new(3,0,2));move.F32(0);move.U32(0);move.U32(1);move.Vec3(new(3,0,2));var packet47=new MP(47,move.ToArray());
Call(owner,"HandleWorld",packet47);Check(old.PathMoving,"actual47 enters the existing remote Player path consumer");
Call(owner,"HandleWorld",MobileWorldCodec.EncodeRemoveObject(other));
Check(!old.Alive&&scope.Registry.Count==0,"actual83 retires current remote creation");
Call(owner,"HandleWorld",Reload(other,Item(other,2)));Check(scope.Registry.Count==0,"unknown417 cannot create a new remote actor");
Call(owner,"HandleWorld",Create(other));var replacement=scope.Registry.FindController(other)!;
Check(!ReferenceEquals(old.CreationIdentity,replacement.CreationIdentity)&&scope.Project(replacement).VisibleEquipment!.Count==0&&((PlayerCreateBody)old.Snapshot().Body).Player.VisibleEquipment.Single().Item.TypeId==1012,"new82 owns a distinct identity and does not inherit retired visible gear");
// Synthetic logout assembly exercises the exact production capture/drain used by Pump.
var held=Call(owner,"CaptureFemaleEquipmentLeavingPrefix");Call(owner,"PrepareFemaleProfileAuthentication",Op.Logout,new EmptyRequest());Call(owner,"PrepareFemaleEquipmentAuthentication",Op.Logout,new EmptyRequest());Call(owner,"RetireScope");Field(owner,"<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field(owner,"_femaleEquipmentRetiredPrefix",held);
bool Drain(MP p)=>Call(owner,"TryDrainRetiredFemaleEquipmentPacket",Wire(p)) is true;
var move48=new PacketWriter();move48.Guid(other);move48.U32(0);move48.Vec3(new(2,0,2));move48.Vec3(new(0,0,1));move48.U32(0);
foreach(var p in new[]{Reload(other,Item(other,2)),AttributeCodec.Encode(AttributeCodec.CreateMasked(85,other,ObjectPropertyType.Player,[new(3,60),new(4,100)])),packet47,new MP(48,move48.ToArray()),MobileWorldCodec.EncodePlayerTurn(new(other,0,90))})
 Check(Drain(p)&&owner.RemotePlayerScope is null&&owner.EquipmentState is null,$"retired exact known remote{p.Opcode} decoded without reactivating scope");
Check(!Drain(Reload(ObjGuid.Create(43,11),Item(ObjGuid.Create(43,11),1))),"retirement417 rejects a remote never known by this scope");
Reject(()=>Drain(new MP(47,packet47.Payload[..^1])),"retired remote motion still rejects malformed payload");
Field(owner,"<ConnectionGeneration>k__BackingField",1L);Check(!Drain(Reload(other,Item(other,2))),"new connection cannot reuse old remote prefix");
Field(owner,"<ConnectionGeneration>k__BackingField",0L);var twice=Call(owner,"CaptureFemaleEquipmentLeavingPrefix");Call(owner,"RetireScope");Field(owner,"<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field(owner,"_femaleEquipmentRetiredPrefix",twice);
Check(Drain(Reload(other,Item(other,2))),"repeated logout keeps only the already captured one-remote prefix");
Call(owner,"RetireScope");Check(!Drain(Reload(other,Item(other,2))),"completed retirement clears the finite remote prefix");
Console.WriteLine($"FINALPASS {checks} two-female client checks; actual codecs/production consumers with synthetic protocol inputs; no live Host or GUI");
