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
 double lastDamageAt;long observedHealth;bool lastAliveRouteActive;
 readonly List<object> monsterFrames=[];bool captureMonster;int replayBetweenEndpoints;
 bool lagAttackArmed,lagAttackPressed,lagApproachObserved,secondAuthorityChecked;long lagClickRevision;
 uint Target=100013186;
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
  if(Life is{} currentLife&&currentLife.HealthRevision!=observedHealth){if(observedHealth>0&&currentLife.Hp<100){lastDamageAt=Age;Log("actual-life-observed",new{currentLife.Hp,currentLife.HealthRevision,currentLife.LifeSequence,at=Age,lastAliveRouteActive});}observedHealth=currentLife.HealthRevision;}
  if(Life?.Hp>0&&F(F(main,"hero"),"_authoritativeMotion") is NewAuthoritativeMotionState liveState)lastAliveRouteActive=liveState.RouteActive;
  if(lagAttackPressed&&F(main,"clickAttackGoal") is{} goal){if(!lagApproachObserved)Log("lag-click-actual-approach",new{goal=goal.ToString(),position=Position,pose=Pose,commandRevision=F(main,"commandRevision")});lagApproachObserved=true;}
  var motion=F(main,"all31Motion");var pending=F(F(motion,"state"),"pending");
  if(P(pending,"Request") is NewConfiguredAll31Attack request&&!requests.ContainsKey(request.RequestSequence))
  {requests.Add(request.RequestSequence,request);Log("actual-main-issued-request",new{request.RequestSequence,request.EntityId,request.RuntimePoseRevision,request.TargetRevision,request.WorldRevision,PoseRevision=Poses.PoseRevision,Player=new{p.X,p.Z},Target=Pose});if(lagAttackPressed&&requests.Count==2){double distance=Distance(p.X,p.Z,Pose!.X,Pose.Z);Check(distance<=1.5001&&request.RuntimePoseRevision==Poses.PoseRevision,"second attack uses latest authoritative pose inside unchanged1.5range");secondAuthorityChecked=true;Log("lag-attack-issued-authority",new{request,position=Position,pose=Pose,distance,actor=new{target!.Position.X,target.Position.Z}});}}
  var hero=F<ActorView>(main,"hero");
  if(hero?.HasMeta("new_world_motion_bound_tracks")==true&&hero.GetMeta("new_world_motion_bound_tracks").AsInt32()==123&&hero.GetMeta("new_world_motion_source").AsString()=="act_k1_m1")sourceReceipt=true;
  if(target is not null&&!GodotObject.IsInstanceValid(target))target=null;
  if(target is null&&F<NewConfiguredWorldPresentation>(main,"presentation") is{} live&&GodotObject.IsInstanceValid(live))target=live.GetChildren().OfType<ActorView>().FirstOrDefault(a=>a.EntityId==Target);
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
 public override void _Process(double delta){if(done)return;try{Observe();ObserveMotion();ObserveMonsterFrame(delta);}catch(Exception e){Finish(false,e.ToString());}}
 async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);if(done)throw new Exception("probe already stopped");}
 async Task Wait(Func<bool> condition,double seconds,string label,bool allowExpectedDeath=false)
 {
  double until=Age+seconds;
  while(!condition())
  {if(Age>until||Age>85)throw new Exception("bounded wait: "+label+"; status="+F<Label>(main,"status")?.Text);if(Life?.Hp==0&&!allowExpectedDeath)throw new Exception("actual player died during "+label);await Frame();}
  Observe();
 }
 async Task Click(Vector2 screen,string label,Func<Vector2>? refresh=null)
 {
  Check(GetViewport().GetVisibleRect().HasPoint(screen),"on-screen actual input: "+label);
  Vector2 window=GetViewport().GetFinalTransform()*screen,global=GetViewport().GetScreenTransform()*screen;
  Log("input",new{label,x=screen.X,y=screen.Y,windowX=window.X,windowY=window.Y,transform=GetViewport().GetFinalTransform().ToString()});
  Input.ParseInputEvent(new InputEventMouseMotion{Position=window,GlobalPosition=global});
  if(lagAttackArmed)Input.FlushBufferedEvents();else await Frame();
  if(refresh is not null)
  {
   screen=refresh();window=GetViewport().GetFinalTransform()*screen;global=GetViewport().GetScreenTransform()*screen;
   Input.ParseInputEvent(new InputEventMouseMotion{Position=window,GlobalPosition=global});
   Input.FlushBufferedEvents();
   Log("click-camera-refresh",new{label,x=screen.X,y=screen.Y});
  }
  InputState(label+" before press");
  Check(GetViewport().GetMousePosition().DistanceTo(screen)<.1f,"window event transforms back to intended viewport point");
  if(lagAttackArmed&&label=="actual1087 monster left click")
  {
   double gap=Math.Sqrt(Math.Pow(target!.Position.X-Pose!.X,2)+Math.Pow(target.Position.Z+Pose.Z,2)),distance=Distance(Position!.X,Position.Z,Pose.X,Pose.Z);
   var view=Need<NewConfiguredWorldPresentation>("presentation");var cam=Need<Camera3D>("camera");
   Check(Pose.Moving&&gap>.1&&distance>1.5,"actual second pointer press while displayed target lags>0.1 and authority out of1.5range");
   Check(view.TryPickAll31Monster(cam,screen,out uint picked)&&picked==Target,"current rendered original monster actually under second mouse press");
   lagClickRevision=Position.Revision;lagAttackPressed=true;lagAttackArmed=false;Log("lag-target-real-click",new{gap,distance,position=Position,pose=Pose,actor=new{target.Position.X,target.Position.Z},screen=new{screen.X,screen.Y}});
  }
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
  if(!lagAttackArmed){await Frame();await Frame();}var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");var origin=camera.UnprojectPosition(target!.GlobalPosition);var candidates=new List<Vector2>{origin};
  foreach(var text in target.GetChildren().OfType<Label3D>().Where(n=>n.IsVisibleInTree()))candidates.Add(camera.UnprojectPosition(text.GlobalPosition));
  foreach(var mesh in Descendants(target).OfType<MeshInstance3D>().Where(n=>n.Mesh is not null&&n.IsVisibleInTree())){Node3D space=mesh.Skin is not null&&mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is{} skeleton?skeleton:mesh;candidates.Add(camera.UnprojectPosition(space.GlobalTransform*mesh.GetAabb().GetCenter()));}
  foreach(int x in new[]{-20,0,20})foreach(int y in new[]{-30,-10,10,30})candidates.Add(origin+new Vector2(x,y));
  foreach(var q in candidates.Distinct()){if(!GetViewport().GetVisibleRect().HasPoint(q))continue;bool portal=view.TryPickPortal(camera,q,out _),npc=view.TryPickNpc(camera,q,out uint npcId),monster=view.TryPickAll31Monster(camera,q,out uint id);Log("actual-monster-pointer-candidate",new{q.X,q.Y,portal,npc,npcId,monster,id,Target});if(portal||npc||!monster||id!=Target)continue;await Click(q,"actual1087 monster left click",()=>camera.UnprojectPosition(target!.GlobalPosition)+(q-origin));return;}throw new Exception("actual firstmonster not pickable");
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
  while(legs.Count>0&&Distance(legs[^1].x,legs[^1].z,x,z)<1.8)legs.RemoveAt(legs.Count-1);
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
  Check(Distance(Position!.X,Position.Z,x,z)<=3.4,"real walk reaches close monster view proximity");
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
 (double x,double z) ClearGoal(double distance)
 {
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;var camera=Need<Camera3D>("camera");var view=Need<NewConfiguredWorldPresentation>("presentation");
  for(int n=0;n<32;n++){double angle=n*Math.PI/16,x=Position!.X+Math.Cos(angle)*distance,z=Position.Z+Math.Sin(angle)*distance;var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
   if(!nav.Contains((float)x,(float)z)||nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z)) is null||!GetViewport().GetVisibleRect().HasPoint(screen)||screen.Y<140||screen.Y>760||view.TryPickPortal(camera,screen,out _)||view.TryPickNpc(camera,screen,out _)||view.TryPickAll31Monster(camera,screen,out _))continue;
   if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(8).HasPoint(screen)))continue;return(x,z);
  }throw new Exception("no real clear native ground destination");
 }
 (double x,double z,double length) DeathGoal(double maximumRange)
 {
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;var camera=Need<Camera3D>("camera");var view=Need<NewConfiguredWorldPresentation>("presentation");
  foreach(double length in new[]{2.0,1.8,1.4})for(int n=0;n<64;n++)
  {double angle=n*Math.PI/32,x=Position!.X+Math.Cos(angle)*length,z=Position.Z+Math.Sin(angle)*length;var monster=Pose!;if(Distance(x,z,monster.X,monster.Z)>maximumRange-.05)continue;
   var route=nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z));if(route is null)continue;double total=0,lx=Position.X,lz=Position.Z;foreach(var point in route){total+=Distance(lx,lz,point.X,point.Z);lx=point.X;lz=point.Z;}if(total>length+.1)continue;
   var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));if(!GetViewport().GetVisibleRect().HasPoint(screen)||screen.Y<140||screen.Y>760||view.TryPickPortal(camera,screen,out _)||view.TryPickNpc(camera,screen,out _)||view.TryPickAll31Monster(camera,screen,out _))continue;
   return(x,z,length);
  }throw new Exception("no real clear native near-retaliator route");
 }
 async Task Stopped(string label)
 {
  await Wait(()=>Need<ActorView>("hero").CurrentClip=="idle"&&Need<ActorView>("hero").Position.DistanceTo(Need<MapLoader>("map").RenderConfiguredActorPosition(Position!.X,Position.Z))<.12f,3,label+" actual original actor idle and caught up");
  if(requestMotion)Check(F(Need<ActorView>("hero"),"_authoritativeMotion") is NewAuthoritativeMotionState {Terminal:true,RouteActive:false,HoldRun:false},label+" authority explicit terminal");
  var at=Need<ActorView>("hero").Position;await Frame();await Frame();Check(Need<ActorView>("hero").CurrentClip=="idle"&&Need<ActorView>("hero").Position.DistanceTo(at)<.0001f,label+" no trailing run or position drift");
 }
 void ObserveMonsterFrame(double delta)
 {
  if(!captureMonster||main is null||target is null||!GodotObject.IsInstanceValid(target)||Pose is not{} pose)return;
  var rendered=Need<MapLoader>("map").RenderActorPosition(new Jianxia2.Shared.Vec3((float)pose.X,(float)pose.Y,(float)pose.Z));if(pose.Moving&&Life?.Hp>0&&target.Position.DistanceTo(rendered)>.0001f)replayBetweenEndpoints++;
  monsterFrames.Add(new{reactionSequence=main.HasMeta("ordinary_reaction_sequence")?main.GetMeta("ordinary_reaction_sequence").AsInt64():0,reactionApplied=main.HasMeta("ordinary_reaction_applied")&&main.GetMeta("ordinary_reaction_applied").AsBool(),queueRetired=P(F(main,"ordinarySegmentReplay"),"Retired"),queuePoseRevision=P(F(main,"ordinarySegmentReplay"),"PoseRevision"),at=Age,processFrame=Engine.GetProcessFrames(),delta,poseRevision=Poses.PoseRevision,pose,actor=new{target.Position.X,target.Position.Y,target.Position.Z,clip=target.CurrentClip,heading=target.SourceHeadingDegrees},player=Position,playerHp=Life?.Hp,lifeSequence=Life?.LifeSequence,healthRevision=Life?.HealthRevision,monsterHp=Hp?.Hp,requestCount=requests.Count});
 }
 (double x,double z) MonsterGround(bool lateral)
 {
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;var camera=Need<Camera3D>("camera");var view=Need<NewConfiguredWorldPresentation>("presentation");
  double baseAngle=Math.Atan2(Position!.Z-Pose!.Z,Position.X-Pose.X)+(lateral?Math.PI/2:0);
  for(int n=0;n<24;n++){double angle=baseAngle+n*Math.PI/12,x=Position.X+Math.Cos(angle)*3,z=Position.Z+Math.Sin(angle)*3;var screen=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
   var path=nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z));
   if(path is null||!nav.Contains((float)x,(float)z)||Distance(x,z,Pose.X,Pose.Z)<2.5||!GetViewport().GetVisibleRect().HasPoint(screen)||screen.Y<140||screen.Y>760||view.TryPickPortal(camera,screen,out _)||view.TryPickNpc(camera,screen,out _)||view.TryPickAll31Monster(camera,screen,out _))continue;
   if(Descendants(main!).OfType<BaseButton>().Any(b=>b.IsVisibleInTree()&&b.GetGlobalRect().Grow(8).HasPoint(screen)))continue;
   Log("monster-real-side-route",new{lateral,x,z,start=Position,source=Pose});return(x,z);
  }throw new Exception("no actual clear native side route for monster observation");
 }
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;ProcessPriority=100;
  try
  {
   // The referenced actual type is loaded before resolving its original scene script.
   Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(typeof(BusinessMain).Assembly);
   requestMotion=!System.IO.File.Exists(ProjectSettings.GlobalizePath("res://legacy-control.txt"));
   main=new NewConfiguredWorldMain{RequestOrdinaryMonsterReplay=true};AddChild(main); // Candidate public Export before Ready; product Main not a private setup path.
   await Wait(()=>F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished&&P(main,"PlayerHealthAllowsAction") is true,25,"real join+rosterACK+completehealth+life+pose");
   Check(Position!.ClientMapId==1&&Life?.Hp==100&&Poses.PoseRevision==1,"actual fresh map1/life100/source pose1 admitted");
   target=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().Single(a=>a.EntityId==Target);
   Log("actual-npc-model",new{Target,target.ModelPath,target.SourceMeshCount});
   Check(Need<ActorView>("hero").ModelPath=="res://assets/characters/player_unity_1011.gltf","actual Main selects original male1011");
   Log("mount",new{map=Need<MapLoader>("map").MapId,entities=Need<NewConfiguredWorldPresentation>("presentation").EntityCount,fallbacks=Need<NewConfiguredWorldPresentation>("presentation").FallbackCount,epoch=Position.MapEpoch,instance=Combat.InstanceId});
   var originalWorld=Need<Node3D>("world");var presentation=Need<NewConfiguredWorldPresentation>("presentation");int entityCount=presentation.EntityCount;
   Check(F<bool>(main,"defaultGenericNegotiated"),"normal source binding mutually negotiated without old generic mode");
   var composite=F(main,"defaultComposite")??throw new Exception("full composite missing");
   Log("normal-full-composite",new{identity=P(P(composite,"Composite"),"Identity"),talkIdentity=P(P(composite,"Talk"),"Identity"),killIdentity=P(P(composite,"Kill"),"Identity")});
   Check(P(F(main,"ordinaryMotionWire"),"Negotiated") is bool admitted&&admitted==requestMotion,"exact requested/default mode negotiation");
   Check(P(main,"RequestOrdinaryMonsterReplay") is true&&F(main,"ordinarySegmentReplay") is not null,"candidate actual Main public Export enables admitted segment replay");
   Check(target.ModelPath=="res://assets/characters/monster_10001.gltf","actual source1087 renders original monster10001");
   await WalkToNpc(100013186,60.6067008972168,-25.093700408935547);captureMonster=true;await MonsterClick();
   await Wait(()=>Hp?.Hp==75,5,"exact one legal first hit before cancelling repeat");await Cancel();
   var away=MonsterGround(false);await Ground(away.x,away.z,"actual retreat triggers original monster pursuit");
   var side=MonsterGround(true);await Ground(side.x,side.z,"actual lateral direction change during monster pursuit");
   await Wait(()=>Pose is{Moving:true} moving&&Math.Sqrt(Math.Pow(target!.Position.X-moving.X,2)+Math.Pow(target.Position.Z+moving.Z,2))>.1&&Distance(Position!.X,Position.Z,moving.X,moving.Z)>1.7,3,"actual pursued target has nonzero visual lag and requires approach");
   lagAttackArmed=true;await MonsterClick();
   await Wait(()=>Hp?.Hp==50,7,"second real click automatically approaches latest authority and commits75to50");await Cancel();
   Check(lagAttackPressed&&lagApproachObserved&&Position!.Revision>lagClickRevision,"out-of-range click caused actual authoritative movement, not idle standing");
   Check(secondAuthorityChecked&&requests.Count==2&&Hp?.Hp==50&&Life?.Hp>0,"exact two legal player hits, original HP no injection or extra hit");
   Log("lag-attack-completed",new{position=Position,pose=Pose,health=Hp,playerHp=Life!.Hp,requests=requests.Values});
   Log("monster-frame-summary",new{frames=monsterFrames.Count,sourceRun,poseAligned,sourceRunAligned,replayBetweenEndpoints});
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../monster-render-frames.json"),JsonSerializer.Serialize(monsterFrames,new JsonSerializerOptions{WriteIndented=true}));
  var report=new{passed=ok,error,seconds=Age,classification="actual-product-Main-optin-monster-lag-real-second-click-auto-approach-authoritative-hit-headless",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
