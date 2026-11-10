using Godot;
using Jianxia2.Client.UI;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks;long epoch=100;
 readonly List<WorldMapPointWalkSelection> requests=[];
 readonly List<object> geometry=[];
 void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task<Vector2> Down(Control target)
 {
  var scroll=Find<ScrollContainer>("WorldMapDetailsScroll");
  if(scroll.IsAncestorOf(target)){scroll.EnsureControlVisible(target);await Frames();}
  var p=target.GetGlobalRect().GetCenter();
  Check(target.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(p),"native target visible: "+target.Name);
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(p),"native target not clipped");
  GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();return p;
 }
 async Task Up(Vector2 p){GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 async Task Click(Control c)=>await Up(await Down(c));
 void Draft(string x,string z)
 {
  var a=Find<LineEdit>("WorldMapCoordinateX");var b=Find<LineEdit>("WorldMapCoordinateZ");
  a.Text=x;a.EmitSignal(LineEdit.SignalName.TextChanged,x);b.Text=z;b.EmitSignal(LineEdit.SignalName.TextChanged,z);
 }
 static string R(double d)=>d.ToString("R",CultureInfo.InvariantCulture);
 async Task Open(uint id,int width,bool isolated)
 {
  view.Close();GetTree().Root.Size=new(width,900);GetTree().Root.ContentScaleSize=new(width,900);await Frames();
  var map=OriginalWorldMapLocalMap.Resolve(id)!;
  view.SetCatalog(new("bounds-native",[new(id,map.Name)],[],[]));
  view.SetLocation(id,(map.MinX+map.MaxX)/2,(map.MinZ+map.MaxZ)/2,++epoch);Check(view.Open(),"fixture view opens");await Frames();
  // The directory button has the same pointer route; no travel is invoked.
  var button=Find<Button>("WorldMapSelect_"+id);
  var pos=button.GetGlobalRect().GetCenter();
  GetViewport().PushInput(new InputEventMouseMotion{Position=pos,GlobalPosition=pos},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
  await Up(pos);
  if(isolated)
  {
   Check(!Godot.FileAccess.FileExists(map.TexturePath),"isolated map has no source image; no normal coordinate path claimed");
   Check(!Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"),"normal missing-image path does not expose coordinates");
   var state=(WorldMapWindowState)typeof(ConfiguredWorldMapView).GetField("_state",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(view)!;
   typeof(ConfiguredWorldMapView).GetMethod("BuildCoordinateWalk",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,[map,state.ViewGeneration]);await Frames();
  }
 }
 async Task TextGeometry(uint id,int width,bool isolated)
 {
  await Open(id,width,isolated);var map=OriginalWorldMapLocalMap.Resolve(id)!;string bounds=WorldMapCoordinateBounds.Describe(map);
  var x=Find<LineEdit>("WorldMapCoordinateX");var z=Find<LineEdit>("WorldMapCoordinateZ");int before=requests.Count;
  Check(x.GetTooltip().Contains("范围："+bounds+"。")&&z.GetTooltip().Contains("范围："+bounds+"。"),"native tooltip preserves entire exact bounds");
  Draft("NaN",R((map.MinZ+map.MaxZ)/2));await Frames();var hint=Find<Label>("WorldMapCoordinateHint");
  Check(hint.Text=="请输入范围内的有限数字（小数点用 .）："+bounds,"invalid native hint preserves entire exact bounds");
  Check(Find<Button>("WorldMapCoordinateWalk").Disabled&&requests.Count==before,"invalid editing cannot send");
  var scroll=Find<ScrollContainer>("WorldMapDetailsScroll");scroll.EnsureControlVisible(hint);await Frames();
  var rect=hint.GetGlobalRect();var page=scroll.GetGlobalRect();
  Check(rect.Size.X>0&&rect.Size.Y>0&&rect.Position.X>=page.Position.X-1&&rect.End.X<=page.End.X+1,"hint horizontal geometry inside detail viewport");
  Check(hint.VisibleRatio==1&&hint.VisibleCharacters==-1,"hint does not truncate characters");
  if(width==560)Check(hint.GetLineCount()>1&&rect.Size.Y>=hint.GetLineHeight()*hint.GetLineCount(),"narrow hint wraps full text with enough height");
  geometry.Add(new{id,width,isolatedCoordinateControls=isolated,sourceImageAvailable=!isolated,bounds,text=hint.Text,lines=hint.GetLineCount(),x=rect.Position.X,y=rect.Position.Y,w=rect.Size.X,h=rect.Size.Y});
  if(isolated){Check(requests.Count==before,"isolated longest source text is display-only");return;}
  var points=new[]{(map.MinX,(map.MinZ+map.MaxZ)/2),(map.MaxX,(map.MinZ+map.MaxZ)/2),((map.MinX+map.MaxX)/2,map.MinZ),((map.MinX+map.MaxX)/2,map.MaxZ)};
  foreach(var (px,pz) in points)
  {
   Draft(R(px),R(pz));await Frames();var submit=Find<Button>("WorldMapCoordinateWalk");Check(!submit.Disabled,"displayed endpoint admissible in real fields");
   int count=requests.Count;await Click(submit);Check(requests.Count==count+1&&requests[^1]==new WorldMapPointWalkSelection(id,epoch,px,pz),"native request matches original endpoint exactly");
   Check(!view.CurrentPointRequest(requests[^1]),"request ownership expires after synchronous dispatch");
  }
  Draft(R(Math.BitDecrement(map.MinX)),R((map.MinZ+map.MaxZ)/2));Check(Find<Button>("WorldMapCoordinateWalk").Disabled,"next representable out-of-bounds stays rejected");
  Draft(R((map.MinX+map.MaxX)/2),R((map.MinZ+map.MaxZ)/2));before=requests.Count;
  await Click(Find<LineEdit>("WorldMapCoordinateX"));
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false},true);await Frames();
  Check(requests.Count==before,"coordinate Enter never sends");
 }
 public override async void _Ready(){try{
  using var receipt=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCoordinateBoundsNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())Check(docs.Any(d=>d.Path==row.Name&&d.Hash==row.Value.GetString()),"current compiled source: "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(WorldMapCoordinateBounds).Assembly==typeof(Probe).Assembly,"actual current View and formatter ownership");
  GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
  view.PointWalkRequested+=p=>{Check(view.CurrentPointRequest(p),"native request current during dispatch");requests.Add(p);};
  var maps=Enumerable.Range(1,600).Select(i=>OriginalWorldMapLocalMap.Resolve((uint)i)).OfType<OriginalWorldMapLocalMap>().ToArray();
  var font=view.GetThemeDefaultFont();float Width(OriginalWorldMapLocalMap map)=>font.GetStringSize(WorldMapCoordinateBounds.Describe(map),fontSize:14).X;
  var longest=maps.OrderByDescending(Width).First();var available=maps.Where(m=>Godot.FileAccess.FileExists(m.TexturePath)).OrderByDescending(Width).First();
  Check(longest.MapId==163,"widest source bounds from all 173 maps");Check(available.MapId==86,"widest source bounds among retained playable-image fixture");
  foreach(int width in new[]{1920,560})foreach(uint id in new uint[]{2,14,86})await TextGeometry(id,width,false);
  foreach(int width in new[]{1920,560})await TextGeometry(longest.MapId,width,true);
  await Open(2,560,false);var submit=Find<Button>("WorldMapCoordinateWalk");int before=requests.Count;
  var at=await Down(submit);view.Close();submit.EmitSignal(Button.SignalName.Pressed);await Up(at);Check(requests.Count==before,"closed/replaced control callback cannot send");
  await Open(2,560,false);submit=Find<Button>("WorldMapCoordinateWalk");at=await Down(submit);
  var m=OriginalWorldMapLocalMap.Resolve(2)!;view.SetLocation(2,(m.MinX+m.MaxX)/2,(m.MinZ+m.MaxZ)/2,++epoch);submit.EmitSignal(Button.SignalName.Pressed);await Up(at);
  Check(!view.IsOpen&&requests.Count==before,"changed owner retires held activation");
  view.Free();canvas.Free();
  File.WriteAllText(ProjectSettings.GlobalizePath("res://geometry.json"),JsonSerializer.Serialize(geometry,new JsonSerializerOptions{WriteIndented=true}));
  var result=new{checks,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),normalMaps=new uint[]{2,14,86},isolatedNoImageMap=163,nativeTextAndGeometry=true,normalPointerAndEnter=true,mainInvoked=false,serverInvoked=false,visualAccepted=false};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result));GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
