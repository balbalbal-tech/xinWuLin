using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using static Jianxia2.Client.QA.WenshuReceiptFixture;

namespace Jianxia2.Client.QA;

// Standalone real native actors + synthetic complete Saved records. This does not
// exercise the production adapter, network transport, AdventureView, or a real map.
public partial class WenshuReceiptOwnershipProbe:Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string label)
    {if(!value)throw new InvalidOperationException(label);_checks.Add(label);GD.Print("PASS WENSHU_OWNERSHIP "+label);}
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;bool passed=false;string? error=null;
        var roots=new List<Node>();var cleanupErrors=new List<string>();var observations=new List<object>();
        async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        ActorView Actor(uint id,string model,Node? parent=null)
        {
            var a=new ActorView();(parent??this).AddChild(a);roots.Add(a);
            a.Initialize(id,"",model,Colors.White,true);a.UpdateState(Vector3.Zero,false,false,true);a.ProcessMode=ProcessModeEnum.Disabled;return a;
        }
        WenshuUnityVisuals Controller(Node? parent=null)
        {var v=new WenshuUnityVisuals{AutomaticAdvance=false};(parent??this).AddChild(v);roots.Add(v);return v;}
        WenshuSourceAnimation Sampler(ActorView actor)
        {var s=new WenshuSourceAnimation{AutomaticAdvance=false};actor.AddChild(s);roots.Add(s);return s;}
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);
            var sorter=new SourceRenderOrder();AddChild(sorter);roots.Add(sorter);
            var data=WenshuSourceData.Load();var caster=Actor(10,TrainingAssets.Model);var rabbit=Actor(105001,NoviceHuntingAssets.Model);
            var v1=Controller();var firstRead=Fresh(false);
            Check(!firstRead.TryConsume(binding,Reply(),Command(),out _)&&firstRead.Watermark==4&&v1.ChantCount==0,"initial_saved_state_advances_without_native_chant");
            var readRecovered=Fresh();Check(readRecovered.ObserveSnapshot(binding,Reply().State!)&&!readRecovered.TryConsume(binding,Reply(),Command(),out _)&&v1.ActiveNodeCount==0,"recovered_saved_result_does_not_spawn_native_nodes");

            var hitGate=Fresh();var hitReply=Reply();
            Check(hitGate.TryConsume(binding,hitReply,Command(),out var hit)&&hit.SkillId==39,"complete_saved39_hit_is_admitted");
            Check(v1.Begin(1,caster,rabbit)&&v1.LogicalOwner==1&&v1.AnimationLeaseForInspection>0&&v1.ActiveNodeCount==1,"first_logical_owner_reserves_real_actor_lease");
            var firstSampler=v1.AnimationForInspection!;long firstLease=v1.AnimationLeaseForInspection;
            Check(firstSampler.BoundTrackCount==123&&caster.CurrentClip==WenshuSourceData.ClipName,"admitted_hit_binds_original123_tracks");
            Check(hit.Events.Any(e=>e.Kind=="Hurt")&&v1.ShowImpact(1)&&v1.ActiveNodeCount==2,"saved_hurt_starts_one_original_target_effect");
            Check(!hitGate.TryConsume(binding,hitReply,Command(),out _)&&!v1.ShowImpact(1)&&v1.ChantCount==1&&v1.ImpactCount==1,"duplicate_receipt_and_impact_do_not_replay");
            Check(v1.RetireChant(1)&&firstSampler.Finished&&v1.Active&&v1.ActiveNodeCount==1,"chant_only_retirement_keeps_confirmed_impact");
            Check(!v1.RetireChant(1)&&!v1.RetireChant(999)&&v1.ImpactCount==1,"chant_retirement_is_exact_and_idempotent");
            Check(v1.Advance(1,.06)&&v1.ImpactForInspection!.VisibleCount==4,"confirmed_impact_advances_after_chant_retirement");
            Check(v1.Retire(1)&&v1.ActiveNodeCount==0&&!v1.Active,"full_retirement_clears_both_components");await Frames();

            // A new controller's local ordinal starts again at one on the SAME actor.
            var v2=Controller();Check(v2.Begin(1,caster,rabbit)&&v2.AnimationLeaseForInspection>firstLease,"new_controller_same_actor_allocates_higher_lease");
            var secondSampler=v2.AnimationForInspection!;long secondLease=v2.AnimationLeaseForInspection;
            firstSampler.Stop();firstSampler.Advance(.1);v1.RetireChant(1);v1.Advance(1,.1);
            Check(!secondSampler.Finished&&caster.CurrentClip==WenshuSourceData.ClipName,"old_controller_callbacks_cannot_restore_idle_over_new_lease");
            Check(!v2.Begin(1,caster,rabbit)&&v2.AnimationLeaseForInspection==secondLease,"duplicate_local_owner_does_not_consume_actor_lease");
            var v3=Controller();Check(v3.Begin(1,caster,rabbit)&&v3.AnimationLeaseForInspection>secondLease&&secondSampler.Finished,"new_owner_preempts_exact_previous_sampler");
            secondSampler.Stop();secondSampler.Advance(.1);v2.Retire(1);
            Check(!v3.AnimationForInspection!.Finished&&caster.CurrentClip==WenshuSourceData.ClipName,"preempted_owner_stop_cannot_override_new_owner");
            v1.QueueFree();v2.QueueFree();await Frames();
            Check(!v1.Begin(2,caster,rabbit)&&!v2.RetireChant(1)&&v1.ActiveNodeCount==0&&v2.ActiveNodeCount==0,"freed_old_controllers_fail_closed");
            Check(v3.Retire(1),"preemption_fixture_retires_latest_owner");await Frames();

            var missed=Fresh();Check(missed.TryConsume(binding,Reply(miss:true),Command(),out var miss)&&!miss.Events.Any(e=>e.Kind=="Hurt"),"saved39_miss_contains_no_impact_permission");
            var missVisual=Controller();Check(missVisual.Begin(1,caster,rabbit)&&missVisual.ActiveNodeCount==1&&missVisual.ImpactCount==0,"miss_dispatch_has_only_original_caster_animation");
            missVisual.Advance(1,1);await Frames();
            Check(missVisual.ActiveNodeCount==0&&missVisual.ImpactCount==0&&caster.CurrentClip=="idle","miss_chant_finishes_without_delayed_impact");

            var deathGate=Fresh();Check(deathGate.TryConsume(binding,Reply(playerDeath:true),Command(),out var playerDeath)&&playerDeath.Events.Any(e=>e.Kind=="PlayerDeath"&&e.PlayerHpAfter==0),"saved39_player_death_group_is_admitted");
            var deathVisual=Controller();Check(deathVisual.Begin(1,caster,rabbit),"player_death_receipt_initializes_current_chant");
            var dyingSampler=deathVisual.AnimationForInspection!;
            Check(deathVisual.RetireChant(1)&&deathVisual.Active&&deathVisual.ShowImpact(1),"receipt_chant_stop_preserves_same_receipt_target_impact_admission");
            caster.ReconcileActiveSkillLife(true);deathVisual.Advance(1,.06);
            Check(dyingSampler.Finished&&caster.Dead&&caster.CurrentClip=="death"&&deathVisual.ImpactForInspection!.VisibleCount==4&&deathVisual.ActiveNodeCount==1,"canonical_caster_death_keeps_confirmed_target_effect");
            dyingSampler.Stop();firstSampler.Stop();secondSampler.Stop();
            Check(caster.CurrentClip=="death"&&!deathVisual.RetireChant(1),"all_old_stops_leave_canonical_death_unchanged");
            Check(!caster.TryReserveWenshuAnimationOwner(out var deadToken)&&deadToken==0,"dead_actor_refuses_new_animation_lease");
            deathVisual.Advance(1,1.44);await Frames();
            Check(deathVisual.ActiveNodeCount==0&&deathVisual.ImpactCount==1,"confirmed_effect_retires_at_existing_one_point5_budget");
            caster.ReconcileActiveSkillLife(false);deathVisual.Retire(1);
            var missDeathGate=Fresh();
            Check(missDeathGate.TryConsume(binding,Reply(miss:true,playerDeath:true),Command(),out var missDeath)&&!missDeath.Events.Any(e=>e.Kind=="Hurt"),"saved_miss_player_death_has_no_target_impact_permission");
            var missDeathVisual=Controller();
            Check(missDeathVisual.Begin(1,caster,rabbit)&&missDeathVisual.RetireChant(1)&&missDeathVisual.ActiveNodeCount==0&&missDeathVisual.ImpactCount==0,"miss_player_death_retires_chant_without_creating_impact");
            missDeathVisual.Retire(1);await Frames();

            var rejectSampler=Sampler(caster);
            Check(!rejectSampler.Initialize(caster,data,long.MaxValue),"unreserved_arbitrary_high_token_is_not_an_actor_lease");rejectSampler.QueueFree();
            bool firstReserved=caster.TryReserveWenshuAnimationOwner(out var reservedOld);
            bool latestReserved=caster.TryReserveWenshuAnimationOwner(out var reservedLatest);
            Check(firstReserved&&latestReserved&&reservedLatest>reservedOld,"actor_reservation_is_strictly_monotonic");
            var staleReservation=Sampler(caster);
            Check(!staleReservation.Initialize(caster,data,reservedOld),"superseded_reservation_cannot_start_animation");staleReservation.QueueFree();
            var reservedSampler=Sampler(caster);
            Check(reservedSampler.Initialize(caster,data,reservedLatest)&&reservedSampler.BoundTrackCount==123,"latest_actor_reserved_token_can_start_once");
            var reusedReservation=Sampler(caster);
            Check(!reusedReservation.Initialize(caster,data,reservedLatest)&&!reservedSampler.Finished,"already_accepted_reservation_cannot_replace_sampler");reusedReservation.QueueFree();
            reservedSampler.Stop();await Frames();
            Check(caster.TryReserveWenshuAnimationOwner(out var failedLease),"reserve_token_for_failed_native_admission");
            caster.ReconcileActiveSkillLife(true);var deadAttempt=Sampler(caster);
            Check(!deadAttempt.Initialize(caster,data,failedLease),"native_admission_failure_consumes_reserved_attempt");deadAttempt.QueueFree();
            caster.ReconcileActiveSkillLife(false);var staleRevival=Sampler(caster);
            Check(!staleRevival.Initialize(caster,data,failedLease),"revived_actor_cannot_reuse_failed_old_lease");staleRevival.QueueFree();
            var afterFailure=Controller();
            Check(afterFailure.Begin(1,caster,rabbit)&&afterFailure.AnimationLeaseForInspection>failedLease,"fresh_controller_uses_new_lease_after_failed_attempt");afterFailure.Retire(1);await Frames();

            foreach(int oldSkill in new[]{35,36})
            {
                var c=Controller();Check(c.Begin(1,caster,rabbit),"leased39_before_existing"+oldSkill);var before=c.AnimationForInspection!;
                if(oldSkill==35)
                {
                    var old=new LuohanSourceAnimation{AutomaticAdvance=false};caster.AddChild(old);roots.Add(old);
                    Check(old.Initialize(caster,LuohanSourceData.Load()),"existing35_preempts_leased39");before.Stop();before.Advance(.1);
                    Check(caster.CurrentClip==LuohanSourceData.ClipName&&!old.Finished,"leased39_stale_stop_preserves35");
                    Check(c.Begin(2,caster,rabbit)&&old.Finished,"new_actor_lease_preempts_existing35");
                }
                else
                {
                    var old=new JiayeSourceAnimation{AutomaticAdvance=false};caster.AddChild(old);roots.Add(old);
                    Check(old.Initialize(caster,JiayeSourceData.Load()),"existing36_preempts_leased39");before.Stop();before.Advance(.1);
                    Check(caster.CurrentClip==JiayeSourceData.ClipName&&!old.Finished,"leased39_stale_stop_preserves36");
                    Check(c.Begin(2,caster,rabbit)&&old.Finished,"new_actor_lease_preempts_existing36");
                }
                Check(c.Retire(2)&&caster.CurrentClip=="idle","cross_skill_latest_owner_retires_"+oldSkill);await Frames();
            }

            var retiredView=new Node3D();AddChild(retiredView);roots.Add(retiredView);
            var oldActor=Actor(20,TrainingAssets.Model,retiredView);var oldRabbit=Actor(105002,NoviceHuntingAssets.Model,retiredView);var oldController=Controller(retiredView);
            Check(oldController.Begin(1,oldActor,oldRabbit)&&oldController.ShowImpact(1),"retired_view_has_current_owned_animation_and_effect");
            var retiredSampler=oldController.AnimationForInspection!;var retiredImpact=oldController.ImpactForInspection!;
            long retiredLease=oldController.AnimationLeaseForInspection;retiredView.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(oldActor)&&!GodotObject.IsInstanceValid(oldController)&&retiredSampler.Finished&&retiredImpact.Finished,"view_exit_retires_actual_native_owners");
            var freshView=new Node3D();AddChild(freshView);roots.Add(freshView);
            var newActor=Actor(20,TrainingAssets.Model,freshView);var newRabbit=Actor(105002,NoviceHuntingAssets.Model,freshView);var newController=Controller(freshView);
            Check(newController.Begin(1,newActor,newRabbit)&&newController.AnimationLeaseForInspection==1&&retiredLease==1,"new_actor_same_entity_id_has_independent_instance_lease");
            retiredSampler.Stop();retiredSampler.Advance(.2);retiredImpact.Advance(1,.2);oldController.RetireChant(1);
            Check(!newController.AnimationForInspection!.Finished&&newActor.CurrentClip==WenshuSourceData.ClipName,"old_actor_same_id_callbacks_cannot_touch_new_instance");
            newActor.ReconcileActiveSkillLife(true);newController.Advance(1,0);retiredSampler.Stop();
            Check(newActor.CurrentClip=="death"&&newController.AnimationForInspection is null,"retired_actor_stop_cannot_restore_idle_over_new_actor_death");
            observations.Add(new{firstLease,secondLease,retiredLease,newActorLease=newController.AnimationLeaseForInspection,sourceTracks=123,syntheticSaved=true});
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try
            {
                foreach(var n in roots)if(GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion())n.QueueFree();
                await Frames();Check(roots.All(n=>!GodotObject.IsInstanceValid(n)),"fixture_native_roots_freed_before_result");
            }
            catch(Exception e){passed=false;cleanupErrors.Add(e.ToString());error??="cleanup:"+e;}
            var result=JsonSerializer.Serialize(new{passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,producer,observations,
                scope="synthetic-Saved-receipts-and-native-actor-lease-controller-seam",realHost=false,productionAdapterExercised=false,screenRenderedPixels=false,
                originalComboRageRestored=false,naturalWallClockObserved=false},new JsonSerializerOptions{WriteIndented=true});
            string output=System.Environment.GetEnvironmentVariable("JIANXIA_WENSHU_RECEIPT_OWNERSHIP_QA_OUTPUT")??"";
            if(output.Length>0){Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"result.json"),result);}
            GD.Print(result);if(!passed)GD.Print("FAIL WENSHU_OWNERSHIP "+error);GetTree().Quit(passed?0:1);
        }
    }
}
