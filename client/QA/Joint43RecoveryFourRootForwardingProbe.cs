using Godot;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Yangyan;
using Jianxia2.Client.SkillVisual.Lieyang;
using Jianxia2.Client.SkillVisual.Meihua;
using Jianxia2.Client.SkillVisual.Jingang;
namespace Jianxia2.Client.QA;

// Actual production ordinary presentation and Adventure forwarding seam with
// synthetic already-admitted receipts. No TCP, cost grants, HP or pixel claim.
public partial class Joint43RecoveryFourRootForwardingProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("JOINT43_RECOVERY_FOUR_FORWARD_PASS "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
    private static AudioStreamPlayer[] OwnedSounds(Node n)=>Nodes(n).OfType<AudioStreamPlayer>().Where(x=>!x.IsQueuedForDeletion()).ToArray();
    public override async void _Ready()
    {
        ActorView? actor=null,target=null;TumoDemoReceiptPresentation? visual=null;
        try
        {
            Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"current43_not_standalone34");
            var definitions=new[]{C.Yangyan(),C.Lieyang(),C.Meihua(),C.Jingang()};
            Check(definitions.Select(d=>d.DefinitionId).Distinct().Count()==4&&definitions.All(d=>MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,MobileBladeRootCombatContract.RuntimeMode)),"four_exact_recovery_v5_bound_identities");
            var normalStop=MobileWorldCodec.DecodeSpellStop(MobileWorldCodec.EncodeSpellStop(new(ObjGuid.Create(42,0),new(0,0,0),new(1,0,0),1,11931,1,ObjGuid.Create(28732,1),new(0,0,0),1,0,false,0)));
            var cancelledStop=MobileWorldCodec.DecodeSpellStop(MobileWorldCodec.EncodeSpellStop(normalStop with{IsCanceled=true}));
            Check(!normalStop.IsCanceled&&cancelledStop.IsCanceled&&normalStop.InterruptBy==0&&cancelledStop.InterruptBy==0,"original197_cancel_bool_independent_of_reason0");
            actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
            visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);long owner=0;
            bool Forward(MobileBladeActionDefinition d,TumoDemoVisualIdentity id,long seq,int result,long damage,int ordinal,out bool shown,Func<bool>? current=null)
                =>AdventureView.ForwardMobileBladeRootConfirmedDamage((uint)d.DisplaySkillId,visual,owner,id,seq,result,damage,target,current??(()=>true),ordinal,out shown);
            foreach(var d in definitions)
            {
                string label=d.SourceSkillId.ToString();
                ZhanmoSourceData data=d.SourceSkillId switch{2458=>YangyanPresentationProfile.Load(),1056=>LieyangPresentationProfile.Load(),2374=>MeihuaPresentationProfile.Load(),2376=>JingangPresentationProfile.Load(),_=>throw new InvalidDataException("four_root_domain")};
                var weapon=d.Requirement!.WeaponType==1001?CombatTestEquipmentAppearance.Blade:CombatTestEquipmentAppearance.FlyingFishHand;
                actor.SetCombatTestEquipmentAppearance(weapon);actor._Process(.01);
                Check(actor.SourceMeshCount==(d.Requirement.WeaponType==1001?5:4)&&actor.EquippedAppearanceAttachmentCount==(d.Requirement.WeaponType==1001?1:0)&&actor.EquippedAppearanceIdentity==weapon.Identity&&actor.EquippedAppearanceResource==weapon.Resource,"actual_m1_source_mesh_and_exact_weapon_"+label);
                TumoDemoVisualIdentity Bind(bool observer=false)
                {
                    visual.Retire();owner++;
                    var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),d,true);
                    if(!(observer?visual.BindObservedRoot(owner,id,actor):visual.BindAccepted188(owner,id,actor)))throw new InvalidDataException("bind_"+label);
                    return id;
                }
                void Stages(TumoDemoVisualIdentity id)
                {
                    Check(visual.Observe(owner,id,1,193,checked((int)d.ChantMilliseconds))&&visual.Observe(owner,id,2,194,checked((int)d.ChannelMilliseconds))&&visual.Observe(owner,id,3,195,checked((int)d.CastMilliseconds)),"original_stage_identity_"+label);
                }
                var identity=Bind();int action=visual.ActionCount,channel=visual.ChannelSoundCount,hit=visual.MeihuaImpactCount,hitSound=visual.MeihuaHitSoundCount,sound=visual.DamageSoundCount;
                Check(Forward(d,identity,1,2,10,1,out bool shown)&&!shown,"actual_Adventure_route_no_prediction_before195_"+label);
                Stages(identity);
                var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
                Check(visual.ActionCount==action+1&&sampler.BoundTrackCount==123&&actor.CurrentClip==data.ClipName,"all123_tracks_exact_original_action_"+label);
                visual.Advance(.4);
                Check(data.Tracks.All(track=>{var pose=sampler.ReadBoundPose(track.Path)??throw new InvalidDataException("missing_bound_pose");return track.Kind switch{"Position"=>pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(.4)))<1e-5f,"Scale"=>pose.Scale.DistanceTo(track.Vector(.4))<1e-5f,"Rotation"=>Math.Abs(pose.Rotation.Dot(track.Rotation(.4)))>.99999f,_=>false};}),"all123_native_poses_match_source_at400ms_"+label);
                Check(visual.ChannelSoundCount==channel+(d.SourceSkillId==1056?1:0)&&visual.ReadyStartCount==0,"only_original_Lieyang_channel_no_fabricated_Ready_"+label);
                Check(Forward(d,identity with{TargetCreation=new object()},4,2,10,1,out shown)&&!shown&&Forward(d,identity,4,2,10,1,out shown,()=>false)&&!shown,"wrong_or_retired_target_creation_rejected_"+label);
                Check(Forward(d,identity,4,2,10,1,out shown)&&shown,"ordinary_Adventure_positive176_forwarded_"+label);
                if(d.SourceSkillId==2374)
                {
                    Check(visual.MeihuaImpactCount==hit+1&&visual.MeihuaHitSoundCount==hitSound+1,"exact_Meihua_shared_original_Hit_and_wtq_"+label);
                    var impact=Nodes(target).OfType<LuohanMeshImpact>().Single(x=>!x.Finished);
                    Check(impact.AllocatedParticleCount==8&&impact.ZeroCapacityEmitterCount==1,"Meihua_original_eight_particles_and_zero_capacity_emitter");
                    Check(Nodes(visual).OfType<AudioStreamPlayer>().Count(x=>!x.IsQueuedForDeletion())==1,"Meihua_actual_original_audio_node");
                }
                else Check(visual.MeihuaImpactCount==hit&&visual.MeihuaHitSoundCount==hitSound&&visual.DamageSoundCount==sound,"original_empty_Hit_never_borrows_effect_or_damage_audio_"+label);
                Check(Forward(d,identity,5,2,10,1,out shown)&&!shown,"duplicate_ordinal_not_replayed_"+label);
                int last=d.SourceSkillId==1056?2:1;
                if(last==2)Check(Forward(d,identity,6,2,12,2,out shown)&&shown&&visual.ActionCount==action+1&&visual.ChannelSoundCount==channel+1,"Lieyang_source1069_second_ordinal_no_action_or_audio_restart");
                Check(Forward(d,identity,7,2,12,last+1,out shown)&&!shown,"no_unowned_extra_ordinal_"+label);
                var soundsBeforeCancel=OwnedSounds(visual);
                var playingBeforeCancel=soundsBeforeCancel.Select(x=>x.Playing).ToArray();
                Check(visual.Observe(owner,identity,8,197,isCanceled:cancelledStop.IsCanceled)&&!visual.Active&&actor.CurrentClip=="idle","cancel_retires_current_action_"+label);
                // One synchronous 197 call only. Never require a naturally finished
                // one-shot to remain alive after elapsed engine time.
                if(d.SourceSkillId==1056)
                    Check(soundsBeforeCancel.Length==1&&visual.PlayingSoundCount==1&&OwnedSounds(visual).SequenceEqual(soundsBeforeCancel)&&soundsBeforeCancel.Select(x=>x.Playing).SequenceEqual(playingBeforeCancel),"cancel_preserves_same_original_Channel_no_active_stop_or_restart_"+label);
                else Check(visual.PlayingSoundCount==0&&visual.MeihuaTailCount==0,"cancel_releases_owned_Hit_not_unrelated_Channel_"+label);
                Check(Forward(d,identity,9,2,10,1,out shown)&&!shown,"late_actual176_after_retirement_rejected_"+label);
                visual.Retire();
                Check(visual.PlayingSoundCount==0&&visual.MeihuaTailCount==0&&soundsBeforeCancel.All(x=>!x.Playing&&x.IsQueuedForDeletion()),"explicitRetire_stops_and_queues_all_owned_audio_"+label);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                var miss=Bind();Stages(miss);hit=visual.MeihuaImpactCount;hitSound=visual.MeihuaHitSoundCount;sound=visual.DamageSoundCount;
                Check(Forward(d,miss,4,1,0,1,out shown)&&!shown&&Forward(d,miss,5,2,10,1,out shown)&&!shown&&visual.MeihuaImpactCount==hit&&visual.MeihuaHitSoundCount==hitSound&&visual.DamageSoundCount==sound,"legal_miss_consumes_ordinal_without_later_positive_reinterpretation_"+label);
                visual.Retire();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                var normal=Bind();Stages(normal);
                Check(Forward(d,normal,4,2,10,1,out shown)&&shown&&(last==1||Forward(d,normal,5,2,12,2,out shown)&&shown),"normal197_fixture_has_its_complete_confirmed_impact_plan_"+label);
                var soundsBeforeNormal=OwnedSounds(visual);int tailsBeforeNormal=visual.MeihuaTailCount;
                Check(visual.Observe(owner,normal,6,197,isCanceled:normalStop.IsCanceled)&&!visual.Active&&actor.CurrentClip=="idle"&&OwnedSounds(visual).SequenceEqual(soundsBeforeNormal)&&visual.MeihuaTailCount==tailsBeforeNormal,"normal197_keeps_same_confirmed_audio_and_Hit_tail_"+label);
                visual.Retire();
                Check(visual.PlayingSoundCount==0&&visual.MeihuaTailCount==0&&soundsBeforeNormal.All(x=>!x.Playing&&x.IsQueuedForDeletion()),"normal_tail_explicitRetire_stops_all_owned_audio_"+label);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                var observed=Bind(true);Stages(observed);
                Check(visual.Active&&actor.CurrentClip==data.ClipName,"public_observer_uses_same_current_recovery_source_action_"+label);
                Check(visual.Observe(owner,observed,4,197,isCanceled:true)&&!visual.Active,"public_observer_cancel_retires_action_"+label);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            Check(visual.PlayingSoundCount==0&&visual.MeihuaTailCount==0,"all_owned_tails_cleaned_no_resource_owner_changes");
            visual.QueueFree();actor.QueueFree();target.QueueFree();visual=null;actor=target=null;
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);
            GD.Print("JOINT43_RECOVERY_FOUR_FORWARD_FINALPASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception error)
        {
            visual?.Retire();if(visual is not null&&GodotObject.IsInstanceValid(visual))visual.QueueFree();if(actor is not null&&GodotObject.IsInstanceValid(actor))actor.QueueFree();if(target is not null&&GodotObject.IsInstanceValid(target))target.QueueFree();
            GD.PushError("JOINT43_RECOVERY_FOUR_FORWARD_FAIL "+error);GetTree().Quit(1);
        }
    }
}
