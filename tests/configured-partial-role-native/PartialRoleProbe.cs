using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.All31SourceMotionCandidate;
using XinWuLin.All31SourceMonsters;

// Controlled renderer/component smoke only. No Host, socket, combat grant or game-clock manipulation.
public partial class PartialRoleProbe : Node
{
 private const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
 private const BindingFlags S=BindingFlags.Static|BindingFlags.NonPublic;
 private readonly List<string> checks=[];
 private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
 private static object Get(object value,string name)=>value.GetType().GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(value)!;
 private static object Field(ActorView actor,string name)=>typeof(ActorView).GetField(name,I)!.GetValue(actor)!;
 private static object Call(ActorView actor,string name,params object[] args)=>typeof(ActorView).GetMethod(name,I)!.Invoke(actor,args)!;
 private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 public override async void _Ready()
 {
  int exit=1;
  try
  {
   await Frame();string project=ProjectSettings.GlobalizePath("res://");
   var loaded=new[]{typeof(ActorView).Assembly,typeof(Jianxia2.Shared.NativeModelState).Assembly}.Select(ActualProductIdentity.ReadLoadedEvidence).ToArray();
   using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"assembly-pins.json")));
   foreach(var pin in pins.RootElement.EnumerateArray())if(loaded.Single(x=>x.name==pin.GetProperty("name").GetString()).sha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_new_partial_product_required");
   var registry=All31Registry.LoadFile(Path.Combine(project,"all31-monster-registry.v1.json"));
   using var specs=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"source-specs.json")));
   foreach(var spec in specs.RootElement.EnumerateArray())
   {
    uint U(string n)=>spec.GetProperty(n).GetUInt32();string resource=spec.GetProperty("resourceName").GetString()!;
    var source=registry.ForMap(U("mapId")).Single(x=>x.EntityId==U("entityId"));string prefix=source.PrototypeId.ToString();
    Check(source.SpawnId==U("sourceId")&&source.PrototypeId==U("prototypeId")&&source.ModelId==U("modelId"),prefix+":actual_source_identity");
    // Visual-only admission intentionally does not grant combat even for a source that can join combat.
    var row=new NewConfiguredEntityPresentation(source.EntityId,U("mapId"),source.PrototypeId,source.ModelId,resource,"Monster",source.X,source.Y,source.Z,source.Heading,resource,true,CombatEnabled:false,SourceId:source.SpawnId);
    var choice=NewConfiguredPresentationPolicy.Resolve(row);var policy=typeof(NewConfiguredPresentationPolicy);
    object binding=policy.GetMethod("ConfiguredCatalogBinding",S)!.Invoke(null,new object[]{row})!;
    Check(!choice.IsFallback&&choice.ModelPath=="res://assets/characters/"+resource+".gltf"&&(string)Get(binding,"Contract")=="body-available-roles",prefix+":original_policy_no_fallback");
    var bootstrap=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets")!;
    object closure=bootstrap.GetMethod("VerifyConfiguredCatalogBody",S)!.Invoke(null,new object[]{project,row,CancellationToken.None})!;
    var actor=new ActorView();AddChild(actor);actor.Initialize(source.EntityId,resource,choice.ModelPath,Colors.White,true);
    float scale=(float)Get(binding,"SourceScale");actor.SetSourceScale(scale);actor.SetSourceHeading((float)source.Heading);
    actor.UpdateState(new Vector3((float)source.X,(float)source.Y,-(float)source.Z),false,false,true);
    Call(actor,"BindConfiguredCatalogBody",row,closure);
    var model=(Node3D)Field(actor,"_model");var player=(AnimationPlayer)Field(actor,"_anim");
    bool Owned()=>(bool)Call(actor,"HasConfiguredRetainedBody");
    bool Has(string role)=>(bool)Call(actor,"HasConfiguredRetainedBodyRole",role);
    bool Health(long life,long revision,int hp)=>(bool)Call(actor,"ApplyNewConfiguredCombatHealth",life,revision,hp,100);
    var roles=spec.GetProperty("roles").EnumerateArray().ToArray();string[] names=roles.Select(x=>x.GetProperty("name").GetString()!).ToArray();
    Check(actor.NativePresentation&&actor.SourceMeshCount>0&&Owned()&&actor.ModelPath==choice.ModelPath,prefix+":actual_body_source_closure_owner");
    Check(actor.SourceModelScale==spec.GetProperty("sourceScale").GetSingle()&&actor.SourceModelScale==scale,prefix+":original_scale");
    string[] actual=player.GetAnimationList().Select(n=>n.ToString().Split('/').Last()).Order().ToArray();
    Check(actual.SequenceEqual(names.Order()),prefix+":exact_original_role_set");
    Check(new[]{"idle","run","attack","hurt","death"}.All(n=>Has(n)==names.Contains(n)),prefix+":no_foreign_role_capabilities");
    foreach(var role in roles)
    {
     string name=role.GetProperty("name").GetString()!;string exact=player.GetAnimationList().Single(n=>n==name||n.EndsWith("/"+name,StringComparison.Ordinal));var animation=player.GetAnimation(exact);
     Check(animation.LoopMode==(role.GetProperty("loop").GetBoolean()?Animation.LoopModeEnum.Linear:Animation.LoopModeEnum.None),prefix+":original_loop_"+name);
     actor.Action(name,.5);long roleStart=System.Environment.TickCount64;
     while(player.CurrentAnimationPosition<=0)
     {
      if(actor.CurrentClip!=name||player.CurrentAnimation!=exact||!player.IsPlaying()||!player.Active||!Owned()||(double)Field(actor,"_actionTime")<=0||System.Environment.TickCount64-roleStart>=500)
       throw new InvalidDataException(prefix+":original_role_progress_window_"+name);
      await Frame();
     }
     if(!(actor.CurrentClip==name&&player.CurrentAnimation==exact&&player.CurrentAnimationPosition>0&&Owned())) GD.Print("ROLE_DIAGNOSTIC "+JsonSerializer.Serialize(new{prefix,role=name,exact,clip=actor.CurrentClip,actual=player.CurrentAnimation.ToString(),position=player.CurrentAnimationPosition,playing=player.IsPlaying(),speed=player.SpeedScale,active=player.Active,owned=Owned(),length=animation.Length,loop=animation.LoopMode.ToString(),actionTime=Field(actor,"_actionTime")}));
     Check(actor.CurrentClip==name&&player.CurrentAnimation==exact&&player.CurrentAnimationPosition>0&&Owned(),prefix+":real_available_role_"+name);
    }
    actor.Action("idle",0);await Frame();
    Check(Health(1,1,100)&&Health(1,2,75),prefix+":controlled_health_admitted");
    var scope=new MotionScope(1,U("mapId"),U("runtimeMapId"),1,new string('a',32));
    MotionCue Cue(long revision,int hp,long life=1)=>new(scope,revision,revision,new string('b',64),source.EntityId,life,$"{scope.InstanceId}:{source.EntityId}:{life}",hp,hp==0);
    string before=player.CurrentAnimation.ToString();
    Check(!(bool)Call(actor,"PlayAll31TargetReceipt",Cue(2,75))&&player.CurrentAnimation.ToString()==before&&!Has("hurt"),prefix+":missing_hurt_no_foreign_animation");
    Check(ReferenceEquals(model,Field(actor,"_model"))&&ReferenceEquals(player,Field(actor,"_anim"))&&Owned(),prefix+":body_owner_retained_after_missing");
    bool sourceDeath=names.Contains("death");bool healthDead=Health(1,3,0);bool receiptDead=(bool)Call(actor,"PlayAll31TargetReceipt",Cue(3,0));
    Check(healthDead&&receiptDead==sourceDeath&&(sourceDeath?actor.Visible&&actor.CurrentClip=="death"&&Get(Field(actor,"_all31Death"),"Owner") is not null:!actor.Visible),prefix+":original_death_capability_only");
    if(names.Contains("death"))
    {
     long began=System.Environment.TickCount64;
     while(actor.Visible){if(System.Environment.TickCount64-began>2500)throw new TimeoutException("original_death_finish");Call(actor,"TickAll31SourceMotion");await Frame();}
    }
    else{Call(actor,"TickAll31SourceMotion");await Frame();}
    Check(actor.Dead&&!actor.Visible&&Owned()&&(!sourceDeath||actor.HasMeta("all31_motion_natural_finished")&&(bool)actor.GetMeta("all31_motion_natural_finished")),prefix+":dead_hidden_without_foreign_clip");
    Check(Health(1,3,0),prefix+":same_life_dead_refresh_admitted");Call(actor,"TickAll31SourceMotion");await Frame();
    Check(!actor.Visible&&actor.Dead,prefix+":same_life_dead_stays_hidden");
    Check(Health(2,1,100),prefix+":new_life_health_admitted");Call(actor,"TickAll31SourceMotion");await Frame();
    Check(actor.Visible&&!actor.Dead&&Owned()&&actor.CurrentClip=="idle"&&ReferenceEquals(model,Field(actor,"_model")),prefix+":new_life_original_idle");
    Check(!Health(1,4,100)&&actor.Visible&&!actor.Dead,prefix+":old_life_rejected");
    Check(!row.CombatEnabled&&source.SourceJoinCombat==spec.GetProperty("sourceJoinCombat").GetBoolean()&&source.SourceUndead==spec.GetProperty("sourceUndead").GetBoolean(),prefix+":source_flags_no_combat_grant");
    actor.Free();
   }
   var expected=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(Path.Combine(project,"expected.json")))!;
   if(!checks.SequenceEqual(expected))throw new InvalidDataException("exact_partial_role_checks");
   GD.Print(JsonSerializer.Serialize(new{status="PASS",checks,loaded,scope="three_actual_original_bodies_controlled_visual_health_no_Host_combat_grant_or_Main"}));exit=0;
  }
  catch(Exception e){GD.PrintErr(e.ToString());}
  GetTree().Quit(exit);
 }
}
