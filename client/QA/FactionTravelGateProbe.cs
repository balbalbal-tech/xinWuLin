using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class FactionTravelGateProbe : Node
{
    public override void _Ready()
    {
        try { var main=new BusinessMain {WantedEnvelopeProbeOnly=true,AdventureProbeEnabled=true}; AddChild(main); main.RunFactionTravelGateProbe(); GetTree().Quit(0); }
        catch(Exception e){GD.PrintErr("FACTION_TRAVEL_GATE_FAILED "+e);GetTree().Quit(1);}
    }
}
