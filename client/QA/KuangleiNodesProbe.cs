using Godot;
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

// Focused GS2423 data entry QA through the production generic player and adapter.
// Existing SourceSingle/Miehun probes retain their original assertions.
// Native actor/audio and synthetic strict Saved fixtures; no TCP/UI/audibility claim.
public partial class KuangleiNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private static SourceSinglePresentationProfile Profile=>SourceSinglePresentationRegistry.Kuanglei;
    private const double KeyTail=1.0666667;
    private const string Clip="skill_ym_1003_m1";
    private void Check([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool yes,string label)
    {if(!yes)throw new InvalidDataException("kuanglei_probe:"+label);_checks.Add(label);GD.Print("PASS KUANGLEI "+label);}
    private static IEnumerable<Node> Nodes(Node root)
    {yield return root;foreach(Node child in root.GetChildren())foreach(var node in Nodes(child))yield return node;}
    private ActorView Actor(Node3D root,uint id,string model)
    {var actor=new ActorView();root.AddChild(actor);actor.Initialize(id,"",model,Colors.White,true);actor.UpdateState(Vector3.Zero,false,false,true);return actor;}
    private static byte[] Read(string path)=>AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,1_500_000);
    private void Rejects(Action action,string label)
    {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label);}
    private void Profiles()
    {
        Check(SourceSinglePresentationRegistry.Entries.Count()==3&&SourceSinglePresentationRegistry.TryGet(2423,11280,out var profile)&&ReferenceEquals(profile,Profile),"finite_registry_three_reviewed_entries_2423_source11280");
        Check(!SourceSinglePresentationRegistry.TryGet(2423,12076,out _)&&!SourceSinglePresentationRegistry.TryGet(2439,11392,out _),"wrong_source_and_area_entry_not_admitted");
        Check(Profile.TryGetBody(1011,out var body)&&!Profile.TryGetBody(10212,out _),"male1011_only");
        Check(Profile.WeaponMask==64&&Profile.WeaponType==6&&Profile.ExecutionKind=="test-proxy-single-impact"&&Profile.MinimumSkillLevel==1&&Profile.MaximumSkillLevel==1&&Profile.OriginalEffectIds.SequenceEqual(new[]{453}),"GS_mask64_weapon6_not_oldmask16_effect453_level1_NEW_single");
        Check(Profile.DefaultStageDurationsMs.SequenceEqual(new[]{0,533,400,0})&&Profile.FeedbackOffsetMilliseconds==533&&Profile.ChannelOffsetMilliseconds==0&&Profile.NominalEndMilliseconds==933&&Profile.AutoCastGoTimeMilliseconds==933,"stage0_533_400_0_feedback533_nominal933_go933_separate_fields");
        Check(Profile.ChannelSoundKey is null or ""&&Profile.LoadChannelSound() is null&&Profile.DamageSoundKey=="yjpfqB"&&Profile.OriginalHitKey=="sfx_ym_skr1001_hit"&&Profile.OriginalHitSocketIndex==1&&Profile.HitStatus.ToString()=="Unresolved","empty_Channel_original_yjpfqB_Hit1_unresolved");
        byte[] bytes=Read(body!.ProfilePath);var data=Profile.Parse(bytes);
        Check(data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1039&&data.Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()==123,"exact123_tracks41paths1039keys_unique");
        Check(data.SourceKeyExtent==KeyTail&&data.PlaybackDurationSeconds==KeyTail&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1&&body.KeyExtent==KeyTail&&body.SerializedStopTime==1,"keytail1066_6667_separate_from_Stop1000_and_nominal933");
        var json=JsonNode.Parse(bytes)!;
        Check(json["GsRootId"]!.GetValue<int>()==2423&&json["SourceClientSkillId"]!.GetValue<int>()==11280&&json["OriginalLevelId"]!.GetValue<int>()==11280&&json["OriginalCastId"]!.GetValue<int>()==11280,"exact_GS_source_level_cast11280_chain");
        Check(Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(json,new JsonSerializerOptions{WriteIndented=true})).Tracks.Count==123,"semantic_reserialization_not_hash_gated");
        foreach(string key in new[]{"SourceClientSkillId","OriginalLevelId","OriginalCastId","WeaponMask","ClipKeyExtent"})
        {var bad=JsonNode.Parse(bytes)!;bad[key]=-1;Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"reject_mutated_"+key);}
        var missing=JsonNode.Parse(bytes)!;missing["Tracks"]!.AsArray().RemoveAt(0);Rejects(()=>Profile.Parse(JsonSerializer.SerializeToUtf8Bytes(missing)),"partial_transform_set_rejected");
        byte[] sound=Profile.LoadDamageSound()??throw new InvalidDataException("original_yjpfqB_missing");
        Check(sound.Length==10453&&Convert.ToHexString(SHA256.HashData(sound)).Equals("5c470ae5e2ee0d6e8d942ad6c1490c879c2eb7182c0961622c4155e7503b1985",StringComparison.OrdinalIgnoreCase),"QA_only_original_yjpfqB_sha256_10453bytes");
        var decoded=AudioStreamOggVorbis.LoadFromBuffer(sound);
        Check(decoded is not null&&Math.Abs(decoded.GetLength()-9024d/22050)<=1d/22050,"native_yjpfqB9024frames22050Hz409251701ms");
        Check(.533+decoded!.GetLength()>.933&&.533+decoded.GetLength()<KeyTail,"sound_natural_end942251701_after_nominal933_before_keytail1066");
    }
    private sealed record Fixture(CombatTestState Before,CombatTestReply Reply,CombatTestActionRequest Command,CombatTestLearnedExecutionContext Context,CombatTestVisualBatch Batch);
    private Fixture Saved(string outcome="hit",long eventBase=0,int generation=1,int skill=2423)
    {
        var binding=WenshuReceiptFixture.binding;bool miss=outcome=="miss",lethal=outcome=="lethal",counter=outcome=="counter";
        int source=skill==2451?12076:11280,mask=skill==2451?2048:64,weapon=skill==2451?11:6;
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
        var f=Saved();var b=f.Batch.Binding;
        bool Consume(CombatTestReply reply,CombatTestActionRequest q)=>Fresh(f.Before).TryConsume(b,reply,q,f.Context,out _);
        foreach(int level in new[]{0,2})Check(!Consume(f.Reply,f.Command with{SkillLevel=level}),"learned_receipt_rejects_level_"+level);
        CombatTestLearnedExecutionSkill[] skills=[new(2423,1,1,true,false,"test-proxy-single-impact",64,11280)];
        foreach(int weapon in new[]{0,4,5,11})Check(CombatTestLearnedExecutionContext.Capture(f.Before with{EquippedWeaponType=weapon},b.MovementSession,skills,2423)is null,"learned_context_rejects_wrong_weapon_"+weapon);
        Check(!Consume(f.Reply with{Saved=false},f.Command)&&!Consume(f.Reply with{WasReplay=true},f.Command),"unsaved_and_replay_rejected");
        var r=Fresh(f.Before);Check(r.TryConsume(b,f.Reply,f.Command,f.Context,out _)&&!r.TryConsume(b,f.Reply,f.Command,f.Context,out _)&&r.Watermark==f.Batch.LastEventId,"Saved_exactly_once_watermark");
    }
    private void ExactPose(ZhanmoSourceAnimation sampler,string label)
    {
        bool exact=sampler.Data!.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false});});
        Check(exact,label);
    }
    private async Task Until(Func<bool> finished,Action advance,string label)
    {ulong until=Time.GetTicksMsec()+3000;while(!finished()&&Time.GetTicksMsec()<until){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);advance();}Check(finished(),label);}
    private async Task PlayerAndAudio()
    {
        var f=Saved();var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)f.Batch.TargetId,f.Batch.TargetModelPath);
        var player=new SourceSinglePresentationPlayer();root.AddChild(player);int due=0;
        bool Begin(long owner)=>player.Begin(owner,Profile,caster,target,_=>due++,_=>{});
        try
        {
            Check(Begin(1)&&player.CastPlayed&&player.AnimationActive&&player.ChannelSoundCount==0&&!player.DamageSoundPlaying,"real_action_begins_without_empty_Channel");
            var sampler=player.SamplerForInspection;Check(sampler is not null&&sampler.BoundTrackCount==123,"native_all123_bindings");
            player.Advance(1,.532);Check(due==0&&!player.FeedbackDue&&!player.PlayDamageSound(1,f.Batch,1),"no_feedback_or_sound_at532ms");ExactPose(sampler!,"all123_original_Hermite_poses_match_at532ms");
            player.Advance(1,.001);Check(due==1&&player.FeedbackDue,"feedback_once_at533ms");
            Check(!player.PlayDamageSound(0,f.Batch,1)&&!player.PlayDamageSound(1,f.Batch,2)&&!player.PlayDamageSound(1,f.Batch with{SourceClientSkillId=12076},1),"sound_requires_exact_owner_generation_source");
            Check(!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Where(e=>e.Kind!="Hurt").ToArray()},1)&&!player.PlayDamageSound(1,f.Batch with{Events=f.Batch.Events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray()},1),"sound_requires_positive_Damage_and_Hurt");
            Check(player.PlayDamageSound(1,f.Batch,1)&&player.DamageSoundPlaying&&!player.PlayDamageSound(1,f.Batch,1),"one_yjpfqB_from_exact_positive_saved_receipt");
            player.Advance(1,.4);Check(player.AnimationActive&&!sampler!.Completed&&caster.CurrentClip==Clip,"nominal933_and_go933_do_not_cut_original_tail");ExactPose(sampler!,"all123_original_poses_match_at_nominal933");
            player.Advance(1,.133);Check(player.AnimationActive&&caster.CurrentClip==Clip,"serialized_Stop1000_does_not_cut_keytail1066");ExactPose(sampler!,"all123_original_poses_match_at1066ms");
            player.Advance(1,KeyTail-1.066+1e-12);Check(sampler!.Completed&&!player.AnimationActive&&caster.CurrentClip=="idle"&&player.DamageSoundPlaying,"keytail1066_6667_releases_pose_preserves_independent_audio");
            await Until(()=>player.DamageNaturalFinishCount==1&&!player.DamageSoundPlaying&&!player.Active,()=>player.Advance(1,0),"native_yjpfqB_Finished_and_sound_stopped_after_pose_tail");
            Check(player.DamageTimeoutCount==0&&player.ChannelSoundCount==0&&!Begin(1),"natural_audio_no_timeout_empty_Channel_or_owner_replay");
            Check(player.Begin(2,Profile,caster,target,o=>{due++;player.PlayDamageSound(o,f.Batch,1);},_=>{}),"coarse_frame_new_owner");player.Advance(2,2);
            Check(!player.AnimationActive&&player.Active&&player.DamageSoundPlaying&&player.DamageSoundCount==2&&due==2,"coarse2s_crossing_starts_sound_once_preserves_new_wallclock_tail");
            await Until(()=>player.DamageNaturalFinishCount==2&&!player.DamageSoundPlaying&&!player.Active,()=>player.Advance(2,0),"coarse_frame_sound_retires_by_natural_Finished");
            Check(Begin(3),"independent_audio_before_action_tail_begin");player.Advance(3,.533);Check(player.PlayDamageSound(3,f.Batch,1),"independent_audio_before_action_tail_start");
            await Until(()=>player.DamageNaturalFinishCount==3&&!player.DamageSoundPlaying,()=>player.Advance(3,0),"wait_Finished_count_and_sound_stop_with_animation_clock_paused");
            Check(player.AnimationActive&&player.Active&&caster.CurrentClip==Clip&&player.DamageTimeoutCount==0,"natural_audio_finish_does_not_retire_independent_action");
            player.Advance(3,.4);Check(player.AnimationActive,"audio_finished_nominal933_still_preserves_action_tail");player.Advance(3,KeyTail-.933+1e-12);
            Check(!player.Active&&caster.CurrentClip=="idle","independent_action_finishes_at_last_source_key");
            Check(!Nodes(player).OfType<MeshInstance3D>().Any()&&!Nodes(player).OfType<ZhanmoWeaponTrail>().Any(),"unresolved_Hit_and_empty_layers_create_no_renderer");
        }
        finally{player.Retire(player.CastOwner);root.QueueFree();}
    }
    private void AdapterFeedback()
    {
        foreach(string outcome in new[]{"hit","miss","lethal"})
        {
            var f=Saved(outcome);var batch=f.Batch;var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            var projection=new CombatTestMonsterProjection();Check(projection.Bind(batch.Binding)&&projection.TryApply(batch.Binding,f.Before),"projection_baseline_"+outcome);
            void Reconcile(){foreach(var m in projection.Frame!.Monsters.Where(m=>m.EntityId==batch.TargetId))if(!adapter.HoldsSourceSingleLife(projection.Frame!,m,target))target.ReconcileActiveSkillLife(!m.Alive);}
            adapter.PresentationHoldChanged+=Reconcile;
            try
            {
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"activate_"+outcome);var initial=adapter.Play(batch,caster,1,target,1);
                Check(initial.CastPlayed&&!initial.ImpactPlayed&&initial.FeedbackDeferred&&adapter.SourceChannelSoundCount==0&&adapter.WubuHitForInspection is null,"action_deferred_no_Channel_or_substitute_Hit_"+outcome);
                Check(projection.TryApply(batch.Binding,f.Reply.State!),"authoritative_saved_snapshot_immediate_"+outcome);Reconcile();
                Check(projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId).Hp==f.Reply.State!.Combat!.Monsters.Single(m=>m.EntityId==batch.TargetId).Hp,"HP_independent_of_visual_clock_"+outcome);
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed,"duplicate_Saved_adapter_once_"+outcome);
                adapter.Advance(.532);Check(results.Count==0&&adapter.SourceSingleDamageSoundCount==0&&!target.Dead,"no_feedback_or_sound532_"+outcome);
                if(outcome=="lethal")
                {
                    var m=projection.Frame!.Monsters.Single(m=>m.EntityId==batch.TargetId);
                    Check(m.Hp==0&&!m.Alive&&adapter.HoldsSourceSingleLife(projection.Frame!,m,target)&&!target.Dead,"authoritative_HP0_with_exact_visual_life_hold");
                    Check(!adapter.HoldsSourceSingleLife(projection.Frame! with{Binding=batch.Binding with{ViewEpoch=2}},m,target)&&!adapter.HoldsSourceSingleLife(projection.Frame!,m with{Generation=2},target),"life_hold_never_leaks_to_old_view_or_new_life");
                }
                adapter.Advance(.001);bool miss=outcome=="miss",lethal=outcome=="lethal";
                Check(results.Count==1&&!results[0].ImpactPlayed&&results[0].TargetDeathPlayed==lethal&&results[0].TargetReactionPlayed==(!miss&&!lethal)&&results[0].DamageTextShown==!miss&&results[0].MissTextShown==miss,"single_exact_Saved_feedback533_"+outcome);
                Check(target.Dead==lethal&&!adapter.SourceSingleFeedbackPending&&adapter.SourceSingleDamageSoundCount==(miss?0:1)&&adapter.SourceSingleDamageSoundPlaying==!miss&&adapter.WubuHitForInspection is null&&adapter.ImpactCount==0,"only_positive_Damage_Hurt_sound_no_fake_Hit_"+outcome);
                adapter.Advance(.4);Check(caster.CurrentClip==Clip,"nominal933_does_not_cut_pose_"+outcome);adapter.Advance(.133);Check(caster.CurrentClip==Clip,"pose_still_active1066_"+outcome);
                adapter.Advance(KeyTail-1.066+1e-12);Check(caster.CurrentClip=="idle"&&results.Count==1&&(miss||adapter.SourceSingleDamageSoundPlaying),"keytail1066_6667_releases_pose_preserves_audio_"+outcome);
                adapter.RetireTarget(batch.TargetId,2);Check(miss||adapter.SourceSingleDamageSoundPlaying,"wrong_life_cannot_retire_audio_"+outcome);
                adapter.RetireTarget(batch.TargetId,1);adapter.Advance(2);Check(!adapter.SourceSingleDamageSoundPlaying&&results.Count==1,"exact_life_retire_no_second_feedback_"+outcome);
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
            Check(adapter.Activate(f.Batch.Binding,f.Batch.CombatEpoch)&&adapter.Play(f.Batch,caster,1,target,1).FeedbackDeferred,"kuanglei_to_miehun_begin");adapter.Advance(.533);
            var player=adapter.SourceSinglePlayerForInspection!;long kuangleiOwner=player.CastOwner;var oldSound=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            var miehun=Saved(eventBase:100,skill:2451);Check(adapter.Play(miehun.Batch,caster,1,target,1).FeedbackDeferred,"2423_to2451_descriptor_admitted");long miehunOwner=player.CastOwner;
            Check(ReferenceEquals(player,adapter.SourceSinglePlayerForInspection)&&miehunOwner>kuangleiOwner&&!oldSound.Playing&&caster.CurrentClip=="skill_mj_3003_m1","same_generic_player_replaces2423_and_stops_its_audio");
            adapter.Advance(.399);Check(results.Count==1&&adapter.SourceSingleDamageSoundCount==1,"miehun_still_waits399");adapter.Advance(.001);var dgz=Nodes(player).OfType<AudioStreamPlayer>().Single(p=>p.Playing);
            Check(results.Count==2&&adapter.SourceSingleDamageSoundCount==2&&Math.Abs(dgz.Stream.GetLength()-10304d/22050)<=1d/22050,"miehun_keeps_feedback400_and_original_dgz");
            var next=Saved("miss",200);Check(adapter.Play(next.Batch,caster,1,target,1).FeedbackDeferred,"2451_to2423_descriptor_admitted");
            Check(!dgz.Playing&&caster.CurrentClip==Clip&&Nodes(caster).OfType<ZhanmoSourceAnimation>().Count(s=>!s.Finished)==1,"swap_back_has_one_exclusive123_track_sampler");
            player.Retire(kuangleiOwner);player.Advance(kuangleiOwner,2);oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);player.Retire(miehunOwner);dgz.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(player.Active&&player.AnimationActive&&caster.CurrentClip==Clip&&!adapter.SourceSingleDamageSoundPlaying,"stale_descriptor_owners_and_Finished_do_not_clear_new_cast");
            adapter.Advance(.532);Check(results.Count==2,"replacement2423_waits532");adapter.Advance(.001);
            Check(results.Count==3&&results[^1].MissTextShown&&adapter.SourceSingleDamageSoundCount==2,"replacement2423_Miss_has_no_damage_sound");
            adapter.Advance(.4);Check(caster.CurrentClip==Clip,"replacement2423_keeps_tail_after_nominal933");adapter.Advance(KeyTail-.933+1e-12);
            Check(caster.CurrentClip=="idle"&&!player.Active,"replacement2423_Miss_finishes_at1066_6667");
        }
        finally{adapter.Invalidate();root.QueueFree();}
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_KUANGLEI_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,3,7),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));
            Profiles();ReceiptGates();await PlayerAndAudio();AdapterFeedback();DescriptorSupersession();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally
        {
            if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,nativeOriginal123Bindings=true,nativeDecodedAudio=true,nativeAudioFinished=true,strictSavedReceiptFixtures=true,actualWeaponAndLearnedLevelAdmission=true,descriptorOnlyOnUnchangedGenericPlayer=true,descriptor2451SwapRegression=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalHitRestored=false,missingOrCorruptProductionAudioIoInjected=false,legacyEngineRegression="existing_SourceSingleNodesProbe_and_MiehunNodesProbe"},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(passed?0:1);
        }
    }
}
