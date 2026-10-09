using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class PathNpcApproachLiveProbe:Node
{
 public override async void _Ready()
 {
  try{var main=new BusinessMain();AddChild(main);await main.RunPathNpcApproachLive();GetTree().Quit();}
  catch(Exception e){GD.PushError(e.ToString());string d=OS.GetEnvironment("PATH_NPC_OUTPUT");File.WriteAllText(Path.Combine(d,"failure.txt"),e.ToString());GetTree().Quit(1);}
 }
}
