using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class PathResyncPoseProbe:Node
{
 public override async void _Ready()
 {
  try{var main=new BusinessMain{PathMovementEnabledForQa=true};AddChild(main);await main.RunPathResyncPoseAcceptance();GetTree().Quit();}
  catch(Exception e){GD.PushError(e.ToString());string output=OS.GetEnvironment("PATH_RESYNC_OUTPUT");File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());GetTree().Quit(1);}
 }
}
