using Godot;
using Jianxia2.Client.UI;
public partial class TaskTrackerHarness:Node
{
 sealed class Adapter:INewSourceTaskTrackerAdapter
 {
  public NewSourceTaskTrackerSnapshot? Current{get;set;}
  public bool Valid=true,Allowed=true,ThrowAllowed;public int Reads;
  public bool IsCurrent(NewSourceTaskTrackerSnapshot s)=>Valid&&ReferenceEquals(Current,s);
  public bool CanInspect(NewSourceTaskTrackerSnapshot s)=>ThrowAllowed?throw new InvalidDataException("controller_owner_invalid"):Allowed&&IsCurrent(s);
  public void RequestInspect(NewSourceTaskTrackerSnapshot s){if(!CanInspect(s))throw new Exception("stale_request");Reads++;}
 }
 NewSourceTaskTrackerView view=null!;int checks;
 void Check(bool ok,string message){if(!ok)throw new Exception("FAIL "+message);GD.Print("PASS "+(++checks)+" "+message);}
 NewSourceTaskTrackerSnapshot Snap(object? owner=null,long revision=1)=>new(owner??new(),revision,1205,"Active","师门试炼 · 服务端已核验","击败目标 1087：2/3");
 public override async void _Ready()
 {
  try
  {
   var layer=new CanvasLayer();AddChild(layer);view=new();layer.AddChild(view);var a=new Adapter{Current=Snap()};view.Show(a);await Frames();
   Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/MainWindow.prefab","actual retained original MainWindow task template, no replacement panel");
   Check(Text().Contains("师门试炼")&&Text().Contains("2/3")&&Text().Contains("上次核验 · 非实时"),"source title/objective widgets explicitly label last confirmed progress");
   Check(!Nodes(view).OfType<Button>().Any(b=>b.IsVisibleInTree()&&b!=Button()),"original submit decoration hidden; only readonly row action exposed");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440),new Vector2I(2560,1080)})
   {GetTree().Root.Size=size;await Frames();var rect=Button().GetGlobalRect();Check(new Rect2(Vector2.Zero,size).Encloses(rect),"original row visible after resize "+size);}
   Check(a.Reads==0,"show/resize/frame ticks issue no automatic progress request");await Click(Button());Check(a.Reads==1&&Button().Disabled,"real pointer row click issues one readonly controller callback");Button().EmitSignal(Godot.Button.SignalName.Pressed);Check(a.Reads==1,"repeat signal cannot issue twice from same exact snapshot");
   view.Clear();view.Show(a);await Frames();Check(Button().Disabled&&a.Reads==1,"close/reopen does not reset exact snapshot request latch");
   a.Current=Snap(a.Current!.DisplayOwner,2);view.Show(a);await Frames();Check(!Button().Disabled,"new controller-confirmed snapshot permits a fresh explicit read");
   var old=Button();var b=new Adapter{Current=Snap()};view.Show(b);old.EmitSignal(Godot.Button.SignalName.Pressed);await Frames();Check(a.Reads==1&&b.Reads==0,"replaced owner cannot invoke retired row callback before queued free");
   b.Allowed=false;await Frames();Button().EmitSignal(Godot.Button.SignalName.Pressed);Check(Button().Disabled&&b.Reads==0,"controller mutation-unknown or unavailable admission blocks reads without clearing state");
   b.Allowed=true;await Frames();Check(!Button().Disabled&&b.Reads==0,"availability restoration is not an automatic request");
   b.Valid=false;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"owner/map/death retirement clears original presentation");b.Valid=true;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any()&&b.Reads==0,"owner restoration does not resurrect stale HUD snapshot");
   view.Show(b);await Frames();var exitButton=Button();layer.RemoveChild(view);exitButton.EmitSignal(Godot.Button.SignalName.Pressed);await Frames();Check(b.Reads==0,"tree exit retires callback before queued free");layer.AddChild(view);view.Show(b);await Frames();
   var path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskTracker.json");var bytes=System.IO.File.ReadAllBytes(path);view.Clear();try{System.IO.File.Delete(path);var bad=new Adapter{Current=Snap() with{QuestId=0}};bool caught=false;try{view.Show(bad);}catch(InvalidDataException e){caught=e.Message=="source_tracker_snapshot";}Check(caught&&!Nodes(view).OfType<SourcePrefabView>().Any(),"invalid model rejected before missing asset construction");bool typed=false;try{view.Show(b);}catch(NewSourceTaskTrackerResourceException){typed=true;}Check(typed&&!Nodes(view).OfType<SourcePrefabView>().Any(),"valid model missing local art yields typed resource exception and no retained nodes");}finally{System.IO.File.WriteAllBytes(path,bytes);}
   view.Show(b);await Frames();Check(Text().Contains("上次核验"),"resource restoration preserves usable original row");
   b.Current=Snap() with{ConfirmedObjective=string.Concat(Enumerable.Repeat("长目标说明\n",70))};view.Show(b);await Frames();var body=Nodes(view).OfType<SourcePrefabView>().Single().Component<Label>("MainTaskInfo")!;Check(body.Text.StartsWith("上次核验 · 非实时进度\n")&&body.VerticalAlignment==VerticalAlignment.Top&&body.Size.Y>=body.GetThemeFontSize("font_size"),"long multiline objective cannot clip away top-aligned stale-status first line");b.Current=null;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"completed/removed controller snapshot retires tracker rather than showing old active task");b.Current=Snap();b.ThrowAllowed=true;bool ownerThrown=false;try{view.Show(b);}catch(InvalidDataException error){ownerThrown=error.Message=="controller_owner_invalid";}Check(ownerThrown,"controller admission fault remains outside local resource exception boundary");view.Clear();view.QueueFree();await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_TASK_TRACKER_COMPONENT; synthetic admitted snapshot adapter, no Main/TCP integration");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 Button Button()=>Nodes(view).OfType<Button>().Single(b=>b.Name=="SourceTaskTrackerInspect");
 string Text()=>string.Join("\n",Nodes(view).OfType<Label>().Where(l=>l.IsVisibleInTree()).Select(l=>l.Text));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}
