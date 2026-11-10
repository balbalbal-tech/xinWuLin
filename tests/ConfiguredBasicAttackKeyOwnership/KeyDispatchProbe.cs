using Godot;
using Jianxia2.Client.Business;
public partial class KeyDispatchProbe:Node
{
 int checks; void Check(bool b,string n){checks++;if(!b)throw new InvalidOperationException(n);}
 async Task Push(Key k,bool pressed=true,bool echo=false,bool ctrl=false,bool alt=false,bool shift=false,bool meta=false)
 {GetViewport().PushInput(new InputEventKey{Keycode=k,PhysicalKeycode=k,Unicode=k==Key.Key1?(uint)'1':0,Pressed=pressed,Echo=echo,CtrlPressed=ctrl,AltPressed=alt,ShiftPressed=shift,MetaPressed=meta});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready(){try{
 var main=new NewConfiguredWorldMain();AddChild(main);
 var panel=new VBoxContainer{Position=new(2,2),Size=new(240,180)};AddChild(panel);var button=new Button{Text="menu",CustomMinimumSize=new(220,36)};var edit=new LineEdit{CustomMinimumSize=new(220,36)};var list=new ItemList{CustomMinimumSize=new(220,64)};list.AddItem("target unrelated");panel.AddChild(button);panel.AddChild(edit);panel.AddChild(list);
 await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 Check(GetViewport().GuiGetFocusOwner() is null,"initial focus absent");
 await Push(Key.Key1);Check(main.Attempts==1&&main.Handled==1,"ordinary 1 routed once");
 await Push(Key.Kp1);Check(main.Attempts==2&&main.Handled==2,"keypad 1 routed once");
 foreach(var key in new[]{Key.Key1,Key.Kp1}){
 int before=main.Attempts;await Push(key,false);Check(main.Attempts==before,"release ignored");await Push(key,echo:true);Check(main.Attempts==before,"repeat ignored");
 await Push(key,ctrl:true);Check(main.Attempts==before,"ctrl ignored");await Push(key,alt:true);Check(main.Attempts==before,"alt ignored");await Push(key,shift:true);Check(main.Attempts==before,"shift ignored");await Push(key,meta:true);Check(main.Attempts==before,"meta ignored");
 button.GrabFocus();await Push(key);Check(main.Attempts==before&&GetViewport().GuiGetFocusOwner()==button,"button retains focus and no attack");
 list.GrabFocus();await Push(key);Check(main.Attempts==before&&GetViewport().GuiGetFocusOwner()==list,"list retains focus and no attack");
 edit.GrabFocus();string text=edit.Text;await Push(key);Check(main.Attempts==before,"text input no attack");if(key==Key.Key1)Check(edit.Text==text+"1","real LineEdit receives digit");edit.ReleaseFocus();
 main.Modal(true);await Push(key);Check(main.Attempts==before,"modal no attack");main.Modal(false);
 main.Menu(true);await Push(key);Check(main.Attempts==before,"navigation menu no attack");main.Menu(false);
 main.Enabled(false);await Push(key);Check(main.Attempts==before,"disabled feature no attack");main.Enabled(true);
 await Push(key);Check(main.Attempts==before+1,"fresh explicit press after close works");}
 int n=main.Attempts;await Push(Key.Q);await Push(Key.T);Check(main.Attempts==n,"unrelated keys pass through");Check(main.Handled==main.Attempts,"rejected keys not consumed by attack handler");
 GD.Print($"PASS {checks} native ordinary attack key ownership checks; exact candidate handler and gate, fixture attack collaborator; not full Main or network");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
