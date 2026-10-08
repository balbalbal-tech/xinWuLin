using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class RoleBagPreviewLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try { var main = new BusinessMain(); AddChild(main); await main.RunRoleBagPreviewLiveAcceptance(); GetTree().Quit(); }
        catch (Exception e) { GD.PushError("ROLE_BAG_LIVE_FAIL " + e); GetTree().Quit(1); }
    }
}
