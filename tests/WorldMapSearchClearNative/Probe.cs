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
  view.SetCatalog(new WorldMapCatalog("clear-search-fixture",[new(8,"泉州府西"),new(25,"泉州")],[],[]));
  view.SetLocation(25,20,30,1);await Frames();Check(view.Open(),"open fixture");await Frames();
  var search=Find<LineEdit>("WorldMapSearch");
  void Query(string text){search.Text=text;search.EmitSignal(LineEdit.SignalName.TextChanged,text);}
  int Rows()=>Nodes(view).OfType<Button>().Count(n=>n.Name.ToString().StartsWith("WorldMapSelect_"));
  async Task ClearClick()
  {
   Check(search.ClearButtonEnabled&&search.Text.Length>0,"native clear enabled on nonempty text");
   var icon=search.GetThemeIcon("clear");var style=search.GetThemeStylebox("normal");
   Vector2 p=search.GetGlobalRect().Position+new Vector2(search.Size.X-style.GetMargin(Side.Right)-icon.GetWidth()/2f,search.Size.Y/2);
   Check(search.GetGlobalRect().HasPoint(p)&&GetViewport().GetVisibleRect().HasPoint(p),"clear icon visible");
   GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();
   GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
   await Up(p);
   Check(search.Text=="","native pointer clears query");
  }
  Check(Rows()==2,"both fixture maps initially listed");
  Query("does-not-exist");await Frames();Check(Rows()==0,"unmatched query removes rows");
  await ClearClick();Check(Rows()==2,"native clear restores directory");
  var routes=Find<CheckBox>("WorldMapRoutesOnly");await Click(routes);
  Check(routes.ButtonPressed&&Rows()==1,"route filter retains only current map");
  Query("does-not-exist");await Frames();Check(Rows()==0,"query composes with route filter");
  await ClearClick();Check(routes.ButtonPressed&&Rows()==1,"clear preserves active route filter");
  Query("25");await Frames();Check(Rows()==1,"editing works again after clear");
  Query("does-not-exist");await Frames();
  var stale=search;view.SetLocation(8,20,30,2);
  if(GodotObject.IsInstanceValid(stale))stale.EmitSignal(LineEdit.SignalName.TextChanged,"");
  Check(!view.IsOpen,"owner transition closes old search and stale callback cannot reopen");await Frames();
  Check(view.Open(),"new owner opens fresh window");await Frames();search=Find<LineEdit>("WorldMapSearch");
  Check(search.Text==""&&search.ClearButtonEnabled&&Rows()==2,"new owner gets fresh empty directory");
  Check(moves==0&&portals==0&&npcs==0,"search actions emit no movement or travel requests");
  view.Free();canvas.Free();
  var result=new{checks,currentSourceFiles=21,actualCurrentView=true,nativeClearPointer=true,routeFilterPreserved=true,ownerRetired=true,
   movementRequests=moves,portalRequests=portals,npcRequests=npcs,mainInvoked=false,serverInvoked=false,visualAccepted=false};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
