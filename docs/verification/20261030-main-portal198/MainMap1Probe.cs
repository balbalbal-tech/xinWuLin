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
 public override void _Process(double delta){if(done)return;try{Observe();}catch(Exception e){Finish(false,e.ToString());}}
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
  if(label.StartsWith("native-corridor-leg-"))Check(!Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().HasPoint(screen)),"final refreshed ground click is outside actual HUD buttons");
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
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;ProcessPriority=100;
  try
  {
   // The referenced actual type is loaded before resolving its original scene script.
   Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(typeof(BusinessMain).Assembly);
   using var packed=GD.Load<PackedScene>("res://Business/Business.tscn")??throw new Exception("original Business scene missing");
   var business=packed.Instantiate<BusinessMain>();AddChild(business);
   main=business.GetChildren().OfType<NewConfiguredWorldMain>().Single();
   await Wait(()=>F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished&&P(main,"PlayerHealthAllowsAction") is true,25,"real join+rosterACK+completehealth+life+pose");
   Check(Position!.ClientMapId==2&&Life?.Hp==100,"actual fresh map2 authoritative HP100 admitted");
   var world=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");
   Check(world.EntityCount==81&&world.PortalCount==4,"actual Chengdu81 NPC plus3source portals and1existing NEW guide");
   long epoch=Position.MapEpoch;var instance=Combat.InstanceId;
   Log("chengdu-mounted",new{Position.ClientMapId,Position.X,Position.Z,epoch,instance,world.EntityCount,world.PortalCount,world.FallbackCount});
   const string portalKey="NEW-source-portal:2:198";
   var row=world.CurrentPortal(portalKey);Check(row is not null&&row.TravelAvailable&&row.TargetClientMapId==3,"actual source portal198 targets3 and is server-admitted available");
   var carrier=world.GetChildren().OfType<NewConfiguredPortalCarrier>().Single(n=>n.Name=="PortalNpc_198");
   var rings=carrier.GetChildren().OfType<MeshInstance3D>().Where(n=>n.Name.ToString().StartsWith("NEW_ProvisionalPulse_")).ToArray();
   Check(carrier.IsVisibleInTree()&&rings.Length==3&&rings.All(n=>n.Mesh is TorusMesh&&n.IsVisibleInTree()),"actual source portal has3 visible NEW provisional pulse rings");
   Log("portal-visual",new{carrier.EffectClassification,carrier.OriginalEffectBindingStatus,carrier.OriginalEffectStatus,bodyActors=carrier.GetChildren().OfType<ActorView>().Count(),rings=rings.Length});
   var legs=new (double x,double z)[]{(91.11528460184732,73.8416748046875),(90.49722798665364,73.01667404174805),(89.87917137145996,72.1916732788086),(89.26111475626628,71.36667251586914),(88.6430581410726,70.54167175292969),(88.0250015258789,69.71667098999023),(86.84948086738586,69.26198363304138),(85.67396020889282,68.80729627609253),(84.49843955039978,68.35260891914368),(83.32291889190674,67.89792156219482),(82.1473982334137,67.44323420524597),(80.97187757492065,66.98854684829712),(79.79635691642761,66.53385949134827),(78.62083625793457,66.07917213439941),(77.44531559944153,65.62448477745056),(76.26979494094849,65.16979742050171),(75.09427428245544,64.71511006355286),(73.9187536239624,64.260422706604),(72.74323296546936,63.80573534965515),(71.56771230697632,63.3510479927063),(70.39219164848328,62.896360635757446),(69.21667098999023,62.441673278808594),(69.52917098999023,61.1875057220459),(69.84167098999023,59.9333381652832),(70.15417098999023,58.67917060852051),(70.46667098999023,57.42500305175781),(70.03333740234375,56.37583618164062),(69.60000381469726,55.32666931152344),(69.16667022705079,54.277502441406256),(68.7333366394043,53.228335571289065),(68.30000305175781,52.179168701171875),(67.86666946411133,51.130001831054685),(67.43333587646484,50.080834960937494),(67.00000228881837,49.03166809082031),(66.56666870117188,47.98250122070313),(66.13333511352539,46.93333435058594),(65.64375114440918,45.97708463668823),(65.15416717529297,45.02083492279053),(64.66458320617676,44.06458520889282),(64.17499923706055,43.10833549499512),(63.097395181655884,42.47343963384628),(62.01979112625122,41.83854377269745),(60.94218707084656,41.203647911548615),(59.864583015441895,40.56875205039978),(58.78697896003723,39.933856189250946),(57.70937490463257,39.29896032810211),(56.631770849227905,38.66406446695328),(55.55416679382324,38.02916860580444),(54.47656273841858,37.39427274465561),(53.398958683013916,36.759376883506775),(52.32135462760925,36.12448102235794),(51.24375057220459,35.489585161209106),(50.16614651679993,34.85468930006027),(49.088542461395264,34.21979343891144),(48.0109384059906,33.584897577762604),(46.93333435058594,32.95000171661377),(46.50666770935059,31.86000156402588),(46.08000106811524,30.77000141143799),(45.65333442687988,29.680001258850098),(45.22666778564453,28.590001106262207),(44.80000114440918,27.500000953674316),(44.37333450317383,26.410000801086426),(43.94666786193848,25.320000648498535),(43.52000122070312,24.230000495910645),(43.09333457946777,23.140000343322754),(42.66666793823242,22.050000190734863),(41.59872376157486,21.46946006471622),(40.5307795849173,20.888919938697576),(39.462835408259735,20.308379812678933),(38.394891231602166,19.72783968666029),(37.326947054944604,19.147299560641645),(36.25900287828704,18.566759434623002)};
   var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")??throw new Exception("native navigation absent");
   for(int i=0;i<legs.Length;)
   {
    int selectedLeg=-1;double goalX=0,goalZ=0;
    for(int j=i;j<Math.Min(i+4,legs.Length)&&selectedLeg<0;j++)
    foreach(var offset in new[]{(0d,0d),(.7,0d),(-.7,0d),(0d,.7),(0d,-.7),(.7,.7),(-.7,.7),(.7,-.7),(-.7,-.7)})
    {
     if(j==legs.Length-1&&offset!=(0d,0d))continue;
     double x=legs[j].x+offset.Item1,z=legs[j].z+offset.Item2;
     if(!nav.Contains((float)x,(float)z))continue;
     var route=nav.FindPath(new Jianxia2.Shared.Vec3((float)Position!.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z));if(route is null)continue;
     var pt=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));if(!GetViewport().GetVisibleRect().HasPoint(pt)||world.TryPickPortal(camera,pt,out _)||world.TryPickNpc(camera,pt,out _)||world.TryPickAll31Monster(camera,pt,out _))continue;
     if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(16).HasPoint(pt)))continue;
     Input.ParseInputEvent(new InputEventMouseMotion{Position=GetViewport().GetFinalTransform()*pt,GlobalPosition=GetViewport().GetScreenTransform()*pt});Input.FlushBufferedEvents();await Frame();
     if(GetViewport().GuiGetHoveredControl() is not null){Log("qa-avoid-hud-overlap",new{leg=j,hover=GetViewport().GuiGetHoveredControl().GetPath().ToString()});continue;}
     selectedLeg=j;goalX=x;goalZ=z;break;
    }
    Check(selectedLeg>=0,"native corridor offers visible UI-free walkable pointer goal");
    Log("qa-selected-visible-waypoint",new{from=i,to=selectedLeg,x=goalX,z=goalZ});
    await Ground(goalX,goalZ,"native-corridor-leg-"+selectedLeg);i=selectedLeg+1;
   }
   Check(Distance(Position!.X,Position.Z,row!.X,row.Z)>1.8,"before actual portal click owner remains outside travel contact");
   Vector2 selected=default;bool found=false;
   foreach(var anchor in new[]{carrier.GlobalPosition}.Concat(carrier.GetChildren().OfType<Label3D>().Select(n=>n.GlobalPosition)))
   {var screen=camera.UnprojectPosition(anchor);if(GetViewport().GetVisibleRect().HasPoint(screen)&&world.TryPickPortal(camera,screen,out var picked)&&picked==portalKey){selected=screen;found=true;break;}}
   Check(found,"actual source portal pointer target visible and picked by product");
   await Click(selected,"actual-left-click-source-portal198");await Frame();
   await Wait(()=>Position!.ClientMapId==3&&F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished,30,"normal Main approach/contact travel and map3 roster admitted");
   Check(Distance(Position!.X,Position.Z,65.95110321044922,66.74089813232422)<.00001,"actual arrival equals retained map3 arrival75");
   var world3=Need<NewConfiguredWorldPresentation>("presentation");camera=Need<Camera3D>("camera");
   Check(Position!.MapEpoch>epoch&&!ReferenceEquals(world,world3)&&Need<MapLoader>("map").MapId==10003,"travel increments epoch and replaces actual visual world");
   Check(!GodotObject.IsInstanceValid(world)||!world.IsInsideTree(),"old Chengdu presentation retired from tree");
   var actors=world3.GetChildren().OfType<ActorView>().ToArray();
   Check(actors.Length>0&&actors.Any(a=>a.IsVisibleInTree()&&a.SourceMeshCount>0),"map3 admitted visible NPC/monster mesh actors");
   Check(world3.EntityCount==169&&actors.Any(a=>a.EntityId==100013674&&a.IsVisibleInTree()&&a.SourceMeshCount>0)&&actors.Any(a=>a.EntityId==100013595&&a.IsVisibleInTree()&&a.SourceMeshCount>0),"new map admits169 actors including actual NPC Zhuge Qi and monster hooligan");
   Log("map3-mounted",new{Position.ClientMapId,Position.MapEpoch,Position.X,Position.Z,world3.EntityCount,world3.PortalCount,world3.FallbackCount,actors=actors.Select(a=>new{a.EntityId,a.ModelPath,a.SourceMeshCount,visible=a.IsVisibleInTree()})});
   // Map8 native arrival-point coordinates are checked below, then normal input picks a clear local point.
   var arrivalNav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")??throw new Exception("arrival native navigation absent");
   bool moved=false;
   for(int i=0;i<12&&!moved;i++)
   {
    double angle=i*Math.PI/6,x=Position.X+Math.Cos(angle)*1.8,z=Position.Z+Math.Sin(angle)*1.8;
    if(!arrivalNav.Contains((float)x,(float)z)||arrivalNav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z)) is null)continue;
    var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
    if(!GetViewport().GetVisibleRect().HasPoint(screen)||world3.TryPickPortal(camera,screen,out _)||world3.TryPickNpc(camera,screen,out _)||world3.TryPickAll31Monster(camera,screen,out _))continue;
    await Ground(x,z,"map3-post-arrival-move");moved=true;
   }
   Check(moved&&Position.ClientMapId==3&&Life!.Hp>0&&requests.Count==0,"after real source portal travel normal ground input works without attacks");
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  var report=new{passed=ok,error,seconds=Age,classification="actual-Business-scene-Main-real-Host-real-input-original-map2-to-map3-assets-headless-no-BAT-Windows-all31-visual-claim",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
