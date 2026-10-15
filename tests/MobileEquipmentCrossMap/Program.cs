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
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
uint epoch=0;var epochs=new Dictionary<uint,uint>();
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};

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
  for(int i=0;i<2000;i++){Step();if(!h.Registry.IsLive(h.Handle))break;var current=h.Registry.CaptureMetric(h.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("route step");}
 }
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
 Check(host.MobilePlayerLinkCount==2,"two current leases retained");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} equipment crossmap actual TCP checks");
