using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class HeadgearUseLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try { var main = new BusinessMain(); AddChild(main); await main.RunHeadgearUseLiveAcceptance(); GetTree().Quit(); }
        catch (Exception error) { GD.PushError("HEADGEAR_UI_FAIL " + error); GetTree().Quit(1); }
    }
}
