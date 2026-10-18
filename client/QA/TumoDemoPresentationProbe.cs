using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual.Wubu;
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
            var tumo=new MobileBladeActionDefinition{DefinitionId=MobileBladeActionContract.TumoDefinitionId,ConfigurationDigest=new string('a',64),SourceSkillId=2359,DisplaySkillId=1038,Level=1,ManaCost=1,ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=266,NormalStopMilliseconds=1000};
            var wubu=tumo with{DefinitionId=MobileBladeActionContract.WubuDefinitionId,ConfigurationDigest=new string('b',64),SourceSkillId=2360,DisplaySkillId=11027,ChannelMilliseconds=500,CastMilliseconds=500};
            var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,70,tumo);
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
            var wubuSource=WubuPresentationProfile.Load();
            Check(wubuSource.Tracks.Count==123&&wubuSource.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==922&&wubuSource.PlaybackDurationSeconds==1,"original11027_123tracks922keys_one_second");
            var third=next with{Serial=3,Instance=72,Definition=wubu};
            Check(visual.BindAccepted188(3,third,actor)&&visual.Observe(3,third,8,193),"same_executor_explicit_wubu_root");
            var thirdSampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
            Check(thirdSampler.BoundTrackCount==123&&actor.CurrentClip==WubuPresentationProfile.ClipName,"actual11027_original_clip_not1038_alias");
            Check(!visual.Observe(3,third with{Definition=tumo},9,197,isCanceled:true)&&!thirdSampler.Finished,"same_serial_different_definition_cannot_stop_wubu");
            Check(!visual.Observe(3,third,9,194,666)&&visual.ChannelSoundCount==1,"wubu_rejects_tumo_channel_duration");
            Check(visual.Observe(3,third,9,194,500)&&visual.ChannelSoundCount==2,"wubu_actual194_original_zmdf_once");
            visual.Advance(.5);
            Check(visual.Observe(3,third,10,195,500)&&visual.ActionCount==3&&thirdSampler.Age==.5,"wubu_actual195_never_restarts_or_invokes_legacy_hit");
            Check(!Nodes(actor).Concat(Nodes(visual)).Any(n=>n.GetType().Name is "WubuHitEffect" or "WubuHitTimeline"),"demo_never_instantiates_legacy_wubu_hit_nodes");
            visual.Advance(.5);
            Check(thirdSampler.Finished&&thirdSampler.Completed&&thirdSampler.Age==1&&visual.Active,"wubu_original_endpoint_does_not_invent197");
            Check(visual.Observe(3,third,11,197)&&!visual.Active,"wubu_exact197_retires_same_executor");
            var fourth=third with{Serial=4,Instance=73};
            Check(visual.BindAccepted188(4,fourth,actor)&&visual.Observe(4,fourth,12,193),"fourth_root_admitted_for_scope_retirement");
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0&&Nodes(actor).OfType<ZhanmoSourceAnimation>().All(a=>a.Finished),"explicit_scope_retirement_clears_action_and_audio");
            Check(!visual.Observe(4,fourth,13,194,500)&&visual.ChannelSoundCount==2,"retired_scope_cannot_replay_late_audio");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS TUMO_PRESENTATION {_checks}");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL TUMO_PRESENTATION "+e);GetTree().Quit(1);}
    }
}
