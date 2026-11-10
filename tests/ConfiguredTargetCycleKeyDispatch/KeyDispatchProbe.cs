using Godot;
using Jianxia2.Client.Business;
public partial class KeyDispatchProbe:Node
{
 int checks;
 void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
 async Task Push(Key key,bool pressed=true,bool echo=false,bool ctrl=false,bool shift=false,bool alt=false,bool meta=false)
 {
  GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=key==Key.T?(uint)'t':0,Pressed=pressed,Echo=echo,CtrlPressed=ctrl,ShiftPressed=shift,AltPressed=alt,MetaPressed=meta});
  await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 }
 public override async void _Ready()
 {
  try
  {
   var main=new NewConfiguredWorldMain();AddChild(main);
   var panel=new VBoxContainer{Position=new(20,20),Size=new(240,100)};AddChild(panel);
   var button=new Button{Text="Existing UI",CustomMinimumSize=new(220,36)};var edit=new LineEdit{CustomMinimumSize=new(220,36)};panel.AddChild(button);panel.AddChild(edit);
   button.FocusNext=edit.GetPath();edit.FocusPrevious=button.GetPath();
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(GetViewport().GuiGetFocusOwner() is null,"fresh scene has no GUI focus without forcing release");int before=main.InputObservations;
   await Push(Key.T);
   Check(main.InputObservations>before,"actual original SourceMotion _Input received engine event");
   Check(main.UnhandledObservations>0&&main.CycleRequests==1,"T survived original _Input/GUI into real Unhandled dispatch");
   await Push(Key.T,false);Check(main.CycleRequests==1,"key release has no selection");
   await Push(Key.T,echo:true);Check(main.CycleRequests==1,"OS echo does not repeat");
   await Push(Key.T);Check(main.CycleRequests==2,"new explicit non-echo press is one new selection");
   await Push(Key.T,ctrl:true);await Push(Key.T,shift:true);await Push(Key.T,alt:true);await Push(Key.T,meta:true);
   Check(main.CycleRequests==2,"all modified combinations left untouched");
   button.GrabFocus();await Push(Key.T);Check(main.CycleRequests==2&&GetViewport().GuiGetFocusOwner()==button,"button keyboard focus owns T");
   await Push(Key.Tab);Check(main.CycleRequests==2&&GetViewport().GuiGetFocusOwner()==edit,"existing Tab GUI traversal preserved");
   string text=edit.Text;await Push(Key.T);Check(main.CycleRequests==2&&edit.Text==text+"t","LineEdit receives T text rather than selection");
   panel.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(GetViewport().GuiGetFocusOwner() is null,"retired UI naturally releases its own focus");main.CycleModal=true;await Push(Key.T);Check(main.CycleRequests==2,"modal blocks candidate");
   main.CycleModal=false;main.WorldReady=false;await Push(Key.T);Check(main.CycleRequests==2,"unready fixture world blocks candidate");
   main.WorldReady=true;await Push(Key.Q);Check(main.CycleRequests==2,"unrelated key not captured by candidate");
   Check(main.Sends==0,"fixture send spy unchanged; not real server proof");
   GD.Print($"PASS {checks} real Godot Input-GUI-Unhandled T candidate dispatch checks; actual SourceMotion _Input, fixture owner context, not default Main integration");
   GetTree().Quit(0);
  }
  catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}
 }
}
