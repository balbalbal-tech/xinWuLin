using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class WantedCombatEnvelopeAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(main);
            await main.RunWantedCombatBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_COMBAT_ENVELOPE_FAILED " + error); GetTree().Quit(1); }
    }
}
