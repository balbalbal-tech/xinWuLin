using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Actual ordinary presentation owner with synthetic already-admitted receipts.
// Separate actual TCP tests prove authority. No local stage applies damage.
public partial class MeihuaOrdinaryPresentationProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);_checks++;GD.Print("PASS MEIHUA_ORDINARY_VISUAL "+name);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
            var d=MobileMeihuaRootContract.Definition();
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d)&&d.Requirement is{WeaponType:1005,CostKind:"mp",Amount:1},"exact_real_glove_MP1_definition");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Bind(long owner,bool stages=true)
            {
                visual.Retire();var i=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),d,true);
                if(!visual.BindAccepted188(owner,i,actor))throw new InvalidDataException("bind_fixture");
                if(stages&&(!visual.Observe(owner,i,1,193)||!visual.Observe(owner,i,2,194,133)||!visual.Observe(owner,i,3,195,566)))throw new InvalidDataException("stage_fixture");
                return i;
            }
            var one=Bind(1,false);Check(visual.ActionCount==0&&visual.MeihuaImpactCount==0,"188_no_prediction");
            Check(visual.Observe(1,one,1,193)&&actor.CurrentClip=="skill_sl_3004_m1"&&visual.ActionCount==1,"ordinary193_exact_Meihua_action");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,one,1,193),"123_source_tracks_duplicate193_rejected");
            Check(visual.ReadyStartCount==0&&!Nodes(visual).OfType<MeshInstance3D>().Any(),"source_emptyReady_no_fake_geometry");
            Check(!visual.ObserveConfirmedDamage(1,one,2,2,94,target,()=>true),"176_before195_rejected");
            Check(visual.Observe(1,one,2,194,133)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0,"source_empty_channel_no_fallback_zmdf");
            Check(visual.Observe(1,one,3,195,566)&&visual.ActionCount==1&&visual.MeihuaImpactCount==0,"195_no_replay_or_predicted_hit");
            Check(!visual.ObserveConfirmedDamage(1,one with{TargetCreation=new object()},4,2,94,target,()=>true),"wrong_creation_rejected");
            Check(visual.ObserveConfirmedDamage(1,one,4,2,94,target,()=>true)&&visual.MeihuaImpactCount==1&&visual.MeihuaHitSoundCount==1,"one_positive176_original_Hit_wtq");
            var impact=Nodes(target).OfType<LuohanMeshImpact>().Single(x=>!x.Finished);
            Check(impact.AllocatedParticleCount==8&&impact.ZeroCapacityEmitterCount==1,"exact_shared_original_prefab_not_other_skill_action");
            Check(!visual.ObserveConfirmedDamage(1,one,5,2,94,target,()=>true)&&!visual.ObserveConfirmedDamage(1,one,5,2,94,target,()=>true,2),"duplicate_and_child_ordinal_rejected");
            visual.Advance(.7);Check(visual.Active&&actor.CurrentClip=="skill_sl_3004_m1","source_keytail_not_fake_server_completion");
            Check(visual.Observe(1,one,6,197)&&visual.MeihuaTailCount==1&&!impact.Finished&&actor.CurrentClip=="idle","normal197_keeps_confirmed_tail");
            var zero=Bind(2);int hits=visual.MeihuaImpactCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,94,target,()=>true)&&visual.MeihuaImpactCount==hits,"zero_consumed_no_reinterpretation");
            var miss=Bind(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.MeihuaImpactCount==hits,"miss_no_Hit_or_audio");
            var cancelled=Bind(4);visual.ObserveConfirmedDamage(4,cancelled,4,2,94,target,()=>true);
            Check(visual.Observe(4,cancelled,5,197,isCanceled:true)&&visual.MeihuaTailCount==0&&actor.CurrentClip=="idle","cancel_retires_owned_action_Hit_audio");
            Check(!visual.ObserveConfirmedDamage(4,cancelled,6,2,94,target,()=>true),"late176_after_cancel_rejected");
            var reborn=Bind(5);bool current=true;visual.ObserveConfirmedDamage(5,reborn,4,2,94,target,()=>current);current=false;visual.Advance(0);
            Check(visual.MeihuaTailCount==0,"replaced_target_creation_clears_tail");
            var leave=Bind(6);visual.ObserveConfirmedDamage(6,leave,4,2,94,target,()=>true);RemoveChild(target);
            Check(visual.MeihuaTailCount==0,"target_tree_exit_immediately_clears_tail");target.QueueFree();visual.Retire();
            Check(!visual.Active&&visual.PlayingSoundCount==0&&actor.CurrentClip=="idle","scope_retire_complete");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            // AudioServer releases stopped playback on its mixer tick, not on
            // the render-frame counter. Drain the actual audio tick before exit.
            await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);
            GD.Print("MEIHUA_ORDINARY_PRESENTATION_PASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("MEIHUA_ORDINARY_PRESENTATION_FAIL "+e);GetTree().Quit(1);}
    }
}
