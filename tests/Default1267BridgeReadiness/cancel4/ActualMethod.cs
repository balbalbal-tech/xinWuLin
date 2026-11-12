namespace Probe;
public partial class Subject {
    private bool HandleCancelBasicAttackShortcut(InputEvent input)
    {
        if(presentation is not{} view)return false;
        if(options?.All31CombatEnabled!=true||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape} key||
            key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||BasicAttackTextFocused||BasicAttackModalOpen)return false;
        CancelClickAttack();ClearBasicAttackSelection();view.SelectNewCombatTarget(0);
        status.Text="NEW 已取消攻击选择；已发送的攻击和步行仍由服务器处理";
        GetViewport().SetInputAsHandled();return true;
    }
}
