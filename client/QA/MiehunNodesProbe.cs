using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.SourceSingle;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Data-specific native QA of GS2451 through the unchanged generic player and adapter.
// Broad engine regressions remain in SourceSingleNodesProbe; no duplicate runtime implementation.
// No TCP/UI/pixel/audibility or original gameplay claim. No runtime resource writes.
public partial class MiehunNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private static SourceSinglePresentationProfile Profile=>SourceSinglePresentationRegistry.Miehun;
    private const string UnicodePath="\u3000\ue813\ue811";
    private void Check([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool yes,string label)
    {if(!yes)throw new InvalidDataException("miehun_probe:"+label);_checks.Add(label);GD.Print("PASS MIEHUN "+label);}
    private static IEnumerable<Node> Nodes(Node root)
    {yield return root;foreach(Node child in root.GetChildren())foreach(var node in Nodes(child))yield return node;}
    private ActorView Actor(Node3D root,uint id,string model)
    {var actor=new ActorView();root.AddChild(actor);actor.Initialize(id,"",model,Colors.White,true);actor.UpdateState(Vector3.Zero,false,false,true);return actor;}
    private static byte[] Read(string path,int cap=2_000_000)=>AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,cap);
    private void Rejects(Action action,string label)
    {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label);}
    private static void PrivateSet<T>(object obj,string name,T value)
    {(obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingFieldException(name)).SetValue(obj,value);}
    private void Profiles()
    {
        Check(SourceSinglePresentationRegistry.Entries.Count()==3&&SourceSinglePresentationRegistry.TryGet(2451,12076,out var profile)&&ReferenceEquals(profile,Profile),"finite_registry_three_reviewed_entries_miehun2451_source12076");
        Check(!SourceSinglePresentationRegistry.TryGet(2451,1034,out _)&&!SourceSinglePresentationRegistry.TryGet(2439,11392,out _)&&!SourceSinglePresentationRegistry.TryGet(2328,1034,out _),"wrong_source_area_and_frozen_legacy_not_registered");
        Check(Profile.TryGetBody(1011,out var body)&&!Profile.TryGetBody(10212,out _),"male1011_only_no_invented_female");
        Check(Profile.WeaponMask==2048&&Profile.WeaponType==11&&Profile.ExecutionKind=="test-proxy-single-impact"&&Profile.MinimumSkillLevel==1&&Profile.MaximumSkillLevel==1&&Profile.OriginalEffectIds.SequenceEqual(new[]{1988}),"original_GS_weaponmask2048_type11_Attack1988_level1_NEW_single_only");
        Check(Profile.DefaultStageDurationsMs.SequenceEqual(new[]{0,400,600,0})&&Profile.FeedbackOffsetMilliseconds==400&&Profile.ChannelOffsetMilliseconds==0&&Profile.NominalEndMilliseconds==1000&&Profile.AutoCastGoTimeMilliseconds==1000,"stage0_400_600_0_feedback400_nominal1000_go1000_separate_fields");
        Check(Profile.ChannelSoundKey is null or ""&&Profile.LoadChannelSound() is null&&Profile.DamageSoundKey=="dgz"&&Profile.OriginalHitKey=="sfx_mj_skr3003_01sf"&&Profile.OriginalHitSocketIndex==0&&Profile.HitStatus.ToString()=="Unresolved","original_empty_Channel_dgz_catalog_unresolved_Hit0");
        byte[] bytes=Read(body!.ProfilePath);var data=Profile.Parse(bytes);
        Check(data.Tracks.Count==126&&data.Tracks.Select(t=>t.Path).Distinct().Count()==42&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1103,"126_original_tracks42paths1103keys");
        Check(data.Tracks.Count(t=>t.Path==UnicodePath)==3&&data.Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()==126,"all_three_Unicode_tracks_preserved_unique");
        Check(data.SourceKeyExtent==1d&&data.PlaybackDurationSeconds==1d&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1&&body.KeyExtent==1d&&body.SerializedStopTime==1,"full_key_tail1_second_and_StopTime1");
        var json=JsonNode.Parse(bytes)!;
        Check(json["GsRootId"]!.GetValue<int>()==2451&&json["SourceClientSkillId"]!.GetValue<int>()==12076&&json["OriginalLevelId"]!.GetValue<int>()==12094&&json["OriginalCastId"]!.GetValue<int>()==12076,"exact_GS_root_source_level_cast_chain");
        Check(Profile.Parse(Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ")).Tracks.Count==126&&Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(json,new JsonSerializerOptions{WriteIndented=true})).Tracks.Count==126,"semantic_whitespace_reserialization_not_hash_or_bytecount_gated");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","OriginalLevelId","OriginalCastId","AppearanceId","ClipKeyExtent"})
        {var bad=JsonNode.Parse(bytes)!;bad[key]=-1;Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"profile_reject_mutated_"+key);}
        var missing=JsonNode.Parse(bytes)!;missing["Tracks"]!.AsArray().RemoveAt(0);Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(missing)),"partial_transform_set_rejected");
        var duplicate=JsonNode.Parse(bytes)!;duplicate["Tracks"]!.AsArray().Add(duplicate["Tracks"]![0]!.DeepClone());Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(duplicate)),"duplicate_path_kind_rejected");
        Rejects(()=>Profile.Parse(Encoding.UTF8.GetBytes("{bad")),"malformed_json_rejected");Rejects(()=>Profile.Load(10212),"female_original_action_missing_rejected");
        byte[] sound=Profile.LoadDamageSound()??throw new InvalidDataException("original_dgz_missing");
        Check(sound.Length==7195&&Convert.ToHexString(SHA256.HashData(sound)).Equals("9cdceaaba43427e33458908088d0181bb2c0a5151234e945f987358e538edfcf",StringComparison.OrdinalIgnoreCase),"QA_only_dgz_original_sha256_and7195bytes");
        var decoded=AudioStreamOggVorbis.LoadFromBuffer(sound);
        Check(decoded is not null&&Math.Abs(decoded.GetLength()-10304d/22050)<=1d/22050,"native_dgz10304frames22050Hz467301587ms");
        Check(.4+decoded!.GetLength()<data.PlaybackDurationSeconds,"dgz_natural_finish867301587_precedes_action1000");
        Check(SourceSinglePresentationRegistry.TryGet(2336,11802,out var previous)&&ReferenceEquals(previous,SourceSinglePresentationRegistry.Qiongtu)&&!ReferenceEquals(previous,Profile),"older2336_descriptor_remains_separate");
    }
    private sealed record Fixture(CombatTestState Before,CombatTestReply Reply,CombatTestActionRequest Command,CombatTestLearnedExecutionContext Context,CombatTestVisualBatch Batch);
    private Fixture Saved(string outcome="hit",long eventBase=0,int generation=1,int skill=2451)
    {
        var binding=WenshuReceiptFixture.binding;bool miss=outcome=="miss",lethal=outcome=="lethal",counter=outcome=="counter";
        int source=skill==2336?11802:12076,mask=skill==2336?32:2048,weapon=skill==2336?5:11;
        var before=WenshuReceiptFixture.baseline with{EquippedWeaponType=weapon,LearnedSkillCount=1,SkillCatalogSha256=new string('d',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(skill+":1"))).ToLowerInvariant()};
        before=before with{Combat=before.Combat! with{LastEventId=eventBase,Monsters=before.Combat!.Monsters.Select(m=>m with{Generation=generation}).ToArray()}};
        CombatTestLearnedExecutionSkill[] skills=[new(skill,1,1,true,false,"test-proxy-single-impact",mask,source)];
        var context=CombatTestLearnedExecutionContext.Capture(before,binding.MovementSession,skills,skill);
        Check(context is not null&&CombatTestLearnedExecutionContext.Capture(before with{EquippedWeaponType=0},binding.MovementSession,skills,skill)is null,"learned_exact_weapon_admission_"+skill+"_"+outcome+"_"+eventBase);
        var m=before.Combat!.Monsters[3];int after=lethal?0:miss?m.Hp:m.Hp-25,playerAfter=counter?0:before.Hp;
        var q=WenshuReceiptFixture.Command(skill) with{TargetId=m.EntityId,TargetGeneration=generation,ExpectedTargetRevision=m.Revision,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision};
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int hb,int ha,int? pb=null,int? pa=null)=>events.Add(new(eventBase+events.Count+1,q.OperationId,kind,skill,1,m.EntityId,generation,damage,hb,ha,pb??before.Hp,pa??before.Hp,before.Mana,before.Mana-1,1000));
        Add("Cast",0,m.Hp,m.Hp);Add(miss?"Miss":"Damage",m.Hp-after,m.Hp,after);if(!miss)Add("Hurt",0,after,after);if(lethal)Add("Death",0,0,0);if(counter)Add("PlayerDeath",before.Hp,after,after,before.Hp,0);Add("Completed",0,after,after,playerAfter,playerAfter);
        var state=before with{Revision=before.Revision+1,ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Hp=playerAfter,Mana=before.Mana-1,Combat=before.Combat with{Monsters=before.Combat.Monsters.Select(n=>n.EntityId==m.EntityId?n with{Revision=n.Revision+1,Hp=after,Lifecycle=lethal?"dead":"alive"}:n).ToArray(),Events=events,LastEventId=events[^1].EventId}};
        var reply=new CombatTestReply{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state};
        var receipts=Fresh(before);Check(receipts.TryConsume(binding,reply,q,context,out var batch)&&batch.SourceClientSkillId==source,"strict_Saved_receipt_"+skill+"_"+outcome+"_"+eventBase);
        return new(before,reply,q,context!,batch!);
    }
    private static CombatTestVisualReceipts Fresh(CombatTestState before)
    {var r=new CombatTestVisualReceipts();if(!r.Bind(WenshuReceiptFixture.binding)||!r.ObserveSnapshot(WenshuReceiptFixture.binding,before))throw new InvalidDataException("fixture_baseline:"+r.Diagnostic);return r;}
    private void ReceiptGates()
    {
        var f=Saved();var b=f.Batch.Binding;var r=Fresh(f.Before);
        bool Consume(CombatTestReply reply,CombatTestActionRequest q)=>Fresh(f.Before).TryConsume(b,reply,q,f.Context,out _);
        foreach(int level in new[]{0,2})Check(!Consume(f.Reply,f.Command with{SkillLevel=level}),"actual_learned_receipt_rejects_requested_level_"+level);
        CombatTestLearnedExecutionSkill[] skills=[new(2451,1,1,true,false,"test-proxy-single-impact",2048,12076)];
        foreach(int weapon in new[]{-1,0,3,5,10,12,14,15})Check(CombatTestLearnedExecutionContext.Capture(f.Before with{EquippedWeaponType=weapon},b.MovementSession,skills,2451)is null,"actual_learned_context_rejects_weapon_"+weapon);
        Check(!Consume(f.Reply with{Saved=false},f.Command)&&!Consume(f.Reply with{WasReplay=true},f.Command),"unsaved_and_replay_never_presented");
        Check(!Consume(f.Reply,f.Command with{OperationId=new string('e',32)})&&!Consume(f.Reply,f.Command with{ExpectedTargetRevision=2})&&!Consume(f.Reply,f.Command with{TargetGeneration=2}),"wrong_operation_revision_target_generation_rejected");
        Check(!Fresh(f.Before).TryConsume(b with{ViewEpoch=2},f.Reply,f.Command,f.Context,out _)&&!Consume(f.Reply,f.Command with{CombatEpoch=new string('e',32)}),"old_view_epoch_and_combat_epoch_rejected");
        var savedState=f.Reply.State!;var savedCombat=savedState.Combat!;var events=savedCombat.Events;
        foreach(string kind in new[]{"Hurt","Damage"})
        {var bad=kind=="Hurt"?events.Where(e=>e.Kind!="Hurt").ToArray():events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray();Check(!Consume(f.Reply with{State=savedState with{Combat=savedCombat with{Events=bad}}},f.Command),"invalid_positive_hit_receipt_"+kind);}
        Check(r.TryConsume(b,f.Reply,f.Command,f.Context,out _)&&!r.TryConsume(b,f.Reply,f.Command,f.Context,out _)&&r.Watermark==f.Batch.LastEventId,"duplicate_Saved_consumed_once_watermark");
        r=Fresh(f.Before);Check(r.ObserveSnapshot(b,savedState)&&!r.TryConsume(b,f.Reply,f.Command,f.Context,out _),"ordinary_poll_advances_watermark_without_replaying_history");
    }
    private void DecoderBoundary()
    {
        // Private finite decoder only: this is not a claim of production I/O
        // failure injection, nor of receipt one-shot state after an I/O failure.
        var player=new SourceSinglePresentationPlayer();AddChild(player);
        try
        {
            var method=typeof(SourceSinglePresentationPlayer).GetMethod("StartSound",BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingMethodException("StartSound");
            foreach(var value in new[]{(Name:"missing",Data:(byte[]?)null),(Name:"non_ogg",Data:(byte[]?)new byte[]{1,2,3,4}),(Name:"oversize",Data:(byte[]?)new byte[1_048_577])})
            {
                bool rejected=false;
                try{method.Invoke(player,new object?[]{value.Data,true});}
                catch(TargetInvocationException error)when(error.InnerException is InvalidDataException){rejected=true;}
                Check(rejected&&player.DamageSoundCount==0&&!player.DamageSoundPlaying,"bounded_audio_decoder_reject_"+value.Name);
            }
        }
        finally{player.QueueFree();}
    }
    private async Task PlayerAndAudio()
    {
        var f=Saved();var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)f.Batch.TargetId,f.Batch.TargetModelPath);
        var player=new SourceSinglePresentationPlayer();root.AddChild(player);int due=0,retired=0;
        bool Begin(long owner)=>player.Begin(owner,Profile,caster,target,_=>due++,_=>retired++);
        try
        {
            Check(Begin(1)&&player.CastPlayed&&player.AnimationActive&&!player.DamageSoundPlaying&&player.ChannelSoundCount==0,"new_player_real_action_without_empty_Channel_sound");
            var sampler=player.SamplerForInspection;Check(sampler is not null&&sampler.BoundTrackCount==126&&sampler.Data!.Tracks.Count(t=>t.Path==UnicodePath)==3,"native126_bindings_including_extra_Unicode_node");
            player.Advance(1,.399);Check(due==0&&!player.FeedbackDue&&!player.PlayDamageSound(1,f.Batch,1),"no_feedback_or_dgz_before400");
            bool exact=sampler!.Data!.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false});});
            Check(exact&&sampler.ReadBoundPose(UnicodePath)is not null,"all126_real_Hermite_poses_match_at399ms");
            player.Advance(1,.001);Check(due==1&&player.FeedbackDue,"one_feedback_at400ms");
            Check(!player.PlayDamageSound(0,f.Batch,1)&&!player.PlayDamageSound(1,f.Batch,2)&&!player.PlayDamageSound(1,f.Batch with{SourceClientSkillId=1034},1),"damage_sound_wrong_owner_life_source_rejected");
            Check(!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Where(e=>e.Kind!="Hurt").ToArray()},1)&&!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray()},1),"sound_requires_positive_Damage_and_Hurt");
            Check(player.PlayDamageSound(1,f.Batch,1)&&player.DamageSoundPlaying&&player.DamageSoundCount==1&&!player.PlayDamageSound(1,f.Batch,1),"one_dgz_after_exact_receipt_feedback");
            player.Advance(1,.599);Check(player.AnimationActive&&!sampler.Completed&&caster.CurrentClip==sampler.Data!.ClipName,"original_action_active_at999ms");
            player.Advance(1,.001+1e-12);Check(sampler.Completed&&!player.AnimationActive&&caster.CurrentClip=="idle"&&player.DamageSoundPlaying,"same_tick_action1000_releases_pose_preserves_audio");
            await Until(()=>!player.Active,()=>player.Advance(1,0),"natural_dgz_finish");
            Check(player.DamageNaturalFinishCount==1&&player.DamageTimeoutCount==0&&player.ChannelSoundCount==0,"native_dgz_Finished_only_no_empty_channel_timeout");
            Check(!Begin(1),"retired_owner_replay_denied");
            Check(player.Begin(2,Profile,caster,target,o=>{due++;player.PlayDamageSound(o,f.Batch,1);},_=>retired++),"coarse_new_owner_begin");player.Advance(2,2);
            Check(!player.AnimationActive&&player.DamageSoundPlaying&&player.DamageSoundCount==2&&due==2,"coarse2s_starts_sound_once_without_consuming_new_wallclock_tail");
            var oldSound=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            Check(Begin(3),"replacement_owner_begin");int natural=player.DamageNaturalFinishCount;player.Retire(2);player.Advance(2,9);oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(player.Active&&player.CastOwner==3&&player.AnimationActive&&!player.DamageSoundPlaying&&player.DamageNaturalFinishCount==natural&&due==2,"stale_owner_and_Finished_cannot_touch_replacement");
            player.Advance(3,.4);Check(player.PlayDamageSound(3,f.Batch,1),"wallclock_timeout_setup");
            PrivateSet(player,"_damageTimeoutMilliseconds",1d);
            await Until(()=>!player.DamageSoundPlaying,()=>player.Advance(3,0),"bounded_audio_timeout");
            Check(player.DamageTimeoutCount==1&&player.DamageNaturalFinishCount==natural&&player.AnimationActive,"timeout_releases_only_audio_preserves_independent_action");player.Retire(3);
            Check(Begin(4)&&player.CastPlayed&&player.AnimationActive,"natural_audio_before_action_end_begin");player.Advance(4,.4);Check(player.PlayDamageSound(4,f.Batch,1),"natural_audio_before_action_end_start");
            string AudioActionState()=>"natural="+player.DamageNaturalFinishCount+";expected="+(natural+1)+";timeout="+player.DamageTimeoutCount+";active="+player.Active+";animation="+player.AnimationActive+";cast="+player.CastPlayed+";clip="+caster.CurrentClip+";age="+player.Age+";diagnostic="+player.Diagnostic;
            try{await Until(()=>player.DamageNaturalFinishCount==natural+1&&!player.DamageSoundPlaying,()=>player.Advance(4,0),"natural_dgz_Finished_signal_while_animation_clock_paused");}
            catch(Exception error){throw new InvalidDataException("natural_dgz_wait:"+AudioActionState(),error);}
            bool independent=player.DamageNaturalFinishCount==natural+1&&player.AnimationActive&&player.Active&&caster.CurrentClip=="skill_mj_3003_m1";
            Check(independent,"natural_dgz_finish_does_not_retire_independent_action"+(independent?"":":"+AudioActionState()));
            player.Advance(4,.6+1e-12);Check(!player.Active&&caster.CurrentClip=="idle","independent_action_finishes_after_natural_audio");
            Check(!Nodes(player).OfType<MeshInstance3D>().Any()&&!Nodes(player).OfType<ZhanmoWeaponTrail>().Any(),"no_invented_ready_go_or_unresolved_Hit_renderer");
        }
        finally{player.Retire(player.CastOwner);root.QueueFree();}
    }
    private async Task Until(Func<bool> finished,Action advance,string label)
    {ulong until=Time.GetTicksMsec()+3000;while(!finished()&&Time.GetTicksMsec()<until){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);advance();}Check(finished(),label);}
    private void AdapterFeedback()
    {
        foreach(string outcome in new[]{"hit","miss","lethal","counter"})
        {
            var f=Saved(outcome);var batch=f.Batch;var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            var projection=new CombatTestMonsterProjection();Check(projection.Bind(batch.Binding)&&projection.TryApply(batch.Binding,f.Before),"projection_baseline_"+outcome);
            void Reconcile(){foreach(var m in projection.Frame!.Monsters.Where(m=>m.EntityId==batch.TargetId))if(!adapter.HoldsSourceSingleLife(projection.Frame!,m,target))target.ReconcileActiveSkillLife(!m.Alive);}
            adapter.PresentationHoldChanged+=Reconcile;
            try
            {
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"activate_"+outcome);var initial=adapter.Play(batch,caster,1,target,1);
                Check(initial.CastPlayed&&!initial.ImpactPlayed&&initial.FeedbackDeferred==(outcome!="counter")&&adapter.SourceChannelSoundCount==0&&adapter.WubuHitForInspection is null,"exact_new_action_no_Channel_or_substitute_Hit_"+outcome);
                Check(projection.TryApply(batch.Binding,f.Reply.State!),"immediate_authoritative_saved_snapshot_"+outcome);Reconcile();
                Check(projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId).Hp==f.Reply.State!.Combat!.Monsters.Single(m=>m.EntityId==batch.TargetId).Hp,"HP_independent_of_visual_clock_"+outcome);
                if(outcome=="counter")
                {
                    Check(initial.CasterCastRetired&&initial.TargetReactionPlayed&&initial.DamageTextShown&&!adapter.SourceSingleFeedbackPending&&adapter.SourceSingleDamageSoundCount==0&&caster.CurrentClip=="idle","counter_lethal_retires_caster_immediate_saved_feedback_without_dgz");adapter.Advance(2);Check(results.Count==0,"counter_no_delayed_second_feedback");continue;
                }
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed,"duplicate_adapter_saved_once_"+outcome);
                adapter.Advance(.399);Check(results.Count==0&&adapter.SourceSingleDamageSoundCount==0&&!target.Dead,"no_feedback_or_dgz399_"+outcome);
                if(outcome=="lethal")
                {
                    var m=projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId);
                    Check(m.Hp==0&&!m.Alive&&adapter.HoldsSourceSingleLife(projection.Frame!,m,target)&&!target.Dead,"canonical_HP0_with_exact_visual_life_hold");
                    Check(!adapter.HoldsSourceSingleLife(projection.Frame! with{Binding=batch.Binding with{ViewEpoch=2}},m,target)&&!adapter.HoldsSourceSingleLife(projection.Frame!,m with{Generation=2},target),"hold_never_leaks_to_old_view_or_new_life");
                    Check(projection.TryApply(batch.Binding,f.Reply.State!),"ordinary_poll_retains_authoritative_death");Reconcile();Check(!target.Dead,"ordinary_poll_does_not_cut_exact_pending_pose");
                }
                adapter.Advance(.001);bool miss=outcome=="miss",lethal=outcome=="lethal";
                Check(results.Count==1&&!results[0].ImpactPlayed&&results[0].TargetDeathPlayed==lethal&&results[0].TargetReactionPlayed==(!miss&&!lethal)&&results[0].DamageTextShown==!miss&&results[0].MissTextShown==miss,"single_exact_Saved_feedback400_"+outcome);
                Check(target.Dead==lethal&&!adapter.SourceSingleFeedbackPending&&adapter.SourceSingleDamageSoundCount==(miss?0:1)&&adapter.SourceSingleDamageSoundPlaying==!miss&&adapter.WubuHitForInspection is null&&adapter.ImpactCount==0,"only_positive_Damage_Hurt_dgz_no_fake_Hit_"+outcome);
                adapter.Advance(.599);Check(caster.CurrentClip=="skill_mj_3003_m1","original_action_active999_"+outcome);
                adapter.Advance(.001+1e-12);Check(caster.CurrentClip=="idle"&&results.Count==1&&(miss||adapter.SourceSingleDamageSoundPlaying),"keytail1000_releases_pose_preserves_independent_sound_"+outcome);
                adapter.RetireTarget(batch.TargetId,2);Check(miss||adapter.SourceSingleDamageSoundPlaying,"wrong_life_cannot_retire_audio_"+outcome);
                adapter.RetireTarget(batch.TargetId,1);adapter.Advance(2);Check(!adapter.SourceSingleDamageSoundPlaying&&results.Count==1,"exact_life_retire_stops_audio_without_feedback_replay_"+outcome);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    private void DescriptorSupersession()
    {
        var root=new Node3D();AddChild(root);var f=Saved();var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)f.Batch.TargetId,f.Batch.TargetModelPath);
        var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
        try
        {
            Check(adapter.Activate(f.Batch.Binding,f.Batch.CombatEpoch)&&adapter.Play(f.Batch,caster,1,target,1).FeedbackDeferred,"miehun_to_qiongtu_begin");adapter.Advance(.4);
            var player=adapter.SourceSinglePlayerForInspection!;long miehunOwner=player.CastOwner;var dgz=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            var qiongtu=Saved(eventBase:100,skill:2336);Check(adapter.Play(qiongtu.Batch,caster,1,target,1).FeedbackDeferred,"2451_to2336_new_descriptor_admitted");
            long qiongtuOwner=player.CastOwner;
            Check(ReferenceEquals(player,adapter.SourceSinglePlayerForInspection)&&qiongtuOwner>miehunOwner&&!dgz.Playing&&caster.CurrentClip=="skill_gb_2004_m1"&&adapter.SourceSingleFeedbackPending,"same_generic_player_replaces2451_with2336_and_retires_dgz");
            adapter.Advance(.165);Check(results.Count==1&&adapter.SourceSingleDamageSoundCount==1,"2336_keeps_original_feedback_before166");adapter.Advance(.001);
            var qsgf=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            Check(results.Count==2&&adapter.SourceSingleDamageSoundCount==2&&Math.Abs(qsgf.Stream.GetLength()-6848d/22050)<=1d/22050,"2336_keeps_original166_qsgf_descriptor");
            var next=Saved("miss",200);Check(adapter.Play(next.Batch,caster,1,target,1).FeedbackDeferred,"2336_to2451_new_descriptor_admitted");
            Check(!qsgf.Playing&&caster.CurrentClip=="skill_mj_3003_m1"&&Nodes(caster).OfType<ZhanmoSourceAnimation>().Count(s=>!s.Finished)==1,"only_one_exclusive_sampler_after_descriptor_swap_back");
            player.Retire(miehunOwner);player.Advance(miehunOwner,2);dgz.EmitSignal(AudioStreamPlayer.SignalName.Finished);player.Retire(qiongtuOwner);qsgf.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(player.Active&&player.AnimationActive&&caster.CurrentClip=="skill_mj_3003_m1"&&!adapter.SourceSingleDamageSoundPlaying,"stale_both_descriptor_owners_and_Finished_cannot_clear_new_cast");
            int count=results.Count;adapter.Advance(.399);Check(results.Count==count,"replacement2451_still_waits399");adapter.Advance(.001);
            Check(results.Count==count+1&&results[^1].MissTextShown&&adapter.SourceSingleDamageSoundCount==2,"replacement2451_Miss_no_dgz_or_stale_qsgf");
            adapter.Advance(.6+1e-12);Check(caster.CurrentClip=="idle"&&!player.Active,"replacement2451_Miss_finishes_at_original1s");
        }
        finally{adapter.Invalidate();root.QueueFree();}
    }
    private void RejectedCapabilities()
    {
        foreach(string mode in new[]{"female","wrong_source","area_kind","level0","level2","missing_Unicode","ambiguous_Unicode"})
        {
            var f=Saved();var batch=f.Batch;var root=new Node3D();AddChild(root);var caster=Actor(root,10,mode=="female"?ZhanmoSourceData.FemaleModelPath:ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);
            try
            {
                if(mode is "missing_Unicode" or "ambiguous_Unicode")
                {
                    var original=Nodes(caster).OfType<Node3D>().Single(n=>n.Name.ToString()==UnicodePath);
                    if(mode=="missing_Unicode")original.Name="qa_missing_unicode_node";
                    else{var holder=new Node3D{Name="QA_AmbiguousHolder"};original.GetParent().AddChild(holder);holder.AddChild(new Node3D{Name=UnicodePath});}
                }
                if(mode=="wrong_source")batch=batch with{SourceClientSkillId=11802};
                if(mode=="area_kind")batch=batch with{ExecutionKind="test-proxy-circle-pulse"};
                if(mode=="level0")batch=batch with{SkillLevel=0};
                if(mode=="level2")batch=batch with{SkillLevel=2};
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"negative_activate_"+mode);var result=adapter.Play(batch,caster,1,target,1);
                Check(!result.CastPlayed&&!result.FeedbackDeferred&&!result.ImpactPlayed&&adapter.SourceSingleDamageSoundCount==0&&adapter.WubuHitForInspection is null&&Nodes(caster).OfType<ZhanmoSourceAnimation>().All(s=>s.Finished),"unsupported2451_capability_no_action_sound_or_fake_Hit_"+mode);
                if(mode=="area_kind")Check(!result.DamageTextShown&&!result.MissTextShown&&!result.TargetReactionPlayed&&!result.TargetDeathPlayed,"2451_single_entry_cannot_emit_area_feedback");
                if(mode is "female" or "missing_Unicode" or "ambiguous_Unicode")Check(result.DamageTextShown&&result.TargetReactionPlayed,"missing2451_action_does_not_suppress_saved_feedback_"+mode);
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed,"rejected2451_capability_consumed_once_"+mode);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_MIEHUN_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,3,7),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));
            Profiles();ReceiptGates();DecoderBoundary();await PlayerAndAudio();AdapterFeedback();DescriptorSupersession();RejectedCapabilities();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally
        {
            if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,nativeOriginal126Bindings=true,nativeDecodedAudio=true,nativeAudioFinished=true,qaReflectionTimeout=true,strictSavedReceiptFixtures=true,actualWeaponAndLearnedLevelAdmission=true,descriptorOnlyOnUnchangedGenericPlayer=true,descriptor2336SwapRegression=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalHitRestored=false,missingOrCorruptProductionAudioIoInjected=false,legacyEngineRegression="existing_SourceSingleNodesProbe"},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(passed?0:1);
        }
    }
}
