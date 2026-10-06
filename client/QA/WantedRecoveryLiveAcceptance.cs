using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedRecoveryLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true, WantedCombatRenderProbe = false }; AddChild(main);
            await main.RunWantedRecoveryLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_RECOVERY_LIVE_FAILED " + error.GetType().Name + ": " + error.Message); GetTree().Quit(1); }
    }
}
