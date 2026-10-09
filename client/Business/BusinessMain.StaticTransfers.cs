using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly SourceClickGesture _staticTransferClick = new();
    private string? _staticTransferPressed;
    private long _staticTransferPressedEpoch;
    private void CancelStaticTransferSelection()
    { _staticTransferClick.Cancel(); _staticTransferPressed = null; _staticTransferPressedEpoch = 0; }

    private void ObserveStaticTransferInput(InputEvent input, bool gameplayReady)
        => _staticTransferClick.Observe(input, GetViewport().GetScreenTransform());

    // NEW selection-only interaction. Run before AdventureInput so a handled
    // selection can never fall through to ground movement. No network sends.
    private bool StaticTransferInput(InputEvent input, bool gameplayReady)
    {
        if (!_inAdventure || _ui.Page != "adventure" || !gameplayReady || !_adventure.IsReady || _ui.ModalOpen || _ui.TextFocused)
        { CancelStaticTransferSelection(); return false; }
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse) return false;
        if (SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position))
        { CancelStaticTransferSelection(); return false; }
        if (mouse.Pressed)
        {
            CancelStaticTransferSelection();
            if (!_adventure.TryStaticTransfer(mouse.Position, out string key)) return false;
            _staticTransferPressed = key; _staticTransferPressedEpoch = _adventure.StaticTransferEpoch;
            _staticTransferClick.Begin(mouse, GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled(); return true;
        }
        if (_staticTransferPressed is null) return false;
        string pressed = _staticTransferPressed; long epoch = _staticTransferPressedEpoch;
        bool released = _staticTransferClick.TryRelease(mouse); CancelStaticTransferSelection();
        if (released && epoch == _adventure.StaticTransferEpoch && _adventure.TryStaticTransfer(mouse.Position, out string current) && current == pressed &&
            _adventure.SelectStaticTransfer(pressed, epoch, out string message)) _ui.SetAdventureNotice(message);
        GetViewport().SetInputAsHandled(); return true;
    }
}
