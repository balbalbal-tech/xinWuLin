using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

public partial class WantedTurnInEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedTurnInBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_TURNIN_ENVELOPE_FAILED " + error); GetTree().Quit(1); }
    }
}
