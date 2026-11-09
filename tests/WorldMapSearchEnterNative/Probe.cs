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
  bool Detail()=>Nodes(view).Any(n=>n.Name=="WorldMapEntitySearch");
  async Task Query(string text){var q=Find<LineEdit>("WorldMapSearch");await Click(q);q.Text=text;q.EmitSignal(LineEdit.SignalName.TextChanged,text);Check(q.IsEditing(),"mouse query enters real editing mode");}
  async Task Enter()
  {
   GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true},true);await Frames();
   GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false},true);await Frames();
  }
  // No direct Text assignment or mouse edit reset in this keyboard-only path.
  Find<CheckBox>("WorldMapRoutesOnly").GrabFocus();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.F,PhysicalKeycode=Key.F,Pressed=true,CtrlPressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.F,PhysicalKeycode=Key.F,Pressed=false,CtrlPressed=true},true);await Frames();
  var nativeQuery=Find<LineEdit>("WorldMapSearch");
  Check(nativeQuery.HasFocus()&&nativeQuery.IsEditing(),"Ctrl F enters real query editing");
  foreach(char digit in "25")
  {
   Key key=digit=='2'?Key.Key2:Key.Key5;
   GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=digit,Pressed=true},true);await Frames();
   GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false},true);await Frames();
  }
  Check(nativeQuery.Text=="25","native key typing updates query without direct assignment");
  await Enter();Check(Detail(),"Ctrl F type Enter opens unique result");
  var sameDetail=Find<LineEdit>("WorldMapEntitySearch");await Enter();await Enter();
  Check(ReferenceEquals(sameDetail,Find<LineEdit>("WorldMapEntitySearch")),"repeated Enter does not rebuild selected detail");
  view.Close();Check(view.Open(),"reopen after keyboard-only path");await Frames();
  await Query("");await Enter();Check(!Detail(),"empty query does not select");
  await Query("   ");await Enter();Check(!Detail(),"whitespace query does not select");
  await Query("泉州");await Enter();Check(!Detail(),"ambiguous query does not select");
  await Query("missing");await Enter();Check(!Detail(),"zero result does not select");
  await Query("25");await Enter();Check(Detail(),"native Enter opens unique current-map detail");
  var x=Find<LineEdit>("WorldMapCoordinateX");await Click(x);await Enter();Check(moves==0,"coordinate Enter still never moves");
  view.Close();Check(view.Open(),"reopen overview");await Frames();
  await Query("泉州府西");await Enter();Check(Detail(),"committed Chinese query opens unique result");
  view.Close();Check(view.Open(),"reopen after Chinese query");await Frames();
  view.SetExperimentalMapScope(new uint[]{25},false,"scope fixture");await Frames();
  await Query("8");await Enter();Check(!Detail(),"disabled unique map does not select");
  view.SetExperimentalMapScope(null,true,"");await Frames();
  var filter=Find<CheckBox>("WorldMapRoutesOnly");filter.ButtonPressed=true;filter.EmitSignal(BaseButton.SignalName.Toggled,true);
  await Query("8");await Enter();Check(!Detail(),"route-filtered result does not select");
  await Query("25");await Enter();Check(Detail(),"unique route-filtered current map selects");
  view.Close();Check(view.Open(),"reopen for owner case");await Frames();await Query("8");
  var stale=Find<LineEdit>("WorldMapSearch");view.SetLocation(8,20,30,2);
  if(GodotObject.IsInstanceValid(stale))stale.EmitSignal(LineEdit.SignalName.TextSubmitted,"8");
  Check(!view.IsOpen,"stale submit cannot reopen owner-retired window");await Frames();
  Check(moves==0&&portals==0&&npcs==0,"read-only selection emits no travel requests");
  view.Free();canvas.Free();
  var result=new{checks,currentSourceFiles=21,actualCurrentView=true,nativeKeyboard=true,uniqueReadOnlySelection=true,ownerRetired=true,
   movementRequests=moves,portalRequests=portals,npcRequests=npcs,mainInvoked=false,serverInvoked=false,visualAccepted=false};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
