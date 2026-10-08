using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class NoviceHuntingDiagnostic:Node
{
 public override async void _Ready(){try{var main=new BusinessMain();AddChild(main);await main.RunNoviceHuntingDiagnostic();GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
