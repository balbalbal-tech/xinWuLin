using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Exact production BusinessMain and GameConnection, with presentation explicitly
// suppressed. This scene loads no replacement UI, font, source asset or model.
public partial class WantedEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("WANTED_ENVELOPE_FAILED " + error);
            GetTree().Quit(1);
        }
    }
}
