using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0;uint targetUid=28733;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootField&&!options.EnableBladeRootCombat,"same menu25 Endurance profile, not menu24");
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost(){var h=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));h.BeforeMobilePlayerPublishForTest=(r,v)=>owners[uint.Parse(v.Input.CharacterId)]=(r,v);return h;}
MobileBootstrapClient NewClient()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
var host=NewHost();var client=NewClient();long last=Stopwatch.GetTimestamp();string user="camp"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
MobileTumoDemoState Current()=>client.BladeRootEnduranceState??throw new Exception("state");
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
void Until(Func<bool> done,string label,int seconds=15)
{
 long end=Environment.TickCount64+seconds*1000;
 while(true){long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(last,now).TotalSeconds;last=now;client.Pump();client.AdvanceRepeated(dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>end)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics);
  if(done())return;Thread.Sleep(2);}
}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select preserved character");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>client.RepeatedPath is{CanClick:true}&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending")},"ready57+saved state");
}
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(){lock(Gate()){var o=owners[character];return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Walk(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;var before=Actual();uint map=client.EnteredMap!.InstanceGuid.MapId;var nav=NavigationMesh.Load(map==8?west:east);var metric=MetricNavigation.Load(map==8?west:east,MobileMapDefinition.Resolve(map,true));
 var route=nav.FindPath(new Vec3(path.Motion.Position.X,path.Motion.Position.Y,path.Motion.Position.Z),new Vec3(x,0,z))??throw new Exception("actual nav path");
 Check(Idle()&&metric.TryAcceptPath(before.State.Position,new MetricPoint(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"real whole-route acceptance");
 ulong token=checked(before.Queue.LastToken+1);Check(client.RequestRepeatedPath(new(x,0,z)),"actual47");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal",65);return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=token,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>token&&Idle(),"49 and actual idle",65);
}
void Refresh(){long s=Current().StateSequence;Check(client.RequestBladeRootEnduranceState(),"read-only current directory");Until(()=>Current().StateSequence>s&&!client.BladeRootEndurancePending,"state reply");}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("target absent");
void ToTarget(uint uid){targetUid=uid;var d=MobileBladeEnduranceCampContract.TargetCatalog.Single(x=>x.SpawnId==uid);Walk(d.X,d.Z);Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(uid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"known actual camp target");Refresh();}
void EquipGlove()
{
 var eq=client.EquipmentState!;var old=eq.Items.SingleOrDefault(i=>i.Storage==0);
 if(old is not null){Check(client.RequestEquipment(eq,old),"unequip previous starter weapon");Until(()=>!eq.Busy&&eq.Items.All(i=>i.Storage!=0),"unequipped");}
 var item=eq.Items.Single(i=>i.TypeId==1005);Check(client.RequestEquipment(eq,item),"equip real1005");Until(()=>!eq.Busy&&Current().Weapon is{Approved:true,Type:1005},"glove confirmed");
}
StoredMobileTumoCast Cast(bool basic=false)
{
 Refresh();Until(()=>basic?client.CanCastBladeRootBasicAttack(Target()):client.CanCastBladeRootEndurance(Target(),11069),"ordinary/skill available",8);
 int count=Ledger().Casts.Count;Check(count<5&&(basic?client.TryCastBladeRootBasicAttack(Target()):client.TryCastBladeRootEndurance(Target(),11069)),"bounded real cast to camp"+targetUid);
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"resolved real cast",8);
 var cast=Ledger().Casts[^1];Check(cast.TargetUid==targetUid&&cast.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth&&cast.RootImpact is{MaximumHp:1440},"real committed per-target1440 receipt");
 Console.WriteLine("CAMP_CAST "+Json(new{targetUid,basic,cast.Sequence,cast.GasCost,cast.RootImpact}));return cast;
}
try
{
 var initialMarker=Json(host.Store.State.MobileTumoWorld);var ids=new uint[]{28732}.Concat(MobileBladeEnduranceCampContract.TargetCatalog.Select(d=>d.SpawnId)).ToArray();
 Check(ids.Length==11&&ids.Distinct().Count()==11,"old28732 plus10 exact new camp targets");
 var snapshots=ids.Select(uid=>host.CaptureOrdinaryCreature(8,uid)).ToArray();
 Check(snapshots.Select(n=>n.CreationIdentity).Distinct(ReferenceEqualityComparer.Instance).Count()==11&&snapshots.All(n=>n.ResourceState.Hp==1440&&n.ResourceState.MaxHp==1440&&!n.IsDead),"11 independent actual live1440 health owners");
 foreach(var d in MobileBladeEnduranceCampContract.TargetCatalog){var n=host.CaptureOrdinaryCreature(8,d.SpawnId);Check(n.Position.X==d.X&&n.Position.Z==d.Z&&!n.Move.IsMoving,"exact passive camp source point "+d.SpawnId);Check(host.InspectMobileCombatRespawnWait(d.SpawnId).DelayFrames==540,"same original540 deadline "+d.SpawnId);}
 Check(host.CaptureOrdinaryCreature(8,28732).Position.X==34.099998474121094f,"old28732 source position unchanged");
 foreach(uint uid in ids)MobileBladeRootCombatPolicy.RequireAcceptedTargetUid(host.Store.State,uid);
 Check(BladeRootEnduranceDefinitions.All.Count==13&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"all13 unchanged Endurance definitions admit exact camp target IDs through shared store gate");
 bool rejected=false;try{MobileBladeRootCombatPolicy.RequireAcceptedTargetUid(host.Store.State,999999);}catch(InvalidDataException){rejected=true;}Check(rejected,"unlisted target remains rejected");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=user,Password=password});Check(auth.Success&&auth.BladeRootEnduranceAccepted&&auth.BladeRootEnduranceCampAccepted,"negotiated Camp on unchanged25");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="营地测试者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"isolated fixture character created");character=created.CharacterId;Enter(true);EquipGlove();
 var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.CanUseBladeRootEnduranceCamp&&Current().Targets is{Length:11},"11 actual current82 directory creations");Check(Current().TargetUid==28732&&Current().PolicyId==MobileBladeRootEnduranceContract.PolicyId&&Current().TargetHealth==MobileBladeRootEnduranceContract.TargetHealth,"legacy state identity and save-compatible health preserved");
 ToTarget(28733);var a=Cast();if(a.RootImpact!.Trace.Damage==0)a=Cast();Check(a.RootImpact!.Trace.Damage>0,"first camp target takes legitimate skill damage");
 ToTarget(28734);var b=Cast();if(b.RootImpact!.Trace.Damage==0)b=Cast();Check(b.RootImpact!.Trace.Damage>0,"second camp target takes legitimate skill damage");
 var ordinary=Cast(true);Check(ordinary.DefinitionId==Current().GloveBasicAttack!.Definition.DefinitionId&&ordinary.GasCost==0&&ordinary.MpBefore==ordinary.MpAfter,"ordinary glove attack real receipt without Gas/MP cost");
 Check(host.Store.State.MobileMetricRecords[character].RootEnemyCombat is null,"passive camp creates no unsolicited retaliation");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"explicit Leave");
 string oldCasts=Json(Ledger()),oldWeapons=Json(host.Store.State.MobileTumoWeapons![character]),oldMarker=Json(host.Store.State.MobileTumoWorld);int oldCharacters=host.Store.State.Characters.Count;
 client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=NewHost();Check(Json(host.Store.State.MobileTumoWorld)==initialMarker&&oldMarker==initialMarker&&Json(host.Store.State.MobileTumoCasts![character])==oldCasts&&Json(host.Store.State.MobileTumoWeapons![character])==oldWeapons&&host.Store.State.Characters.Count==oldCharacters,"reopen existing fixture save preserves marker role inventory and cast history without reseed");
 client=NewClient();last=Stopwatch.GetTimestamp();host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"reconnect same save");
 var login=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=user,Password=password});Check(login.Success&&login.Characters.Any(c=>c.Id==character),"same existing account and character login");Enter(true);Until(()=>client.CanUseBladeRootEnduranceCamp&&Current().Targets is{Length:11},"same saved map8 has11 real targets");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"resumed role clean Leave");
 Console.WriteLine($"FINALPASS {checks} EnduranceCamp checks; real two-target skills plus ordinary,11 source health owners, same-save reopen; no live camp kill/respawn or13-skill combat matrix");
}
finally{client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
