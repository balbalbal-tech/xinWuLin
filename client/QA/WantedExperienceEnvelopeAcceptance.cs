using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

public partial class WantedExperienceEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedExperienceBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_EXPERIENCE_ENVELOPE_FAILED " + error); GetTree().Quit(1); }
    }
}
