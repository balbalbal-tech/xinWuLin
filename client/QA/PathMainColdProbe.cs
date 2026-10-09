using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class PathMainColdProbe:Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try{main=new BusinessMain{PathMovementEnabledForQa=true};AddChild(main);await main.RunPathMainColdAcceptance();GetTree().Quit();}
        catch(Exception e){GD.PushError(e.ToString());string output=OS.GetEnvironment("PATH_MAIN_COLD_OUTPUT");if(output.Length>0)File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());GetTree().Quit(1);}
    }
}
