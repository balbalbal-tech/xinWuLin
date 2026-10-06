using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedExperienceLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            if (OS.GetEnvironment("WANTED_EXPERIENCE_RENDER") == "1") DisplayServer.WindowSetTitle("Jianxia2 Wanted Experience Live QA");
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true, WantedCombatRenderProbe = OS.GetEnvironment("WANTED_EXPERIENCE_RENDER") == "1" }; AddChild(main);
            await main.RunWantedExperienceLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_EXPERIENCE_LIVE_FAILED " + error.GetType().Name + ": " + error.Message); GetTree().Quit(1); }
    }
}
