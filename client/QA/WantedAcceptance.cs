using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Uses the real retained login/character/NPC UI. Exact original UI/font assets
// must be restored first; there is intentionally no substitute asset fallback.
public partial class WantedAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            WantedOriginalUiPrerequisites.Verify();
            var main = new BusinessMain(); AddChild(main);
            await main.RunWantedBoundaryAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("WANTED_BOUNDARY_FAILED " + error);
            GetTree().Quit(1);
        }
    }
}
