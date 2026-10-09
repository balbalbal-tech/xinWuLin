using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class Quest283LiveProbe:Node
{
 public override async void _Ready()
 {
  BusinessMain? main=null;
  try{main=new BusinessMain();AddChild(main);await main.RunQuest283LiveProbe();GetTree().Quit(0);}
  catch(Exception e){main?.ReportQuest283LiveFailure(e);GD.PrintErr("QUEST283_LIVE_FAILED "+e);GetTree().Quit(1);}
 }
}
