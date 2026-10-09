using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinaryCombatFeedbackProbe:Node
{
    public override async void _Ready()
    {
        try
        {
            var main=new BusinessMain{AdventureProbeEnabled=true};AddChild(main);
            await main.RunOrdinaryCombatFeedbackProbe();GetTree().Quit(0);
        }
        catch(Exception error){GD.PrintErr("SKILL_FEEDBACK_FAILED "+error);GetTree().Quit(1);}
    }
}
