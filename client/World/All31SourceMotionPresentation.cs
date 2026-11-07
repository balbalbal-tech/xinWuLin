using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
internal sealed partial class All31SourceMotionPresentation:Node
{
 private readonly All31MotionState state=new();private MotionScope? scope;private ActorView? hero;private Func<uint,ActorView?>? resolve;private UnarmedSourceData? unarmed;
 private readonly Dictionary<uint,(ActorView Actor,long Generation)> active=new();
 private readonly HashSet<uint> ordinaryWulaiDeaths=new();
 internal string Diagnostic{get;private set;}="disabled";
 internal void Bind(MotionScope s,NewAll31ClientMapRegistry registry,ActorView h,Func<uint,ActorView?> resolver)
 {Clear();foreach(var row in registry.Candidates.Values)if(row.PrototypeId==1183&&row.ModelId==4058)ordinaryWulaiDeaths.Add(row.EntityId);state.Bind(s,registry);scope=s;hero=h;resolve=resolver;try{unarmed=NewWorldSourceMotionAssets.LoadUnarmed();Diagnostic="verified_source_NEW_receipt_timing";}catch(Exception e){Diagnostic="fallback_unarmed_resource_"+e.GetType().Name;}}
 internal void Issued(MotionScope s,NewConfiguredAll31Attack q,NewConfiguredAll31HealthRow before,long rev)=>state.Issued(s,q,before,rev);
 internal void AcceptedResult(MotionScope s,NewConfiguredAll31AttackResult result)=>state.AdmittedResult(s,result);
 internal void AcceptedHealth(MotionScope s,NewConfiguredAll31HealthSnapshot snapshot)
 {
  if(scope!=s){Clear();return;}
  // Only called after existing gameplay model has admitted full hash/source scope and applied server HP.
  foreach(var p in active.ToArray())
  {var row=snapshot.Rows.SingleOrDefault(r=>r.EntityId==p.Key);if(row is null||row.Generation!=p.Value.Generation||!Valid(p.Value.Actor)){CancelActor(p.Value.Actor);active.Remove(p.Key);}else p.Value.Actor.ReconcileAll31SourceMotion(s,row);}
  var cue=state.AdmittedSnapshot(s,snapshot);if(cue is null)return;
  var target=resolve?.Invoke(cue.EntityId);if(!Valid(target)){Diagnostic="fallback_verified_target_absent";return;}
  try
  {
   bool staticTarget=target!.HasConfiguredStaticSourceBody();
   if(!cue.Miss&&staticTarget&&!target.AcceptConfiguredStaticReceipt(s,cue,snapshot.Rows.Single(r=>r.EntityId==cue.EntityId)))
   {Diagnostic="fallback_static_receipt_scope_or_life";return;}
   var oldCue=new NewWorldCombatMotionCue(new(s.ConnectionGeneration,s.MapEpoch,s.InstanceId),cue.RequestSequence,cue.CombatRevision,cue.EntityId,cue.Generation,snapshot.Rows.Single(r=>r.EntityId==cue.EntityId).TargetRevision,cue.ServerHp,cue.Miss?NewWorldCombatTargetMotion.None:cue.Death?NewWorldCombatTargetMotion.Death:NewWorldCombatTargetMotion.Hurt);
   if(Valid(hero)&&unarmed is not null)
   {if(hero!.GetParent() is Node3D parent)hero.FacePoint(parent.ToLocal(target!.GlobalPosition));hero.PlayNewWorldUnarmedReceipt(unarmed,oldCue);hero.RecordAll31SourceMotionScope(cue);}
   if(cue.Miss){Diagnostic="NEW_committed_miss_hero_only_no_target_hurt";return;}
   if(staticTarget){Diagnostic=(hero?.NewWorldSourceMotionDiagnostic??"fallback_hero_absent")+"; "+target!.All31SourceMotionDiagnostic;return;}
   if(target!.PlayAll31TargetReceipt(cue))active[cue.EntityId]=(target,cue.Generation);
   Diagnostic=(hero?.NewWorldSourceMotionDiagnostic??"fallback_hero_absent")+"; "+target.All31SourceMotionDiagnostic;
  }catch(Exception e){Diagnostic="fallback_source_playback_"+e.GetType().Name;CancelCore(true);}
 }
 private static bool Valid(ActorView? a)=>a is not null&&GodotObject.IsInstanceValid(a)&&!a.IsQueuedForDeletion()&&a.IsInsideTree();
 private static void CancelActor(ActorView? a){if(Valid(a))a!.CancelAll31SourceMotion();}
 internal void Cancel()=>CancelCore(false);
 // User interaction cancels pending/hero/hurt, not an already admitted exact
 // original death. Scope teardown and playback errors still force retirement.
 private void CancelCore(bool force)
 {
  state.Cancel();if(Valid(hero))hero!.CancelNewWorldSourceMotion();
  foreach(var pair in active.ToArray())
  {
   var value=pair.Value;
   if(!force&&scope is not null&&ordinaryWulaiDeaths.Contains(pair.Key)&&Valid(value.Actor)&&value.Actor.RetainAll31DeathForInteraction(1183,4058,scope,value.Generation))continue;
   CancelActor(value.Actor);active.Remove(pair.Key);
  }
 }
 internal void Clear(){CancelCore(true);ordinaryWulaiDeaths.Clear();state.Clear();scope=null;hero=null;resolve=null;unarmed=null;Diagnostic="cleared";}
 public override void _Process(double delta)
 {if(scope is null)return;if(!Valid(hero)){Clear();return;}hero!.TickNewWorldSourceMotion(delta);foreach(var p in active.ToArray()){if(!Valid(p.Value.Actor)){active.Remove(p.Key);continue;}p.Value.Actor.TickAll31SourceMotion();}}
 public override void _ExitTree()=>Clear();
}
