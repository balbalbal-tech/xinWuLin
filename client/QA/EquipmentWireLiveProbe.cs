using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class EquipmentWireLiveProbe : Node
{
    public override async void _Ready()
    {
        var main=new BusinessMain();AddChild(main);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await main.RunEquipmentWireLiveProbe();
    }
}
