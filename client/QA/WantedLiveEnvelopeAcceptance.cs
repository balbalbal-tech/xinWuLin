using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Real BusinessHost transport with original BusinessMain controller. No packet
// injection and no source/UI/model claim: presentation is explicitly suppressed.
public partial class WantedLiveEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedLiveEnvelopeAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("WANTED_LIVE_ENVELOPE_FAILED " + error.GetType().Name);
            GetTree().Quit(1);
        }
    }
}
