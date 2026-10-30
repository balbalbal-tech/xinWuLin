using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking;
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
 const uint Target=100013423;
 const BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 NewConfiguredWorldMain? main;ActorView? target;bool done;long started;
 readonly List<object> events=[];readonly List<string> checks=[];
 readonly Dictionary<long,NewConfiguredAll31Attack> requests=[];
 readonly HashSet<long> observedNpcReplies=[];bool resourceFailureObserved;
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
  if(F<Label>(main,"status")?.Text.Contains("NPC界面资源未就绪")==true)resourceFailureObserved=true;
  if(F<GameConnection>(main,"connection") is{} tcp)
   foreach(var packet in tcp.Incoming.ToArray().Where(q=>q.Opcode==NewConfiguredNpcReadProtocol.Result))
   {var reply=JsonSerializer.Deserialize<NewConfiguredNpcReadResult>(packet.Payload,NewConfiguredWorldContract.Json)!;
    if(reply.EntityId==Target&&observedNpcReplies.Add(reply.RequestId))Log("readonly-observed-real-npc-reply",new{reply.RequestId,reply.EntityId,reply.Kind,reply.ChoiceKey,reply.ExecutionEnabled,reply.ExecutionStatus});}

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
   if(s.Y<125||s.Y>760||s.X<350||s.X>1100||!GetViewport().GetVisibleRect().HasPoint(s))continue;
   attempts++;
   if(!view.TryPickPortal(camera,s,out _)&&view.TryPickNpc(camera,s,out uint id)&&id==Target){selected=s;break;}
   await Frame(); // Allow actual Main/life processing between any rejected candidates.
  }
  Log("bounded-source-pick",new{label,attempts,seconds=Age-began});
  Check(selected is not null,"actual original target is pickable inside clear viewport");await Click(selected!.Value,label);
 }
 static IEnumerable<Node> Descendants(Node node){foreach(var child in node.GetChildren()){yield return child;foreach(var nested in Descendants(child))yield return nested;}}
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;ProcessPriority=-100;
  try
  {
   // The referenced actual type is loaded before resolving its original scene script.
   Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(typeof(BusinessMain).Assembly);
   using var packed=GD.Load<PackedScene>("res://Business/Business.tscn")??throw new Exception("original Business scene missing");
   var business=packed.Instantiate<BusinessMain>();AddChild(business);
   main=business.GetChildren().OfType<NewConfiguredWorldMain>().Single();
   await Wait(()=>F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished&&P(main,"PlayerHealthAllowsAction") is true,25,"real join+rosterACK+completehealth+life+pose");
   Check(Position!.ClientMapId==1&&Life?.Hp==100&&Poses.PoseRevision==1,"actual fresh map1/life100/source pose1 admitted");
   target=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().Single(a=>a.EntityId==Target);
   Log("actual-npc-model",new{Target,target.ModelPath,target.SourceMeshCount});
   Check(Need<ActorView>("hero").ModelPath=="res://assets/characters/player_unity_1011.gltf","actual Main selects original male1011");
   Log("mount",new{map=Need<MapLoader>("map").MapId,entities=Need<NewConfiguredWorldPresentation>("presentation").EntityCount,fallbacks=Need<NewConfiguredWorldPresentation>("presentation").FallbackCount,epoch=Position.MapEpoch,instance=Combat.InstanceId});
   var originalWorld=Need<Node3D>("world");var presentation=Need<NewConfiguredWorldPresentation>("presentation");int entityCount=presentation.EntityCount;
   double sx=37.312801361083984,sz=-26.285900115966797,ex=Position!.X,ez=Position.Z,distance=Distance(ex,ez,sx,sz),ux=(ex-sx)/distance,uz=(ez-sz)/distance;
   double vx=sx+ux*2.6,vz=sz+uz*2.6;
   for(int leg=1;Distance(Position!.X,Position.Z,vx,vz)>.08;leg++)
   {double left=Distance(Position.X,Position.Z,vx,vz),step=Math.Min(1.8,left);await Ground(Position.X+(vx-Position.X)/left*step,Position.Z+(vz-Position.Z)/left*step,"npc-view-ground-"+leg);}
   Check(Distance(Position!.X,Position.Z,sx,sz)>2,"actual NPC click starts outside server contact radius");
   var npc=Need<NewConfiguredNpcReadClientState>("npcClient");var view=Need<NewConfiguredNpcReadView>("npcView");
   string art=ProjectSettings.GlobalizePath("res://assets/ui/source/NPCduihua_bg02_f7a14d2dce.png"),held=art+".qa-private-held";
   byte[] originalArt=System.IO.File.ReadAllBytes(art);Check(!System.IO.File.Exists(held),"private QA backup absent before injection");
   System.IO.File.Move(art,held);
   try
   {
    await TargetClick("actual-npc-missing-private-art");
    await Wait(()=>observedNpcReplies.Count>0&&!view.IsOpen&&npc.Pending is null&&npc.Menu is null,10,"real valid NPC Open contained local missing PNG failure");
    Check(ReferenceEquals(F(main,"world"),originalWorld)&&originalWorld.IsVisibleInTree()&&presentation.EntityCount==entityCount&&F<bool>(main,"ready"),"missing local PNG does not clear live world");
    Check(npc.Menu is null&&!Descendants(view).OfType<SourcePrefabView>().Any(),"failed local NPC panel and menu capability retired");
    Log("controlled-local-npc-fault",new{resource="NPCduihua_bg02_f7a14d2dce.png",status=F<Label>(main,"status")!.Text,worldPresent=originalWorld.IsVisibleInTree(),entities=presentation.EntityCount,playerHp=Life!.Hp});
    Log("fault-notice-observation",new{resourceFailureObserved,currentStatus=F<Label>(main,"status")!.Text});
    Check(resourceFailureObserved,"local resource failure notice was observable in an actual Main frame");
    await Ground(Position!.X+ux*1.8,Position.Z+uz*1.8,"after-resource-fault-ground");
    Check(!view.IsOpen&&F(main,"commandRevision") is null,"real movement resumes even before resource is restored");
   }
   finally{if(System.IO.File.Exists(held))System.IO.File.Move(held,art);}
   Check(System.IO.File.ReadAllBytes(art).SequenceEqual(originalArt),"private original PNG restored byte-for-byte in finally");
   long beforeNpcMove=Position!.Revision;
   await TargetClick("actual-npc-after-local-resource-restored");
   await Wait(()=>view.IsOpen&&npc.Menu?.EntityId==Target&&npc.Menu.Kind=="Menu",10,"actual NPC approach and server source menu");
   Check(Position!.Revision>beforeNpcMove&&Distance(Position.X,Position.Z,sx,sz)<=2.001,"actual NPC click issued approach and reached admitted contact");
   Check(npc.Menu!.NpcName=="唐门首座唐天啸"&&!npc.Menu.ExecutionEnabled&&npc.Menu.ExecutionStatus=="unsupported-read-only","real selected NPC source menu remains explicitly read only");
   Check(ReferenceEquals(F(main,"world"),originalWorld)&&originalWorld.IsVisibleInTree()&&presentation.EntityCount==entityCount,"opening NPC keeps current world and full entity presentation");
   var body=Descendants(view).OfType<RichTextLabel>().Single(n=>n.Name=="NewNpcReadBody");Check(body.IsVisibleInTree()&&body.Text.Contains("唐门首座唐天啸"),"actual retained NPC body contains source identity");
   var choice=Descendants(view).OfType<Button>().First(b=>b.IsVisibleInTree()&&!b.Disabled&&b.HasMeta("new_readonly_key")&&b.GetMeta("new_readonly_key").AsString()=="quest:1217:publisher");
   string chosen=choice.GetMeta("new_readonly_key").AsString();await Click(choice.GetGlobalRect().GetCenter(),"real-readonly-npc-choice");
   await Wait(()=>npc.Menu?.Kind=="SourcePreview"&&npc.Menu.ChoiceKey==chosen&&view.IsOpen,5,"actual read RPC returns selected source preview");
   Check(!npc.Menu!.ExecutionEnabled&&requests.Count==0,"reading quest1217 does not execute task or attack");
   Log("actual-npc-source-preview",new{npc.Menu.EntityId,npc.Menu.NpcName,npc.Menu.Kind,npc.Menu.ChoiceKey,npc.Menu.Page,npc.Menu.Pages,npc.Menu.ExecutionEnabled,lines=npc.Menu.Lines});
   Input.ParseInputEvent(new InputEventKey{Pressed=true,Keycode=Key.Escape,PhysicalKeycode=Key.Escape});Input.FlushBufferedEvents();await Frame();Input.ParseInputEvent(new InputEventKey{Pressed=false,Keycode=Key.Escape,PhysicalKeycode=Key.Escape});Input.FlushBufferedEvents();
   await Wait(()=>!view.IsOpen&&npc.Menu is null,2,"real Escape dismisses source NPC interaction");
   Check(ReferenceEquals(F(main,"world"),originalWorld)&&originalWorld.IsVisibleInTree()&&presentation.EntityCount==entityCount&&F<bool>(main,"ready"),"NPC close leaves live world and admitted connection intact");
   await Ground(Position!.X+ux*1.8,Position.Z+uz*1.8,"after-npc-close-ground");
   Check(!view.IsOpen&&F(main,"commandRevision") is null&&requests.Count==0&&Life!.Hp==100,"NPC close restores real movement with no damage or attack");
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  var report=new{passed=ok,error,seconds=Age,classification="actual-Business-scene-Main-real-Host-real-input-original-map1-assets-headless-no-BAT-Windows-all31-visual-claim",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
