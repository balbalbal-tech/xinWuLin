using Jianxia2.Client.Business;

BusinessMain.Run();

// A headless routing harness: production lifecycle code is linked unchanged.
// Readiness and existing cancel operations are narrow seams, not a network or
// Godot input simulation. Actual client compilation checks engine integration.
namespace Godot
{
    public class Node
    {
        public const long NotificationWMWindowFocusIn = 1004, NotificationWMWindowFocusOut = 1005,
            NotificationApplicationFocusIn = 2016, NotificationApplicationFocusOut = 2017;
        public virtual void _Notification(int what) { }
    }
}
namespace Jianxia2.Client.Business
{
    public partial class BusinessMain : Godot.Node
    {
        private bool _ownerReady = true, _modal, _text, _lifeBlocked;
        private bool MobileCombatInputReady => MobileCombatWindowFocused && _ownerReady && !_modal && !_text;
        private bool MobileTumoInputReady => MobileCombatWindowFocused && _ownerReady && !_modal && !_text && !_lifeBlocked;
        private object? _press, _release, _cycle, _corpse, _rootPress, _rootRelease;
        private readonly object _selection = new(), _acceptedNetworkRoot = new();
        private int _cancellations;
        private void CancelMobileCombatGesture() { _press = _release = _cycle = null; _cancellations++; }
        private void CancelMobileCombatCorpsePick() { _corpse = null; _cancellations++; }
        private void CancelMobileTumoGesture() { _rootPress = _rootRelease = null; _cancellations++; }
        private void Arm() { _press = new(); _release = new(); _cycle = new(); _corpse = new(); _rootPress = new(); _rootRelease = new(); }
        private bool Retired => _press is null && _release is null && _cycle is null && _corpse is null && _rootPress is null && _rootRelease is null;
        private static int _checks;
        private static void Check(bool condition, string message)
        { if (!condition) throw new Exception(message); _checks++; }
        internal static void Run()
        {
            var b = new BusinessMain();
            object selection = b._selection, accepted = b._acceptedNetworkRoot;
            b.Arm(); b._Notification((int)NotificationWMWindowFocusOut);
            Check(b.Retired, "Window focus loss must retire every unsent combat intent");
            Check(!b.MobileCombatInputReady && !b.MobileTumoInputReady, "No background combat input");
            b._Notification((int)NotificationApplicationFocusOut);
            b._Notification((int)NotificationWMWindowFocusIn);
            Check(!b.MobileCombatWindowFocused, "Window focus-in must not override application focus-out");
            b._Notification((int)NotificationApplicationFocusIn);
            Check(b.MobileCombatWindowFocused && b.Retired, "Focus return must not resurrect intent");
            b._Notification((int)NotificationWMWindowFocusOut);
            b._Notification((int)NotificationApplicationFocusIn);
            Check(!b.MobileCombatWindowFocused, "Application focus-in must not override window focus-out");
            b._Notification((int)NotificationWMWindowFocusIn);
            b.Arm(); b._Notification(42);
            Check(!b.Retired && b.MobileCombatWindowFocused, "Unrelated notifications must not cancel gameplay");
            int count = b._cancellations; b.RetireUnavailableMobileCombatInput();
            Check(count == b._cancellations && !b.Retired, "Ready physics pass preserves a fresh click");
            b._modal = true; b.RetireUnavailableMobileCombatInput();
            Check(b.Retired, "Modal opening without input must cancel held and queued gestures");
            b._modal = false; b.RetireUnavailableMobileCombatInput();
            Check(b.Retired, "Modal close does not revive old gestures");
            b.Arm(); b._text = true; b.RetireUnavailableMobileCombatInput();
            Check(b.Retired, "Text focus without input must cancel");
            b._text = false; b.Arm(); b._ownerReady = false; b.RetireUnavailableMobileCombatInput();
            Check(b.Retired, "Unavailable map owner must cancel");
            b._ownerReady = true; b.RetireUnavailableMobileCombatInput();
            Check(b.Retired, "Map recovery must require a fresh input");
            b.Arm(); b._lifeBlocked = true; b.RetireUnavailableMobileCombatInput();
            Check(b._rootPress is null && b._rootRelease is null, "Blocked root life must retire root gestures");
            Check(ReferenceEquals(selection, b._selection) && ReferenceEquals(accepted, b._acceptedNetworkRoot),
                "Focus/UI cancellation must preserve selection and accepted root");
            b._lifeBlocked = false; b.Arm(); b.RetireUnavailableMobileCombatInput();
            Check(!b.Retired, "Fresh explicit input is allowed after recovery");
            Console.WriteLine($"PASS MobileCombatInputLifecycle {_checks} checks (linked production lifecycle; readiness/cancel seams)");
        }
    }
}
