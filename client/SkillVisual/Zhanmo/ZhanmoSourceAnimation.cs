using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

/// <summary>Original 123 transform curves, sampled on the matching verified skeleton.
/// GS24 supports its verified m1/w1 profiles; GS27 is deliberately m1-only.
/// Sampling uses original tangents; it does not rename attack or bake a substitute clip.</summary>
public partial class ZhanmoSourceAnimation : Node
{
    public sealed record Pose(Vector3 Position, Quaternion Rotation, Vector3 Scale);
    private sealed record Binding(ZhanmoSourceData.Track Track, Node3D Node, int Bone);
    private sealed record BaseBinding(string Kind, Node3D Node, int Bone, Vector3 Vector, Quaternion Rotation);
    private readonly List<BaseBinding> _baseBindings = new();
    private readonly List<Binding> _bindings = new();
    private ActorView? _actor;
    private long _owner;
    private bool _initialized;
    private bool _exited;
    public ZhanmoSourceData? Data { get; private set; }
    public double Age { get; private set; }
    public bool Finished { get; private set; }
    public bool Completed { get; private set; }
    public int BoundTrackCount => _bindings.Count;
    public bool AutomaticAdvance { get; set; } = true;
    public Pose? ReadBoundPose(string sourcePath)
    {
        var binding = _bindings.FirstOrDefault(b => b.Track.Path == sourcePath);
        if (_exited || Finished || _actor is null || !GodotObject.IsInstanceValid(_actor) || !_actor.OwnsZhanmoAnimation(this, _owner) ||
            binding is null || !GodotObject.IsInstanceValid(binding.Node) || binding.Node.IsQueuedForDeletion() || !binding.Node.IsInsideTree()) return null;
        if (binding.Node is Skeleton3D skeleton && binding.Bone >= 0)
            return new Pose(skeleton.GetBonePosePosition(binding.Bone), skeleton.GetBonePoseRotation(binding.Bone), skeleton.GetBonePoseScale(binding.Bone));
        return new Pose(binding.Node.Position, binding.Node.Quaternion, binding.Node.Scale);
    }
    public bool Initialize(ActorView actor, ZhanmoSourceData data, long owner)
    {
        if (_initialized || _exited || Finished || owner <= 0 || !GodotObject.IsInstanceValid(this) || IsQueuedForDeletion() || !IsInsideTree())
            throw new InvalidOperationException("zhanmo_animation_initialize_once_in_tree");
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(data);
        if (!GodotObject.IsInstanceValid(actor) || !actor.IsAncestorOf(this)) throw new InvalidOperationException("zhanmo_sampler_must_belong_to_caster");
        _initialized = true; _actor = actor; _owner = owner; Data = data; ProcessPriority = 20;
        try
        {
            if (actor.BeginZhanmoAnimation(this, data, owner)) return true;
            Stop(); return false;
        }
        catch { Stop(); throw; }
    }
    internal void Bind(AnimationPlayer animation, ZhanmoSourceData data)
    {
        if (_bindings.Count != 0 || _exited || Finished || !ReferenceEquals(Data, data)) throw new InvalidOperationException("zhanmo_bind_once");
        // Build the entire binding transaction first. A missing or ambiguous original
        // path must not take the actor away from its currently playing animation.
        var pending = new List<Binding>();
        var pendingBase = new List<BaseBinding>();
        var baseChannels = data.BasePoseChannels.ToDictionary(x => (x.Path.Split('/')[^1], x.Kind));
        string idle = animation.GetAnimationList().FirstOrDefault(n => n == "idle" || n.EndsWith("/idle", StringComparison.Ordinal))
            ?? throw new InvalidDataException("zhanmo_template_idle_missing");
        var template = animation.GetAnimation(idle); var root = animation.GetNode(animation.RootNode);
        var source = data.Tracks.ToDictionary(t => (t.BoneName, t.Kind));
        for (int i = 0; i < template.GetTrackCount(); i++)
        {
            string kind = template.TrackGetType(i) switch { Animation.TrackType.Position3D => "Position", Animation.TrackType.Rotation3D => "Rotation", Animation.TrackType.Scale3D => "Scale", _ => "" };
            if (kind.Length == 0) continue;
            var path = template.TrackGetPath(i);
            var node = root.GetNodeOrNull<Node3D>(new NodePath(path.GetConcatenatedNames()));
            if (node is null) throw new InvalidDataException("zhanmo_template_node_missing_" + path);
            string name = path.GetSubNameCount() > 0 ? path.GetSubName(0).ToString() : node.Name.ToString();
            int bone = node is Skeleton3D skeleton ? skeleton.FindBone(name) : -1;
            if (path.GetSubNameCount() > 0 && bone < 0) throw new InvalidDataException("zhanmo_template_bone_missing_" + name);
            if (!source.Remove((name, kind), out var track))
            {
                if (data.Tracks.Any(t => t.BoneName == name && t.Kind == kind) || !baseChannels.Remove((name, kind)))
                    throw new InvalidDataException("zhanmo_template_ambiguous_track_" + name + "_" + kind);
                if (template.TrackGetKeyCount(i) < 1 || template.TrackGetKeyTime(i, 0) != 0)
                    throw new InvalidDataException("zhanmo_base_pose_zero_key_missing");
                var value = template.TrackGetKeyValue(i, 0);
                Vector3 vector = default; Quaternion rotation = Quaternion.Identity;
                if (kind == "Rotation")
                {
                    if (value.VariantType != Variant.Type.Quaternion) throw new InvalidDataException("zhanmo_base_pose_rotation_type");
                    rotation = value.AsQuaternion();
                    if (!rotation.IsFinite() || rotation.LengthSquared() < 1e-12f) throw new InvalidDataException("zhanmo_base_pose_rotation");
                    rotation = rotation.Normalized();
                }
                else
                {
                    if (value.VariantType != Variant.Type.Vector3) throw new InvalidDataException("zhanmo_base_pose_vector_type");
                    vector = value.AsVector3();
                    if (!vector.IsFinite()) throw new InvalidDataException("zhanmo_base_pose_vector");
                }
                pendingBase.Add(new BaseBinding(kind, node, bone, vector, rotation));
                continue;
            }
            pending.Add(new Binding(track, node, bone));
        }
        // Runtime glTF import removes constant channels from idle. Their original skill curves
        // still bind to the same real bones/nodes; never omit them or substitute idle motion.
        var nodes = Descendants(root).OfType<Node3D>().ToArray();
        foreach (var track in source.Values)
        {
            var existing = pending.FirstOrDefault(b => b.Track.Path == track.Path);
            if (existing is not null) { pending.Add(new Binding(track, existing.Node, existing.Bone)); continue; }
            var bones = nodes.OfType<Skeleton3D>().Select(s => (Node: s, Bone: s.FindBone(track.BoneName))).Where(b => b.Bone >= 0).ToArray();
            if (bones.Length == 1) { pending.Add(new Binding(track, bones[0].Node, bones[0].Bone)); continue; }
            var matches = nodes.Where(n => n.Name.ToString() == track.BoneName && n is not BoneAttachment3D).ToArray();
            if (bones.Length != 0 || matches.Length != 1) throw new InvalidDataException("zhanmo_original_path_missing_or_ambiguous_" + track.Path);
            pending.Add(new Binding(track, matches[0], -1));
        }
        if (baseChannels.Count != 0 || pendingBase.Count != data.BasePoseChannels.Count ||
            pendingBase.Select(b => (b.Node.GetInstanceId(), b.Bone, b.Kind)).Distinct().Count() != pendingBase.Count ||
            pendingBase.Any(b => pending.Any(t => ReferenceEquals(t.Node, b.Node) && t.Bone == b.Bone && t.Track.Kind == b.Kind)) ||
            pending.Count != data.Tracks.Count || pending.Select(b => (b.Node.GetInstanceId(), b.Bone, b.Track.Kind)).Distinct().Count() != data.Tracks.Count)
            throw new InvalidDataException("zhanmo_template_track_coverage");
        _bindings.AddRange(pending); _baseBindings.AddRange(pendingBase);
    }
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var descendant in Descendants(child)) yield return descendant; }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        if (_exited || Finished || _actor is null) return;
        if (!GodotObject.IsInstanceValid(_actor) || !_actor.IsInsideTree() || _actor.Dead || !_actor.OwnsZhanmoAnimation(this, _owner)) { Stop(); return; }
        Age = Math.Min(Data!.PlaybackDurationSeconds, Age + delta);
        Sample(Math.Min(Age, Data!.SourceKeyExtent));
        // NEW baseline playback is 1x source seconds. GS24 keeps its exact 1s.
        // GS27 preserves every original key through 1.0333334s; its separately
        // serialized StopTime=1 is retained as evidence, not claimed native clip.length.
        // Do not time-warp to the database's nominal 999ms stage total, infer hit time,
        // or invent original Unit field12/castSpeed. Receipt/owner/death can retire sooner.
        if (!Finished && Age >= Data!.PlaybackDurationSeconds) { Completed = true; Stop(); }
    }
    internal void Sample(double time)
    {
        if (!double.IsFinite(time) || time < 0 || time > (Data?.SourceKeyExtent ?? 0)) throw new ArgumentOutOfRangeException(nameof(time));
        if (_exited || Finished || _actor is null || !GodotObject.IsInstanceValid(_actor) || !_actor.OwnsZhanmoAnimation(this, _owner)) return;
        if (_bindings.Any(b => !GodotObject.IsInstanceValid(b.Node) || b.Node.IsQueuedForDeletion() || !b.Node.IsInsideTree() ||
            !_actor.IsAncestorOf(b.Node) || b.Node is Skeleton3D skeleton && b.Bone >= skeleton.GetBoneCount())) { Stop(); return; }
        if (_baseBindings.Any(b => !GodotObject.IsInstanceValid(b.Node) || b.Node.IsQueuedForDeletion() || !b.Node.IsInsideTree() ||
            !_actor.IsAncestorOf(b.Node) || b.Node is Skeleton3D skeleton && b.Bone >= skeleton.GetBoneCount())) { Stop(); return; }
        // These are already Godot-local values from the trusted idle clip, not Unity curves.
        // Apply on every sample, including the initial one, never inherit a previous skill pose.
        foreach (var b in _baseBindings)
        {
            if (b.Node is Skeleton3D skeleton && b.Bone >= 0)
            {
                switch (b.Kind)
                {
                    case "Position": skeleton.SetBonePosePosition(b.Bone, b.Vector); break;
                    case "Rotation": skeleton.SetBonePoseRotation(b.Bone, b.Rotation); break;
                    case "Scale": skeleton.SetBonePoseScale(b.Bone, b.Vector); break;
                }
            }
            else switch (b.Kind)
            {
                case "Position": b.Node.Position = b.Vector; break;
                case "Rotation": b.Node.Quaternion = b.Rotation; break;
                case "Scale": b.Node.Scale = b.Vector; break;
            }
        }
        foreach (var binding in _bindings)
        {
            var track = binding.Track;
            if (binding.Node is Skeleton3D skeleton && binding.Bone >= 0)
            {
                switch (track.Kind)
                {
                    case "Position": skeleton.SetBonePosePosition(binding.Bone, ZhanmoSourceData.Reflect(track.Vector(time))); break;
                    case "Rotation": skeleton.SetBonePoseRotation(binding.Bone, track.Rotation(time)); break;
                    case "Scale": skeleton.SetBonePoseScale(binding.Bone, track.Vector(time)); break;
                }
            }
            else switch (track.Kind)
            {
                case "Position": binding.Node.Position = ZhanmoSourceData.Reflect(track.Vector(time)); break;
                case "Rotation": binding.Node.Quaternion = track.Rotation(time); break;
                case "Scale": binding.Node.Scale = track.Vector(time); break;
            }
        }
    }
    public void Stop()
    {
        if (_exited || Finished) return; Finished = true;
        if (_actor is not null && GodotObject.IsInstanceValid(_actor)) _actor.EndZhanmoAnimation(this, _owner);
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
    }
    public override void _ExitTree()
    {
        if (!Finished && _actor is not null && GodotObject.IsInstanceValid(_actor)) _actor.EndZhanmoAnimation(this, _owner);
        _exited = true; Finished = true; _bindings.Clear(); _baseBindings.Clear();
        if (!IsQueuedForDeletion()) QueueFree(); // A detached/re-added caster must not retain finished sampler nodes.
    }
}
