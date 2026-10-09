using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class XuanmingLiveProbe : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try { main = new BusinessMain(); AddChild(main); await main.RunXuanmingLiveProbe(); GetTree().Quit(0); }
        catch (Exception e) { main?.WriteXuanmingLiveFailure(e); GD.PrintErr("XUANMING_LIVE_FAILED " + e.GetType().Name + ":" + e.Message); GetTree().Quit(1); }
    }
}
