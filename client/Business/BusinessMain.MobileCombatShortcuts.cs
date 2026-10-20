using Godot;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool MobileCombatShortcutInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false } key) return false;
        if (key.Keycode == Key.Escape && _ui.MobileCombatSkillsOpen)
        { _ui.CloseMobileCombatSkills(); GetViewport().SetInputAsHandled(); return true; }
        if (!MobileCombatWindowFocused || _ui.TextFocused || key.AltPressed || key.CtrlPressed || key.MetaPressed || key.ShiftPressed || !MobileCombatOwnerCurrent(_mobile)) return false;
        if (key.Keycode == Key.K)
        {
            CancelMobileCombatGesture();
            if (!_ui.ToggleMobileCombatSkills()) return false;
            GetViewport().SetInputAsHandled(); return true;
        }
        if (_ui.ModalOpen) return false;
        int slot = key.Keycode switch { Key.Key1 => 0, Key.Key2 => 1, Key.Key3 => 2, Key.Key4 => 3, Key.Key5 => 4, Key.Key6 => 5, _ => -1 };
        if (slot < 0 || !_ui.HandleMobileCombatShortcut(slot)) return false;
        GetViewport().SetInputAsHandled(); return true;
    }
}
