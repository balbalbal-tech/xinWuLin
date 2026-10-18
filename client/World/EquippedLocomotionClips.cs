using Godot;
using Jianxia2.Client.SkillVisual;
using System.IO.Compression;
using System.Text.Json;

namespace Jianxia2.Client.World;

// Adds exact original curves to this actor's AnimationPlayer, without copying
// meshes or changing the existing glTF clips used by combat/training.
internal static class EquippedLocomotionClips
{
    private const string LibraryName = "source_equipped";
    private sealed record Track(string Path, string Kind, UnitySourceCurve[] Components);
    private sealed record Clip(string Name, double Duration, int Rate, Track[] Tracks);
    private enum Bundle { Equipped, UnarmedWalk, EquippedWalk, Spear, Bow, Stick, Pen, DualBlade, ClawDagger, FemaleWalk, FemaleQin, FemaleFluteBranch }
    private static Dictionary<string, Clip>? _clips, _walkClips, _equippedWalkClips, _spearClips, _bowClips, _stickClips, _penClips, _dualBladeClips, _clawDaggerClips, _femaleWalkClips, _femaleQinClips, _femaleFluteBranchClips;
    private static IEnumerable<Node> Nodes(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (Node item in Nodes(child)) yield return item; }

    internal static string Ensure(AnimationPlayer player, string sourceClip)
    {
        string alias = LibraryName + "/" + sourceClip;
        if (player.HasAnimation(alias)) return alias;
        var clips = sourceClip switch
        {
            "qin_stand2_w1" or "qin_walk_w1" => _femaleQinClips ??= Load(Bundle.FemaleQin),
            "d_stand2_w1" or "d_walk_w1" or "b_stand2_w1" or "b_walk_w1" or "d_move_w1" => _femaleFluteBranchClips ??= Load(Bundle.FemaleFluteBranch),
            "z_stand2_m1" or "z_walk_m1" or "renxia_stand2_m1" or "renxia_walk_m1" => _clawDaggerClips ??= Load(Bundle.ClawDagger),
            "s_stand2_m1" or "s_move_m1" or "s_walk_m1" => _dualBladeClips ??= Load(Bundle.DualBlade),
            "b_stand2_m1" or "b_walk_m1" => _penClips ??= Load(Bundle.Pen),
            "gun_stand2_m1" or "gun_move_m1" or "gun_walk_m1" => _stickClips ??= Load(Bundle.Stick),
            "g_stand2_m1" or "g_move_m1" or "g_walk_m1" => _bowClips ??= Load(Bundle.Bow),
            "q_stand2_m1" or "q_move_m1" or "q_walk_m1" => _spearClips ??= Load(Bundle.Spear),
            "z_move_m1" => _walkClips ??= Load(Bundle.UnarmedWalk),
            "z_move_w1" => _femaleWalkClips ??= Load(Bundle.FemaleWalk),
            "d_move_m1" or "c_move_m1" => _equippedWalkClips ??= Load(Bundle.EquippedWalk),
            _ => _clips ??= Load(Bundle.Equipped)
        };
        if (!clips.TryGetValue(sourceClip, out var source)) throw new InvalidDataException("clip_not_exported:" + sourceClip);
        Node root = player.GetNode(player.RootNode);
        var nodes = Nodes(root).OfType<Node3D>().ToArray();
        var animation = new Animation { Length = (float)source.Duration, LoopMode = Animation.LoopModeEnum.Linear };
        try
        {
            foreach (var track in source.Tracks)
            {
                string boneName = track.Path.Split('/')[^1];
                var bones = nodes.OfType<Skeleton3D>().Where(s => s.FindBone(boneName) >= 0).ToArray();
                NodePath path;
                if (bones.Length == 1) path = new NodePath(root.GetPathTo(bones[0]).ToString() + ":" + boneName);
                else
                {
                    var matches = nodes.Where(n => n.Name.ToString() == boneName && n is not BoneAttachment3D).ToArray();
                    if (bones.Length != 0 || matches.Length != 1) throw new InvalidDataException("track_target_missing_or_ambiguous:" + track.Path);
                    path = root.GetPathTo(matches[0]);
                }
                var kind = track.Kind switch
                { "position" => Animation.TrackType.Position3D, "rotation" => Animation.TrackType.Rotation3D,
                    "scale" => Animation.TrackType.Scale3D, _ => throw new InvalidDataException("track_kind") };
                int index = animation.AddTrack(kind);
                animation.TrackSetPath(index, path);
                // Same 30 Hz Hermite baking policy as convert_characters. Legacy
                // wrap=2 uses the actual key extent, never a synthetic 1s tail.
                int steps = Math.Max(1, (int)Math.Ceiling(source.Duration * source.Rate - 1e-5));
                Quaternion? previous = null;
                for (int frame = 0; frame <= steps; frame++)
                {
                    double time = source.Duration * frame / steps;
                    float x = (float)track.Components[0].Sample(time), y = (float)track.Components[1].Sample(time), z = (float)track.Components[2].Sample(time);
                    if (kind == Animation.TrackType.Rotation3D)
                    {
                        var q = new Quaternion(-x, -y, z, (float)track.Components[3].Sample(time)).Normalized();
                        if (previous is { } before && before.Dot(q) < 0) q = new Quaternion(-q.X, -q.Y, -q.Z, -q.W);
                        animation.RotationTrackInsertKey(index, time, q); previous = q;
                    }
                    else if (kind == Animation.TrackType.Position3D) animation.PositionTrackInsertKey(index, time, new Vector3(x, y, -z));
                    else animation.ScaleTrackInsertKey(index, time, new Vector3(x, y, z));
                }
            }
            if (!player.HasAnimationLibrary(LibraryName))
            {
                var library = new AnimationLibrary();
                if (player.AddAnimationLibrary(LibraryName, library) != Error.Ok)
                { library.Dispose(); throw new InvalidDataException("animation_library_add_failed"); }
            }
            if (player.GetAnimationLibrary(LibraryName).AddAnimation(sourceClip, animation) != Error.Ok)
                throw new InvalidDataException("animation_add_failed");
            return alias;
        }
        catch { animation.Dispose(); throw; }
    }

    private static Dictionary<string, Clip> Load(Bundle bundle)
    {
        string file = bundle switch
        {
            Bundle.FemaleQin => "female-qin-clips.json.gz",
            Bundle.FemaleFluteBranch => "female-flute-branch-clips.json.gz",
            Bundle.Spear => "spear-clips.json.gz",
            Bundle.Bow => "bow-clips.json.gz",
            Bundle.Stick => "stick-clips.json.gz",
            Bundle.Pen => "pen-clips.json.gz",
            Bundle.DualBlade => "dual-blade-clips.json.gz",
            Bundle.ClawDagger => "claw-dagger-clips.json.gz",
            Bundle.UnarmedWalk => "player-walk-clip.json.gz",
            Bundle.FemaleWalk => "female-walk-clip.json.gz",
            Bundle.EquippedWalk => "equipped-walk-clips.json.gz",
            _ => "equipped-clips.json.gz"
        };
        var bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), "LocomotionSource/" + file, CancellationToken.None, 128 * 1024);
        using var input = new MemoryStream(bytes);
        using var zip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        var buffer = new byte[8192]; int count;
        while ((count = zip.Read(buffer, 0, buffer.Length)) > 0)
        { if (output.Length + count > 512 * 1024) throw new InvalidDataException("clip_bundle_size"); output.Write(buffer, 0, count); }
        using var doc = JsonDocument.Parse(output.ToArray());
        var root = doc.RootElement;
        if (root.GetProperty("version").GetInt32() != 1) throw new InvalidDataException("clip_bundle_version");
        var result = new Dictionary<string, Clip>(StringComparer.Ordinal);
        var allowed = new HashSet<string>(bundle switch
        {
            Bundle.FemaleQin => new[] { "qin_stand2_w1", "qin_walk_w1" },
            Bundle.FemaleFluteBranch => new[] { "d_stand2_w1", "d_walk_w1", "b_stand2_w1", "b_walk_w1", "d_move_w1" },
            Bundle.Spear => new[] { "q_stand2_m1", "q_move_m1", "q_walk_m1" },
            Bundle.Bow => new[] { "g_stand2_m1", "g_move_m1", "g_walk_m1" },
            Bundle.Stick => new[] { "gun_stand2_m1", "gun_move_m1", "gun_walk_m1" },
            Bundle.Pen => new[] { "b_stand2_m1", "b_walk_m1" },
            Bundle.ClawDagger => new[] { "z_stand2_m1", "z_walk_m1", "renxia_stand2_m1", "renxia_walk_m1" },
            Bundle.DualBlade => new[] { "s_stand2_m1", "s_move_m1", "s_walk_m1" },
            Bundle.UnarmedWalk => new[] { "z_move_m1" },
            Bundle.FemaleWalk => new[] { "z_move_w1" },
            Bundle.EquippedWalk => new[] { "d_move_m1", "c_move_m1" },
            _ => new[] { "d_walk_m1", "d_walk_w1", "c_walk_m1", "d_stand2_m1", "d_stand2_w1", "c_stand2_m1" }
        }, StringComparer.Ordinal);
        foreach (var value in root.GetProperty("clips").EnumerateArray())
        {
            string name = value.GetProperty("name").GetString()!;
            double duration = value.GetProperty("duration").GetDouble();
            int rate = value.GetProperty("rate").GetInt32();
            if (!allowed.Remove(name) || !double.IsFinite(duration) || duration is <= 0 or > 3 || rate != 30)
                throw new InvalidDataException("clip_identity_or_duration");
            var tracks = value.GetProperty("tracks").EnumerateArray().Select(t =>
            {
                string kind = t.GetProperty("kind").GetString()!, path = t.GetProperty("path").GetString()!;
                int dimensions = kind == "rotation" ? 4 : kind is "position" or "scale" ? 3 : 0;
                var keys = t.GetProperty("keys").EnumerateArray().ToArray();
                if (dimensions == 0 || string.IsNullOrEmpty(path) || keys.Length is < 1 or > 128 || keys.Any(k => k.GetArrayLength() != 4 || k[1].GetArrayLength() != dimensions || k[2].GetArrayLength() != dimensions || k[3].GetArrayLength() != dimensions))
                    throw new InvalidDataException("clip_track_shape");
                return new Track(path, kind, Enumerable.Range(0, dimensions).Select(c => new UnitySourceCurve(keys.Select(k => new UnitySourceCurve.Key(k[0].GetDouble(), k[1][c].GetDouble(), k[2][c].GetDouble(), k[3][c].GetDouble())), maximumKeyTime: duration + .00001)).ToArray());
            }).ToArray();
            int expected = name is "qin_stand2_w1" or "qin_walk_w1" or "gun_stand2_m1" or "gun_move_m1" or "renxia_stand2_m1" ? 129 : name is "d_walk_m1" or "c_walk_m1" or "z_walk_m1" ? 126 : 123;
            if (tracks.Length != expected || tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != expected)
                throw new InvalidDataException("clip_track_coverage");
            result.Add(name, new Clip(name, duration, rate, tracks));
        }
        if (allowed.Count != 0) throw new InvalidDataException("clip_bundle_incomplete");
        return result;
    }
}
