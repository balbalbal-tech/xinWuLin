using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileHeroLifeGateOwner;
    private object? _mobileHeroLifeGateCreation, _mobileHeroLifeGateDeath;
    private bool _mobileHeroLifeWasBlocked;
    private bool MobileHeroActionsBlocked => _mobile is { HeroLifeEnabled: true } owner && !owner.CanMutateLivingHero;

    private void ResetMobileHeroLife()
    {
        _mobileHeroLifeGateOwner = null; _mobileHeroLifeGateCreation = _mobileHeroLifeGateDeath = null;
        _mobileHeroLifeWasBlocked = false; _ui?.CloseMobileHeroLife(); _adventure?.ClearMobileHeroLife();
    }

    private void ProcessMobileHeroLifeGate(MobileBootstrapClient owner)
    {
        if (!owner.HeroLifeEnabled || !ReferenceEquals(owner, _mobile))
        { ResetMobileHeroLife(); return; }
        var life = owner.HeroLife;
        if (!ReferenceEquals(owner, _mobileHeroLifeGateOwner) || !ReferenceEquals(life.HeroCreation, _mobileHeroLifeGateCreation))
        {
            ResetMobileHeroLife(); _mobileHeroLifeGateOwner = owner; _mobileHeroLifeGateCreation = life.HeroCreation;
        }
        if (!MobileHeroActionsBlocked)
        { _mobileHeroLifeWasBlocked = false; _ui.CloseMobileHeroLife(); return; }
        // Retire local intent without emitting a movement stop. Networking owns
        // the death stop/write fence; a revive never resumes these old gestures.
        CancelMobileNpcInput(); CancelMobileNpcApproach(); CancelMobileCombatGesture();
        if (!_mobileHeroLifeWasBlocked || !ReferenceEquals(_mobileHeroLifeGateDeath, life.DeathIdentity))
        {
            _mobileHeroLifeWasBlocked = true; _mobileHeroLifeGateDeath = life.DeathIdentity;
            ResetMobileCombat(); ClearMobileRemotePlayerSelection();
            RetireMobileBladeUiIntentForDeath();
            _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure.ClearMobileNpcVisualSelection();
            CloseMobileStarter261(); ResetMobileNpcDialogueView();
            _ui.ResetMobileEquipment(); _ui.CloseMobileLifeSkillJournal();
        }
        DiscardMobileDeadCombatReceipts(owner);
    }

    private void RetireMobileBladeUiIntentForDeath()
    {
        // Keep cached owner/scope so this frame cannot request state again.
        // Observer tails have independent identities; Networking retires only
        // the accepted local root and preserves confirmed Gas/CD/catalog.
        CancelMobileTumoGesture(); _mobileTumoSelected = null; _mobileBladeSelectedDisplayId = 0;
        _ui.ResetMobileTumoDemo(); _adventure.ClearMobileTumoDemoTarget();
    }

    private void DiscardMobileDeadCombatReceipts(MobileBootstrapClient owner, bool presentCompletion = false)
    {
        // The early death gate retires input/casts before scene reconciliation.
        // Only the later world pass may consume a lethal actual176 presentation.
        if (presentCompletion)
        {
            PrepareMobileRetaliationReceipts(owner, unavailable: false);
            foreach (var receipt in owner.CombatRetaliationEvents)
            {
                if (receipt.Sequence <= _mobileRetaliationEventCursor) continue;
                _mobileRetaliationEventCursor = receipt.Sequence; // consume even if current actor is unavailable
                if (receipt.FinalHp == 0 && owner.CanUseCombatRetaliation && MobileCombatOwnerCurrent(owner))
                    _adventure.ObserveMobileCombatRetaliation(owner, receipt);
            }
        }
        if (!ReferenceEquals(_mobileCombatReceiptOwner, owner))
        { _mobileCombatReceiptOwner = owner; _mobileCombatEventCursor = 0; }
        foreach (var receipt in owner.CombatPracticeEvents)
            _mobileCombatEventCursor = Math.Max(_mobileCombatEventCursor, receipt.Sequence);
    }

    private void ShowMobileHeroLife(MobileBootstrapClient owner)
    {
        if (!owner.HeroLifeEnabled || !ReferenceEquals(owner, _mobile) || _leaving || _logoutPending || _mobileExiting ||
            owner.Phase != MobileBootstrapPhase.InMap || _ui.Page != "adventure")
        { _ui.CloseMobileHeroLife(); return; }
        var life = owner.HeroLife;
        if (life.HeroCreation is null || !ReferenceEquals(life.HeroCreation, owner.Presentation.Hero) ||
            life.DeathIdentity is null || life.State is not (MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth))
        { _ui.CloseMobileHeroLife(); return; }
        object hero = life.HeroCreation, death = life.DeathIdentity;
        _ui.ObserveMobileHeroLife(owner, life, owner.CanRequestDefaultRevive, () =>
        {
            var current = owner.HeroLife;
            if (!ReferenceEquals(owner, _mobile) || _leaving || _logoutPending || _mobileExiting ||
                !ReferenceEquals(current.HeroCreation, hero) || !ReferenceEquals(current.DeathIdentity, death) ||
                !owner.CanRequestDefaultRevive) return false;
            bool queued = owner.TryRequestDefaultRevive();
            _ui.SetMobileBootstrapNotice(queued ? "原地复活请求已提交，等待服务器复活及生命消息。" : "复活请求未发出，请核对当前角色与服务器状态。");
            return queued;
        }, owner.BladeEnemyReviveHp, () =>
        {
            if (!CanLeaveMobileHeroLife(owner, hero, death)) return false;
            MobileLeaveCharacter();
            return _leaving && _mobileLeaveIntent is not null;
        }, CanLeaveMobileHeroLife(owner, hero, death));
    }

    private bool CanLeaveMobileHeroLife(MobileBootstrapClient owner, object hero, object death)
    {
        var current = owner.HeroLife;
        return _authenticated && !_leaving && !_logoutPending && !_mobileExiting &&
            ReferenceEquals(owner, _mobile) && owner.Connection.Connected &&
            owner.Phase == MobileBootstrapPhase.InMap && _ui.Page == "adventure" &&
            ReferenceEquals(hero, owner.Presentation.Hero) && ReferenceEquals(current.HeroCreation, hero) &&
            ReferenceEquals(current.DeathIdentity, death) &&
            current.State is MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth;
    }

    private bool MobileHeroLifeInput(InputEvent input)
    {
        if (!MobileHeroActionsBlocked || _ui.Page != "adventure") return false;
        // The retained source form is modal for world actions, never a trap:
        // Escape still uses the existing real character-leave control path.
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape }) MobileLeaveCharacter();
        GetViewport().SetInputAsHandled();
        return true;
    }
}
