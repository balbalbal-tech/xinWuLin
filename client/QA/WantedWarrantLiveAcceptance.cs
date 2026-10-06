using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedWarrantLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            if (OS.GetEnvironment("WANTED_WARRANT_RENDER") == "1") DisplayServer.WindowSetTitle("Jianxia2 Wanted Warrant Live QA");
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true, WantedCombatRenderProbe = OS.GetEnvironment("WANTED_WARRANT_RENDER") == "1" }; AddChild(main);
            await main.RunWantedWarrantLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_WARRANT_LIVE_FAILED " + error.GetType().Name + ": " + error.Message); GetTree().Quit(1); }
    }
}
