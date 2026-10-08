using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class LifeSkillLearningLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain(); AddChild(main);
            await main.RunLifeSkillLearningLiveAcceptance();
            main.QueueFree();
            for (int i = 0; i < 8; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("LIFE_SKILL_LEARNING_LIVE_FAILED " + error); GetTree().Quit(1); }
    }
}
