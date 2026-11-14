using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // F5 and the original skill button still use OpenOrdinarySkills. This
    // presentation-only hook redirects that established route in test mode.
    public bool TryOpenCombatTestSkills()
    {
        if(Page!="adventure")return false;
        if(CombatTestSkillsOpen){CloseModal();return true;}
        if(!CombatTestSkillsAvailable)return false;
        ShowCombatTestSkills();return CombatTestSkillsOpen;
    }
    public bool CombatTestSkillsInput(InputEvent input)
    {
        if(Page!="adventure"||TextFocused||input is not InputEventKey{Pressed:true,Echo:false} key)return false;
        if(key.Keycode==Key.Escape&&CombatTestSkillsOpen)
        {
            if(_combatTestChoice is{} choice&&GodotObject.IsInstanceValid(choice)&&choice.Visible)choice.Visible=false;
            else CloseModal();
            return true;
        }
        if(key.CtrlPressed||key.AltPressed||key.ShiftPressed||key.MetaPressed)return false;
        int index=key.Keycode switch
        {Key.Key1=>0,Key.Key2=>1,Key.Key3=>2,Key.Key4=>3,Key.Key5=>4,Key.Key6=>5,Key.Key7=>6,Key.Key8=>7,Key.Key9=>8,_=>-1};
        if(index<0 || _combatTestHudOwner is not{} owner || _combatTestSlots[index] is not{} slot ||
            !CurrentCombatTestHudSlot(index,_combatTestHudEpoch,owner,slot))return false;
        long hudEpoch=_combatTestHudEpoch,bookEpoch=_combatTestSkillBook.Epoch;
        if(!DispatchCombatTestHudSlot(index,hudEpoch,owner,slot) &&
            CurrentCombatTestHudSlot(index,hudEpoch,owner,slot) && bookEpoch==_combatTestSkillBook.Epoch &&
            _combatTestSkillBook.Bindings[index] is{} binding &&
            !_combatTestSkillBook.Gate(binding.SkillId,binding.Level,CombatTestUiNow).CanCast)
            ShowCombatTestHudReason(index,true);
        return true; // The current HUD owns this key even if its existing cast gate rejects it.
    }
}
