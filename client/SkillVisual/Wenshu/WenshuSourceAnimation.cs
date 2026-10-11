using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>Original 123 transform curves, sampled on the verified male1 skeleton.
/// Sampling uses original tangents; it does not rename attack or bake a substitute clip.</summary>
public partial class WenshuSourceAnimation : Node
{
    public sealed record Pose(Vector3 Position, Quaternion Rotation, Vector3 Scale);
    private sealed record Binding(WenshuSourceData.Track Track, Node3D Node, int Bone);
    private readonly List<Binding> _bindings = new();
    private ActorView? _actor;
    private long _owner;
    private bool _exited;
    public double Age { get; private set; }
    public bool Finished { get; private set; }
    public int BoundTrackCount => _bindings.Count;
    public bool AutomaticAdvance { get; set; } = true;
    public Pose? ReadBoundPose(string sourcePath)
    {
        var binding = _bindings.FirstOrDefault(b => b.Track.Path == sourcePath);
        if (_exited || Finished || binding is null || !GodotObject.IsInstanceValid(binding.Node) || binding.Node.IsQueuedForDeletion() || !binding.Node.IsInsideTree()) return null;
        if (binding.Node is Skeleton3D skeleton && binding.Bone >= 0)
            return new Pose(skeleton.GetBonePosePosition(binding.Bone), skeleton.GetBonePoseRotation(binding.Bone), skeleton.GetBonePoseScale(binding.Bone));
        return new Pose(binding.Node.Position, binding.Node.Quaternion, binding.Node.Scale);
    }
    public bool Initialize(ActorView actor, WenshuSourceData data, long owner)
    {
        if (_exited || owner <= 0 || _actor is not null || !GodotObject.IsInstanceValid(this) || !IsInsideTree()) throw new InvalidOperationException("wenshu_animation_initialize_once_in_tree");
        _actor = actor; _owner = owner; ProcessPriority = 20;
        if (actor.BeginWenshuAnimation(this, data, owner)) return true;
        _actor = null; return false;
    }
    internal void Bind(AnimationPlayer animation, WenshuSourceData data)
    {
        string idle = animation.GetAnimationList().FirstOrDefault(n => n == "idle" || n.EndsWith("/idle", StringComparison.Ordinal))
            ?? throw new InvalidDataException("wenshu_template_idle_missing");
        var template = animation.GetAnimation(idle); var root = animation.GetNode(animation.RootNode);
        var source = data.Tracks.ToDictionary(t => (t.BoneName, t.Kind));
        for (int i = 0; i < template.GetTrackCount(); i++)
        {
            string kind = template.TrackGetType(i) switch { Animation.TrackType.Position3D => "Position", Animation.TrackType.Rotation3D => "Rotation", Animation.TrackType.Scale3D => "Scale", _ => "" };
            if (kind.Length == 0) continue;
            var path = template.TrackGetPath(i);
            var node = root.GetNodeOrNull<Node3D>(new NodePath(path.GetConcatenatedNames()));
            if (node is null) throw new InvalidDataException("wenshu_template_node_missing_" + path);
            string name = path.GetSubNameCount() > 0 ? path.GetSubName(0).ToString() : node.Name.ToString();
            if (!source.Remove((name, kind), out var track)) throw new InvalidDataException("wenshu_template_ambiguous_track_" + name + "_" + kind);
            int bone = node is Skeleton3D skeleton ? skeleton.FindBone(name) : -1;
            if (path.GetSubNameCount() > 0 && bone < 0) throw new InvalidDataException("wenshu_template_bone_missing_" + name);
            _bindings.Add(new Binding(track, node, bone));
        }
        // Runtime glTF import removes constant channels from idle. Their original skill curves
        // still bind to the same real bones/nodes; never omit them or substitute idle motion.
        var nodes = Descendants(root).OfType<Node3D>().ToArray();
        foreach (var track in source.Values)
        {
            var existing = _bindings.FirstOrDefault(b => b.Track.Path == track.Path);
            if (existing is not null) { _bindings.Add(new Binding(track, existing.Node, existing.Bone)); continue; }
            var bones = nodes.OfType<Skeleton3D>().Select(s => (Node: s, Bone: s.FindBone(track.BoneName))).Where(b => b.Bone >= 0).ToArray();
            if (bones.Length == 1) { _bindings.Add(new Binding(track, bones[0].Node, bones[0].Bone)); continue; }
            var matches = nodes.Where(n => n.Name.ToString() == track.BoneName && n is not BoneAttachment3D).ToArray();
            if (bones.Length != 0 || matches.Length != 1) throw new InvalidDataException("wenshu_original_path_missing_or_ambiguous_" + track.Path);
            _bindings.Add(new Binding(track, matches[0], -1));
        }
        source.Clear();
        if (_bindings.Count != 123 || source.Count != 0) throw new InvalidDataException("wenshu_template_track_coverage");
    }
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var descendant in Descendants(child)) yield return descendant; }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        if (_exited || Finished || _actor is null) return;
        if (!GodotObject.IsInstanceValid(_actor) || !_actor.IsInsideTree() || _actor.Dead || !_actor.OwnsWenshuAnimation(this, _owner)) { Stop(); return; }
        Age = Math.Min(WenshuSourceData.SerializedClipStopTime, Age + delta);
        Sample(Math.Min(Age, WenshuSourceData.KeyExtent));
        // Conservative NEW standalone policy: keep the original final keyed pose through
        // serialized StopTime=1. The native clip.length/speed and server SpellStop timing
        // are not proven by maxKey=.43333337; explicit owner/death/exit can retire sooner.
        if (Age >= WenshuSourceData.SerializedClipStopTime) Stop();
    }
    internal void Sample(double time)
    {
        if (_exited || Finished || _actor is null || !GodotObject.IsInstanceValid(_actor) || !_actor.OwnsWenshuAnimation(this, _owner)) return;
        if (_bindings.Any(b => !GodotObject.IsInstanceValid(b.Node) || b.Node.IsQueuedForDeletion() || !b.Node.IsInsideTree())) { Stop(); return; }
        foreach (var binding in _bindings)
        {
            var track = binding.Track;
            if (binding.Node is Skeleton3D skeleton && binding.Bone >= 0)
            {
                switch (track.Kind)
                {
                    case "Position": skeleton.SetBonePosePosition(binding.Bone, WenshuSourceData.Reflect(track.Vector(time))); break;
                    case "Rotation": skeleton.SetBonePoseRotation(binding.Bone, track.Rotation(time)); break;
                    case "Scale": skeleton.SetBonePoseScale(binding.Bone, track.Vector(time)); break;
                }
            }
            else switch (track.Kind)
            {
                case "Position": binding.Node.Position = WenshuSourceData.Reflect(track.Vector(time)); break;
                case "Rotation": binding.Node.Quaternion = track.Rotation(time); break;
                case "Scale": binding.Node.Scale = track.Vector(time); break;
            }
        }
    }
    public void Stop()
    {
        if (_exited || Finished) return; Finished = true;
        if (_actor is not null && GodotObject.IsInstanceValid(_actor)) _actor.EndWenshuAnimation(this, _owner);
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
    }
    public override void _ExitTree()
    {
        if (!Finished && _actor is not null && GodotObject.IsInstanceValid(_actor)) _actor.EndWenshuAnimation(this, _owner);
        _exited = true; Finished = true; _bindings.Clear();
        if (!IsQueuedForDeletion()) QueueFree(); // A detached/re-added caster must not retain finished sampler nodes.
    }
}
