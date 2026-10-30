using Godot;
using Jianxia2.Client.UI;
public partial class DestinationHarness:Node
{
 sealed class Adapter:INewSourceTaskTrackerAdapter,INewSourceTaskDestinationAdapter
 {
  public NewSourceTaskTrackerSnapshot? Current{get;set;}public bool Valid=true,Allowed=true,Pending;public int Inspects,Destinations;
  public bool IsCurrent(NewSourceTaskTrackerSnapshot row)=>Valid&&ReferenceEquals(row,Current);
  public bool CanInspect(NewSourceTaskTrackerSnapshot row)=>IsCurrent(row)&&Allowed&&!Pending;
  public void RequestInspect(NewSourceTaskTrackerSnapshot row){if(CanInspect(row))Inspects++;}
  public bool CanGoToLocation(NewSourceTaskTrackerSnapshot row)=>IsCurrent(row)&&Allowed&&!Pending&&row is{QuestId:1206,Phase:"Active"};
  public void RequestGoToLocation(NewSourceTaskTrackerSnapshot row){if(CanGoToLocation(row)){Pending=true;Destinations++;}}
 }
 sealed class OldAdapter:INewSourceTaskTrackerAdapter
 {public NewSourceTaskTrackerSnapshot? Current{get;set;}public bool IsCurrent(NewSourceTaskTrackerSnapshot row)=>ReferenceEquals(row,Current);public bool CanInspect(NewSourceTaskTrackerSnapshot row)=>IsCurrent(row);public void RequestInspect(NewSourceTaskTrackerSnapshot row){}}
 NewSourceTaskTrackerView view=null!;int checks,unhandledPresses;
 void Check(bool x,string label){if(!x)throw new Exception(label);GD.Print("PASS "+(++checks)+" "+label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 NewSourceTaskTrackerSnapshot Snap(uint quest=1206,string phase="Active")=>new(new(),1,quest,phase,"大破辽援","点击仅回访NPC：少林禅宗首座玄晦\n非地点导航，不自动接取或提交。");
 Button Button(string n)=>Nodes(view).OfType<Button>().Single(b=>b.Name==n&&b.IsVisibleInTree());
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override void _UnhandledInput(InputEvent e){if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left})unhandledPresses++;}
 async Task Click(Button b){int before=unhandledPresses;var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();Check(unhandledPresses==before,"original button consumes pointer before ground press");}
 public override async void _Ready()
 {
  try
  {
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);var a=new Adapter{Current=Snap()};view.Show(a);await Frames();
   Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/MainWindow.prefab","retained original MainWindow widgets, no synthetic art");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440),new Vector2I(2560,1080)})
   {
    GetTree().Root.Size=size;await Frames();var nav=Button("SourceTaskTrackerGoToLocation");var inspect=Button("SourceTaskTrackerInspect");
    Check(!inspect.GetGlobalRect().Intersects(nav.GetGlobalRect()),"separate footer never overlaps original NPC row "+size);Check(new Rect2(Vector2.Zero,size).Encloses(nav.GetGlobalRect()),"destination footer stays visible "+size);
    var label=Nodes(view).OfType<Label>().Single(l=>l.Text=="前往地点");GD.Print("LABEL_GEOMETRY "+label.Size+" fontsize="+label.GetThemeFontSize("font_size")+" width="+label.GetThemeFont("font").GetStringSize(label.Text,HorizontalAlignment.Left,-1,label.GetThemeFontSize("font_size")).X);Check(label.GetThemeFont("font").GetStringSize(label.Text,HorizontalAlignment.Left,-1,label.GetThemeFontSize("font_size")).X<=label.Size.X,"original source font fits explicit destination label "+size);
   }
   Check(a.Destinations==0&&a.Inspects==0,"show resize and frame ticks never issue movement or read");await Click(Button("SourceTaskTrackerGoToLocation"));Check(a.Destinations==1&&a.Inspects==0&&Button("SourceTaskTrackerGoToLocation").Disabled,"actual footer click only requests destination and synchronously locks pending");Button("SourceTaskTrackerGoToLocation").EmitSignal(Godot.Button.SignalName.Pressed);Check(a.Destinations==1,"pending callback cannot request second destination");
   view.Clear();view.Show(a);await Frames();Check(Button("SourceTaskTrackerGoToLocation").Disabled&&a.Pending&&a.Destinations==1,"close/reopen cannot clear controller pending navigation");
   a.Pending=false;await Frames();await Click(Button("SourceTaskTrackerInspect"));Check(a.Inspects==1&&a.Destinations==1&&Button("SourceTaskTrackerInspect").Disabled,"original NPC row remains separate readonly action and latch");
   await Click(Button("SourceTaskTrackerGoToLocation"));Check(a.Destinations==2&&a.Inspects==1,"known terminal/cancel can reenable destination without consuming or resetting NPC latch");a.Pending=false;await Frames();
   var old=Button("SourceTaskTrackerGoToLocation");var b=new Adapter{Current=Snap()};view.Show(b);old.EmitSignal(Godot.Button.SignalName.Pressed);await Frames();Check(a.Destinations==2&&b.Destinations==0,"retired source button callback cannot move old or new owner");
   b.Allowed=false;await Frames();Button("SourceTaskTrackerGoToLocation").EmitSignal(Godot.Button.SignalName.Pressed);Check(b.Destinations==0&&Button("SourceTaskTrackerGoToLocation").Disabled,"unknown/modal/world gate disables without changing owner state");
   b.Valid=false;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"owner retirement clears both controls without issuing intent");
   foreach(var row in new[]{Snap(1204),Snap(1205),Snap(1206,"Ready")}){var other=new Adapter{Current=row};view.Show(other);await Frames();Check(!Nodes(view).OfType<Button>().Any(x=>x.Name=="SourceTaskTrackerGoToLocation"),"nonGuide or nonActive row cannot expose destination "+row.QuestId+" "+row.Phase);}
   view.Show(new OldAdapter{Current=Snap()});await Frames();Check(!Nodes(view).OfType<Button>().Any(x=>x.Name=="SourceTaskTrackerGoToLocation"),"old adapter has no optional destination action");
   view.QueueFree();await Frames();GD.Print("PASS TOTAL "+checks+" ORIGINAL_GUIDE_DESTINATION_UI; synthetic adapter only, not Main/Host");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
