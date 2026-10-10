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
        if(Page!="adventure"||TextFocused||input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}||!CombatTestSkillsOpen)return false;
        if(_combatTestChoice is{} choice&&GodotObject.IsInstanceValid(choice)&&choice.Visible)choice.Visible=false;
        else CloseModal();
        return true;
    }
}
