using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.SkillVisual.Ranmu;
using Jianxia2.Client.SkillVisual.Fengmo;
using Jianxia2.Client.SkillVisual.Wuchang;
using Jianxia2.Client.SkillVisual.Damo;
using Jianxia2.Client.SkillVisual.Daxumi;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Client.SkillVisual.BladeBasic;
using Jianxia2.Client.SkillVisual.StaffBasic;
using Jianxia2.Client.SkillVisual.Wuying;
using Jianxia2.Client.SkillVisual.Indra;
using Jianxia2.Client.SkillVisual.Yangyan;
using Jianxia2.Client.SkillVisual.RootWeapons;
using Jianxia2.Client.SkillVisual.Meihua;
using Jianxia2.Client.SkillVisual.Qiongtu;
using Jianxia2.Client.SkillVisual.Gunsao;
using Jianxia2.Client.SkillVisual.Bawang;
using Jianxia2.Client.SkillVisual.Liuhe;
using Jianxia2.Client.SkillVisual.Mingjing;
using Jianxia2.Client.SkillVisual.Jingang;
using Jianxia2.Client.SkillVisual.Lieyang;

namespace Jianxia2.Client.SkillVisual.Tumo;

/// <summary>One admitted blade-action definition drives original animation/audio; no local CastPoint or legacy hit.</summary>
internal partial class TumoDemoReceiptPresentation : Node
{
    internal const string OriginalSoundPath = "assets/audio/zmdf.ogg";
    internal const string OriginalFengmoSoundPath = "assets/audio/fmgf.ogg";
    private readonly TumoDemoReceiptSequence _sequence = new();
    private ActorView? _caster;
    private Node? _casterParent;
    private uint _casterId;
    private ZhanmoSourceAnimation? _animation;
    private ZhanmoWeaponTrail? _ready;
    private readonly Dictionary<string, ZhanmoSourceData> _sources = new();
    private readonly List<AudioStreamPlayer> _sounds = new();
    private Action? _ownerExit;
    private long _lease;
    private TumoDemoVisualIdentity? _damageIdentity;
    private long _damageOwner, _castReceipt, _lastDamageReceipt;
    private int _damageOrdinal;
    private readonly List<AudioStreamPlayer> _damageSounds = new(3);
    private ActorView? _damageTarget;
    private Func<bool>? _damageTargetCurrent;
    private Action? _damageTargetExit;
    internal int DamageSoundCount { get; private set; }
    internal bool Active => _sequence.Active;
    internal bool AutomaticAdvance { get; set; } = true;
    internal int ActionCount { get; private set; }
    internal int ChannelSoundCount { get; private set; }
    internal int PlayingSoundCount => _sounds.Count;
    internal int ReadyStartCount { get; private set; }
    internal string ReadyDiagnostic { get; private set; } = "no_ready_for_this_definition";
    internal string Diagnostic { get; private set; } = "waiting_for_admitted_root";
    private static bool Valid(Node? n) => n is not null && GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion() && n.IsInsideTree();
    private bool CurrentCaster => Valid(_caster) && !_caster!.Dead &&
        ReferenceEquals(_caster.GetParent(), _casterParent) && _caster.EntityId == _casterId &&
        _caster.ModelPath == ZhanmoSourceData.MaleModelPath;

    // Networking has already validated actual188, current scope and both creations.
    internal bool BindAccepted188(long owner, TumoDemoVisualIdentity identity, ActorView caster)
        => BindConfirmedRoot(owner, identity, caster, "admitted188_waiting_for_actual193");
    // Public observer authorization is distinct from an owner188 acceptance.
    internal bool BindObservedRoot(long owner, TumoDemoVisualIdentity identity, ActorView caster)
        => BindConfirmedRoot(owner, identity, caster, "admitted_public_root_waiting_for_actual193");
    private bool BindConfirmedRoot(long owner, TumoDemoVisualIdentity identity, ActorView caster, string diagnostic)
    {
        if (!Valid(this) || !Valid(caster) || caster.Dead || caster.ModelPath != ZhanmoSourceData.MaleModelPath ||
            !_sequence.BindAccepted188(owner, identity)) return false;
        if (_caster is not null && !ReferenceEquals(_caster, caster)) { ClearSounds(); ClearLuohan(); ClearJiaye(); ClearWeituo(); ClearWenshu(); ClearBladeBasicImpacts(); ClearDamoGo(); ClearIndraReady(); ClearMeihua(); ClearBawang(); }
        ClearDamageSound();
        _damageIdentity = identity; _damageOwner = owner; _castReceipt = 0; _lastDamageReceipt = 0; _damageOrdinal = 0;
        UnbindCaster(); StopAnimation();
        _caster = caster; _casterParent = caster.GetParent(); _casterId = caster.EntityId;
        _ownerExit = Clear; caster.TreeExiting += _ownerExit;
        Diagnostic = diagnostic; return true;
    }
    internal bool Observe(long owner, TumoDemoVisualIdentity current, long receipt, ushort opcode,
        int animationTime = 0, bool isCanceled = false, Jianxia2.MobileWorldProtocol.Vector3f? targetPosition = null)
    {
        if (!CurrentCaster) { Clear(); return false; }
        if (current.Definition is not { } definition) return false;
        var action = _sequence.Observe(owner, current, receipt, opcode, definition.DisplaySkillId, definition.Level, animationTime, isCanceled);
        if (action == TumoDemoVisualAction.None) return false;
        if (action == TumoDemoVisualAction.Chant && MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition)) _castReceipt = receipt;
        try
        {
            switch (action)
            {
                case TumoDemoVisualAction.Chant:
                    if (definition.DisplaySkillId == 11046)
                    { StartFuhuChant(); ActionCount++; break; }
                    if (definition.DisplaySkillId == 11069)
                    {
                        StartLuohanChant(owner, receipt); ActionCount++; break;
                    }
                    if (definition.DisplaySkillId == 11070)
                    {
                        StartJiayeChant(owner, receipt); ActionCount++; break;
                    }
                    if (definition.DisplaySkillId == 11073)
                    { StartWenshuChant(); ActionCount++; break; }
                    if (definition.DisplaySkillId == 11072)
                    {
                        StartWeituoChant(owner); ActionCount++; break;
                    }
                    if (!_sources.TryGetValue(definition.DefinitionId, out var source))
                    {
                        source = definition.DisplaySkillId switch
                        { 11001 => ZhanmoSourceData.FromUnarmed(UnarmedSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), UnarmedSourceData.Root + "unarmed-m1.json", default, 1_500_000))),
                            11076 => MobilePlayerRootBatch2Contract.IsWuyingThree(definition.DefinitionId)?WuyingThreePresentationProfile.Load():WuyingPresentationProfile.Load(), 11058 => IndraPresentationProfile.Load(),
                            11926 => YangyanPresentationProfile.Load(),
                            11931 => LieyangPresentationProfile.Load(),
                            11063 => MeihuaPresentationProfile.Load(),
                            11793 => BawangPresentationProfile.Load(definition),
                            11798 => LiuhePresentationProfile.Load(definition),
                            11802 => QiongtuPresentationProfile.Load(definition),
                            11803 => GunsaoPresentationProfile.Load(definition),
                            11049 => MingjingPresentationProfile.Load(definition),
                            11065 => JingangPresentationProfile.Load(),
                            11806 or 11026 => RootWeaponPresentationProfile.Load(definition),
                            11017 => BladeBasicPresentationProfile.Load(), 11277 => StaffBasicPresentationProfile.Load(),
                            1038 => TumoPresentationProfile.Load(), 11027 => WubuPresentationProfile.Load(), 11036 => ZhanmoSourceData.Load(1011),
                            11037 => RanmuPresentationProfile.Load(), 11040 => FengmoPresentationProfile.Load(), 11041 => WuchangPresentationProfile.Load(), 11038 => DamoPresentationProfile.Load(), 11075 => DaxumiPresentationProfile.Load(),
                            _ => throw new InvalidDataException("blade_demo_source_definition") };
                        _sources.Add(definition.DefinitionId, source);
                    }
                    if (definition.DisplaySkillId == 11058) StartIndraReady(owner);
                    if (!_caster!.TryReserveZhanmoAnimationOwner(out _lease)) throw new InvalidOperationException("tumo_actor_lease_unavailable");
                    _animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; _caster.AddChild(_animation);
                    if (!_animation.Initialize(_caster, source, _lease)) throw new InvalidOperationException("tumo_original_track_binding");
                    ActionCount++;
                    if (definition.DisplaySkillId == 11036) StartOriginalReady(1000);
                    else if (definition.DisplaySkillId == 11037) StartOriginalReady(RanmuPresentationProfile.ReadyDurationMilliseconds);
                    else if (definition.DisplaySkillId == 11040) StartOriginalReady(FengmoPresentationProfile.ReadyDurationMilliseconds, FengmoPresentationProfile.ReadyScale);
                    else if (definition.DisplaySkillId == 11041) StartOriginalReady(WuchangPresentationProfile.ReadyDurationMilliseconds, WuchangPresentationProfile.ReadyScale);
                    else if (definition.DisplaySkillId == 11038) StartOriginalReady(DamoPresentationProfile.ReadyDurationMilliseconds, DamoPresentationProfile.ReadyScale);
                    break;
                case TumoDemoVisualAction.ChannelSound:
                    if(definition.DisplaySkillId==11049){PlayMingjingChannel(owner);ChannelSoundCount++;break;}
                    // Ranmu has an empty original Channel sound. Its missile-only rmdf is not this receipt.
                    if (definition.DisplaySkillId is not (11037 or 11069 or 11070 or 11072 or 11073 or 11046 or 11277 or 11926 or 11063 or 11802 or 11803 or 11065 or 11793))
                    {
                        PlaySound(definition.DisplaySkillId == 11798 ? LiuhePresentationProfile.RequireSound(true) : definition.DisplaySkillId == 11931 ? LieyangPresentationProfile.ChannelSoundPath : definition.DisplaySkillId is 11806 or 11026 ? RootWeaponPresentationProfile.ChannelSound(definition.DisplaySkillId) : definition.DisplaySkillId == 11076 ? WuyingPresentationProfile.ChannelSoundPath : definition.DisplaySkillId == 11058 ? IndraPresentationProfile.ChannelSoundPath : definition.DisplaySkillId == 11001 ? UnarmedSourceData.ChannelSoundPath : definition.DisplaySkillId == 11017 ? BladeBasicPresentationProfile.ChannelSoundPath : definition.DisplaySkillId == 11075 ? "assets/audio/dxmzA.ogg" : definition.DisplaySkillId == 11038 ? DamoPresentationProfile.ChannelSoundPath : definition.DisplaySkillId == 11041 ? WuchangPresentationProfile.ChannelSoundPath : definition.DisplaySkillId == 11040 ? OriginalFengmoSoundPath : OriginalSoundPath);
                        ChannelSoundCount++;
                    }
                    break;
                case TumoDemoVisualAction.CastWithoutReplay:
                    _castReceipt = receipt;
                    if (definition.DisplaySkillId == 11038) StartDamoGo(owner, targetPosition);
                    if (definition.DisplaySkillId == 11076) ReportWuyingGoGap();
                    break; // Original animIdGo is empty. No animation replay, local CastPoint, unverified Go address or legacy hit.
                case TumoDemoVisualAction.Stop:
                    StopAnimation(); if(isCanceled){CancelMingjingChannel(owner);CancelWeituoCast(owner); CancelWenshuCast(owner); CancelBladeBasicImpact(owner); CancelDamoGo(owner); CancelIndraReady(owner); CancelMeihuaCast(owner); CancelBawangCast(owner); if(definition.DisplaySkillId is 11001 or 11017 or 11277 or 11075 or 11046 or 11076 or 11058 or 11026 or 11802 or 11803 or 11798)ClearDamageSound();} break; // Normal Hero197 preserves confirmed Hit/audio tails; matching cancellation revokes its owned tail.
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
    // Called only after the Networking actual176 witness and current actor gate.
    // This is independent of Ready/animation resource success and never issues damage.
    internal bool ObserveConfirmedDamage(long owner, TumoDemoVisualIdentity current, long receipt,
        int attackResult, long damage, ActorView target, Func<bool> targetCurrent, int impactOrdinal = 1)
    {
        if (!CurrentCaster || !_sequence.Active || _castReceipt == 0 || receipt <= _castReceipt || receipt <= _lastDamageReceipt ||
            owner != _damageOwner || _damageIdentity is not { RootCombat: true } held || current is null || !current.RootCombat ||
            held.Definition?.DisplaySkillId is not (11001 or 11017 or 11277 or 11041 or 11038 or 11069 or 11070 or 11072 or 11073 or 11075 or 11046 or 11076 or 11058 or 11926 or 11931 or 11806 or 11026 or 11063 or 11802 or 11803 or 11065 or 11793 or 11049 or 11798) || !Equals(held.Definition, current.Definition) ||
            impactOrdinal != _damageOrdinal + 1 || !MobileBladeRootCombatContract.MatchesImpactOrdinal(held.Definition, impactOrdinal) ||
            !ReferenceEquals(held.Scope, current.Scope) || !ReferenceEquals(held.CasterCreation, current.CasterCreation) ||
            !ReferenceEquals(held.TargetCreation, current.TargetCreation) || held.Serial != current.Serial || held.Instance != current.Instance ||
            !Valid(target) || !targetCurrent() || attackResult is not (1 or 2) || damage < 0 || attackResult == 1 && damage != 0)
            return false;
        _damageOrdinal = impactOrdinal; _lastDamageReceipt = receipt; // Zero/miss consumes its exact ordinal too.
        if(held.Definition!.DisplaySkillId==11072)BindWeituoTarget(owner,target,targetCurrent);
        if (attackResult != 2 || damage == 0) return false;
        bool bladeImpact = held.Definition!.DisplaySkillId == 11017 && PlayBladeBasicImpact(owner, target, targetCurrent);
        try
        {
            if (held.Definition!.DisplaySkillId == 11793)
                return PlayBawangImpact(owner,target,targetCurrent);
            if (held.Definition!.DisplaySkillId == 11063)
                return PlayMeihuaImpact(owner,target,targetCurrent);
            if (held.Definition!.DisplaySkillId == 11069)
                return PlayLuohanImpact(owner, receipt, target, targetCurrent);
            if (held.Definition!.DisplaySkillId == 11070)
                return PlayJiayeImpact(owner, receipt, target, targetCurrent);
            if (held.Definition!.DisplaySkillId == 11072)
                return PlayWeituoImpact(owner, target, targetCurrent);
            if (held.Definition!.DisplaySkillId == 11073)
                return PlayWenshuImpact(owner, target, targetCurrent);
            if (_damageTarget is null || !ReferenceEquals(_damageTarget, target))
            {
                ClearDamageSound(); _damageTarget = target;
                _damageTargetExit = ClearDamageSound; target.TreeExiting += _damageTargetExit;
            }
            _damageTargetCurrent = targetCurrent;
            if (MobilePlayerRootBatch2Contract.IsWuyingThree(held.Definition.DefinitionId))
                PlayWuyingThreeImpactCue(target, impactOrdinal);
            if(held.Definition!.DisplaySkillId is 11926 or 11931 or 11806 or 11065 or 11049)return true; // Source Hit/sound is empty, never borrow another skill sound.
            // Original HealthComponent invokes the damage sound for each nonzero176.
            // Keep all confirmed ordinal tails; no impact cuts the previous one.
            if (held.Definition!.DisplaySkillId == 11046) OriginalParticleDiagnosticOnce.Process.TryReport(11046, message => GD.PushWarning(message));
            _damageSounds.Add(PlaySound(held.Definition!.DisplaySkillId == 11798 ? LiuhePresentationProfile.RequireSound(false) : held.Definition!.DisplaySkillId == 11803 ? GunsaoPresentationProfile.DamageSoundPath : held.Definition!.DisplaySkillId == 11802 ? QiongtuPresentationProfile.DamageSoundPath : held.Definition!.DisplaySkillId == 11026 ? RootWeaponPresentationProfile.SpearDamageSoundPath : held.Definition!.DisplaySkillId == 11076 ? WuyingPresentationProfile.DamageSoundPath : held.Definition!.DisplaySkillId == 11058 ? IndraPresentationProfile.DamageSoundPath : held.Definition!.DisplaySkillId is 11001 or 11017 or 11277 ? UnarmedSourceData.HurtSoundPath : held.Definition!.DisplaySkillId == 11046 ? "SkillVisual/Fuhu/Source/bwqC.ogg" : held.Definition!.DisplaySkillId == 11075 ? "assets/audio/lhq.ogg" : held.Definition!.DisplaySkillId == 11038 ? DamoPresentationProfile.DamageSoundPath : WuchangPresentationProfile.DamageSoundPath)); DamageSoundCount++;
            return true;
        }
        catch (Exception error)
        {
            ClearDamageSound();
            if (MobilePlayerRootBatch2Contract.IsWuyingThree(held.Definition!.DefinitionId))
                PlayWuyingThreeImpactCue(target, impactOrdinal); // Optional audio failure never suppresses NEW confirmed-hit feedback.
            GD.PushWarning("blade_actual176_sound_unavailable_once:" + error.GetType().Name);
            return bladeImpact; // A missing OGG never blocks the original Hit, numbers, hurt, or Death.
        }
    }
    private void ClearDamageSound()
    {
        ClearWuyingThreeImpactCues();
        if (_damageTargetExit is { } exit && _damageTarget is not null && GodotObject.IsInstanceValid(_damageTarget))
            _damageTarget.TreeExiting -= exit;
        _damageTargetExit = null; _damageTarget = null; _damageTargetCurrent = null;
        foreach (var sound in _damageSounds)
            if (GodotObject.IsInstanceValid(sound))
            { sound.Stop(); _sounds.Remove(sound); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
        _damageSounds.Clear();
    }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    internal void Advance(double delta)
    {
        _sounds.RemoveAll(n => !GodotObject.IsInstanceValid(n) || n.IsQueuedForDeletion());
        _wuyingImpactCues.RemoveAll(n => !GodotObject.IsInstanceValid(n) || n.IsQueuedForDeletion());
        if (_damageTargetCurrent is { } current && (!Valid(_damageTarget) || !current())) ClearDamageSound();
        if (_caster is null) return;
        if (!CurrentCaster) { Clear(); return; }
        if (!double.IsFinite(delta) || delta < 0 || delta > 60) return;
        AdvanceLuohan(delta); AdvanceJiaye(delta); AdvanceWeituo(delta); AdvanceWenshu(delta); AdvanceFuhu(delta); AdvanceBladeBasicImpacts(delta); AdvanceDamoGo(delta); AdvanceIndraReady(delta); AdvanceMeihua(delta); AdvanceBawang(delta);
        if (_animation is { Finished: false } sampler)
        {
            if (!Valid(sampler) || !_caster!.OwnsZhanmoAnimation(sampler, _lease)) { StopAnimation(); return; }
            // Original full-key sampling only. The keyed endpoint never emits195/197.
            sampler.Advance(delta);
        }
        // Sample the real hand after the action tracks. Natural Ready age does not authorize a hit.
        if (_animation is { Finished: true, Completed: false }) StopReady();
        else if (_ready is { Finished: false } trail)
        {
            try { trail.Advance(delta); }
            catch (Exception error) { ReadyDiagnostic = "zhanmo_ready_unavailable:" + error.Message; StopReady(); GD.PushWarning(ReadyDiagnostic); }
        }
    }
    private void StartOriginalReady(int durationMilliseconds, float scale = .8f)
    {
        StopReady();
        try
        {
            _ready = new ZhanmoWeaponTrail(); AddChild(_ready);
            _ready.Initialize(_caster!, durationMilliseconds, scale);
            ReadyStartCount++; ReadyDiagnostic = _ready.Diagnostic;
        }
        catch (Exception error)
        {
            // An optional Ready resource failure must not cancel the admitted source action.
            ReadyDiagnostic = "zhanmo_ready_unavailable:" + error.GetType().Name + ":" + error.Message;
            StopReady(); GD.PushWarning(ReadyDiagnostic);
        }
    }
    private void StopReady()
    {
        var trail = _ready; _ready = null;
        if (trail is null || !GodotObject.IsInstanceValid(trail)) return;
        trail.Retire(); if (!trail.IsQueuedForDeletion()) trail.QueueFree();
    }
    private AudioStreamPlayer PlaySound(string path)
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, 1_048_576);
        if (bytes.Length < 4 || bytes[0] != 'O' || bytes[1] != 'g' || bytes[2] != 'g' || bytes[3] != 'S')
            throw new InvalidDataException("tumo_original_ogg");
        using var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("tumo_ogg_decode");
        if (!double.IsFinite(stream.GetLength()) || stream.GetLength() is <= 0 or > 30) throw new InvalidDataException("tumo_audio_duration");
        if (_sounds.Count >= 32) throw new InvalidOperationException("tumo_audio_budget");
        var sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound); _sounds.Add(sound);
        sound.Finished += () => { _sounds.Remove(sound); if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree(); };
        sound.Play(); // NEW Master mix; original source bytes, no claim of original mixer parity.
        return sound;
    }
    internal void Retire() => Clear();
    private void StopAnimation()
    {
        RetireLuohanChant(); RetireJiayeChant(); RetireWeituoChant(); RetireWenshuChant(); RetireFuhuChant(); StopReady();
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
        ClearMingjingChannel();
        foreach (var sound in _sounds.ToArray()) if (GodotObject.IsInstanceValid(sound))
        { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
        _sounds.Clear();
    }
    private void Clear()
    {
        _sequence.Retire(_sequence.Owner); _damageIdentity = null; _castReceipt = 0;
        ClearDamageSound(); UnbindCaster(); StopAnimation(); ClearSounds(); ClearLuohan(); ClearJiaye(); ClearWeituo(); ClearWenshu(); ClearBladeBasicImpacts(); ClearDamoGo(); ClearIndraReady(); ClearMeihua(); ClearBawang();
        _caster = null; _casterParent = null;
    }
    public override void _ExitTree() => Clear();
}
