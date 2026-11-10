using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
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
 void Type(LineEdit field,string text)
 {
  field.GrabFocus();field.Edit();field.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char ch in text){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
  Check(field.Text==text,"actual engine typing writes latest text");
 }
 void Enter(){GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=false},true);}
 bool Highlight()=>Nodes(view).OfType<Control>().Any(n=>n.Name=="WorldMapEntityPointPreview"&&n.Visible);
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapRuntimePointNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"closed","open-remote","epoch","catalog","hash","entity","prototype","spawn","scope","deferred-owner","deferred-catalog","deferred-close","deferred-scope","double-intent","close-reopen","retired-owner","retired-rebind","location-only","catalog-only","gate-before","gate-after","reentrant-close","deferred-live","retired-old-intent","reverse-bind","reentrant-catalog"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   using var source=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-row.json")));var src=source.RootElement;
   var row=new WorldMapCatalogNpc(src.GetProperty("mapId").GetUInt32(),src.GetProperty("spawnId").GetUInt32(),src.GetProperty("name").GetString()!,
    src.GetProperty("sourcePosition").GetProperty("x").GetDouble(),src.GetProperty("sourcePosition").GetProperty("z").GetDouble(),SourceNpc:true,EntityId:src.GetProperty("entityId").GetUInt32(),PrototypeId:src.GetProperty("prototypeId").GetUInt32(),SourceRecordSha256:src.GetProperty("sourceRecordSha256").GetString()!);
   var catalog=new WorldMapCatalog("source-point",[new(1,"新手村武林盟"),new(2,"成都")],[],[row]);
   var replacement=new WorldMapCatalog("source-point",catalog.Maps,[],[row]);
   view.SetCatalog(catalog);view.SetLocation(2,50,50,1);
   if(scenario=="open-remote"){Check(view.Open(),"existing map opened");await Frames();Call("SelectDetail",(uint)2,null);await Frames();}
   long epoch=1;uint spawn=row.SpawnId,entity=row.EntityId,prototype=row.PrototypeId;string hash=row.SourceRecordSha256;var intendedCatalog=catalog;
   bool live=true;Func<bool> gate=()=>live;
   if(scenario=="epoch")epoch=2;
   if(scenario=="catalog")intendedCatalog=replacement;
   if(scenario=="hash")hash=new string('a',64);
   if(scenario=="entity")entity++;
   if(scenario=="prototype")prototype++;
   if(scenario=="spawn")spawn++;
   if(scenario=="scope")view.SetExperimentalMapScope(new uint[]{2},false,"fixture scope");
   if(scenario=="gate-before")live=false;
   if(scenario is "retired-owner" or "retired-rebind" or "location-only"){view.RetireSourcePointOwner();if(scenario=="location-only")view.SetLocation(2,50,50,1);}
   if(scenario=="retired-rebind"){view.SetCatalog(catalog);view.SetLocation(2,50,50,1);}
   if(scenario=="catalog-only")view.SetCatalog(catalog);
   if(scenario=="reverse-bind"){view.RetireSourcePointOwner();view.SetLocation(2,50,50,1);view.SetCatalog(catalog);}
   bool invalid=new[]{"epoch","catalog","hash","entity","prototype","spawn","scope","gate-before","retired-owner","location-only","catalog-only","reverse-bind"}.Contains(scenario);
   bool captured=view.TryCaptureSourcePointIntent(intendedCatalog,epoch,1,spawn,entity,prototype,hash,gate,out var intent);
   Check(captured!=invalid,"capture requires exact source, complete binding, live predicate");
   if(scenario=="gate-after")live=false;
   if(scenario=="retired-old-intent")view.RetireSourcePointOwner();
   if(scenario=="close-reopen")
   {
    view.Close();Check(!view.TryOpenSourcePoint(intent!),"ordinary Close permanently retires prior intent");
    Check(view.TryCaptureSourcePointIntent(catalog,1,1,spawn,entity,prototype,hash,gate,out intent),"ordinary close permits new same-owner capture");
   }
   if(scenario=="reentrant-close")view.OpenChanged+=opened=>{if(opened)view.Close();};
   if(scenario=="reentrant-catalog")view.OpenChanged+=opened=>{if(opened)view.SetCatalog(replacement);};
   bool accepted=captured&&view.TryOpenSourcePoint(intent!);Check(accepted==(!invalid&&scenario is not ("gate-after" or "retired-old-intent")),"acceptance distinguishes preflight refusal from begun UI flow");
   invalid|=scenario is "gate-after" or "retired-old-intent";
   if(invalid){Check(!view.IsOpen,"invalid intent does not open or change map");}
   else
   {
    if(scenario=="deferred-live")live=false;
    if(scenario=="deferred-owner")view.SetLocation(2,50,50,2);
    if(scenario=="deferred-catalog")view.SetCatalog(replacement);
    if(scenario=="deferred-close")view.Close();
    if(scenario=="deferred-scope")view.SetExperimentalMapScope(new uint[]{2},false,"fixture changed scope");
    if(scenario=="double-intent")Check(view.TryOpenSourcePoint(intent!),"second explicit intent accepted with new generation");
    await Frames();
    if(scenario.StartsWith("deferred-")||scenario is "reentrant-close" or "reentrant-catalog")Check(!Highlight(),"stale queued source callback cannot revive marker");
    else
    {
     Check(view.IsOpen&&Highlight(),"exact source point opens map and marks configuration point");
     Check(Find<LineEdit>("WorldMapEntitySearch").Text=="#13154","exact source query shown");
     Check(Find<Label>("WorldMapSourcePointNotice").Text.Contains("少林方丈玄慈")&&Find<Label>("WorldMapSourcePointNotice").Text.Contains("不走近"),"persistent named read-only outcome");
     var gold=Find<Control>("WorldMapEntityPointPreview");var map=OriginalWorldMapLocalMap.Resolve(1)!;var size=Get<Vector2>("_detailImageSize");
     var expected=new Vector2((float)((row.X-map.MinX)/(map.MaxX-map.MinX)*size.X),(float)((1-(row.Z-map.MinZ)/(map.MaxZ-map.MinZ))*size.Y));
     Check((gold.Position+gold.Size/2).DistanceTo(expected)<.02f,"gold point uses exact original source coordinates");
    }
   }
   Check(requests==0,"public source API emits zero gameplay requests");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="real owner/provider/pose state in dependency shell; public source-only API with issued lease, real Xuanci identity, fixture live predicate and retirement; not quest adapter; not fullMain/OS/server"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
