using Godot;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool _combatTestCancelledEscapeHeld;
    // A local continuation only: never sends Stop, cancels a sent cast, or clears the selected target.
    private bool CancelPendingCombatTestAttackInput(InputEvent input)
    {
        if (input is InputEventKey { Keycode: Key.Escape } escape)
        {
            if (!escape.Pressed || !escape.Echo) _combatTestCancelledEscapeHeld = false;
            else if (_combatTestCancelledEscapeHeld)
            { GetViewport().SetInputAsHandled(); return true; }
        }
        if (input is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape,
                CtrlPressed: false, AltPressed: false, MetaPressed: false, ShiftPressed: false } ||
            !CombatTestUiAlive || _ui.Page != "adventure" || _ui.ModalOpen || _ui.TextFocused || !GetWindow().HasFocus() ||
            (!_combatTestClickAttack.PendingAttack && _combatTestSkillApproachOwner is null))
            return false;
        _combatTestCancelledEscapeHeld = true;
        CancelCombatTestClickAttack("explicit_escape_cancel");
        _ui.SetAdventureNotice("已取消尚未发出的攻击；已发送的移动或技能请求不受影响。");
        GetViewport().SetInputAsHandled();
        return true;
    }
}
