using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Damo;
namespace Jianxia2.Client.QA;

// Actual original actor/knife/Ready/audio, synthetic already-admitted receipt identities.
// This does not simulate the server accepted-Core18 scheduler or authorize damage.
public partial class DamoFollowupDamageProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS DAMO_FOLLOWUP "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    public override async void _Ready()
    {
        try
        {
            ActorView Actor(uint id)
            {
                var a=new ActorView();AddChild(a);a.Initialize(id,"",TrainingAssets.Model,Colors.White,true);a.SetProcess(false);
                a.ConfigureDirectSourceLocomotion();a.UpdateState(Vector3.Zero,false,false,true);a._Process(.01);return a;
            }
            var actor=Actor(42);var target=Actor(43);int originalBodyMeshCount=actor.SourceMeshCount;
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);actor._Process(.01);
            Check(originalBodyMeshCount==4&&actor.SourceMeshCount==5&&actor.EquippedAppearanceAttachmentCount==1,"original_actor_and_real_knife_attachment");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=31,DisplaySkillId=11038,Level=1,ManaCost=14,ChantMilliseconds=0,ChannelMilliseconds=466,CastMilliseconds=400,NormalStopMilliseconds=1301,Followup=MobileBladeRootCombatContract.DamoFollowup};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==2,"only_exact_frozen_Damo172_plan");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,MobileBladeActionDefinition? d=null)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),d??definition,true);
                if(!visual.BindAccepted188(owner,id,actor)||!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,checked((int)id.Definition!.ChannelMilliseconds))||!visual.Observe(owner,id,3,195,checked((int)id.Definition.CastMilliseconds)))throw new InvalidDataException("root_fixture");
                return id;
            }
            var first=Root(1);bool current=true;
            Check(visual.ActionCount==1&&visual.ReadyStartCount==1&&visual.ChannelSoundCount==1,"one193194195_starts_one_original_action_Ready_and_A");
            var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n=>!n.Finished);
            Check(!visual.ObserveConfirmedDamage(1,first,4,2,20,target,()=>current,2)&&visual.DamageSoundCount==0,"ordinal2_cannot_precede1");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,20,target,()=>current,1),"wrong_target_creation_cannot_consume1");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,20,target,()=>current,1)&&visual.DamageSoundCount==1&&visual.PlayingSoundCount==2,"first_nonzero176_plays_original_B");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,20,target,()=>current,1),"replayed_ordinal1_does_not_replay_B");
            visual.Advance(1.300001);
            Check(sampler.Completed&&sampler.Finished&&actor.CurrentClip=="idle"&&visual.Active&&Nodes(visual).OfType<ZhanmoWeaponTrail>().All(t=>t.Finished),"original_tail_and_Ready_finish_without_ending_network_root");
            Check(visual.ObserveConfirmedDamage(1,first,5,2,20,target,()=>current,2)&&visual.DamageSoundCount==2&&visual.PlayingSoundCount==3,"late_second_equal_damage176_plays_B_without_cutting_first_tail");
            Check(visual.ActionCount==1&&visual.ReadyStartCount==1&&visual.ChannelSoundCount==1&&actor.CurrentClip=="idle","second176_does_not_restart_action_Ready_or_channel");
            var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),DamoPresentationProfile.DamageSoundPath,default,1_048_576));
            Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Count(p=>!p.IsQueuedForDeletion()&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8)==2,"both_real_B_streams_use_original_dmwjB");expected?.Dispose();
            Check(!visual.ObserveConfirmedDamage(1,first,6,2,20,target,()=>current,2)&&!visual.ObserveConfirmedDamage(1,first,7,2,20,target,()=>current,3),"duplicate2_and_ordinal3_never_replay");
            Check(visual.Observe(1,first,8,197)&&!visual.Active&&visual.PlayingSoundCount==3,"matching197_keeps_confirmed_one_shot_audio_tails");
            Check(!visual.ObserveConfirmedDamage(1,first,9,2,20,target,()=>current,2),"after197_cannot_add_damage_audio");
            current=false;visual.Advance(0);Check(visual.PlayingSoundCount==1,"creation_retirement_clears_both_B_tails_only");
            var zero=Root(2);int before=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true,1)&&visual.DamageSoundCount==before,"zero_first_consumes_silently");
            Check(!visual.ObserveConfirmedDamage(2,zero,5,2,20,target,()=>true,1)&&visual.ObserveConfirmedDamage(2,zero,5,2,20,target,()=>true,2)&&visual.DamageSoundCount==before+1,"zero1_cannot_replay_and_positive2_still_plays");
            var miss=Root(3);before=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true,1)&&!visual.ObserveConfirmedDamage(3,miss,5,2,0,target,()=>true,2)&&visual.DamageSoundCount==before,"dodge1_and_zero2_each_consume_without_audio");
            var canceled=Root(4);visual.ObserveConfirmedDamage(4,canceled,4,2,20,target,()=>true,1);before=visual.DamageSoundCount;
            Check(visual.Observe(4,canceled,5,197,isCanceled:true)&&!visual.ObserveConfirmedDamage(4,canceled,6,2,20,target,()=>true,2)&&visual.DamageSoundCount==before,"cancel_between_impacts_blocks_second_audio");
            var old=Root(5);before=visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(4,canceled,4,2,20,target,()=>true,2)&&!visual.ObserveConfirmedDamage(5,old with{CasterCreation=new object()},4,2,20,target,()=>true,1)&&visual.DamageSoundCount==before,"old_root_and_wrong_caster_creation_cannot_touch_new_root");
            var wuchang=definition with{DefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,SourceSkillId=28,DisplaySkillId=11041,ManaCost=6,ChannelMilliseconds=600,CastMilliseconds=266,NormalStopMilliseconds=1000,Followup=null};
            Check(MobileBladeRootCombatContract.MatchesImpactOrdinal(wuchang,1)&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(wuchang,2),"old_wuchang_keeps_single_ordinal_shape_without_new_audio_dependencies");
            var fatal=Root(7);visual.ObserveConfirmedDamage(7,fatal,4,2,20,target,()=>true,1);target.UpdateState(Vector3.Zero,false,true,true);var deadClip=target.CurrentClip;
            Check(target.Dead&&visual.ObserveConfirmedDamage(7,fatal,5,2,20,target,()=>true,2)&&target.Dead&&target.CurrentClip==deadClip,"confirmed_second_fatal_same_creation_sound_never_overwrites_Death");
            RemoveChild(target);Check(visual.PlayingSoundCount==1,"actual_target_tree_exit_clears_both_damage_tails");target.QueueFree();
            visual.Retire();Check(visual.PlayingSoundCount==0&&!visual.Active,"scope_retirement_clears_all_original_audio");
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS DAMO_FOLLOWUP {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL DAMO_FOLLOWUP "+error);GetTree().Quit(1);}
    }
}
