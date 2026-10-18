using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Wubu;

namespace Jianxia2.Client.SkillVisual.Tumo;

/// <summary>One admitted blade-action definition drives original animation/audio; no local CastPoint or legacy hit.</summary>
internal partial class TumoDemoReceiptPresentation : Node
{
    internal const string OriginalSoundPath = "assets/audio/zmdf.ogg";
    private readonly TumoDemoReceiptSequence _sequence = new();
    private ActorView? _caster;
    private Node? _casterParent;
    private uint _casterId;
    private ZhanmoSourceAnimation? _animation;
    private readonly Dictionary<int, ZhanmoSourceData> _sources = new();
    private readonly List<AudioStreamPlayer> _sounds = new();
    private Action? _ownerExit;
    private long _lease;
    internal bool Active => _sequence.Active;
    internal bool AutomaticAdvance { get; set; } = true;
    internal int ActionCount { get; private set; }
    internal int ChannelSoundCount { get; private set; }
    internal int PlayingSoundCount => _sounds.Count;
    internal string Diagnostic { get; private set; } = "waiting_for_admitted_root";
    private static bool Valid(Node? n) => n is not null && GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion() && n.IsInsideTree();
    private bool CurrentCaster => Valid(_caster) && !_caster!.Dead &&
        ReferenceEquals(_caster.GetParent(), _casterParent) && _caster.EntityId == _casterId &&
        _caster.ModelPath == ZhanmoSourceData.MaleModelPath;

    // Networking has already validated actual188, current scope and both creations.
    internal bool BindAccepted188(long owner, TumoDemoVisualIdentity identity, ActorView caster)
    {
        if (!Valid(this) || !Valid(caster) || caster.Dead || caster.ModelPath != ZhanmoSourceData.MaleModelPath ||
            !_sequence.BindAccepted188(owner, identity)) return false;
        if (_caster is not null && !ReferenceEquals(_caster, caster)) ClearSounds();
        UnbindCaster(); StopAnimation();
        _caster = caster; _casterParent = caster.GetParent(); _casterId = caster.EntityId;
        _ownerExit = Clear; caster.TreeExiting += _ownerExit;
        Diagnostic = "admitted188_waiting_for_actual193"; return true;
    }
    internal bool Observe(long owner, TumoDemoVisualIdentity current, long receipt, ushort opcode,
        int animationTime = 0, bool isCanceled = false)
    {
        if (!CurrentCaster) { Clear(); return false; }
        if (current.Definition is not { } definition) return false;
        var action = _sequence.Observe(owner, current, receipt, opcode, definition.DisplaySkillId, definition.Level, animationTime, isCanceled);
        if (action == TumoDemoVisualAction.None) return false;
        try
        {
            switch (action)
            {
                case TumoDemoVisualAction.Chant:
                    if (!_sources.TryGetValue(definition.DisplaySkillId, out var source))
                    {
                        source = definition.DisplaySkillId switch
                        { 1038 => TumoPresentationProfile.Load(), 11027 => WubuPresentationProfile.Load(),
                            _ => throw new InvalidDataException("blade_demo_source_definition") };
                        _sources.Add(definition.DisplaySkillId, source);
                    }
                    if (!_caster!.TryReserveZhanmoAnimationOwner(out _lease)) throw new InvalidOperationException("tumo_actor_lease_unavailable");
                    _animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; _caster.AddChild(_animation);
                    if (!_animation.Initialize(_caster, source, _lease)) throw new InvalidOperationException("tumo_original_track_binding");
                    ActionCount++; break;
                case TumoDemoVisualAction.ChannelSound:
                    PlaySound(); ChannelSoundCount++; break;
                case TumoDemoVisualAction.CastWithoutReplay:
                    break; // Both original animIdGo values are empty. The v2 demo never invokes any legacy Wubu hit path.
                case TumoDemoVisualAction.Stop:
                    StopAnimation(); break; // Original Hero197 does not write pose or stop a one-shot audio tail.
            }
            Diagnostic = "receipt_" + opcode + "_" + action;
        }
        catch (Exception error)
        {
            // Consume once. Missing audio never blocks the already started action.
            Diagnostic = "tumo_source_unavailable_once:" + error.GetType().Name + ":" + error.Message;
            if (action == TumoDemoVisualAction.Chant) StopAnimation();
            GD.PushWarning(Diagnostic);
        }
        return true;
    }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    internal void Advance(double delta)
    {
        _sounds.RemoveAll(n => !GodotObject.IsInstanceValid(n) || n.IsQueuedForDeletion());
        if (_caster is null) return;
        if (!CurrentCaster) { Clear(); return; }
        if (!double.IsFinite(delta) || delta < 0 || delta > 60) return;
        if (_animation is { Finished: false } sampler)
        {
            if (!Valid(sampler) || !_caster!.OwnsZhanmoAnimation(sampler, _lease)) { StopAnimation(); return; }
            // Original key sampling only. The existing1s endpoint never emits195/197.
            sampler.Advance(delta);
        }
    }
    private void PlaySound()
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), OriginalSoundPath, default, 1_048_576);
        if (bytes.Length < 4 || bytes[0] != 'O' || bytes[1] != 'g' || bytes[2] != 'g' || bytes[3] != 'S')
            throw new InvalidDataException("tumo_original_ogg");
        var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("tumo_ogg_decode");
        if (!double.IsFinite(stream.GetLength()) || stream.GetLength() is <= 0 or > 30) throw new InvalidDataException("tumo_audio_duration");
        if (_sounds.Count >= 32) throw new InvalidOperationException("tumo_audio_budget");
        var sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound); _sounds.Add(sound);
        sound.Finished += () => { _sounds.Remove(sound); if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree(); };
        sound.Play(); // NEW Master mix; original source bytes, no claim of original mixer parity.
    }
    internal void Retire() => Clear();
    private void StopAnimation()
    {
        var animation = _animation; _animation = null;
        if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
        _lease = 0;
    }
    private void UnbindCaster()
    {
        if (_ownerExit is { } exit && _caster is not null && GodotObject.IsInstanceValid(_caster)) _caster.TreeExiting -= exit;
        _ownerExit = null;
    }
    private void ClearSounds()
    {
        foreach (var sound in _sounds.ToArray()) if (GodotObject.IsInstanceValid(sound))
        { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
        _sounds.Clear();
    }
    private void Clear()
    {
        _sequence.Retire(_sequence.Owner); UnbindCaster(); StopAnimation(); ClearSounds();
        _caster = null; _casterParent = null;
    }
    public override void _ExitTree() => Clear();
}
