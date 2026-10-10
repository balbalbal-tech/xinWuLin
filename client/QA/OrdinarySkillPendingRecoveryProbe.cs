using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinarySkillPendingRecoveryProbe:Node
{
    public override async void _Ready()
    {
        try
        {
            var main=new BusinessMain{AdventureProbeEnabled=true};AddChild(main);
            await main.RunOrdinarySkillPendingRecoveryProbe();GetTree().Quit(0);
        }
        catch(Exception error){GD.PrintErr("SKILL_PENDING_RECOVERY_FAILED "+error);GetTree().Quit(1);}
    }
}
