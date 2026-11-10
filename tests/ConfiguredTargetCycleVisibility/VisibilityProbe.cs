using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
public partial class VisibilityProbe:Node3D
{
 int checks;
 void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
 public override async void _Ready()
 {
  try
  {
   var camera=new Camera3D{Position=new(0,0,6),Current=true};AddChild(camera);camera.LookAt(Vector3.Zero);
   var presentation=new NewConfiguredWorldPresentation();AddChild(presentation);
   var actor=presentation.Seed(10,Vector3.Zero);
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(presentation.IsAll31CyclePickable(camera,10,1),"actual camera sees source mesh through actual existing picker");
   Check(!presentation.IsAll31CyclePickable(camera,10,2),"different supplied life excluded");
   Check(!presentation.IsAll31CyclePickable(camera,999,1),"not in admitted fixture registry");
   presentation.FixtureOwnerCurrent=false;Check(!presentation.IsAll31CyclePickable(camera,10,1),"retired fixture owner denied");presentation.FixtureOwnerCurrent=true;
   actor.Hide();Check(!presentation.IsAll31CyclePickable(camera,10,1),"hidden mesh not selected");actor.Show();
   actor.Dead=true;Check(!presentation.IsAll31CyclePickable(camera,10,1),"dead view not selected");actor.Dead=false;
   actor.Position=new(0,0,10);Check(!presentation.IsAll31CyclePickable(camera,10,1),"behind camera excluded");actor.Position=Vector3.Zero;
   actor.Position=new(100,0,0);Check(!presentation.IsAll31CyclePickable(camera,10,1),"outside actual frustum excluded");actor.Position=Vector3.Zero;
   var blocker=presentation.Seed(20,new(0,0,2),false);
   Check(!presentation.IsAll31CyclePickable(camera,20,1),"readonly actor never becomes target candidate");
   Check(!presentation.IsAll31CyclePickable(camera,10,1),"closer readonly source mesh wins existing pick and blocks candidate");
   blocker.Position=new(3,0,2);Check(presentation.IsAll31CyclePickable(camera,10,1),"moving obstruction restores existing source pick");
   actor.Scale=Vector3.Zero;Check(!presentation.IsAll31CyclePickable(camera,10,1),"singular source transform rejected");actor.Scale=Vector3.One;
   presentation.Hide();Check(!presentation.IsAll31CyclePickable(camera,10,1),"hidden presentation excluded");presentation.Show();
   actor.QueueFree();Check(!presentation.IsAll31CyclePickable(camera,10,1),"queued actor excluded");
   GD.Print($"PASS {checks} actual Godot Camera/source-mesh/picker candidate visibility checks; fixture registry/life context, not Main owner or keyboard feature");
   GetTree().Quit(0);
  }
  catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}
 }
}
