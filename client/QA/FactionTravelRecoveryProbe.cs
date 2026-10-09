using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class FactionTravelRecoveryProbe : Node
{
 public override async void _Ready(){BusinessMain? main=null;try{main=new();AddChild(main);await main.RunFactionTravelRecoveryProbe();GetTree().Quit(0);}catch(Exception e){main?.WriteFactionTravelLiveFailure(e);GD.PrintErr("FACTION_TRAVEL_RECOVERY_FAILED "+e.GetType().Name+":"+e.Message);GetTree().Quit(1);}}
}
