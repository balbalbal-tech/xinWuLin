using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinaryCombatLifeProbe:Node
{
    public override async void _Ready()
    {
        try
        {
            bool native=OS.GetEnvironment("COMBAT_LIFE_NATIVE")=="1";
            var main=new BusinessMain{WantedEnvelopeProbeOnly=!native,AdventureProbeEnabled=true};AddChild(main);
            await main.RunOrdinaryCombatLifeProbe(native);GetTree().Quit(0);
        }
        catch(Exception error){GD.PrintErr("COMBAT_LIFE_MAIN_FAILED "+error);GetTree().Quit(1);}
    }
}
