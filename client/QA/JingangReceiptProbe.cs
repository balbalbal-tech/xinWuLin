using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Jingang;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;

// Synthetic admitted receipt fixtures on actual source actors. Not a registered
// ordinary skill, cost owner, TCP or real 176 authority test.
public partial class JingangReceiptProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS JINGANG_RECEIPT "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
            Check(actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0&&target.SourceMeshCount>0,"actual_source_actor_glove_identity_and_NPC");
            foreach(var origin in new[]{JingangReceiptOrigin.Owner188,JingangReceiptOrigin.Observer2964})
            {
                var v=new JingangReceiptPresentation{AutomaticAdvance=false};AddChild(v);var session=new object();var scope=new object();var creation=new object();bool current=true;
                JingangVisualIdentity Id(long seq)=>new(session,scope,creation,JingangReceiptPresentation.CandidateDefinitionId,2376,11065,42,28732,seq,(uint)(99+seq));
                bool Bind(JingangVisualIdentity id)=>origin==JingangReceiptOrigin.Owner188?v.BindAccepted188(id,actor,()=>current):v.BindObserver2964(id,actor,()=>current);
                string P(string label)=>origin+"_"+label;
                var one=Id(1);
                Check(!Bind(one with{SourceSkill=2374})&&!Bind(one with{DisplaySkill=11063})&&!Bind(one with{DefinitionId="gs2374-mobile11063-l1-root-primary-v1"}),P("foreign_typed_identity_rejected"));
                Check(Bind(one)&&v.Origin==origin&&v.ActionCount==0,P("accepted_entry_no_predicted_action"));
                Check(!Bind(one),P("duplicate_accept_not_rebound"));
                Check(!v.ObserveStage(one,1,194)&&!v.ObserveStage(one,1,195)&&!v.ObserveStage(one,1,197),P("out_of_order_stages_rejected"));
                Check(!v.ObserveCommitted176(new(one,1,1,3,true,140,true),target),P("176_before_stages_rejected"));
                Check(v.ObserveStage(one,1,193)&&v.ActionCount==1&&v.ActionForInspection is{BoundTrackCount:123},P("193_exact_original3002_action"));
                Check(!v.ObserveStage(one,1,193),P("duplicate193_no_second_action"));
                v.Advance(.266);Check(v.ConfirmedPrimaryCount==0&&v.HitVisualCount==0&&v.SoundCount==0,P("266_no_local_primary_or_missile_sound"));
                Check(v.ObserveStage(one,2,194)&&v.ObserveStage(one,3,195),P("194_195_empty_source_slots_not_Cleanup"));
                Check(!v.ObserveCommitted176(new(one,4,1,2,true,140,true),target),P("Cast2_cannot_masquerade_as_Cleanup3"));
                Check(!v.ObserveCommitted176(new(one,4,2,3,true,140,true),target),P("ordinal2_rejected"));
                Check(!v.ObserveCommitted176(new(one,4,1,3,true,140,false),target),P("nonNPC_receipt_rejected"));
                Check(!v.ObserveCommitted176(new(one,4,1,3,false,140,true),target),P("miss_nonzero_damage_rejected"));
                Check(!v.ObserveCommitted176(new(one with{TargetCreation=new object()},4,1,3,true,140,true),target),P("wrong_target_creation_rejected"));
                Check(!v.ObserveCommitted176(new(one with{Session=new object()},4,1,3,true,140,true),target),P("wrong_session_rejected"));
                v.Advance(.6);Check(v.ConfirmedPrimaryCount==0&&v.Active,P("866_elapsed_not_authoritative_damage"));
                Check(v.ObserveCommitted176(new(one,4,1,3,true,140,true),target)&&v.ConfirmedPrimaryCount==1&&v.PositivePrimaryCount==1,P("confirmed_primary_consumed_without_invented_hit"));
                Check(v.HitVisualCount==0&&v.SoundCount==0&&!Nodes(v).OfType<AudioStreamPlayer>().Any()&&!Nodes(v).OfType<MeshInstance3D>().Any(),P("source_empty_Hit_no_borrowed_Luohan_or_fhqgA"));
                Check(!v.ObserveCommitted176(new(one,5,1,3,true,140,true),target)&&v.ConfirmedPrimaryCount==1,P("duplicate176_no_second_primary"));
                Check(v.ObserveStage(one,5,197)&&!v.Active&&actor.CurrentClip=="idle",P("197_stops_source_action"));
                var two=Id(2);Check(Bind(two)&&v.ObserveStage(two,1,193)&&v.ObserveStage(two,2,194)&&v.ObserveStage(two,3,195),P("new_cast_independent_action"));
                Check(v.ObserveCommitted176(new(two,4,1,3,false,0,true),target)&&v.ConfirmedPrimaryCount==2&&v.PositivePrimaryCount==1,P("legal_miss_consumed_silently"));
                Check(!v.ObserveCommitted176(new(two,5,1,3,true,140,true),target),P("miss_never_reinterpreted_as_hit"));
                Check(v.ObserveStage(two,5,197),P("miss_end"));
                var three=Id(3);Check(Bind(three)&&v.ObserveStage(three,1,193),P("cancel_fixture_action"));
                v.Advance(.2);Check(v.ObserveStage(three,2,197,true)&&!v.Active&&actor.CurrentClip=="idle",P("cancel_before_cast266"));
                Check(!v.ObserveStage(three,3,194)&&!v.ObserveCommitted176(new(three,4,1,3,true,140,true),target),P("cancel_rejects_late_stage_and_primary"));
                var four=Id(4);Check(Bind(four)&&v.ObserveStage(four,1,193)&&v.ObserveStage(four,2,194)&&v.ObserveStage(four,3,195),P("late_cancel_fixture"));
                v.Advance(.7);Check(v.ObserveStage(four,4,197,true)&&!v.Active&&actor.CurrentClip=="idle",P("cancel_between_cast_and_cleanup"));
                var five=Id(5);Check(Bind(five)&&v.ObserveStage(five,1,193)&&v.ObserveStage(five,2,194)&&v.ObserveStage(five,3,195),P("lethal_receipt_fixture"));
                target.UpdateState(Vector3.Zero,false,true,true);
                Check(v.ObserveCommitted176(new(five,4,1,3,true,3,true),target)&&target.Dead,P("already_projected_lethal_same_creation_receipt_admitted"));
                Check(v.ObserveStage(five,5,197),P("lethal_end"));target.UpdateState(Vector3.Zero,false,false,true);
                var six=Id(6);Check(Bind(six)&&v.ObserveStage(six,1,193),P("generation_fixture"));
                current=false;v.Advance(.01);Check(!v.Active&&actor.CurrentClip=="idle",P("target_rebirth_retires_action"));
                Check(!v.ObserveStage(six,2,194)&&!Bind(six),P("old_generation_cannot_resume"));current=true;
                var seven=Id(7);Check(Bind(seven)&&v.ObserveStage(seven,1,193)&&v.ObserveStage(seven,2,194)&&v.ObserveStage(seven,3,195),P("natural_tail_fixture"));
                int before=v.ConfirmedPrimaryCount;v.Advance(1.2);Check(v.Active&&v.ConfirmedPrimaryCount==before&&actor.CurrentClip=="idle",P("natural_animation_end_not_server_stage_or_damage"));
                v.Retire();Check(!v.Active&&!Bind(seven)&&!v.ObserveStage(seven,4,197),P("scope_retirement_highwater_rejects_old_receipts"));
                var eight=Id(8);Check(Bind(eight)&&v.ObserveStage(eight,1,193),P("caster_death_fixture"));
                actor.UpdateState(Vector3.Zero,false,true,true);v.Advance(.01);Check(!v.Active&&actor.Dead,P("caster_death_retires_action"));actor.UpdateState(Vector3.Zero,false,false,true);
                v.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            actor.QueueFree();target.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"original_model_cache_cleanup");
            GD.Print("JINGANG_RECEIPT_PASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("JINGANG_RECEIPT_FAIL "+e);GetTree().Quit(1);}
    }
}
