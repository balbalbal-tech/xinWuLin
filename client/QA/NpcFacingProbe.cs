using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class NpcFacingProbe : Node
{
    public override async void _Ready()
    {
        try
        {
            var main = new BusinessMain { WantedEnvelopeProbeOnly = false }; AddChild(main); main.SetProcess(false);
            await main.RunNpcFacingAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("NPC_FACING_FAILED " + error); GetTree().Quit(1); }
    }
}
