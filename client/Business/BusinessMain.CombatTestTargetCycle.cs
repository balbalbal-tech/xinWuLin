using Godot;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool CombatTestTargetCycleInput(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.T,
                CtrlPressed:false,AltPressed:false,MetaPressed:false} key||
            !CombatTestOwner||!AdventureGameplayReady||!CombatTestUiAlive||
            _ui.Page!="adventure"||_ui.ModalOpen||_ui.TextFocused||!GetWindow().HasFocus()||
            _combatTestState is not{Map:105,Hp:>0}||CombatTestMutationPending||
            CombatTestForeignMutation||!CombatTestSnapshotCurrent(out _)||
            _combatTestStateViewEpoch!=_adventure.LoadEpoch)return false;
        if(!_adventure.TryCycleCombatTestTarget(key.ShiftPressed,out var target)||
            !CombatTestTargetCurrent(target,out var monster))
        {_ui.SetAdventureNotice("当前画面内没有可选择的已确认存活怪物。");return true;}
        if(!_adventure.SelectCombatTestTarget(target))return true;
        // Selection cannot cancel an already-sent cast or server-accepted walk.
        // Do not call SelectOrAttack: repeated cycling is never a double-click attack.
        ClearCombatTestTargetInput();CancelCombatTestClickAttack("explicit_target_cycle");
        _ui.SetAdventureNotice("已选中"+monster.Name+"；T / Shift+T 切换目标，1–9 使用已绑定技能。仅选中，不会自动攻击。");
        return true;
    }
}
