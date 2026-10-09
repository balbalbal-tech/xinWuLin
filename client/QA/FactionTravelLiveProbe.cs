using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class FactionTravelLiveProbe : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try { main=new BusinessMain();AddChild(main);await main.RunFactionTravelLiveProbe();GetTree().Quit(0); }
        catch(Exception e){main?.WriteFactionTravelLiveFailure(e);GD.PrintErr("FACTION_TRAVEL_LIVE_FAILED "+e.GetType().Name+":"+e.Message);GetTree().Quit(1);}
    }
}
