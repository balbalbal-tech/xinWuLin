using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class ConnectionKeepaliveProbe : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try { main=new();AddChild(main);await main.RunConnectionKeepaliveProbe();GetTree().Quit(0); }
        catch(Exception error) { main?.WriteConnectionKeepaliveProbeFailure(error);GD.PrintErr("CONNECTION_KEEPALIVE_PROBE_FAILED "+error.GetType().Name+":"+error.Message);GetTree().Quit(1); }
    }
}
