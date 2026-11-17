using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Wuying;
using Jianxia2.Client.SkillVisual.Zhanmo;
using System.Text;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.QA;

// Synthetic authoritative receipts, not a real network or server-scheduler pass.
// Run only after the separate v2 three-ordinal definition is integrated.
public partial class WuyingThreePresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); _checks++; GD.Print("PASS WUYING_THREE_PRESENTATION " + name); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach(Node child in n.GetChildren()) foreach(var x in Nodes(child)) yield return x; }
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private static int AudioCount(Node node,string path)
    {
        using var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,32_768));
        return expected is null?0:Nodes(node).OfType<AudioStreamPlayer>().Count(p=>Live(p)&&p.Stream is not null&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8);
    }
    public override async void _Ready()
    {
        try
        {
            byte[] bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WuyingThreePresentationProfile.ProfilePath,default,1_500_000);
            var source=WuyingThreePresentationProfile.Parse(bytes);
            Check(source.Tracks.Count==123&&source.SourceKeyExtent==.70000005&&source.PlaybackDurationSeconds==1,"v2_same_exact_original_action_not_resampled_for_three_hits");
            var altered=JsonNode.Parse(bytes)!.AsObject();altered["AuthoritativeHitCount"]=1;bool rejected=false;
            try{WuyingThreePresentationProfile.Parse(Encoding.UTF8.GetBytes(altered.ToJsonString()));}catch(InvalidDataException){rejected=true;}
            Check(rejected,"v2_profile_rejects_single_hit_metadata");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
            Check(actor.SourceMeshCount==4&&target.SourceMeshCount>0,"real_original_caster_target_models");
            var spec=MobilePlayerRootBatch2Contract.FindClient(11076)??throw new InvalidDataException("missing_wuying_v2");
            var definition=MobilePlayerRootBatch2Contract.Definition(spec);
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==3&&
                definition.Requirement is{WeaponType:1005,CostKind:"gas",Amount:3},"actual_v2_definition_three_ordinals_Gas3_once");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            int CueCount()=>Nodes(target).OfType<WuyingThreeImpactCue>().Count(n=>Live(n)&&n.RingForInspection is not null);
            TumoDemoVisualIdentity Root(long owner)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),definition,true);
                if(!visual.BindAccepted188(owner,id,actor)||!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194)||!visual.Observe(owner,id,3,195,566))throw new InvalidDataException("root_fixture");
                return id;
            }
            var first=Root(1);var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n=>!n.Finished);
            Check(visual.ActionCount==1&&visual.ChannelSoundCount==1&&visual.DamageSoundCount==0&&sampler.BoundTrackCount==123,"193_action194_wyjA_once_195_no_damage_prediction");
            Check(!visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>true,2)&&visual.DamageSoundCount==0,"ordinal2_before1_rejected");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>true,1)&&visual.DamageSoundCount==1&&CueCount()==1,"ordinal1_positive176_audio_and_temporary_cue_once");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>true,1)&&visual.DamageSoundCount==1&&CueCount()==1,"duplicate1_cannot_replay_cue");
            visual.Advance(.3);
            Check(visual.DamageSoundCount==1,"source300ms_clock_does_not_predict_damage");
            Check(visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>true,2)&&visual.DamageSoundCount==2&&CueCount()==2,"ordinal2_positive176_audio_and_cue_independent");
            Check(!visual.ObserveConfirmedDamage(1,first,6,2,23,target,()=>true,2),"duplicate2_cannot_replay");
            visual.Advance(.3);
            Check(visual.Active&&visual.ActionCount==1&&visual.ChannelSoundCount==1&&!sampler.Finished,"third600ms_survives_cast566_without_action_replay");
            Check(visual.ObserveConfirmedDamage(1,first,6,2,45,target,()=>true,3)&&visual.DamageSoundCount==3&&CueCount()==3&&AudioCount(visual,WuyingPresentationProfile.DamageSoundPath)==3,"ordinal3_positive176_third_original_wyjB_tail_and_temporary_cue_retained");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,45,target,()=>true,3)&&!visual.ObserveConfirmedDamage(1,first,7,2,45,target,()=>true,4),"duplicate3_and_fourth_ordinal_rejected");
            Check(!Nodes(visual).OfType<MeshInstance3D>().Any()&&visual.ReadyStartCount==0,"emptyReady_Hit_and_unresolvedGo_not_faked_for_three_hits");
            Check(Nodes(target).OfType<WuyingThreeImpactCue>().Count(n=>Live(n))==3,"only_three_server_confirmed_positive_ordinals_have_NEW_cues");
            var cues=Nodes(target).OfType<WuyingThreeImpactCue>().Where(n=>Live(n)).ToArray();foreach(var cue in cues)cue.Advance(WuyingThreeImpactCue.DurationSeconds);
            Check(cues.All(c=>c.Retired)&&CueCount()==0,"temporary_cues_expire_after_short_pulse");
            visual.Advance(.4);
            Check(sampler.Completed&&actor.CurrentClip=="idle"&&visual.Active,"action_tail_not_synthetic_root_completion");
            Check(visual.Observe(1,first,7,197)&&!visual.Active&&AudioCount(visual,WuyingPresentationProfile.DamageSoundPath)==3,"normal197_preserves_all_three_confirmed_tails");
            var partial=Root(2);int before=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(2,partial,4,1,0,target,()=>true,1)&&visual.DamageSoundCount==before,"miss1_consumes_ordinal_silently");
            Check(!visual.ObserveConfirmedDamage(2,partial,5,2,0,target,()=>true,2)&&visual.DamageSoundCount==before,"zero2_consumes_ordinal_silently");
            Check(visual.ObserveConfirmedDamage(2,partial,6,2,45,target,()=>true,3)&&visual.DamageSoundCount==before+1&&CueCount()==1,"positive3_allowed_after_miss_and_zero_not_reused_hit");
            var disabled=Root(6);ProjectSettings.SetSetting(WuyingThreeImpactCue.EnabledSetting,false);int disabledBefore=visual.DamageSoundCount;
            Check(visual.ObserveConfirmedDamage(6,disabled,4,2,30,target,()=>true,1)&&visual.DamageSoundCount==disabledBefore+1&&CueCount()==0,"project_setting_disables_only_temporary_hit_visual");
            ProjectSettings.SetSetting(WuyingThreeImpactCue.EnabledSetting,true);
            var cancel=Root(3);visual.ObserveConfirmedDamage(3,cancel,4,2,23,target,()=>true,1);visual.ObserveConfirmedDamage(3,cancel,5,2,23,target,()=>true,2);
            Check(visual.Observe(3,cancel,6,197,isCanceled:true)&&AudioCount(visual,WuyingPresentationProfile.DamageSoundPath)==0&&CueCount()==0&&actor.CurrentClip=="idle","cancel_after_second_clears_owned_cues_audio_action");
            Check(!visual.ObserveConfirmedDamage(3,cancel,7,2,45,target,()=>true,3),"delayed_third_after_cancel_rejected");
            var changed=Root(4);visual.ObserveConfirmedDamage(4,changed,4,2,23,target,()=>true,1);
            Check(!visual.ObserveConfirmedDamage(4,changed with{TargetCreation=new object()},5,2,23,target,()=>true,2),"new_creation_cannot_receive_delayed_second");
            Check(!visual.ObserveConfirmedDamage(4,changed,5,2,23,target,()=>false,2),"stale_creation_closure_rejects_delayed_second");
            var exit=Root(5);visual.ObserveConfirmedDamage(5,exit,4,2,23,target,()=>true,1);visual.Retire();
            Check(!visual.ObserveConfirmedDamage(5,exit,5,2,23,target,()=>true,2)&&visual.PlayingSoundCount==0,"map_scope_retirement_rejects_late_second_and_clears_audio");
            visual.QueueFree();actor.QueueFree();target.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print("WUYING_THREE_PRESENTATION_PASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("WUYING_THREE_PRESENTATION_FAIL "+error);GetTree().Quit(1);}
    }
}
