using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
// Opt-in only. Caller must pass existing combat model's admitted complete snapshots, never raw wire pages.
internal sealed partial class NewWorldSourceMotionPresentation:Node
{
 private readonly NewWorldCombatMotionState state=new();
 private NewWorldCombatMotionScope? scope;private ActorView? hero;private Func<uint,ActorView?>? resolve;
 private readonly Dictionary<uint,(ActorView Actor,long Generation)> active=new();private UnarmedSourceData? unarmed;
 internal string Diagnostic{get;private set;}="disabled";
 internal void Bind(NewWorldCombatMotionScope value,ActorView localHero,Func<uint,ActorView?> targetResolver)
 {Clear();state.Bind(value);scope=value;hero=localHero;resolve=targetResolver;try{unarmed=NewWorldSourceMotionAssets.LoadUnarmed();Diagnostic="verified_source_ready_NEW_receipt_timing";}catch(Exception e){Diagnostic="fallback_unarmed_resource_"+e.GetType().Name;}}
 internal bool Issued(NewWorldCombatMotionScope current,NewConfiguredCombatAttack request,NewConfiguredCombatHealthRow before,long revision){if(scope!=current){Clear();return false;}return state.ObserveIssued(current,request,before,revision);}
 internal bool AcceptedResult(NewWorldCombatMotionScope current,NewConfiguredCombatResult result){if(scope!=current){Clear();return false;}return state.ObserveResult(current,result);}
 internal void AcceptedFullHealth(NewWorldCombatMotionScope current,long revision,IReadOnlyCollection<NewConfiguredCombatHealthRow> rows)
 {
 if(scope!=current){Clear();return;}
 // Independent respawn snapshots cancel old visual owners; they never create an attack animation.
 foreach(var pair in active.ToArray())if(rows.FirstOrDefault(r=>r.EntityId==pair.Key) is not{} row||row.Generation!=pair.Value.Generation){CancelActor(pair.Value.Actor);active.Remove(pair.Key);}
 var cue=state.ObserveCompleteHealth(current,revision,rows);if(cue is null)return;
 try{
 string heroStatus="fallback_unarmed_resource_or_actor_unavailable";
 if(hero is{} h&&GodotObject.IsInstanceValid(h)&&unarmed is not null){h.PlayNewWorldUnarmedReceipt(unarmed,cue);heroStatus=h.NewWorldSourceMotionDiagnostic;}
 var target=resolve?.Invoke(cue.TargetEntityId);
 if(target is null||!GodotObject.IsInstanceValid(target)){Diagnostic=heroStatus+"; fallback_target_absent";return;}
 if(target.PlayNewWorldTargetReceipt(cue))active[cue.TargetEntityId]=(target,cue.TargetGeneration);
 Diagnostic=heroStatus+"; "+target.NewWorldSourceMotionDiagnostic;
 }catch(Exception e){Diagnostic="fallback_source_playback_"+e.GetType().Name;}
 }
 // Call BEFORE moving/another UI action, map/profile change, disconnect, or actor replacement.
 internal void Cancel(){state.Cancel();CancelActor(hero);foreach(var v in active.Values)CancelActor(v.Actor);active.Clear();}
 internal void Clear(){Cancel();state.Clear();scope=null;hero=null;resolve=null;unarmed=null;Diagnostic="cleared";}
 private static void CancelActor(ActorView? a){if(a is not null&&GodotObject.IsInstanceValid(a)&&!a.IsQueuedForDeletion())a.CancelNewWorldSourceMotion();}
 public override void _Process(double delta)
 {if(scope is null)return;if(hero is null||!GodotObject.IsInstanceValid(hero)||hero.IsQueuedForDeletion()||!hero.IsInsideTree()){Clear();return;}hero.TickNewWorldSourceMotion(delta);foreach(var v in active.Values.ToArray())if(GodotObject.IsInstanceValid(v.Actor)&&!v.Actor.IsQueuedForDeletion())v.Actor.TickNewWorldSourceMotion(delta);}
 public override void _ExitTree()=>Clear();
}
