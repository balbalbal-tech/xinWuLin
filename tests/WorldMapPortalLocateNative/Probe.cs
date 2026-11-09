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
  int moves=0,portals=0,npcs=0;
  view.PointWalkRequested+=_=>moves++;view.PortalWalkRequested+=_=>portals++;view.NpcWalkRequested+=_=>npcs++;
  var local=OriginalWorldMapLocalMap.Resolve(25)!;var remote=OriginalWorldMapLocalMap.Resolve(8)!;
  view.SetCatalog(new WorldMapCatalog("portal-locate-fixture",[new(25,"当前"),new(8,"远端")],
   [new("local",25,1,"当前入口",local.MaxX,local.MinZ,8),
    new("remote",8,2,"未开放入口",remote.MaxX,remote.MinZ,25,"fixture",false),
    new("outside",8,3,"越界入口",remote.MaxX+1,remote.MinZ,25)],[]));
  view.SetLocation(25,(local.MinX+local.MaxX)/2,(local.MinZ+local.MaxZ)/2,1);await Frames();Check(view.Open(),"open fixture");await Frames();
  async Task Locate(uint mapId,uint spawn,OriginalWorldMapLocalMap projection)
  {
   await Click(Find<Button>("WorldMapSelect_"+mapId));
   for(int i=0;i<3;i++)await Click(Find<Button>("WorldMapLocalZoomIn"));
   var canvas=Find<Control>("WorldMapLocalCanvas");var size=canvas.CustomMinimumSize;
   var locate=Find<Button>("WorldMapLocatePortal_"+spawn);Check(!locate.Disabled,"valid static portal can be located");
   await Click(locate);
   var scroll=Find<ScrollContainer>("WorldMapLocalImageScroll");
   Check(WorldMapLocalZoom.TryCenter(projection,projection.MaxX,projection.MinZ,size.X,size.Y,
    scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var expected),"expected real map projection");
   Check(scroll.ScrollHorizontal==(int)expected.Horizontal&&scroll.ScrollVertical==(int)expected.Vertical,"native click reaches calibrated scroll offsets");
   Check(scroll.ScrollHorizontal>0||scroll.ScrollVertical>0,"zoomed image actually scrolled");
   Check(canvas.CustomMinimumSize==size,"locating preserves zoom");
   Check(Find<Control>("WorldMapPortalMarker_"+spawn).IsVisibleInTree(),"existing static portal marker retained");
  }
  await Locate(25,1,local);Check(!Find<Button>("WorldMapPortal_1").Disabled,"current available portal action unchanged");
  await Locate(8,2,remote);Check(Find<Button>("WorldMapPortal_2").Disabled,"remote unavailable travel action remains disabled");
  Check(Find<Button>("WorldMapLocatePortal_3").Disabled,"out-of-bounds portal cannot be located");
  var retired=Find<Button>("WorldMapLocatePortal_2");view.SetLocation(8,20,30,2);
  if(GodotObject.IsInstanceValid(retired))retired.EmitSignal(BaseButton.SignalName.Pressed);
  Check(!view.IsOpen,"owner change retires old locator");await Frames();
  Check(moves==0&&portals==0&&npcs==0,"locating never emits navigation events");
  view.Free();canvas.Free();
  var result=new{checks,currentSourceFiles=21,actualCurrentView=true,nativePointer=true,readOnlyPortalLocate=true,ownerRetired=true,
   movementRequests=moves,portalRequests=portals,npcRequests=npcs,mainInvoked=false,serverInvoked=false,visualAccepted=false};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
