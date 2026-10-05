using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Explicit headless engine test scene. Scripted local transport tests UI race
// handling only; real authentication/business acceptance is a separate suite.
public partial class BusinessUiAcceptance : Node
{
    public override async void _Ready()
    {
        var main = new BusinessMain(); AddChild(main);
        try { await main.RunUiBoundaryAcceptance(); GetTree().Quit(0); }
        catch (Exception ex) { GD.PrintErr("BUSINESS_UI_ACCEPTANCE_FAILED: " + ex.Message); GetTree().Quit(1); }
    }
}
