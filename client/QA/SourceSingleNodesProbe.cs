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

// Focused native QA of the finite new single player, original126 curves and exact
// Saved receipts. Legacy area and four-layer Hit remain in their existing probes.
// No TCP/UI/pixel/audibility or original gameplay claim. No runtime resource writes.
public partial class SourceSingleNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private static SourceSinglePresentationProfile Profile=>SourceSinglePresentationRegistry.Qiongtu;
    private const string UnicodePath="\u3000\ue813\ue811";
    private void Check([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool yes,string label)
    {if(!yes)throw new InvalidDataException("source_single_probe:"+label);_checks.Add(label);GD.Print("PASS SOURCE_SINGLE "+label);}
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
        Check(SourceSinglePresentationRegistry.Entries.Count()==3&&SourceSinglePresentationRegistry.TryGet(2336,11802,out var profile)&&ReferenceEquals(profile,Profile),"finite_registry_three_reviewed_entries_2336_source11802_unchanged");
        Check(!SourceSinglePresentationRegistry.TryGet(2336,1034,out _)&&!SourceSinglePresentationRegistry.TryGet(2439,11392,out _)&&!SourceSinglePresentationRegistry.TryGet(2328,1034,out _),"wrong_source_area_and_frozen_legacy_not_registered");
        Check(Profile.TryGetBody(1011,out var body)&&!Profile.TryGetBody(10212,out _),"male1011_only_no_invented_female");
        Check(Profile.WeaponMask==32&&Profile.WeaponType==5&&Profile.ExecutionKind=="test-proxy-single-impact"&&Profile.MinimumSkillLevel==1&&Profile.MaximumSkillLevel==1&&Profile.OriginalEffectIds.SequenceEqual(new[]{1503}),"original_GS_weaponmask32_type5_Attack1503_level1_NEW_single_only");
        Check(Profile.FeedbackOffsetMilliseconds==166&&Profile.ChannelOffsetMilliseconds==0&&Profile.NominalEndMilliseconds==598&&Profile.AutoCastGoTimeMilliseconds==833,"feedback166_nominal598_go833_distinct");
        Check(Profile.ChannelSoundKey is null or ""&&Profile.LoadChannelSound() is null&&Profile.DamageSoundKey=="qsgf"&&Profile.OriginalHitKey=="sfx_gb_skr2004_sf"&&Profile.OriginalHitSocketIndex==0&&Profile.HitStatus.ToString()=="Unresolved","original_empty_Channel_qsgf_catalog_unresolved_Hit0");
        byte[] bytes=Read(body!.ProfilePath);var data=Profile.Parse(bytes);
        Check(data.Tracks.Count==126&&data.Tracks.Select(t=>t.Path).Distinct().Count()==42&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==973,"126_original_tracks42paths973keys");
        Check(data.Tracks.Count(t=>t.Path==UnicodePath)==3&&data.Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()==126,"all_three_Unicode_tracks_preserved_unique");
        Check(data.SourceKeyExtent==.8333334&&data.PlaybackDurationSeconds==.8333334&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1&&body.KeyExtent==.8333334&&body.SerializedStopTime==1,"full_key_tail8333334_separate_StopTime1");
        var json=JsonNode.Parse(bytes)!;
        Check(json["GsRootId"]!.GetValue<int>()==2336&&json["SourceClientSkillId"]!.GetValue<int>()==11802&&json["OriginalLevelId"]!.GetValue<int>()==11820&&json["OriginalCastId"]!.GetValue<int>()==11802,"exact_GS_root_source_level_cast_chain");
        Check(Profile.Parse(Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ")).Tracks.Count==126&&Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(json,new JsonSerializerOptions{WriteIndented=true})).Tracks.Count==126,"semantic_whitespace_reserialization_not_hash_or_bytecount_gated");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","OriginalLevelId","OriginalCastId","AppearanceId","ClipKeyExtent"})
        {var bad=JsonNode.Parse(bytes)!;bad[key]=-1;Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"profile_reject_mutated_"+key);}
        var missing=JsonNode.Parse(bytes)!;missing["Tracks"]!.AsArray().RemoveAt(0);Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(missing)),"partial_transform_set_rejected");
        var duplicate=JsonNode.Parse(bytes)!;duplicate["Tracks"]!.AsArray().Add(duplicate["Tracks"]![0]!.DeepClone());Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(duplicate)),"duplicate_path_kind_rejected");
        Rejects(()=>Profile.Parse(Encoding.UTF8.GetBytes("{bad")),"malformed_json_rejected");Rejects(()=>Profile.Load(10212),"female_original_action_missing_rejected");
        byte[] sound=Profile.LoadDamageSound()??throw new InvalidDataException("original_qsgf_missing");
        Check(sound.Length==8731&&Convert.ToHexString(SHA256.HashData(sound)).Equals("6ff9abbb11d9a4d871dfc9fa96ee0c819a26821c8583f395671641b74873371c",StringComparison.OrdinalIgnoreCase),"QA_only_qsgf_original_sha256_and8731bytes");
        var decoded=AudioStreamOggVorbis.LoadFromBuffer(sound);
        Check(decoded is not null&&Math.Abs(decoded.GetLength()-6848d/22050)<=1d/22050,"native_qsgf6848frames22050Hz310566893ms");
        Check(.166+decoded!.GetLength()<data.PlaybackDurationSeconds,"qsgf_natural_finish476566893_precedes_action8333334");
        foreach(int skill in new[]{24,2452,2458})Check(ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath,skill),"existing_female_support_unchanged_"+skill);
    }
    private sealed record Fixture(CombatTestState Before,CombatTestReply Reply,CombatTestActionRequest Command,CombatTestLearnedExecutionContext Context,CombatTestVisualBatch Batch);
    private Fixture Saved(string outcome="hit",long eventBase=0,int generation=1,int skill=2336)
    {
        var binding=WenshuReceiptFixture.binding;bool miss=outcome=="miss",lethal=outcome=="lethal",counter=outcome=="counter";
        int source=skill==24?11036:11802,mask=skill==24?8:32,weapon=skill==24?3:5;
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
            player.Advance(1,.165);Check(due==0&&!player.FeedbackDue&&!player.PlayDamageSound(1,f.Batch,1),"no_feedback_or_qsgf_before166");
            bool exact=sampler!.Data!.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false});});
            Check(exact&&sampler.ReadBoundPose(UnicodePath)is not null,"all126_real_Hermite_poses_match_at165ms");
            player.Advance(1,.001);Check(due==1&&player.FeedbackDue,"one_feedback_at166ms");
            Check(!player.PlayDamageSound(0,f.Batch,1)&&!player.PlayDamageSound(1,f.Batch,2)&&!player.PlayDamageSound(1,f.Batch with{SourceClientSkillId=1034},1),"damage_sound_wrong_owner_life_source_rejected");
            Check(!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Where(e=>e.Kind!="Hurt").ToArray()},1)&&!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray()},1),"sound_requires_positive_Damage_and_Hurt");
            Check(player.PlayDamageSound(1,f.Batch,1)&&player.DamageSoundPlaying&&player.DamageSoundCount==1&&!player.PlayDamageSound(1,f.Batch,1),"one_qsgf_after_exact_receipt_feedback");
            player.Advance(1,.432);Check(player.AnimationActive&&!sampler.Completed&&caster.CurrentClip==sampler.Data!.ClipName,"nominal598_does_not_cut_full_key_tail");
            player.Advance(1,.2353334+1e-12);Check(sampler.Completed&&!player.AnimationActive&&caster.CurrentClip=="idle"&&player.DamageSoundPlaying,"same_tick_action8333334_releases_pose_preserves_audio");
            await Until(()=>!player.Active,()=>player.Advance(1,0),"natural_qsgf_finish");
            Check(player.DamageNaturalFinishCount==1&&player.DamageTimeoutCount==0&&player.ChannelSoundCount==0,"native_qsgf_Finished_only_no_empty_channel_timeout");
            Check(!Begin(1),"retired_owner_replay_denied");
            Check(player.Begin(2,Profile,caster,target,o=>{due++;player.PlayDamageSound(o,f.Batch,1);},_=>retired++),"coarse_new_owner_begin");player.Advance(2,2);
            Check(!player.AnimationActive&&player.DamageSoundPlaying&&player.DamageSoundCount==2&&due==2,"coarse2s_starts_sound_once_without_consuming_new_wallclock_tail");
            var oldSound=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            Check(Begin(3),"replacement_owner_begin");int natural=player.DamageNaturalFinishCount;player.Retire(2);player.Advance(2,9);oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(player.Active&&player.CastOwner==3&&player.AnimationActive&&!player.DamageSoundPlaying&&player.DamageNaturalFinishCount==natural&&due==2,"stale_owner_and_Finished_cannot_touch_replacement");
            player.Advance(3,.166);Check(player.PlayDamageSound(3,f.Batch,1),"wallclock_timeout_setup");
            PrivateSet(player,"_damageTimeoutMilliseconds",1d);
            await Until(()=>!player.DamageSoundPlaying,()=>player.Advance(3,0),"bounded_audio_timeout");
            Check(player.DamageTimeoutCount==1&&player.DamageNaturalFinishCount==natural&&player.AnimationActive,"timeout_releases_only_audio_preserves_independent_action");player.Retire(3);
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
                    Check(initial.CasterCastRetired&&initial.TargetReactionPlayed&&initial.DamageTextShown&&!adapter.SourceSingleFeedbackPending&&adapter.SourceSingleDamageSoundCount==0&&caster.CurrentClip=="idle","counter_lethal_retires_caster_immediate_saved_feedback_without_qsgf");adapter.Advance(2);Check(results.Count==0,"counter_no_delayed_second_feedback");continue;
                }
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed,"duplicate_adapter_saved_once_"+outcome);
                adapter.Advance(.165);Check(results.Count==0&&adapter.SourceSingleDamageSoundCount==0&&!target.Dead,"no_feedback_or_qsgf165_"+outcome);
                if(outcome=="lethal")
                {
                    var m=projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId);
                    Check(m.Hp==0&&!m.Alive&&adapter.HoldsSourceSingleLife(projection.Frame!,m,target)&&!target.Dead,"canonical_HP0_with_exact_visual_life_hold");
                    Check(!adapter.HoldsSourceSingleLife(projection.Frame! with{Binding=batch.Binding with{ViewEpoch=2}},m,target)&&!adapter.HoldsSourceSingleLife(projection.Frame!,m with{Generation=2},target),"hold_never_leaks_to_old_view_or_new_life");
                    Check(projection.TryApply(batch.Binding,f.Reply.State!),"ordinary_poll_retains_authoritative_death");Reconcile();Check(!target.Dead,"ordinary_poll_does_not_cut_exact_pending_pose");
                }
                adapter.Advance(.001);bool miss=outcome=="miss",lethal=outcome=="lethal";
                Check(results.Count==1&&!results[0].ImpactPlayed&&results[0].TargetDeathPlayed==lethal&&results[0].TargetReactionPlayed==(!miss&&!lethal)&&results[0].DamageTextShown==!miss&&results[0].MissTextShown==miss,"single_exact_Saved_feedback166_"+outcome);
                Check(target.Dead==lethal&&!adapter.SourceSingleFeedbackPending&&adapter.SourceSingleDamageSoundCount==(miss?0:1)&&adapter.SourceSingleDamageSoundPlaying==!miss&&adapter.WubuHitForInspection is null&&adapter.ImpactCount==0,"only_positive_Damage_Hurt_qsgf_no_fake_Hit_"+outcome);
                adapter.Advance(.432);Check(caster.CurrentClip=="skill_gb_2004_m1","nominal598_not_action_end_"+outcome);
                adapter.Advance(.2353334+1e-12);Check(caster.CurrentClip=="idle"&&results.Count==1&&(miss||adapter.SourceSingleDamageSoundPlaying),"keytail8333334_releases_pose_without_sound_lifetime_coupling_"+outcome);
                adapter.RetireTarget(batch.TargetId,2);Check(miss||adapter.SourceSingleDamageSoundPlaying,"wrong_life_cannot_retire_audio_"+outcome);
                adapter.RetireTarget(batch.TargetId,1);adapter.Advance(2);Check(!adapter.SourceSingleDamageSoundPlaying&&results.Count==1,"exact_life_retire_stops_audio_without_feedback_replay_"+outcome);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    private void CancellationAndHold()
    {
        foreach(string mode in new[]{"retire","detach","reparent","invalidate","caster_death","new_binding"})
        {
            var f=Saved("lethal");var batch=f.Batch;var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            var projection=new CombatTestMonsterProjection();projection.Bind(batch.Binding);projection.TryApply(batch.Binding,f.Before);
            void Reconcile(){var m=projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId);if(!adapter.HoldsSourceSingleLife(projection.Frame!,m,target))target.ReconcileActiveSkillLife(!m.Alive);}
            adapter.PresentationHoldChanged+=Reconcile;
            try
            {
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch)&&adapter.Play(batch,caster,1,target,1).FeedbackDeferred,"hold_cancel_setup_"+mode);
                Check(projection.TryApply(batch.Binding,f.Reply.State!),"cancel_authoritative_HP0_"+mode);Reconcile();adapter.Advance(.165);Check(!target.Dead,"pending_alive_pose_"+mode);
                if(mode=="retire")adapter.RetireTarget(batch.TargetId,1);
                if(mode=="detach"){root.RemoveChild(target);root.AddChild(target);adapter.Advance(0);}
                if(mode=="reparent"){var other=new Node3D();root.AddChild(other);target.Reparent(other);adapter.Advance(0);}
                if(mode=="invalidate")adapter.Invalidate();
                if(mode=="caster_death"){caster.UpdateState(Vector3.Zero,false,true,true);adapter.Advance(0);}
                if(mode=="new_binding"){adapter.Invalidate();Check(adapter.Activate(batch.Binding with{ViewEpoch=2},new string('e',32)),"new_view_activated_after_retirement");}
                Check(!adapter.SourceSingleFeedbackPending&&target.Dead&&results.Count==1&&!results[0].DamageTextShown&&!results[0].TargetDeathPlayed&&adapter.SourceSingleDamageSoundCount==0,"cancel_releases_hold_immediately_to_saved_terminal_pose_"+mode);
                adapter.Advance(2);Check(results.Count==1&&!adapter.SourceSingleDamageSoundPlaying,"cancel_no_late_sound_feedback_"+mode);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    private void SupersedeAndLife()
    {
        var root=new Node3D();AddChild(root);var f=Saved();var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)f.Batch.TargetId,f.Batch.TargetModelPath);
        var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
        try
        {
            Check(adapter.Activate(f.Batch.Binding,f.Batch.CombatEpoch)&&adapter.Play(f.Batch,caster,1,target,1).FeedbackDeferred,"supersede_source_begin");adapter.Advance(.166);
            var player=adapter.SourceSinglePlayerForInspection!;long oldOwner=player.CastOwner;var oldSound=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            var legacy=Saved(eventBase:100,skill:24);Check(adapter.Play(legacy.Batch,caster,1,target,1).FeedbackDeferred,"new_to_legacy24_admitted");
            Check(!player.Active&&!adapter.SourceSingleDamageSoundPlaying&&!adapter.SourceSingleFeedbackPending&&caster.CurrentClip==ZhanmoSourceData.MaleClipName,"new_to_legacy24_retires_new_action_and_sound");
            var wrapper=Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();long oldLegacy=wrapper.CastOwner;
            var next=Saved("miss",200);Check(adapter.Play(next.Batch,caster,1,target,1).FeedbackDeferred,"legacy24_to_source_admitted");
            Check(!wrapper.Active&&adapter.SourceSingleFeedbackPending&&caster.CurrentClip=="skill_gb_2004_m1"&&Nodes(caster).OfType<ZhanmoSourceAnimation>().Count(s=>!s.Finished)==1,"legacy_to_new_one_exclusive_actor_sampler");
            player.Retire(oldOwner);player.Advance(oldOwner,2);oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);wrapper.Retire(oldLegacy);wrapper.Advance(oldLegacy,2);
            Check(player.Active&&player.AnimationActive&&caster.CurrentClip=="skill_gb_2004_m1","stale_new_and_legacy_owners_cannot_clear_current_sampler");
            int count=results.Count;adapter.Advance(.166);Check(results.Count==count+1&&results[^1].MissTextShown&&adapter.SourceSingleDamageSoundCount==1,"replacement_Miss_no_catalog_sound_reuse");
            var same=Saved(eventBase:300);Check(adapter.Play(same.Batch,caster,1,target,1).FeedbackDeferred,"consecutive_new_cast_admitted");adapter.Advance(2);
            Check(adapter.SourceSingleDamageSoundPlaying&&adapter.SourceSingleDamageSoundCount==2&&caster.CurrentClip=="idle","coarse_adapter_feedback_once_audio_survives_action_end");
            adapter.RetireTarget(f.Batch.TargetId,1);var life=Saved(eventBase:400,generation:2);var replacement=Actor(root,(uint)life.Batch.TargetId,life.Batch.TargetModelPath);
            Check(adapter.Play(life.Batch,caster,1,replacement,2).FeedbackDeferred,"new_generation_actor_admitted");adapter.Advance(.166);int played=adapter.SourceSingleDamageSoundCount;
            adapter.RetireTarget(f.Batch.TargetId,1);Check(adapter.SourceSingleDamageSoundPlaying&&adapter.SourceSingleDamageSoundCount==played,"old_generation_retirement_cannot_stop_new_life_sound");adapter.RetireTarget(f.Batch.TargetId,2);
        }
        finally{adapter.Invalidate();root.QueueFree();}
    }
    private void RejectedCapabilities()
    {
        foreach(string mode in new[]{"female","wrong_source","area_kind","qilin_single","level0","level2","missing_Unicode","ambiguous_Unicode"})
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
                if(mode=="wrong_source")batch=batch with{SourceClientSkillId=1034};
                if(mode=="area_kind")batch=batch with{ExecutionKind="test-proxy-circle-pulse"};
                if(mode=="qilin_single")batch=batch with{SkillId=2439,SourceClientSkillId=11392,Events=batch.Events.Select(e=>e with{SkillId=2439}).ToArray()};
                if(mode=="level0")batch=batch with{SkillLevel=0};
                if(mode=="level2")batch=batch with{SkillLevel=2};
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"negative_activate_"+mode);var result=adapter.Play(batch,caster,1,target,1);
                Check(!result.CastPlayed&&!result.FeedbackDeferred&&!result.ImpactPlayed&&adapter.SourceSingleDamageSoundCount==0&&adapter.WubuHitForInspection is null&&Nodes(caster).OfType<ZhanmoSourceAnimation>().All(s=>s.Finished),"unsupported_capability_cannot_start_original_action_or_fake_Hit_"+mode);
                if(mode is "area_kind" or "qilin_single")Check(!result.DamageTextShown&&!result.MissTextShown&&!result.TargetReactionPlayed&&!result.TargetDeathPlayed,"single_entry_cannot_emit_area_feedback_"+mode);
                if(mode is "female" or "missing_Unicode" or "ambiguous_Unicode")Check(result.DamageTextShown&&result.TargetReactionPlayed,"missing_action_does_not_suppress_saved_feedback_"+mode);
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed,"rejected_capability_consumed_once_"+mode);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_SOURCE_SINGLE_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,3,7),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));
            Profiles();ReceiptGates();DecoderBoundary();await PlayerAndAudio();AdapterFeedback();CancellationAndHold();SupersedeAndLife();RejectedCapabilities();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally
        {
            if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,nativeOriginal126Bindings=true,nativeDecodedAudio=true,nativeAudioFinished=true,qaReflectionTimeout=true,strictSavedReceiptFixtures=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalHitRestored=false,missingOrCorruptProductionAudioIoInjected=false,legacyAreaAndHitDeepRegression="existing_AreaCombatNodesProbe_WubuNodesProbe_YulongNodesProbe"},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(passed?0:1);
        }
    }
}
