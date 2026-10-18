using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileTargetCycleIntent(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        object Hero, long Connection, long Authentication, long Epoch);
    private MobileTargetCycleIntent? _mobileTargetCycleIntent;

    private void RequestMobileTargetCycle()
    {
        if (!MobileCombatInputReady || MobileHeroActionsBlocked || _mobileTargetCycleIntent is not null ||
            _mobile is not { OrdinaryScope: { } scope, Presentation.Hero: { } hero } owner || !scope.Registry.Active) return;
        _mobileTargetCycleIntent = new(owner, scope, hero, owner.ConnectionGeneration, owner.AuthenticationGeneration, owner.ScopeEpoch);
    }
    private void ResetMobileTargetCycle()
    { _mobileTargetCycleIntent = null; _ui?.ObserveMobileTargetCycle(false, false); }

    private void ProcessMobileTargetCycle()
    {
        var ui = _ui;
        if (ui is null) { _mobileTargetCycleIntent = null; return; }
        bool available = MobileCombatInputReady && !MobileHeroActionsBlocked &&
            _mobile is { OrdinaryScope.Registry.Active: true };
        ui.ObserveMobileTargetCycle(available, _mobileCombatSelected is { } selected && MobileCombatTargetCurrent(selected));
        var intent = _mobileTargetCycleIntent; _mobileTargetCycleIntent = null;
        if (!available || intent is null || !ReferenceEquals(_mobile, intent.Owner) ||
            !ReferenceEquals(intent.Owner.OrdinaryScope, intent.Scope) || !ReferenceEquals(intent.Owner.Presentation.Hero, intent.Hero) ||
            intent.Owner.ConnectionGeneration != intent.Connection || intent.Owner.AuthenticationGeneration != intent.Authentication ||
            intent.Owner.ScopeEpoch != intent.Epoch) return;
        // No Host scan: only objects already received into this exact live scope.
        var candidates = intent.Scope.Entries.Select(entry => new MobileCombatSelection(intent.Owner, intent.Scope,
            entry, entry.CreationIdentity, entry.DeathIdentity)).Where(MobileCombatTargetCurrent).ToArray();
        var choices = candidates.Select(item => new MobilePracticeCycleEntry(item.Entry.Guid.Uid, item.Creation, item.Death,
            true, true, _adventure.MobileTargetCycleVisible(item.Scope, item.Entry))).ToArray();
        var previous = _mobileCombatSelected is { } old && MobileCombatTargetCurrent(old)
            ? new MobilePracticeCycleEntry(old.Entry.Guid.Uid, old.Creation, old.Death, true, true, true) : null;
        var next = MobilePracticeTargetCycle.Next(choices, previous);
        CancelMobileCombatGesture(); CancelMobileCombatCorpsePick(); CancelMobileNpcInput(); CancelMobileNpcApproach();
        ClearMobileRemotePlayerSelection(); _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure.ClearMobileNpcVisualSelection();
        if (next is null)
        {
            ClearMobileCombatTarget();
            ui.SetAdventureNotice("当前视野没有可选的存活练习目标。", prominent: true);
            return;
        }
        var choice = candidates.Single(item => item.Entry.Guid.Uid == next.Id &&
            ReferenceEquals(item.Creation, next.Creation) && ReferenceEquals(item.Death, next.Life));
        if (!MobileCombatTargetCurrent(choice)) return;
        // Deliberately bypass CommitMobileCombatSelection: repeating its selected
        // entry is a separate real attack gesture. Cycling never invokes that path.
        _mobileCombatSelected = choice;
        _adventure.SyncMobileCombatTarget(choice.Scope, choice.Entry, choice); SyncMobileCombatTargetInfo(choice);
        ui.ObserveMobileTargetCycle(true, true);
        ui.SetAdventureNotice("已选中" + choice.Scope.Project(choice.Entry).Name + "。切换目标只改变选择，不会自动攻击。", prominent: true);
    }
}
