using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,requests;
 void Check(bool ok,string text){checks++;if(!ok)throw new Exception(text);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var v in Nodes(c))yield return v;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 readonly List<object> trace=[]; readonly List<object> windowEvents=[]; readonly HashSet<ulong> observedWindows=[];
 void Trace(string phase,Viewport target,Key key)
 {
  var kind=Nodes(view).OfType<OptionButton>().FirstOrDefault(n=>n.Name=="WorldMapEntityKind");var popup=kind?.GetPopup();
  trace.Add(new{phase,key=key.ToString(),target=target.GetType().Name,open=view.IsOpen,selected=kind?.Selected,
   popupVisible=popup?.Visible,popupFocused=popup?.GetFocusedItem(),windowFocused=popup?.HasFocus(),
   handled=target.IsInputHandled(),targetWindowId=target is Window targetWindow?targetWindow.GetWindowId():-999,popupWindowId=popup?.GetWindowId(),popupEmbedded=popup?.IsEmbedded(),windowEvents=windowEvents.ToArray(),hasUiEnd=InputMap.HasAction("ui_end"),hasUiHome=InputMap.HasAction("ui_home")});
  File.WriteAllText(ProjectSettings.GlobalizePath("res://diagnostic-input-trace.json"),JsonSerializer.Serialize(trace)+"\n");
 }
 async Task KeyPress(Viewport target,Key key)
 {
  Trace("before_down",target,key);
  var down=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true,WindowId=target is Window downWindow?downWindow.GetWindowId():GetTree().Root.GetWindowId()};
  if(target is PopupMenu){Input.ParseInputEvent(down);Input.FlushBufferedEvents();}else target.PushInput(down,true);
  Trace("immediate_after_down",target,key);await Frames();Trace("frames_after_down",target,key);
  Viewport release=target is Window window&&!window.Visible?GetViewport():target;
  var up=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false,WindowId=release is Window upWindow?upWindow.GetWindowId():GetTree().Root.GetWindowId()};
  if(target is PopupMenu){Input.ParseInputEvent(up);Input.FlushBufferedEvents();}else release.PushInput(up,true);await Frames();
  if(target is PopupMenu)Check(!Input.IsKeyPressed(key),"parsed keyboard release retired global hold");Trace("after_up",release,key);
 }
 async Task Click(Control target)
 {
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(target);await Frames();}
  var at=target.GetGlobalRect().GetCenter();Check(target.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"target inside viewport");
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(at),"target inside clip");
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
 async Task<PopupMenu> OpenKind()
 {
  var kind=Find<OptionButton>("WorldMapEntityKind");
  for(Node? n=kind.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(kind);await Frames();}
  kind.GrabFocus();await Frames();Check(kind.HasFocus(),"actual option has focus");
  await KeyPress(GetViewport(),Key.Space);var popup=kind.GetPopup();Check(popup.Visible,"native Space opens actual popup");
  if(observedWindows.Add(popup.GetInstanceId()))popup.WindowInput+=input=>{if(input is InputEventKey key)windowEvents.Add(new{key=key.Keycode.ToString(),key.Pressed,key.WindowId,popupId=popup.GetWindowId()});};
  return popup;
 }
 public override async void _Ready(){try{
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCuratedNpcKeyboardNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"paired PDB");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));foreach(var pin in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==pin.Name&&d.Hash==pin.Value.GetString()),"compiled source "+pin.Name);
  using var data=JsonDocument.Parse(File.ReadAllText("../../server/data/unity_npcs.json"));var rows=data.RootElement.GetProperty("npcs").EnumerateArray().Where(e=>e.GetProperty("spawn").GetProperty("map_id").GetUInt32()==25).Select(e=>{var s=e.GetProperty("spawn");return new WorldMapCatalogNpc(25,s.GetProperty("spawnId").GetUInt32(),e.GetProperty("name").GetString()!,s.GetProperty("x").GetDouble(),s.GetProperty("z").GetDouble(),SourceNpc:true,EntityId:s.GetProperty("spawnId").GetUInt32(),PrototypeId:s.GetProperty("entry").GetUInt32(),SourceRecordSha256:new string('a',64));}).ToArray();
  foreach(int width in new[]{1920,560})
  {
   GetTree().Root.Size=new(width,1080);GetTree().Root.ContentScaleSize=new(width,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.NpcWalkRequested+=_=>requests++;view.PointWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(new("curated-keyboard",[new(25,"泉州"),new(2,"成都")],[],rows));view.SetLocation(25,20,30,7);Check(view.Open(),"open");await Frames();await Click(Find<Button>("WorldMapSelect_25"));
   Check(Find<OptionButton>("WorldMapEntityKind").Selected==0,"all default");var popup=await OpenKind();await KeyPress(popup,Key.Up);await KeyPress(popup,Key.Enter);
   Check(!popup.Visible&&Find<OptionButton>("WorldMapEntityKind").Selected==4,"native Up Enter selects curated");Check(Find<ItemList>("WorldMapNpcList").ItemCount==51,"curated51 rendered by native menu selection");Check(requests==0,"menu select read-only");
   popup=await OpenKind();await KeyPress(popup,Key.Down);await KeyPress(popup,Key.Enter);Check(Find<OptionButton>("WorldMapEntityKind").Selected==0&&Find<ItemList>("WorldMapNpcList").ItemCount==60,"native Down Enter restores full default");
   popup=await OpenKind();view.SetLocation(2,20,30,8);await Frames();Check(!view.IsOpen,"owner change closes view with popup open");Check(!GodotObject.IsInstanceValid(popup)||!popup.Visible,"old popup gone or hidden");await KeyPress(GetViewport(),Key.Enter);Check(!view.IsOpen&&requests==0,"late Enter cannot revive retired menu");
   Check(view.Open(),"open unsupported map");await Frames();await Click(Find<Button>("WorldMapSelect_2"));Check(Find<OptionButton>("WorldMapEntityKind").IsItemDisabled(4),"unsupported partial-source item disabled");popup=await OpenKind();await KeyPress(popup,Key.Up);await KeyPress(popup,Key.Enter);Check(Find<OptionButton>("WorldMapEntityKind").Selected!=4&&requests==0,"native menu cannot select disabled curated mode");Check(!popup.Visible,"native disabled-item navigation resolves to enabled selection");
   view.Free();canvas.Free();await Frames();
  }
  var result=new{checks,requests,actualPopupKeyboard=true,modeSignalInjected=false,mainInvoked=false,osKeyboardTested=false};File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
