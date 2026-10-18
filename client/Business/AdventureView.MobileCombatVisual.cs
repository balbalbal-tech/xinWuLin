using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Fuhu;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.SkillVisual.Weituo;
using Jianxia2.Client.SkillVisual.Daxumi;
using Jianxia2.Client.SkillVisual.Unarmed;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private UnarmedReceiptPresentation? _mobileCombatUnarmedVisual;
    private LuohanUnityVisuals? _mobileCombatVisual;
    private JiayeUnityVisuals? _mobileCombatJiayeVisual;
    private FuhuUnityVisuals? _mobileCombatFuhuVisual;
    private MobileWenshuVisuals? _mobileCombatWenshuVisual;
    private MobileWeituoVisuals? _mobileCombatWeituoVisual;
    private MobileDaxumiVisuals? _mobileCombatDaxumiVisual;
    private MobileBootstrapClient? _mobileCombatVisualOwner;
    private MobileBootstrapViewBinding? _mobileCombatVisualBinding;
    private object? _mobileCombatVisualHero;
    private SkillVisualFence _mobileCombatVisualFence;
    private long _mobileCombatVisualEpoch, _mobileCombatVisualLastSequence, _mobileCombatCastSequence;
    private uint _mobileCombatCastDisplayId, _mobileCombatCastSerial;
    private ulong _mobileCombatCastInstance;
    private New_OrdinaryObject? _mobileCombatCastTarget;
    private object? _mobileCombatCastTargetCreation;
    internal string MobileCombatVisualDiagnostic { get; private set; } = "inactive";

    internal void ClearMobileCombatVisual()
    {
        if (_mobileCombatUnarmedVisual is { } unarmed && GodotObject.IsInstanceValid(unarmed))
        { unarmed.Retire(_mobileCombatCastSequence); unarmed.GetParent()?.RemoveChild(unarmed); unarmed.QueueFree(); }
        _mobileCombatUnarmedVisual = null;
        if (_mobileCombatVisual is { } visual && GodotObject.IsInstanceValid(visual))
        { visual.Invalidate(); visual.GetParent()?.RemoveChild(visual); visual.QueueFree(); }
        if (_mobileCombatJiayeVisual is { } jiaye && GodotObject.IsInstanceValid(jiaye))
        { jiaye.Invalidate(); jiaye.GetParent()?.RemoveChild(jiaye); jiaye.QueueFree(); }
        if (_mobileCombatFuhuVisual is { } fuhu && GodotObject.IsInstanceValid(fuhu))
        { fuhu.Invalidate(); fuhu.GetParent()?.RemoveChild(fuhu); fuhu.QueueFree(); }
        if (_mobileCombatWenshuVisual is { } wenshu && GodotObject.IsInstanceValid(wenshu))
        { wenshu.Invalidate(); wenshu.GetParent()?.RemoveChild(wenshu); wenshu.QueueFree(); }
        if (_mobileCombatWeituoVisual is { } weituo && GodotObject.IsInstanceValid(weituo))
        { weituo.Invalidate(); weituo.GetParent()?.RemoveChild(weituo); weituo.QueueFree(); }
        _mobileCombatWeituoVisual = null;
        if (_mobileCombatDaxumiVisual is { } daxumi && GodotObject.IsInstanceValid(daxumi))
        { daxumi.Invalidate(); daxumi.GetParent()?.RemoveChild(daxumi); daxumi.QueueFree(); }
        _mobileCombatDaxumiVisual = null;
        _mobileCombatVisual = null; _mobileCombatJiayeVisual = null; _mobileCombatFuhuVisual = null; _mobileCombatWenshuVisual = null;
        _mobileCombatVisualOwner = null; _mobileCombatVisualBinding = null;
        _mobileCombatVisualHero = null; _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0; _mobileCombatCastSerial = 0; _mobileCombatCastInstance = 0;
        _mobileCombatCastTarget = null; _mobileCombatCastTargetCreation = null;
        MobileCombatVisualDiagnostic = "retired";
    }

    internal void ObserveMobileCombatEvent(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
    {
        ObserveMobileCombatNumber(owner, receipt); // Independent of original FX availability.
        if (!ReferenceEquals(_mobileCombatVisualOwner, owner)) _mobileCombatVisualLastSequence = 0;
        if (receipt.Sequence <= _mobileCombatVisualLastSequence) return;
        _mobileCombatVisualLastSequence = receipt.Sequence;
        if (receipt.Kind == MobileCombatPracticeEventKind.Stop) { ObserveMobileLuohanStop(owner, receipt); return; }
        bool timingFuhu = receipt.SkillId == 11046 && owner.CanUseCombatFuhuTiming;
        bool timingLuohan = receipt.SkillId == 11069 && owner.CanUseCombatLuohanTiming;
        bool timingJiaye = receipt.SkillId == 11070 && owner.CanUseCombatJiayeTiming;
        bool basic = receipt.SkillId == 11001 && owner.CanUseCombatBasicAttack;
        bool stagedTiming = timingFuhu || timingLuohan || timingJiaye || basic;
        if (receipt.Kind == MobileCombatPracticeEventKind.Cast && !stagedTiming ||
            receipt.Kind == MobileCombatPracticeEventKind.Chant && stagedTiming)
        {
            _mobileCombatUnarmedVisual?.Retire(_mobileCombatCastSequence);
            _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0; _mobileCombatCastSerial = 0; _mobileCombatCastInstance = 0;
            _mobileCombatCastTarget = null; _mobileCombatCastTargetCreation = null;
        }
        // Consume the actual event even if its exact source actor is still loading.
        if (!HeroReady || _player is null || _held is null || _mobileBinding is not { } binding ||
            !MobileCurrent(binding) || !owner.CanUseCombatPractice || owner.Presentation.Hero is not { } hero ||
            hero.Guid != receipt.CasterGuid || receipt.ScopeEpoch != binding.ScopeEpoch ||
            owner.OrdinaryScope is not { } scope || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(receipt.Target) ||
            !ReferenceEquals(receipt.Target.CreationIdentity, receipt.TargetCreation) ||
            ordinaryObjects.CurrentCombatActor(receipt.Target, receipt.TargetCreation) is not { } target)
        { MobileCombatVisualDiagnostic = "current_source_actor_unavailable"; return; }
        if (receipt.Kind == MobileCombatPracticeEventKind.Death)
        {
            //171 and the canonical object projection own death. CorpseHP1 never revives it.
            MobileCombatVisualDiagnostic = "actual171_death_snapshot_owned"; return;
        }
        if (receipt.SkillId is not (11001 or 11069 or 11070 or 11046 or 11072 or 11073 or 11075) || _player.Dead ||
            receipt.SkillId == 11001 && !owner.CanUseCombatBasicAttack || receipt.SkillId == 11070 && !owner.CanUseCombatSecond || receipt.SkillId == 11046 && !owner.CanUseCombatFuhu ||
            receipt.SkillId == 11073 && !owner.CanUseCombatWenshu || receipt.SkillId == 11072 && !owner.CanUseCombatWeituo || receipt.SkillId == 11075 && !owner.CanUseCombatDaxumi) return;
        try
        {
            if (!ReferenceEquals(_mobileCombatVisualOwner, owner) || _mobileCombatVisualBinding != binding ||
                !ReferenceEquals(_mobileCombatVisualHero, hero) || _mobileCombatVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatVisual) || _mobileCombatVisual.IsQueuedForDeletion() ||
                _mobileCombatJiayeVisual is null || !GodotObject.IsInstanceValid(_mobileCombatJiayeVisual) ||
                _mobileCombatJiayeVisual.IsQueuedForDeletion() || _mobileCombatFuhuVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatFuhuVisual) || _mobileCombatFuhuVisual.IsQueuedForDeletion() || _mobileCombatWenshuVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatWenshuVisual) || _mobileCombatWenshuVisual.IsQueuedForDeletion() || _mobileCombatWeituoVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatWeituoVisual) || _mobileCombatWeituoVisual.IsQueuedForDeletion() || _mobileCombatDaxumiVisual is null ||
                !GodotObject.IsInstanceValid(_mobileCombatDaxumiVisual) || _mobileCombatDaxumiVisual.IsQueuedForDeletion() ||
                _mobileCombatUnarmedVisual is null || !GodotObject.IsInstanceValid(_mobileCombatUnarmedVisual) || _mobileCombatUnarmedVisual.IsQueuedForDeletion())
            {
                ClearMobileCombatVisual();
                _mobileCombatVisualOwner = owner; _mobileCombatVisualBinding = binding; _mobileCombatVisualHero = hero;
                _mobileCombatVisual = new LuohanUnityVisuals
                { ApplyWorldOrderCompatibility = true, ImpactPlacement = LuohanImpactPlacement.Humanoid };
                _mobileCombatJiayeVisual = new JiayeUnityVisuals
                { ApplyWorldOrderCompatibility = true, ImpactPlacement = JiayeImpactPlacement.Humanoid };
                _mobileCombatFuhuVisual = new FuhuUnityVisuals();
                _mobileCombatWenshuVisual = new MobileWenshuVisuals();
                _mobileCombatWeituoVisual = new MobileWeituoVisuals();
                _mobileCombatDaxumiVisual = new MobileDaxumiVisuals();
                _mobileCombatUnarmedVisual = new UnarmedReceiptPresentation();
                _held.AddChild(_mobileCombatUnarmedVisual);
                _held.AddChild(_mobileCombatVisual); _held.AddChild(_mobileCombatJiayeVisual); _held.AddChild(_mobileCombatFuhuVisual); _held.AddChild(_mobileCombatWenshuVisual); _held.AddChild(_mobileCombatWeituoVisual); _held.AddChild(_mobileCombatDaxumiVisual);
                // Local renderer lease, not an invented server generation.
                _mobileCombatVisualFence = new(hero.Guid.Uid, checked(++_mobileCombatVisualEpoch), binding.ScopeEpoch);
                if (!_mobileCombatVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatVisual.Diagnostic);
                if (!_mobileCombatJiayeVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatJiayeVisual.Diagnostic);
                if (!_mobileCombatFuhuVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatFuhuVisual.Diagnostic);
                if (!_mobileCombatWenshuVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatWenshuVisual.Diagnostic);
                if (!_mobileCombatWeituoVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatWeituoVisual.Diagnostic);
                if (!_mobileCombatDaxumiVisual.Activate(_mobileCombatVisualFence)) throw new InvalidDataException(_mobileCombatDaxumiVisual.Diagnostic);
            }
            bool second = receipt.SkillId == 11070, fuhu = receipt.SkillId == 11046, wenshu = receipt.SkillId == 11073, weituo = receipt.SkillId == 11072, daxumi = receipt.SkillId == 11075;
            if (receipt.Kind == MobileCombatPracticeEventKind.Cast && !stagedTiming ||
                receipt.Kind == MobileCombatPracticeEventKind.Chant && stagedTiming)
            {
                if (receipt.CastDirection is not { } direction || !float.IsFinite(direction.X) ||
                    !float.IsFinite(direction.Z) || direction.X == 0 && direction.Z == 0)
                { MobileCombatVisualDiagnostic = "actual195_heading_unavailable"; return; }
                if ((wenshu || weituo || daxumi || stagedTiming) && (receipt.CastSerial == 0 || receipt.CastInstance == 0))
                { MobileCombatVisualDiagnostic = "actual195_root_identity_unavailable"; return; }
                _mobileCombatCastSequence = receipt.Sequence;
                _mobileCombatCastSerial = receipt.CastSerial; _mobileCombatCastInstance = receipt.CastInstance;
                _mobileCombatCastDisplayId = receipt.SkillId;
                _mobileCombatCastTarget = receipt.Target; _mobileCombatCastTargetCreation = receipt.TargetCreation;
                _player.SetSourceHeading(Mathf.RadToDeg(Mathf.Atan2(direction.X, direction.Z)));
                if (basic)
                {
                    var identity = new UnarmedVisualIdentity(scope, hero, receipt.TargetCreation, receipt.CastSerial, receipt.CastInstance);
                    if (!_mobileCombatUnarmedVisual.BindAccepted188(_mobileCombatCastSequence, identity, _player, target))
                    { MobileCombatVisualDiagnostic = "basic_actual188_actor_identity_unavailable"; return; }
                    _mobileCombatUnarmedVisual.Observe(_mobileCombatCastSequence, identity, receipt.Sequence, 193, 11001, 1);
                }
                else if (daxumi) _mobileCombatDaxumiVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
                else if (weituo) _mobileCombatWeituoVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
                else if (wenshu) _mobileCombatWenshuVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
                else if (timingFuhu) _mobileCombatFuhuVisual.PlayConfirmedTimingChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target, scope, receipt);
                else if (fuhu) _mobileCombatFuhuVisual.PlayConfirmedChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target, scope, receipt);
                else if (second) _mobileCombatJiayeVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
                else _mobileCombatVisual.PlayChant(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player);
            }
            else if (stagedTiming && receipt.Kind is MobileCombatPracticeEventKind.Channel or
                MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.ChantCancelled)
            {
                if (_mobileCombatCastSequence <= 0 || _mobileCombatCastDisplayId != receipt.SkillId ||
                    receipt.CastSerial != _mobileCombatCastSerial || receipt.CastInstance != _mobileCombatCastInstance ||
                    !ReferenceEquals(_mobileCombatCastTarget, receipt.Target) ||
                    !ReferenceEquals(_mobileCombatCastTargetCreation, receipt.TargetCreation))
                { MobileCombatVisualDiagnostic = "fuhu_timing_visual_owner_missing"; return; }
                if (receipt.Kind == MobileCombatPracticeEventKind.ChantCancelled)
                {
                    if (basic) _mobileCombatUnarmedVisual.Retire(_mobileCombatCastSequence);
                    else if (timingFuhu) _mobileCombatFuhuVisual.CancelConfirmedChant(_mobileCombatVisualFence, _mobileCombatCastSequence);
                    else if (timingJiaye) _mobileCombatJiayeVisual.CancelCast(_mobileCombatCastSequence);
                    else _mobileCombatVisual.CancelCast(_mobileCombatCastSequence);
                    _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0;
                    MobileCombatVisualDiagnostic = "authoritative_pending_cancelled_NEW_adapter";
                }
                else if (basic)
                {
                    _mobileCombatUnarmedVisual.Observe(_mobileCombatCastSequence,
                        new(scope, hero, receipt.TargetCreation, receipt.CastSerial, receipt.CastInstance), receipt.Sequence,
                        receipt.Kind == MobileCombatPracticeEventKind.Channel ? (ushort)194 : (ushort)195, 11001, 1,
                        receipt.Kind == MobileCombatPracticeEventKind.Channel ? 667 : 400);
                    MobileCombatVisualDiagnostic = _mobileCombatUnarmedVisual.Diagnostic;
                }
                else MobileCombatVisualDiagnostic = receipt.Kind == MobileCombatPracticeEventKind.Channel ?
                    "actual194_original_soundGo_empty" : "actual195_original_animIdGo_empty_no_restart";
                return; // Original11046/11069/11070 have neither Channel audio nor a second Cast animation.
            }
            else if (receipt.Kind == MobileCombatPracticeEventKind.Hurt && (receipt.Damage > 0 || basic) &&
                _mobileCombatCastSequence > 0 && _mobileCombatCastDisplayId == receipt.SkillId &&
                (wenshu || weituo || daxumi ? receipt.CastSerial != 0 && receipt.CastInstance != 0 && receipt.ImpactOrdinal > 0 &&
                    receipt.CastSerial == _mobileCombatCastSerial && receipt.CastInstance == _mobileCombatCastInstance :
                    ReferenceEquals(_mobileCombatCastTarget, receipt.Target) &&
                    ReferenceEquals(_mobileCombatCastTargetCreation, receipt.TargetCreation)))
            {
                // Actual176 selects the resource family captured by actual195.
                //38/39/41 region defenders are supplied only after the facade matches an
                // actual authorization+176. UI selection never grants an extra target.
                // A newly clicked HUD slot cannot redirect a pending impact.
                if (basic)
                    _mobileCombatUnarmedVisual.Observe(_mobileCombatCastSequence,
                        new(scope, hero, receipt.TargetCreation, receipt.CastSerial, receipt.CastInstance), receipt.Sequence,
                        176, 11001, 1, damage: checked((int)receipt.Damage));
                else if (daxumi) _mobileCombatDaxumiVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (weituo) _mobileCombatWeituoVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (wenshu) _mobileCombatWenshuVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (fuhu) _mobileCombatFuhuVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else if (second) _mobileCombatJiayeVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                else _mobileCombatVisual.PlayImpact(_mobileCombatVisualFence, _mobileCombatCastSequence, receipt.Sequence, _player, target);
                if (receipt.Damage > 0 && !target.Dead && !receipt.Target.Snapshot().Body.Unit.IsDead)
                    target.Action("hurt", target.TrainingClipLength("hurt"));
            }
            MobileCombatVisualDiagnostic = basic ? _mobileCombatUnarmedVisual.Diagnostic : daxumi ? _mobileCombatDaxumiVisual.Diagnostic : weituo ? _mobileCombatWeituoVisual.Diagnostic : wenshu ? _mobileCombatWenshuVisual.Diagnostic : fuhu ? _mobileCombatFuhuVisual.Diagnostic : second ? _mobileCombatJiayeVisual.Diagnostic : _mobileCombatVisual.Diagnostic;
        }
        catch (Exception error)
        {
            ClearMobileCombatVisual();
            MobileCombatVisualDiagnostic = "original_combat_visual_failed:" + error.GetType().Name + ":" + error.Message;
            GD.PushWarning(MobileCombatVisualDiagnostic);
        }
    }
}
