using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,requests;
 void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Type(LineEdit input,string text)
 {
  input.GrabFocus();input.Edit();input.SelectAll();GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char c in text){GetViewport().PushInput(new InputEventKey{Unicode=c,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=c,Pressed=false},true);}
  Check(input.Text==text,"real keyboard query");
 }
 async Task Click(Button b)
 {
  for(Node? p=b.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer scroll){scroll.EnsureControlVisible(b);await Frames();}
  var at=b.GetGlobalRect().GetCenter();Check(b.IsVisibleInTree()&&!b.Disabled&&GetViewport().GetVisibleRect().HasPoint(at),"visible clear button");
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
 void Select()=>typeof(ConfiguredWorldMapView).GetMethod("SelectDetail",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(view,[(uint)2,null]);
 public override async void _Ready(){try{
  string m=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapRuntimePointNative");using var pe=new PEReader(File.OpenRead(m+".dll"));var md=pe.GetMetadataReader();Check(GetType().Assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(m+".pdb"));var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB input "+p.Name);
  // Independent official API premise, not an EmitSignal substitute for typing.
  var premise=new LineEdit();int events=0;premise.TextChanged+=_=>events++;premise.Text="25";premise.Text="";Check(events==0,"programmatic Text never emitted TextChanged");premise.Free();
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"partial","none","stale-rebuild","stale-close"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(new("reset",[new(2,"成都"),new(25,"泉州"),new(3,"城外")],[new("a",2,10,"入口A",20,20,25),new("b",2,11,"入口B",30,30,3)],[]));view.SetLocation(2,40,40,1);Check(view.Open(),"open");await Frames();Select();await Frames();
   var input=Find<LineEdit>("WorldMapPortalDestinationFilter");var reset=Find<Button>("WorldMapPortalFilterReset");Type(input,scenario=="none"?"no-match":"25");await Frames();
   Check(!Find<Control>("WorldMapPortalRow_11").Visible,"nonmatch hidden");Check(Find<Control>("WorldMapPortalRow_10").Visible==(scenario!="none"),"matching row agrees");
   if(scenario.StartsWith("stale"))
   {
    var callback=(Callable)reset.GetSignalConnectionList(Button.SignalName.Pressed)[0]["callable"];
    if(scenario=="stale-close"){view.Close();callback.Call();Check(!view.IsOpen,"stale clear cannot reopen");}
    else
    {
     Select();var latest=Find<LineEdit>("WorldMapPortalDestinationFilter");Type(latest,"25");await Frames();
     var freshReset=Find<Button>("WorldMapPortalFilterReset");
     GD.Print($"STALE_BEFORE width={width} text=[{latest.Text}] row10={Find<Control>("WorldMapPortalRow_10").Visible} row11={Find<Control>("WorldMapPortalRow_11").Visible} count=[{Find<Label>("WorldMapPortalFilterCount").Text}] disabled={freshReset.Disabled}");
     Check(latest.Text=="25"&&!Find<Control>("WorldMapPortalRow_11").Visible&&Find<Control>("WorldMapPortalRow_10").Visible&&Find<Label>("WorldMapPortalFilterCount").Text=="显示 1/2 条连接"&&!freshReset.Disabled,"replacement filter completed before stale callback");
     callback.Call();
     GD.Print($"STALE_AFTER width={width} text=[{latest.Text}] row10={Find<Control>("WorldMapPortalRow_10").Visible} row11={Find<Control>("WorldMapPortalRow_11").Visible} count=[{Find<Label>("WorldMapPortalFilterCount").Text}] disabled={freshReset.Disabled}");
     Check(latest.Text=="25"&&!Find<Control>("WorldMapPortalRow_11").Visible,"stale clear cannot change replacement filter");
    }
    await Frames();
   }
   else
   {
    await Click(reset);GD.Print($"RESET_OBSERVATION width={width} scenario={scenario} text=[{input.Text}] resetDisabled={reset.Disabled} row10={Find<Control>("WorldMapPortalRow_10").Visible} row11={Find<Control>("WorldMapPortalRow_11").Visible} count=[{Find<Label>("WorldMapPortalFilterCount").Text}]");Check(input.Text==""&&reset.Disabled,"clear empties text and retires clear enabled state");
    Check(Find<Control>("WorldMapPortalRow_10").Visible&&Find<Control>("WorldMapPortalRow_11").Visible,"clear restores all rows without artificial TextChanged");
    Check(Find<Label>("WorldMapPortalFilterCount").Text=="显示 2/2 条连接","count matches visible rows");
   }
   Check(requests==0,"filter clear has zero gameplay requests");canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,combinations=8,scope="actual keyboard and clear mouse input; synthetic portal directory; UI-only; not Main/OS/server"})+"\n");GetTree().Quit();
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
