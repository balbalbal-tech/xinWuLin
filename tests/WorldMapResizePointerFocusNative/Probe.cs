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
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapResizePointerFocusNative");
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
  async Task Scenario(string name,int? notification,bool releaseKey,bool expected,bool touch)
  {
   GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(new WorldMapCatalog("resize-focus",[new(2,"成都"),new(14,"汴京")],[],[]));view.SetLocation(2,50,50,7);
   Check(view.Open(),name+": open");await Frames();
   var before=Find<LineEdit>("WorldMapSearch");before.GrabFocus();before.Edit();await Frames();
   if(touch)GetViewport().PushInput(new InputEventScreenTouch{Index=3,Position=new(10,10),Pressed=true},true);
   else GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(10,10),GlobalPosition=new(10,10),ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();
   before.GrabFocus();before.Edit();await Frames();
   GetTree().Root.Size=new(560,1080);GetTree().Root.ContentScaleSize=new(560,1080);await Frames();
   Check(ReferenceEquals(before,Find<LineEdit>("WorldMapSearch")),name+": passive resize preserves focused input");
   // Explicit notification does not claim OS delivery or guarantee missing key-up.
   if(notification is int what){view.Notification(what);await Frames();}
   Check(ReferenceEquals(before,Find<LineEdit>("WorldMapSearch")),name+": focused edit still defers rebuild");
   Find<CheckBox>("WorldMapRoutesOnly").GrabFocus();await Frames();

   bool rebuilt=!ReferenceEquals(before,Find<LineEdit>("WorldMapSearch"));
   records.Add(new{name,rebuilt,expected,requests,notificationInjected=notification,osFocusDeliveryTested=false});
   File.WriteAllText(ProjectSettings.GlobalizePath("res://candidate-observation.json"),JsonSerializer.Serialize(records)+"\n");
   Check(requests==0,name+": no gameplay requests");
   Check(rebuilt==expected,name+": rebuild matches hold lifecycle");
   if(touch)GetViewport().PushInput(new InputEventScreenTouch{Index=3,Position=new(10,10),Pressed=false},true);
   else GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=new(10,10),GlobalPosition=new(10,10),ButtonMask=0,Pressed=false},true);
   await Frames();Check(requests==0,name+": cleanup release causes no gameplay requests");
   view.Free();canvas.Free();await Frames();
  }
  await Scenario("normal mouse hold",null,false,false,false);
  await Scenario("mouse application deactivation",checked((int)Node.NotificationApplicationFocusOut),false,true,false);
  await Scenario("normal touch hold",null,false,false,true);
  await Scenario("touch application deactivation",checked((int)Node.NotificationApplicationFocusOut),false,true,true);
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
