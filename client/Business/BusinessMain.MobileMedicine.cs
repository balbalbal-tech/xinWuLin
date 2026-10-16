using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileMedicineContact;
    private object? _mobileMedicineContactDeath, _mobileMedicineContactHero, _mobileMedicineViewToken, _mobileMedicinePriorState;
    private bool _mobileMedicineOpenAfterState, _mobileMedicineContactQueued;
    private string _mobileMedicineViewSignature = "";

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
        CloseMobileMedicineClaim(); _ui?.ResetMobileMedicineBag();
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
                    !ReferenceEquals(current.Item, item) || current.Value?.Revision != revision || !owner.CanUseMedicine) return false;
                return owner.TryUseMedicine(); // Submitted88 is not an inventory or MP mutation.
            });
    }
    private void RenderMobileMedicineClaim(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.Medicine; var state = snapshot.Value;
        string signature = $"{snapshot.State}:{snapshot.Error}:{snapshot.UsePending}:{state?.RequestId}:{state?.Revision}:{state?.Claimed}:{state?.CanClaim}:{state?.LearningToken}:{snapshot.Item?.Count}:{_mobileMedicineContactQueued}";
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
        }, CloseMobileMedicineClaim);
    }
}
