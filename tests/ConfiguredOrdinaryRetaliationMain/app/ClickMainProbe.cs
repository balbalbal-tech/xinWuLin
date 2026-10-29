using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
public partial class ClickMainProbe:Node
{
 private const uint Target=100013186;
 private readonly List<string> checks=[];
 private readonly List<object> observations=[];
 private NewConfiguredWorldMain main=null!;
 private SubViewport viewport=null!;
 private long started;
 private readonly List<int> hudHealth=[];
 private string lastLife="";
 private T Property<T>(string name)=>(T)(typeof(NewConfiguredWorldMain).GetProperty(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(main)!);
 private NewOrdinaryPlayerLifeState? Life=>main is null?null:Property<NewOrdinaryPlayerLifeState?>("CurrentOrdinaryPlayerLifeDisplay");
 private static object SafeState(NewOrdinaryPlayerLifeState h)=>new{h.Scope,h.WorldRevision,h.StoreRevision,h.AggregateSha256,h.LifeSequence,h.HealthRevision,h.Hp,h.MaxHp,h.Phase,deathNonceLength=h.DeathNonce.Length};
 private void ObserveLife()
 {
  if(Life is not{} state)return;
  var key=$"{state.Scope.ConnectionGeneration}:{state.Scope.MapEpoch}:{state.LifeSequence}:{state.HealthRevision}:{state.Hp}";
  var hud=Read<NewConfiguredSourceHudView>("sourceHud");var source=hud.GetChildren().OfType<SourcePrefabView>().Single();
  var label=source.Component<Label>("$hpLbl")!;var gauge=source.At<SourcePrefabImage>("$myHpSlider/fg")!;
  if(lastLife!=key){lastLife=key;Record(new{stage="admitted-player-life",state=SafeState(state),hudText=label.Text,hudFill=gauge.Fill});}
  if(hud.IsVisibleInTree()&&label.Text==$"{state.Hp}/{state.MaxHp}"&&gauge.Visible&&Math.Abs(gauge.Fill-(float)state.Hp/state.MaxHp)<.00001f&&(hudHealth.Count==0||hudHealth[^1]!=state.Hp))
  {hudHealth.Add(state.Hp);Record(new{stage="actual-hud-health",state.Hp,state.MaxHp,state.HealthRevision,state.LifeSequence,text=label.Text,fill=gauge.Fill});}
 }
 private async Task ClickButton(Button button,Action? afterRelease=null)
 {
  if(!button.IsVisibleInTree()||button.Disabled)throw new InvalidDataException("actual_button_not_available");
  var point=(button.GetGlobalTransform()*new Rect2(Vector2.Zero,button.Size)).GetCenter();if(!viewport.GetVisibleRect().HasPoint(point))throw new InvalidDataException("button_outside_viewport");
  viewport.PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);await Frames();
  viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames(1);
  viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);afterRelease?.Invoke();await Frames(1);
 }
 private string output="",wirePath="";
 private void Record(object value){observations.Add(value);System.IO.File.AppendAllText(System.IO.Path.Combine(output,"observations.jsonl"),JsonSerializer.Serialize(value)+"\n");}
 private (long LastSequence,ObservedGroundMove? Move) Wire(long after,long epoch,long revision)=>GroundMoveWireObservation.ReadComplete(GroundMoveWireObservation.ReadSharedFile(wirePath),after,epoch,revision);
 private T Read<T>(string name)=>(T)(typeof(NewConfiguredWorldMain).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(main)??throw new InvalidDataException("unavailable_field:"+name));
 private bool IsNull(string name)=>typeof(NewConfiguredWorldMain).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(main) is null;
 private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int count=3){for(int i=0;i<count;i++){if(System.Environment.TickCount64-started>90000)throw new TimeoutException("Main90s");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);ObserveLife();}}
 private async Task Until(Func<bool> condition){while(!condition())await Frames(1);}
 private async Task Click(Vector2 point,Func<Vector2>? reproject=null)
 {
  viewport.PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);await Frames();
  if(reproject is not null){point=reproject();viewport.PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);}
  viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames(1);
  viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames(1);
 }
 private static IEnumerable<Node> Descendants(Node root){foreach(var child in root.GetChildren()){yield return child;foreach(var nested in Descendants(child))yield return nested;}}
 private static object V3(Vector3 v)=>new{x=v.X,y=v.Y,z=v.Z};
 private bool PickVisibleTarget(Camera3D camera,NewConfiguredWorldPresentation presentation,ActorView actor,Label3D label,out Vector2 chosen)
 {
  var points=new List<(Vector2 Point,string Source)>();var projectedBounds=new List<object>();var anchor=camera.UnprojectPosition(label.GlobalPosition);
  if(label.IsVisibleInTree())foreach(float x in new[]{-60f,0f,60f})foreach(float y in new[]{-12f,0f,12f})points.Add((anchor+new Vector2(x,y),"source_label_rectangle"));
  foreach(var mesh in Descendants(actor).OfType<MeshInstance3D>().Where(x=>x.IsVisibleInTree()&&x.Mesh is not null).Take(16))
  {
   var box=mesh.GetAabb();var projected=new List<Vector2>();
   for(int i=0;i<8;i++){var world=mesh.GlobalTransform*(box.Position+box.Size*new Vector3((i&1)==0?0:1,(i&2)==0?0:1,(i&4)==0?0:1));if(!camera.IsPositionBehind(world))projected.Add(camera.UnprojectPosition(world));}
   if(projected.Count!=8||projected.Any(x=>!x.IsFinite()))continue;
   float left=projected.Min(x=>x.X),top=projected.Min(x=>x.Y),right=projected.Max(x=>x.X),bottom=projected.Max(x=>x.Y);projectedBounds.Add(new{mesh=mesh.Name.ToString(),left,top,right,bottom});
   foreach(float x in new[]{.2f,.5f,.8f})foreach(float y in new[]{.2f,.5f,.8f})points.Add((new Vector2(Mathf.Lerp(left,right,x),Mathf.Lerp(top,bottom,y)),"visible_source_mesh_bounds"));
  }
  var attempts=new List<object>();chosen=default;bool found=false;var visible=viewport.GetVisibleRect().Grow(-8);
  foreach(var candidate in points)
  {
   bool inViewport=visible.HasPoint(candidate.Point);uint id=0,npcId=0;string portalKey="";bool portalHit=inViewport&&presentation.TryPickPortal(camera,candidate.Point,out portalKey);bool npcHit=inViewport&&presentation.TryPickNpc(camera,candidate.Point,out npcId);bool hit=inViewport&&presentation.TryPickAll31Monster(camera,candidate.Point,out id);attempts.Add(new{source=candidate.Source,x=candidate.Point.X,y=candidate.Point.Y,inViewport,hit,pickedId=id,portalHit,portalKey,npcHit,npcId});
   if(!portalHit&&!npcHit&&hit&&id==Target){chosen=candidate.Point;found=true;break;}
  }
  Record(new{stage="target-picker",found,actor=V3(actor.GlobalPosition),actor.ModelPath,label=V3(label.GlobalPosition),labelScreen=new{x=anchor.X,y=anchor.Y},camera=V3(camera.GlobalPosition),cameraSize=camera.Size,viewport=new{x=viewport.Size.X,y=viewport.Size.Y},projectedBounds,attempts});return found;
 }
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;output=OS.GetEnvironment("CLICK_MAIN_OUTPUT");
  try
  {
   if(string.IsNullOrEmpty(output))throw new InvalidDataException("output_required");wirePath=OS.GetEnvironment("CLICK_MAIN_WIRE");if(string.IsNullOrEmpty(wirePath)||!System.IO.File.Exists(wirePath))throw new InvalidDataException("actual_wire_observation_required");
   viewport=new SubViewport{Name="ActualMainViewport",Size=new Vector2I(1440,900),OwnWorld3D=true,GuiDisableInput=false,HandleInputLocally=true};AddChild(viewport);
   var business=new BusinessMain();viewport.AddChild(business);
   main=business.GetChildren().OfType<NewConfiguredWorldMain>().Single();
   Check(main.IsInsideTree(),"actual_business_entry_routes_configured_main");
   await Until(()=>!IsNull("position")&&Read<bool>("ready")&&Read<NewAll31CombatClientState>("all31Client").Ready);await Frames(6);
   var p=Read<NewConfiguredWorldPosition>("position");var combat=Read<NewAll31CombatClientState>("all31Client");
   var registry=Read<NewAll31ClientMapRegistry>("all31MapRegistry");var target=registry.Candidates[Target];
   Check(p.ClientMapId==1&&p.MapEpoch>0,"actual_fresh_map1_admitted");
   Check(target.SpawnId==13186&&target.PrototypeId==1087,"original_target_identity");
   Check(combat.Published[Target].Hp==100,"server_complete_initial_hp100");
   Check(combat.Ready&&!combat.AttackPending,"complete_health_ready_no_attack");
   await Until(()=>Life is {Hp:100,MaxHp:100,Phase:"Alive"}&&hudHealth.SequenceEqual(new[]{100}));
   var initialLife=Life!;
   var originalGeneration=combat.Published[Target].Generation;var initial=p;
   var camera=Read<Camera3D>("camera");var presentation=Read<NewConfiguredWorldPresentation>("presentation");
   var targetActor=presentation.GetChildren().OfType<ActorView>().Single(a=>a.EntityId==Target);
   var targetLabel=targetActor.GetChildren().OfType<Label3D>().Single(l=>l.Name=="SourceIdentityName");
   Vector2 targetScreen=default;bool picked=false;int legs=0;
   // Only real ground input moves the player. Read-only camera projection and
   // source coordinates select candidate screen points; no Move/Attack invoke.
   for(;legs<20;legs++)
   {
    p=Read<NewConfiguredWorldPosition>("position");camera=Read<Camera3D>("camera");
    if(PickVisibleTarget(camera,presentation,targetActor,targetLabel,out targetScreen)){picked=true;break;}
    double dx=target.X-p.X,dz=target.Z-p.Z,d=Math.Sqrt(dx*dx+dz*dz);if(d<=2)throw new InvalidDataException("target_not_pickable_at_safe_distance");
    double step=Math.Min(1.5,d-2);if(step<.1)throw new InvalidDataException("target_not_pickable_at_safe_stop_no_zero_move");var goal=new Vector3((float)(p.X+dx/d*step),0,(float)-(p.Z+dz/d*step));var screen=camera.UnprojectPosition(goal);
    if(!viewport.GetVisibleRect().Grow(-40).HasPoint(screen)||presentation.TryPickAll31Monster(camera,screen,out _)||presentation.TryPickNpc(camera,screen,out _)||presentation.TryPickPortal(camera,screen,out _))throw new InvalidDataException("ground_preapproach_picker_collision");
    var before=p;long marker=Wire(long.MaxValue,0,0).LastSequence;Record(new{stage="ground-before",before.X,before.Z,before.Revision,before.MapEpoch,wireSequence=marker,theoreticalGoalX=goal.X,theoreticalGoalZ=-goal.Z});
    await Click(screen,()=>{var projected=camera.UnprojectPosition(goal);if(!viewport.GetVisibleRect().Grow(-40).HasPoint(projected)||presentation.TryPickAll31Monster(camera,projected,out _)||presentation.TryPickNpc(camera,projected,out _)||presentation.TryPickPortal(camera,projected,out _))throw new InvalidDataException("ground_reproject_picker_collision");return projected;});
    ObservedGroundMove? accepted=null;await Until(()=>{accepted=Wire(marker,before.MapEpoch,before.Revision).Move;return accepted is not null;});var move=accepted!;Record(new{stage="ground-request",move.Sequence,move.MapEpoch,move.Revision,move.X,move.Z});
    await Until(()=>{var now=Read<NewConfiguredWorldPosition>("position");return now.MapEpoch==before.MapEpoch&&now.Revision>before.Revision&&IsNull("commandRevision")&&IsNull("queuedMove")&&GroundMoveWireObservation.AtEndpoint(now.X,now.Z,move);});
    long stable=System.Environment.TickCount64;var settled=Read<NewConfiguredWorldPosition>("position");await Until(()=>{var now=Read<NewConfiguredWorldPosition>("position");if(now.MapEpoch!=before.MapEpoch||!GroundMoveWireObservation.AtEndpoint(now.X,now.Z,move)||Math.Pow(now.X-settled.X,2)+Math.Pow(now.Z-settled.Z,2)>.001*.001){stable=System.Environment.TickCount64;settled=now;}return System.Environment.TickCount64-stable>=200;});
    p=Read<NewConfiguredWorldPosition>("position");double moved=Math.Sqrt(Math.Pow(p.X-before.X,2)+Math.Pow(p.Z-before.Z,2));if(moved<.1)throw new InvalidDataException("ground_preapproach_no_real_movement");
    if(combat.Published[Target].Hp!=100||combat.AttackPending)throw new InvalidDataException("preapproach_must_not_attack");Record(new{stage="ground",before.X,before.Z,afterX=p.X,afterZ=p.Z,p.Revision});
   }
   Check(picked,"actual_source_picker_exact_target");
   p=Read<NewConfiguredWorldPosition>("position");double distance=Math.Sqrt(Math.Pow(target.X-p.X,2)+Math.Pow(target.Z-p.Z,2));Check(distance>1.5,"target_click_begins_outside_server_range");
   Check(combat.Published[Target].Hp==100&&!combat.AttackPending,"preclick_no_damage_or_attack");
   long beforeClick=p.Revision;
   await Click(targetScreen,()=>{if(!PickVisibleTarget(camera,presentation,targetActor,targetLabel,out var projected))throw new InvalidDataException("target_not_pickable_immediately_before_press");var now=Read<NewConfiguredWorldPosition>("position");double currentDistance=Math.Sqrt(Math.Pow(target.X-now.X,2)+Math.Pow(target.Z-now.Z,2));if(now.Revision!=beforeClick||now.MapEpoch!=p.MapEpoch||currentDistance<=1.5||!presentation.TryPickAll31Monster(camera,projected,out var exact)||exact!=Target)throw new InvalidDataException("target_press_scope_picker_or_range");Record(new{stage="target-click-before",worldRevision=now.Revision,mapEpoch=now.MapEpoch,x=now.X,z=now.Z,distanceToTarget=currentDistance,timestampUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),monotonicMilliseconds=System.Environment.TickCount64,screenX=projected.X,screenY=projected.Y});return projected;});
   await Until(()=>Read<NewConfiguredWorldPosition>("position").Revision>beforeClick);
   Check(combat.Published[Target].Hp==100,"move_acceptance_not_damage");
   await Until(()=>combat.Published.TryGetValue(Target,out var hp)&&hp.Hp<100);
   var final=combat.Published[Target];p=Read<NewConfiguredWorldPosition>("position");
   viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=true},true);viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=false},true);
   Check(final.Hp==75&&final.Generation==originalGeneration,"server_complete_hp75_same_life");
   Check(Math.Sqrt(Math.Pow(target.X-p.X,2)+Math.Pow(target.Z-p.Z,2))<=1.5,"authoritative_contact_at_first_damage");
   Check(final.TargetRevision>1,"target_revision_advanced");
   Check(IsNull("commandRevision")&&IsNull("queuedMove"),"movement_completed_before_final_health");
   long cancelledAt=System.Environment.TickCount64;await Until(()=>System.Environment.TickCount64-cancelledAt>=1100);Check(combat.Published[Target].Hp==75,"escape_cancels_repeat_attack");
   Record(new{stage="final",p.X,p.Z,p.Revision,hp=final.Hp,final.Generation,final.TargetRevision,groundLegs=legs,initialX=initial.X,initialZ=initial.Z});
   await Until(()=>Life is {Hp:0,Phase:"Dead"}&&hudHealth.SequenceEqual(new[]{100,75,50,25,0}));
   var dead=Life!;var hero=Read<ActorView>("hero");var lifeView=Read<NewConfiguredOrdinaryLifeView>("ordinaryPlayerLifeView");
   Check(dead.LifeSequence==initialLife.LifeSequence&&dead.HealthRevision==initialLife.HealthRevision+4,"four_server_damage_steps_reach_dead_same_life");
   Check(hudHealth.SequenceEqual(new[]{100,75,50,25,0}),"actual_original_hud_tracks_four_damage_steps");
   Check(!Property<bool>("PlayerHealthAllowsAction")&&hero.Dead,"server_dead_locks_actions_and_actual_hero");
   await Until(()=>lifeView.IsVisibleInTree()&&lifeView.GetChildren().OfType<SourcePrefabView>().Any());
   var form=lifeView.GetChildren().OfType<SourcePrefabView>().Single();var revive=form.Component<Button>("$relife_Btn")!;
   Check(revive.IsVisibleInTree()&&!revive.Disabled&&!form.Object("$costReviveObj")!.Visible,"production_death_opens_original_free_revive_button");
   Record(new{stage="revive-button-before",state=SafeState(dead),damageSequence=main.GetMeta("ordinary_player_damage_sequence").AsInt64(),attacker=main.GetMeta("ordinary_player_damage_attacker").AsInt64()});
   await ClickButton(revive,()=>Check(Property<bool>("OrdinaryPlayerLifeRevivePending")&&Life is {Hp:0},"real_revive_button_arms_pending_without_local_heal"));
   await Until(()=>Life is{} h&&h.Phase=="Alive"&&h.LifeSequence==dead.LifeSequence+1&&h.Scope.MapEpoch==dead.Scope.MapEpoch+1&&hudHealth.Count>=6);
   var revived=Life!;p=Read<NewConfiguredWorldPosition>("position");await Frames(3);
   Check(revived.Hp==revived.MaxHp&&revived.HealthRevision==dead.HealthRevision+1&&Property<bool>("PlayerHealthAllowsAction")&&!Read<ActorView>("hero").Dead,"server_revived_new_entry_unlocks_confirmed_life");
   Check(!lifeView.Visible&&lifeView.GetChildCount()==0&&hudHealth[^1]==revived.MaxHp,"revived_original_hud_and_window_retire");
   Check(Math.Pow(p.X-initial.X,2)+Math.Pow(p.Z-initial.Z,2)<=.08*.08,"revive_uses_real_configured_entry_position");
   var reconnect=Descendants(main).OfType<Button>().Single(b=>b.Text=="重新连接");var oldLocal=Read<int>("generation");
   Record(new{stage="alive-reconnect-before",state=SafeState(revived),localGeneration=oldLocal});await ClickButton(reconnect);
   await Until(()=>Read<int>("generation")>oldLocal&&Life is{} h&&h.Scope.ConnectionGeneration!=revived.Scope.ConnectionGeneration);
   var reconnected=Life!;await Frames(3);
   Check(reconnected.LifeSequence==revived.LifeSequence&&reconnected.HealthRevision==revived.HealthRevision&&reconnected.Hp==revived.Hp,"real_alive_reconnect_preserves_revived_durable_health");
   Check(Property<bool>("PlayerHealthAllowsAction")&&!Read<ActorView>("hero").Dead&&!lifeView.Visible,"reconnected_current_owner_ready_without_death_window");
   Record(new{stage="life-final",state=SafeState(reconnected),hudHealth});
   System.IO.File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,observations,scope="Actual Main production retaliation and original revive/reconnect GUI input. No offline-seeded death, OS pointer/raster/Windows. Wire/root audit required separately."}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")System.IO.File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,observations,error=e.ToString()}));GetTree().Quit(1);}
 }
}
