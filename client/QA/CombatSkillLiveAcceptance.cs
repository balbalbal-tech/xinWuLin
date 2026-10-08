using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
// Rendered real-host session for CUA-operated buttons. Automatic setup only uses
// private throwaway fixture credentials and ordinary production auth/selection.
public partial class CombatSkillLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try { var main=new BusinessMain();AddChild(main);await main.StartCombatSkillVisualSession(); }
        catch(Exception e){GD.PrintErr("COMBAT_VISUAL_SETUP_FAILED "+e.GetType().Name+": "+e.Message);GetTree().Quit(1);}
    }
}
