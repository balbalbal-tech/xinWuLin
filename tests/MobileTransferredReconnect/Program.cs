using System.Text.Json;
using System.Reflection;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
Check(!new MobileBootstrapOptions(projection).EnableBoundedPortalLifetimeTransfer,"experimental default remains disabled");
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
var credentials=new Dictionary<MobileBootstrapClient,AuthRequest>();
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var request=new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};credentials[c]=request;var a=Call<AuthResult>(c,Op.AuthRegister,request);Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
uint epoch=0;var epochs=new Dictionary<uint,uint>();
var identities=new Dictionary<uint,(NewMobilePlayerBackingInspection Backing,NewMobileRuntimeInspection Runtime,object?[] Persistent)>();
object?[] Persistent(object wrapper)
{
 object? Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o);
 var data=Field(wrapper,"data")!;
 return new[]{data,Field(wrapper,"bytes"),Field(wrapper,"known"),Field(wrapper,"ownedSlot"),Field(data,"TaskStorage"),Field(data,"LocalEvents"),Field(data,"SaveEventNode"),Field(data,"MissionCells"),Field(data,"EventSwitches"),Field(data,"EventDefinitions")};
}
host.BeforeMobilePlayerPublishForTest=(r,h)=>
{
 uint id=uint.Parse(h.Input.CharacterId);var backing=r.InspectPlayerBacking(h);var runtime=r.Inspect(h);var persistent=Persistent(backing.PlayerLifetime);
 if(identities.TryGetValue(id,out var old))
 {
  Check(backing.PlayerAddress==old.Backing.PlayerAddress&&backing.PlayerPoolIndex==old.Backing.PlayerPoolIndex,"same P address/global slot");
  Check(!ReferenceEquals(backing.PlayerLifetime,old.Backing.PlayerLifetime),"new revocable Player wrapper");
  Check(persistent.Zip(old.Persistent).All(p=>ReferenceEquals(p.First,p.Second)),"same actual P data/bytes/children");
  Check(ReferenceEquals(backing.NpcLifetime,old.Backing.NpcLifetime)&&backing.NpcPoolIndex==old.Backing.NpcPoolIndex,"same actual NPC/global slot");
  Check(ReferenceEquals(runtime.RootLifetime,old.Runtime.RootLifetime)&&ReferenceEquals(runtime.FifoLifetime,old.Runtime.FifoLifetime),"same actual root/FIFO lifetime");
  var previous=handles[id];Check(!previous.Registry.IsLive(previous.Handle),"old handle revoked before target publication");
  bool rejected=false;try{previous.Registry.InspectPlayerBacking(previous.Handle);}catch(InvalidOperationException){rejected=true;}Check(rejected,"old backing handle denied");
 }
 identities[id]=(backing,runtime,persistent);handles[id]=(r,h);epochs[id]=++epoch;
};

void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();}
void SendPoint(MobileBootstrapClient c,uint id,Vector3f point)
{
 var h=handles[id];var state=h.Registry.CaptureMetric(h.Handle);var p=state.State.Position;
 var packet=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)p.X,0,(float)p.Z),new(0,0,1),point,0,0,Array.Empty<Vector3f>()));
 c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();Fence(c);
}
void Travel(MobileBootstrapClient c,uint id)
{
 uint from=c.Presentation.Map!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(from);var nav=NavigationMesh.Load(from==8?west:navigation);
 var h=handles[id];var p=h.Registry.CaptureMetric(h.Handle).State.Position;
 var route=nav.FindPath(new((float)p.X,0,(float)p.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))??throw new Exception("route missing");
 foreach(var point in route)
 {
  if(!h.Registry.IsLive(h.Handle))break;SendPoint(c,id,new(point.X,0,point.Z));
  for(int i=0;i<2000;i++){Step();
   if(h.Registry.IsLive(h.Handle)&&host.MobileAdmissionDiagnostics.LastFailure?.Contains("Idle transfer requires actual known idle action")==true)
   {
    Check(!host.UnpublishedRecoveryRequired&&c.Phase==MobileBootstrapPhase.InMap,"moving-source idle refusal preserves source scope");
   }
   if(!h.Registry.IsLive(h.Handle))break;var current=h.Registry.CaptureMetric(h.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("route step");}
 }
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal44");Check(!h.Registry.IsLive(h.Handle),"old map runtime retired");Check(c.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"target map exact");
}
void Equip(MobileBootstrapClient c,uint bagSlot)
{
 var state=c.EquipmentState??throw new Exception("equipment state missing");
 Check(c.RequestEquipment(state,state.Items.Single(i=>i.Storage==1&&i.Slot==bagSlot)),"real equip request");
 Until(()=>c.EquipmentState is {Busy:false},"106 ack417");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);Create(a,"UnusedA");uint ia=Create(a,"PreviewA");
 var b=NewClient();Register(b);Create(b,"UnusedB");uint ib=Create(b,"PreviewB");
 Check(Select(a,ia),"A select");Ready(a);Check(Select(b,ib),"B select");Ready(b);
 Equip(a,0);Equip(a,5);var equipment=a.EquipmentState!;var weapon=equipment.Equipment.Single(i=>i.Slot==10).Item;
 var initial=handles[ia];var produced=initial.Registry.RunPlayerLocalEventProducer4e7024(initial.Handle);
 Check(produced.Count==1&&produced.NodeLinked,"actual save event producer linked persistent node");
 Check(produced.NodeAddress==produced.PlayerAddress+0x5fa0&&produced.ListAddress==produced.PlayerAddress+0x5f70&&initial.Registry.ReadPlayer32(initial.Handle,produced.NodeAddress+0x24)==0,"exact P+5fa0 tag0 node currently owned by local P+5f70");
 Travel(a,ia);Ready(a);
 var old=handles[ia];var backing=old.Registry.InspectPlayerBacking(old.Handle);var persistent=Persistent(backing.PlayerLifetime);
 Check(old.Registry.InspectPlayerLocalQueue(old.Handle) is {Count:1,NodeLinked:true},"linked local event survived actual transfer");
 bool unsupported=false;try{old.Registry.RunConstructedEmptyPlayerLocalQueue(old.Handle);}catch(NotSupportedException){unsupported=true;}Check(unsupported,"nonempty event is never fake-consumed");
 var list=(Recovered_DualSentinelList)persistent[5]!;var node=(Recovered_KNode)persistent[6]!;
 var retiredInventory=a.EquipmentState!;var retiredWeapon=retiredInventory.Items.Single(i=>i.Storage==0&&i.Slot==10);var login=credentials[a];clients.Remove(a);a.Dispose();
 Until(()=>!old.Registry.IsLive(old.Handle)&&host.MobilePlayerLinkCount==1,"normal disconnected target retires");
 bool disposed=false;try{((Recovered_NpcFreshConstruction)backing.NpcLifetime).CopyCurrentRange(0,1);}catch(ObjectDisposedException){disposed=true;}Check(disposed,"normal disconnect destroys actual NPC");
 Check(list.ManagedCount==0&&node.Recovered_BothLinksAt4d47dc()==0,"terminal NEW cleanup unlinks pending node without executing event");
 Check(!host.UnpublishedRecoveryRequired&&handles[ib].Registry.IsLive(handles[ib].Handle),"normal disconnect keeps server and second player live");
 bool denied=false;try{old.Registry.InspectPlayerBacking(old.Handle);}catch(InvalidOperationException){denied=true;}Check(denied,"old disconnected backing rejected");
 identities.Remove(ia);
 var again=NewClient();Check(again.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"reconnect TCP");
 Check(Call<AuthResult>(again,Op.AuthLogin,new AuthRequest{Username=login.Username,Password=login.Password}).Success,"same account login");
 Check(Select(again,ia),"same character select");Ready(again);
 Check(again.Presentation.Map!.InstanceGuid.MapId==8,"reconnect reads durable target map");
 var fresh=handles[ia];var next=fresh.Registry.InspectPlayerBacking(fresh.Handle);var nextPersistent=Persistent(next.PlayerLifetime);
 Check(!ReferenceEquals(nextPersistent[0],persistent[0])&&!ReferenceEquals(next.NpcLifetime,backing.NpcLifetime),"reconnect constructs fresh P owner and NPC");
 Check(!ReferenceEquals(nextPersistent[5],list)&&!ReferenceEquals(nextPersistent[6],node)&&fresh.Registry.InspectPlayerLocalQueue(fresh.Handle) is {Count:0,NodeLinked:false},"reconnect children fresh and local queue empty");
 Check(again.EquipmentState!.Equipment.Count==2&&again.EquipmentState.Equipment.Single(i=>i.Slot==10).Item.Guid==weapon.Guid&&again.EquipmentState.Equipment.Single(i=>i.Slot==10).Item.SerialNumber==weapon.SerialNumber,"equipment persisted across normal disconnect and login");
 Check(!retiredInventory.Active&&!again.RequestEquipment(retiredInventory,retiredWeapon),"old inventory cannot mutate reconnected session");
 denied=false;try{old.Registry.Retire(old.Handle);}catch(InvalidOperationException){denied=true;}Check(denied&&fresh.Registry.IsLive(fresh.Handle),"stale retirement cannot destroy replacement");
 Check(host.MobilePlayerLinkCount==2&&handles[ib].Registry.IsLive(handles[ib].Handle),"two current sessions after reconnect");
 Equip(again,2);Check(again.EquipmentState!.Equipment.Single(i=>i.Slot==10).Item.TypeId==2249,"reconnected equipment command works");
 Check(host.MobileAdmissionDiagnostics.LastFailure?.Contains("_cleanup:")!=true,"no cleanup double release");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} transferred normal disconnect/reconnect actual TCP checks");
