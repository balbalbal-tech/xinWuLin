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
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapRouteFirstNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  using var source=JsonDocument.Parse(File.ReadAllText("source-entry.json"));var original=source.RootElement;
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"source198","guide","multihop","moved","reverse","blocked","unknown-first","unknown-later","bounds","no-calibration","owner","catalog","scope","close"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   uint current=scenario=="no-calibration"?65535u:2u;uint destination=scenario=="source198"?3u:25u;
   var first=new WorldMapCatalogPortal("source-A",current,700,"Entry A",20,20,3,"NEW-worlddb-retained-portal-link-v1");
   if(scenario=="guide")first=first with{Key="guide-A",Provenance="NEW-configured-map-guide-network-v1"};
   if(scenario=="source198")first=new(original.GetProperty("key").GetString()!,2,198,original.GetProperty("name").GetString()!,original.GetProperty("x").GetDouble(),original.GetProperty("z").GetDouble(),3,original.GetProperty("rule").GetString()!);
   if(scenario=="bounds")first=first with{X=OriginalWorldMapLocalMap.Resolve(2)!.MaxX+1};
   if(scenario=="blocked")first=first with{Available=false};
   if(scenario=="unknown-first")first=first with{Available=false,AvailabilityKnown=false};
   var later=new WorldMapCatalogPortal("later",3,701,"Later",30,30,25);
   if(scenario=="unknown-later")later=later with{Available=false,AvailabilityKnown=false};
   var rows=new List<WorldMapCatalogPortal>{first,later};
   WorldMapCatalogPortal expected=first;
   if(scenario=="moved")
   {
    var other=new WorldMapCatalogPortal("same-spawn-different-key",2,700,"Entry B",130,65,11,"NEW-configured-map-guide-network-v1");rows.Add(other);rows.Add(new("laterB",11,702,"Later B",30,30,25));expected=other;
   }
   if(scenario=="reverse")rows=[new("reverse",25,703,"Reverse only",20,20,2)];
   WorldMapCatalog Make()=>new("route-source",[new(2,"成都"),new(3,"府南"),new(11,"府北"),new(25,"泉州"),new(65535,"未知图")],rows,[]);
   var catalog=Make();view.SetCatalog(catalog);view.SetLocation(current,20,20,7);Check(view.Open(),"open");await Frames();Call("SelectDetail",destination,null);await Frames();
   var button=Find<Button>("WorldMapRouteFirstEntry");Check(button.Size.X<=width-40,"new button width fits");
   if(scenario=="moved")
   {
    Find<Button>("WorldMapShowRoutePreview").EmitSignal(BaseButton.SignalName.Pressed);Check(Find<Label>("WorldMapRoutePreviewText").Text.Contains("Entry A"),"old snapshot A before actor moves");
    view.SetLocation(2,130,65,7);
   }
   for(Node? p=button.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer sc){sc.EnsureControlVisible(button);await Frames();}
   Click(button);
   bool retire=scenario is "owner" or "catalog" or "scope" or "close";
   if(retire)
   {
    if(scenario=="owner")view.SetLocation(current,20,20,8);
    if(scenario=="catalog")view.SetCatalog(Make());
    if(scenario=="scope")view.SetExperimentalMapScope(new uint[]{2,3,25},false,"route test restricted");
    if(scenario=="close")view.Close();
    button.EmitSignal(BaseButton.SignalName.Pressed);await Frames();
    Check(!Nodes(view).OfType<Control>().Any(n=>n.Name=="WorldMapEntityPointPreview"&&n.Visible),"deferred old route cannot highlight "+scenario);
    if(scenario is "owner" or "close")Check(!view.IsOpen,"old route cannot reopen");
   }
   else
   {
    await Frames();bool success=scenario is not ("reverse" or "blocked" or "unknown-first" or "bounds" or "no-calibration");
    Check(Get<WorldMapWindowState>("_state").SelectedMapId==(success?current:destination),"only valid first entry opens current image");
    if(success)
    {
     var notice=Find<Label>("WorldMapRouteFirstNotice");Check(notice.Text.Contains(expected.Name)&&notice.Text.Contains("不走近或传送"),"synchronized read-only explanation");
     var marker=Find<Control>("WorldMapEntityPointPreview");Check(marker.Visible,"explicit first marker shown");
     var size=Get<Vector2>("_detailImageSize");var scroll=Find<ScrollContainer>("WorldMapLocalImageScroll");
     Check(WorldMapPortalPreview.TryLocate(catalog,current,expected,OriginalWorldMapLocalMap.Resolve(current),size.X,size.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,null,out var target),"exact expected catalog record resolves");
     Check(Math.Abs(marker.Position.X+marker.Size.X/2-target.X)<.1&&Math.Abs(marker.Position.Y+marker.Size.Y/2-target.Y)<.1,"same spawn never substitutes wrong key or point");
     if(scenario=="moved")Check(notice.Text.Contains("NEW 导游网络")&&!notice.Text.Contains("首段入口：Entry A"),"click refreshed A explanation to B");
     if(scenario=="source198")Check(notice.Text.Contains("保留的来源传送连接"),"historical source provenance retained");
     if(scenario=="unknown-later")Check(notice.Text.Contains("尚未在来源地图验证"),"future unknown not permission");
    }
    else Check(!Nodes(view).Any(n=>n.Name=="WorldMapRouteFirstNotice"),"failed route has no fabricated first entry");
   }
   Check(requests==0,"all three gameplay channels zero");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="actual engine route-button mouse clicks; synthetic lifecycle/setup and historical source198 fields; not OS/Main/server"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
