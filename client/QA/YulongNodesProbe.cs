using Godot;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Yulong;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Focused actual Godot nodes, decoded original audio, and immutable Saved fixtures.
// Shared four-layer renderer details remain covered by WubuNodesProbe. No TCP, UI,
// pixels, audibility, original Sector/GS subchain or original Lua gameplay claim.
public partial class YulongNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool yes,string label)
    {if(!yes)throw new InvalidDataException("yulong_probe:"+label);_checks.Add(label);GD.Print("PASS YULONG "+label);}
    private static IEnumerable<Node> Nodes(Node root)
    {yield return root;foreach(Node child in root.GetChildren())foreach(var node in Nodes(child))yield return node;}
    private ActorView Actor(Node3D root,uint id,string model)
    {var actor=new ActorView();root.AddChild(actor);actor.Initialize(id,"",model,Colors.White,true);actor.UpdateState(Vector3.Zero,false,false,true);return actor;}
    private static byte[] Read(string path,int cap=2_000_000)=>AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,cap);
    private void Hash(byte[] bytes,int length,string sha,string label)
    {Check(bytes.Length==length&&Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase),"qa_original_"+label+"_sha256_and_length");}
    private void Rejects(Action action,string label)
    {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label);}
    private void Profiles()
    {
        byte[] bytes=Read(YulongPresentationProfile.ProfilePath);var data=YulongPresentationProfile.Parse(bytes);
        Hash(bytes,587070,"77a8e70888597703978017bcbc8f92ebf4b166bf0e5cb7dc01cd75c5225ebc20","yulong_m1_profile");
        Check(data.IsYulong&&data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==937,"123_original_tracks_41paths_937keys");
        Check(data.CastOffsetMilliseconds==566&&data.SourceKeyExtent==.90000004&&data.PlaybackDurationSeconds==.90000004&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"feedback566_full_key_tail90000004_distinct_serialized_stop1");
        Check(YulongPresentationProfile.GsRootId==2328&&YulongPresentationProfile.SourceClientSkillId==1034&&YulongPresentationProfile.WeaponMask==1&&YulongPresentationProfile.WeaponType==0,"gs2328_source1034_original_weaponmask1_type0");
        Check(YulongPresentationProfile.ChannelOffsetMilliseconds==0&&YulongPresentationProfile.OriginalCastOffsetMilliseconds==566&&YulongPresentationProfile.FeedbackOffsetMilliseconds==566&&YulongPresentationProfile.NominalEndMilliseconds==899&&YulongPresentationProfile.AutoCastGoTimeMilliseconds==0,"original_stage0_566_333_0_nominal899_go0_separate_keytail");
        var padded=Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ");var serialized=JsonSerializer.SerializeToUtf8Bytes(JsonNode.Parse(bytes),new JsonSerializerOptions{WriteIndented=true});
        Check(YulongPresentationProfile.Parse(padded).IsYulong&&YulongPresentationProfile.Parse(serialized).Tracks.Count==123,"semantic_whitespace_reserialized_profile_accepted_no_runtime_hash_length_gate");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","AppearanceId","ClipKeyExtent","OriginalCastOffsetMilliseconds","FeedbackOffsetMilliseconds","CastOffsetMs","ChannelOffsetMs","NominalEndMs","AutoCastGoTimeMsSeparate"})
        {var bad=JsonNode.Parse(bytes)!;bad[key]=-1;Rejects(()=>YulongPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"profile_reject_mutated_"+key);}
        Rejects(()=>YulongPresentationProfile.Parse(Encoding.UTF8.GetBytes("{ invalid json")),"malformed_profile_rejected");
        Rejects(()=>ZhanmoSourceData.Parse(bytes),"legacy_parser_rejects_yulong_profile");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath,2328),"female_original_action_not_enabled");
        byte[] channel=YulongPresentationProfile.LoadChannelSound(),damage=YulongPresentationProfile.LoadDamageSound();
        Hash(channel,3795,"b770e8f4e6fa0dbd778fd765ec9635ffcb43587adf34b7c36b58d23fa33c26be","quan_channel");
        Hash(damage,8474,"62c3a0ecc787b01e9216c5ef40c5d65798450c585bcffb77c0822e8d70410617","bwqC_damage");
        var q=AudioStreamOggVorbis.LoadFromBuffer(channel);var b=AudioStreamOggVorbis.LoadFromBuffer(damage);
        Check(q is not null&&Math.Abs(q.GetLength()-3072d/11000)<=1d/11000,"native_quan3072frames11000Hz279272727ms");
        Check(b is not null&&Math.Abs(b.GetLength()-10944d/22050)<=1d/22050,"native_bwqC10944frames22050Hz496326531ms");
        Check(.566+b!.GetLength()>YulongPresentationProfile.KeyExtent&&Math.Abs(.566+b.GetLength()-1.062326531)<1d/22050,"original_damage_audio_tail1062326531ms_past_action90000004");
        var shared=WubuHitSourceData.Load();
        Check(shared.Layers.Count==4&&shared.Mesh.Vertices.Length==170&&shared.Mesh.Indices.Length==864,"reuses_original_shared_four_layer_GeoSphere_assets");
        Check(shared.Layers.Take(3).All(l=>l.Clock.ShapeType==19&&l.Clock.Radius==0&&l.Clock.Speed==0)&&shared.Layers[3].Clock is{ShapeType:0,Radius:.22,Speed:2,BurstCount:10},"shared_NEW_nullSprite_origin_and_original_sphere_sparks_scope");
    }
    private async Task ActionOwner()
    {
        var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
        var wrapper=new ZhanmoUnityVisuals();root.AddChild(wrapper);int pulses=0;var batch=SavedBatch("hit");
        bool Begin(long owner)=>wrapper.Begin(owner,caster,target,_=>pulses++,_=>{},2328);
        try
        {
            Check(Begin(1)&&wrapper.YulongChannelAttempted&&wrapper.SoundCount==1&&wrapper.SoundPlaying&&wrapper.YulongDamageSoundCount==0,"native_begin_quan_channel0_once_no_bwqC");
            var channel=Nodes(wrapper).OfType<AudioStreamPlayer>().Single();var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123&&caster.CurrentClip==YulongPresentationProfile.ClipName,"123_exact_native_original_action_bindings");
            wrapper.Advance(1,.565);Check(pulses==0&&!wrapper.CastDue&&!sampler.Completed&&wrapper.YulongDamageSoundCount==0,"no_feedback_or_bwqC_at565");
            var data=YulongPresentationProfile.Load();bool exact=data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path)!;return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false};});
            Check(exact,"all123_original_Hermite_bound_poses_at565ms");
            Check(!wrapper.PlayYulongDamageSound(1,batch,1)&&!wrapper.YulongDamageAttempted,"positive_saved_receipt_cannot_start_bwqC_before566");
            wrapper.Advance(1,.001);Check(pulses==1&&wrapper.CastDue&&wrapper.SoundCount==1,"one_feedback566_without_repeating_quan");
            Check(!wrapper.PlayYulongDamageSound(0,batch,1)&&!wrapper.PlayYulongDamageSound(1,batch,2)&&!wrapper.PlayYulongDamageSound(1,batch with{SourceClientSkillId=11027},1),"bwqC_rejects_wrong_owner_life_source");
            Check(!wrapper.PlayYulongDamageSound(1,batch with{Events=batch.Events.Where(e=>e.Kind!="Hurt").ToArray()},1)&&!wrapper.PlayYulongDamageSound(1,batch with{Events=batch.Events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray()},1),"bwqC_rejects_missing_Hurt_and_zero_Damage");
            Check(wrapper.PlayYulongDamageSound(1,batch,1)&&wrapper.YulongDamageAttempted&&wrapper.YulongDamageSoundCount==1&&wrapper.YulongDamageSoundPlaying,"one_bwqC_requires_positive_Damage_plus_Hurt566");
            var damage=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(p=>!ReferenceEquals(p,channel));
            Check(!ReferenceEquals(channel,damage)&&channel.Stream!=damage.Stream&&Math.Abs(channel.Stream!.GetLength()-3072d/11000)<.0001&&Math.Abs(damage.Stream!.GetLength()-10944d/22050)<.0001,"native_two_independent_players_keep_quan_and_bwqC_streams");
            Check(!wrapper.PlayYulongDamageSound(1,batch,1)&&wrapper.YulongDamageSoundCount==1,"duplicate_damage_does_not_repeat_catalog_sound");
            wrapper.Advance(1,.333);Check(!sampler.Completed&&caster.CurrentClip==YulongPresentationProfile.ClipName,"nominal899_does_not_cut_original_key_tail");
            wrapper.Advance(1,.00100004);Check(sampler.Completed&&caster.CurrentClip=="idle"&&wrapper.YulongDamageSoundPlaying&&pulses==1,"action90000004_releases_pose_preserves_damage_audio");
            await AwaitNaturalFinish(wrapper,1);Check(wrapper.YulongChannelNaturalFinishCount==1&&wrapper.YulongDamageNaturalFinishCount==1&&wrapper.YulongTailTimeoutCount==0,"independent_quan_bwqC_natural_finished_without_timeout");
            Check(!Begin(1),"replayed_owner_denied");
            Check(Begin(2),"prehit_cancel_setup");wrapper.Advance(2,.565);int sounds=wrapper.SoundCount;wrapper.Retire(2);wrapper.Advance(2,3);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&!wrapper.YulongDamageSoundPlaying&&wrapper.YulongDamageSoundCount==1&&pulses==1&&wrapper.SoundCount==sounds,"cancel565_suppresses_feedback_bwqC_and_stops_quan");
            Check(Begin(3),"replace_old_setup");var oldChannel=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(s=>s.Playing);wrapper.Advance(3,.566);Check(wrapper.PlayYulongDamageSound(3,batch,1),"replace_old_damage_setup");var oldDamage=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(s=>s.Playing&&!ReferenceEquals(s,oldChannel));
            Check(Begin(4),"replace_new_setup");sounds=wrapper.SoundCount;int natural=wrapper.YulongNaturalFinishCount,damageCount=wrapper.YulongDamageSoundCount;wrapper.Advance(3,2);wrapper.Retire(3);oldChannel.EmitSignal(AudioStreamPlayer.SignalName.Finished);oldDamage.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(wrapper.Active&&wrapper.CastOwner==4&&wrapper.SoundPlaying&&!wrapper.YulongDamageSoundPlaying&&wrapper.SoundCount==sounds&&wrapper.YulongDamageSoundCount==damageCount&&wrapper.YulongNaturalFinishCount==natural&&pulses==2,"stale_owner_and_both_finished_callbacks_cannot_affect_replacement");wrapper.Retire(4);
            Check(Begin(5),"detach_pending_setup");root.RemoveChild(target);root.AddChild(target);wrapper.Advance(5,1);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&pulses==2,"detach_reattach_cannot_resurrect_pending_cast");
            Check(Begin(6),"target_death_pending_setup");target.UpdateState(Vector3.Zero,false,true,true);wrapper.Advance(6,.566);
            Check(!wrapper.Active&&pulses==2&&!wrapper.YulongDamageSoundPlaying,"target_death_before_feedback_cancels");target.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(7),"caster_death_pending_setup");caster.UpdateState(Vector3.Zero,false,true,true);wrapper.Advance(7,.566);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&pulses==2,"caster_death_cancels_action_and_audio");caster.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(8),"coarse_owner_setup");wrapper.Advance(8,2);wrapper.Advance(8,2);
            Check(pulses==3&&caster.CurrentClip=="idle","coarse_step_crosses566_90000004_once");wrapper.Retire(8);
            Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any()&&!Nodes(wrapper).OfType<MeshInstance3D>().Any(),"no_invented_ready_go_caster_FX");
        }
        finally{wrapper.Retire(wrapper.CastOwner);root.QueueFree();}
    }
    private async Task AwaitNaturalFinish(ZhanmoUnityVisuals wrapper,long owner)
    {
        ulong until=Time.GetTicksMsec()+3000;
        while(wrapper.Active&&Time.GetTicksMsec()<until){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);wrapper.Advance(owner,0);}
        Check(!wrapper.Active,"bounded_natural_audio_finish_"+owner);
    }
    private CombatTestVisualBatch SavedBatch(string outcome,int targetIndex=3,long eventBase=0,int generation=1)
    {
        var binding=WenshuReceiptFixture.binding;bool miss=outcome=="miss",lethal=outcome=="lethal";
        var before=WenshuReceiptFixture.baseline with{EquippedWeaponType=0,LearnedSkillCount=1,SkillCatalogSha256=new string('d',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2328:1"))).ToLowerInvariant()};
        // This legacy five-row fixture uses a whole-map reset generation; mixed lives are only valid in field deployments.
        before=before with{Combat=before.Combat! with{LastEventId=eventBase,Monsters=before.Combat!.Monsters.Select(m=>m with{Generation=generation}).ToArray()}};
        CombatTestLearnedExecutionSkill[] skills=[new(2328,1,1,true,false,"test-proxy-single-impact",1,1034)];
        var context=CombatTestLearnedExecutionContext.Capture(before,binding.MovementSession,skills,2328);
        Check(context is not null&&CombatTestLearnedExecutionContext.Capture(before with{EquippedWeaponType=3},binding.MovementSession,skills,2328)is null,"mask1_weapon0_required_"+outcome+"_"+targetIndex+"_"+eventBase);
        var m=before.Combat!.Monsters[targetIndex];int after=lethal?0:miss?m.Hp:m.Hp-25;
        var q=WenshuReceiptFixture.Command(2328) with{TargetId=m.EntityId,TargetGeneration=generation,ExpectedTargetRevision=m.Revision,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision};
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int hb,int ha)=>events.Add(new(eventBase+events.Count+1,q.OperationId,kind,2328,1,m.EntityId,generation,damage,hb,ha,before.Hp,before.Hp,before.Mana,before.Mana-1,1000));
        Add("Cast",0,m.Hp,m.Hp);Add(miss?"Miss":"Damage",m.Hp-after,m.Hp,after);if(!miss)Add("Hurt",0,after,after);if(lethal)Add("Death",0,0,0);Add("Completed",0,after,after);
        var state=before with{Revision=before.Revision+1,ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Mana=before.Mana-1,Combat=before.Combat with{Monsters=before.Combat.Monsters.Select(n=>n.EntityId==m.EntityId?n with{Revision=n.Revision+1,Hp=after,Lifecycle=lethal?"dead":"alive"}:n).ToArray(),Events=events,LastEventId=events[^1].EventId}};
        var reply=new CombatTestReply{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state};
        CombatTestVisualReceipts Fresh(){var r=new CombatTestVisualReceipts();if(!r.Bind(binding)||!r.ObserveSnapshot(binding,before))throw new InvalidDataException("receipt_baseline:"+r.Diagnostic);return r;}
        Check(!Fresh().TryConsume(binding,reply with{Saved=false},q,context,out _)&&!Fresh().TryConsume(binding,reply with{WasReplay=true},q,context,out _),"unsaved_replay_rejected_"+outcome+"_"+targetIndex+"_"+eventBase);
        Check(!Fresh().TryConsume(binding,reply,q with{ExpectedTargetRevision=m.Revision+1},context,out _)&&!Fresh().TryConsume(binding,reply,q with{TargetGeneration=generation+1},context,out _),"stale_revision_generation_rejected_"+outcome+"_"+targetIndex+"_"+eventBase);
        if(!miss){var noHurt=events.Where(e=>e.Kind!="Hurt").ToArray();Check(!Fresh().TryConsume(binding,reply with{State=state with{Combat=state.Combat! with{Events=noHurt}}},q,context,out _),"missing_Hurt_cannot_forge_hit_receipt_"+outcome+"_"+targetIndex+"_"+eventBase);var malformed=events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray();Check(!Fresh().TryConsume(binding,reply with{State=state with{Combat=state.Combat! with{Events=malformed}}},q,context,out _),"zero_damage_cannot_forge_hit_receipt_"+outcome+"_"+targetIndex+"_"+eventBase);}
        Check(Fresh().TryConsume(binding,reply,q,context,out var batch)&&batch.SourceClientSkillId==1034,"strict_saved_source1034_"+outcome+"_"+targetIndex+"_"+eventBase);
        return batch!;
    }
    private void WeaponAdmission()
    {
        var before=WenshuReceiptFixture.baseline with{EquippedWeaponType=0,LearnedSkillCount=1,SkillCatalogSha256=new string('d',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2328:1"))).ToLowerInvariant()};
        CombatTestLearnedExecutionSkill skill=new(2328,1,1,true,false,"test-proxy-single-impact",1,1034);
        bool Accept(int mask,int type)=>CombatTestLearnedExecutionContext.Capture(before with{EquippedWeaponType=type},WenshuReceiptFixture.binding.MovementSession,new[]{skill with{WeaponRequirementMask=mask}},2328)is not null;
        Check(Accept(1,0)&&!Accept(1,1)&&!Accept(1,3)&&!Accept(1,-1),"actual_mask1_accepts_type0_rejects_other_weapon_types");
        Check(Accept(1<<15,-1)&&!Accept(1<<15,0)&&Accept(-1,-1)&&Accept(-1,3),"existing_bit15_unarmed_minus1_and_wildcard_semantics_preserved");
    }
    private void Receipts()
    {
        foreach(int index in new[]{3,0})foreach(string outcome in new[]{"hit","miss","lethal"})
        {
            var batch=SavedBatch(outcome,index);bool miss=outcome=="miss",lethal=outcome=="lethal";string suffix=outcome+"_"+index;
            var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            try
            {
                var wrong=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(wrong);var negativeTarget=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
                Check(wrong.Activate(batch.Binding,batch.CombatEpoch)&&!wrong.Play(batch with{SourceClientSkillId=11027},caster,1,negativeTarget,1).CastPlayed&&wrong.SourceChannelSoundCount==0&&wrong.YulongDamageSoundCount==0&&wrong.WubuHitForInspection is null,"wrong_source_no_action_channel_Hit_bwqC_"+suffix);wrong.Invalidate();wrong.QueueFree();negativeTarget.QueueFree();
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"adapter_activate_"+suffix);
                var initial=adapter.Play(batch,caster,1,target,1);
                Check(initial is{CastPlayed:true,FeedbackDeferred:true,ImpactPlayed:false}&&adapter.SourceChannelSoundCount==1&&adapter.YulongDamageSoundCount==0&&adapter.WubuHitForInspection is null&&!target.Dead,"Saved_quan0_no_early_Hit_bwqC_or_death_"+suffix);
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed&&adapter.SourceChannelSoundCount==1,"duplicate_receipt_no_second_action_or_quan_"+suffix);
                adapter.Advance(.565);Check(results.Count==0&&adapter.WubuHitForInspection is null&&adapter.YulongDamageSoundCount==0&&!target.Dead,"no_feedback_Hit_bwqC_or_death565_"+suffix);adapter.Advance(.001);
                Check(results.Count==1&&results[0].ImpactPlayed==!miss&&results[0].TargetDeathPlayed==lethal&&results[0].TargetReactionPlayed==(!miss&&!lethal)&&results[0].DamageTextShown==!miss&&results[0].MissTextShown==miss,"one_exact_saved_feedback566_"+suffix);
                Check(target.Dead==lethal&&adapter.ImpactCount==(miss?0:1)&&adapter.DaxumiHitSoundCount==0&&adapter.SourceChannelSoundCount==1&&adapter.YulongDamageSoundCount==(miss?0:1)&&adapter.YulongDamageSoundPlaying==!miss,"only_Damage_Hurt_starts_Hit_and_independent_bwqC_no_Miss_catalog_"+suffix);
                var effect=adapter.WubuHitForInspection;
                Check(miss?effect is null:effect is not null&&!effect.Finished&&effect.Age==0&&effect.VisibleCount==10,"positive_Damage_constructs_burst10_before_own_lethal_death_"+suffix);
                if(!miss)
                {
                    var socket=effect!.SocketForInspection;float height=index==3?.642f:.0394f;
                    Check(socket==target.ResolveSourceSocket("$hit/1")&&socket!=target.ResolveSourceSocket("$hit/0")&&socket!.Position.DistanceTo(new Vector3(0,height,0))<1e-5f&&effect.GetParent()==socket,"same_actual_10019_10025_hit1_socket_"+suffix);
                    Check(effect.MaterialsForInspection.Count==4&&effect.DisplaysForInspection.Select(d=>d.Layer).Distinct().Count()==4&&effect.AllocatedParticleCount==14,"reused_four_original_layers_14_slots_"+suffix);
                }
                adapter.Advance(.1);Check(results.Count==1&&(miss?adapter.WubuHitVisibleCount==0:adapter.WubuHitVisibleCount==14),"four_layers_rate_boundary666_"+suffix);
                adapter.Advance(.233);Check(caster.CurrentClip==YulongPresentationProfile.ClipName,"nominal899_not_animation_end_"+suffix);
                // Explicitly cross the source tail: this partition otherwise rounds one ULP below .90000004.
                adapter.Advance(.00100004+1e-12);Check(caster.CurrentClip=="idle"&&results.Count==1&&(miss||effect is not null&&!effect.Finished&&adapter.YulongDamageSoundPlaying),"action90000004_independent_Hit_and_bwqC_tail_"+suffix);
                adapter.RetireTarget(batch.TargetId,2);Check(miss||effect is not null&&!effect.Finished&&adapter.YulongDamageSoundPlaying,"wrong_generation_cannot_retire_Hit_or_damage_audio_"+suffix);
                if(!miss){adapter.Advance(1.16499996);Check(effect is not null&&!effect.Finished&&Math.Abs(effect.Age-1.499)<1e-8,"Hit1point5_lifetime_survives_own_lethal_to2065_"+suffix);adapter.Advance(.001);Check(effect!.Finished&&effect.VisibleCount==0,"Hit_retires_exactly2066_"+suffix);}
                adapter.RetireTarget(batch.TargetId,1);adapter.Advance(3);
                Check(results.Count==1&&adapter.WubuHitVisibleCount==0&&adapter.ActiveVisualCount==0&&!adapter.YulongDamageSoundPlaying,"target_retire_cleans_Hit_audio_without_replay_"+suffix);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    private async Task RealtimeLethalTail()
    {
        var batch=SavedBatch("lethal",eventBase:500);var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
        var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
        try
        {
            Check(adapter.Activate(batch.Binding,batch.CombatEpoch)&&adapter.Play(batch,caster,1,target,1).FeedbackDeferred,"realtime_lethal_setup");
            var wrapper=Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();ulong started=Time.GetTicksMsec();
            async Task At(double age){while((Time.GetTicksMsec()-started)/1000d<age)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);adapter.Advance(Math.Max(0,age-wrapper.Age));}
            await At(.565);Check(adapter.YulongDamageSoundCount==0&&adapter.WubuHitForInspection is null&&wrapper.YulongChannelNaturalFinishCount==1&&!wrapper.SoundPlaying,"realtime_quan_finishes_naturally_before566_without_starting_damage");
            await At(.566);Check(target.Dead&&adapter.YulongDamageSoundPlaying&&adapter.WubuHitForInspection is{Finished:false},"realtime_lethal_starts_Hit_bwqC_before_terminal_target_pose");
            var sound=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(p=>p.Playing);bool finished=false;ulong finishTick=0;sound.Finished+=()=>{finished=true;finishTick=Time.GetTicksMsec();};
            await At(.90000004+1e-12);ulong actionEnd=Time.GetTicksMsec();
            Check(caster.CurrentClip=="idle"&&adapter.YulongDamageSoundPlaying&&!finished&&adapter.WubuHitForInspection is{Finished:false},"realtime_bwqC_still_playing_past_original_action_tail_after_lethal");
            await AwaitNaturalFinish(wrapper,wrapper.CastOwner);
            Check(finished&&finishTick>actionEnd&&wrapper.YulongDamageNaturalFinishCount==1&&wrapper.YulongChannelNaturalFinishCount==1&&wrapper.YulongTailTimeoutCount==0&&!adapter.YulongDamageSoundPlaying,"realtime_bwqC_Finished_after_action_no_timeout_or_lethal_cutoff");
            Check(results.Count==1&&adapter.WubuHitForInspection is{Finished:false},"natural_audio_finish_does_not_retire_independent_Hit1point5");
            adapter.Advance(1.16599996);Check(adapter.WubuHitVisibleCount==0,"independent_Hit_ends_after_audio_natural_finish");
        }
        finally{adapter.Invalidate();root.QueueFree();}
    }
    private void Cancellation()
    {
        foreach(string mode in new[]{"retire_before_feedback","retire_after_Hit","detach_after_Hit","invalidate_after_Hit","caster_death_after_Hit","replace_after_Hit","new_target_generation","coarse_step"})
        {
            var batch=SavedBatch("hit");var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            try
            {
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch)&&adapter.Play(batch,caster,1,target,1).FeedbackDeferred,"interruption_setup_"+mode);
                if(mode=="retire_before_feedback")
                {
                    adapter.Advance(.565);adapter.RetireTarget(batch.TargetId,1);adapter.Advance(3);
                    Check(results.Count==1&&!results[0].ImpactPlayed&&!results[0].DamageTextShown&&adapter.WubuHitForInspection is null&&adapter.YulongDamageSoundCount==0&&!adapter.YulongDamageSoundPlaying,"retired_pending_never_fabricates_feedback_Hit_or_bwqC");continue;
                }
                adapter.Advance(mode=="coarse_step"?.716:.666);var old=adapter.WubuHitForInspection!;
                Check(old is not null&&!old.Finished&&old.VisibleCount==14&&adapter.YulongDamageSoundCount==1&&adapter.YulongDamageSoundPlaying,"live_Hit_and_bwqC_setup_"+mode);
                if(mode=="coarse_step")
                {
                    Check(Math.Abs(old.Age-.15)<1e-10&&results.Count==1,"coarse716_uses_only150ms_Hit_remainder");
                    adapter.Advance(1.35);Check(old.Finished&&old.VisibleCount==0&&results.Count==1&&adapter.YulongDamageSoundCount==1,"coarse_Hit_root_end_no_second_feedback_or_bwqC");continue;
                }
                if(mode=="retire_after_Hit")adapter.RetireTarget(batch.TargetId,1);
                if(mode=="detach_after_Hit"){root.RemoveChild(target);root.AddChild(target);adapter.Advance(0);}
                if(mode=="invalidate_after_Hit")adapter.Invalidate();
                if(mode=="caster_death_after_Hit"){caster.UpdateState(Vector3.Zero,false,true,true);adapter.Advance(0);}
                if(mode=="replace_after_Hit")
                {
                    var replacement=SavedBatch("miss",eventBase:100);Check(adapter.Play(replacement,caster,1,target,1).FeedbackDeferred,"new_cast_admitted_replaces_old_Hit_and_audio");
                    Check(old.Finished&&old.VisibleCount==0&&adapter.WubuHitForInspection is null&&!adapter.YulongDamageSoundPlaying,"replacement_clears_old_Hit_bwqC_immediately");
                    old.Advance(1,1);old.Retire(1);adapter.Advance(.566);
                    Check(results.Count==2&&results[^1].MissTextShown&&!results[^1].ImpactPlayed&&adapter.WubuHitForInspection is null&&adapter.YulongDamageSoundCount==1,"replacement_Miss_no_reused_Hit_or_new_catalog_sound");continue;
                }
                if(mode=="new_target_generation")
                {
                    adapter.RetireTarget(batch.TargetId,1);Check(old.Finished&&!adapter.YulongDamageSoundPlaying,"old_generation_Hit_and_audio_retired");
                    var next=SavedBatch("hit",eventBase:100,generation:2);var nextTarget=Actor(root,(uint)next.TargetId,next.TargetModelPath);
                    Check(adapter.Play(next,caster,1,nextTarget,2).FeedbackDeferred,"new_generation_cast_admitted");adapter.Advance(.666);var current=adapter.WubuHitForInspection!;
                    adapter.RetireTarget(batch.TargetId,1);old.Advance(1,1);old.Retire(1);
                    Check(current is not null&&!current.Finished&&current.VisibleCount==14&&current.SocketForInspection==nextTarget.ResolveSourceSocket("$hit/1")&&old.Finished&&adapter.YulongDamageSoundCount==2&&adapter.YulongDamageSoundPlaying,"old_generation_cannot_touch_replacement_Hit_or_bwqC");
                    adapter.RetireTarget(next.TargetId,2);Check(current!.Finished&&!adapter.YulongDamageSoundPlaying,"current_generation_retires_replacement_Hit_and_audio");continue;
                }
                Check(old.Finished&&old.VisibleCount==0&&!adapter.YulongDamageSoundPlaying,"interruption_clears_Hit_bwqC_"+mode);adapter.Advance(3);
                Check(adapter.WubuHitVisibleCount==0&&results.Count==1&&adapter.YulongDamageSoundCount==1,"interruption_no_Hit_audio_or_feedback_replay_"+mode);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_YULONG_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,3,7),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));
            Profiles();WeaponAdmission();await ActionOwner();Receipts();await RealtimeLethalTail();Cancellation();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally
        {
            if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,nativeRenderer=true,nativeDecodedAudio=true,nativeAudioFinished=true,strictSavedReceiptFixtures=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalSector=false,originalGsSubchain=false,UnityParticleParity=false},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(passed?0:1);
        }
    }
}
