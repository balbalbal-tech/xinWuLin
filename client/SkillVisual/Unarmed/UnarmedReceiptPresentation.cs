using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual.Unarmed;

/// <summary>Unconnected source presentation foundation. Only explicit admitted receipts
/// drive stages/audio. No187 sender, action button, damage, HP mutation or proxy clock.</summary>
internal partial class UnarmedReceiptPresentation : Node
{
    private readonly UnarmedReceiptSequence _sequence = new();
    private ActorView? _caster, _target;
    private Node? _casterParent, _targetParent;
    private uint _casterId, _targetId;
    private ZhanmoSourceAnimation? _animation;
    private UnarmedSourceData? _source;
    private readonly List<AudioStreamPlayer> _sounds = new();
    private Action? _ownerExit;
    private long _lease;
    internal bool Active => _sequence.Active;
    internal int ActionCount { get; private set; }
    internal int ChannelSoundCount { get; private set; }
    internal int HurtSoundCount { get; private set; }
    internal string Diagnostic { get; private set; } = "unconnected_source_foundation";
    private static bool Valid(Node? n) => n is not null && GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion() && n.IsInsideTree();
    private bool CurrentActors => Valid(_caster) && Valid(_target) && !_caster!.Dead &&
        ReferenceEquals(_caster.GetParent(), _casterParent) && ReferenceEquals(_target!.GetParent(), _targetParent) &&
        _caster.EntityId == _casterId && _target.EntityId == _targetId && _caster.ModelPath == UnarmedSourceData.ModelPath;

    // The future admitted Networking consumer owns protocol validation and current
    // object creation/scope checks. This API cannot grant a combat capability.
    internal bool BindAccepted188(long owner, UnarmedVisualIdentity identity, ActorView caster, ActorView target)
    {
        if (!Valid(this) || !Valid(caster) || !Valid(target) || caster.Dead || ReferenceEquals(caster, target) ||
            caster.ModelPath != UnarmedSourceData.ModelPath || owner <= _sequence.Owner || identity.Serial == 0 || identity.Instance == 0)
            return false;
        Clear();
        if (!_sequence.BindAccepted188(owner, identity)) return false;
        _caster = caster; _target = target; _casterParent = caster.GetParent(); _targetParent = target.GetParent();
        _casterId = caster.EntityId; _targetId = target.EntityId;
        _ownerExit = () => { if (_sequence.Owner == owner) Clear(); };
        caster.TreeExiting += _ownerExit; target.TreeExiting += _ownerExit;
        Diagnostic = "admitted188_waiting_for_actual193"; return true;
    }
    internal bool Observe(long owner, UnarmedVisualIdentity current, long receipt, ushort opcode,
        int displaySkillId, int level, int animationTime = 0, int damage = 0)
    {
        if (!CurrentActors) { Clear(); return false; }
        var action = _sequence.Observe(owner, current, receipt, opcode, displaySkillId, level, animationTime, damage);
        if (action == UnarmedVisualAction.None) return false;
        try
        {
            switch (action)
            {
                case UnarmedVisualAction.Chant:
                    _source ??= UnarmedSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                        UnarmedSourceData.Root + "unarmed-m1.json", default, 1_500_000));
                    if (!_caster!.TryReserveZhanmoAnimationOwner(out _lease)) throw new InvalidOperationException("unarmed_actor_lease_unavailable");
                    _animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; _caster.AddChild(_animation);
                    if (!_animation.Initialize(_caster, ZhanmoSourceData.FromUnarmed(_source), _lease))
                        throw new InvalidOperationException("unarmed_original_track_binding");
                    ActionCount++; break;
                case UnarmedVisualAction.ChannelSound:
                    PlaySound(UnarmedSourceData.ChannelSoundPath); ChannelSoundCount++; break;
                case UnarmedVisualAction.PositiveHurtSound:
                    PlaySound(UnarmedSourceData.HurtSoundPath); HurtSoundCount++; break;
                // Original animIdGo is empty. Zero damage owns no hit audio.
                case UnarmedVisualAction.CastWithoutReplay:
                case UnarmedVisualAction.ZeroHurt: break;
            }
            Diagnostic = "receipt_" + opcode + "_" + action;
        }
        catch (Exception error)
        {
            // Receipt remains consumed. A missing source asset cannot invent a substitute,
            // become a retry loop, cancel server damage, or start a local combat timer.
            Diagnostic = "unarmed_source_unavailable_once:" + error.GetType().Name + ":" + error.Message;
            if (action == UnarmedVisualAction.Chant) StopAnimation();
        }
        return true;
    }
    public override void _Process(double delta)
    {
        if (!Active) return;
        if (!CurrentActors) { Clear(); return; }
        if (!double.IsFinite(delta) || delta < 0 || delta > 60) return;
        if (_animation is { Finished: true, Completed: false }) { Clear(); return; }
        if (_animation is { Finished: false } sampler)
        {
            if (!Valid(sampler) || !_caster!.OwnsZhanmoAnimation(sampler, _lease)) { Clear(); return; }
            sampler.Advance(delta); // Only original pose sampling; never generates194/195/176.
        }
        _sounds.RemoveAll(n => !GodotObject.IsInstanceValid(n) || n.IsQueuedForDeletion());
    }
    private void PlaySound(string path)
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, 1_048_576);
        if (bytes.Length < 4 || bytes[0] != 'O' || bytes[1] != 'g' || bytes[2] != 'g' || bytes[3] != 'S')
            throw new InvalidDataException("unarmed_original_ogg");
        var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("unarmed_ogg_decode");
        if (!double.IsFinite(stream.GetLength()) || stream.GetLength() is <= 0 or > 30) throw new InvalidDataException("unarmed_audio_duration");
        if (_sounds.Count >= 32) throw new InvalidOperationException("unarmed_audio_budget");
        var sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound); _sounds.Add(sound);
        sound.Finished += () => { _sounds.Remove(sound); if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree(); };
        sound.Play(); // NEW Master mix; exact original bytes, no claimed original mixer parity.
    }
    internal void Retire(long owner) { if (owner == _sequence.Owner) Clear(); }
    private void StopAnimation()
    {
        var animation = _animation; _animation = null;
        if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
        _lease = 0;
    }
    private void Clear()
    {
        _sequence.Retire(_sequence.Owner);
        if (_ownerExit is { } exit)
        {
            if (_caster is not null && GodotObject.IsInstanceValid(_caster)) _caster.TreeExiting -= exit;
            if (_target is not null && GodotObject.IsInstanceValid(_target)) _target.TreeExiting -= exit;
        }
        _ownerExit = null; StopAnimation();
        foreach (var sound in _sounds.ToArray()) if (GodotObject.IsInstanceValid(sound))
        { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
        _sounds.Clear(); _caster = _target = null; _casterParent = _targetParent = null;
    }
    public override void _ExitTree() => Clear();
}
