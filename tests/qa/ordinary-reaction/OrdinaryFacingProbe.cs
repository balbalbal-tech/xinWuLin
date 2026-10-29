using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared;
using XinWuLin.All31SourceMonsters;
namespace StaticCompositionQa;
public partial class OrdinaryFacingProbe:Node
{
 public override async void _Ready()
 {
  int exit=1;
  try
  {
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   var loaded=new[]{typeof(ActorView).Assembly,typeof(NativeModelState).Assembly}.Select(ActualProductIdentity.ReadLoadedEvidence).ToArray();
   using var pins=JsonDocument.Parse(File.ReadAllBytes(ProjectSettings.GlobalizePath("res://assembly-pins.json")));
   foreach(var pin in pins.RootElement.EnumerateArray())if(loaded.Single(x=>x.name==pin.GetProperty("name").GetString()).sha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_new_product_pin");
   var checks=new List<string>();void Check(bool ok,string n){if(!ok)throw new InvalidDataException(n);checks.Add(n);}
   var registry=All31Registry.LoadFile(ProjectSettings.GlobalizePath("res://all31-monster-registry.v1.json"));var source=registry.ForMap(1).Single(s=>s.EntityId==100013186);
   Check(source.SpawnId==13186&&source.PrototypeId==1087&&source.ModelId==4000&&source.SourceJoinCombat&&!source.SourceUndead,"actual_original_dynamic_source");
   var row=new NewConfiguredEntityPresentation(source.EntityId,1,source.PrototypeId,source.ModelId,"original source substitute","Monster",source.X,source.Y,source.Z,source.Heading,"monster_10001",true,true,source.SpawnId);
   var actor=new ActorView();AddChild(actor);actor.Initialize(source.EntityId,row.Name,NewConfiguredPresentationPolicy.WulaiModelPath,Colors.White,true);actor.SetSourceHeading(0);
   const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
   object? Field(string n)=>typeof(ActorView).GetField(n,I)!.GetValue(actor);
   bool Health(long life,long revision,int hp)=>(bool)typeof(ActorView).GetMethod("ApplyNewConfiguredCombatHealth",I)!.Invoke(actor,new object[]{life,revision,hp,100})!;
   bool Facing(NewConfiguredEntityPresentation r,long life,long revision,double x,double z)=>(bool)typeof(ActorView).GetMethod("ApplyOrdinaryMonsterFacing",I)!.Invoke(actor,new object[]{r,life,revision,x,z})!;
   Check(actor.SourceMeshCount>0&&actor.NativePresentation,"actual_original_wulai_loaded");
   Check(Health(1,1,100)&&Health(1,2,75),"controlled_complete_health_admitted");
   var scope=new MotionScope(1,1,1000001,1,new string('a',32));var cue=new MotionCue(scope,1,1,new string('b',64),source.EntityId,1,$"{scope.InstanceId}:{source.EntityId}:1",75,false);
   bool receipt=(bool)typeof(ActorView).GetMethod("PlayAll31TargetReceipt",I)!.Invoke(actor,new object[]{cue})!;
   if(!receipt)
   {
    var diagnosticPlayer=(AnimationPlayer)Field("_anim")!;
    var imported=new[]{"hurt","death"}.Select(role=>{string name=diagnosticPlayer.GetAnimationList().Single(x=>x==role||x.EndsWith("/"+role));var a=diagnosticPlayer.GetAnimation(name);return new{role,length=a.Length,tracks=Enumerable.Range(0,a.GetTrackCount()).Select(i=>new{kind=(int)a.TrackGetType(i),path=a.TrackGetPath(i).ToString(),keys=a.TrackGetKeyCount(i),times=Enumerable.Range(0,a.TrackGetKeyCount(i)).Select(k=>a.TrackGetKeyTime(i,k)).ToArray()}).ToArray()};}).ToArray();
    GD.Print("IMPORT_DIAGNOSTIC "+JsonSerializer.Serialize(new{diagnostic=typeof(ActorView).GetProperty("All31SourceMotionDiagnostic",I)!.GetValue(actor),imported}));
   }
   Check(receipt,"actual_original_hurt_receipt");
   var player=(AnimationPlayer)Field("_anim")!;double action=(double)Field("_actionTime")!;var position=actor.Position;string clip=player.CurrentAnimation.ToString();
   Check(Facing(row,1,2,1,0),"current_owned_server_direction_admitted");
   Check(Mathf.Abs((float)Field("_desiredHeading")!+Mathf.Pi/2)<.00001f,"serverXZ_render_heading_exact");
   Check(actor.Position==position&&actor.CurrentClip=="hurt"&&(double)Field("_actionTime")! ==action&&ReferenceEquals(player,Field("_anim")),"facing_preserves_hurt_owner_action_position");
   float held=(float)Field("_desiredHeading")!;
   Check(!Facing(row,2,2,0,1),"wrong_life_rejected");
   Check(!Facing(row,1,1,0,1),"old_health_revision_rejected");
   Check(!Facing(row with{Role="Npc"},1,2,0,1),"npc_source_rejected");
   Check(!Facing(row with{PrototypeId=1182,ModelId=4052,ResourceName="monster_10013"},1,2,0,1),"original_static_contract_rejected");
   Check(!Facing(row,1,2,0,0)&&!Facing(row,1,2,double.NaN,0),"invalid_direction_rejected");
   Check((float)Field("_desiredHeading")! ==held,"rejected_inputs_preserve_direction");
   double played=player.CurrentAnimationPosition;
   await ToSignal(GetTree().CreateTimer(.08),SceneTreeTimer.SignalName.Timeout);
   Check(actor.CurrentClip=="hurt"&&player.CurrentAnimation.ToString()==clip&&player.CurrentAnimationPosition>played,"real_hurt_time_advances_without_replacement");
   Check(Mathf.Abs((float)Field("_heading")!)>.01f,"real_Process_changes_render_heading");
   await ToSignal(GetTree().CreateTimer(.5),SceneTreeTimer.SignalName.Timeout);
   Check(Mathf.Abs(Mathf.Wrap((float)Field("_heading")!-held,-Mathf.Pi,Mathf.Pi))<.03f,"real_heading_converges");
   Check(actor.Position==position&&!actor.Dead,"reaction_no_position_or_death_mutation");
   Check(Health(1,3,0)&&!Facing(row,1,3,0,1),"server_dead_rejects_reaction");
   var expected=JsonSerializer.Deserialize<string[]>(File.ReadAllBytes(ProjectSettings.GlobalizePath("res://expected.json")))!;if(!checks.SequenceEqual(expected))throw new InvalidDataException("exact_native_checks");
   GD.Print(JsonSerializer.Serialize(new{status="PASS",scope="actual_native_actor_controlled_health_and_reaction_no_TCP_no_Main",checks,loaded}));actor.Free();exit=0;
  }
  catch(Exception e){GD.PrintErr(e.ToString());}
  GetTree().Quit(exit);
 }
}
