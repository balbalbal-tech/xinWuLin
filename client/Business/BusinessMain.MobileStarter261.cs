using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileStarter261Selection;
    private object? _mobileStarter261Death, _mobileStarter261ViewToken;
    private bool _mobileStarter261OpenAfterState;
    private string _mobileStarter261ViewSignature = "";

    private bool MobileStarter261OwnerCurrent(MobileNpcSelection selected) =>
        _mobileStarter261Enabled && !_mobileExiting && !_leaving && !_logoutPending &&
        ReferenceEquals(_mobile, selected.Owner) && selected.Owner.CanUseStarter261 &&
        (selected.Owner.AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?selected.Owner.IsSelectedTaskFlowNpc(selected.Entry):selected.Entry.Guid == ObjGuid.Create(24849, 10)) &&
        ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) && selected.Scope.Current(selected.Entry) &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, _mobileStarter261Death) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Owner.RepeatedPath is { ActiveOperation: null } path &&
        (!selected.Owner.EnableSourceWorld || selected.Owner.SelectedFixedTaskTarget is not null &&
         (!path.SourceOwnerMotionEnabled || path.SourceOwnerGoalSettled)) &&
        selected.Owner.MovementWritesCompleted && !selected.Owner.MovementWritesFailed &&
        MobileNpcDistance(path.Motion.Position, selected.Entry.Snapshot().Body.Locatable.Position) <= 2d;

    private void OpenMobileStarter261(MobileNpcSelection selected)
    {
        if (_ui.ModalOpen) return;
        _mobileStarter261Death = selected.Entry.DeathIdentity;
        if (!MobileStarter261OwnerCurrent(selected)) return;
        if (!selected.Owner.TryRequestStarter261State())
        { _ui.SetMobileBootstrapNotice("任务查询未发出，请确认连接和当前交谈状态"); return; }
        _mobileStarter261Selection = selected; _mobileStarter261OpenAfterState = true;
        _mobileStarter261ViewSignature = ""; _mobileStarter261ViewToken = new object();
        RenderMobileStarter261(selected);
    }

    private void CloseMobileStarter261()=>CloseMobileStarter261(true);
    private void CloseMobileStarter261(bool closeServer)
    {
        // Dismissal always wins locally. A late real receipt may update the
        // facade but cannot reopen this panel or issue the chained Open request.
        var selected = _mobileStarter261Selection;
        _mobileStarter261Selection = null; _mobileStarter261Death = _mobileStarter261ViewToken = null;
        _mobileTaskEquipmentRefresh=false;_mobileStarter261OpenAfterState = false; _mobileStarter261ViewSignature = "";
        _ui.CloseMobileStarter261();
        if (closeServer && selected is not null && ReferenceEquals(_mobile, selected.Owner)) selected.Owner.TryCloseStarter261();
    }

    private bool _mobileTaskEquipmentRefresh;
    private void ProcessMobileStarter261()
    {
        ProcessMobileTestPreparation();
        ProcessMobileTestSupply();
        if (_mobileStarter261Selection is not { } selected) return;
        if (!MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Open)
        { CloseMobileStarter261(); return; }
        var snapshot = selected.Owner.Starter261;
        if(selected.Owner.EnableSourceWorld&&selected.Owner.SelectedFixedTaskTarget is null)
        { CloseMobileStarter261(); return; }
        if(_mobileTaskEquipmentRefresh&&snapshot.State==MobileStarter261LoadState.Ready&&snapshot.Reply is{Accepted:true,RequestOpcode:StarterStoryOp.Equip or StarterStoryOp.Unequip})
        { _mobileTaskEquipmentRefresh=false;_mobileStarter261OpenAfterState=true;if(!selected.Owner.TryRequestStarter261State())_mobileStarter261OpenAfterState=false;return; }
        if (_mobileStarter261OpenAfterState && snapshot.State == MobileStarter261LoadState.Ready &&
            snapshot.Reply is { RequestOpcode: StarterStoryOp.StateRequest, Accepted: true, State: not null })
        {
            _mobileStarter261OpenAfterState = false;
            if (!selected.Owner.TryOpenStarter261())
            { RenderMobileStarter261(selected); _ui.ShowMobileStarter261LocalError("交谈请求未发出，请关闭后重新点击当前NPC"); return; }
        }
        RenderMobileStarter261(selected);
    }

    private void RenderMobileStarter261(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.Starter261;
        var reply = snapshot.Reply;
        string signature = $"{snapshot.State}:{snapshot.PendingOpcode}:{snapshot.Error}:{reply?.RequestId}:{reply?.RequestOpcode}:{reply?.Menu?.Session}:{reply?.Menu?.Revision}:{reply?.Target?.WorldEpoch}:{reply?.Target?.SelectionEpoch}:{reply?.Target?.RootGeneration}:{reply?.Target?.RuntimeGuidRaw}";
        if (signature == _mobileStarter261ViewSignature) return;
        _mobileStarter261ViewSignature = signature;
        var token = new object(); _mobileStarter261ViewToken = token;
        string actor = selected.Owner.Presentation.Hero is { } hero ? selected.Owner.Presentation.CurrentName(hero.Guid) : "";
        _ui.ShowMobileStarter261(snapshot, token, actor, finish =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) ||
                !ReferenceEquals(reply?.Menu, selected.Owner.Starter261.Reply?.Menu)) return false;
            bool queued = finish ? selected.Owner.TryFinishStarter261() : selected.Owner.TryAcceptStarter261();
            if (!queued) _ui.ShowMobileStarter261LocalError("任务请求未发出，请关闭后重新点击当前NPC");
            return queued;
        }, CloseMobileStarter261, selected.Owner.CanUseCombatPractice ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token)) return;
            OpenMobileCombatLesson(selected);
        } : null, selected.Owner.CanUseCombatSecond ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatSecond) return;
            OpenMobileCombatLesson(selected, 36);
        } : null, selected.Owner.CanUseCombatFuhu ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatFuhu) return;
            OpenMobileCombatLesson(selected, 46);
        } : null, selected.Owner.CanUseCombatWenshu ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatWenshu) return;
            OpenMobileCombatLesson(selected, 39);
        } : null, selected.Owner.CanUseCombatMedicine ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatMedicine) return;
            OpenMobileMedicineClaim(selected);
        } : null, weituoPractice: selected.Owner.CanUseCombatWeituo ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatWeituo) return;
            OpenMobileCombatLesson(selected, 38);
        } : null, daxumiPractice: selected.Owner.CanUseCombatDaxumi ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseCombatDaxumi) return;
            OpenMobileCombatLesson(selected, 41);
        } : null, ironSpear: selected.Owner.CanUseIronSpear ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token) || !selected.Owner.CanUseIronSpear) return;
            OpenMobileIronSpearClaim(selected);
        } : null, weaponSupply: selected.Owner.CanUseWeaponSupply, equipmentInspection: selected.Owner.EnableEquipmentCombat ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token)) return;
            OpenMobileCombatLesson(selected, 35, inspectOnly: true);
        } : null, testPreparation: selected.Owner.CanUseCombatPractice ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token)) return;
            OpenMobileTestPreparation(selected);
        } : null, testSupply: selected.Owner.CanUseCombatMedicine || selected.Owner.CanUseIronSpear ? () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token)) return;
            OpenMobileTestSupply(selected);
        } : null, mapGuide: () =>
        {
            if (!ReferenceEquals(_mobileStarter261ViewToken, token) || !ReferenceEquals(_mobileStarter261Selection, selected) ||
                !MobileStarter261OwnerCurrent(selected) || !_ui.MobileStarter261Current(token)) return;
            // Read-only local navigation help: no task close, move or transfer request.
            CloseMobileStarter261(false);
            _ui.ShowMobileMapTravelGuide();
        }, equipItem:selected.Owner.TaskEquipmentEnabled?(instance,equip)=>
        {
            if(!ReferenceEquals(_mobileStarter261ViewToken,token)||!ReferenceEquals(_mobileStarter261Selection,selected)||
                !MobileStarter261OwnerCurrent(selected)||!_ui.MobileStarter261Current(token))return false;
            bool queued=selected.Owner.TryEquipTaskItem(instance,equip);if(queued)_mobileTaskEquipmentRefresh=true;return queued;
        }:null,taskItemCapabilities:selected.Owner.TaskItemCapabilities);
    }
}
