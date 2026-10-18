using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Actual original actor, weapon, curves and Ogg; supplied receipts are synthetic.
// No Host/MP settlement or full map GUI is claimed by this finite node check.
public partial class TumoDemoPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);_checks++;GD.Print("PASS TUMO_PRESENTATION "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);
            actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            Check(actor.SourceMeshCount==4&&actor.CurrentClip=="idle","original_male_actor_loaded");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);actor._Process(.01);
            var attachment=Nodes(actor).OfType<Node3D>().Single(n=>n.Name.ToString()=="ServerEquippedWeapon");
            Check(actor.EquippedAppearanceAttachmentCount==1&&ReferenceEquals(attachment.GetParent(),actor.ResolveSourceSocket("$youshou"))&&attachment.Transform==Transform3D.Identity,"real1001_model3009_original_right_hand");
            var data=TumoPresentationProfile.Load();
            Check(data.Tracks.Count==123&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==976&&data.PlaybackDurationSeconds==1&&Math.Abs(data.SourceKeyExtent-.9333334)<1e-8,"original1038_curve_identity_and_endpoints");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,70);
            Check(visual.BindAccepted188(1,identity,actor)&&visual.ActionCount==0&&visual.ChannelSoundCount==0,"accepted188_alone_starts_nothing");
            Check(visual.Observe(1,identity,1,193),"actual193_starts_source_action");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            Check(visual.ActionCount==1&&sampler.BoundTrackCount==123&&actor.CurrentClip==TumoPresentationProfile.ClipName,"actual123_track_binding_no_alias_attack");
            actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip==TumoPresentationProfile.ClipName,"idle_frame_preserves_admitted_source_pose");
            visual.Advance(.4);Check(sampler.Age==.4&&visual.ChannelSoundCount==0,"clock_does_not_invent_Channel_or_Go");
            Check(visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==1&&visual.PlayingSoundCount==1,"actual194_decodes_original_zmdf_once");
            Check(!visual.Observe(1,identity,2,194,666)&&visual.ChannelSoundCount==1,"duplicate194_cannot_replay_audio");
            Check(visual.Observe(1,identity,3,195,266)&&visual.ActionCount==1&&sampler.Age==.4,"actual195_emptyGo_does_not_restart_action");
            visual.Advance(.532);Check(!sampler.Finished&&Math.Abs(sampler.Age-.932)<1e-8,"original_stage_total932ms_does_not_cut_one_second_clip");
            visual.Advance(.048);Check(!sampler.Finished&&Math.Abs(sampler.Age-.98)<1e-8,"source_last_key_hold_survives_extra68ms_adapter");
            var position=actor.Position;float heading=actor.SourceHeadingDegrees;
            visual.Advance(.021);Check(sampler.Finished&&sampler.Completed&&sampler.Age==1&&visual.Active,"natural_source_endpoint_is_not_fabricated197");
            Check(visual.Observe(1,identity,4,197)&&!visual.Active&&visual.PlayingSoundCount==1,"matching197_retires_root_preserves_original_one_shot_tail");
            Check(actor.Position==position&&actor.SourceHeadingDegrees==heading&&!actor.Dead,"Hero197_never_writes_remote_position_or_life");
            var next=identity with{Serial=2,Instance=71};
            Check(visual.BindAccepted188(2,next,actor)&&visual.Observe(2,next,5,193),"next_real_root_can_start");
            var second=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            Check(!visual.Observe(1,identity,6,197)&&!second.Finished,"old197_cannot_retire_new_animation_lease");
            Check(visual.Observe(2,next,7,197,isCanceled:true)&&second.Finished&&!visual.Active,"actual_canceled197_before195_retires_matching_action");
            var third=next with{Serial=3,Instance=72};
            Check(visual.BindAccepted188(3,third,actor)&&visual.Observe(3,third,8,193),"third_root_admitted_for_scope_retirement");
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(a=>a.Finished),"explicit_scope_retirement_clears_action_and_audio");
            Check(!visual.Observe(3,third,9,194,666)&&visual.ChannelSoundCount==1,"retired_scope_cannot_replay_late_audio");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS TUMO_PRESENTATION {_checks}");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL TUMO_PRESENTATION "+e);GetTree().Quit(1);}
    }
}
