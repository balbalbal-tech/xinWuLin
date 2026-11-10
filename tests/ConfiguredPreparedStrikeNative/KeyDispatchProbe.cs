using Godot;
using Jianxia2.Client.Business;
public partial class KeyDispatchProbe:Node
{
 private int checks;private NewConfiguredWorldMain? main;
 private void Check(bool ok,string text){if(!ok)throw new Exception(text);GD.Print($"PASS {++checks} {text}");}
 private async Task Push(Key key,bool pressed=true,bool echo=false,bool ctrl=false,bool alt=false,bool shift=false,bool meta=false)
 {GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=key==Key.Key2?'2':key==Key.Key3?'3':0u,Pressed=pressed,Echo=echo,CtrlPressed=ctrl,AltPressed=alt,ShiftPressed=shift,MetaPressed=meta});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private async Task<NewConfiguredWorldMain> Fresh()
 {if(main is not null){RemoveChild(main);main.QueueFree();}main=new();AddChild(main);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);main.Initialize();return main;}
 public override async void _Ready()
 {
  try
  {
   var box=new VBoxContainer{Position=new(5,40),Size=new(300,260)};AddChild(box);
   var line=new LineEdit{CustomMinimumSize=new(260,35)};var text=new TextEdit{CustomMinimumSize=new(260,80)};var button=new Button{Text="focus owner",CustomMinimumSize=new(260,35)};box.AddChild(line);box.AddChild(text);box.AddChild(button);
   var m=await Fresh();Check(m.Writes==1&&m.CombatReady,"actual Open/Accept methods with explicit peripheral auth and transport spies");
   foreach(Key key in new[]{Key.Key2,Key.Key3})
   {
    int before=m.Writes;m.Enabled(false);await Push(key);Check(m.Writes==before,"default-disabled key sends nothing");m.Enabled(true);
    await Push(key,pressed:false);Check(m.Writes==before,"key release sends nothing");await Push(key,echo:true);Check(m.Writes==before,"echo sends nothing");
    await Push(key,ctrl:true);await Push(key,alt:true);await Push(key,shift:true);await Push(key,meta:true);Check(m.Writes==before,"four modifiers send nothing");
    line.GrabFocus();string old=line.Text;await Push(key);Check(m.Writes==before&&line.Text==old+(key==Key.Key2?"2":"3"),"real LineEdit consumes digit without prepared send");line.ReleaseFocus();
    text.GrabFocus();old=text.Text;await Push(key);Check(m.Writes==before&&text.Text==old+(key==Key.Key2?"2":"3"),"real TextEdit consumes digit without prepared send");text.ReleaseFocus();
    button.GrabFocus();await Push(key);Check(m.Writes==before&&GetViewport().GuiGetFocusOwner()==button,"real Button focus owns input");button.ReleaseFocus();
    m.Modal(true);await Push(key);Check(m.Writes==before,"aggregate modal gate sends nothing");m.Modal(false);
    m.Menu(true);await Push(key);Check(m.Writes==before,"navigation popup gate sends nothing");m.Menu(false);
   }
   int start=m.Writes;m.Selected(false);await Push(Key.Key2);Check(m.Writes==start,"no selected target sends nothing");m.Selected(true);
   m.Moving(true);await Push(Key.Key2);Check(m.Writes==start,"actual basic gate blocks movement");m.Moving(false);
   m.NpcPending(true);await Push(Key.Key2);Check(m.Writes==start,"actual basic gate blocks pending NPC");m.NpcPending(false);
   m.Pose(false);await Push(Key.Key2);Check(m.Writes==start,"missing current pose sends nothing");m.Pose(true);
   m.Alive(false);await Push(Key.Key2);Check(m.Writes==start,"dead owner sends nothing");m.Alive(true);
   m.World(false);await Push(Key.Key2);Check(m.Writes==start,"not admitted world sends nothing");m.World(true);
   await Push(Key.Key3);Check(m.Writes==start,"cancel without preparation sends nothing");
   await Push(Key.Key2);Check(m.Writes==start+1&&m.Pending&&m.CancelledIntent==1,"real engine2 reserves ordinary attack and invokes actual SendPrepared once");
   await Push(Key.Key2);await Push(Key.Key3);Check(m.Writes==start+1&&m.Pending,"pending acknowledgement rejects duplicate prepare and early cancel");
   m.ConfirmPreparing();await Push(Key.Key3);Check(m.Writes==start+2&&m.Pending,"engine3 sends real cancellation request but retains ordinary lock");await Push(Key.Key3);Check(m.Writes==start+2,"repeated3 while awaiting cancel cannot resend");m.ConfirmCancel();Check(m.CombatReady&&!m.Pending,"actual AcceptPreparedStrike exact Cancelled releases actual ordinary reservation");
   await Push(Key.Key2);m.ConfirmPreparing();m.ConfirmCommitted();Check(m.Results==1&&m.Pending&&!m.CombatReady,"actual AcceptPreparedStrike forwards committed to actual ordinary state");m.CommitHealth();Check(m.CombatReady&&!m.Pending,"full matching actual health releases committed lock");
   foreach(string kind in new[]{"transport","local","receive","life","epoch","map"})
   {m=await Fresh();int old=m.Writes;m.ReplaceOwner(kind);await Push(Key.Key2);await Push(Key.Key3);Check(m.Writes==old,"changed "+kind+" owner cannot send through old negotiation");}
   m=await Fresh();await Push(Key.Key2);m.ConfirmPreparing();m.UnknownOutcome();int held=m.Writes;await Push(Key.Key2);await Push(Key.Key3);Check(m.Writes==held&&m.Unknown&&m.Pending,"unknown blocks both keys and preserves ordinary reservation");m.Retire();Check(m.Pending,"actual retire does not pretend pending ordinary attack was cancelled");await Push(Key.Key2);Check(m.Writes==held,"retired owner cannot send");
   m=await Fresh();m.UnconfirmedWrite();await Push(Key.Key2);Check(m.Failed==1&&m.Unknown&&m.Pending,"actual async SendPrepared failure remains unknown and invokes fail spy");
   m=await Fresh();await Push(Key.Key2);m.TickAt(31);Check(m.Failed==1&&m.Unknown&&m.Pending,"actual timeout Tick does not auto retry or unlock");
   int unrelated=m.Writes;await Push(Key.Key1);await Push(Key.T);await Push(Key.Escape);Check(m.Writes==unrelated,"unrelated old shortcuts not hijacked by prepared handler");
   GD.Print($"PASS {checks} native prepared input/partial lifecycle checks; actual whole frozen partial, real states, peripheral auth/transport spies; not complete Main or TCP");GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
