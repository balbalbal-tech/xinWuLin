using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedCombatLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            if (OS.GetEnvironment("WANTED_COMBAT_RENDER") == "1") DisplayServer.WindowSetTitle("Jianxia2 Wanted Combat Live QA");
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true, WantedCombatRenderProbe = OS.GetEnvironment("WANTED_COMBAT_RENDER") == "1" }; AddChild(main);
            await main.RunWantedCombatLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_COMBAT_LIVE_FAILED " + error.GetType().Name + ": " + error.Message); GetTree().Quit(1); }
    }
}
