using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinarySkillQuest283InteractionProbe:Node
{
    public override async void _Ready()
    {
        try
        {
            var main=new BusinessMain{AdventureProbeEnabled=true};AddChild(main);
            await main.RunOrdinarySkillQuest283InteractionProbe();GetTree().Quit(0);
        }
        catch(Exception error){GD.PrintErr("SKILL_QUEST283_INTERACTION_FAILED "+error);GetTree().Quit(1);}
    }
}
