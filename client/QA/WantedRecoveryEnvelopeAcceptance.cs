using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedRecoveryEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedRecoveryBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_RECOVERY_ENVELOPE_FAILED " + error); GetTree().Quit(1); }
    }
}
