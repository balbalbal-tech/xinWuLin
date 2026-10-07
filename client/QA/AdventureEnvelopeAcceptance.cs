using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class AdventureEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true, AdventureProbeEnabled = true }; AddChild(main);
            await main.RunAdventureEnvelopeAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("ADVENTURE_ENVELOPE_FAILED " + error); GetTree().Quit(1); }
    }
}
