using StaticCompositionQa;
using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;

// Controlled native Actor receipt smoke, not Host/Main damage admission or original GS timing.
public partial class OrdinaryAttackCueProbe:Node
{
 const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic,S=BindingFlags.Static|BindingFlags.NonPublic;
 readonly List<string> checks=[];
 void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);}
 static object Call(ActorView a,string n,params object[] args)=>typeof(ActorView).GetMethod(n,I)!.Invoke(a,args)!;
 static object Field(ActorView a,string n)=>typeof(ActorView).GetField(n,I)!.GetValue(a)!;
 static object Get(object o,string n)=>o.GetType().GetProperty(n,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)!;
 async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 async Task Until(Func<bool> done,double seconds)
 {long end=System.Environment.TickCount64+(long)(seconds*1000);while(!done()){if(System.Environment.TickCount64>end)throw new InvalidDataException("bounded_actual_frame_timeout");await Frame();}}
 public override async void _Ready()
 {
  int exit=1;var actors=new List<ActorView>();
  try
  {
   await Frame();string project=ProjectSettings.GlobalizePath("res://");
   var loaded=new[]{typeof(ActorView).Assembly,typeof(NewOrdinaryPlayerDamageProof).Assembly}.Select(ActualProductIdentity.ReadLoadedEvidence).ToArray();
   using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project,"assembly-pins.json")));
   foreach(var pin in pins.RootElement.EnumerateArray())if(loaded.Single(x=>x.name==pin.GetProperty("name").GetString()).sha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_new_cue_product_required");
   var registry=All31Registry.LoadFile(Path.Combine(project,"all31-monster-registry.v1.json"));
   var original=registry.ForMap(1).Single(s=>s.EntityId==100013186);
   var row=new NewConfiguredEntityPresentation(original.EntityId,1,original.PrototypeId,original.ModelId,"source13186","Monster",original.X,original.Y,original.Z,original.Heading,"monster_10001",true,true,original.SpawnId);
   var choice=NewConfiguredPresentationPolicy.Resolve(row);
   Check(original.ModelId==4000&&original.PrototypeId==1087&&!choice.IsFallback&&choice.ModelPath.EndsWith("/monster_10001.gltf"),"actual_source13186_original_not_fallback");
   ActorView Mount(NewConfiguredEntityPresentation r)
   {
    var c=NewConfiguredPresentationPolicy.Resolve(r);
    var binding=typeof(NewConfiguredPresentationPolicy).GetMethod("ConfiguredCatalogBinding",S)!.Invoke(null,new object[]{r})!;
    var bootstrap=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets")!;
    var closure=bootstrap.GetMethod("VerifyConfiguredCatalogBody",S)!.Invoke(null,new object[]{project,r,CancellationToken.None})!;
    var a=new ActorView();AddChild(a);actors.Add(a);a.Initialize(r.EntityId,r.Name,c.ModelPath,Colors.White,true);
    a.SetSourceScale((float)Get(binding,"SourceScale"));a.SetSourceHeading(0);Call(a,"BindConfiguredCatalogBody",r,closure);return a;
   }
   var actor=Mount(row);var player=(AnimationPlayer)Field(actor,"_anim");
   bool Health(long life,long rev,int hp)=>(bool)Call(actor,"ApplyNewConfiguredCombatHealth",life,rev,hp,100);
   var scope=new NewOrdinaryPlayerLifeScope("controlled-owner",1,1,1000001,1,new string('a',32));
   var proof=new NewOrdinaryPlayerDamageProof(1,row.EntityId,1,2,25,1,0);
   bool Cue(NewOrdinaryPlayerDamageProof p,NewConfiguredEntityPresentation? r=null,NewConfiguredMeshChoice? c=null)=>(bool)Call(actor,"PlayOrdinaryAttackCue",1,scope,1L,p,r??row,c??choice);
   Check((bool)Call(actor,"HasConfiguredRetainedBody")&&actor.SourceMeshCount>0,"actual_original_body_owner_loaded");
   Check(Health(1,1,100)&&Health(1,2,75),"controlled_current_health_for_attacker");
   Check(Cue(proof),"accepted_result_plays_original_attack");
   Check(actor.CurrentClip=="attack"&&player.CurrentAnimation.ToString().EndsWith("attack")&&player.IsPlaying(),"actual_attack_player_started");
   Check(actor.GetMeta("ordinary_attack_cue_source").AsString()=="act_290","original_attack_source_act290");
   Check(Mathf.Abs((float)Field(actor,"_desiredHeading")+Mathf.Pi/2)<.00001f,"authoritative_direction_only");
   var position=actor.Position;float heading=(float)Field(actor,"_desiredHeading");
   Check(!Cue(proof),"same_event_replay_rejected");
   Check(!Cue(proof with{EventSequence=2,AttackerGeneration=2}),"foreign_attacker_life_rejected");
   Check(!Cue(proof with{EventSequence=2,AttackerRevision=1}),"old_attacker_revision_rejected");
   Check(!Cue(proof with{EventSequence=2},row with{Role="Npc"}),"npc_cannot_take_monster_cue");
   Check(!Cue(proof with{EventSequence=2},c:choice with{IsFallback=true}),"fallback_not_borrowing_attack");
   Check(Cue(proof with{EventSequence=2,DirectionX=null,DirectionZ=null})&&(float)Field(actor,"_desiredHeading")==heading,"null_direction_preserves_heading");
   await Until(()=>player.CurrentAnimationPosition>0,.5);
   Check(actor.CurrentClip=="attack"&&player.IsPlaying(),"actual_frames_advance_original_attack");
   await Until(()=>actor.CurrentClip=="idle",3);
   Check(player.CurrentAnimation.ToString().EndsWith("idle")&&actor.Position==position&&!actor.Dead,"natural_attack_completion_returns_original_idle");
   var motionScope=new MotionScope(1,1,1000001,1,scope.InstanceId);
   var hurt=new MotionCue(motionScope,1,1,new string('b',64),row.EntityId,1,$"{scope.InstanceId}:{row.EntityId}:1",75,false);
   Check((bool)Call(actor,"PlayAll31TargetReceipt",hurt),"actual_source_hurt_receipt_started");
   string hurtClip=player.CurrentAnimation.ToString();double time=(double)Field(actor,"_actionTime");
   Check(!Cue(proof with{EventSequence=3})&&player.CurrentAnimation.ToString()==hurtClip&&(double)Field(actor,"_actionTime")==time,"hurt_priority_consumes_without_replacement");
   await Until(()=>actor.CurrentClip=="idle",3);
   Check(!Cue(proof with{EventSequence=3}),"suppressed_cue_never_replays_after_hurt");
   Check(Cue(proof with{EventSequence=4}),"next_new_result_can_play");
   Check(Health(1,3,0)&&!Cue(proof with{EventSequence=5,AttackerRevision=3}),"dead_attacker_rejects_cue");
   Check(Health(2,1,100)&&!Cue(proof with{EventSequence=6}),"old_life_cue_rejected_after_revival");
   var herbSource=registry.ForMap(8).Single(x=>x.EntityId==100028762);
   var herbRow=new NewConfiguredEntityPresentation(herbSource.EntityId,8,herbSource.PrototypeId,herbSource.ModelId,"source28762","Monster",herbSource.X,herbSource.Y,herbSource.Z,herbSource.Heading,"monster_10337",true,true,herbSource.SpawnId);
   var herb=Mount(herbRow);var herbPlayer=(AnimationPlayer)Field(herb,"_anim");
   Check(herbSource.ModelId==1709&&herbSource.SourceJoinCombat&&(bool)Call(herb,"HasConfiguredRetainedBody")&&!(bool)Call(herb,"HasConfiguredRetainedBodyRole","attack"),"actual_idle_only_source_has_no_attack_role");
   Check((bool)Call(herb,"ApplyNewConfiguredCombatHealth",1L,1L,100,100),"idle_only_controlled_health_admitted");
   var herbScope=scope with{MapId=8,RuntimeMapId=1000008};
   bool missing=(bool)Call(herb,"PlayOrdinaryAttackCue",1,herbScope,1L,new NewOrdinaryPlayerDamageProof(1,herb.EntityId,1,1,25),herbRow,NewConfiguredPresentationPolicy.Resolve(herbRow));
   Check(!missing&&herb.CurrentClip=="idle"&&(bool)Call(herb,"HasConfiguredRetainedBody")&&ReferenceEquals(herbPlayer,Field(herb,"_anim")),"missing_attack_preserves_original_idle_body");
   var expected=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(Path.Combine(project,"expected.json")))!;
   if(!checks.SequenceEqual(expected))throw new InvalidDataException("exact_native_cue_checks");
   GD.Print(JsonSerializer.Serialize(new{status="PASS",scope="controlled_native_actor_post_result_no_Main_no_TCP",checks,loaded}));exit=0;
  }
  catch(Exception e){GD.PrintErr(e.ToString());}
  finally{foreach(var a in actors)if(GodotObject.IsInstanceValid(a))a.Free();GetTree().Quit(exit);}
 }
}
