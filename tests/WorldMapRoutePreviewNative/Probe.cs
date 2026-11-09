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
  view.SetCatalog(new WorldMapCatalog("route-preview-fixture",[new(25,"起点"),new(8,"中间"),new(2,"目的地"),new(3,"无连接")],
   [new("far",25,1,"远入口",90,30,8),new("near",25,2,"近入口",10,30,8),
    new WorldMapCatalogPortal("future",8,3,"未验证后段",20,30,2,"retained",false){AvailabilityKnown=false}],[]));
  view.SetLocation(25,20,30,1);await Frames();Check(view.Open(),"open fixture");await Frames();
  await Click(Find<Button>("WorldMapSelect_25"));
  Check(!Nodes(view).Any(n=>n.Name=="WorldMapShowRoutePreview"),"current map has no cross-map preview action");
  await Click(Find<Button>("WorldMapSelect_3"));
  await Click(Find<Button>("WorldMapShowRoutePreview"));
  Check(Find<Label>("WorldMapRoutePreviewText").Text.Contains("未给出首段已可用"),"disconnected map states no known route");
  await Click(Find<Button>("WorldMapSelect_2"));
  var preview=Find<Button>("WorldMapShowRoutePreview");var text=Find<Label>("WorldMapRoutePreviewText");
  Check(text.Text=="","route snapshot not computed before explicit request");
  await Click(preview);
  Check(text.Text.Contains("首段入口：近入口")&&text.Text.Contains("目的地 [2]"),"native click shows current first entry and destination");
  Check(text.Text.Contains("尚未在来源地图验证")&&text.Text.Contains("不是")==false,"unknown later link remains explicitly unverified");
  Check(text.Text.Contains("本次查看")&&text.Text.Contains("不会")==false&&text.Text.Contains("仍由服务器校验"),"snapshot label and server boundary remain");
  string before=text.Text;view.SetLocation(25,90,30,1);await Frames();
  Check(text.Text==before,"shown snapshot remains explicitly a prior view until refresh");
  await Click(preview);Check(text.Text.Contains("首段入口：远入口"),"new native click refreshes using current coordinates");
  view.SetExperimentalMapScope(new uint[]{25,8,2},false,"fixture no travel");await Frames();
  preview=Find<Button>("WorldMapShowRoutePreview");text=Find<Label>("WorldMapRoutePreviewText");
  await Click(preview);Check(text.Text.Contains("未开放传送入口"),"scope blocks route preview admission claim");
  view.SetExperimentalMapScope(new uint[]{25,8,2},true,"fixture travel restored");await Frames();
  preview=Find<Button>("WorldMapShowRoutePreview");text=Find<Label>("WorldMapRoutePreviewText");
  Check(text.Text=="","scope replacement retires displayed snapshot");
  await Click(preview);Check(text.Text.Contains("首段入口：远入口"),"allowed scope restores explicit route reference");
  var retired=preview;view.SetLocation(8,20,30,2);
  if(GodotObject.IsInstanceValid(retired))retired.EmitSignal(BaseButton.SignalName.Pressed);
  Check(!view.IsOpen,"owner transition retires prior preview callback");await Frames();
  Check(moves==0&&portals==0&&npcs==0,"preview never emits navigation events");
  view.Free();canvas.Free();
  var result=new{checks,currentSourceFiles=21,actualCurrentView=true,nativePointer=true,readOnlyRouteSnapshot=true,ownerRetired=true,
   movementRequests=moves,portalRequests=portals,npcRequests=npcs,mainInvoked=false,serverInvoked=false,visualAccepted=false};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
