using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

public partial class Probe : Node
{
 ConfiguredWorldMapView view=null!; int checks;
 readonly List<WorldMapPointWalkSelection> requests=[];
 void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task<Vector2> Down(Control target)
 {
  var scroll=Nodes(view).OfType<ScrollContainer>().FirstOrDefault(n=>n.Name=="WorldMapDetailsScroll");
  if(scroll?.IsAncestorOf(target)==true){scroll.EnsureControlVisible(target);await Frames();}
  Vector2 p=target.GetGlobalRect().GetCenter();
  Check(target.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(p),"target visible in viewport "+target.Name);
  for(Node? parent=target.GetParent();parent is not null;parent=parent.GetParent())
   if(parent is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(p),"target inside ancestor clip");
  GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();return p;
 }
 async Task Up(Vector2 p){GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 async Task Click(Control target)=>await Up(await Down(target));
 void Draft(string x,string z)
 {
  var a=Find<LineEdit>("WorldMapCoordinateX");var b=Find<LineEdit>("WorldMapCoordinateZ");
  a.Text=x;a.EmitSignal(LineEdit.SignalName.TextChanged,x);b.Text=z;b.EmitSignal(LineEdit.SignalName.TextChanged,z);
 }
 public override async void _Ready(){try{
  using var receipt=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/Map518ClientMountAdmission");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded module matches compiled PE");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())
   Check(docs.Any(d=>d.Path.EndsWith("/"+row.Name)&&d.Hash==row.Value.GetString()),"current compiled source "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(WorldMapCatalog).Assembly==typeof(Probe).Assembly,"actual current View and catalog ownership");
  GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
  view.PointWalkRequested+=request=>{Check(view.CurrentPointRequest(request),"current synchronous native request");requests.Add(request);};
  view.SetCatalog(new WorldMapCatalog("coordinate-input-fixture",[new(8,"泉州府西"),new(25,"泉州")],[],[]));
  view.SetLocation(25,20,30,1);await Frames();Check(view.Open(),"open current-map fixture");await Frames();
  await Click(Find<Button>("WorldMapSelect_25"));
  var submit=Find<Button>("WorldMapCoordinateWalk");Check(!submit.Disabled,"initial coordinate draft enabled");
  foreach(string bad in new[]{"NaN","Infinity","1e309","100001","-100001","abc"}){Draft(bad,"35");Check(submit.Disabled,"invalid X rejected: "+bad);}
  Draft("25","NaN");Check(submit.Disabled,"invalid Z rejected");
  Draft("2.5e1","3.5e1");Check(!submit.Disabled,"finite in-range exponent draft enabled");
  await Click(Find<LineEdit>("WorldMapCoordinateX"));
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false},true);await Frames();
  Check(requests.Count==0,"native Enter in coordinate input does not request movement");
  await Click(submit);Check(requests.Count==1&&requests[0]==new WorldMapPointWalkSelection(25,1,25,35),"native button exact map owner coordinates");
  Check(!view.CurrentPointRequest(requests[0]),"saved request loses dispatch ownership");
  var at=await Down(submit);view.Notification((int)NotificationWMWindowFocusOut);await Up(at);
  Check(requests.Count==1,"window focus loss retires held coordinate activation");
  await Click(submit);Check(requests.Count==2,"fresh click remains usable after cancelled activation");
  at=await Down(submit);view.Close();submit.EmitSignal(Button.SignalName.Pressed);await Up(at);
  Check(requests.Count==2,"close and stale callback cannot dispatch");
  Check(view.Open(),"reopen after close");await Frames();await Click(Find<Button>("WorldMapSelect_25"));
  submit=Find<Button>("WorldMapCoordinateWalk");at=await Down(submit);view.SetLocation(8,20,30,2);
  submit.EmitSignal(Button.SignalName.Pressed);await Up(at);
  Check(!view.IsOpen&&requests.Count==2,"map and owner change retires held coordinate activation");
  // Fresh owner/map generations exercise the two real source-boundary failures.
  foreach(uint id in new uint[]{2,14})
  {
   var bounds=OriginalWorldMapLocalMap.Resolve(id)!;
   double x=id==2?bounds.MinX:(bounds.MinX+bounds.MaxX)/2;
   double z=id==14?bounds.MinZ:(bounds.MinZ+bounds.MaxZ)/2;
   long epoch=100+id;
   view.SetCatalog(new WorldMapCatalog("real-boundary-fixture",[new(id,"边界图")],[],[]));
   view.SetLocation(id,x,z,epoch);await Frames();Check(view.Open(),"open real boundary map "+id);await Frames();
   await Click(Find<Button>("WorldMapSelect_"+id));
   var xField=Find<LineEdit>("WorldMapCoordinateX");var zField=Find<LineEdit>("WorldMapCoordinateZ");
   Check(xField.Text==x.ToString("R",System.Globalization.CultureInfo.InvariantCulture),"exact initial X display "+id);
   Check(zField.Text==z.ToString("R",System.Globalization.CultureInfo.InvariantCulture),"exact initial Z display "+id);
   Check(xField.MaxLength==32&&zField.MaxLength==32&&xField.Text.Length<=32&&zField.Text.Length<=32,"native field lengths "+id);
   submit=Find<Button>("WorldMapCoordinateWalk");Check(!submit.Disabled,"legal initial boundary enabled "+id);
   int before=requests.Count;await Click(submit);
   Check(requests.Count==before+1&&requests[^1]==new WorldMapPointWalkSelection(id,epoch,x,z),"native exact boundary request "+id);
   Check(!view.CurrentPointRequest(requests[^1]),"boundary request ownership expires "+id);
   view.Close();await Frames();
  }
  view.Free();canvas.Free();
  var result=new{checks,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),actualCurrentView=true,
   nativePointerAndEnter=true,controlledFocusNotification=true,fixtureCatalog=true,mainInvoked=false,serverInvoked=false,visualAccepted=false,
   note="UI callback/lifetime component regression, not authoritative movement or full player-session acceptance"};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
