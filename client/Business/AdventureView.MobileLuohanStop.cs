using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private void ObserveMobileLuohanStop(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
    {
        // Original SpellStop's Hero branch retires the matching foreground
        // action; PositionReal/DirectionReal/SmoothMove.Abort belong to non-Hero.
        bool enabled = receipt.SkillId switch
        { 11069 => owner.CanUseCombatLuohanStop, 11070 => owner.CanUseCombatJiayeStop, 11046 => owner.CanUseCombatFuhuStop, _ => false };
        if (!enabled || !HeroReady || _player is null || _player.Dead ||
            _mobileBinding is not { } binding || !MobileCurrent(binding) || receipt.ScopeEpoch != binding.ScopeEpoch ||
            !ReferenceEquals(_mobileCombatVisualOwner, owner) || _mobileCombatVisualBinding != binding ||
            owner.Presentation.Hero is not { } hero || hero.Guid != receipt.CasterGuid ||
            !ReferenceEquals(receipt.CasterCreation, hero) || !ReferenceEquals(_mobileCombatVisualHero, hero) ||
            _mobileCombatCastSequence <= 0 || _mobileCombatCastDisplayId != receipt.SkillId ||
            receipt.CastSerial == 0 || receipt.CastInstance == 0 || receipt.CastSerial != _mobileCombatCastSerial ||
            receipt.CastInstance != _mobileCombatCastInstance || !ReferenceEquals(_mobileCombatCastTarget, receipt.Target) ||
            !ReferenceEquals(_mobileCombatCastTargetCreation, receipt.TargetCreation))
        { MobileCombatVisualDiagnostic = "actual197_owner_or_root_retired"; return; }
        // No target lookup: its accepted creation may already have retired.
        // Keep every confirmed impact/audio tail; only the owned chant is stopped.
        switch (receipt.SkillId)
        {
            case 11069 when _mobileCombatVisual is { } luohan && GodotObject.IsInstanceValid(luohan) && !luohan.IsQueuedForDeletion():
                luohan.RetireChant(_mobileCombatCastSequence); break;
            case 11070 when _mobileCombatJiayeVisual is { } jiaye && GodotObject.IsInstanceValid(jiaye) && !jiaye.IsQueuedForDeletion():
                jiaye.RetireChant(_mobileCombatCastSequence); break;
            case 11046 when _mobileCombatFuhuVisual is { } fuhu && GodotObject.IsInstanceValid(fuhu) && !fuhu.IsQueuedForDeletion():
                fuhu.RetireChant(_mobileCombatVisualFence, _mobileCombatCastSequence); break;
            default: MobileCombatVisualDiagnostic = "actual197_visual_retired"; return;
        }
        _mobileCombatCastSequence = 0; _mobileCombatCastDisplayId = 0; _mobileCombatCastSerial = 0; _mobileCombatCastInstance = 0;
        _mobileCombatCastTarget = null; _mobileCombatCastTargetCreation = null;
        MobileCombatVisualDiagnostic = receipt.IsCanceled ? "actual197_cancelled_chant_retired" : "actual197_completed_chant_retired";
    }
}
