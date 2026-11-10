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
     Check(scroll.Offset>=0&&scroll.Offset<=scroll.Maximum,$"{key} observed offset stays bounded");Check(adapter.Requests==0&&adapter.Dismissals==0&&view.IsOpen,$"{key} does not operate or dismiss task");
    }
    view.QueueFree();await Frames();
   }
   canvas.QueueFree();await Frames();GD.Print($"ALL {checks} BASELINE CHECKS; inspect observations, not a predeclared keyboard bug");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
