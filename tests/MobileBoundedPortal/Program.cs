using System.Text.Json;
using System.Reflection;
using Jianxia2.Server.GS.Actors;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
if(args.Length is not (3 or 4))throw new ArgumentException("source maps fresh-output [before-commit|before-publish]");
string? faultMode=args.Length==4?args[3]:null;
if(faultMode is not (null or "before-commit" or "before-publish"))throw new ArgumentException("fault mode");
bool faultArmed=false;uint faultCharacter=0;bool boundedWaitObserved=false;
(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)? failedTarget=null;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int cliChecks=0;
string[] Cli(string profile,params string[] extra)=>new[]{"--mobile-bootstrap-profile",profile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",Path.Combine(root,"server-business/ModernLua/data/npc-learning"),"--maps",args[1],"--data-dir",output,"--adventure-navigation",navigation,"--mobile-navigation",west}.Concat(extra).ToArray();
void CliCheck(bool value,string label){if(!value)throw new Exception("CLI_ASSERT:"+label);cliChecks++;}
void RejectCli(string[] input,string prefix){try{MobileBootstrapLaunch.Parse(input);throw new Exception("CLI accepted:"+prefix);}catch(ArgumentException e){CliCheck(e.Message.StartsWith(prefix,StringComparison.Ordinal),prefix+":"+e.Message);}}
const string lifetimeFlag="--mobile-bounded-portal-lifetime";
var parsedOptions=MobileBootstrapLaunch.Parse(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile,lifetimeFlag,"true"))!;
CliCheck(parsedOptions.EnableBoundedPortalLifetimeTransfer&&parsedOptions.Audience==MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,"explicit equipment enablement");
CliCheck(!MobileBootstrapLaunch.Parse(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile))!.EnableBoundedPortalLifetimeTransfer,"omitted remains disabled");
CliCheck(!MobileBootstrapLaunch.Parse(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile,lifetimeFlag,"false"))!.EnableBoundedPortalLifetimeTransfer,"explicit false disabled");
CliCheck(MobileBootstrapLaunch.Parse(new[]{"--port","9001"}) is null,"ordinary CLI unchanged");
foreach(string profile in new[]{MobileBootstrapLaunch.Profile,MobileBootstrapLaunch.IdleProfile,MobileBootstrapLaunch.MetricProfile,MobileBootstrapLaunch.RepeatedProfile,MobileBootstrapLaunch.OrdinaryCreatureProfile,MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile,MobileBootstrapLaunch.NpcWalkDemoProfile,MobileBootstrapLaunch.CrossMapProfile,MobileBootstrapLaunch.TwoPlayerProfile,MobileBootstrapLaunch.TwoPlayerCrossMapProfile,MobileBootstrapLaunch.EquipmentPreviewProfile})
 foreach(string value in new[]{"true","false"})RejectCli(Cli(profile,lifetimeFlag,value),"mobile_bounded_portal_requires_equipment_crossmap");
foreach(string value in new[]{"True","1","yes"})RejectCli(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile,lifetimeFlag,value),"mobile_bounded_portal_expected_true_or_false");
RejectCli(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile,lifetimeFlag),"missing_option_value:");
RejectCli(Cli(MobileBootstrapLaunch.EquipmentCrossMapProfile,lifetimeFlag,"true",lifetimeFlag,"true"),"duplicate_option:");
RejectCli(new[]{lifetimeFlag,"true"},"mobile_bootstrap_required_option:");
CliCheck(!Directory.Exists(output),"all preflights before save mutation");
Console.WriteLine($"PASS {cliChecks} bounded portal CLI preflight assertions");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:parsedOptions),clock);
bool HasPendingBoundedPortal(NewMobileRuntimeHandle runtime)
{
 var field=typeof(BusinessServer).GetField("_mobilePendingPortals",BindingFlags.NonPublic|BindingFlags.Instance)
  ??throw new MissingFieldException(typeof(BusinessServer).FullName,"_mobilePendingPortals");
 var pending=(System.Collections.IDictionary)(field.GetValue(host)??throw new InvalidOperationException("portal queue missing"));
 foreach(System.Collections.DictionaryEntry item in pending)
 {
  if(item.Value is not{} value)continue;
  if(ReferenceEquals(value.GetType().GetProperty("Runtime")?.GetValue(value),runtime))return true;
 }
 return false;
}
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
Check(!new MobileBootstrapOptions(projection).EnableBoundedPortalLifetimeTransfer,"experimental default remains disabled");
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n||(faultArmed&&host.UnpublishedRecoveryRequired),"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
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
 if(faultArmed&&faultMode=="before-publish"&&id==faultCharacter){failedTarget=(r,h);throw new InvalidOperationException("injected_after_commit_before_publish");}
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
   if(!boundedWaitObserved&&h.Registry.IsLive(h.Handle)&&HasPendingBoundedPortal(h.Handle)&&!h.Registry.IsMetricSpatialTransferReady(h.Handle))
   {
    Check(!host.UnpublishedRecoveryRequired&&c.Phase==MobileBootstrapPhase.InMap,
     "moving arrival remains on its source scope while bounded transfer awaits actual idle");boundedWaitObserved=true;
   }
   if(!h.Registry.IsLive(h.Handle))break;var current=h.Registry.CaptureMetric(h.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("route step");}
 }
 if(faultArmed&&host.UnpublishedRecoveryRequired)return;
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal44");Check(!h.Registry.IsLive(h.Handle),"old map runtime retired");Check(c.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"target map exact");
}
void Equip(MobileBootstrapClient c,uint bagSlot)
{
 var state=c.EquipmentState??throw new Exception("equipment state missing");
 Check(c.RequestEquipment(state,state.Items.Single(i=>i.Storage==1&&i.Slot==bagSlot)),"real equip request");
 Until(()=>c.EquipmentState is {Busy:false},"106 ack417");
}
PlayerCreateBody Remote(MobileBootstrapClient c,uint id)=>(PlayerCreateBody)c.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(id,11))!.Snapshot().Body;
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);Create(a,"UnusedA");uint ia=Create(a,"PreviewA");
 var b=NewClient();Register(b);Create(b,"UnusedB");uint ib=Create(b,"PreviewB");
 Check(ia==2&&ib==4,"public identities distinct from runtime slots");
 Check(Select(a,ia),"A select");Ready(a);Check(Select(b,ib),"B select");Ready(b);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"mutual82");
 if(faultMode is not null)
 {
  var original=handles[ia];var oldBacking=original.Registry.InspectPlayerBacking(original.Handle);faultCharacter=ia;faultArmed=true;
  if(faultMode=="before-commit")host.BeforeBoundedPortalCommitForTest=()=>throw new InvalidOperationException("injected_after_durable_before_commit");
  Travel(a,ia);
  Check(host.UnpublishedRecoveryRequired&&host.Store.WholeTransitionUnpublished,"fault requires cold recovery");
  using(var durable=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"business-world.json"))))
   Check(durable.RootElement.GetProperty("MobileMetricRecords").GetProperty(ia.ToString()).GetProperty("WorldPolicy").GetString()==MobileMapDefinition.Resolve(8,true).WorldPolicy,"durable target already committed at fault");
  Check(!original.Registry.IsLive(original.Handle),"fault source handle terminally released");
  if(faultMode=="before-publish"){Check(failedTarget is not null,"target publication seam reached");Check(!failedTarget!.Value.Registry.IsLive(failedTarget.Value.Handle),"failed target handle released");}
  else Check(failedTarget is null,"before-commit has no target publication");
  bool disposed=false;try{((Recovered_NpcFreshConstruction)oldBacking.NpcLifetime).CopyCurrentRange(0,1);}catch(ObjectDisposedException){disposed=true;}Check(disposed,"actual affected NPC lifetime terminally disposed");
  Check(host.MobileAdmissionDiagnostics.LastFailure?.Contains("_cleanup:")!=true,"no double release or cleanup fault");
  goto Verified;
 }

 Equip(a,0);Equip(a,5);Fence(b);
 Check(Remote(b,ia).Player.VisibleEquipment.Count==2,"initial weapon and armor417");
 var oldInventory=a.EquipmentState!;var weapon=oldInventory.Items.Single(i=>i.Storage==0&&i.Slot==10);
 Travel(a,ia);
 Check(!oldInventory.Active&&!a.RequestEquipment(oldInventory,weapon),"retired inventory cannot submit to target scope");
 Until(()=>b.RemotePlayerScope!.Registry.Count==0,"old map observer83");Ready(a);
 Check(!ReferenceEquals(oldInventory.Identity,a.EquipmentState!.Identity)&&a.EquipmentState.Equipment.Count==2,"target Hero82 new identity keeps saved equipment");
 Check(a.EquipmentState.Equipment.Single(i=>i.Slot==10).Item.Guid==weapon.Guid&&a.EquipmentState.Equipment.Single(i=>i.Slot==10).Item.SerialNumber==weapon.SerialNumber,"target Hero82 same persistent item identity");
 Equip(a,2);Check(b.RemotePlayerScope!.Registry.Count==0,"split map observer has no equipment subject");
 Travel(b,ib);Ready(b);Until(()=>b.RemotePlayerScope!.Registry.Count==1,"target observer82");
 Check(Remote(b,ia).Player.VisibleEquipment.Any(i=>i.Slot==10&&i.Item.TypeId==2249),"target observer82 actual replacement weapon");
 Check(Remote(b,ia).Player.VisibleEquipment.Any(i=>i.Slot==2&&i.Item.TypeId==7595),"target observer82 actual armor");
 Equip(a,3);Fence(b);Check(Remote(b,ia).Player.VisibleEquipment.Any(i=>i.Slot==10&&i.Item.TypeId==2171),"target same-map417");
 Travel(a,ia);Ready(a);
 Check(a.EquipmentState!.Equipment.Single(i=>i.Slot==10).Item.TypeId==2171,"return Hero82 keeps replacement");
 Check(host.Store.State.MobileEquipmentPreviews[ia].Items.Count==6,"same six instances across maps");
 Travel(b,ib);Ready(b);Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"both reunited25");
 Check(a.Presentation.Map!.InstanceGuid.MapId==25&&b.Presentation.Map!.InstanceGuid.MapId==25,"two actual roundtrips complete");
 Check(host.MobilePlayerLinkCount==2,"two current leases retained");
 Check(identities[ia].Backing.PlayerPoolIndex!=identities[ib].Backing.PlayerPoolIndex&&identities[ia].Backing.NpcPoolIndex!=identities[ib].Backing.NpcPoolIndex,"two unique global P/NPC slots");
 Check(!host.UnpublishedRecoveryRequired,"no transfer recovery latch");
 Check(boundedWaitObserved,"real moving arrival waits for actual idle before bounded map replacement");
 Verified: ;
}
finally
{
 foreach(var c in clients)c.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException e)when(faultMode is not null&&e.Message=="ordinary_unpublished_snapshot_shutdown"){checks++;}
}
Console.WriteLine($"PASS {checks} bounded same-lifetime equipment crossmap actual TCP checks ({faultMode??"roundtrip"})");
