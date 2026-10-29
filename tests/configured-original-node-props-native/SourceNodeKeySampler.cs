using Godot;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

// Isolated exact-source sampling, NOT real-time playback or game-clock proof.
// Real Actor.Action/SceneTree progression is a separate caller-owned assertion.
public static class SourceNodeKeySampler
{
    public static void CheckOriginalKeys(JsonElement channels, string resource, string role,
        AnimationPlayer player, Node3D originalSocket, Node3D ownedProp,
        Transform3D expectedPropRoot, Action<bool, string> check)
    {
        string exact = player.GetAnimationList().Single(n => n == role || n.EndsWith("/" + role, StringComparison.Ordinal));
        player.Play(exact);
        player.Seek(0, true);
        foreach (string kind in new[] { "translation", "rotation", "scale" })
        {
            var source = channels.EnumerateArray().Single(x =>
                x.GetProperty("resource").GetString() == resource &&
                x.GetProperty("role").GetString() == role &&
                x.GetProperty("path").GetString() == kind);
            var samples = source.GetProperty("exactKeySamples").EnumerateArray().ToArray();
            var sample = samples[samples.Length / 2];
            float[] values = sample.GetProperty("value").EnumerateArray().Select(x => x.GetSingle()).ToArray();
            player.Seek(sample.GetProperty("time").GetDouble(), true);
            bool same = kind switch
            {
                "translation" => originalSocket.Position.DistanceTo(new Vector3(values[0], values[1], values[2])) < .0002f,
                "scale" => originalSocket.Scale.DistanceTo(new Vector3(values[0], values[1], values[2])) < .0002f,
                _ => Math.Abs(originalSocket.Quaternion.Normalized().Dot(new Quaternion(values[0], values[1], values[2], values[3]).Normalized())) > .9999f
            };
            check(same && ownedProp.GetParent() == originalSocket && ownedProp.Transform == expectedPropRoot,
                resource + ":" + role + ":" + kind + ":exact_original_key_with_owned_prop");
        }
        // Rewind only this isolated source-sampling player, before the caller
        // independently starts the real Actor action and observes real frames.
        player.Seek(0, true);
    }
}
