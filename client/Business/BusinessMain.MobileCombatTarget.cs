using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileCombatSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death);
    private readonly SourceClickGesture _mobileCombatClick = new();
    private MobileCombatSelection? _mobileCombatPressed, _mobileCombatReleased, _mobileCombatSelected;
    private Vector2 _mobileCombatReleasePosition;
    private bool MobileCombatInputReady => MobileCombatOwnerCurrent(_mobile) && !_ui.ModalOpen && !_ui.TextFocused;

    private static bool MobileCombatPracticeTarget(MobileBootstrapClient owner, New_OrdinaryRenderScope scope,
        New_OrdinaryObject entry) => ReferenceEquals(owner.OrdinaryScope, scope) && scope.Current(entry) &&
        entry.Guid == ObjGuid.Create(entry.Guid.Uid, 10) && scope.AllowsCreature(entry.Guid) &&
        MobileOrdinaryDefinitions.IsCombatPracticeTarget(scope.Instance.MapId, entry.Guid.Uid, owner.EnableCombatDensity, owner.EnableCombatField) &&
        scope.Project(entry).Asset == OrdinaryAssetContract.Creature1183;

    private bool MobileCombatTargetCurrent(MobileCombatSelection selected) => MobileCombatOwnerCurrent(selected.Owner) &&
        MobileCombatPracticeTarget(selected.Owner, selected.Scope, selected.Entry) &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, selected.Death) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Scope.Project(selected.Entry).Asset == OrdinaryAssetContract.Creature1183;

    private void CancelMobileCombatGesture()
    { _mobileCombatClick.Cancel(); _mobileCombatPressed = _mobileCombatReleased = null; }
    private void ClearMobileCombatTarget()
    { CancelMobileCombatGesture(); _mobileCombatSelected = null; _adventure?.ClearMobileCombatTarget(); }

    private void ObserveMobileCombatInput(InputEvent input)
    {
        ObserveMobileCombatCorpseInput(input);
        if (!MobileCombatInputReady || input is InputEventKey { Pressed: true, Keycode: Key.Escape })
        { CancelMobileCombatGesture(); return; }
        _mobileCombatClick.Observe(input, GetViewport().GetScreenTransform());
        if (input is InputEventMouseButton mouse && SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
            CancelMobileCombatGesture();
    }

    private bool MobileCombatTargetInput(InputEvent input)
    {
        if (MobileCombatCorpseInput(input)) return true;
        if (!MobileCombatInputReady) { CancelMobileCombatGesture(); return false; }
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return false;
        if (SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
        { CancelMobileCombatGesture(); return false; }
        if (mouse.Pressed)
        {
            CancelMobileCombatGesture();
            var entry = _adventure.PickMobileNpc(mouse.Position, false);
            if (entry is null || _mobile is not { OrdinaryScope: { } scope } owner ||
                !MobileCombatPracticeTarget(owner, scope, entry) || entry.Snapshot().Body.Unit.IsDead)
                return false;
            var selection = new MobileCombatSelection(owner, scope, entry, entry.CreationIdentity, entry.DeathIdentity);
            if (!MobileCombatTargetCurrent(selection)) return false;
            CancelMobileNpcInput(); CancelMobileNpcApproach(); ClearMobileRemotePlayerSelection();
            _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure.ClearMobileNpcVisualSelection();
            _mobileCombatPressed = selection;
            _mobileCombatClick.Begin(mouse, GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled(); return true;
        }
        var pressed = _mobileCombatPressed; _mobileCombatPressed = null;
        if (pressed is null) return false;
        if (_mobileCombatClick.TryRelease(mouse) && MobileCombatTargetCurrent(pressed) &&
            ReferenceEquals(_adventure.PickMobileNpc(mouse.Position, false), pressed.Entry))
        { _mobileCombatReleased = pressed; _mobileCombatReleasePosition = mouse.Position; }
        GetViewport().SetInputAsHandled(); return true;
    }

    private void ProcessMobileCombatTargetSelection()
    {
        ProcessMobileCombatCorpsePick();
        var released = _mobileCombatReleased; _mobileCombatReleased = null;
        if (released is not null && MobileCombatInputReady && MobileCombatTargetCurrent(released) &&
            !SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileCombatReleasePosition) &&
            ReferenceEquals(_adventure.PickMobileNpc(_mobileCombatReleasePosition, true), released.Entry))
        {
            _mobileCombatSelected = released;
            _ui.SetMobileBootstrapNotice("已选中" + released.Scope.Project(released.Entry).Name + "。靠近后点击罗汉拳技能栏，提交一次攻击。");
        }
        if (_mobileCombatSelected is { } deceased)
            ObserveSelectedMobileCombatDeath(deceased);
        if (_mobileCombatSelected is not { } current || !MobileCombatTargetCurrent(current))
        { ClearMobileCombatTarget(); return; }
        _adventure.SyncMobileCombatTarget(current.Scope, current.Entry, current);
    }
}
