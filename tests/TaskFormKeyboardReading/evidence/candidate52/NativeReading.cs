using Godot;
using Jianxia2.Client.UI;
public partial class NativeReading:Node
{
 sealed class Display:INewSourceTaskFormAdapter
 {
  public NewSourceTaskFormSnapshot? Current{get;set;}
  public int Requests,Dismissals;
  public bool IsCurrent(NewSourceTaskFormSnapshot s)=>ReferenceEquals(Current,s);
  public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot s)=>true;
  public void Request(NewSourceTaskFormSnapshot s,NewSourceTaskFormAction a){Requests++;}
  public void Dismiss(NewSourceTaskFormSnapshot s){Dismissals++;Current=null;}
 }
 int checks;void Check(bool ok,string text){if(!ok)throw new Exception(text);GD.Print($"PASS {++checks}: {text}");}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task KeyEvent(Key key,bool ctrl=false,bool echo=false){GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true,CtrlPressed=ctrl,Echo=echo});await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false,CtrlPressed=ctrl});await Frames();}
 public override async void _Ready()
 {
  try
  {
   Proof.Verify();var canvas=new CanvasLayer();AddChild(canvas);
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,600)})
   {
    GetTree().Root.Size=size;GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.ContentScaleSize=size;await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),$"actual viewport {size}");
    var adapter=new Display{Current=new(new object(),1,1205,"只读滚动夹具",string.Join("\n",Enumerable.Range(1,65).Select(i=>$"第{i}行：这是键盘阅读观察夹具；不代表服务端任务状态或原版对白。")),"不授予经验或奖励",null,null,false,false,false)};
    var view=new NewSourceTaskFormView();canvas.AddChild(view);view.Show(adapter);await Frames();
    var scroll=Nodes(view).OfType<SourceScrollRegion>().Single(x=>x.Name=="NewSourceTaskTextScroll");scroll.RefreshBounds();Check(scroll.Maximum>100,"actual long content scrollable");
    var close=Nodes(view).OfType<Button>().Single(x=>x.Name=="NewSourceTaskClose");close.GrabFocus();await Frames();Check(GetViewport().GuiGetFocusOwner()==close,"actual focused close button");
    float before=scroll.Offset;var point=scroll.GetGlobalRect().GetCenter();
    bool pointVisible=scroll.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(point);
    for(Node? ancestor=scroll;ancestor is not null;ancestor=ancestor.GetParent())if(ancestor is Control{ClipContents:true} clip)pointVisible&=clip.GetGlobalRect().HasPoint(point);
    Check(pointVisible,"wheel target center inside actual viewport and every clipping ancestor");
    GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point});GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.WheelDown,Pressed=true});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.WheelDown,Pressed=false});await Frames();Check(scroll.Offset>before,"native wheel changes offset as control");
    foreach(var key in new[]{Key.Pageup,Key.Pagedown,Key.Home,Key.End})
    {
     scroll.SetOffset(scroll.Maximum/2);close.GrabFocus();await Frames();float start=scroll.Offset;string focusBefore=GetViewport().GuiGetFocusOwner()?.Name.ToString()??"none";
     GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true});bool handled=GetViewport().IsInputHandled();await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false});await Frames();
     GD.Print($"OBSERVE {size} {key}: before={start} after={scroll.Offset} maximum={scroll.Maximum} focusBefore={focusBefore} focusAfter={GetViewport().GuiGetFocusOwner()?.Name.ToString()??"none"} handled={handled}");
     float page=Math.Max(1,scroll.Size.Y*.8f);float expected=key switch{Key.Home=>0,Key.End=>scroll.Maximum,Key.Pageup=>Math.Max(0,start-page),_=>Math.Min(scroll.Maximum,start+page)};
     Check(Math.Abs(scroll.Offset-expected)<.1f,$"{key} actual expected local reading offset");Check(handled,$"{key} handled by current focused TaskForm");Check(adapter.Requests==0&&adapter.Dismissals==0&&view.IsOpen,$"{key} does not operate or dismiss task");
    }
    scroll.SetOffset(scroll.Maximum/2);close.GrabFocus();await Frames();float midpoint=scroll.Offset;
    await KeyEvent(Key.Pagedown,ctrl:true);Check(scroll.Offset==midpoint,"modifier paging left to existing input handling");
    await KeyEvent(Key.Pagedown,echo:true);Check(scroll.Offset>midpoint,"bounded local reading permits native repeat");
    var editor=new LineEdit{Name="EmbeddedEditorFixture",Text="editable",Position=new(8,8),Size=new(200,30)};view.AddChild(editor);editor.GrabFocus();Check(GetViewport().GuiGetFocusOwner()==editor,"actual embedded edit owns focus at dispatch");
    float editOffset=scroll.Offset;GetViewport().PushInput(new InputEventKey{Keycode=Key.Pagedown,PhysicalKeycode=Key.Pagedown,Pressed=true});Check(scroll.Offset==editOffset,"embedded editor paging never scrolls TaskForm");GetViewport().PushInput(new InputEventKey{Keycode=Key.Pagedown,PhysicalKeycode=Key.Pagedown,Pressed=false});editor.QueueFree();await Frames();
    var outside=new Button{Name="ExternalFocus",Text="outside",Position=new(8,8),Size=new(100,30),FocusMode=Control.FocusModeEnum.All};canvas.AddChild(outside);outside.GrabFocus();await Frames();Check(GetViewport().GuiGetFocusOwner()==outside,"actual focus outside TaskForm");
    float externalOffset=scroll.Offset;await KeyEvent(Key.Home);Check(scroll.Offset==externalOffset,"outside focus does not page TaskForm");outside.QueueFree();await Frames();
    close.GrabFocus();view.Hide();await Frames();float hiddenOffset=scroll.Offset;await KeyEvent(Key.Home);Check(scroll.Offset==hiddenOffset,"hidden TaskForm does not page");view.Show();close.GrabFocus();await Frames();
    Check(adapter.Requests==0&&adapter.Dismissals==0,"all reading inputs are local only");await KeyEvent(Key.Escape);Check(adapter.Dismissals==1&&adapter.Requests==0&&!view.IsOpen,"original Escape dismissal preserved without task execution");
    view.QueueFree();await Frames();
   }
   canvas.QueueFree();await Frames();GD.Print($"ALL {checks} CANDIDATE CHECKS; NEW local keyboard reading, synthetic display/no server or Main");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
