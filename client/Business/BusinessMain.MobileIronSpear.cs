using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileIronSpearContact;
    private object? _mobileIronSpearContactDeath, _mobileIronSpearContactHero, _mobileIronSpearViewToken, _mobileIronSpearPriorState;
    private bool _mobileIronSpearOpenAfterState, _mobileIronSpearContactQueued;
    private string _mobileIronSpearViewSignature = "";
    private bool MobileIronSpearOwnerCurrent(MobileBootstrapClient owner) =>
        _mobileIronSpearEnabled && MobileCombatOwnerCurrent(owner) && owner.CanUseIronSpear && owner.CanMutateLivingHero;
    private bool MobileIronSpearContactCurrent(MobileNpcSelection selected) =>
        MobileIronSpearOwnerCurrent(selected.Owner) && ReferenceEquals(selected.Owner.Presentation.Hero, _mobileIronSpearContactHero) &&
        selected.Entry.Guid == ObjGuid.Create(24849, 10) && ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) &&
        selected.Scope.Current(selected.Entry) && ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, _mobileIronSpearContactDeath) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Owner.RepeatedPath is { ActiveOperation: null } path && selected.Owner.MovementWritesCompleted &&
        !selected.Owner.MovementWritesFailed && MobileNpcDistance(path.Motion.Position, selected.Entry.Snapshot().Body.Locatable.Position) <= 2d;

    private void CloseMobileIronSpearClaim()
    {
        _mobileIronSpearContact = null;
        _mobileIronSpearContactDeath = _mobileIronSpearContactHero = _mobileIronSpearViewToken = _mobileIronSpearPriorState = null;
        _mobileIronSpearOpenAfterState = _mobileIronSpearContactQueued = false; _mobileIronSpearViewSignature = "";
        _ui?.CloseMobileIronSpearClaim();
    }
    private void OpenMobileIronSpearClaim(MobileNpcSelection selected)
    {
        _mobileIronSpearContactDeath = selected.Entry.DeathIdentity;
        _mobileIronSpearContactHero = selected.Owner.Presentation.Hero;
        if (!MobileIronSpearContactCurrent(selected)) return;
        CloseMobileStarter261();
        _mobileIronSpearContact = selected; _mobileIronSpearContactQueued = false;
        _mobileIronSpearPriorState = selected.Owner.IronSpear.Value; _mobileIronSpearViewSignature = "";
        _mobileIronSpearOpenAfterState = selected.Owner.TryRequestIronSpearState();
        RenderMobileIronSpearClaim(selected);
        if (!_mobileIronSpearOpenAfterState) _ui.ShowMobileIronSpearClaimError("铁枪状态查询未发出，请关闭后重新交谈。");
    }
    private void ProcessMobileIronSpear()
    {
        if (_mobile is not { } owner || !MobileIronSpearOwnerCurrent(owner)) { CloseMobileIronSpearClaim(); return; }
        if (_mobileIronSpearContact is not { } selected) return;
        if (!MobileIronSpearContactCurrent(selected) || !_ui.MobileIronSpearClaimOpen) { CloseMobileIronSpearClaim(); return; }
        var snapshot = owner.IronSpear;
        if (_mobileIronSpearOpenAfterState && snapshot.State == MobileIronSpearLoadState.Ready && snapshot.Value is not null &&
            !ReferenceEquals(snapshot.Value, _mobileIronSpearPriorState))
        {
            _mobileIronSpearOpenAfterState = false; _mobileIronSpearContactQueued = owner.TryOpenIronSpear();
            if (!_mobileIronSpearContactQueued)
            { RenderMobileIronSpearClaim(selected); _ui.ShowMobileIronSpearClaimError("铁枪交谈请求未发出，请关闭后重新交谈。"); return; }
        }
        RenderMobileIronSpearClaim(selected);
    }
    private void RenderMobileIronSpearClaim(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.IronSpear; var state = snapshot.Value;
        string signature = $"{snapshot.State}:{snapshot.Error}:{state?.RequestId}:{state?.SpearRevision}:{state?.Claimed}:{state?.CanClaim}:{state?.ContactToken}:{state?.SupplyRevision}:{_mobileIronSpearContactQueued}";
        if (signature == _mobileIronSpearViewSignature) return;
        _mobileIronSpearViewSignature = signature; var token = new object(); _mobileIronSpearViewToken = token;
        string actor = selected.Owner.Presentation.Hero is { } hero ? selected.Owner.Presentation.CurrentName(hero.Guid) : "";
        _ui.ShowMobileIronSpearClaim(snapshot, token, actor, _mobileIronSpearContactQueued, type =>
        {
            if (!ReferenceEquals(token, _mobileIronSpearViewToken) || !ReferenceEquals(selected, _mobileIronSpearContact) ||
                !MobileIronSpearContactCurrent(selected) || !_ui.MobileIronSpearClaimCurrent(token) ||
                !ReferenceEquals(state, selected.Owner.IronSpear.Value) || !_mobileIronSpearContactQueued ||
                state is not { ContactToken.Length: > 0 } ||
                (type is 0 or 1006 ? !state.CanClaim : state.Supplies?.SingleOrDefault(x=>x.Type==type) is not {CanClaim:true})) return false;
            bool queued = selected.Owner.TryClaimWeaponSupply(type);
            if (!queued) _ui.ShowMobileIronSpearClaimError("领取请求未发出，请关闭后重新交谈。");
            return queued;
        }, CloseMobileIronSpearClaim, selected.Owner.EnableEquipmentCombat);
    }
}
