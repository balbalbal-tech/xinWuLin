using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class NpcApproachProbe:Node
{
    public override async void _Ready(){try{SourceNpcApproachPlannerAcceptance.Run(ProjectSettings.GlobalizePath("res://assets/maps/10025_quanzhou/navigation.json.gz"),message=>GD.Print(message));var main=new BusinessMain{WantedEnvelopeProbeOnly=true};AddChild(main);main.SetProcess(false);await main.RunNpcApproachAcceptance();GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
