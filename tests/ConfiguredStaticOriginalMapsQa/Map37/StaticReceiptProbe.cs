using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
namespace StaticCompositionQa;
internal static class StaticReceiptProbe
{
 const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
 public static async Task<List<string>> Run(Node parent,StaticMountedFixture fixture,uint targetId)
 {
  var checks=new List<string>();void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
  const string instance="11111111111111111111111111111111";
  var scope=new MotionScope(1,fixture.Registry.MapId,fixture.Registry.RuntimeMapId,1,instance);
  var hero=new ActorView();parent.AddChild(hero);
  typeof(ActorView).GetMethod("InitializeNewWorldMotionHero",I)!.Invoke(hero,new object[]{1u,"fixture source hero",Colors.White});
  var type=typeof(ActorView).Assembly.GetType("Jianxia2.Client.World.All31SourceMotionPresentation")!;
  var motion=(Node)Activator.CreateInstance(type,nonPublic:true)!;parent.AddChild(motion);
  void Call(string method,params object[] args)=>type.GetMethod(method,I)!.Invoke(motion,args);
  object? HeroField(string name)=>typeof(ActorView).GetField(name,I)!.GetValue(hero);
  int BoundTracks()=>(int)typeof(ActorView).GetProperty("NewWorldSourceBoundTrackCount",I)!.GetValue(hero)!;
  var target=fixture.ResolveReceipt(targetId)??throw new InvalidDataException("static_receipt_real_resolver");
  Call("Bind",scope,fixture.Registry,hero,(Func<uint,ActorView?>)(id=>fixture.ResolveReceipt(id,1)));
  Check((string)type.GetProperty("Diagnostic",I)!.GetValue(motion)! =="verified_source_NEW_receipt_timing","original_unarmed_data_loaded");
  var rows=fixture.Registry.Candidates.Keys.Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",1,100,100)).ToArray();
  fixture.View.ApplyAll31CombatSnapshot(1,rows);
  long revision=0;
  foreach(int hp in new[]{75,0})
  {
   var before=rows.Single(r=>r.EntityId==targetId);long seq=++revision;string checkpoint=new string(hp==0?'c':'b',64);
   var request=new NewConfiguredAll31Attack(1,seq,fixture.Registry.MapId,1,1,targetId,1,before.TargetRevision);
   Call("Issued",scope,request,before,seq-1);
   Call("AcceptedResult",scope,new NewConfiguredAll31AttackResult(1,seq,fixture.Registry.MapId,1,1,"Committed",instance,seq,checkpoint));
   rows=rows.Select(r=>r.EntityId==targetId?r with{Hp=hp,TargetRevision=r.TargetRevision+1}:r).ToArray();
   fixture.View.ApplyAll31CombatSnapshot(1,rows); // simulated authoritative input; no TCP claim
   var snapshot=new NewConfiguredAll31HealthSnapshot(1,fixture.Registry.MapId,fixture.Registry.RuntimeMapId,1,1,instance,seq,NewConfiguredAll31CombatProtocol.RegistrySha256,fixture.Registry.SubsetSha256,checkpoint,rows);
   var bar=typeof(ActorView).GetField("_overheadHealth",I)!.GetValue(target)!;
   string Health(){var state=bar.GetType().GetProperty("State",I)!.GetValue(bar)!;return JsonSerializer.Serialize(new[]{"EntityId","Generation","Revision","Hp","MaxHp"}.ToDictionary(k=>k,k=>state.GetType().GetProperty(k,I)!.GetValue(state)));}
   var healthBefore=Health();var pose=target.Transform;bool dead=target.Dead,visible=target.Visible;
   Call("AcceptedHealth",scope,snapshot);
   string prefix=hp==0?"death":"hurt";
   Check(BoundTracks()==123,prefix+":actual_original_hero_123_tracks");
   var sampler=(Node?)HeroField("_newWorldUnarmed");Check(sampler is not null&&GodotObject.IsInstanceValid(sampler)&&sampler.IsInsideTree(),prefix+":actual_source_sampler_owner");
   Check(target.Transform==pose&&target.Dead==dead&&target.Visible==visible&&Health()==healthBefore,prefix+":visual_call_preserves_target_state");
   Check((string)type.GetProperty("Diagnostic",I)!.GetValue(motion)! =="original_act_k1_m1_123tracks_server_receipt_NEW_timing; verified_static_receipt_no_target_animation",prefix+":hero_strike_without_static_clip");
   if(hp==0)Check(target.Dead&&!target.Visible&&fixture.ResolveReceipt(targetId,1)==target,"death_anchor_stays_hidden_and_resolvable");
   var realSampler=(ZhanmoSourceAnimation)sampler!;var paths=realSampler.Data!.Tracks.Select(t=>t.Path).Distinct().OrderBy(x=>x).ToArray();
   string ActualPose()=>string.Join("|",paths.Select(path=>realSampler.ReadBoundPose(path)?.ToString()??"MISSING"));
   string beforeAnimation=ActualPose();
   await parent.ToSignal(parent.GetTree().CreateTimer(.08),SceneTreeTimer.SignalName.Timeout);
   Check(realSampler.Age>0&&!realSampler.Finished,prefix+":actual_engine_source_time_advances");
   Check(!beforeAnimation.Contains("MISSING")&&!ActualPose().Contains("MISSING")&&ActualPose()!=beforeAnimation,prefix+":actual_original_hero_pose_changes");
   Call("AcceptedHealth",scope,snapshot);Check(ReferenceEquals(sampler,HeroField("_newWorldUnarmed")),prefix+":same_snapshot_does_not_replay");
  }
  var deadRow=rows.Single(r=>r.EntityId==targetId);
  var duplicate=new MotionCue(scope,2,2,new string('c',64),targetId,1,deadRow.LifeId,0,true);
  bool Direct(MotionScope s,MotionCue cue,NewConfiguredAll31HealthRow row)=>(bool)typeof(ActorView).GetMethod("AcceptConfiguredStaticReceipt",I)!.Invoke(target,new object[]{s,cue,row})!;
  Check(!Direct(scope,duplicate,deadRow),"duplicate_static_receipt_rejected");
  Check(!Direct(scope,duplicate with{RequestSequence=3,Generation=2},deadRow),"old_life_receipt_rejected");
  Check(!Direct(scope,duplicate with{RequestSequence=3,Scope=scope with{MapEpoch=2}},deadRow),"mismatched_scope_receipt_rejected");
  var foreign=scope with{MapId=999,RuntimeMapId=1000999};Check(!Direct(foreign,duplicate with{RequestSequence=3,Scope=foreign},deadRow),"foreign_source_map_receipt_rejected");
  Call("Clear");motion.Free();hero.Free();return checks;
 }
}
