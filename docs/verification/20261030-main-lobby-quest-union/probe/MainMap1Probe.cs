using System.Reflection;
using Jianxia2.Client.Networking;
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
 int activeMotionFrames,activeIdleFrames,startupIdleFrames;readonly Dictionary<long,long> firstActiveFrames=[];long lastMotionSequence;long terminalEmptyFrame=-1;readonly HashSet<long> commands=[];
 uint Target=100013421;
 const BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 NewConfiguredWorldMain? main;ActorView? target;bool done;long started;
 readonly List<object> events=[];readonly List<string> checks=[];
 readonly Dictionary<long,NewConfiguredAll31Attack> requests=[];
 bool trackerSeen;string trackerDiagnostic="";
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
  var trackerRow=P(F(main,"taskTrackerAdapter"),"Current");trackerSeen|=trackerRow is not null;
  if(trackerSeen)
  {
   var manual=F(main,"manualLevel");var buttons=Descendants(main).OfType<Button>().Where(x=>x.Name=="SourceTaskTrackerInspect").Select(x=>new{visible=x.IsVisibleInTree(),x.Disabled}).ToArray();
   var talkCoordinator=F(F(main,"defaultGenericView"),"coordinator");var talkState=F(talkCoordinator,"state");var context=P(main,"DefaultGenericContext");
   var diagnostic=new{position=Position,talkOpenedPosition=P(F(talkState,"opened"),"Position"),coordinatorOpenedPosition=P(F(talkCoordinator,"opened"),"Position"),pendingTalkRequestId=P(P(talkState,"Pending"),"RequestId"),talkContextPosition=P(context,"Position"),talkContextCanInteract=P(context,"CanInteract"),motionActive=P(F(Need<ActorView>("hero"),"_authoritativeMotion"),"RouteActive"),motionTerminal=P(F(Need<ActorView>("hero"),"_authoritativeMotion"),"Terminal"),rowPresent=trackerRow is not null,authenticatedIdentityPresent=P(manual,"AuthenticatedCharacterId") is not null,worldRevision=p.Revision,manualScope=P(P(F(manual,"state"),"Last"),"Scope"),manualRefresh=F(manual,"refresh"),manualReadPending=P(F(manual,"state"),"ReadPending"),manualRequestSequence=F(F(manual,"state"),"sequence"),trackerIntent=P(P(F(main,"trackerApproach"),"Current"),"IntentId"),npcPending=P(F(main,"npcApproach"),"HasPending"),buttons};
   string key=JsonSerializer.Serialize(diagnostic);if(key!=trackerDiagnostic){trackerDiagnostic=key;Log("tracker-owner-observation",diagnostic);}
  }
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
  Log("npc-pick-candidates",candidates.Select(q=>new{q.X,q.Y}).ToArray());double began=Age;int attempts=0;
  foreach(var s in candidates.Distinct())
  {
   if(Age-began>.65)break;
   if(s.Y<125||s.Y>760||!GetViewport().GetVisibleRect().HasPoint(s))continue;
   if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(8).HasPoint(s)))continue;
   attempts++;
   if(!view.TryPickPortal(camera,s,out _)&&view.TryPickNpc(camera,s,out uint id)&&id==Target){selected=s;break;}
   await Frame(); // Allow actual Main/life processing between any rejected candidates.
  }
  Log("bounded-source-pick",new{label,attempts,seconds=Age-began});
  Check(selected is not null,"actual original target is pickable inside clear viewport");await Click(selected!.Value,label);
 }
 static IEnumerable<Node> Descendants(Node node){foreach(var child in node.GetChildren()){yield return child;foreach(var nested in Descendants(child))yield return nested;}}
 async Task MonsterClick()
 {
  var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");var candidates=new List<Vector2>{camera.UnprojectPosition(target!.GlobalPosition)};
  foreach(var text in target.GetChildren().OfType<Label3D>().Where(n=>n.IsVisibleInTree()))candidates.Add(camera.UnprojectPosition(text.GlobalPosition));
  foreach(var mesh in Descendants(target).OfType<MeshInstance3D>().Where(n=>n.Mesh is not null&&n.IsVisibleInTree())){Node3D space=mesh.Skin is not null&&mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is{} skeleton?skeleton:mesh;candidates.Add(camera.UnprojectPosition(space.GlobalTransform*mesh.GetAabb().GetCenter()));}
  foreach(var q in candidates){if(!GetViewport().GetVisibleRect().HasPoint(q)||view.TryPickPortal(camera,q,out _)||view.TryPickNpc(camera,q,out _)||!view.TryPickAll31Monster(camera,q,out uint id)||id!=Target)continue;await Click(q,"actual1087 monster left click");return;}throw new Exception("actual firstmonster not pickable");
 }
 async Task UiClick(Button button,string label)
 {
  string currentName=button.Name;await Frame();await Frame();
  if(!GodotObject.IsInstanceValid(button)||!button.IsInsideTree()){await Wait(()=>Descendants(main!).OfType<Button>().Any(b=>b.Name==currentName&&b.IsVisibleInTree()&&!b.Disabled),5,"current rebuilt button "+currentName);button=Descendants(main!).OfType<Button>().Single(b=>b.Name==currentName&&b.IsVisibleInTree()&&!b.Disabled);}
  Node? ancestor=button.GetParent();while(ancestor is not null&&ancestor is not Control{ClipContents:true})ancestor=ancestor.GetParent();
  if(ancestor is Control{ClipContents:true} sc)
  {
   for(int wheel=0;!sc.GetGlobalRect().Grow(-8).HasPoint(button.GetGlobalRect().GetCenter())&&wheel<45;wheel++)
   {
    var center=sc.GetGlobalRect().GetCenter();var direction=button.GetGlobalRect().GetCenter().Y>center.Y?MouseButton.WheelDown:MouseButton.WheelUp;var window=GetViewport().GetFinalTransform()*center;var global=GetViewport().GetScreenTransform()*center;
    Input.ParseInputEvent(new InputEventMouseMotion{Position=window,GlobalPosition=global});Input.ParseInputEvent(new InputEventMouseButton{Position=window,GlobalPosition=global,ButtonIndex=direction,Pressed=true});Input.FlushBufferedEvents();await Frame();Input.ParseInputEvent(new InputEventMouseButton{Position=window,GlobalPosition=global,ButtonIndex=direction,Pressed=false});await Frame();
   }
   Check(sc.GetGlobalRect().Grow(-8).HasPoint(button.GetGlobalRect().GetCenter()),"actual task choice inside clipped scroll viewport");
  }
  await Click(button.GetGlobalRect().GetCenter(),label,()=>button.GetGlobalRect().GetCenter());
 }
 async Task Button(string name)
 {
  await Wait(()=>Descendants(main!).OfType<Button>().Any(b=>b.Name==name&&b.IsVisibleInTree()&&!b.Disabled),5,"real enabled button "+name);
  var b=Descendants(main!).OfType<Button>().Single(b=>b.Name==name&&b.IsVisibleInTree()&&!b.Disabled);await UiClick(b,name);
 }
 async Task OpenQuest(string role)
 {
  await TargetClick("actual NPC1201 "+role);
  var npc=Need<NewConfiguredNpcReadClientState>("npcClient");var view=Need<NewConfiguredNpcReadView>("npcView");
  await Wait(()=>view.IsOpen&&npc.Menu?.EntityId==Target&&npc.Menu.Kind=="Menu",8,"real NPC1201 menu "+role);
  var key="quest:1204:"+role;var b=Descendants(view).OfType<Button>().Single(b=>b.IsVisibleInTree()&&!b.Disabled&&b.HasMeta("new_readonly_key")&&b.GetMeta("new_readonly_key").AsString()==key);
  await UiClick(b,"real NPC1201 task choice "+role);
 }
 async Task WalkToNpc(uint id,double x,double z)
 {
  Target=id;target=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().Single(a=>a.EntityId==Target);
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")??throw new Exception("native nav absent");
  var route=nav.FindPath(new Jianxia2.Shared.Vec3((float)Position!.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z))??throw new Exception("actual NPC route unavailable");
  Log("native-npc-route",new{id,x,z,points=route});
  var legs=new List<(double x,double z)>();double lx=Position!.X,lz=Position.Z,length=0;
  foreach(var end in route){double d=Distance(lx,lz,end.X,end.Z);length+=d;int count=(int)Math.Ceiling(d/1.4);double ox=lx,oz=lz;for(int n=1;n<=count;n++)legs.Add((ox+(end.X-ox)*n/count,oz+(end.Z-oz)*n/count));lx=end.X;lz=end.Z;}
  while(legs.Count>0&&Distance(legs[^1].x,legs[^1].z,x,z)<2.6)legs.RemoveAt(legs.Count-1);
  Log("native-route-length",new{id,length,legs=legs.Count});
  var camera=Need<Camera3D>("camera");var world=Need<NewConfiguredWorldPresentation>("presentation");
  for(int i=0;i<legs.Count;)
  {
   int selected=-1;double gx=0,gz=0;
   for(int j=i;j<Math.Min(i+4,legs.Count)&&selected<0;j++)
   foreach(var offset in new[]{(0d,0d),(.7,0d),(-.7,0d),(0d,.7),(0d,-.7),(.7,.7),(-.7,.7),(.7,-.7),(-.7,-.7)})
   {
    double tx=legs[j].x+offset.Item1,tz=legs[j].z+offset.Item2;if(!nav.Contains((float)tx,(float)tz))continue;
    if(nav.FindPath(new Jianxia2.Shared.Vec3((float)Position!.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)tx,0,(float)tz)) is null)continue;
    var pt=camera.UnprojectPosition(new Vector3((float)tx,0,-(float)tz));
    if(!GetViewport().GetVisibleRect().HasPoint(pt)||world.TryPickPortal(camera,pt,out _)||world.TryPickNpc(camera,pt,out _)||world.TryPickAll31Monster(camera,pt,out _))continue;
    if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(16).HasPoint(pt)))continue;
    selected=j;gx=tx;gz=tz;break;
   }
   Check(selected>=0,"native NPC corridor offers clear pointer waypoint");await Ground(gx,gz,"npc1201-native-leg-"+selected);i=selected+1;
  }
  Check(Distance(Position!.X,Position.Z,x,z)<=4.8,"real walk reaches NPC view proximity");
 }
 (double x,double z) TrackerGround(bool near)
 {
  const double nx=-23.374500274658203,nz=-28.06679916381836;var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;var camera=Need<Camera3D>("camera");var world=Need<NewConfiguredWorldPresentation>("presentation");
  double baseAngle=Math.Atan2(Position!.Z-nz,Position.X-nx),radius=near?1.3:3.4;
  for(int n=0;n<32;n++){double angle=baseAngle+n*Math.PI/16,x=nx+Math.Cos(angle)*radius,z=nz+Math.Sin(angle)*radius;
   if(!nav.Contains((float)x,(float)z)||nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z)) is null)continue;
   var point=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));if(!GetViewport().GetVisibleRect().HasPoint(point)||world.TryPickPortal(camera,point,out _)||world.TryPickNpc(camera,point,out _)||world.TryPickAll31Monster(camera,point,out _))continue;
   if(Descendants(main!).OfType<BaseButton>().Any(button=>button.IsVisibleInTree()&&button.GetGlobalRect().Grow(8).HasPoint(point)))continue;return(x,z);
  }throw new Exception("no actual clear native tracker contact test point");
 }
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
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;ProcessPriority=100;
  try
  {
   Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(typeof(BusinessMain).Assembly);
   var scene=GD.Load<PackedScene>("res://Business/Business.tscn").Instantiate();AddChild(scene);
   await Wait(()=>Descendants(scene).OfType<NewConfiguredWorldMain>().Any(),8,"original Business ordinary lobby scene");main=Descendants(scene).OfType<NewConfiguredWorldMain>().Single();
   await Wait(()=>F<NewNamedLobbyWireClient>(main,"lobbyWire")?.IsAuthenticated==true,20,"real authenticated local character directory");
   var wire=F<NewNamedLobbyWireClient>(main,"lobbyWire")!;var transport=Need<GameConnection>("connection");
   string episode=System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://lobby-episode.txt")).Trim();bool resume=episode=="resume2";int career=episode=="create1"?1:2;string name=career==1?"青禾一":"QingHeEr";
   var initial=wire.State.Selector.Current??throw new Exception("authenticated original selector absent");
   Log("lobby-initial-list",new{episode,initial.DirectoryRevision,initial.Rows});
   Check(initial.Rows.Length==2,"fresh or exact-resume directory has expected original role count");
   Check(!wire.EnteredWorld&&Position is null,"no gameplay entry before real row selection");
   await Button("OrdinaryLobbyShowRoles");await Wait(()=>wire.State.Selector.Current is{} list&&list.Rows.Any(r=>r.Name==name&&r.Career==career)&&wire.State.PendingRead is null,8,"original selector actual named row");
   var shown=wire.State.Selector.Current!;int index=shown.Rows.ToList().FindIndex(r=>r.Name==name&&r.Career==career);var selected=shown.Rows[index];
   var selectedDirectory=F<NewCharacterDirectoryListing>(wire,"listing")!.Rows.Single(r=>r.SlotId==selected.OpaqueId);
   Check(shown.Rows.Length==2,"creation adds exactly one row; resume adds none");
   Check(selected.OpaqueId.Length>0&&shown.Rows.Count(r=>r.Name==name)==1,"exact opaque role only once in server listing");
   Check(resume,"name proof only reselects existing character; no new creation");
   await Button("SourceRoleRow"+index);await Button("SourceRoleEnter");
   await Wait(()=>wire.EnteredWorld&&F<bool>(main,"ready")&&Life?.Hp==100&&P(main,"PlayerHealthAllowsAction") is true&&Poses.HasPublished,30,"same-stream normal world Join admitted after actual selector Enter");
   Check(ReferenceEquals(transport,Need<GameConnection>("connection")),"lobby selection and gameplay Join use same real transport");
   Check(Position!.ClientMapId==1,"actual prior NEW guide travel persisted map1 for selected directory role");
   Check(Life!.Scope.CharacterId==selectedDirectory.CharacterId&&selectedDirectory.Career==career,"world owner exactly matches opaque directory row selected by actual UI");
   if(resume)Check(wire.State.LastCreated is null,"reconnect selected existing character without creating new one");
   Check(!Descendants(main!).OfType<Button>().Any(b=>b.IsVisibleInTree()&&(b.Name=="SourceCareerCreate"||b.Name=="SourceRoleEnter")),"world admission retires original lobby controls");
   Log("lobby-world-entered",new{episode,selected,selectedDirectory,characterId=Life!.Scope.CharacterId,Position,Life.Hp,Life.LifeSequence,manualCharacter=P(F(main,"manualLevel"),"AuthenticatedCharacterId")});
   await Wait(()=>P(main,"CurrentLobbyCharacterName")?.ToString()==name,3,"complete selected owner admits exact lobby display name");
   var heroName=Need<ActorView>("hero").GetChildren().OfType<Label3D>().Single(x=>x.Name=="NewWorldMotionHeroName");
   var hud=F(main,"sourceHud")!;var originalHud=F<SourcePrefabView>(hud,"source")!;var hudName=originalHud.Component<Label>("$playerName");
   Check(heroName.Text==name&&hudName.Text==name&&hudName.TooltipText==name,"original HUD and actual hero label both display exact selected durable name");
   Log("lobby-authenticated-name",new{admitted=P(main,"CurrentLobbyCharacterName"),display=P(main,"OrdinaryHeroDisplayName"),hero=heroName.Text,hud=hudName.Text,tooltip=hudName.TooltipText,selectedDirectory.CharacterId});
   await WalkToNpc(100013154,-23.374500274658203,-28.06679916381836);await OpenQuest("publisher");
   var view=F(main,"defaultGenericView")!;var coordinator=F(view,"coordinator")!;var state=F(coordinator,"state")!;var tracker=F(main,"taskTrackerAdapter")!;
   await Wait(()=>P(P(state,"Snapshot"),"Phase")?.ToString()=="NotAccepted",5,"actual named Career2 source1204 NotAccepted");
   Check(P(P(state,"Snapshot"),"Career") is int admittedCareer&&admittedCareer==2&&P(P(state,"Snapshot"),"RootExperience") is long beforeXp&&beforeXp==0,"directory-created Career2 has no invented quest or experience");
   await Button("NewSourceTaskAction");await Wait(()=>P(P(state,"Snapshot"),"Phase")?.ToString()=="Active",5,"actual original TaskForm Accept1204 by named directory role");
   Log("directory1204-accepted",new{snapshot=P(state,"Snapshot"),selectedDirectory.CharacterId});
   await Cancel();await Wait(()=>P(view,"IsOpen") is false,2,"real Escape closes accepted task");
   await OpenQuest("publisher");
   await Wait(()=>P(state,"Pending") is null&&P(P(state,"Snapshot"),"Phase")?.ToString()=="Active"&&P(tracker,"Current") is not null,5,"explicit real NPC Inspect establishes named-role Active HUD");
   Check(P(P(tracker,"Current"),"QuestId") is uint quest&&quest==1204&&P(P(state,"Snapshot"),"RootExperience") is long inspectXp&&inspectXp==0,"actual1204 HUD records inspected Active not fictional killprogress");
   Log("directory1204-explicit-inspect",new{snapshot=P(state,"Snapshot"),tracker=P(tracker,"Current")});
   await Cancel();await Wait(()=>P(view,"IsOpen") is false,2,"close original task panel retaining inspected HUD");
   var far=TrackerGround(false);await Ground(far.x,far.z,"actual walk beyond source NPC1.5 contact");
   await Wait(()=>Descendants(main!).OfType<Button>().Any(x=>x.Name=="SourceTaskTrackerInspect"&&x.IsVisibleInTree()&&!x.Disabled),3,"far historical HUD can request genuine approach after current manual read");
   var sequence=F(state,"sequence");var approach=F(main,"trackerApproach")!;var npcApproach=F(main,"npcApproach")!;
   await Button("SourceTaskTrackerInspect");
   await Wait(()=>P(approach,"Current") is not null&&P(npcApproach,"HasPending") is true,2,"actual remote HUD creates bounded NPC approach intent");
   Log("tracker-goto-started",new{position=Position,intent=P(approach,"Current"),command=F(main,"commandRevision"),queued=F(main,"queuedMove")});
   Check(P(view,"IsOpen") is false&&Equals(F(state,"sequence"),sequence),"remote click sends Move not premature Inspect");
   await Cancel();
   await Wait(()=>P(approach,"Current") is null&&P(npcApproach,"HasPending") is false,2,"real Escape cancels old tracker continuation");
   Check(Equals(F(state,"sequence"),sequence)&&P(view,"IsOpen") is false,"cancelled approach never executes Inspect or task mutation");
   Log("tracker-goto-escape-cancelled",new{position=Position,requestSequence=F(state,"sequence"),tracker=P(tracker,"Current")});
   var farther=TrackerGround(false);await Ground(farther.x,farther.z,"new genuine user ground Move after cancellation");
   await Wait(()=>F(main,"commandRevision") is null&&F(main,"queuedMove") is null,2,"new user Move settles without stale approach reopening task");
   Check(P(approach,"Current") is null&&P(view,"IsOpen") is false&&Equals(F(state,"sequence"),sequence),"old cancelled intent remains retired after actual replacement Move");
   var beforeGoRow=P(tracker,"Current");await Button("SourceTaskTrackerInspect");
   await Wait(()=>P(view,"IsOpen") is true&&P(state,"Pending") is null&&!ReferenceEquals(P(tracker,"Current"),beforeGoRow),8,"second explicit remote HUD automatically approaches and only then performs real Inspect");
   Check(Distance(Position!.X,Position.Z,-23.374500274658203,-28.06679916381836)<=1.5,"actual authoritative arrival within original NPC contact");
   Check(P(P(state,"Snapshot"),"Phase")?.ToString()=="Active"&&P(P(state,"Snapshot"),"RootExperience") is long finalXp&&finalXp==0,"only Inspect preserves actual named-role1204 Active and zero experience");
   Check(P(approach,"Current") is null&&P(npcApproach,"HasPending") is false,"successful read consumes only its own bounded continuation");
   Log("tracker-goto-arrived-inspected",new{position=Position,snapshot=P(state,"Snapshot"),tracker=P(tracker,"Current"),requestSequence=F(state,"sequence")});
   await Cancel();await Wait(()=>P(view,"IsOpen") is false,2,"close original task panel after remote readonly inspection");
   Check(requests.Count==0&&Life?.Hp==100,"tracker UI does not attack or mutate actual persisted health");
   Check(activeMotionFrames>0&&activeIdleFrames==0&&commands.Count>0,"integrated actual walking retains authority run without intermediate idle");
   Log("integrated-motion-summary",new{activeMotionFrames,activeIdleFrames,startupIdleFrames,commands=commands.ToArray(),heroClip=Need<ActorView>("hero").CurrentClip});
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  var report=new{passed=ok,error,seconds=Age,classification="actual-directory-created-Career2-source1204-Accept-explicitInspect-HUD-GoTo-not-directroot",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
