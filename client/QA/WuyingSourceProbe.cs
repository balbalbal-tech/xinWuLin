using Godot;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wuying;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Engine-backed original asset validation. This does not claim an actual
//187/188/176 exchange; the root integration has its own TCP and receipt probes.
public partial class WuyingSourceProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string name)
    {
        if (!value) throw new InvalidDataException(name);
        _checks++; GD.Print("PASS WUYING_SOURCE " + name);
    }
    private void Reject(byte[] bytes, string name)
    {
        bool rejected = false;
        try { WuyingPresentationProfile.Parse(bytes); }
        catch (Exception e) when (e is InvalidDataException or System.Text.Json.JsonException or InvalidOperationException or ArgumentException)
        { rejected = true; }
        Check(rejected, name);
    }
    public override async void _Ready()
    {
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), WuyingPresentationProfile.ProfilePath, default, 1_500_000);
            var data = WuyingPresentationProfile.Parse(bytes);
            Check(data.ClipName == "skill_sl_3013_m1" && data.AppearanceId == 1011 && data.Tracks.Count == 123 &&
                data.SourceKeyExtent == .70000005 && data.PlaybackDurationSeconds == 1 && data.CastOffsetMilliseconds == 0,
                "exact_original123_curves_1027_keys_not_another_skill");
            byte[] Edit(Action<JsonObject> change)
            {
                var root = JsonNode.Parse(bytes)!.AsObject(); change(root);
                return Encoding.UTF8.GetBytes(root.ToJsonString());
            }
            Reject(Edit(r => r["UnitySpellId"] = 11072), "reject_weituo_identity");
            Reject(Edit(r => r["GsRootId"] = 35), "reject_luohan_identity");
            Reject(Edit(r => r["AppearanceId"] = 10212), "reject_unbound_body");
            Reject(Edit(r => r["OriginalGameplayRestored"] = true), "reject_false_original_gameplay_claim");
            Reject(Edit(r => r["OriginalDamageDelayMilliseconds"] = new JsonArray(0, 300)), "reject_erased_third_source_hit");
            Reject(Edit(r => r["Tracks"]![0]!["Path"] = "Bip001_fake"), "reject_fabricated_source_path");
            Reject(Edit(r => r["Tracks"]![0]!["Keys"]![0]![0] = -1), "reject_negative_source_time");
            Reject(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\"Version\":1,", "\"Version\":1,\"Version\":1,")),
                "reject_duplicate_json_property");
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", ZhanmoSourceData.MaleModelPath, Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            Check(actor.SourceMeshCount == 4, "real_original1011_mesh_no_placeholder");
            ZhanmoSourceAnimation Start()
            {
                if (!actor.TryReserveZhanmoAnimationOwner(out long lease)) throw new InvalidDataException("lease_unavailable");
                var sampler = new ZhanmoSourceAnimation { AutomaticAdvance = false };
                actor.AddChild(sampler);
                if (!sampler.Initialize(actor, data, lease)) throw new InvalidDataException("bind_failed");
                return sampler;
            }
            var first = Start();
            Check(first.BoundTrackCount == 123 && actor.CurrentClip == data.ClipName, "all123_real_skeleton_tracks_bound");
            first.Advance(.350000025);
            var track = data.Tracks.First(t => t.Kind == "Rotation" && t.BoneName == "Bip001 R Thigh");
            var pose = first.ReadBoundPose(track.Path);
            Check(pose is not null && Math.Abs(pose.Rotation.Dot(track.Rotation(.350000025))) > .99999f,
                "original_midpoint_quaternion_sample");
            first.Advance(.350000025);
            pose = first.ReadBoundPose(track.Path);
            Check(!first.Finished && pose is not null && Math.Abs(pose.Rotation.Dot(track.Rotation(.70000005))) > .99999f,
                "original_last_key_not_cut_to_nominal699ms");
            first.Advance(.2);
            Check(!first.Finished && first.Age > .9 && actor.CurrentClip == data.ClipName,
                "source_tail_held_to_serialized1s_not_local_hit_or_stop");
            first.Advance(.1);
            Check(first.Finished && first.Completed && actor.CurrentClip == "idle", "natural_tail_restores_idle");
            var cancelled = Start(); cancelled.Advance(.1); cancelled.Stop();
            Check(cancelled.Finished && !cancelled.Completed && actor.CurrentClip == "idle", "cancel_stops_exact_action");
            cancelled.Advance(.6);
            Check(actor.CurrentClip == "idle", "late_frame_cannot_revive_cancelled_action");
            var old = Start(); old.Advance(.1);
            var current = Start(); old.Advance(.5);
            Check(old.Finished && !current.Finished && actor.CurrentClip == data.ClipName, "new_lease_supersedes_old_sampler");
            current.Advance(.1); actor.UpdateState(actor.Position, false, true);
            current.Advance(.1);
            Check(current.Finished, "caster_death_retires_original_action");
            actor.UpdateState(actor.Position, false, false);
            foreach (string path in new[] { WuyingPresentationProfile.ChannelSoundPath, WuyingPresentationProfile.DamageSoundPath })
            {
                byte[] ogg = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, 32_768);
                using var stream = AudioStreamOggVorbis.LoadFromBuffer(ogg);
                Check(stream is not null && stream.GetLength() is > 0 and < 3,
                    path.EndsWith("wyjA.ogg") ? "original_wyjA_decodes" : "original_wyjB_decodes");
            }
            Check(WuyingPresentationProfile.GoStatus == "unresolved_shape19_null_sprite_and_missing_mesh_no_substitute" &&
                GetChildren().OfType<MeshInstance3D>().Count() == 0, "missing_original_Go_never_replaced_with_geometry");
            GD.Print("WUYING_SOURCE_PASS " + _checks);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PushError("WUYING_SOURCE_FAIL " + error);
            GetTree().Quit(1);
        }
    }
}
