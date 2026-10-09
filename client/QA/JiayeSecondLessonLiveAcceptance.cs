using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class JiayeSecondLessonLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try { main = new BusinessMain(); AddChild(main); await main.RunJiayeSecondLessonLiveAcceptance(); GetTree().Quit(0); }
        catch (Exception error) { main?.WriteJiayeSecondLessonFailure(error); GD.PrintErr("JIAYE_LIVE_FAILED " + error.GetType().Name); GetTree().Quit(1); }
    }
}
