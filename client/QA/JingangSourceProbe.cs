using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Jingang;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using System.Text;
using System.Text.Json.Nodes;

namespace Jianxia2.Client.QA;

// Actual source skeleton/action only. No accepted receipt, public root capability,
// damage, cost-owner, missile, secondary dispatch or restored gameplay claim.
public partial class JingangSourceProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label)
    { if (!ok) throw new InvalidDataException(label); _checks++; GD.Print("PASS JINGANG_SOURCE " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var item in Nodes(child)) yield return item; }
    private static bool FullPose(ZhanmoSourceAnimation sample, ZhanmoSourceData source, double time) => source.Tracks.All(t =>
    {
        var p = sample.ReadBoundPose(t.Path); if (p is null) return false;
        var v = t.Kind == "Rotation" ? Vector3.Zero : t.Vector(time);
        return t.Kind switch
        {
            "Position" => p.Position.DistanceTo(new(v.X, v.Y, -v.Z)) < 1e-5f,
            "Scale" => p.Scale.DistanceTo(v) < 1e-5f,
            "Rotation" => Math.Abs(p.Rotation.Dot(t.Rotation(time))) > .99999f,
            _ => false
        };
    });
    public override async void _Ready()
    {
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), JingangPresentationProfile.ProfilePath, default, 1_500_000);
            var source = JingangPresentationProfile.Parse(bytes);
            Check(source.ClipName == "skill_sl_3002_m1" && source.Tracks.Count == 123 && source.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 981,
                "independent_original3002_all123_tracks981_keys");
            Check(source.SourceKeyExtent == .86666673 && source.PlaybackDurationSeconds == 1 && source.CastOffsetMilliseconds == 266,
                "distinct_source_keytail_serializedstop_and_cast266_not_cleanup866");
            var profile = JsonNode.Parse(bytes)!.AsObject();
            Check(profile["OriginalDamageStage"]!.GetValue<int>() == 3 && profile["OriginalDamageIsMissile"]!.GetValue<bool>(), "source_cleanup3_missile_not_meihua_cast2");
            Check(profile["SourceCostGasPoint"]!.GetValue<int>() == 2 && !profile["SourceCostOwnerIntegrated"]!.GetValue<bool>(), "source_table_cost2_not_lua_empty_free");
            Check(profile["MissileSoundKey"]!.GetValue<string>() == "fhqgA" && !profile["MissileSoundExecuted"]!.GetValue<bool>() && profile["ChannelSoundKey"] is null && profile["DamageSoundKey"] is null,
                "missile_only_audio_not_invented_channel_or_hit");
            Check(profile["OriginalReady"] is null && profile["OriginalGo"] is null && profile["OriginalHit"] is null && !profile["OriginalGameplayRestored"]!.GetValue<bool>(),
                "empty_visual_slots_no_substitutes_no_gameplay_claim");
            void Reject(string label, Action<JsonObject> mutate)
            {
                var bad = JsonNode.Parse(bytes)!.AsObject(); mutate(bad); bool rejected = false;
                try { JingangPresentationProfile.Parse(Encoding.UTF8.GetBytes(bad.ToJsonString())); }
                catch (Exception e) when (e is InvalidDataException or InvalidOperationException or KeyNotFoundException or System.Text.Json.JsonException) { rejected = true; }
                Check(rejected, label);
            }
            Reject("wrong_root_rejected", x => x["GsRootId"] = 2374);
            Reject("wrong_client_rejected", x => x["UnitySpellId"] = 11063);
            Reject("wrong_action_rejected", x => x["Clip"] = "skill_sl_3004_m1");
            Reject("cast2_damage_forgery_rejected", x => x["OriginalDamageStage"] = 2);
            Reject("false_cost_owner_claim_rejected", x => x["SourceCostOwnerIntegrated"] = true);
            Reject("false_missile_audio_execution_rejected", x => x["MissileSoundExecuted"] = true);
            Reject("false_gameplay_claim_rejected", x => x["OriginalGameplayRestored"] = true);
            Reject("wrong_source_cost_rejected", x => x["SourceCostGasPoint"] = 0);
            Reject("invented_channel_audio_rejected", x => x["ChannelSoundKey"] = "fhqgA");
            Reject("time_warp266_to866_rejected", x => x["DefaultNominalCastOffsetMs"] = 866);
            Reject("wrong_keytail_rejected", x => x["ClipKeyExtent"] = 1);
            Reject("missing_track_rejected", x => x["Tracks"]!.AsArray().RemoveAt(0));
            Reject("duplicate_track_rejected", x => x["Tracks"]!.AsArray()[1] = x["Tracks"]![0]!.DeepClone());
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true); actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            Check(actor.SourceMeshCount == 4, "actual_original1011_actor");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand); actor._Process(.01);
            Check(actor.EquippedAppearanceIdentity == CombatTestEquipmentAppearance.FlyingFishHand.Identity && actor.EquippedAppearanceAttachmentCount == 0 && actor.SourceMeshCount == 4,
                "actual1005_hand0_identity_no_fabricated_glove_mesh");
            ZhanmoSourceAnimation Start()
            {
                if (!actor.TryReserveZhanmoAnimationOwner(out long lease)) throw new InvalidDataException("animation_lease");
                var sample = new ZhanmoSourceAnimation { AutomaticAdvance = false }; actor.AddChild(sample);
                if (!sample.Initialize(actor, source, lease)) throw new InvalidDataException("source_binding");
                return sample;
            }
            var action = Start();
            Check(action.BoundTrackCount == 123 && actor.CurrentClip == source.ClipName, "actual_action_all_original_paths_bound");
            actor._Process(.01); Check(!action.Finished && actor.CurrentClip == source.ClipName, "idle_cannot_replace_owned_source_action");
            foreach (double time in new[] { 0, .1, .266, .5, .866, source.SourceKeyExtent })
            { action.Sample(time); Check(FullPose(action, source, time), "all123_exact_pose_at_" + time.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); }
            var skeleton = Nodes(actor).OfType<Skeleton3D>().First(); int hand = skeleton.FindBone("Bip001 R Hand");
            action.Sample(.1); var early = skeleton.GetBonePose(hand); action.Sample(.5); var late = skeleton.GetBonePose(hand);
            Check(!early.IsEqualApprox(late), "actual_original_right_hand_motion");
            action.Advance(.266);
            Check(!action.Finished && action.Age == .266 && !Nodes(action).OfType<AudioStreamPlayer>().Any() && !Nodes(action).OfType<MeshInstance3D>().Any(),
                "cast266_only_action_no_unauthorized_missile_audio_or_effect");
            action.Advance(.6); Check(!action.Finished && action.Age < 1 && !Nodes(action).OfType<AudioStreamPlayer>().Any(), "cleanup866_not_local_damage_or_audio");
            action.Advance(.124); Check(!action.Finished && FullPose(action, source, source.SourceKeyExtent), "full_last_source_key_held_until_serialized_stop");
            action.Advance(.02); Check(action.Finished && action.Completed && actor.CurrentClip == "idle", "source_one_second_completion_restores_idle");
            var cancel = Start(); cancel.Advance(.2); cancel.Stop();
            Check(cancel.Finished && !cancel.Completed && actor.CurrentClip == "idle", "explicit_cancel_before266_releases_action");
            var later = Start(); later.Advance(.7); cancel.Stop();
            Check(!later.Finished && actor.CurrentClip == source.ClipName, "old_cancel_cannot_stop_new_action");
            later.Stop(); Check(later.Finished && !later.Completed && actor.CurrentClip == "idle", "cancel_between266_and866_releases_action");
            var leave = Start(); RemoveChild(actor);
            Check(leave.Finished, "leaving_tree_retires_action");
            AddChild(actor); actor._Process(.01);
            Check(leave.Finished && !Nodes(actor).OfType<ZhanmoSourceAnimation>().Any(n => !n.Finished), "reentry_does_not_resume_old_source_action");
            actor.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear(); Check(SourceModelLoader.CachedModelCount == 0, "source_model_cache_cleanup");
            GD.Print("JINGANG_SOURCE_PASS " + _checks); GetTree().Quit(0);
        }
        catch (Exception e) { GD.PushError("JINGANG_SOURCE_FAIL " + e); GetTree().Quit(1); }
    }
}
