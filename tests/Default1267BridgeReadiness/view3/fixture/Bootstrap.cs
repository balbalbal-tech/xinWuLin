using Godot;
using System;
using System.Runtime.CompilerServices;
public partial class Bootstrap : Node
{
 public override async void _Ready()
 {
  try { SuccessorIdentity.CheckAndRecord(OS.GetCmdlineUserArgs()); await StartProbe(); GetTree().Quit(0); }
  catch(Exception e) { GD.PrintErr("TRAINING_READOUT_AGREEMENT_FAILURE: "+e.GetType().Name+": "+e.Message); GetTree().Quit(1); }
 }
 [MethodImpl(MethodImplOptions.NoInlining)]
 private async System.Threading.Tasks.Task StartProbe() { var p=new TrainingReadoutAgreementProbe(); AddChild(p); await p.RunVerified(); }
}
