using Godot;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool MobileTumoDemoKeyboardInput(InputEvent input)
    {
        if (!MobileBladeUiEnabled || !MobileCombatWindowFocused || _ui.TextFocused ||
            input is not InputEventKey { Pressed: true, Echo: false } key) return false;
        // Escape remains a local close action. Modified action keys are not
        // combat commands; leave them unhandled for their actual owner (e.g.
        // movement/UI). In particular, Shift must not be swallowed globally.
        if (key.Keycode == Key.Escape && _ui.MobileTumoDemoOpen)
        { CancelMobileTumoGesture(); _ui.CloseMobileTumoDemo(); GetViewport().SetInputAsHandled(); return true; }
        if (key.AltPressed || key.CtrlPressed || key.MetaPressed || key.ShiftPressed) return false;
        if (key.Keycode == Key.K && _ui.MobileTumoDemoOpen)
        { CancelMobileTumoGesture(); _ui.CloseMobileTumoDemo(); GetViewport().SetInputAsHandled(); return true; }
        if (_ui.MobileTumoDemoOpen && MobileBladeDamageUiEnabled && key.Keycode >= Key.Key1 && key.Keycode <= Key.Key6)
        {
            SelectMobileRootHotbarSlot((int)(key.Keycode - Key.Key1));
            GetViewport().SetInputAsHandled(); return true;
        }
        // Opening or closing K retires a world click before the next physics tick.
        if (key.Keycode == Key.K) CancelMobileTumoGesture();
        if (MobileTumoInputReady && (key.Keycode == Key.K ? _ui.ToggleMobileTumoDemo() :
            key.Keycode >= Key.Key1 && key.Keycode <= (MobileBladeDamageUiEnabled ? Key.Key6 : Key.Key1) &&
            _ui.HandleMobileTumoDemoShortcut((int)(key.Keycode - Key.Key1))))
        { GetViewport().SetInputAsHandled(); return true; }
        return false;
    }
}
