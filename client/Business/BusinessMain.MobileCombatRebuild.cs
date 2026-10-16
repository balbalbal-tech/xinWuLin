using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record MobileCombatCorpse(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death);
    private readonly SourceClickGesture _mobileCombatCorpseClick = new();
    private MobileCombatCorpse? _mobileCombatCorpsePressed, _mobileCombatCorpseReleased, _mobileCombatCorpse;
    private Vector2 _mobileCombatCorpseReleasePosition;
    private object? _mobileCombatRebuildToken, _mobileCombatRebuildPriorState;
    private bool _mobileCombatRebuildQueryQueued;
    private string _mobileCombatRebuildSignature = "";

    private bool MobileCombatCorpseCurrent(MobileCombatCorpse corpse) => MobileCombatOwnerCurrent(corpse.Owner) &&
        ReferenceEquals(corpse.Owner.OrdinaryScope, corpse.Scope) && corpse.Scope.Current(corpse.Entry) &&
        corpse.Entry.Guid == ObjGuid.Create(28732, 10) &&
        ReferenceEquals(corpse.Entry.CreationIdentity, corpse.Creation) &&
        ReferenceEquals(corpse.Entry.DeathIdentity, corpse.Death) && corpse.Entry.Snapshot().Body.Unit.IsDead &&
        corpse.Scope.Project(corpse.Entry).Asset == OrdinaryAssetContract.Creature1183;

    private void CancelMobileCombatCorpsePick()
    { _mobileCombatCorpseClick.Cancel(); _mobileCombatCorpsePressed = _mobileCombatCorpseReleased = null; }

    private void CloseMobileCombatRebuild()
    {
        CancelMobileCombatCorpsePick(); _mobileCombatCorpse = null;
        _mobileCombatRebuildToken = _mobileCombatRebuildPriorState = null;
        _mobileCombatRebuildQueryQueued = false; _mobileCombatRebuildSignature = "";
        _ui?.CloseMobileCombatRebuild();
    }

    private void ObserveMobileCombatCorpseInput(InputEvent input)
    {
        if (!MobileCombatInputReady || input is InputEventKey { Pressed: true, Keycode: Key.Escape })
        { CancelMobileCombatCorpsePick(); return; }
        _mobileCombatCorpseClick.Observe(input, GetViewport().GetScreenTransform());
        if (input is InputEventMouseButton mouse && SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
            CancelMobileCombatCorpsePick();
    }

    private bool MobileCombatCorpseInput(InputEvent input)
    {
        if (!MobileCombatInputReady) { CancelMobileCombatCorpsePick(); return false; }
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse ||
            SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position)) return false;
        if (mouse.Pressed)
        {
            CancelMobileCombatCorpsePick();
            var entry = _adventure.PickMobileNpc(mouse.Position, false);
            if (entry is null || _mobile is not { OrdinaryScope: { } scope } owner) return false;
            var corpse = new MobileCombatCorpse(owner, scope, entry, entry.CreationIdentity, entry.DeathIdentity);
            if (!MobileCombatCorpseCurrent(corpse)) return false;
            ClearMobileCombatTarget(); CancelMobileNpcInput(); CancelMobileNpcApproach(); ClearMobileRemotePlayerSelection();
            _mobileNpcChosen = null; _mobileNpcChosenDeath = null; _adventure.ClearMobileNpcVisualSelection();
            _mobileCombatCorpsePressed = corpse;
            _mobileCombatCorpseClick.Begin(mouse, GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled(); return true;
        }
        var pressed = _mobileCombatCorpsePressed; _mobileCombatCorpsePressed = null;
        if (pressed is null) return false;
        if (_mobileCombatCorpseClick.TryRelease(mouse) && MobileCombatCorpseCurrent(pressed) &&
            ReferenceEquals(_adventure.PickMobileNpc(mouse.Position, false), pressed.Entry))
        { _mobileCombatCorpseReleased = pressed; _mobileCombatCorpseReleasePosition = mouse.Position; }
        GetViewport().SetInputAsHandled(); return true;
    }

    private void ProcessMobileCombatCorpsePick()
    {
        var released = _mobileCombatCorpseReleased; _mobileCombatCorpseReleased = null;
        if (released is null || !MobileCombatInputReady || !MobileCombatCorpseCurrent(released) ||
            SourceClickGesture.IsPointerOverGui(GetViewport(), _mobileCombatCorpseReleasePosition) ||
            !ReferenceEquals(_adventure.PickMobileNpc(_mobileCombatCorpseReleasePosition, true), released.Entry)) return;
        OpenMobileCombatRebuild(released);
    }

    private void ObserveSelectedMobileCombatDeath(MobileCombatSelection selected)
    {
        // Retire the alive proof; capture the actual post171 death identity anew.
        // IsDead is authoritative even if the original corpse now reports HP1.
        if (!MobileCombatInputReady || !ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) ||
            !selected.Scope.Current(selected.Entry) || !ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) ||
            !selected.Entry.Snapshot().Body.Unit.IsDead) return;
        var corpse = new MobileCombatCorpse(selected.Owner, selected.Scope, selected.Entry,
            selected.Entry.CreationIdentity, selected.Entry.DeathIdentity);
        if (MobileCombatCorpseCurrent(corpse)) OpenMobileCombatRebuild(corpse);
    }

    private void OpenMobileCombatRebuild(MobileCombatCorpse corpse)
    {
        if (!MobileCombatCorpseCurrent(corpse) || _ui.ModalOpen) return;
        CloseMobileCombatRebuild(); _mobileCombatCorpse = corpse;
        _mobileCombatRebuildPriorState = corpse.Owner.CombatPractice.Lesson;
        _mobileCombatRebuildQueryQueued = corpse.Owner.TryRequestCombatPracticeState();
        RenderMobileCombatRebuild(corpse);
    }

    private void ProcessMobileCombatRebuild()
    {
        if (_mobileCombatCorpse is not { } corpse) return;
        if (!MobileCombatCorpseCurrent(corpse) || !_ui.MobileCombatRebuildOpen)
        { CloseMobileCombatRebuild(); return; }
        RenderMobileCombatRebuild(corpse);
    }

    private void RenderMobileCombatRebuild(MobileCombatCorpse corpse)
    {
        var snapshot = corpse.Owner.CombatPractice; var lesson = snapshot.Lesson;
        bool fresh = _mobileCombatRebuildQueryQueued && lesson is not null && !ReferenceEquals(lesson, _mobileCombatRebuildPriorState);
        bool canRebuild = fresh && corpse.Owner.CanRebuildCombatPractice(corpse.Entry);
        var projection = corpse.Scope.Project(corpse.Entry);
        string signature = $"{snapshot.State}:{snapshot.Error}:{lesson?.RequestId}:{lesson?.ActorRevision}:{lesson?.PlayerRevision}:{lesson?.Generation}:{lesson?.TargetCreationGeneration}:{canRebuild}:{projection.Name}:{projection.Health64}:{projection.MaximumHealth64}";
        if (_mobileCombatRebuildSignature == signature) return;
        _mobileCombatRebuildSignature = signature;
        var token = new object(); _mobileCombatRebuildToken = token;
        long? generation = lesson?.TargetCreationGeneration;
        _ui.ShowMobileCombatRebuild(snapshot, token, projection, _mobileCombatRebuildQueryQueued, canRebuild, () =>
        {
            if (!ReferenceEquals(_mobileCombatRebuildToken, token) || !ReferenceEquals(_mobileCombatCorpse, corpse) ||
                !_ui.MobileCombatRebuildCurrent(token) || !MobileCombatCorpseCurrent(corpse) || !fresh ||
                !ReferenceEquals(lesson, corpse.Owner.CombatPractice.Lesson) || generation is not > 0 ||
                corpse.Owner.CombatPractice.Lesson?.TargetCreationGeneration != generation ||
                !corpse.Owner.CanRebuildCombatPractice(corpse.Entry)) return false;
            bool queued = corpse.Owner.TryRebuildCombatPractice(corpse.Entry);
            if (!queued) _ui.ShowMobileCombatRebuildError("重建请求未发出，请关闭后重新选择当前尸体。");
            return queued; // Only actual83 then new82 can replace this object.
        }, CloseMobileCombatRebuild);
    }
}
