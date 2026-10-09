using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class NpcPathOwnershipProbe:Node
{
 public override async void _Ready()
 {
  try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true};AddChild(main);main.SetProcess(false);await main.RunNpcPathOwnershipBoundary();GetTree().Quit();}
  catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
}
