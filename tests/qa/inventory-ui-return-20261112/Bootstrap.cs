using Godot;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

public partial class Bootstrap : Node
{
    public override void _Ready()
    {
        try
        {
            // A distinct method keeps Probe construction after all gates.
            SuccessorIdentity.CheckAndRecord(OS.GetCmdlineUserArgs());
            StartProbe();
        }
        catch (Exception e)
        {
            GD.PrintErr("SUCCESSOR_IDENTITY_FAILURE: " + e.GetType().Name + ": " + e.Message);
            GetTree().Quit(1);
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void StartProbe() => AddChild(new Probe());
}
