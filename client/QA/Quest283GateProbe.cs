using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class Quest283GateProbe : Node
{
    public override async void _Ready()
    {
        try { var main = new BusinessMain { WantedEnvelopeProbeOnly=true,AdventureProbeEnabled=true }; AddChild(main); await main.RunQuest283GateProbe(); GetTree().Quit(0); }
        catch(Exception error) { GD.PrintErr("QUEST283_GATE_FAILED " + error); GetTree().Quit(1); }
    }
}
