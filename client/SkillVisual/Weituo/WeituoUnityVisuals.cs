using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Weituo;

// Thin presentation owner for actual actors. Its caller supplies a validated Saved
// receipt and is solely responsible for Damage+Hurt admission and generation changes.
// Missing sfx_sl_skr3008 has no proved alias: neither Ready nor Hit substitutes for Go.
internal partial class WeituoUnityVisuals : Node
{
    private ActorView? _caster, _target;
    private Node? _casterParent, _targetParent;
    private WeituoSourceData? _data;
    private WeituoHitSourceData? _hitData;
    private WeituoSourceAnimation? _animation;
    private WeituoReadyEffect? _ready;
    private WeituoMeshImpact? _impact;
    private AudioStreamPlayer? _sound;
    private WeituoPresentationClock? _clock;
    private Action? _ownerExit;
    private Action<long>? _castPoint, _retired;
    private long _owner, _highWater, _animationLease;
    private bool _exited, _impactAttempted;
    private string _layers = "";
    internal const string HitSoundPath = "assets/audio/wtq.ogg";
    internal const string HitSoundSha256 = "86d1c6e3f2330c602945e1a6d5775051b7638f6668fb70e4b89d571568417a18";
    // Explicit fixed port seed, not gameplay RNG, Unity PRNG or invented per-hit authority.
    internal const uint PresentationSeed = 11072;
    internal long CastOwner => _owner;
    internal bool Active { get; private set; }
    internal bool CastDue => _clock?.CastDue == true;
    internal double Age => _clock?.Age ?? 0;
    internal int ChantCount { get; private set; }
    internal int ReadyCount { get; private set; }
    internal int ImpactCount { get; private set; }
    internal int HitSoundCount { get; private set; }
    internal string Diagnostic { get; private set; } = "inactive";
    internal bool HitSoundPlaying => Valid(_sound) && _sound!.Playing;
    internal AudioStreamPlayer? SoundForInspection => _sound;
    internal WeituoSourceAnimation? AnimationForInspection => _animation;
    internal WeituoReadyEffect? ReadyForInspection => _ready;
    internal WeituoMeshImpact? ImpactForInspection => _impact;
    internal long AnimationLeaseForInspection => _animationLease;
    internal int ActiveNodeCount => !Active ? 0 :
        (Valid(_animation) && !_animation!.Finished ? 1 : 0) +
        (Valid(_ready) && !_ready!.Finished ? 1 : 0) + (Valid(_impact) && !_impact!.Finished ? 1 : 0);
    internal static bool Supports(string model) => model == TrainingAssets.Model;
    private bool Live => !_exited && Valid(this);
    private bool BindingValid => Valid(_caster) && Valid(_target) &&
        _caster!.GetParent() == _casterParent && _target!.GetParent() == _targetParent;

    internal bool Begin(long owner, ActorView caster, ActorView target, Action<long> castPoint, Action<long> retired)
    {
        if (!Live || owner <= _highWater || !Valid(caster) || !Valid(target) || caster.Dead || target.Dead ||
            ReferenceEquals(caster, target) || !Supports(caster.ModelPath) || castPoint is null || retired is null)
            return Reject("weituo_actor_or_owner_unavailable");
        Clear(true); _owner = _highWater = owner;
        _caster = caster; _target = target; _casterParent = caster.GetParent(); _targetParent = target.GetParent();
        _castPoint = castPoint; _retired = retired; _clock = new(); _impactAttempted = false;
        try
        {
            _data ??= WeituoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                WeituoSourceData.Root + "weituo-ready-source.json", default, 1_500_000));
            if (!caster.TryReserveWeituoAnimationOwner(out _animationLease)) throw new InvalidOperationException("source_actor_lease_unavailable");
            _animation = new WeituoSourceAnimation { AutomaticAdvance = false }; caster.AddChild(_animation);
            if (!_animation.Initialize(caster, _data, _animationLease)) throw new InvalidOperationException("source_animation_binding");
            Active = true; ChantCount++;
            _ownerExit = () => { if (Active && _owner == owner && ReferenceEquals(_caster, caster) && ReferenceEquals(_target, target)) Clear(true); };
            caster.TreeExiting += _ownerExit; target.TreeExiting += _ownerExit;
            _layers = "original_male1011_123_tracks";
            try
            {
                _ready = new WeituoReadyEffect(); AddChild(_ready); _ready.Initialize(caster, _data, owner);
                ReadyCount++; _layers += ";original_ready_once";
            }
            catch (Exception error) { StopReady(); _layers += ";ready_unavailable:" + error.GetType().Name + ":" + error.Message; }
            Describe(); return true;
        }
        catch (Exception error) { Clear(false); return Reject("weituo_source_failed:" + error.GetType().Name + ":" + error.Message); }
    }
    // Called once only by the real receipt adapter at its NEW166ms point, after
    // it has matched nonzero Damage and Hurt for this exact operation/skill/target.
    internal bool ShowImpact(long owner)
    {
        if (!Live || !Active || owner != _owner || !CastDue || _impactAttempted || !BindingValid || _caster!.Dead || _target!.Dead)
            return Reject("weituo_stale_early_duplicate_or_retired_impact");
        _impactAttempted = true; // including failed resource admission; never auto-replay
        bool shown = false;
        try
        {
            _hitData ??= WeituoHitSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                WeituoHitSourceData.Root + "weituo-hit-source.json", default, 1_500_000));
            _impact = new WeituoMeshImpact(); AddChild(_impact); _impact.Initialize(_hitData, _target, owner, PresentationSeed);
            ImpactCount++; shown = true; _layers += ";original_hit0_seven_layers_once;" + WeituoHitTimeline.RandomPolicy;
        }
        catch (Exception error) { StopImpact(); _layers += ";hit_unavailable:" + error.GetType().Name + ":" + error.Message; }
        // HealthComponent's damage-catalog audio is independent of optional mesh
        // conversion, but never starts at Chant, on Miss or on a replay.
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), HitSoundPath, default, 32_768);
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("weituo_wtq_decode");
            _sound = new AudioStreamPlayer { Name = "WeituoOriginalWtq", Stream = stream, Bus = "Master" }; AddChild(_sound);
            var sound = _sound;
            sound.Finished += () => {
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
            };
            sound.Play(); HitSoundCount++; _layers += ";original_wtq_once_NEW_Master_mix";
        }
        catch (Exception error) { StopSound(); _layers += ";wtq_unavailable:" + error.GetType().Name + ":" + error.Message; }
        Describe(); return shown;
    }
    internal void Advance(long owner, double delta)
    {
        if (!Live || !Active || owner != _owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return;
        if (!BindingValid || _caster!.Dead) { Clear(true); return; }
        // A newer action owns the same actor immediately. A naturally completed1s
        // source clip is different from an interrupted/stolen animation lease.
        if (_animation is null || !GodotObject.IsInstanceValid(_animation) && !_animation.Completed ||
            _animation.Finished && !_animation.Completed) { Clear(true); return; }
        if (!_animation.Finished) _animation.Advance(delta);
        if (!_animation.Completed && _animation.Finished) { Clear(true); return; }
        if (Valid(_ready) && !_ready!.Finished) _ready.Advance(owner, delta);
        var existingImpact = _impact;
        if (Valid(existingImpact) && !existingImpact!.Finished) existingImpact.Advance(owner, delta);
        bool castNow = _clock!.Advance(delta);
        if (castNow)
        {
            var callback = _castPoint; _castPoint = null; // once, even if callback retires/replaces us
            callback?.Invoke(owner);
            if (!Active || _owner != owner) return;
            // A coarse frame crosses166ms midway. Only its remainder ages the new Hit;
            // the Ready/animation keep the full frame, preserving partition invariance.
            if (_impact is not null && !ReferenceEquals(existingImpact, _impact) && Valid(_impact) && !_impact.Finished)
                _impact.Advance(owner, Math.Max(0, Age - WeituoPresentationClock.CastStartSeconds));
        }
        if (Age >= WeituoPresentationClock.CastStartSeconds + WeituoHitTimeline.RootDuration - 1e-12) Clear(true);
    }
    internal void Retire(long owner) { if (Active && owner == _owner) Clear(true); }
    private void Describe() => Diagnostic = _layers + ";NEW_table_default_presentation_clock_166ms;go_sfx_sl_skr3008_alias_unbound";
    private void StopReady()
    {
        if (_ready is not null && GodotObject.IsInstanceValid(_ready)) { _ready.Retire(_owner); if (!_ready.IsQueuedForDeletion()) _ready.QueueFree(); }
        _ready = null;
    }
    private void StopImpact()
    {
        if (_impact is not null && GodotObject.IsInstanceValid(_impact)) { _impact.Retire(_owner); if (!_impact.IsQueuedForDeletion()) _impact.QueueFree(); }
        _impact = null;
    }
    private void StopSound()
    {
        if (_sound is not null && GodotObject.IsInstanceValid(_sound)) { _sound.Stop(); if (!_sound.IsQueuedForDeletion()) _sound.QueueFree(); }
        _sound = null;
    }
    private void Clear(bool notify)
    {
        var retired = _retired; long owner = _owner;
        _castPoint = null; _retired = null; Active = false; _clock?.Cancel();
        var exit = _ownerExit; _ownerExit = null;
        if (exit is not null)
        {
            if (_caster is not null && GodotObject.IsInstanceValid(_caster)) _caster.TreeExiting -= exit;
            if (_target is not null && GodotObject.IsInstanceValid(_target)) _target.TreeExiting -= exit;
        }
        if (_animation is not null && GodotObject.IsInstanceValid(_animation)) _animation.Stop();
        _animation = null; StopReady(); StopImpact(); StopSound();
        _caster = null; _target = null; _casterParent = null; _targetParent = null; _animationLease = 0;
        Diagnostic = "weituo_owner_retired;go_sfx_sl_skr3008_alias_unbound";
        if (notify) retired?.Invoke(owner);
    }
    private bool Reject(string why) { Diagnostic = why; return false; }
    public override void _ExitTree()
    {
        _exited = true; Clear(true); _data = null; _hitData = null;
        if (!IsQueuedForDeletion()) QueueFree();
    }
}
