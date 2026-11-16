using Godot;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool _mobileCombatWindowFocused = true, _mobileCombatApplicationFocused = true;
    private bool MobileCombatWindowFocused => _mobileCombatWindowFocused && _mobileCombatApplicationFocused;

    public override void _Notification(int what)
    {
        // Window and application focus are independent. One focus-in must not
        // reopen input while the other surface is still unfocused.
        switch ((long)what)
        {
            case NotificationWMWindowFocusOut: _mobileCombatWindowFocused = false; break;
            case NotificationApplicationFocusOut: _mobileCombatApplicationFocused = false; break;
            case NotificationWMWindowFocusIn: _mobileCombatWindowFocused = true; return;
            case NotificationApplicationFocusIn: _mobileCombatApplicationFocused = true; return;
            default: return;
        }
        // Retire only unsent local intent. Do not clear the user's selection,
        // issue a stop/cast, or cancel/replay a server-owned pending request.
        StopPracticeRepeat(); // Focus-in never recreates this explicitly enabled local intent.
        CancelMobileCombatGesture();
        CancelMobileCombatCorpsePick();
        CancelMobileTumoGesture();
        StopOrdinaryCraftingQueue("输入焦点离开，后续已停止");
    }

    private void RetireUnavailableMobileCombatInput()
    {
        // UI/focus/life/owner changes can occur without an InputEvent. Forget a
        // held press as well as a queued release while blocked, so closing UI
        // or returning to the map cannot turn that old press into an attack.
        if (!MobileCombatInputReady)
        { CancelMobileCombatGesture(); CancelMobileCombatCorpsePick(); }
        if (!MobileTumoInputReady) CancelMobileTumoGesture();
    }
}
