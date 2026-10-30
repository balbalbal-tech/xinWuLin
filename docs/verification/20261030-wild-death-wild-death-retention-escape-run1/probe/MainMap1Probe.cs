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
 bool observeDeath;double deathAt=-1,lastDeathSample=-1;long deadGeneration;readonly List<object> deathFrames=[];Vector2 lastMonsterPointer;
 bool requestMotion;int activeMotionFrames,activeIdleFrames,startupIdleFrames;readonly Dictionary<long,long> firstActiveFrames=[];long lastMotionSequence;long terminalEmptyFrame=-1;readonly HashSet<long> commands=[];
 double lastDamageAt;long observedHealth;bool lastAliveRouteActive;
 readonly List<object> monsterFrames=[];readonly List<object> twinFrames=[];bool instantTargetClick;bool captureMonster;int replayBetweenEndpoints;
 readonly HashSet<object> wireSeen=new(System.Collections.Generic.ReferenceEqualityComparer.Instance);readonly List<object> wireObservations=[];long wireOrder;
 NewOrdinaryMonsterPosePage? firstSiblingDeltaAfterReaction;bool reaction3WireSeen,siblingDeltaChecked;Vector3? priorSiblingPosition;
 uint Target=100013634;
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
 void ObserveWire()
 {
  if(done||F<GameConnection>(main,"connection") is not{} tcp)return;
  foreach(var packet in tcp.Incoming.ToArray())
  {
   if(!wireSeen.Add(packet))continue;object? safe=null;
   if(packet.Opcode==NewOrdinaryCharacterLobbyProtocol.Result)
   {
    var r=NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);
    safe=new{kind="lobbyResult",r.RequestId,r.Operation,r.Accepted,r.Code,listing=r.Listing,creation=r.Creation,selectedCharacter=r.Selection?.Character};
   }
   else if(packet.Opcode==NewConfiguredWorldContract.JoinResult)
   {
    var r=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;
    safe=new{kind="gameplayJoinResult",r.Accepted,r.Position,r.OrdinaryPlayerLifeCharacterId};
   }
   if(safe is not null)wireObservations.Add(new{order=++wireOrder,at=Age,processFrame=Engine.GetProcessFrames(),packet.Opcode,summary=safe});
  }
 }
 void Observe()
 {
  if(main is null||Position is not{} p)return;
  if(Life is{} currentLife&&currentLife.HealthRevision!=observedHealth){if(observedHealth>0&&currentLife.Hp<100){lastDamageAt=Age;Log("actual-life-observed",new{currentLife.Hp,currentLife.HealthRevision,currentLife.LifeSequence,at=Age,lastAliveRouteActive,mainCues=main!.GetMetaList().Where(k=>k.ToString().Contains("ordinary_")).Select(k=>new{key=k.ToString(),value=main.GetMeta(k).ToString()}).ToArray(),targetCues=target?.GetMetaList().Where(k=>k.ToString().Contains("ordinary_")).Select(k=>new{key=k.ToString(),value=target.GetMeta(k).ToString()}).ToArray(),targetClip=target?.CurrentClip,desiredHeading=F(target,"_desiredHeading"),sourceHeading=target?.SourceHeadingDegrees,facingYaw=F<Node3D>(target,"_facing")?.Rotation.Y,pose=Pose});}observedHealth=currentLife.HealthRevision;}
  if(Life?.Hp>0&&F(F(main,"hero"),"_authoritativeMotion") is NewAuthoritativeMotionState liveState)lastAliveRouteActive=liveState.RouteActive;
  var motion=F(main,"all31Motion");var pending=F(F(motion,"state"),"pending");
  if(P(pending,"Request") is NewConfiguredAll31Attack request&&!requests.ContainsKey(request.RequestSequence))
  {requests.Add(request.RequestSequence,request);Log("actual-main-issued-request",new{request.RequestSequence,request.EntityId,request.RuntimePoseRevision,request.TargetRevision,request.WorldRevision,PoseRevision=Poses.PoseRevision,Player=new{p.X,p.Z},Target=Pose});}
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
 public override void _Process(double delta){if(done)return;try{Observe();ObserveMotion();ObserveMonsterFrame(delta);ObserveDeath();}catch(Exception e){Finish(false,e.ToString());}}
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
  if(instantTargetClick)Input.FlushBufferedEvents();else await Frame();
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
  if(!instantTargetClick){await Frame();await Frame();}var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");var origin=camera.UnprojectPosition(target!.GlobalPosition);var candidates=new List<Vector2>{origin};
  foreach(var text in target.GetChildren().OfType<Label3D>().Where(n=>n.IsVisibleInTree()))candidates.Add(camera.UnprojectPosition(text.GlobalPosition));
  foreach(var mesh in Descendants(target).OfType<MeshInstance3D>().Where(n=>n.Mesh is not null&&n.IsVisibleInTree())){Node3D space=mesh.Skin is not null&&mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is{} skeleton?skeleton:mesh;candidates.Add(camera.UnprojectPosition(space.GlobalTransform*mesh.GetAabb().GetCenter()));}
  foreach(int x in new[]{-20,0,20})foreach(int y in new[]{-30,-10,10,30})candidates.Add(origin+new Vector2(x,y));
  foreach(var q in candidates.Distinct()){if(!GetViewport().GetVisibleRect().HasPoint(q))continue;bool portal=view.TryPickPortal(camera,q,out _),npc=view.TryPickNpc(camera,q,out uint npcId),monster=view.TryPickAll31Monster(camera,q,out uint id);Log("actual-monster-pointer-candidate",new{q.X,q.Y,portal,npc,npcId,monster,id,Target});if(portal||npc||!monster||id!=Target)continue;lastMonsterPointer=q;await Click(q,"actual1183 original monster left click");return;}throw new Exception("actual firstmonster not pickable");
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
  while(legs.Count>0&&Distance(legs[^1].x,legs[^1].z,x,z)<6.0)legs.RemoveAt(legs.Count-1);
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
  Check(Distance(Position!.X,Position.Z,x,z)<=7.5,"real ground walk approaches passive observation band");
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
  if(empty&&requests.Count==0&&F<double>(hero,"_actionTime")<=0){if(terminalEmptyFrame<0)terminalEmptyFrame=frameNumber;else if(frameNumber>terminalEmptyFrame&&hero.CurrentClip!="idle")throw new Exception("terminal empty queue failed next processed frame idle");}else terminalEmptyFrame=-1;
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
 object? ReadTrack(uint entity)
 {
  var tracks=F(F(main,"ordinarySegmentReplay"),"tracks") as System.Collections.IDictionary;if(tracks is null||!tracks.Contains(entity))return null;var track=tracks[entity];return new{reactionPaused=F(track,"ReactionPaused"),position=F(track,"Position"),latest=F(track,"Latest"),pending=P(F(track,"Points"),"Count"),waiting=F(track,"Waiting"),started=F(track,"Started"),received=F(track,"Received")};
 }
 void ObserveMonsterFrame(double delta)
 {
  if(!captureMonster||main is null||target is null||!GodotObject.IsInstanceValid(target)||Pose is not{} pose)return;
  var sibling=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().FirstOrDefault(a=>a.EntityId==100013187);
  if(sibling is not null)
  {
   if(!siblingDeltaChecked&&firstSiblingDeltaAfterReaction is{} wire&&Poses.PoseRevision>=wire.PoseRevision&&priorSiblingPosition is{} previous)
   {
    double step=Math.Sqrt(Math.Pow(sibling.Position.X-previous.X,2)+Math.Pow(sibling.Position.Z-previous.Z,2));
    Check(!wire.Full&&wire.BasePoseRevision>0,"post-reaction sibling movement is a real delta not required health Full");
    Log("candidate-sibling-first-delta",new{step,delta,bound=2*delta+.0001,wire.PoseRevision,wire.BasePoseRevision,wire.CombatRevision,wire.Checkpoint,previous=new{previous.X,previous.Z},current=new{sibling.Position.X,sibling.Position.Z},track=ReadTrack(sibling.EntityId)});
    Check(step<=2*delta+.0001,"nonattacked sibling first admitted delta stays within real frame speed2 not rebaseline snap");siblingDeltaChecked=true;
   }
   priorSiblingPosition=sibling.Position;
  }
  var rows=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().Where(a=>a.EntityId==100013186||a.EntityId==100013187).Select(a=>new{entity=a.EntityId,hp=Combat.Published.GetValueOrDefault(a.EntityId)?.Hp,pose=Poses.Published.SingleOrDefault(p=>p.EntityId==a.EntityId),queue=ReadTrack(a.EntityId),actor=new{a.Position.X,a.Position.Y,a.Position.Z,clip=a.CurrentClip,heading=a.SourceHeadingDegrees}}).ToArray();
  twinFrames.Add(new{status=F<Label>(main,"status")?.Text,combatRevision=P(Combat,"Revision"),waitingForFull=P(Poses,"WaitingForFull"),needsBaseline=F(main,"ordinarySegmentNeedsBaseline"),at=Age,processFrame=Engine.GetProcessFrames(),delta,lifeSequence=Life?.LifeSequence,playerHp=Life?.Hp,position=Position,reactionSequence=main.HasMeta("ordinary_reaction_sequence")?main.GetMeta("ordinary_reaction_sequence").AsInt64():0,retired=P(F(main,"ordinarySegmentReplay"),"Retired"),queuePoseRevision=P(F(main,"ordinarySegmentReplay"),"PoseRevision"),poseRevision=Poses.PoseRevision,rows});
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
  started=System.Environment.TickCount64;ProcessPriority=100;AddChild(new TwinWireObserver{ProcessPriority=-100,Observe=ObserveWire});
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
   Check(initial.Rows.Length==1,"fresh or exact-resume directory has expected original role count");
   Check(!wire.EnteredWorld&&Position is null,"no gameplay entry before real row selection");
   if(!resume)
   {
    await Button("OrdinaryLobbyShowCreate");await Wait(()=>Descendants(main!).OfType<LineEdit>().Any(x=>x.IsVisibleInTree()&&x.Editable),5,"original Creator editable name");
    var input=Descendants(main!).OfType<LineEdit>().Single(x=>x.IsVisibleInTree()&&x.Editable);
    await Click(input.GetGlobalRect().GetCenter(),"focus original Creator name field",()=>input.GetGlobalRect().GetCenter());
    Check(input.HasFocus(),"real pointer focuses original name input");
    Log("lobby-input-before-keyboard",new{input.Text});
    Input.ParseInputEvent(new InputEventKey{Keycode=Key.A,PhysicalKeycode=Key.A,CtrlPressed=true,Pressed=true});Input.FlushBufferedEvents();await Frame();Input.ParseInputEvent(new InputEventKey{Keycode=Key.A,PhysicalKeycode=Key.A,Pressed=false});
    Input.ParseInputEvent(new InputEventKey{Keycode=Key.Backspace,PhysicalKeycode=Key.Backspace,Pressed=true});Input.FlushBufferedEvents();await Frame();Input.ParseInputEvent(new InputEventKey{Keycode=Key.Backspace,PhysicalKeycode=Key.Backspace,Pressed=false});
    Check(input.Text.Length==0,"real CtrlA and Backspace remove original default name");
    foreach(char c in name){Input.ParseInputEvent(new InputEventKey{Unicode=c,Pressed=true});Input.FlushBufferedEvents();await Frame();Input.ParseInputEvent(new InputEventKey{Unicode=c,Pressed=false});}
    Log("lobby-input-after-keyboard",new{input.Text,expected=name});
    Check(input.Text==name,"real keyboard entered exact legal name without text assignment");
    await Button("SourceCareerChoice"+career);await Button("SourceCareerCreate");
    await Wait(()=>wire.State.LastCreated is{} made&&made.Name==name&&made.Career==career&&wire.State.PendingMutation is null,12,"exact server create outcome from real button");
    Log("lobby-created",new{episode,character=wire.State.LastCreated});
   }
   await Button("OrdinaryLobbyShowRoles");await Wait(()=>wire.State.Selector.Current is{} list&&list.Rows.Any(r=>r.Name==name&&r.Career==career)&&wire.State.PendingRead is null,8,"original selector actual named row");
   var shown=wire.State.Selector.Current!;int index=shown.Rows.ToList().FindIndex(r=>r.Name==name&&r.Career==career);var selected=shown.Rows[index];
   var selectedDirectory=F<NewCharacterDirectoryListing>(wire,"listing")!.Rows.Single(r=>r.SlotId==selected.OpaqueId);
   Check(shown.Rows.Length==1,"creation adds exactly one row; resume adds none");
   Check(selected.OpaqueId.Length>0&&shown.Rows.Count(r=>r.Name==name)==1,"exact opaque role only once in server listing");
   Check(resume,"name proof only reselects existing character; no new creation");
   await Button("SourceRoleRow"+index);await Button("SourceRoleEnter");
   await Wait(()=>wire.EnteredWorld&&F<bool>(main,"ready")&&Life?.Hp==100&&P(main,"PlayerHealthAllowsAction") is true&&Poses.HasPublished,30,"same-stream normal world Join admitted after actual selector Enter");
   Check(ReferenceEquals(transport,Need<GameConnection>("connection")),"lobby selection and gameplay Join use same real transport");
   Check(Position!.ClientMapId==3,"selected legitimate character resumes real fieldmap3");
   Check(Life!.Scope.CharacterId==selectedDirectory.CharacterId&&selectedDirectory.Career==career,"world owner exactly matches opaque directory row selected by actual UI");
   if(resume)Check(wire.State.LastCreated is null,"reconnect selected existing character without creating new one");
   Check(!Descendants(main!).OfType<Button>().Any(b=>b.IsVisibleInTree()&&(b.Name=="SourceCareerCreate"||b.Name=="SourceRoleEnter")),"world admission retires original lobby controls");
   Log("lobby-world-entered",new{episode,selected,selectedDirectory,characterId=Life!.Scope.CharacterId,Position,Life.Hp,Life.LifeSequence,manualCharacter=P(F(main,"manualLevel"),"AuthenticatedCharacterId")});
   await Wait(()=>P(main,"CurrentLobbyCharacterName")?.ToString()==name,3,"complete selected owner admits exact lobby display name");
   var heroName=Need<ActorView>("hero").GetChildren().OfType<Label3D>().Single(x=>x.Name=="NewWorldMotionHeroName");
   var hud=F(main,"sourceHud")!;var originalHud=F<SourcePrefabView>(hud,"source")!;var hudName=originalHud.Component<Label>("$playerName");
   Check(heroName.Text==name&&hudName.Text==name&&hudName.TooltipText==name,"original HUD and actual hero label both display exact selected durable name");
   Log("lobby-authenticated-name",new{admitted=P(main,"CurrentLobbyCharacterName"),display=P(main,"OrdinaryHeroDisplayName"),hero=heroName.Text,hud=hudName.Text,tooltip=hudName.TooltipText,selectedDirectory.CharacterId});
   Check(Position!.ClientMapId==3,"ordinary selected character is genuinely in field map3");
   var live=Need<NewConfiguredWorldPresentation>("presentation");
   target=live.GetChildren().OfType<ActorView>().Single(x=>x.EntityId==Target);
   await Wait(()=>Pose is not null&&Hp is not null,5,"live original source monster pose and health");
   Check(Hp!.Hp>0,"pilot eligible original monster alive");
   Log("pilot-live-source",new{Target,Pose,Hp,Position});
   await WalkToNpc(Target,Pose!.X,Pose.Z);await ApproachRadius(5.0);await ApproachRadius(1.35);
   Check(Life!.Hp==100&&Hp!.Hp==100&&requests.Count==0,"legitimate unhurt source target/player before four actual attacks");
   var animation=F<AnimationPlayer>(target,"_anim")??throw new Exception("actual source animation player absent");
   bool actualDeathFinished=false;
   animation.AnimationFinished+=(StringName clip)=>{if(clip.ToString()=="death")actualDeathFinished=true;Log("actual-source-animation-finished",new{clip=clip.ToString(),actor=target!.GetInstanceId(),animation=animation.GetInstanceId(),target.Visible,target.Dead,hp=Hp,Position});};
   observeDeath=true;instantTargetClick=true;long firstGeneration=Hp!.Generation;
   Log("death-baseline-before-four-real-attacks",new{utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),Position,Life,Hp,Pose,firstGeneration});
   for(int hit=1;hit<=4;hit++)
   {
    long expectedHp=100-25*hit;Log("death-baseline-real-click-boundary",new{hit,utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),Position,Life,Hp,Pose});
    await MonsterClick();await Wait(()=>Hp!.Generation==firstGeneration&&Hp.Hp==expectedHp,8,"real source hit "+hit+" committed exact25");if(hit<4)await Cancel();
    Check(requests.Count==hit,"one actual Main attack request per explicit monster click "+hit);
    Log("death-baseline-hit-committed",new{hit,Position,Life,Hp,Pose,actorDead=target!.Dead,actorVisible=target.Visible,clip=target.CurrentClip});
    if(hit<4){double cool=Age+.85;while(Age<cool){if(Age>85)throw new Exception("original85s budget");await Frame();}}
   }
   Check(Life!.Hp>0&&Hp!.Hp==0&&target!.Dead,"four original attacks truly killed source monster, player remains naturally alive");
   await Wait(()=>deathAt>=0,2,"actual HP0 observation");
   string deathMode=System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://death-input-mode.txt")).Trim();
   Log("death-mode",new{deathMode,snapshot=DeathSnapshot()});
   if(deathMode!="idle")
   {
    await Wait(()=>target!.Visible&&target.Dead&&target.CurrentClip=="death"&&animation.IsPlaying(),2,"actual source die already playing before interruption");
    await DeathInput(deathMode);
    Check(target!.Visible && target.Dead && animation.IsPlaying() && P(F(target,"_all31Death"),"Owner") is not null,"ordinary real input retains authoritative dead source playback owner");
   }
   Check(!DeadPickable(),"actual product picker cannot select authoritative HP0 target");
   Log("death-baseline-authoritative-zero",new{Position,Life,Hp,Pose,target.Visible,target.Dead,clip=target.CurrentClip,deathAt});
   await Wait(()=>actualDeathFinished,3,"genuine source death AnimationFinished despite ordinary input");
   await Wait(()=>!target!.Visible,2,"natural completion deferred hide");
   Check(Hp!.Hp==0&&target!.Dead&&!DeadPickable(),"naturally hidden corpse remains authoritative dead and unselectable");
   await Wait(()=>Hp!.Generation>firstGeneration&&Hp.Hp==100&&!target!.Dead,36,"original source natural30s respawn higher generation without clock or state injection");
   Check(requests.Count==4,"no extra attacks while dead or naturally respawned");
   Check(target!.Visible&&target.IsVisibleInTree(),"new authoritative generation naturally visible alive");
   Log("death-baseline-natural-respawn",new{utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),elapsedSinceObservedHp0=Age-deathAt,Position,Life,Hp,Pose,target.Visible,target.Dead,clip=target.CurrentClip});
   Finish(true,"");
  }catch(Exception e){Finish(false,e.ToString());}
 }

 async Task ApproachRadius(double radius)
 {
  var nav=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!;
  var camera=Need<Camera3D>("camera");var view=Need<NewConfiguredWorldPresentation>("presentation");
  var pose=Pose!;double start=Math.Atan2(Position!.Z-pose.Z,Position.X-pose.X);
  foreach(double offset in new[]{0d,.25,-.25,.5,-.5,1,-1,1.5,-1.5,Math.PI})
  {
   double angle=start+offset,x=pose.X+Math.Cos(angle)*radius,z=pose.Z+Math.Sin(angle)*radius;
   var pt=camera.UnprojectPosition(new Vector3((float)x,0,-(float)z));
   if(!nav.Contains((float)x,(float)z)||!nav.ContainsSegment(new Jianxia2.Shared.Vec3((float)x,0,(float)z),new Jianxia2.Shared.Vec3((float)pose.X,0,(float)pose.Z))||nav.FindPath(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)x,0,(float)z)) is null||!GetViewport().GetVisibleRect().HasPoint(pt)||pt.Y<140||pt.Y>760||view.TryPickPortal(camera,pt,out _)||view.TryPickNpc(camera,pt,out _)||view.TryPickAll31Monster(camera,pt,out _))continue;
   Input.ParseInputEvent(new InputEventMouseMotion{Position=GetViewport().GetFinalTransform()*pt,GlobalPosition=GetViewport().GetScreenTransform()*pt});Input.FlushBufferedEvents();await Frame();
   if(GetViewport().GuiGetHoveredControl() is{} hovered&&hovered.MouseFilter!=Control.MouseFilterEnum.Ignore)continue;
   Log("passive-real-ground-candidate",new{radius,x,z,screen=pt.ToString(),pose});await Ground(x,z,"passive ground-only radius "+radius);
   Check(Math.Abs(Distance(Position!.X,Position.Z,Pose!.X,Pose.Z)-radius)<.15,"actual authoritative passive range "+radius);return;
  }
  throw new Exception("no unobscured native ground candidate at passive radius "+radius);
 }
 async Task PassiveWindow(string label,double seconds)
 {
  double until=Age+seconds;long hp=Life!.Hp;Log("passive-window-start",new{label,utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),Position,Life,Pose,Hp});
  double next=Age;
  while(Age<until){if(Age>85)throw new Exception("original85s budget");if(Age>=next){next=Age+.25;Log("passive-sample",new{label,Position,Life,Pose,Hp,requests=requests.Count,actualDistance=Distance(Position!.X,Position.Z,Pose!.X,Pose.Z),nativeSegmentClear=F<Jianxia2.Shared.NavigationMesh>(Need<MapLoader>("map"),"_navigation")!.ContainsSegment(new Jianxia2.Shared.Vec3((float)Position.X,0,(float)Position.Z),new Jianxia2.Shared.Vec3((float)Pose.X,0,(float)Pose.Z)),clip=target!.CurrentClip,actorYaw=target.Rotation.Y,facingYaw=F<Node3D>(target,"_facing")?.Rotation.Y,desiredHeading=F(target,"_desiredHeading"),sourceHeading=target.SourceHeadingDegrees,metadata=target.GetMetaList().Where(k=>k.ToString().Contains("ordinary_")).Select(k=>new{key=k.ToString(),value=target.GetMeta(k).ToString()}).ToArray()});}await Frame();}
  Check(requests.Count==0,"no actual Main Attack during "+label);Log("passive-window-end",new{label,utc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),hpBefore=hp,hpAfter=Life!.Hp,Position,Pose});
 }


 object DeathSnapshot(){var a=F<AnimationPlayer>(target,"_anim");return new{at=Age,hp=Hp,Position,Life,visible=target!.Visible,dead=target.Dead,clip=target.CurrentClip,owner=P(F(target,"_all31Death"),"Owner")?.ToString(),playing=a?.IsPlaying(),animation=a?.CurrentAnimation.ToString(),position=a is not null && !string.IsNullOrEmpty(a.CurrentAnimation.ToString()) ? (double?)a.CurrentAnimationPosition : null,naturalFinished=target.HasMeta("all31_motion_natural_finished")?target.GetMeta("all31_motion_natural_finished").AsBool():false,cancelled=target.HasMeta("new_world_motion_cancelled")?target.GetMeta("new_world_motion_cancelled").AsBool():false};}
 async Task DeathInput(string mode)
 {
  Check(P(main,"BasicAttackModalOpen") is false,"no modal may consume genuine death interruption input");
  if(mode=="escape")
  {
   Log("death-input-before-press",new{mode,snapshot=DeathSnapshot()});Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=true});Input.FlushBufferedEvents();Log("death-input-after-press",new{mode,snapshot=DeathSnapshot()});await Frame();Input.ParseInputEvent(new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=false});
  }
  else
  {
   var goal=ClearGoal(2);var camera=Need<Camera3D>("camera");var pt=camera.UnprojectPosition(new Vector3((float)goal.x,0,-(float)goal.z));var screen=GetViewport().GetFinalTransform()*pt;var global=GetViewport().GetScreenTransform()*pt;
   Input.ParseInputEvent(new InputEventMouseMotion{Position=screen,GlobalPosition=global});Input.FlushBufferedEvents();await Frame();
   Log("death-input-before-press",new{mode,goalX=goal.x,goalZ=goal.z,screenX=pt.X,screenY=pt.Y,snapshot=DeathSnapshot()});Input.ParseInputEvent(new InputEventMouseButton{Position=screen,GlobalPosition=global,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true});Input.FlushBufferedEvents();Log("death-input-after-press",new{mode,goalX=goal.x,goalZ=goal.z,screenX=pt.X,screenY=pt.Y,snapshot=DeathSnapshot()});await Frame();Input.ParseInputEvent(new InputEventMouseButton{Position=screen,GlobalPosition=global,ButtonIndex=MouseButton.Left,Pressed=false});
  }
 }
 bool DeadPickable()
 {
  var view=Need<NewConfiguredWorldPresentation>("presentation");var camera=Need<Camera3D>("camera");
  return new[]{lastMonsterPointer,camera.UnprojectPosition(target!.GlobalPosition)}.Any(pt=>view.TryPickAll31Monster(camera,pt,out uint id)&&id==Target);
 }
 void ObserveDeath()
 {
  if(!observeDeath||target is null||!GodotObject.IsInstanceValid(target)||Hp is not{} hp)return;
  if(hp.Hp==0&&deathAt<0){deathAt=Age;deadGeneration=hp.Generation;Log("death-first-authoritative-zero-frame",new{hp,target.Visible,target.Dead,clip=target.CurrentClip,Position,Life});}
  if(deathAt<0)return;
  if(Age-deathAt>4&&Age-lastDeathSample<.25&&hp.Generation==deadGeneration)return;lastDeathSample=Age;
  var anim=F<AnimationPlayer>(target,"_anim");bool pickable=DeadPickable();
  var row=new{at=Age,sinceHp0=Age-deathAt,frame=Engine.GetProcessFrames(),hp,Position,playerHp=Life?.Hp,actor=target.GetInstanceId(),target.Visible,visibleInTree=target.IsVisibleInTree(),target.Dead,clip=target.CurrentClip,owner=P(F(target,"_all31Death"),"Owner")?.ToString(),diagnostic=P(target,"All31SourceMotionDiagnostic")?.ToString(),all31Diagnostic=P(F(main,"all31Motion"),"Diagnostic")?.ToString(),anim=anim?.GetInstanceId(),animation=anim?.CurrentAnimation.ToString(),animationPosition=anim is not null && !string.IsNullOrEmpty(anim.CurrentAnimation.ToString()) ? (double?)anim.CurrentAnimationPosition : null,animationLength=anim is not null && !string.IsNullOrEmpty(anim.CurrentAnimation.ToString()) ? (double?)anim.CurrentAnimationLength : null,animationPlaying=anim?.IsPlaying(),pickable,requests=requests.Count,metadata=target.GetMetaList().Where(k=>k.ToString().Contains("death")||k.ToString().Contains("all31_motion")||k.ToString().StartsWith("new_world_motion")||k.ToString().StartsWith("ordinary_")).Select(k=>new{key=k.ToString(),value=target.GetMeta(k).ToString()}).ToArray()};
  deathFrames.Add(row);if(deathFrames.Count>2000)throw new Exception("bounded death observer");if(hp.Hp==0&&pickable)throw new Exception("authoritative dead target remains selectable");
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../death-render-frames.json"),JsonSerializer.Serialize(deathFrames,new JsonSerializerOptions{WriteIndented=true}));
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../twin-wire-observations.json"),JsonSerializer.Serialize(wireObservations,new JsonSerializerOptions{WriteIndented=true}));
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../twin-render-frames.json"),JsonSerializer.Serialize(twinFrames,new JsonSerializerOptions{WriteIndented=true}));
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../monster-render-frames.json"),JsonSerializer.Serialize(monsterFrames,new JsonSerializerOptions{WriteIndented=true}));
  var report=new{passed=ok,error,seconds=Age,classification="actual-production-Entry-source1183-death-retention-real-input-natural-respawn",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}

public partial class TwinWireObserver:Node{public Action? Observe;public override void _Process(double delta)=>Observe?.Invoke();}
