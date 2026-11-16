using Godot;
namespace Jianxia2.Client.UI;

// This child belongs to one panel lifetime, never to the ordinary gameplay controller.
public partial class OrdinaryReadonlyMapInputGuard : Node
{
    public System.Func<bool>? IsCurrent { get; set; }
    public System.Action? CloseOwnPanel { get; set; }
    public System.Func<bool>? TextEditing { get; set; }
    public override void _Input(InputEvent input)
    {
        if (IsCurrent?.Invoke() != true) return;
        if (input is InputEventKey key)
        {
            if (key.Keycode == Key.Escape)
            {
                GetViewport().SetInputAsHandled();
                if (key.Pressed && !key.Echo) CloseOwnPanel?.Invoke();
                return;
            }
            // Only the current map search may receive printable/editing keys. Unhandled keys
            // are still stopped below; function keys and gameplay shortcuts outside it stay blocked.
            if (TextEditing?.Invoke() == true && !key.AltPressed && !key.MetaPressed &&
                ((!key.CtrlPressed && (key.Unicode >= 32 || key.Keycode is Key.Backspace or Key.Delete)) ||
                 (key.CtrlPressed && key.Keycode is Key.A or Key.C or Key.V or Key.X))) return;
            // Keep native focus, button activation and scrolling available to GUI.
            if (key.Keycode is Key.Tab or Key.Enter or Key.KpEnter or Key.Space or
                Key.Up or Key.Down or Key.Left or Key.Right or Key.Pageup or Key.Pagedown or Key.Home or Key.End)
                return;
            GetViewport().SetInputAsHandled();
        }
        else if (input is InputEventJoypadButton or InputEventJoypadMotion or InputEventAction or InputEventShortcut)
            GetViewport().SetInputAsHandled();
    }
    public override void _UnhandledKeyInput(InputEvent input)
    { if (IsCurrent?.Invoke() == true) GetViewport().SetInputAsHandled(); }
    public override void _UnhandledInput(InputEvent input)
    { if (IsCurrent?.Invoke() == true) GetViewport().SetInputAsHandled(); }
}
