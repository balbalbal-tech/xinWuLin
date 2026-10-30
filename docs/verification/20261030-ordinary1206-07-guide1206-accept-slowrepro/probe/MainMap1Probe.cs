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
 uint Target=100013421;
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
 long MotionCommand()=>(F(F(F(main,"hero"),"_authoritativeMotion"),"last") as NewConfiguredMotionLifecycle)?.CommandSequence??0;
 async Task TaskPointer(string name,string label)
 {
  await Wait(()=>F(main,"commandRevision") is null&&F(main,"queuedMove") is null,3,"no previous world command before "+label);
  var before=Position;long command=MotionCommand();await Button(name);await Frame();await Frame();
  Check(Position==before&&MotionCommand()==command&&F(main,"commandRevision") is null&&F(main,"queuedMove") is null,"original task pointer never leaks world Move: "+label);
  Log("guide1206-pointer-no-move",new{label,command,Position});
 }
 async Task OpenQuest(string role)
 {
  await TargetClick("actual NPC1206 "+role);
  var npc=Need<NewConfiguredNpcReadClientState>("npcClient");var view=Need<NewConfiguredNpcReadView>("npcView");
  await Wait(()=>view.IsOpen&&npc.Menu?.EntityId==Target&&npc.Menu.Kind=="Menu",8,"real NPC1206 menu "+role);
  var key="quest:1206:"+role;var b=Descendants(view).OfType<Button>().Single(b=>b.IsVisibleInTree()&&!b.Disabled&&b.HasMeta("new_readonly_key")&&b.GetMeta("new_readonly_key").AsString()==key);
  await UiClick(b,"real NPC1206 task choice "+role);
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
   await Wait(()=>F<NewNamedLobbyWireClient>(main,"lobbyWire")?.IsAuthenticated==true,20,"actual same-new-version directory authentication");
   var wire=F<NewNamedLobbyWireClient>(main,"lobbyWire")!;var transport=Need<GameConnection>("connection");
   await Button("OrdinaryLobbyShowRoles");
   await Wait(()=>wire.State.Selector.Current is{} list&&list.Rows.Length==1&&wire.State.PendingRead is null,8,"single actual UI-created Career2 directory row");
   var shown=wire.State.Selector.Current!;var selected=shown.Rows.Single();
   Check(selected.Name=="QingHeEr"&&selected.Career==2,"same fresh real creator name and Career2 retained");
   var selectedDirectory=F<NewCharacterDirectoryListing>(wire,"listing")!.Rows.Single(r=>r.SlotId==selected.OpaqueId);
   await Button("SourceRoleRow0");await Button("SourceRoleEnter");
   await Wait(()=>wire.EnteredWorld&&F<bool>(main,"ready")&&Combat.Ready&&Poses.HasPublished&&P(main,"PlayerHealthAllowsAction") is true,30,"actual normal directory Select Join and full world admission");
   Check(ReferenceEquals(transport,Need<GameConnection>("connection"))&&Life!.Scope.CharacterId==selectedDirectory.CharacterId,"same selected identity and same-stream gameplay Join");
   Check(wire.State.LastCreated is null,"resumed next bounded episode without synthetic creation or save edits");
   Log("fresh-chain-selected",new{selected,selectedDirectory,Position,Life.Hp,Life.LifeSequence});

   Check(Position!.ClientMapId==1&&Life?.Hp>0&&Poses.HasPublished,"same-version map1 saved life and actual published pose admitted");
   target=Need<NewConfiguredWorldPresentation>("presentation").GetChildren().OfType<ActorView>().Single(a=>a.EntityId==Target);
   Log("actual-npc-model",new{Target,target.ModelPath,target.SourceMeshCount});
   Check(Need<ActorView>("hero").ModelPath=="res://assets/characters/player_unity_1011.gltf","actual Main selects original male1011");
   Log("mount",new{map=Need<MapLoader>("map").MapId,entities=Need<NewConfiguredWorldPresentation>("presentation").EntityCount,fallbacks=Need<NewConfiguredWorldPresentation>("presentation").FallbackCount,epoch=Position.MapEpoch,instance=Combat.InstanceId});
   var originalWorld=Need<Node3D>("world");var presentation=Need<NewConfiguredWorldPresentation>("presentation");int entityCount=presentation.EntityCount;
   Check(F<bool>(main,"defaultGenericNegotiated"),"normal source binding mutually negotiated without old generic mode");
   var composite=F(main,"defaultComposite")??throw new Exception("full composite missing");
   Log("normal-full-composite",new{identity=P(P(composite,"Composite"),"Identity"),talkIdentity=P(P(composite,"Talk"),"Identity"),killIdentity=P(P(composite,"Kill"),"Identity")});
   var binding=Need<NewGuide1206BindingInput>("defaultGuide1206Binding");var definition=binding.GuideDefinitions.Single();
   Check(definition.QuestId==1206&&definition.Publisher.SpawnId==13421&&definition.BeforePages.Length==7,"actual compiled1206 binding supplies original seven pages and publisher");
   await WalkToNpc(definition.Publisher.EntityId,definition.Publisher.X,definition.Publisher.Z);await OpenQuest("publisher");
   var view=F(main,"defaultGuide1206View")??throw new Exception("guide1206 view absent");var coordinator=F(view,"coordinator")??throw new Exception("guide coordinator absent");var state=F(coordinator,"state")??throw new Exception("guide state absent");
   NewGuide1206Snapshot? Snapshot()=>P(state,"Snapshot") as NewGuide1206Snapshot;
   NewGuide1206Page? Page()=>P(state,"Page") as NewGuide1206Page;
   await Wait(()=>Snapshot()?.Phase=="NotAccepted"&&P(state,"Pending") is null,5,"real Guide1206 readonly Inspect before Accept");
   Check(Snapshot() is{RootExperience:270,GenericExperience:270},"actual1204 and1205 prerequisites retained XP270");
   Check(Descendants(main!).OfType<SourcePrefabView>().Any(v=>v.IsVisibleInTree()&&v.SourcePath=="Assets/Resources/TaskForm.prefab"),"1206 retains original TaskForm");
   // One bounded real cancel edge: a displayed first page is not an accepted quest.
   await TaskPointer("NewSourceTaskAction","initial Accept starts source delivery");
   await Wait(()=>Page()?.Index==0&&P(state,"Pending") is null,5,"first real source page arrived");
   Check(Snapshot()?.Phase=="NotAccepted","page0 is still NotAccepted before any explicit ACK");
   await TaskPointer("NewGuide1206DialogueClose","close original first page without ACK");
   await Wait(()=>P(view,"IsOpen") is false,3,"first-page close retires original dialogue");
   Check(P(view,"OutcomeUnknown") is false,"closing displayed first page leaves no unresolved ACK");
   await OpenQuest("publisher");await Wait(()=>Snapshot()?.Phase=="NotAccepted"&&P(state,"Pending") is null,5,"real re-Inspect proves early close did not Accept");
   Check(Snapshot() is{RootExperience:270,GenericExperience:270},"early source page close gives no XP");
   await TaskPointer("NewSourceTaskAction","explicit second Accept starts fresh seven page delivery");
   for(int index=0;index<definition.BeforePages.Length;index++)
   {
    int current=index;await Wait(()=>Page()?.Index==current&&P(state,"Pending") is null,5,"actual original source page "+current);
    var page=Page()!;var source=definition.BeforePages[index];
    Check(page.QuestId==1206&&page.Count==7&&page.GroupId==source.GroupId&&page.DialogueId==source.DialogueId&&page.Text==source.Text&&page.TextSha256==source.TextSha256,"typed real page equals exact source identity/text "+index);
    Check(Snapshot() is{Phase:"NotAccepted",RootExperience:270,GenericExperience:270},"before final ACK no local Accept or reward "+index);
    var body=Descendants(main!).OfType<RichTextLabel>().Single(n=>n.Name=="NewGuide1206DialogueText"&&n.IsVisibleInTree());
    Check(body.GetMeta("unity_source_text").AsString().EndsWith(source.Text,StringComparison.Ordinal)&&body.GetParsedText().Contains(SourcePrefabView.PlainSourceText(source.Text,"NpcName","PlayerName")),"original DialogueForm displays exact admitted source page "+index);
    Log("guide1206-source-page",new{page.QuestId,page.Index,page.Count,page.GroupId,page.DialogueId,page.TextSha256,Snapshot=Snapshot()}); // no token, nonce or delivery capability
    long before=(P(state,"Last") as NewGuide1206Request)?.RequestId??-1;await Frame();await Frame();
    Check(Page()?.Index==index&&P(state,"Pending") is null&&(P(state,"Last") as NewGuide1206Request)?.RequestId==before,"rendering never sends automatic ACK "+index);
    if(index is 0 or 6)
    {
     double startRead=Age;long readRequest=(P(state,"Last") as NewGuide1206Request)?.RequestId??-1;
     while(Age-startRead<12)
     {
      if(Age>80)throw new Exception("bounded slow-reader observation exceeded unchanged episode budget");
      await Frame();
      if(Page()?.Index!=index||Page()?.TextSha256!=source.TextSha256||P(state,"Pending") is not null||(P(state,"Last") as NewGuide1206Request)?.RequestId!=readRequest||P(view,"OutcomeUnknown") is true)
       throw new Exception("visible source page expired, changed, auto-ACKed or became unknown during ordinary12s reading");
     }
     Check(Age-startRead>10&&Snapshot() is{Phase:"NotAccepted",RootExperience:270,GenericExperience:270},"real original visible page survives ordinary reading beyond10s without ACK/Accept/reward "+index);
     Log("guide1206-real-slow-reader",new{seconds=Age-startRead,page=index,requestId=readRequest,source.TextSha256,Snapshot=Snapshot()});
    }
    await TaskPointer("NewGuide1206DialogueAcknowledge","explicit source page ACK "+index);
   }
   await Wait(()=>Snapshot()?.Phase=="Active"&&P(state,"Pending") is null,5,"only seventh source ACK persists actual1206 Active");
   Check(Snapshot() is{RootExperience:270,GenericExperience:270,Progress:0},"actual1206 Accept is zeroXP and has no invented Visit");
   Check(P(coordinator,"Dialogue") is null&&P(view,"OutcomeUnknown") is false,"seventh ACK settled and original task summary replaces dialogue");
   Log("guide1206-active",Snapshot()!);
   await TaskPointer("NewSourceTaskAction","explicit readonly re-Inspect after accepted1206");
   await Wait(()=>Snapshot()?.Phase=="Active"&&P(state,"Pending") is null,5,"manual original reread retains real Active");
   Check(P(P(F(main,"taskTrackerAdapter"),"Current"),"QuestId") is uint tracked&&tracked==1206,"only confirmed source Inspect admits real1206 tracker row");
   await TaskPointer("NewSourceTaskClose","close Active1206 original TaskForm");await Wait(()=>P(view,"IsOpen") is false,3,"Active1206 closes to original world");
   Check(ReferenceEquals(F(main,"world"),originalWorld)&&presentation.EntityCount==entityCount&&requests.Count==0,"actual1206 delivery preserves original world and issues no attack");
   Finish(true,"");
  }
  catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool ok,string error)
 {
  if(done)return;done=true;
  var report=new{passed=ok,error,seconds=Age,classification="actual-Main-paired-Guide1206-slow-reader-seven-source-pages-accept-headless",checks,requests=requests.Values,events};
  System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://../main-result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
  GD.Print("MAIN_RESULT "+(ok?"PASS":"FAIL")+" "+error);GetTree().Quit(ok?0:1);
 }
}
