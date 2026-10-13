using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Taying;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;

// Native source-owner test only. Area receipt/transaction tests are separate.
public partial class TayingNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool yes, string label) { if (!yes) throw new InvalidDataException("taying_probe:" + label); _checks.Add(label); GD.Print("PASS TAYING " + label); }
    private static IEnumerable<Node> Nodes(Node n) { yield return n; foreach(Node c in n.GetChildren()) foreach(Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model) { var a=new ActorView(); root.AddChild(a); a.Initialize(id,"",model,Colors.White,true); a.UpdateState(Vector3.Zero,false,false,true); return a; }
    private void Rejects(Action action,string label)
    { bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label); }
    private void Profiles()
    {
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),TayingPresentationProfile.ProfilePath,default,1_500_000);
        var data=TayingPresentationProfile.Parse(bytes);
        // Original delivery identity is audited here, not enforced by runtime loading.
        Check(bytes.Length==288892 && Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="b34a067b6c44cc5f1b33cb5f76fea659051f1dcff083d8a11e1851eca7d70449","qa_original_profile_sha256_and_length");
        var padded=Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ");
        var paddedData=TayingPresentationProfile.Parse(padded);
        Check(padded.Length!=bytes.Length && paddedData.IsTaying && paddedData.Tracks.Count==data.Tracks.Count && paddedData.CastOffsetMilliseconds==data.CastOffsetMilliseconds,"semantic_whitespace_profile_accepted_no_runtime_hash_length_lock");
        var reserialized=JsonSerializer.SerializeToUtf8Bytes(JsonNode.Parse(bytes),new JsonSerializerOptions{WriteIndented=true});
        var reserializedData=TayingPresentationProfile.Parse(reserialized);
        Check(reserialized.Length!=bytes.Length && reserializedData.IsTaying && reserializedData.Tracks.Count==data.Tracks.Count && reserializedData.SourceKeyExtent==data.SourceKeyExtent,"semantic_reserialized_profile_accepted_no_runtime_hash_length_lock");
        Check(data.IsTaying && data.PlaybackDurationSeconds==1 && TayingPresentationProfile.OriginalCastOffsetMilliseconds==966 && TayingPresentationProfile.FeedbackOffsetMilliseconds==966 && TayingPresentationProfile.ChannelOffsetMilliseconds==866,"channel866_separate_from_cast_feedback966_keytail1000");
        Check(TayingPresentationProfile.NominalEndMilliseconds==999 && TayingPresentationProfile.AutoCastGoTimeMilliseconds==1000,"nominal999_separate_from_go1000");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","AppearanceId","ClipKeyExtent","OriginalCastOffsetMilliseconds","FeedbackOffsetMilliseconds","CastOffsetMs","ChannelOffsetMs","NominalEndMs","AutoCastGoTimeMsSeparate"})
        { var node=JsonNode.Parse(bytes)!;node[key]=-1;Rejects(()=>TayingPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(node)),"identity_reject_mutated_"+key); }
        Rejects(()=>TayingPresentationProfile.Parse(Encoding.UTF8.GetBytes("{ invalid json")),"malformed_json_rejected");
        Rejects(()=>ZhanmoSourceData.Parse(bytes),"legacy_parser_rejects_new_profile");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath,2440),"female_source_not_enabled");
    }
    private async Task Run()
    {
        var data=TayingPresentationProfile.Load();
        Check(data.IsTaying && data.Tracks.Count==123 && data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1201,"123_original_tracks_1201keys");
        Check(data.CastOffsetMilliseconds==966 && data.SourceKeyExtent==1 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"cast966_full_key_extent_and_stop1s");
        var audio=TayingPresentationProfile.LoadChannelSound();
        Check(audio.Length==75158 && Convert.ToHexString(SHA256.HashData(audio)).ToLowerInvariant()=="25c7df0c56c532b11094c5d430cc61b701e577cab99daaf1c55e5b81d36e12db","qa_original_channel_audio_sha256_and75158_length");
        var stream=AudioStreamOggVorbis.LoadFromBuffer(audio);
        Check(stream is not null && Math.Abs(stream.GetLength()-59584d/44100)<=1d/44100,"native_original_wgstA_duration1351ms_tail2217ms");
        var root=new Node3D(); AddChild(root); var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath); var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
        var wrapper=new ZhanmoUnityVisuals(); root.AddChild(wrapper); int pulses=0,retired=0; bool soundBeforePulse=true;
        bool Begin(long owner) => wrapper.Begin(owner,caster,target,_=>{pulses++;soundBeforePulse &= wrapper.TayingChannelAttempted && wrapper.SoundCount>0;},_=>retired++,2440);
        try
        {
            Check(Begin(1),"native_begin");
            var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123 && caster.CurrentClip==TayingPresentationProfile.ClipName,"123_exact_native_bindings");
            wrapper.Advance(1,.865); Check(wrapper.SoundCount==0 && pulses==0 && !wrapper.TayingChannelAttempted,"silent_before866");
            wrapper.Advance(1,.001); Check(wrapper.SoundCount==1 && pulses==0 && wrapper.TayingChannelAttempted && wrapper.SoundPlaying,"channel866_sound_only_no_feedback");
            wrapper.Advance(1,.099); Check(pulses==0 && wrapper.SoundCount==1 && !wrapper.CastDue,"no_feedback_at965");
            bool exact=data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path)!; return t.Kind switch {"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false};});
            Check(exact,"all123_poses_original_Hermite965ms");
            wrapper.Advance(1,.001); Check(pulses==1 && soundBeforePulse && wrapper.SoundCount==1 && wrapper.CastDue,"one_feedback_at966_after_channel");
            wrapper.Advance(1,.033); Check(!sampler.Completed && caster.CurrentClip==TayingPresentationProfile.ClipName && pulses==1,"nominal999_does_not_cut_original1s_action");
            wrapper.Advance(1,.001); Check(wrapper.Active && sampler.Completed && pulses==1 && wrapper.SoundPlaying && caster.CurrentClip=="idle", "action_completed1000_audio_tail_still_playing");
            int natural=wrapper.TayingNaturalFinishCount;
            await AwaitNaturalFinish(wrapper,1);
            Check(!wrapper.Active && pulses==1 && !wrapper.SoundPlaying && wrapper.TayingNaturalFinishCount==natural+1 && wrapper.TayingTailTimeoutCount==0,"natural_Finished_retires_owner_no_repeated_feedback_or_timeout");
            Check(!Begin(1),"replay_denied");
            Check(Begin(2),"cancel_before_channel_setup"); wrapper.Advance(2,.865); int sounds=wrapper.SoundCount; wrapper.Retire(2); wrapper.Advance(2,2);
            Check(pulses==1 && wrapper.SoundCount==sounds && !wrapper.Active,"cancel_before866_suppresses_sound_and_feedback");
            Check(Begin(3),"coarse_setup"); wrapper.Advance(3,2); wrapper.Advance(3,2);
            Check(pulses==2 && wrapper.SoundCount==sounds+1 && soundBeforePulse && wrapper.Active && wrapper.SoundPlaying,"coarse_cross866_966_1000_preserves_new_audio_tail");
            await AwaitNaturalFinish(wrapper,3);
            Check(!wrapper.Active && wrapper.TayingNaturalFinishCount==natural+2 && wrapper.TayingTailTimeoutCount==0,"coarse_audio_natural_Finished_no_timeout");
            Check(Begin(4),"cancel_after_sound_setup"); wrapper.Advance(4,.866); sounds=wrapper.SoundCount; int beforePulse=pulses;
            Check(wrapper.SoundPlaying && !wrapper.CastDue,"cancel_after_sound_before966_has_no_feedback"); wrapper.Retire(4); wrapper.Advance(4,2);
            Check(pulses==beforePulse && wrapper.SoundCount==sounds && !wrapper.Active && !wrapper.SoundPlaying,"cancel_after866_before966_stops_sound_and_suppresses_feedback");
            Check(Begin(5),"replacement_old_sound_setup"); wrapper.Advance(5,.866);
            var oldSound=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(x=>x.Playing);
            Check(Begin(6),"replacement_new"); wrapper.Advance(5,2); wrapper.Retire(5);
            Check(pulses==beforePulse && wrapper.Active && wrapper.CastOwner==6 && !wrapper.SoundPlaying,"stale_owner_advance_retire_cannot_affect_replacement");
            wrapper.Advance(6,.866); sounds=wrapper.SoundCount; natural=wrapper.TayingNaturalFinishCount;
            oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(wrapper.Active && wrapper.CastOwner==6 && wrapper.SoundPlaying && wrapper.SoundCount==sounds && wrapper.TayingNaturalFinishCount==natural,"stale_finished_signal_cannot_retire_new_sound_owner");
            wrapper.Retire(6); wrapper.Advance(6,2); Check(pulses==beforePulse && !wrapper.SoundPlaying,"replacement_cancel_before_feedback");
            Check(Begin(7),"pending_detach_setup"); root.RemoveChild(target); root.AddChild(target); wrapper.Advance(7,2);
            Check(pulses==beforePulse && wrapper.SoundCount==sounds && !wrapper.Active,"detach_cancels_pending");
            Check(Begin(8),"pending_caster_death_setup"); wrapper.Advance(8,.866); sounds=wrapper.SoundCount;
            caster.UpdateState(Vector3.Zero,false,true,true); wrapper.Advance(8,.1);
            Check(pulses==beforePulse && wrapper.SoundCount==sounds && !wrapper.Active && !wrapper.SoundPlaying,"caster_death_between_sound_feedback_cancels_pending");
            caster.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(9),"tail_cancel_setup"); wrapper.Advance(9,1); int tailPulses=pulses;
            Check(wrapper.Active && wrapper.SoundPlaying,"tail_cancel_has_live_sound"); wrapper.Retire(9); wrapper.Advance(9,2);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_explicit_cancel_stops_immediately");
            Check(Begin(10),"tail_death_setup"); wrapper.Advance(10,1); tailPulses=pulses;
            caster.UpdateState(Vector3.Zero,false,true,true); wrapper.Advance(10,0);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_caster_death_stops_immediately");
            caster.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(11),"tail_detach_setup"); wrapper.Advance(11,1); tailPulses=pulses; root.RemoveChild(target); root.AddChild(target);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_detach_stops_immediately");
            Check(retired>0 && wrapper.TayingTailTimeoutCount==0,"retirement_callbacks_no_tail_timeout");
            Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any() && !Nodes(wrapper).OfType<MeshInstance3D>().Any(),"no_fabricated_Sector_ReferenceScript213_or_FX");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private async Task AwaitNaturalFinish(ZhanmoUnityVisuals wrapper,long owner)
    {
        ulong until=Time.GetTicksMsec()+4000;
        while(wrapper.Active && Time.GetTicksMsec()<until)
        {
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            wrapper.Advance(owner,0);
        }
        Check(!wrapper.Active,"bounded_natural_tail_finished_"+owner);
    }
    private async Task Receipts()
    {
        var binding = WenshuReceiptFixture.binding;
        var before = WenshuReceiptFixture.baseline with { EquippedWeaponType = 11, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
            LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2440:1"))).ToLowerInvariant() };
        CombatTestLearnedExecutionSkill[] skills = [new(2440, 1, 1, true, false, "test-proxy-single-impact", 2048, 11393)];
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, skills, 2440);
        Check(context is not null && CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = -1 }, binding.MovementSession, skills, 2440) is null, "weapon_type11_required_not_empty_hand");
        CombatTestVisualReceipts Fresh()
        { var r = new CombatTestVisualReceipts(); if (!r.Bind(binding) || !r.ObserveSnapshot(binding, before)) throw new InvalidDataException("receipt_baseline"); return r; }
        foreach (string outcome in new[] { "hit", "miss", "lethal" })
        {
            bool miss=outcome=="miss", lethal=outcome=="lethal";
            var m = before.Combat!.Monsters.Single(m => m.EntityId == 105004); int after = lethal ? 0 : miss ? m.Hp : m.Hp - 25;
            var q = WenshuReceiptFixture.Command(2440) with { TargetId = m.EntityId, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision };
            var events = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int hb, int ha) => events.Add(new(before.Combat.LastEventId + events.Count + 1, q.OperationId, kind, 2440, 1, m.EntityId, m.Generation, damage, hb, ha, before.Hp, before.Hp, before.Mana, before.Mana - 1, 1000));
            Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after); if (!miss) Add("Hurt", 0, after, after); if(lethal) Add("Death",0,0,0); Add("Completed", 0, after, after);
            var state = before with { Revision = before.Revision + 1, ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1, Mana = before.Mana - 1, Combat = before.Combat with {
                Monsters = before.Combat.Monsters.Select(n => n.EntityId == m.EntityId ? n with { Revision = n.Revision + 1, Hp = after, Lifecycle = lethal ? "dead" : "alive" } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
            var reply = new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
            Check(!Fresh().TryConsume(binding, reply with { Saved = false }, q, context, out _) && !Fresh().TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "unsaved_replay_denied_" + outcome);
            Check(!Fresh().TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_revision_denied_" + outcome);
            Check(!Fresh().TryConsume(binding, reply, q with {TargetGeneration=2}, context,out _),"stale_target_generation_receipt_rejected_"+outcome);
            Check(Fresh().TryConsume(binding, reply, q, context, out var batch) && batch.SourceClientSkillId == 11393, "strict_saved_source11393_" + outcome);
            var root = new Node3D(); AddChild(root); var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath); var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter); var results = new List<CombatTestVisualResult>(); adapter.DeferredPresentationCompleted += results.Add;
            try
            {
                var wrong = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(wrong);
                // Missing caster presentation still applies authoritative target feedback, including death.
                // Keep that negative-control actor separate from the subsequent valid cast.
                var wrongTarget = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
                Check(wrong.Activate(binding, before.Combat.Epoch) && !wrong.Play(batch with { SourceClientSkillId = 11072 }, caster, 1, wrongTarget, 1).CastPlayed && wrong.SourceChannelSoundCount == 0 && wrong.DaxumiHitSoundCount == 0, "wrong_source_metadata_no_cast_or_audio_" + outcome);
                wrong.Invalidate(); wrong.QueueFree(); wrongTarget.QueueFree();
                Check(adapter.Activate(binding, before.Combat.Epoch), "activate_" + outcome);
                Check(adapter.Play(batch, caster, 1, target, 1) is { CastPlayed: true, FeedbackDeferred: true, ImpactPlayed: false } && adapter.SourceChannelSoundCount == 0 && adapter.DaxumiHitSoundCount == 0, "Saved_chant_zero_channel_zero_hit_" + outcome);
                Check(!adapter.Play(batch, caster, 1, target, 1).CastPlayed && adapter.SourceChannelSoundCount == 0 && adapter.DaxumiHitSoundCount == 0, "duplicate_no_second_sound_" + outcome);
                adapter.Advance(.865); Check(results.Count == 0 && adapter.SourceChannelSoundCount == 0 && adapter.DaxumiHitSoundCount == 0, "receipt_feedback_and_sound_wait865_" + outcome);
                adapter.Advance(.001); Check(results.Count == 0 && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == 0 && !target.Dead,"receipt_channel866_sound_only_no_damage_or_death_"+outcome);
                adapter.Advance(.099); Check(results.Count == 0 && adapter.SourceChannelSoundCount == 1 && !target.Dead,"receipt_no_feedback_at965_"+outcome);
                adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].ImpactPlayed && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == 0 && (miss || lethal ? !results[0].TargetReactionPlayed : results[0].TargetReactionPlayed), "one_cast966_feedback_no_sphere_Miss_safe_" + outcome);
                var wrapper = Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();
                Check(!wrapper.PlayDaxumiDamageSound(wrapper.CastOwner, batch, 1) && adapter.DaxumiHitSoundCount == 0, "repeat_or_Miss_never_adds_hit_audio_" + outcome);
                Check(results[0].TargetDeathPlayed==lethal && results[0].DamageTextShown==!miss && results[0].MissTextShown==miss,"exact_hurt_death_damage_or_miss_"+outcome);
                Check(wrapper.Active && wrapper.SoundPlaying && !Nodes(wrapper).OfType<MeshInstance3D>().Any(),"sound_survives_own_lethal_no_sphere_FX_"+outcome);
                adapter.Advance(.033);
                Check(wrapper.Active && caster.CurrentClip==TayingPresentationProfile.ClipName && adapter.SourceChannelSoundCount==1,"full_action_through_nominal999_"+outcome);
                adapter.Advance(.001);
                Check(wrapper.Active && wrapper.SoundPlaying && caster.CurrentClip=="idle" && results.Count==1,"action_ends1000_audio_tail_independent_"+outcome);
                adapter.RetireTarget(batch.TargetId, 2); Check(wrapper.Active, "stale_target_generation_keeps_current_owner_" + outcome);
                if(lethal) { await AwaitNaturalFinish(wrapper,wrapper.CastOwner); Check(wrapper.TayingNaturalFinishCount==1 && wrapper.TayingTailTimeoutCount==0,"lethal_audio_natural_Finished_no_timeout"); }
                adapter.RetireTarget(batch.TargetId, 1); Check(!wrapper.Active && !wrapper.DaxumiHitSoundPlaying && !wrapper.SoundPlaying, "current_generation_retires_postcast_audio_" + outcome);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ActiveVisualCount == 0 && adapter.DaxumiHitSoundCount == 0, "receipt_cleanup_no_replay_" + outcome);
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_TAYING_NODES_OUTPUT");
        try { if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;var camera=new Camera3D { Position=new Vector3(0,3,7), Current=true };AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));Profiles();await Run();await Receipts();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true; }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally { if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalSector=false,originalReferenceScript213=false},new JsonSerializerOptions{WriteIndented=true}));GetTree().Quit(passed?0:1); }
    }
}
