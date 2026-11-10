using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,requests;
 void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCoordinateZoomNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));
  var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"compiled pin "+p.Name);
  var records=new List<object>();
  void ClickAt(Vector2 at)
  {
   GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
   GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left},true);
   GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false,ButtonMask=0},true);
  }
  Vector2 Position(Control c)
  {
   Vector2 at=c.GetGlobalRect().GetCenter();Check(c.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"target visible "+c.Name);
   for(Node? n=c.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"target inside clip "+c.Name);
   return at;
  }
  void Type(LineEdit field,string value)
  {
   field.SelectAll();GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
   foreach(char ch in value){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
   Check(field.Text==value,"native keyboard writes current query");
  }
  foreach(string axis in new[]{"X","Z"})
  foreach(string zoomAction in new[]{"WorldMapLocalZoomIn","WorldMapLocalZoomOut","WorldMapLocalZoomFit"})
  foreach(bool immediate in new[]{false,true})
  {
   GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(new WorldMapCatalog("coordinate-zoom",[new(2,"成都")],[],[]));view.SetLocation(2,50,50,7);
   Check(view.Open(),"open");await Frames();ClickAt(Position(Find<Button>("WorldMapSelect_2")));await Frames();
   if(zoomAction!="WorldMapLocalZoomIn"){ClickAt(Position(Find<Button>("WorldMapLocalZoomIn")));await Frames();}
   var field=Find<LineEdit>("WorldMapCoordinate"+axis);ClickAt(Position(field));await Frames();Type(field,"51");await Frames();
   Check(field.Text=="51","established coordinate draft");
   var zoom=Find<Button>(zoomAction);Check(!zoom.Disabled,"zoom action enabled");var zoomAt=Position(zoom);int textChanged=0;field.TextChanged+=_=>textChanged++;
   Type(field,"52.25");int callbacksImmediatelyAfterTyping=textChanged;
   if(!immediate)await Frames();
   ClickAt(zoomAt);await Frames();
   var after=Find<LineEdit>("WorldMapCoordinate"+axis);bool rebuilt=!ReferenceEquals(field,after);
   records.Add(new{axis,zoomAction,immediate,callbacksImmediatelyAfterTyping,rebuilt,text=after.Text,requests});
   File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   Check(rebuilt,"visible native zoom rebuilds");Check(requests==0,"coordinate editing and zoom cause no gameplay request");
   Check(after.Text=="52.25","zoom preserves actual latest coordinate draft");
   view.Free();canvas.Free();await Frames();
  }
  foreach(string axis in new[]{"X","Z"})
  foreach(string boundary in new[]{"invalid","close","catalog","owner","map"})
  {
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   WorldMapCatalog Catalog()=>new("coordinate-boundary",[new(2,"成都"),new(3,"少林")],[],[]);
   view.SetCatalog(Catalog());view.SetLocation(2,50,50,7);Check(view.Open(),"boundary open");await Frames();
   ClickAt(Position(Find<Button>("WorldMapSelect_2")));await Frames();
   var field=Find<LineEdit>("WorldMapCoordinate"+axis);ClickAt(Position(field));await Frames();
   var zoomAt=Position(Find<Button>("WorldMapLocalZoomIn"));Type(field,boundary=="invalid"?"NaN":"53.5");
   if(boundary=="invalid")
   {
    ClickAt(zoomAt);await Frames();var next=Find<LineEdit>("WorldMapCoordinate"+axis);
    Check(next.Text=="NaN","invalid text remains editable after zoom");Check(Find<Button>("WorldMapCoordinateWalk").Disabled,"invalid draft does not arm walk");
    ClickAt(Position(next));await Frames();
    GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=true},true);
    GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=false},true);await Frames();
   }
   else
   {
    if(boundary=="catalog"){view.SetCatalog(Catalog());await Frames();}
    else
    {
     if(boundary=="close")view.Close();else view.SetLocation(boundary=="map"?3u:2u,50,50,boundary=="owner"?8:7);
     Check(!view.IsOpen,"retirement closes old view");Check(view.Open(),"fresh view can open");await Frames();
     ClickAt(Position(Find<Button>(boundary=="map"?"WorldMapSelect_3":"WorldMapSelect_2")));await Frames();
    }
    Check(Find<LineEdit>("WorldMapCoordinate"+axis).Text=="50","retirement does not revive old draft "+boundary);
   }
   Check(requests==0,"boundary does not request gameplay "+boundary);
   records.Add(new{axis,boundary,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
