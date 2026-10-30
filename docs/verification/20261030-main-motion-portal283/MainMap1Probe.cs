using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;

// QA observer only. Product scene, transport, 31 navigation gates, map, actor,
// health, pose and input controllers are unchanged referenced production DLL.
// Reflection below GETS fields/properties only; no SetValue, private invocation,
// direct Move/Attack/Receive calls, injected DTOs, life changes, or teleports.
public partial class MainMap1Probe:Node
{
 bool requestMotion;int activeMotionFrames,activeIdleFrames,startupIdleFrames;readonly Dictionary<long,long> firstActiveFrames=[];long lastMotionSequence;long terminalEmptyFrame=-1;readonly HashSet<long> commands=[];
 const uint Target=100013186;
 const BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 NewConfiguredWorldMain? main;ActorView? target;bool done;long started;
 readonly List<object> events=[];readonly List<string> checks=[];
 readonly Dictionary<long,NewConfiguredAll31Attack> requests=[];
 long observedPose;bool sourceRun,poseAligned,sourceRunAligned,sourceReceipt,approachObserved;
 static object? F(object? o,string n)=>o?.GetType().GetField(n,Any)?.GetValue(o);
 static T? F<T>(object? o,string n)=>F(o,n) is T v?v:default;
 static object? P(object? o,string n)=>o?.GetType().GetProperty(n,Any)?.GetValue(o);
 T Need<T>(string n) where T:class=>F<T>(main,n)??throw new Exception("missing product field "+n);
 NewConfiguredWorldPosition? Position=>F<NewConfiguredWorldPosition>(main,"position");
 NewOrdinaryPlayerLifeState? Life=>P(F(main,"ordinaryLife"),"State") as NewOrdinaryPlayerLifeState;
 NewAll31CombatClientState Combat=>Need<NewAll31CombatClientState>("all31Client");
 NewOrdinaryMonsterPoseClientState Poses=>Need<NewOrdinaryMonsterPoseClientState>("ordinaryPose");
 NewConfiguredAll31HealthRow? Hp=>Combat.Published.GetValueOrDefault(Target);
 NewOrdinaryMonsterPoseRow? Pose=>Poses.Published.SingleOrDefault(p=>p.EntityId==Target);
 double Age=>(System.Environment.TickCount64-started)/1000d;
 void Check(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);Log("check",label);}
 void Log(string kind,object value){events.Add(new{at=Age,kind,value});GD.Print("MAIN_PROBE "+kind+" "+JsonSerializer.Serialize(value));}
 public override void _Input(InputEvent e){if(e is InputEventMouseButton b)Log("driver-input-callback",new{b.Pressed,x=b.Position.X,y=b.Position.Y});}
 public override void _UnhandledInput(InputEvent e){if(e is InputEventMouseButton b)Log("driver-unhandled-callback",new{b.Pressed,x=b.Position.X,y=b.Position.Y});}
 void InputState(string label)
 {
  var hover=GetViewport().GuiGetHoveredControl();var ancestors=new List<object>();
  for(Node? n=hover;n is not null;n=n.GetParent())if(n is Control c)ancestors.Add(new{path=c.GetPath().ToString(),filter=c.MouseFilter.ToString(),visible=c.IsVisibleInTree(),rect=c.GetGlobalRect().ToString()});
  Log("input-state",new{label,mainInput=main?.IsProcessingInput(),mainUnhandled=main?.IsProcessingUnhandledInput(),windowFocus=GetWindow().HasFocus(),viewport=GetViewport().GetVisibleRect().ToString(),mouse=GetViewport().GetMousePosition().ToString(),PlayerHealthAllowsAction=P(main,"PlayerHealthAllowsAction"),TalkFamilyWorldAdmitted=P(main,"TalkFamilyWorldAdmitted"),BasicAttackModalOpen=P(main,"BasicAttackModalOpen"),InventoryOpen=P(main,"InventoryOpen"),GenericTalkOpen=P(main,"GenericTalkOpen"),WorldMapOpen=P(F(main,"worldMap"),"IsOpen"),NpcOpen=P(F(main,"npcView"),"IsOpen"),ManualOpen=P(F(main,"manualLevel"),"IsOpen"),GuideOpen=P(F(main,"guide1203"),"IsOpen"),commandRevision=F(main,"commandRevision"),queuedMove=F(main,"queuedMove")?.ToString(),ancestors});
 }
 static double Distance(double x,double z,double tx,double tz)=>Math.Sqrt((x-tx)*(x-tx)+(z-tz)*(z-tz));
 void Observe()
 {
  if(main is null||Position is not{} p)return;
  var motion=F(main,"all31Motion");var pending=F(F(motion,"state"),"pending");
  if(P(pending,"Request") is NewConfiguredAll31Attack request&&!requests.ContainsKey(request.RequestSequence))
  {requests.Add(request.RequestSequence,request);Log("actual-main-issued-request",new{request.RequestSequence,request.EntityId,request.RuntimePoseRevision,request.TargetRevision,request.WorldRevision,PoseRevision=Poses.PoseRevision,Player=new{p.X,p.Z},Target=Pose});}
  var hero=F<ActorView>(main,"hero");
  if(hero?.HasMeta("new_world_motion_bound_tracks")==true&&hero.GetMeta("new_world_motion_bound_tracks").AsInt32()==123&&hero.GetMeta("new_world_motion_source").AsString()=="act_k1_m1")sourceReceipt=true;
  if(Pose is{} pose&&target is not null)
  {
   if(pose.Moving&&target.CurrentClip=="run")sourceRun=true;
   var expected=Need<MapLoader>("map").RenderActorPosition(new Jianxia2.Shared.Vec3((float)pose.X,(float)pose.Y,(float)pose.Z));
   if(pose.Moving&&target.Position.DistanceTo(expected)<.0001f)poseAligned=true;
   if(pose.Moving&&target.CurrentClip=="run"&&target.Position.DistanceTo(expected)<.0001f)sourceRunAligned=true;
   if(Poses.PoseRevision!=observedPose){observedPose=Poses.PoseRevision;Log("pose",new{revision=observedPose,pose,clip=target.CurrentClip,actor=new{target.Position.X,target.Position.Y,target.Position.Z},player=new{p.X,p.Z},playerHp=Life?.Hp});}
  }
  if(F(main,"clickAttack") is{} click&&P(click,"Active") is true&&P(click,"EntityId") is uint clicked&&clicked==Target&&Hp?.Hp==100&&F(main,"commandRevision") is not null)approachObserved=true;
 }
 public override void _Process(double delta){if(done)return;try{Observe();ObserveMotion();}catch(Exception e){Finish(false,e.ToString());}}
 async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);if(done)throw new Exception("probe already stopped");}
 async Task Wait(Func<bool> condition,double seconds,string label)
 {
  double until=Age+seconds;
  while(!condition())
  {if(Age>until||Age>85)throw new Exception("bounded wait: "+label+"; status="+F<Label>(main,"status")?.Text);if(Life?.Hp==0)throw new Exception("actual player died during "+label);await Frame();}
  Observe();
 }
 async Task Click(Vector2 screen,string label,Func<Vector2>? refresh=null)
 {
  Check(GetViewport().GetVisibleRect().HasPoint(screen),"on-screen actual input: "+label);
  Vector2 window=GetViewport().GetFinalTransform()*screen,global=GetViewport().GetScreenTransform()*screen;
  Log("input",new{label,x=screen.X,y=screen.Y,windowX=window.X,windowY=window.Y,transform=GetViewport().GetFinalTransform().ToString()});
  Input.ParseInputEvent(new InputEventMouseMotion{Position=window,GlobalPosition=global});
  await Frame();
  if(refresh is not null)
  {
   screen=refresh();window=GetViewport().GetFinalTransform()*screen;global=GetViewport().GetScreenTransform()*screen;
   Input.ParseInputEvent(new InputEventMouseMotion{Position=window,GlobalPosition=global});
   Input.FlushBufferedEvents();
   Log("click-camera-refresh",new{label,x=screen.X,y=screen.Y});
  }
  InputState(label+" before press");
  Check(GetViewport().GetMousePosition().DistanceTo(screen)<.1f,"window event transforms back to intended viewport point");
  Input.ParseInputEvent(new InputEventMouseButton{Position=window,GlobalPosition=global,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true});Input.FlushBufferedEvents();Observe();
  await Frame();InputState(label+" after press");Input.ParseInputEvent(new InputEventMouseButton{Position=window,GlobalPosition=global,ButtonIndex=MouseButton.Left,Pressed=false});
 }
 async Task Cancel()
 {
  Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=true});
  await Frame();Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=false});
  Check(P(F(main,"clickAttack"),"Active") is false,"real Escape cancels auto-repeat intent");
 }
 async Task Ground(double x,double z,string label)
 {
  var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");
  var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
  Check(!view.TryPickPortal(camera,screen,out _)&&!view.TryPickNpc(camera,screen,out _)&&!view.TryPickAll31Monster(camera,screen,out _),"ground input does not hit another product target: "+label);
  long before=Position!.Revision;
  Log("ground-goal",new{label,x,z,before});
  await Click(screen,label,()=>camera.UnprojectPosition(new Vector3((float)x,0,-(float)z)));
  await Wait(()=>Position is{} p&&p.Revision>before&&Distance(p.X,p.Z,x,z)<.09&&F(main,"commandRevision") is null&&F(main,"queuedMove") is null,8,label+" authoritative arrival");
  await Wait(()=>Need<ActorView>("hero").Position.DistanceTo(Need<MapLoader>("map").RenderConfiguredActorPosition(Position!.X,Position.Z))<.12f,2,"display caught up");
 }
 async Task TargetClick(string label)
 {
  var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");
  var origin=camera.UnprojectPosition(target!.GlobalPosition);Vector2? selected=null;var candidates=new List<Vector2>();
  // Seed from real source visuals, then ask the unchanged complete product picker.
  // Never synchronously scan hundreds of full 275-actor picks while the Host advances.
  foreach(var text in target.GetChildren().OfType<Label3D>().Where(x=>x.Name=="SourceIdentityName"&&x.IsVisibleInTree()))candidates.Add(camera.UnprojectPosition(text.GlobalPosition));
  foreach(var mesh in Descendants(target).OfType<MeshInstance3D>().Where(x=>x.Mesh is not null&&x.IsVisibleInTree()))
  {Node3D space=mesh.Skin is not null&&mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is{} skeleton?skeleton:mesh;candidates.Add(camera.UnprojectPosition(space.GlobalTransform*mesh.GetAabb().GetCenter()));}
  candidates.AddRange(new[]{origin,origin+new Vector2(-15,15),origin+new Vector2(15,15),origin+new Vector2(-35,20),origin+new Vector2(0,20),origin+new Vector2(0,-20)});
  double began=Age;int attempts=0;
  foreach(var s in candidates.Distinct())
  {
   if(Age-began>.65)break;
   if(s.Y<125||s.Y>760||s.X<350||s.X>1100||!GetViewport().GetVisibleRect().HasPoint(s))continue;
   attempts++;
   if(!view.TryPickPortal(camera,s,out _)&&!view.TryPickNpc(camera,s,out _)&&view.TryPickAll31Monster(camera,s,out uint id)&&id==Target){selected=s;break;}
   await Frame(); // Allow actual Main/life processing between any rejected candidates.
  }
  Log("bounded-source-pick",new{label,attempts,seconds=Age-began});
  Check(selected is not null,"actual original target is pickable inside clear viewport");await Click(selected!.Value,label);
 }
 static IEnumerable<Node> Descendants(Node node){foreach(var child in node.GetChildren()){yield return child;foreach(var nested in Descendants(child))yield return nested;}}
 void ObserveMotion()
 {
  if(main is null||F<ActorView>(main,"hero") is not{} hero||!GodotObject.IsInstanceValid(hero))return;
  if(F(hero,"_authoritativeMotion") is not NewAuthoritativeMotionState state)return;
  var last=F(state,"last") as NewConfiguredMotionLifecycle;var buffer=F(hero,"_snapshotMotion");long sampleFrame=(long)Engine.GetProcessFrames();
  if(last is not null&&state.HoldRun&&!firstActiveFrames.ContainsKey(last.CommandSequence))firstActiveFrames.Add(last.CommandSequence,sampleFrame);
  if(last is not null&&last.MotionSequence!=lastMotionSequence){lastMotionSequence=last.MotionSequence;commands.Add(last.CommandSequence);Log("actual-admitted-motion",new{processFrame=sampleFrame,frame=last,clip=hero.CurrentClip,pending=P(buffer,"PendingPoints"),isMoving=P(buffer,"IsMoving"),state.RouteActive,state.HoldRun,state.Terminal,state.Invalidated});}
  if(state.HoldRun&&!hero.Dead&&F<double>(hero,"_actionTime")<=0){activeMotionFrames++;if(hero.CurrentClip=="idle"){if(last is not null&&firstActiveFrames.GetValueOrDefault(last.CommandSequence)==sampleFrame)startupIdleFrames++;else activeIdleFrames++;}}
  bool empty=state.Terminal&&P(buffer,"PendingPoints") is int count&&count==0&&P(buffer,"IsMoving") is false;
  long frameNumber=(long)Engine.GetProcessFrames();
  if(empty){if(terminalEmptyFrame<0)terminalEmptyFrame=frameNumber;else if(frameNumber>terminalEmptyFrame&&hero.CurrentClip!="idle")throw new Exception("terminal empty queue failed next processed frame idle");}else terminalEmptyFrame=-1;
 }
 (double x,double z) ClearGoal(double distance)
 {
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;var camera=Need<Camera3D>("camera");var view=Need<NewConfiguredWorldPresentation>("presentation");
  for(int n=0;n<32;n++){double angle=n*Math.PI/16,x=Position!.X+Math.Cos(angle)*distance,z=Position.Z+Math.Sin(angle)*distance;var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
   if(!nav.Contains((float)x,(float)z)||nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z)) is null||!GetViewport().GetVisibleRect().HasPoint(screen)||screen.Y<140||screen.Y>760||view.TryPickPortal(camera,screen,out _)||view.TryPickNpc(camera,screen,out _)||view.TryPickAll31Monster(camera,screen,out _))continue;
   if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(8).HasPoint(screen)))continue;return(x,z);
  }throw new Exception("no real clear native ground destination");
 }
 async Task Stopped(string label)
 {
  await Wait(()=>Need<ActorView>("hero").CurrentClip=="idle"&&Need<ActorView>("hero").Position.DistanceTo(Need<MapLoader>("map").RenderConfiguredActorPosition(Position!.X,Position.Z))<.12f,3,label+" actual original actor idle and caught up");
  if(requestMotion)Check(F(Need<ActorView>("hero"),"_authoritativeMotion") is NewAuthoritativeMotionState {Terminal:true,RouteActive:false,HoldRun:false},label+" authority explicit terminal");
  var at=Need<ActorView>("hero").Position;await Frame();await Frame();Check(Need<ActorView>("hero").CurrentClip=="idle"&&Need<ActorView>("hero").Position.DistanceTo(at)<.0001f,label+" no trailing run or position drift");
 }
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;ProcessPriority=100;
  try
  {
   // The referenced actual type is loaded before resolving its original scene script.
   Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(typeof(BusinessMain).Assembly);
   requestMotion=true;main=new NewConfiguredWorldMain{RequestOrdinaryMotion=true};AddChild(main);
   await Wait(()=>F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished&&P(main,"PlayerHealthAllowsAction") is true,25,"real join+rosterACK+completehealth+life+pose");
   Check(Position!.ClientMapId==25&&Life?.Hp==100,"actual fresh map25 and authoritative HP100 admitted");
   var world=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");
   Log("actual-counts",new{world.EntityCount,world.PortalCount,world.PortalOptionCount});
   Check(world.EntityCount==65&&world.PortalCount==4,"actual retained map25 roster has65 actors plus3 source portals and1 existing NEW guide");
   Check(Need<ActorView>("hero").ModelPath=="res://assets/characters/player_unity_1011.gltf","actual Main uses original male1011");
   var npc=world.GetChildren().OfType<ActorView>().Single(a=>a.EntityId==100024845);
   Check(npc.IsVisibleInTree()&&npc.SourceMeshCount>0,"retained Quanzhou NPC Yang Zongbao has visible mesh");
   Check(Descendants(npc).OfType<MeshInstance3D>().Any(m=>m.IsVisibleInTree()&&m.Mesh is not null),"NPC contains actually visible mesh child");
   Check(!camera.IsPositionBehind(npc.GlobalPosition)&&GetViewport().GetVisibleRect().HasPoint(camera.UnprojectPosition(npc.GlobalPosition)),"near-entry NPC is in actual camera viewport");
   long epoch=Position.MapEpoch;var instance=Combat.InstanceId;
   Log("quanzhou-mounted",new{Position.ClientMapId,Position.X,Position.Z,epoch,instance,entities=world.EntityCount,portals=world.PortalCount,fallbacks=world.FallbackCount,npcId=npc.EntityId,npcModel=npc.ModelPath,npcMeshes=npc.SourceMeshCount});
   await Wait(()=>F(Need<ActorView>("hero"),"_authoritativeMotion") is NewAuthoritativeMotionState,3,"map25 actual motion owner admitted");
   var priorMotion=(NewAuthoritativeMotionState)F(Need<ActorView>("hero"),"_authoritativeMotion")!;Check(priorMotion.Owner.MapId==25,"actual map25 owner");
   const string portalKey="NEW-source-portal:25:283";
   var row=world.CurrentPortal(portalKey);Check(row is not null&&row.TravelAvailable&&row.TargetClientMapId==8,"actual source portal283 targets8 and is server-admitted available");
   var carrier=world.GetChildren().OfType<NewConfiguredPortalCarrier>().Single(n=>n.Name=="PortalNpc_283");
   var rings=carrier.GetChildren().OfType<MeshInstance3D>().Where(n=>n.Name.ToString().StartsWith("NEW_ProvisionalPulse_")).ToArray();
   Check(carrier.IsVisibleInTree()&&rings.Length==3&&rings.All(n=>n.Mesh is TorusMesh&&n.IsVisibleInTree()),"actual source portal has3 visible NEW provisional pulse rings");
   Log("portal-visual",new{carrier.EffectClassification,carrier.OriginalEffectBindingStatus,carrier.OriginalEffectStatus,bodyActors=carrier.GetChildren().OfType<ActorView>().Count(),rings=rings.Length});
   var legs=new (double x,double z)[]{(67.87879284945402,77.76970152421431),(65.35758035833186,76.60606488314542),(62.836367867209695,75.44242824207653),(60.31515537608753,74.27879160100764),(57.793942884965375,73.11515495993875),(55.27273039384322,71.95151831886984),(52.75151790272106,70.78788167780095),(50.2303054115989,69.62424503673206),(47.709092920476735,68.46060839566317),(45.18788042935458,67.29697175459428),(42.66666793823242,66.13333511352539),(40.68333435058594,67.10833485921223),(38.70000076293945,68.0833346048991),(36.71666717529297,69.05833435058594),(35.548319385699784,71.13218822441954),(34.37997159610661,73.20604209825314),(33.21162380651343,75.27989597208675),(32.043276016920245,77.35374984592035)};
   for(int i=0;i<legs.Length;)
   {
    int selectedLeg=-1;
    for(int j=i;j<Math.Min(i+4,legs.Length);j++)
    {var pt=camera.UnprojectPosition(new Vector3((float)legs[j].x,0,-(float)legs[j].z));if(GetViewport().GetVisibleRect().HasPoint(pt)&&!world.TryPickPortal(camera,pt,out _)&&!world.TryPickNpc(camera,pt,out _)&&!world.TryPickAll31Monster(camera,pt,out _)){selectedLeg=j;break;}}
    Check(selectedLeg>=0,"native corridor has clear actual ground click within next4 waypoints");
    if(selectedLeg!=i)Log("qa-skip-occluded-waypoint",new{from=i,to=selectedLeg});
    await Ground(legs[selectedLeg].x,legs[selectedLeg].z,"native-corridor-leg-"+selectedLeg);i=selectedLeg+1;
   }
   Check(Distance(Position!.X,Position.Z,row!.X,row.Z)>1.8,"before actual portal click owner remains outside travel contact");
   Vector2 selected=default;bool found=false;
   foreach(var anchor in new[]{carrier.GlobalPosition}.Concat(carrier.GetChildren().OfType<Label3D>().Select(n=>n.GlobalPosition)))
   {var screen=camera.UnprojectPosition(anchor);if(GetViewport().GetVisibleRect().HasPoint(screen)&&world.TryPickPortal(camera,screen,out var picked)&&picked==portalKey){selected=screen;found=true;break;}}
   Check(found,"actual source portal pointer target visible and picked by product");
   await Click(selected,"actual-left-click-source-portal283");await Frame();
   await Wait(()=>Position!.ClientMapId==8&&F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished,30,"normal Main approach/contact travel and map8 roster admitted");
   await Wait(()=>F(Need<ActorView>("hero"),"_authoritativeMotion") is NewAuthoritativeMotionState state&&state.Owner.MapId==8,3,"map8 fresh motion owner admitted");
   var nextMotion=(NewAuthoritativeMotionState)F(Need<ActorView>("hero"),"_authoritativeMotion")!;
   Check(priorMotion.Invalidated&&!ReferenceEquals(priorMotion,nextMotion)&&nextMotion.Owner.MapEpoch>priorMotion.Owner.MapEpoch,"actual travel retires old motion owner and binds new epoch");
   Log("motion-crossmap-owner",new{old=priorMotion.Owner,priorMotion.Invalidated,current=nextMotion.Owner});
   var world8=Need<NewConfiguredWorldPresentation>("presentation");camera=Need<Camera3D>("camera");
   Check(Position!.MapEpoch>epoch&&!ReferenceEquals(world,world8)&&Need<MapLoader>("map").MapId==10008,"travel increments epoch and replaces actual visual world");
   Check(!GodotObject.IsInstanceValid(world)||!world.IsInsideTree(),"old Quanzhou presentation retired from tree");
   var actors=world8.GetChildren().OfType<ActorView>().ToArray();
   Check(actors.Length>0&&actors.Any(a=>a.IsVisibleInTree()&&a.SourceMeshCount>0),"map8 admitted visible NPC/monster mesh actors");
   Check(world8.EntityCount==252&&actors.Any(a=>a.EntityId==100028982&&a.IsVisibleInTree()&&a.SourceMeshCount>0)&&actors.Any(a=>a.EntityId==100028732&&a.IsVisibleInTree()&&a.SourceMeshCount>0),"new map admits252 actors including actual NPC Liu and monster Wulai");
   Log("map8-mounted",new{Position.ClientMapId,Position.MapEpoch,Position.X,Position.Z,world8.EntityCount,world8.PortalCount,world8.FallbackCount,actors=actors.Select(a=>new{a.EntityId,a.ModelPath,a.SourceMeshCount,visible=a.IsVisibleInTree()})});
   // Map8 native arrival-point coordinates are checked below, then normal input picks a clear local point.
   bool moved=false;
   for(int i=0;i<12&&!moved;i++)
   {
    double angle=i*Math.PI/6,x=Position.X+Math.Cos(angle)*1.8,z=Position.Z+Math.Sin(angle)*1.8;
    var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
    if(!GetViewport().GetVisibleRect().HasPoint(screen)||world8.TryPickPortal(camera,screen,out _)||world8.TryPickNpc(camera,screen,out _)||world8.TryPickAll31Monster(camera,screen,out _))continue;
    await Ground(x,z,"map8-post-arrival-move");moved=true;
   }
   Check(moved&&Position.ClientMapId==8&&Life!.Hp>0&&requests.Count==0,"after real source portal travel normal ground input works without attacks");
   await Stopped("map8 post-arrival real route");Log("motion-summary",new{activeMotionFrames,activeIdleFrames,commands=commands.ToArray()});
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  var report=new{passed=ok,error,seconds=Age,classification="actual-product-Main-optin-motion-original-portal283-map25to8-headless",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
