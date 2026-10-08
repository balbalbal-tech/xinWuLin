using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Real production GameConnection session and actual rendered frames. No injected packets.
public partial class ActiveSkillLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try {main=new BusinessMain();AddChild(main);await main.RunActiveSkillLiveAcceptance();GetTree().Quit(0);}
        catch(Exception error){main?.WriteActiveSkillLiveFailure(error);GD.PrintErr("ACTIVE_SKILL_LIVE_FAILED "+error);GetTree().Quit(1);}
    }
}
