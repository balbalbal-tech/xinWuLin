using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual.Daxumi;

/// <summary>NEW mobile receipt-only adapter. Actual195 starts the original
/// male1011 Chant curves and Channel sound together; original193/194 are unbound.
/// Each authorized positive176 may play its original damage catalog sound.
/// The animation clock never produces impacts or grants the server combo window.</summary>
public partial class MobileDaxumiVisuals : Node
{
    private sealed record Active(ActorView Caster, ActorView? Target, Node Node)
    { public Action? CasterExit { get; set; } public Action? TargetExit { get; set; } }
    private readonly List<Active> _active = [];
    private SkillVisualFence _fence;
    private long _highestEpoch, _lastSequence, _cast;
    private ActorView? _caster;
    private ZhanmoSourceData? _data;
    private bool _enabled;
    private const int MaximumActiveNodes = 64;
    public string Diagnostic { get; private set; } = "inactive";
    public const string ProfileSha256 = "017673e7bc8d3d971291cd94d0e64cf865f2649968518901835d572d4d72afc6";
    public const string ChannelSoundSha256 = "71815b0965443ab85b6e7f66b08dc045cd3bcdf5a6f35bf63e3ea76ef34030be";
    public const string DamageSoundSha256 = "d86dd01345623ba9a663ffc0d881574d04b0c683c7f9ee355311e39a02b1524a";

    public bool Activate(SkillVisualFence fence)
    {
        if (fence.CharacterId == 0 || fence.SelectionEpoch <= _highestEpoch || fence.LifecycleRevision < 0)
            return Reject("retired_context");
        Invalidate(); _fence = fence; _highestEpoch = fence.SelectionEpoch;
        _lastSequence = 0; _enabled = true; Diagnostic = "ready"; return true;
    }
    private bool Consume(SkillVisualFence fence, long sequence)
    {
        if (!_enabled || fence != _fence || sequence <= _lastSequence || sequence <= 0)
            return Reject("stale_or_replayed_event");
        _lastSequence = sequence; Prune(); return true;
    }
    public bool PlayChant(SkillVisualFence fence, long cast, long sequence, ActorView caster)
    {
        if (!Consume(fence, sequence) || cast <= _cast || cast <= 0 || !Valid(caster) || caster.Dead)
            return Reject("invalid_actual195_owner");
        _cast = cast; _caster = caster;
        // Only a current actual195 reaches this point. This fixed resource gap
        // is reported once per process, independently of action/audio loading.
        OriginalParticleDiagnosticOnce.Process.TryReport(11075, message => GD.PushWarning(message));
        ZhanmoSourceAnimation? animation = null;
        bool animated = false; string status = "";
        try
        {
            _data ??= DaxumiPresentationProfile.Parse(ReadExact(DaxumiPresentationProfile.ProfilePath, ProfileSha256, 1_500_000));
            if (_active.Count + 2 > MaximumActiveNodes || !caster.TryReserveZhanmoAnimationOwner(out long lease))
                return Reject("original_actor_lease_or_capacity_unavailable");
            animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            if (!animation.Initialize(caster, _data, lease))
            { animation.QueueFree(); return Reject("original123_tracks_not_bound"); }
            Watch(new(caster, null, animation)); animated = true;
        }
        catch (Exception error)
        {
            if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
            status = "original_chant_unavailable:" + error.Message;
        }
        bool audio = PlaySound(caster, null, "assets/audio/dxmzA.ogg", ChannelSoundSha256, out string audioStatus);
        Diagnostic = $"actual195_NEW_combined_chant_channel;original123_tracks={animated};original_dxmzA={audio};NEW_1x_serialized_stop;ready_hit_empty;go_shape19_unbound;{status};{audioStatus}";
        return animated || audio;
    }
    public bool PlayImpact(SkillVisualFence fence, long cast, long sequence, ActorView caster, ActorView target)
    {
        if (!Consume(fence, sequence) || cast != _cast || !ReferenceEquals(caster, _caster) ||
            !Valid(caster) || caster.Dead || !Valid(target) || ReferenceEquals(caster, target))
            return Reject("invalid_actual176_owner");
        // The network caller has already proved the current target creation and
        // positive damage. A lethal hit may arrive after its corpse projection.
        bool audio = PlaySound(caster, target, "assets/audio/lhq.ogg", DamageSoundSha256, out string status);
        Diagnostic = $"actual176_NEW_single_original_lhq={audio};original_hit_empty;{status}";
        return audio;
    }
    private bool PlaySound(ActorView caster, ActorView? target, string path, string hash, out string status)
    {
        status = ""; if (_active.Count >= MaximumActiveNodes) { status = "visual_capacity"; return false; }
        AudioStreamPlayer? sound = null;
        try
        {
            var stream = AudioStreamOggVorbis.LoadFromBuffer(ReadExact(path, hash, 32_768))
                ?? throw new InvalidDataException("original_audio_decode");
            // NEW single original file and Master mix; native catalog random
            // selection/volume/spatialization/instance limits remain unclaimed.
            sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound);
            var owned = sound;
            sound.Finished += () => { if (GodotObject.IsInstanceValid(owned) && !owned.IsQueuedForDeletion()) owned.QueueFree(); };
            Watch(new(caster, target, sound)); sound.Play(); return true;
        }
        catch (Exception error)
        {
            if (sound is not null && GodotObject.IsInstanceValid(sound)) { sound.Stop(); sound.QueueFree(); }
            status = "original_audio_unavailable:" + error.Message; return false;
        }
    }
    private static byte[] ReadExact(string path, string hash, int maximum)
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, maximum);
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != hash)
            throw new InvalidDataException("daxumi_original_asset_digest");
        return bytes;
    }
    private static bool Valid(Node node) => GodotObject.IsInstanceValid(node) && node.IsInsideTree() && !node.IsQueuedForDeletion();
    private void Watch(Active item)
    {
        item.CasterExit = () => { if (_active.Contains(item)) Release(item); };
        item.Caster.TreeExiting += item.CasterExit;
        if (item.Target is { } target)
        { item.TargetExit = () => { if (_active.Contains(item)) Release(item); }; target.TreeExiting += item.TargetExit; }
        _active.Add(item);
    }
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0 || delta > 60) return;
        foreach (var item in _active.ToArray())
        {
            if (!Valid(item.Caster) || item.Caster.Dead || item.Target is { } target && !Valid(target)) { Release(item); continue; }
            if (item.Node is ZhanmoSourceAnimation animation && GodotObject.IsInstanceValid(animation)) animation.Advance(delta);
        }
        Prune();
    }
    private void Release(Active item)
    {
        _active.Remove(item);
        if (item.CasterExit is { } c && GodotObject.IsInstanceValid(item.Caster)) item.Caster.TreeExiting -= c;
        if (item.TargetExit is { } t && item.Target is { } target && GodotObject.IsInstanceValid(target)) target.TreeExiting -= t;
        item.CasterExit = item.TargetExit = null;
        if (!GodotObject.IsInstanceValid(item.Node)) return;
        if (item.Node is ZhanmoSourceAnimation animation) animation.Stop();
        if (item.Node is AudioStreamPlayer sound) { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
    }
    private void Prune()
    {
        foreach (var item in _active.Where(item => !GodotObject.IsInstanceValid(item.Node) || item.Node.IsQueuedForDeletion() ||
            item.Node is ZhanmoSourceAnimation { Finished: true }).ToArray()) Release(item);
    }
    public void Invalidate()
    {
        foreach (var item in _active.ToArray()) Release(item);
        _enabled = false; _cast = 0; _caster = null; Diagnostic = "retired";
    }
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() { Invalidate(); _data = null; }
}
