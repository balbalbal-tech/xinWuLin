using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Weituo;

/// <summary>Mobile receipt-only adapter: one actual195 chant, independent effects
/// for each authorized positive176 sequence. The CombatTest166ms proxy is not used.
/// Neither source animation, Ready, Hit nor a local clock creates a server hit.</summary>
public partial class MobileWeituoVisuals : Node
{
    private sealed record Active(long Cast, long Sequence, ActorView Caster, ActorView? Target, Node Node)
    { public Action? CasterExit { get; set; } public Action? TargetExit { get; set; } }
    private readonly List<Active> _active = [];
    private SkillVisualFence _fence;
    private long _highestEpoch, _lastSequence, _cast;
    private ActorView? _caster;
    private WeituoSourceData? _data;
    private WeituoHitSourceData? _hitData;
    private bool _enabled;
    // NEW renderer safety bound. This is not a prescribed number of server hits.
    private const int MaximumActiveNodes = 256;
    private const string SoundHash = WeituoUnityVisuals.HitSoundSha256;
    public string Diagnostic { get; private set; } = "inactive";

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
        // Asset/binding failures still consume the actual receipt once.
        _lastSequence = sequence; Prune(); return true;
    }

    public bool PlayChant(SkillVisualFence fence, long cast, long sequence, ActorView caster)
    {
        if (!Consume(fence, sequence) || cast <= _cast || cast <= 0 || !Valid(caster) || caster.Dead)
            return Reject("invalid_actual195_owner");
        _cast = cast; _caster = caster;
        WeituoSourceAnimation? animation = null;
        try
        {
            _data ??= WeituoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                WeituoSourceData.Root + "weituo-ready-source.json", default, 1_500_000));
            if (_active.Count + 2 > MaximumActiveNodes || !caster.TryReserveWeituoAnimationOwner(out long lease))
                return Reject("original_actor_lease_or_capacity_unavailable");
            animation = new WeituoSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            if (!animation.Initialize(caster, _data, lease))
            { animation.QueueFree(); return Reject("original123_tracks_not_bound"); }
            Watch(new(cast, sequence, caster, null, animation));
            string readyStatus;
            WeituoReadyEffect? ready = null;
            try
            {
                ready = new WeituoReadyEffect(); AddChild(ready); ready.Initialize(caster, _data, sequence);
                Watch(new(cast, sequence, caster, null, ready)); readyStatus = "original_ready_once";
            }
            catch (Exception error)
            {
                if (ready is not null && GodotObject.IsInstanceValid(ready))
                { ready.Retire(sequence); if (!ready.IsQueuedForDeletion()) ready.QueueFree(); }
                readyStatus = "ready_unavailable:" + error.Message;
            }
            Diagnostic = "actual195_original123_tracks_NEW_1x_serialized_stop;" + readyStatus + ";go_alias_unbound"; return true;
        }
        catch (Exception error)
        {
            if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
            return Reject("original_chant_failed:" + error.Message);
        }
    }

    public bool PlayImpact(SkillVisualFence fence, long cast, long sequence, ActorView caster, ActorView target)
    {
        if (!Consume(fence, sequence) || cast != _cast || !ReferenceEquals(caster, _caster) ||
            !Valid(caster) || caster.Dead || !Valid(target) || ReferenceEquals(caster, target) ||
            !WeituoImpactTargets.Supports(target.ModelPath))
            return Reject("invalid_actual176_owner");
        // A lethal actual176 may target an already projected corpse. Its current
        // controller/creation proof belongs to the network caller, not HP>0 here.
        if (_active.Count + 2 > MaximumActiveNodes) return Reject("visual_capacity");
        bool effect = false, audio = false;
        string failure = "";
        WeituoMeshImpact? impact = null;
        try
        {
            _hitData ??= WeituoHitSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                WeituoHitSourceData.Root + "weituo-hit-source.json", default, 1_500_000));
            impact = new WeituoMeshImpact(); AddChild(impact);
            // Each confirmed hit gets a distinct instance/timeline owner. Reusing
            // the cast owner in a new instance would also be safe, but the actual
            // event sequence makes independent retirement explicit.
            impact.Initialize(_hitData, target, sequence, WeituoUnityVisuals.PresentationSeed);
            Watch(new(cast, sequence, caster, target, impact)); effect = true;
        }
        catch (Exception error)
        {
            if (impact is not null && GodotObject.IsInstanceValid(impact))
            { impact.Retire(sequence); if (!impact.IsQueuedForDeletion()) impact.QueueFree(); }
            failure = "original_hit_failed:" + error.Message;
        }
        AudioStreamPlayer? sound = null;
        try
        {
            // NEW single original wtq.ogg selection per actual positive176;
            // original catalog random selection/instance limits are not claimed.
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), WeituoUnityVisuals.HitSoundPath, CancellationToken.None, 32_768);
            if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != SoundHash)
                throw new InvalidDataException("weituo_original_damage_sound_digest");
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("weituo_original_damage_sound_decode");
            sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound);
            var owned = sound;
            sound.Finished += () => { if (GodotObject.IsInstanceValid(owned) && !owned.IsQueuedForDeletion()) owned.QueueFree(); };
            Watch(new(cast, sequence, caster, target, sound)); sound.Play(); audio = true;
        }
        catch (Exception error)
        {
            if (sound is not null && GodotObject.IsInstanceValid(sound)) { sound.Stop(); sound.QueueFree(); }
            failure += ";original_audio_failed:" + error.Message;
        }
        Diagnostic = $"actual176_independent_hit={effect};NEW_single_original_audio={audio};{WeituoHitTimeline.RandomPolicy};{failure}";
        return effect || audio;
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
            if (item.Node is WeituoSourceAnimation animation && GodotObject.IsInstanceValid(animation)) animation.Advance(delta);
            if (item.Node is WeituoReadyEffect ready && GodotObject.IsInstanceValid(ready)) ready.Advance(item.Sequence, delta);
            if (item.Node is WeituoMeshImpact impact && GodotObject.IsInstanceValid(impact))
            {
                // Each node retains the actual event sequence used at Initialize.
                impact.Advance(item.Sequence, delta);
            }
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
        if (item.Node is WeituoSourceAnimation animation) animation.Stop();
        if (item.Node is WeituoReadyEffect ready)
        { ready.Retire(item.Sequence); if (!ready.IsQueuedForDeletion()) ready.QueueFree(); }
        if (item.Node is WeituoMeshImpact impact)
        { impact.Retire(item.Sequence); if (!impact.IsQueuedForDeletion()) impact.QueueFree(); }
        if (item.Node is AudioStreamPlayer sound) { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
    }
    private void Prune()
    {
        foreach (var item in _active.Where(item => !GodotObject.IsInstanceValid(item.Node) || item.Node.IsQueuedForDeletion() ||
            item.Node is WeituoSourceAnimation { Finished: true } or WeituoReadyEffect { Finished: true } or WeituoMeshImpact { Finished: true }).ToArray()) Release(item);
    }
    public void Invalidate()
    {
        foreach (var item in _active.ToArray()) Release(item);
        _enabled = false; _cast = 0; _caster = null; Diagnostic = "retired";
    }
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() { Invalidate(); _data = null; _hitData = null; }
}
