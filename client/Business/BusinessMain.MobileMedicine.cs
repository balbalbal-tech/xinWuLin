using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileMedicineContact;
    private object? _mobileMedicineContactDeath, _mobileMedicineContactHero, _mobileMedicineViewToken, _mobileMedicinePriorState;
    private bool _mobileMedicineOpenAfterState, _mobileMedicineContactQueued;
    private string _mobileMedicineViewSignature = "";
    private object? _mobileMedicineShortcutOwner, _mobileMedicineShortcutHero;
    private long _mobileMedicineShortcutScope = -1;
    private bool _mobileMedicineShortcutInitialQuery;

    private bool MobileMedicineOwnerCurrent(MobileBootstrapClient owner) =>
        _mobileCombatMedicineEnabled && MobileCombatOwnerCurrent(owner) && owner.CanUseCombatMedicine && owner.CanMutateLivingHero;
    private bool MobileMedicineContactCurrent(MobileNpcSelection selected) =>
        MobileMedicineOwnerCurrent(selected.Owner) && ReferenceEquals(selected.Owner.Presentation.Hero, _mobileMedicineContactHero) &&
        selected.Entry.Guid == ObjGuid.Create(24849, 10) && ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) &&
        selected.Scope.Current(selected.Entry) && ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, _mobileMedicineContactDeath) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Owner.RepeatedPath is { ActiveOperation: null } path && selected.Owner.MovementWritesCompleted &&
        !selected.Owner.MovementWritesFailed && MobileNpcDistance(path.Motion.Position, selected.Entry.Snapshot().Body.Locatable.Position) <= 2d;

    private void ResetMobileMedicine()
    {
        ResetMobileRootMedicine();
        CloseMobileMedicineClaim(); _ui?.ResetMobileMedicineBag();
        _mobileMedicineShortcutOwner = _mobileMedicineShortcutHero = null;
        _mobileMedicineShortcutScope = -1; _mobileMedicineShortcutInitialQuery = false;
        _ui?.ResetMobileMedicineShortcut();
    }
    private void CloseMobileMedicineClaim()
    {
        _mobileMedicineContact = null;
        _mobileMedicineContactDeath = _mobileMedicineContactHero = _mobileMedicineViewToken = _mobileMedicinePriorState = null;
        _mobileMedicineOpenAfterState = _mobileMedicineContactQueued = false; _mobileMedicineViewSignature = "";
        _ui?.CloseMobileMedicineClaim();
    }
    private void OpenMobileMedicineClaim(MobileNpcSelection selected)
    {
        _mobileMedicineContactDeath = selected.Entry.DeathIdentity;
        _mobileMedicineContactHero = selected.Owner.Presentation.Hero;
        if (!MobileMedicineContactCurrent(selected)) return;
        CloseMobileStarter261();
        _mobileMedicineContact = selected; _mobileMedicineContactQueued = false;
        _mobileMedicinePriorState = selected.Owner.Medicine.Value; _mobileMedicineViewSignature = "";
        _mobileMedicineOpenAfterState = selected.Owner.TryRequestMedicineState();
        RenderMobileMedicineClaim(selected);
        if (!_mobileMedicineOpenAfterState) _ui.ShowMobileMedicineClaimError("药品状态查询未发出，请关闭后重新交谈。");
    }
    private void ProcessMobileMedicine()
    {
        if (_mobile is { } root && MobileRootMedicineOwnerCurrent(root)) { ProcessMobileRootMedicine(root); return; }
        ResetMobileRootMedicine();
        if (_mobile is not { } owner || !MobileMedicineOwnerCurrent(owner)) { ResetMobileMedicine(); return; }
        ObserveMobileMedicineBag(owner);
        if (_mobileMedicineContact is not { } selected) return;
        if (!MobileMedicineContactCurrent(selected) || !_ui.MobileMedicineClaimOpen) { CloseMobileMedicineClaim(); return; }
        var snapshot = owner.Medicine;
        if (_mobileMedicineOpenAfterState && snapshot.State == MobileMedicineLoadState.Ready && snapshot.Value is not null &&
            !ReferenceEquals(snapshot.Value, _mobileMedicinePriorState))
        {
            _mobileMedicineOpenAfterState = false; _mobileMedicineContactQueued = owner.TryOpenMedicine();
            if (!_mobileMedicineContactQueued)
            { RenderMobileMedicineClaim(selected); _ui.ShowMobileMedicineClaimError("领药交谈请求未发出，请关闭后重新交谈。"); return; }
        }
        RenderMobileMedicineClaim(selected);
    }
    private void ObserveMobileMedicineBag(MobileBootstrapClient owner)
    {
        if (MobileRootMedicineOwnerCurrent(owner)) { owner.TryRequestRootMedicineState(); ObserveMobileRootMedicine(owner); return; }
        if (!MobileMedicineOwnerCurrent(owner) || owner.Presentation.Hero is not { } hero) { _ui.ResetMobileMedicineBag(); return; }
        _ui.ObserveMobileMedicineBag(owner, hero, owner.Medicine, owner.CanUseMedicine, owner.Presentation.CurrentMp, owner.Presentation.CurrentMaxMp,
            () =>
            {
                if (!MobileMedicineOwnerCurrent(owner) || !ReferenceEquals(owner.Presentation.Hero, hero) || !_ui.MobileEquipmentOpen) return false;
                bool queued = owner.TryRequestMedicineState();
                ObserveMobileMedicineBag(owner);
                return queued;
            }, (item, revision) =>
            {
                var current = owner.Medicine;
                if (!MobileMedicineOwnerCurrent(owner) || !ReferenceEquals(owner.Presentation.Hero, hero) || !_ui.MobileEquipmentOpen ||
                    !ReferenceEquals(item.IsHpMedicine?current.HpItem:current.Item, item) || current.Value?.Revision != revision || !(item.IsHpMedicine?owner.CanUseHpMedicine:owner.CanUseMedicine)) return false;
                return item.IsHpMedicine?owner.TryUseHpMedicine():owner.TryUseMedicine(); // Submitted88 never mutates local inventory, HP or MP.
            }, owner.CanUseHpMedicine, owner.Presentation.CurrentHp, owner.Presentation.CurrentMaxHp);
        ObserveMobileMedicineShortcut(owner, hero);
    }
    private void ObserveMobileMedicineShortcut(MobileBootstrapClient owner, object hero)
    {
        if (!_mobileCombatMedicineShortcutEnabled || !MobileMedicineOwnerCurrent(owner) || !owner.CanUseCombatMedicineShortcut)
        { _ui.ResetMobileMedicineShortcut(); return; }
        long scope = owner.ScopeEpoch;
        if (!ReferenceEquals(_mobileMedicineShortcutOwner, owner) || !ReferenceEquals(_mobileMedicineShortcutHero, hero) ||
            _mobileMedicineShortcutScope != scope)
        {
            _ui.ResetMobileMedicineShortcut(); _mobileMedicineShortcutOwner = owner; _mobileMedicineShortcutHero = hero;
            _mobileMedicineShortcutScope = scope; _mobileMedicineShortcutInitialQuery = false;
        }
        // One bounded real read per admitted Hero/scope makes a saved shortcut usable after map entry.
        // Failed admission may retry; after one actual submitted read this scope never automatically polls.
        if (!_mobileMedicineShortcutInitialQuery && owner.Medicine.State != MobileMedicineLoadState.Loading &&
            !owner.Medicine.UsePending && !owner.MedicineShortcut.UseIntentPending)
        { _mobileMedicineShortcutInitialQuery = owner.TryRequestMedicineState(); }
        var shortcut = owner.MedicineShortcut; var medicine = owner.Medicine;
        bool Current() => MobileMedicineOwnerCurrent(owner) && owner.CanUseCombatMedicineShortcut &&
            ReferenceEquals(owner.Presentation.Hero, hero) && owner.ScopeEpoch == scope &&
            owner.MedicineShortcut.Sequence == shortcut.Sequence && ReferenceEquals(owner.MedicineShortcut.Slots, shortcut.Slots);
        _ui.ObserveMobileMedicineShortcut(owner, hero, scope, shortcut, medicine, owner.CanBindMedicineShortcut,
            (item, revision, clear) =>
            {
                if (!Current() || !_ui.MobileEquipmentOpen || !ReferenceEquals(owner.Medicine.Item, item) ||
                    owner.Medicine.Value?.Revision != revision) return false;
                bool queued = clear ? owner.TryClearMedicineShortcut() : owner.TryBindMedicineShortcut();
                ObserveMobileMedicineBag(owner); return queued;
            }, () =>
            {
                if (!Current() || _ui.ModalOpen || medicine.Item is not { } item ||
                    !ReferenceEquals(owner.Medicine.Item, item)) return false;
                // Networking alone owns the bounded2900 -> actual88 intent. Never issue a second88 here.
                bool queued = owner.TryUseMedicineShortcut();
                ObserveMobileMedicineBag(owner); return queued;
            });
        if (!owner.CanUseCombatHpMedicineShortcut) { _ui.ResetMobileHpMedicineShortcut(); return; }
        _ui.ObserveMobileHpMedicineShortcut(owner, hero, scope, shortcut, medicine, owner.CanBindHpMedicineShortcut,
            (item, revision, clear) =>
            {
                if (!Current() || !owner.CanUseCombatHpMedicineShortcut || !_ui.MobileEquipmentOpen ||
                    !ReferenceEquals(owner.Medicine.HpItem, item) || owner.Medicine.Value?.Revision != revision) return false;
                bool queued = clear ? owner.TryClearHpMedicineShortcut() : owner.TryBindHpMedicineShortcut();
                ObserveMobileMedicineBag(owner); return queued;
            }, () =>
            {
                if (!Current() || !owner.CanUseCombatHpMedicineShortcut || _ui.ModalOpen || medicine.HpItem is not { } item ||
                    !ReferenceEquals(owner.Medicine.HpItem, item)) return false;
                bool queued = owner.TryUseHpMedicineShortcut();
                ObserveMobileMedicineBag(owner); return queued;
            });
    }
    private void RenderMobileMedicineClaim(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.Medicine; var state = snapshot.Value;
        string signature = $"{snapshot.State}:{snapshot.Error}:{snapshot.UsePending}:{state?.RequestId}:{state?.Revision}:{state?.Claimed}:{state?.CanClaim}:{state?.LearningToken}:{snapshot.Item?.Count}:{state?.HpClaimed}:{state?.CanClaimHp}:{snapshot.HpItem?.Count}:{_mobileMedicineContactQueued}";
        if (signature == _mobileMedicineViewSignature) return;
        _mobileMedicineViewSignature = signature; var token = new object(); _mobileMedicineViewToken = token;
        string actor = selected.Owner.Presentation.Hero is { } hero ? selected.Owner.Presentation.CurrentName(hero.Guid) : "";
        _ui.ShowMobileMedicineClaim(snapshot, token, actor, _mobileMedicineContactQueued, () =>
        {
            if (!ReferenceEquals(token, _mobileMedicineViewToken) || !ReferenceEquals(selected, _mobileMedicineContact) ||
                !MobileMedicineContactCurrent(selected) || !_ui.MobileMedicineClaimCurrent(token) ||
                !ReferenceEquals(state, selected.Owner.Medicine.Value) || !_mobileMedicineContactQueued ||
                state is not { CanClaim: true, LearningToken.Length: > 0 }) return false;
            bool queued = selected.Owner.TryClaimMedicine();
            if (!queued) _ui.ShowMobileMedicineClaimError("领取请求未发出，请关闭后重新交谈。");
            return queued;
        }, CloseMobileMedicineClaim, selected.Owner.CanUseCombatHpMedicine?() =>
        {
            if(!ReferenceEquals(token,_mobileMedicineViewToken)||!ReferenceEquals(selected,_mobileMedicineContact)||
                !MobileMedicineContactCurrent(selected)||!_ui.MobileMedicineClaimCurrent(token)||
                !ReferenceEquals(state,selected.Owner.Medicine.Value)||!_mobileMedicineContactQueued||
                state is not {CanClaimHp:true,LearningToken.Length:>0}||!selected.Owner.CanUseCombatHpMedicine)return false;
            bool queued=selected.Owner.TryClaimHpMedicine();
            if(!queued)_ui.ShowMobileMedicineClaimError("续命丹领取请求未发出，请关闭后重新交谈。");
            return queued;
        }:null);
    }
}
