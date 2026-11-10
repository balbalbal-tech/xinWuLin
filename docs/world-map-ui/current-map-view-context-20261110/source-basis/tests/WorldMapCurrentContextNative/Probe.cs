using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,requests;
 void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 FieldInfo Field(string n)=>typeof(ConfiguredWorldMapView).GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!;
 void Set(string n,object v)=>Field(n).SetValue(view,v);
 T Get<T>(string n)=>(T)Field(n).GetValue(view)!;
 void Call(string n,params object?[] args)=>typeof(ConfiguredWorldMapView).GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(view,args);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Click(Control c)
 {
  var at=c.GetGlobalRect().GetCenter();Check(c.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"visible click "+c.Name);
  for(Node? n=c.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"unclipped click "+c.Name);
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left},true);
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);
 }
 WorldMapCatalog Catalog()=>new("current-context",[new(2,"成都"),new(25,"泉州")],[],
  Enumerable.Range(1,125).Select(i=>new WorldMapCatalogNpc(2,(uint)i,"Book "+i,50+i*.01,50,Monster:true,PrototypeId:123)).ToArray());
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCurrentContextNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"roundtrip","latest-text","catalog","owner","scope","close"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   var catalog=Catalog();view.SetCatalog(catalog);view.SetLocation(2,50,50,7);Check(view.Open(),"open");await Frames();
   // Setup calls deliberately isolate return UI; not claimed as directory keyboard validation.
   Call("SelectDetail",(uint)2,null);await Frames();Set("_npcKind",WorldMapEntityKind.Monster);Set("_npcQuery","Book");Set("_npcPage",1);Set("_localZoomStep",4);Call("BuildWindow");await Frames();
   var scroll=Find<ScrollContainer>("WorldMapLocalImageScroll");scroll.ScrollHorizontal=75;scroll.ScrollVertical=20;await Frames();
   var size=Get<Vector2>("_detailImageSize");Check(WorldMapLocalZoom.TryViewportCenter(size.X,size.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,scroll.ScrollHorizontal,scroll.ScrollVertical,out var center),"capture valid center");
   var input=Find<LineEdit>("WorldMapEntitySearch");if(scenario=="latest-text")input.Text="#123";
   Call("SelectDetail",(uint)25,null);await Frames();var back=Find<Button>("WorldMapReturnCurrentContext");
   Check(back.GetGlobalRect().Size.X<=width-40,"return width bounded");
   if(scenario=="roundtrip"||scenario=="latest-text")
   {
    Click(back);await Frames();Check(Get<bool>("_detail"),"return detail");Check(Get<WorldMapEntityKind>("_npcKind")==WorldMapEntityKind.Monster,"restore kind");Check(Get<int>("_localZoomStep")==4,"restore zoom");
    var list=Find<ItemList>("WorldMapNpcList");Check(Find<LineEdit>("WorldMapEntitySearch").Text==(scenario=="latest-text"?"#123":"Book"),"restore live query");
    Check(Get<int>("_npcPage")== (scenario=="latest-text"?0:1),"page clamped against fresh filtered rows");Check(list.ItemCount==(scenario=="latest-text"?1:60),"current rows rebuilt");
    if(scenario=="latest-text")Check(list.GetItemText(0).Contains("[123]"),"latest exact identity");
    var restored=Find<ScrollContainer>("WorldMapLocalImageScroll");var restoredSize=Get<Vector2>("_detailImageSize");Check(WorldMapLocalZoom.TryRestoreViewportCenter(center,restoredSize.X,restoredSize.Y,restored.GetHScrollBar().Page,restored.GetVScrollBar().Page,out var target),"restore target valid");
    Check(Math.Abs(restored.ScrollHorizontal-target.Horizontal)<2&&Math.Abs(restored.ScrollVertical-target.Vertical)<2,"read-only viewport restored");
    Check(!Find<Control>("WorldMapEntityPointPreview").Visible,"no preview permission restored");
    Call("SelectDetail",(uint)25,null);await Frames();var current=Nodes(view).OfType<Button>().Single(b=>b.Text=="当前位置");Click(current);await Frames();Check(Get<int>("_localZoomStep")==0&&Find<LineEdit>("WorldMapEntitySearch").Text=="","old current-position action remains reset");
   }
   else
   {
    // Preserve the original callback delegate directly, then invalidate the owner's snapshot.
    // Native node may be freed by three frames; invoke while queued deletion is pending only.
    if(scenario=="catalog")view.SetCatalog(Catalog());
    if(scenario=="scope")view.SetExperimentalMapScope(new uint[]{2,25},false,"fixture scope");
    if(scenario=="owner")view.SetLocation(2,50,50,8);
    if(scenario=="close")view.Close();
    back.EmitSignal(BaseButton.SignalName.Pressed);
    Check(Field("_currentMapContext").GetValue(view) is null,"context retired "+scenario);
    await Frames();
    if(scenario is "owner" or "close")Check(!view.IsOpen,"old callback cannot reopen");
    else Check(!Nodes(view).Any(n=>n.Name=="WorldMapReturnCurrentContext"),"retired entry absent");
   }
   Check(requests==0,"all three request channels quiet");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="synthetic state setup; actual return/current-position mouse clicks; not Main or OS"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
