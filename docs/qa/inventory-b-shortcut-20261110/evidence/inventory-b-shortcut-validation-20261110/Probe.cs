using Godot;
using Jianxia2.Client.Business;
public partial class Probe:Node
{
 int checks;
 void Check(bool yes,string why){if(!yes)throw new Exception(why);GD.Print($"PASS {++checks} {why}");}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Tap(bool ctrl=false)
 {GetViewport().PushInput(new InputEventKey{Keycode=Key.B,PhysicalKeycode=Key.B,Unicode='b',Pressed=true,CtrlPressed=ctrl},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.B,PhysicalKeycode=Key.B,Unicode='b',Pressed=false,CtrlPressed=ctrl},true);await Frames();}
 public override async void _Ready(){try{await Run();GetTree().Quit(0);}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
 async Task Run()
 {
  SourceIdentity.Verify();GetTree().Root.Size=new(800,600);
  bool Match(InputEvent e,bool ready=true,bool focus=false,bool menu=false)=>NewConfiguredInventoryShortcut.Matches(e,ready,focus,menu);
  using var b=new InputEventKey{Keycode=Key.B,Pressed=true};Check(Match(b),"plain pressed B admitted");
  using var release=new InputEventKey{Keycode=Key.B,Pressed=false};Check(!Match(release),"key release ignored");
  using var echo=new InputEventKey{Keycode=Key.B,Pressed=true,Echo=true};Check(!Match(echo),"repeat echo ignored");
  foreach(int modifier in Enumerable.Range(0,4))
  {using var key=new InputEventKey{Keycode=Key.B,Pressed=true,CtrlPressed=modifier==0,AltPressed=modifier==1,MetaPressed=modifier==2,ShiftPressed=modifier==3};Check(!Match(key),"modified B ignored "+modifier);}
  using var other=new InputEventKey{Keycode=Key.I,Pressed=true};using var mouse=new InputEventMouseButton{Pressed=true};
  Check(!Match(other)&&!Match(mouse),"other keys and pointer are not bag shortcut");
  Check(!Match(b,false)&&!Match(b,true,true)&&!Match(b,true,false,true),"entry unavailable any GUI focus or menu yields");
  var main=new NewConfiguredWorldMain();AddChild(main);
  var edit=new LineEdit{Position=new(30,30),Size=new(200,40)};AddChild(edit);edit.GrabFocus();edit.Edit();await Frames();await Tap();
  Check(main.Opens==0&&edit.Text.Contains('b'),"real focused text input keeps B without opening bag");
  edit.ReleaseFocus();edit.QueueFree();await Frames();
  var button=new Button{Text="focus",Position=new(30,30),Size=new(200,40)};AddChild(button);button.GrabFocus();await Frames();await Tap();
  Check(main.Opens==0,"non-text GUI focus also yields");button.ReleaseFocus();button.QueueFree();await Frames();
  await Tap();Check(main.Opens==1&&main.BagOpen,"real unhandled B invokes actual handler and existing-entry spy once");
  await Tap();Check(main.Opens==1,"already-open bag B does not reread or close");
  main.BagOpen=false;main.MenuOpen=true;await Tap();Check(main.Opens==1&&!main.BagOpen,"navigation menu yields");
  main.MenuOpen=false;main.EntryReady=false;await Tap();Check(main.Opens==1,"unavailable HUD yields");
  main.EntryReady=true;main.OwnerPresent=false;await Tap();Check(main.Opens==1,"missing concrete owner yields");
  main.OwnerPresent=true;await Tap(true);Check(main.Opens==1,"real Ctrl B does not invoke entry");
  await Tap();Check(main.Opens==2&&main.BagOpen,"restored valid entry remains usable");
  main.QueueFree();await Frames();GD.Print("BAG_SHORTCUT_NATIVE_PASS "+checks);
 }
}
