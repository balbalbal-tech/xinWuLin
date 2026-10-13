using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// GS2328 skill_gb_1004_m1 uses Channel0 quan, Cast566ms Damage bwqC and .90000004s action.
// Its independent audio tails finish naturally or hit separate real-clock deadlines.
// GS2360 skill_sl_01_m1 uses Channel0 zmdf, Cast500ms feedback and its complete1s action.
// Original sfx_ks_hit is owned separately; no Hit sound catalog is present.
// GS25 skill_sl_1011_m1 uses Ready900ms/.6, Cast600ms and one Channel fmgf. Go alias/Hit mesh stay unbound.
// GS41 skill_sl_3014_m1 uses Cast433ms, Channel dxmzA and separately validated Damage lhq; no Ready/Hit, Go unbound.
// GS2329 skill_gb_01_m1 uses Cast500ms, one Channel quan, full key tail and 1067ms cleanup.
// GS2458 skill_mj_1003 uses its exact m1/w1 profile, 633ms default Cast, no skill-specific FX or sound.
// Shared original-curve owner: GS2359 skill_sl_1005/zmdf has no Ready, Go, Hit or missile FX.
// Existing right-hand-trail profiles: GS24 act_j2/zmdf, GS27 skill_sl_1009/no sound.
// GS27 uses its explicit 1033ms Ready duration; every old GS24 default is unchanged. The unproved
// sfx_sl_skr1011 addressable key is deliberately not replaced by *_hit.
internal partial class ZhanmoUnityVisuals : Node
{
    private ActorView? _caster, _target;
    private Node? _casterParent, _targetParent;
    private ZhanmoSourceAnimation? _animation;
    private ZhanmoWeaponTrail? _trail;
    private AudioStreamPlayer? _sound;
    private ZhanmoPresentationClock? _clock;
    private Action? _ownerExit;
    private Action<long>? _castPoint, _retired;
    private double _cleanupAge = double.PositiveInfinity;
    private long _owner, _highWater, _animationLease;
    internal long CastOwner => _owner;
    internal bool Active { get; private set; }
    internal bool CastDue => _clock?.CastDue == true;
    internal double Age => _clock?.Age ?? 0;
    internal bool SoundPlaying => Valid(_sound) && _sound!.Playing;
    internal int SoundCount { get; private set; }
    internal string Diagnostic { get; private set; } = "inactive";
    internal int ActiveNodeCount => !Active ? 0 :
        (Valid(_animation) && !_animation!.Finished ? 1 : 0) + (Valid(_trail) && !_trail!.Finished ? 1 : 0);
    internal static bool Supports(string model, int skillId = 24) => skillId is 25 or 27 or 41 or 2359 or 2329 or 2429 or 2438 or 2439 or 2440 or 2360 or 2328 ?
        model == ZhanmoSourceData.MaleModelPath : skillId is 24 or 2458 or 2452 &&
        model is ZhanmoSourceData.MaleModelPath or ZhanmoSourceData.FemaleModelPath;
    private static bool Valid(Node? n) => n is not null && GodotObject.IsInstanceValid(n) &&
        !n.IsQueuedForDeletion() && n.IsInsideTree();
    private bool BindingValid => Valid(_caster) && Valid(_target) &&
        _caster!.GetParent() == _casterParent && _target!.GetParent() == _targetParent;

    internal bool Begin(long owner, ActorView caster, ActorView target,
        Action<long> castPoint, Action<long> retired, int skillId = 24)
    {
        if (!IsInsideTree() || owner <= _highWater || !Valid(caster) || !Valid(target) ||
            caster.Dead || target.Dead || caster == target || !Supports(caster.ModelPath, skillId))
            return Reject("zhanmo_actor_or_owner_unavailable");
        Clear(false); _yulongActive = skillId == 2328; _wubuActive = skillId == 2360; _wubuChannelAttempted = false; _tayingActive = skillId == 2440; _tayingChannelAttempted = false; _yanguActive = skillId == 2438; _yanguChannelAttempted = false; _qilinActive = skillId == 2439; _qilinChannelAttempted = false; _owner = _highWater = owner; _daxumiActive = skillId == 41; _daxumiDamageAttempted = false;
        _caster = caster; _target = target; _casterParent = caster.GetParent(); _targetParent = target.GetParent();
        _castPoint = castPoint; _retired = retired;
        try
        {
            int body = caster.ModelPath.EndsWith("_1011.gltf", StringComparison.Ordinal) ? 1011 : 10212;
            var data = skillId == 2328 ? Yulong.YulongPresentationProfile.Load() : skillId == 2360 ? Wubu.WubuPresentationProfile.Load() : skillId == 2440 ? Taying.TayingPresentationProfile.Load() : skillId == 2438 ? Yangu.YanguPresentationProfile.Load() : skillId == 2439 ? Qilin.QilinPresentationProfile.Load() : skillId == 2429 ? Shiduren.ShidurenPresentationProfile.Load() : skillId == 2452 ? Shixue.ShixuePresentationProfile.Load(body) : skillId == 41 ? Daxumi.DaxumiPresentationProfile.Load() : skillId == 25 ? Fengmo.FengmoPresentationProfile.Load() : skillId == 2329 ? Shanbeng.ShanbengPresentationProfile.Load() : skillId == 2458 ? Yangyan.YangyanPresentationProfile.Load(body) : skillId == 2359 ? Tumo.TumoPresentationProfile.Load() : skillId == 27 ? Ranmu.RanmuPresentationProfile.Load() : ZhanmoSourceData.Load(body);
            _clock = new ZhanmoPresentationClock(data.CastOffsetMilliseconds / 1000d);
            // Preserve the complete 1.0666667s source key tail, then retire at the 1067ms table stage end.
            _cleanupAge = data.IsYulong || data.IsWubu || data.IsTaying || data.IsYangu || data.IsQilin ? double.PositiveInfinity : data.IsShiduren ? data.PlaybackDurationSeconds : data.Presentation is not null ? data.PlaybackDurationSeconds : data.IsDaxumi ? data.PlaybackDurationSeconds : data.IsFengmo ? data.PlaybackDurationSeconds : data.IsShanbeng ? Shanbeng.ShanbengPresentationProfile.DefaultNominalEndMilliseconds / 1000d : double.PositiveInfinity;
            if (!caster.TryReserveZhanmoAnimationOwner(out _animationLease)) throw new InvalidOperationException("source_actor_lease_unavailable");
            _animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; caster.AddChild(_animation);
            if (!_animation.Initialize(caster, data, _animationLease)) throw new InvalidOperationException("source_animation_binding");
            Active = true;
            _ownerExit = () => { if (Active && _owner == owner && ReferenceEquals(_caster, caster) && ReferenceEquals(_target, target)) Clear(true); };
            caster.TreeExiting += _ownerExit; target.TreeExiting += _ownerExit;
            // Each optional source layer fails independently; a missing trail or
            // decoder never discards the authoritative feedback scheduled below.
            string layers = skillId == 2328 ? "original_skill_gb_1004_m1_123of123" : skillId == 2360 ? "original_skill_sl_01_m1_123of123" : skillId == 2440 ? "original_skill_5d_2001_m1_123of123" : skillId == 2438 ? "original_skill_5d_2004_m1_123of123" : skillId == 2439 ? "original_skill_5d_2003_m1_123of123" : skillId == 2429 ? "original_skill_5d_01_m1_partial128of136" : skillId == 2452 ? "original_" + data.ClipName : skillId == 41 ? "original_skill_sl_3014_m1" : skillId == 25 ? "original_skill_sl_1011_m1" : skillId == 2329 ? "original_skill_gb_01_m1" : skillId == 2458 ? "original_" + data.ClipName : skillId == 2359 ? "original_skill_sl_1005_m1" : skillId == 27 ? "original_skill_sl_1009_m1" : "original_act_j2";
            // GS41/2329/2359/2458/2452 original Ready is empty: do not construct a trail or any substitute FX.
            if (skillId is 24 or 25 or 27) try
            {
                var socket = caster.ResolveZhanmoReadySocket() ?? throw new InvalidDataException("original_youshou_missing");
                _trail = new ZhanmoWeaponTrail(); AddChild(_trail);
                if (skillId == 25) _trail.Initialize(caster, Fengmo.FengmoPresentationProfile.ReadyDurationMilliseconds, Fengmo.FengmoPresentationProfile.ReadyScale);
                else _trail.Initialize(caster, skillId == 27 ? Ranmu.RanmuPresentationProfile.ReadyDurationMilliseconds : 1000);
                layers += ";original_ready_trail";
            }
            catch (Exception e) { StopTrail(); layers += ";ready_unavailable:" + e.GetType().Name; }
            // GS27 soundGo and spellSoundCatalog are actually empty. rmdf belongs
            // only to the original missile event, which this single-impact proxy lacks.
            if (skillId is 24 or 25 or 41 or 2359 or 2329 or 2452) try
            {
                string soundName = data.Presentation?.ChannelSoundKey ?? (skillId == 41 ? "dxmzA" : skillId == 25 ? Fengmo.FengmoPresentationProfile.ChannelSoundKey : skillId == 2329 ? "quan" : "zmdf");
                byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), "assets/audio/" + soundName + ".ogg", CancellationToken.None, data.Presentation?.ChannelSoundBytes ?? 32_768);
                if (data.Presentation is { } descriptor && bytes.Length != descriptor.ChannelSoundBytes) throw new InvalidDataException("descriptor_audio_length");
                var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException(soundName + "_decode");
                _sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(_sound);
                var sound = _sound;
                sound.Finished += () => { if (ReferenceEquals(_sound, sound)) _sound = null; if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree(); };
                sound.Play(); SoundCount++; layers += ";original_channel_" + soundName;
            }
            catch (Exception e) { StopSound(); layers += ";channel_sound_unavailable:" + e.GetType().Name; }
            Diagnostic = layers + (skillId == 2328 ? ";NEW_feedback_cast566ms;original_channel0ms;NEW_1x_full0.90000004s;original_channel_quan0ms_pending;original_damage_bwqC_catalog_strict_Saved_nonzero_Damage_Hurt;ready_go_missile_empty;original_sfx_ks_hit_separate_owner;NEW_single_impact_proxy;original_Sector_Lua_unresolved" : skillId == 2360 ? ";NEW_feedback_cast500ms;original_channel0ms;NEW_1x_full1s;original_channel_zmdf0ms_pending;ready_go_missile_empty;original_sfx_ks_hit_separate_owner;hit_sound_catalog_empty;NEW_single_impact_proxy;original_Sector_GSSub2364_Missile620_Lua_unresolved" : skillId == 2440 ? ";NEW_feedback_cast966ms;original_channel866ms;NEW_1x_full1s;original_channel_wgstA866ms_pending;root_ready_go_hit_missile_empty;NEW_single_impact_proxy;original_Sector_ReferenceScript213_unresolved" : skillId == 2438 ? ";NEW_feedback_channel866ms;original_table_cast1732ms;NEW_1x_full1.7333335s;original_channel_fgA866ms_pending;root_ready_go_hit_missile_empty;NEW_single_impact_proxy;original_Rect_ReferenceAura_unresolved" : skillId == 2439 ? ";NEW_default_table_cast1000ms;NEW_1x_full1.0666667s;original_channel_fgA800ms_pending;ready_go_hit_missile_empty;NEW_area_geometry" : skillId == 2429 ? ";NEW_default_table_cast600ms;NEW_1x_full1.5000001s;8_original_mesh_tracks_unbound;ready_go_hit_missile_audio_empty" : skillId == 2452 ? ";NEW_default_table_cast366ms;NEW_1x_stop1s;ready_go_hit_missile_empty;original_channel_lyza0ms" : skillId == 41 ? ";NEW_default_table_cast433ms;NEW_1x_stop1s;ready_hit_missile_empty;go_missing_exact_mesh_shape19_uv_unbound" : skillId == 25 ? ";default_table_cast600ms;ready900ms_scale0.6;go_alias_unbound;hit_mesh_unbound;missile_subskill_unimplemented" : skillId == 2329 ? ";default_table_cast500ms;cleanup1067ms;full_source_tail1066.6667ms;ready_go_hit_missile_empty" : skillId == 2458 ? ";default_table_cast633ms;ready_go_hit_missile_sound_empty" : skillId == 2359 ? ";default_table_timing;ready_go_hit_missile_empty" : skillId == 27 ? ";original_sound_fields_empty;default_table_timing;go_hit_empty;missile_audio_event_unbound" :
                ";default_table_timing;go_hit_addressable_unbound");
            AdvanceYulongChannel(0);
            AdvanceWubuChannel(0); // Original Channel starts with the action, not the first frame.
            return true;
        }
        catch (Exception e) { Clear(false); return Reject("zhanmo_source_failed:" + e.GetType().Name + ":" + e.Message); }
    }
    internal void Advance(long owner, double delta)
    {
        if (!Active || owner != _owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return;
        // A lethal feedback result is allowed to finish its original action/sound.
        // Target death before feedback still invalidates the pending presentation.
        if (!BindingValid || _caster!.Dead || _yulongActive && _target!.Dead && !_yulongOwnLethalFeedback || (_wubuActive || _yanguActive || _tayingActive) && !CastDue && _target!.Dead) { Clear(true); return; }
        // A separate controller can replace this actor's source-animation lease.
        // Its old visual clock must retire, not emit a delayed Cast for that owner.
        // A naturally completed1s sampler still allows a coarse frame to cross its validated default Cast offset.
        if (_animation is null || !GodotObject.IsInstanceValid(_animation) && !_animation.Completed ||
            _animation.Finished && !_animation.Completed) { Clear(true); return; }
        if (!_animation.Finished) _animation.Advance(delta);
        if (!_animation.Completed && _animation.Finished) { Clear(true); return; }
        _trail?.Advance(delta);
        AdvanceQilinChannel(Age + delta);
        AdvanceYanguChannel(Age + delta);
        AdvanceTayingChannel(Age + delta);
        AdvanceWubuChannel(Age + delta);
        AdvanceYulongChannel(Age + delta);
        if (_clock!.Advance(delta)) _castPoint?.Invoke(owner);
        if (Active && owner == _owner) CompleteQilinTail();
        if (Active && owner == _owner) CompleteYanguTail();
        if (Active && owner == _owner) CompleteTayingTail();
        if (Active && owner == _owner) CompleteWubuTail();
        if (Active && owner == _owner) CompleteYulongTail();
        if (Active && Age >= _cleanupAge) Clear(true);
    }
    internal void Retire(long owner) { if (Active && owner == _owner) Clear(true); }
    private void StopTrail()
    {
        if (_trail is not null && GodotObject.IsInstanceValid(_trail)) { _trail.Retire(); if (!_trail.IsQueuedForDeletion()) _trail.QueueFree(); }
        _trail = null;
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
        _animation?.Stop(); _animation = null; StopTrail(); StopSound(); StopDaxumiDamageSound(); ResetYulong(); _daxumiActive = false; _qilinActive = false; _qilinChannelAttempted = false; _yanguActive = false; _yanguChannelAttempted = false; _tayingActive = false; _tayingChannelAttempted = false; _wubuActive = false; _wubuChannelAttempted = false; _wubuSoundStartedAt = 0; _wubuSoundTimeoutMilliseconds = 0;
        _caster = null; _target = null; _casterParent = null; _targetParent = null; _animationLease = 0;
        Diagnostic = "zhanmo_owner_retired";
        if (notify) retired?.Invoke(owner);
    }
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() => Clear(true);
}
