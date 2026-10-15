using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Recovered.GS.Configuration;
using System.Reflection;
using Jianxia2.BusinessScripts;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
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
var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};
void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();}
DialogueView Open(ActorToken actor){var r=host.Npc.Open(actor,NpcLearningService.LiFengShou.Token);Check(r.ScriptSucceeded&&r.Saved&&r.Dialogue is not null,"actual Lua Say saved");return r.Dialogue!;}
LearningResult Exit(ActorToken actor,DialogueView d)=>host.Npc.Choose(actor,NpcLearningService.LiFengShou.Token,d.Session,d.Revision,d.Options[^1].Token);
void Stale(ActorToken actor,DialogueView d,string label){bool refused=false;try{Exit(actor,d);}catch(InvalidOperationException e)when(e.Message is "expired_dialogue" or "invalid_dialogue_identity_or_revision" or "npc_not_in_actor_map"){refused=true;}Check(refused,label);}
try
{
 host.StartAsync().GetAwaiter().GetResult();var c=NewClient();Register(c);uint id=Create(c,"镜像甲");Check(Select(c,id),"select");Ready(c);
 var actor=new ActorToken(id,host.Store.State.Gameplay.Actors[id].Generation);var a=host.Store.State.Gameplay.Actors[id];var pair=handles[id];
 // Direct server-service fixture tests its revision gate, not a claimed NPC RPC/contact admission.
 var d=Open(actor);long revision=a.Revision,pr=host.Store.State.AdventurePlayers[id].Revision,mr=host.Store.State.MobileMetricRecords[id].Revision;
 for(int i=0;i<5;i++)Step();
 Check(a.Revision==revision,"real idle heartbeat preserves business revision");
 Check(host.Store.State.AdventurePlayers[id].Revision>pr&&host.Store.State.MobileMetricRecords[id].Revision>mr,"idle retains metric and adventure save revisions");
 var turn=MobileWorldCodec.EncodePlayerTurnRequest(new(epochs[id],90));c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(turn.Opcode,turn.Payload)).GetAwaiter().GetResult();Fence(c);
 Check(a.Revision==revision,"actual facing-only51 preserves actor revision");
 Check(Exit(actor,d) is {ScriptSucceeded:true,Saved:true},"issued Lua exit works after idle and turn");
 d=Open(actor);revision=a.Revision;var snapshot=pair.Registry.CaptureMetric(pair.Handle);
 var moved=snapshot with{State=MetricState.Initial(snapshot.State.Lifetime,new(snapshot.State.Position.X+0.000001,snapshot.State.Position.Z),snapshot.State.Facing,MetricNavigation.Load(navigation,MobileMapDefinition.Resolve(25,true)))};
 Check(MobileMetricStorePolicy.Mirror(snapshot.State.Position)==MobileMetricStorePolicy.Mirror(moved.State.Position),"store fixture sub-cell movement has same script coordinates");
 host.Store.SaveMobileMetric(id,moved);Check(a.Revision==revision+1,"same-cell canonical move increments revision");Stale(actor,d,"same-cell move invalidates full service gate");
 host.Store.SaveMobileMetric(id,snapshot);Check(a.Revision==revision+2,"return movement is another real position revision");
 d=Open(actor);revision=a.Revision;
 var refresh=host.Npc.SetPositionFromServer(actor,a.Map,a.X,a.Y);
 Check(refresh.Saved&&a.Revision==revision+1,"existing business position authority keeps revision semantics");Stale(actor,d,"business mutation still invalidates issued options");
 d=Open(actor);revision=a.Revision;
 var portal=MobileWalkPortal.ForMap(25);var nav=NavigationMesh.Load(navigation);var pos=pair.Registry.CaptureMetric(pair.Handle).State.Position;
 var route=nav.FindPath(new((float)pos.X,0,(float)pos.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))??throw new Exception("portal route missing");
 foreach(var point in route)
 {
  if(!pair.Registry.IsLive(pair.Handle))break;var current=pair.Registry.CaptureMetric(pair.Handle).State.Position;
  var request=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)current.X,0,(float)current.Z),new(0,0,1),new(point.X,0,point.Z),0,0,Array.Empty<Vector3f>()));
  c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(request.Opcode,request.Payload)).GetAwaiter().GetResult();Fence(c);
  for(int i=0;i<2000;i++){Step();if(!pair.Registry.IsLive(pair.Handle))break;current=pair.Registry.CaptureMetric(pair.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("portal route step");}
 }
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal44");
 Check(a.Map==105&&a.Revision>revision&&!pair.Registry.IsLive(pair.Handle),"real bounded portal changes actor map and revision, retires old runtime");
 Stale(actor,d,"crossmap cannot consume old dialogue");Ready(c);
 Console.WriteLine($"PASS {checks} actor mirror and actual Lua/idle/turn/portal checks");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
