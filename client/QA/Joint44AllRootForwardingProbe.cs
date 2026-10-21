using Godot;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Wuying;
using Jianxia2.Client.SkillVisual.Indra;
using Jianxia2.Client.SkillVisual.RootWeapons;
using Jianxia2.Client.SkillVisual.Meihua;
using Jianxia2.Client.SkillVisual.Qiongtu;
using Jianxia2.Client.SkillVisual.Gunsao;
using Jianxia2.Client.SkillVisual.Mingjing;
using Jianxia2.Client.SkillVisual.Liuhe;
namespace Jianxia2.Client.QA;

// Synthetic admitted receipts enter the SAME production AdventureView forwarding
// seam used by ordinary owner actual176. Not a network/map admission test. The
// separate real TCP suite establishes authority; this catches dispatcher omissions.
public partial class Joint44AllRootForwardingProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);_checks++;GD.Print("PASS ROOT_FORWARDING "+name);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
    private static int AudioCount(Node n,string path)
    {
        using var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,100_000));
        if(expected is null)return 0;int count=0;
        foreach(var p in Nodes(n).OfType<AudioStreamPlayer>())
        {
            if(!GodotObject.IsInstanceValid(p)||p.IsQueuedForDeletion())continue;
            using var actual=p.Stream;
            if(actual is not null&&Math.Abs(actual.GetLength()-expected.GetLength())<1e-8)count++;
        }
        return count;
    }
    public override async void _Ready()
    {
        try
        {
            var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"QA/Fixtures/root-forwarding-catalog20.json",default,200_000);
            using var fixture=JsonDocument.Parse(bytes);
            var definitions=fixture.RootElement.GetProperty("ordinary").Deserialize<MobileBladeActionDefinition[]>()!.Select(x=>x.SourceSkillId==2458?MobileAggregatedQiRecoveryContract.Yangyan():x).ToList();
            definitions.AddRange(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition));
            definitions.Add(MobileAggregatedQiRecoveryContract.Meihua());definitions.Add(MobileAggregatedQiRecoveryContract.Lieyang());definitions.Add(MobileQiongtuRootContract.Definition());definitions.Add(MobileAggregatedQiRecoveryContract.Jingang());definitions.Add(MobileGunsaoRootContract.Definition());definitions.Add(MobileBawangRootContract.Definition());definitions.Add(MobileMingjingRootContract.Definition());definitions.Add(MobileLiuheRootContract.Definition());
            Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&definitions.Count==26&&definitions.Select(x=>x.DefinitionId).Distinct().Count()==26&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"candidate44_exact_twentysix_root_identities");
            Check(new[]{2458,1056,2374,2376}.All(gs=>MobileAggregatedQiRecoveryContract.MatchesDefinition(definitions.Single(d=>d.SourceSkillId==gs))),"all_four_exact_current44_recovery_v5_identities");
            var prior=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(ProjectSettings.GlobalizePath("res://"),"QA/Fixtures/catalog43-public-definitions.json")),new JsonSerializerOptions{PropertyNameCaseInsensitive=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})!["standard"];
            Check(definitions.Take(25).SequenceEqual(prior)&&definitions[24]==MobileMingjingRootContract.Definition()&&definitions[25]==MobileLiuheRootContract.Definition(),"exact_actual43_prefix25_and110_index25_not_count_only");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            long nextOwner=0;
            TumoDemoVisualIdentity Identity(MobileBladeActionDefinition d,long owner)=>new(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),d,true);
            bool Forward(MobileBladeActionDefinition d,long owner,TumoDemoVisualIdentity id,long seq,int result,long damage,int ordinal,out bool shown,Func<bool>? current=null)
                =>AdventureView.ForwardMobileBladeRootConfirmedDamage((uint)d.DisplaySkillId,visual,owner,id,seq,result,damage,target,current??(()=>true),ordinal,out shown);
            foreach(var d in definitions)
            {
                var id=Identity(d,++nextOwner);
                Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d)&&Forward(d,nextOwner,id,4,2,1,1,out bool shown)&&!shown,"routes_exact_root_"+d.SourceSkillId+"_without_claiming_unbound_damage");
            }
            var meihua=definitions.Single(x=>x.SourceSkillId==2374);var unbound=Identity(meihua,++nextOwner);
            Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(999999,visual,nextOwner,unbound,4,2,1,target,()=>true,1,out _),"unknown_actual_display_rejected");
            Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(11076,visual,nextOwner,unbound,4,2,1,target,()=>true,1,out _),"valid_but_wrong_actual_display_rejected");
            Check(!Forward(meihua,nextOwner,unbound with{RootCombat=false},4,2,1,1,out _),"nonroot_identity_rejected");
            Check(!Forward(meihua,nextOwner,unbound with{Definition=meihua with{DefinitionId="unknown-definition"}},4,2,1,1,out _),"unknown_definition_rejected");
            Check(!AdventureView.ForwardMobileBladeRootConfirmedDamage(11063,null,nextOwner,unbound,4,2,1,target,()=>true,1,out _),"missing_controller_rejected");
            TumoDemoVisualIdentity Bind(MobileBladeActionDefinition d,out long owner)
            {
                visual.Retire();owner=++nextOwner;
                actor.SetCombatTestEquipmentAppearance(d.Requirement?.WeaponType switch{1009=>CombatTestEquipmentAppearance.WaterFireStick,1006=>CombatTestEquipmentAppearance.IronSpear,1010=>CombatTestEquipmentAppearance.Staff,1001=>CombatTestEquipmentAppearance.Blade,_=>CombatTestEquipmentAppearance.FlyingFishHand});actor._Process(.01);
                var id=Identity(d,owner);
                if(!visual.BindAccepted188(owner,id,actor)||!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,checked((int)d.ChannelMilliseconds))||!visual.Observe(owner,id,3,195,checked((int)d.CastMilliseconds)))throw new InvalidDataException("bind_"+d.SourceSkillId);
                return id;
            }
            foreach(int source in new[]{42,51,722,2374,2336,2337,110})
            {
                var d=definitions.Single(x=>x.SourceSkillId==source);var id=Bind(d,out var owner);
                int before=visual.DamageSoundCount,hit=visual.MeihuaImpactCount,hitAudio=visual.MeihuaHitSoundCount;
                string sound=source switch{110=>LiuhePresentationProfile.DamageSoundPath,42=>WuyingPresentationProfile.DamageSoundPath,51=>IndraPresentationProfile.DamageSoundPath,722=>RootWeaponPresentationProfile.SpearDamageSoundPath,2337=>GunsaoPresentationProfile.DamageSoundPath,2336=>QiongtuPresentationProfile.DamageSoundPath,_=>MeihuaPresentationProfile.DamageSoundPath};
                if(source is 2336 or 2337)Check(visual.Active&&visual.Diagnostic.StartsWith("receipt_195_",StringComparison.Ordinal)&&d.Requirement?.WeaponType==1009,"actual_source_action_real_stick_bound_"+source);
                Check(Forward(d,owner,id,4,2,94,1,out bool shown)&&shown,"production_forward_positive_"+source);
                Check(source==2374?visual.MeihuaImpactCount==hit+1&&visual.MeihuaHitSoundCount==hitAudio+1:visual.DamageSoundCount==before+1,"source_hit_audio_counter_"+source);
                Check(AudioCount(visual,sound)==1,"actual_original_audio_node_"+source);
                if(source==2374)
                {
                    var impact=Nodes(target).OfType<LuohanMeshImpact>().Single(x=>!x.Finished);
                    Check(impact.AllocatedParticleCount==8&&impact.ZeroCapacityEmitterCount==1,"actual_Meihua_original_Hit_eight_plus_zero_emitter");
                }
                Check(Forward(d,owner,id,5,2,94,1,out shown)&&!shown&&AudioCount(visual,sound)==1,"duplicate_route_does_not_repeat_effect_"+source);
                if(source==42)
                {
                    Check(Forward(d,owner,id,5,2,23,2,out shown)&&shown&&Forward(d,owner,id,6,2,45,3,out shown)&&shown&&visual.DamageSoundCount==before+3&&AudioCount(visual,sound)==3,"Wuying_all_three_authoritative_ordinals_forwarded");
                    Check(Forward(d,owner,id,7,2,45,4,out shown)&&!shown,"Wuying_fourth_ordinal_not_presented");
                }
                visual.Observe(owner,id,9,197,isCanceled:true);
                Check(Forward(d,owner,id,10,2,94,1,out shown)&&!shown&&AudioCount(visual,sound)==0,"cancel_late_receipt_has_no_source_tail_"+source);
                foreach(bool miss in new[]{false,true})
                {
                    id=Bind(d,out owner);before=visual.DamageSoundCount;hit=visual.MeihuaImpactCount;hitAudio=visual.MeihuaHitSoundCount;
                    Check(Forward(d,owner,id,4,miss?1:2,0,1,out shown)&&!shown&&Forward(d,owner,id,5,2,94,1,out shown)&&!shown&&visual.DamageSoundCount==before&&visual.MeihuaImpactCount==hit&&visual.MeihuaHitSoundCount==hitAudio&&AudioCount(visual,sound)==0,(miss?"miss":"zero")+"_consumed_no_reinterpretation_"+source);
                }
                id=Bind(d,out owner);
                Check(Forward(d,owner,id with{TargetCreation=new object()},4,2,94,1,out shown)&&!shown&&Forward(d,owner,id,5,2,94,1,out shown,()=>false)&&!shown,"wrong_or_retired_creation_no_effect_"+source);
            }
            var mingjing=definitions.Single(x=>x.SourceSkillId==2367);var mid=Bind(mingjing,out var mowner);
            int mdamage=visual.DamageSoundCount,mchannel=visual.ChannelSoundCount;
            Check(visual.Active&&visual.Diagnostic.StartsWith("receipt_195_",StringComparison.Ordinal)&&actor.EquippedAppearanceResource=="wea_spear_10","Mingjing_source_action_real1010_staff_bound");
            Check(AudioCount(visual,MingjingPresentationProfile.ChannelSoundPath)==1,"Mingjing_original194_first_size_token_ytllyp_once");
            Check(Forward(mingjing,mowner,mid,4,2,119,1,out bool mshown)&&mshown,"Mingjing_actual_Adventure_positive176_routes_silent_Hit");
            Check(visual.DamageSoundCount==mdamage&&visual.ChannelSoundCount==mchannel&&AudioCount(visual,MingjingPresentationProfile.ChannelSoundPath)==1,"Mingjing176_no_borrowed_damage_sound_or_duplicate194");
            Check(Forward(mingjing,mowner,mid,5,2,119,1,out mshown)&&!mshown,"Mingjing_duplicate176_no_second_side_effect");
            visual.Observe(mowner,mid,6,197,isCanceled:true);
            Check(AudioCount(visual,MingjingPresentationProfile.ChannelSoundPath)==0&&visual.PlayingSoundCount==0,"Mingjing_cancel_owned_channel_sound_tail");
            var jingang=definitions.Single(x=>x.SourceSkillId==2376);var jid=Bind(jingang,out var jowner);
            int jsound=visual.DamageSoundCount,jchannel=visual.ChannelSoundCount,jhit=visual.MeihuaImpactCount;
            Check(visual.Diagnostic.StartsWith("receipt_195_",StringComparison.Ordinal)&&visual.Active,"Jingang_actual_original3002_action_bound_not_missing");
            Check(Forward(jingang,jowner,jid,4,2,134,1,out bool jshown)&&jshown,"Jingang_positive_actual176_routes_to_empty_source_Hit");
            Check(visual.DamageSoundCount==jsound&&visual.MeihuaImpactCount==jhit&&visual.ChannelSoundCount==jchannel&&visual.PlayingSoundCount==0,"Jingang_empty_original_audio_Hit_never_borrows_Meihua_or_missile");
            Check(Forward(jingang,jowner,jid,5,2,134,1,out jshown)&&!jshown,"Jingang_duplicate_ordinal_not_presented");
            visual.Observe(jowner,jid,6,197,isCanceled:true);
            Check(Forward(jingang,jowner,jid,7,2,134,1,out jshown)&&!jshown,"Jingang_cancelled_late_cleanup_never_presented");
            jid=Bind(jingang,out jowner);
            Check(Forward(jingang,jowner,jid,4,1,0,1,out jshown)&&!jshown&&Forward(jingang,jowner,jid,5,2,134,1,out jshown)&&!jshown,"Jingang_miss_consumes_ordinal_no_later_positive_reinterpretation");
            visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0,"retirement_cleans_all_owned_audio");
            visual.QueueFree();actor.QueueFree();target.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);
            GD.Print("JOINT44_ALL_ROOT_FORWARDING_PASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("JOINT44_ALL_ROOT_FORWARDING_FAIL "+e);GetTree().Quit(1);}
    }
}
