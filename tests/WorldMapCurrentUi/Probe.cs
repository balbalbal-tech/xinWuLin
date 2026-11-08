using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks;readonly List<WorldMapPortalSelection> requests=[];
 void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 T? Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().FirstOrDefault(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();Check(b.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(p)&&!b.Disabled,"pointer target inside viewport and enabled: "+b.Name);GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 uint[] Order()=>Nodes(view).OfType<Button>().Where(b=>b.Name.ToString().StartsWith("WorldMapPortal_")).Select(b=>uint.Parse(b.Name.ToString()[15..])).ToArray();
 public override async void _Ready(){try{
  using var receipt=JsonDocument.Parse(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/Map518ClientMountAdmission");
  using var pe=new PEReader(System.IO.File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded module matches fresh compiled PE");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB belongs to fresh compiled PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())Check(docs.Any(d=>d.Path.EndsWith("/"+row.Name)&&d.Hash==row.Value.GetString()),"current compiled source "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(WorldMapCatalog).Assembly==typeof(Probe).Assembly,"actual view and catalog compiled together");
  GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.PortalWalkRequested+=r=>requests.Add(r);
  var npc=new WorldMapCatalogNpc(25,500,"守卫",20,30,false,"",true,1500,4379,new string('a',64));
  var c=new WorldMapCatalog("fixture",[new(8,"泉州府西"),new(25,"泉州")],[new("far",25,101,"远入口",100,30,8),new("near",25,102,"近入口",21,30,8),new("blocked",25,103,"禁用入口",20,30,8,Available:false,AvailabilityCode:"blocked")],[npc]);
  view.SetCatalog(c);view.SetLocation(25,20,30,1);await Frames();Check(view.Open(),"open allowed-map fixture");await Frames();
  var search=Find<LineEdit>("WorldMapSearch")!;search.Text="实体:原型:4379";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);await Frames();Check(Find<Button>("WorldMapSelect_25")!=null&&Find<Button>("WorldMapSelect_8")==null,"actual prototype query filters map buttons");
  await Click(Find<Button>("WorldMapSelect_25")!);Check(Order().SequenceEqual(new uint[]{101,102,103}),"default portal order");var stale=Find<Button>("WorldMapPortal_101")!;
  bool retiredExercised=false;var sortButton=Find<Button>("WorldMapSortNearbyPortals")!;sortButton.Pressed+=()=>{stale.EmitSignal(Button.SignalName.Pressed);retiredExercised=true;};
  await Click(sortButton);Check(Order().SequenceEqual(new uint[]{103,102,101}),"real sort button changes row order");Check(Find<Button>("WorldMapPortal_103")!.Disabled,"blocked remains disabled");Check(requests.Count==0,"sort never walks");
  Check(retiredExercised&&requests.Count==0,"retired pre-sort callback rejected before deferred deletion");
  view.SetLocation(25,100,30,1);await Frames();Check(Order().SequenceEqual(new uint[]{103,102,101}),"movement does not jump list");await Click(Find<Button>("WorldMapSortNearbyPortals")!);Check(Order()[0]==101,"explicit re-sort uses latest position");
  await Click(Find<Button>("WorldMapPortal_101")!);Check(requests.Count==1&&requests[0]==new WorldMapPortalSelection("far",25,101,1),"real portal pointer retains exact identity/epoch");
  view.Close();view.Open();await Frames();await Click(Find<Button>("WorldMapSelect_25")!);Check(Order().SequenceEqual(new uint[]{101,102,103}),"reopen resets sort");
  view.SetLocation(8,0,0,2);Check(!view.IsOpen,"owner transition retires view");Check(requests.Count==1,"no extra command");view.Free();canvas.Free();
  var result=JsonSerializer.Serialize(new{checks,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),actualCurrentView=true,realPointerEvents=true,mainInvoked=false,serverInvoked=false,map518Opened=false,visualAccepted=false});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
