using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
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
 private string output="",wirePath="";
 private void Record(object value){observations.Add(value);System.IO.File.AppendAllText(System.IO.Path.Combine(output,"observations.jsonl"),JsonSerializer.Serialize(value)+"\n");}
 private (long LastSequence,ObservedGroundMove? Move) Wire(long after,long epoch,long revision)=>GroundMoveWireObservation.ReadComplete(GroundMoveWireObservation.ReadSharedFile(wirePath),after,epoch,revision);
 private T Read<T>(string name)=>(T)(typeof(NewConfiguredWorldMain).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(main)??throw new InvalidDataException("unavailable_field:"+name));
 private bool IsNull(string name)=>typeof(NewConfiguredWorldMain).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(main) is null;
 private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int count=3){for(int i=0;i<count;i++){if(System.Environment.TickCount64-started>90000)throw new TimeoutException("Main90s");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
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
   long reactionWait=System.Environment.TickCount64;
   await Until(()=>{if(System.Environment.TickCount64-reactionWait>5000)throw new InvalidDataException("ordinary_reaction_not_applied_after_real_health");return main.HasMeta("ordinary_reaction_applied")&&(bool)main.GetMeta("ordinary_reaction_applied");});
   object ActorField(string name)=>typeof(ActorView).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(targetActor)!;
   var reactionLines=GroundMoveWireObservation.ReadSharedFile(wirePath);int lastNewline=reactionLines.LastIndexOf('\n');
   var reactions=reactionLines[..(lastNewline+1)].Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>JsonDocument.Parse(x)).Where(x=>x.RootElement.GetProperty("opcode").GetInt32()==63053).ToArray();
   Check(reactions.Length==1,"one_real_server_selected_reaction");
   var reaction=reactions.Single().RootElement.GetProperty("fields");double dirX=reaction.GetProperty("directionX").GetDouble(),dirZ=reaction.GetProperty("directionZ").GetDouble();
   float expectedHeading=Mathf.Atan2(-(float)dirX,(float)dirZ);float Angle(float a,float b)=>Mathf.Abs(Mathf.Wrap(a-b,-Mathf.Pi,Mathf.Pi));
   Check((long)main.GetMeta("ordinary_reaction_entity")==Target&&Angle((float)ActorField("_desiredHeading"),expectedHeading)<.00001f,"client_admitted_exact_server_heading");
   var player=(AnimationPlayer)ActorField("_anim");string hurt=player.CurrentAnimation.ToString();double hurtAt=player.CurrentAnimationPosition;var targetPosition=targetActor.Position;
   Check(targetActor.CurrentClip=="hurt"&&(hurt=="hurt"||hurt.EndsWith("/hurt",StringComparison.Ordinal)),"actual_original_hurt_plays_with_reaction");
   Record(new{stage="reaction-admitted",server=reaction.Clone(),desired=(float)ActorField("_desiredHeading"),rendered=(float)ActorField("_heading"),hurt,hurtAt,targetX=targetPosition.X,targetZ=targetPosition.Z});

   Check(final.Hp==75&&final.Generation==originalGeneration,"server_complete_hp75_same_life");
   Check(Math.Sqrt(Math.Pow(target.X-p.X,2)+Math.Pow(target.Z-p.Z,2))<=1.5,"authoritative_contact_at_first_damage");
   Check(final.TargetRevision>1,"target_revision_advanced");
   Check(IsNull("commandRevision")&&IsNull("queuedMove"),"movement_completed_before_final_health");
   await ToSignal(GetTree().CreateTimer(.08),SceneTreeTimer.SignalName.Timeout);
   Check(ReferenceEquals(player,ActorField("_anim"))&&player.CurrentAnimation.ToString()==hurt&&player.CurrentAnimationPosition>hurtAt,"hurt_time_advances_without_reaction_replacement");
   viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=true},true);viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=false},true);
   long cancelledAt=System.Environment.TickCount64;await Until(()=>System.Environment.TickCount64-cancelledAt>=1100);Check(combat.Published[Target].Hp==75,"escape_cancels_repeat_attack");
   Check(Angle((float)ActorField("_heading"),expectedHeading)<=.03f,"actual_rendered_facing_converges_to_server");
   Check(targetActor.Position==targetPosition&&combat.Published[Target].Hp==75&&!targetActor.Dead,"facing_does_not_move_or_damage_target");
   Record(new{stage="reaction-terminal",expectedHeading,actualHeading=(float)ActorField("_heading"),targetActor.CurrentClip,hp=combat.Published[Target].Hp});
   Record(new{stage="final",p.X,p.Z,p.Revision,hp=final.Hp,final.Generation,final.TargetRevision,groundLegs=legs,initialX=initial.X,initialZ=initial.Z});
   System.IO.File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,observations,scope="Actual Main/headless synthetic GUI input; no OS pointer/raster/Windows. Wire audit required separately."}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")System.IO.File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,observations,error=e.ToString()}));GetTree().Quit(1);}
 }
}
