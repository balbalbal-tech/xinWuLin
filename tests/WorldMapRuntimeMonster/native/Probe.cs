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
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapRuntimeMonsterNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"lease","receive","transport","death","life","catalog","source","map","query","close","directory","portal-preview","portal-locate"})
  {
   if(scenario=="directory"&&width==560)continue; // directory is intentionally hidden in narrow detail
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   var row=new WorldMapCatalogNpc(2,100,"Monster",10,20,Monster:true,EntityId:1,PrototypeId:9,SourceRecordSha256:new string('c',64));
   var catalog=new WorldMapCatalog("runtime-monster",[new(2,"成都"),new(25,"泉州")],[new("fixture-portal",2,77,"Portal",20,30,25)],[row]);
   view.SetCatalog(catalog);view.SetLocation(2,50,50,1);var main=new NewConfiguredWorldMain();main.Install(view,catalog);
   Check(view.Open(),"open");await Frames();Call("SelectDetail",(uint)2,null);await Frames();
   var input=Find<LineEdit>("WorldMapEntitySearch");for(Node? p=input.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer scroll){scroll.EnsureControlVisible(input);await Frames();}
   Type(input,"#100");Enter();await Frames();
   var label=Find<Label>("WorldMapRuntimeMonsterNotice");Check(label.Visible&&label.Text.Contains("服务端最近确认位置：X 45.0 / Z 55.0"),"actual Main capture + TryPose to selected UI");
   Check(label.Text.Contains("只读快照")&&label.Size.X<=width-40,"runtime meaning and width");
   var sourceMarker=Find<Control>("WorldMapNpcMarker_100");var originalPosition=sourceMarker.Position;
   var sourceList=Find<ItemList>("WorldMapNpcList");Check(sourceList.GetItemText(0).Contains("来源出生点 X 10.0 / Z 20.0"),"spawn rows untouched by pose");
   if(scenario=="lease")
   {
    main.Time(1099);await Frames();Check(label.Text.Contains("X 45.0"),"UI999ms still confirmed");
    main.Time(1100);await Frames();Check(!label.Text.Contains("X 45.0")&&label.Text.Contains("仅保留来源出生点"),"UI1000ms coordinates removed");
    Check(ReferenceEquals(input,Find<LineEdit>("WorldMapEntitySearch"))&&ReferenceEquals(label,Find<Label>("WorldMapRuntimeMonsterNotice")),"expiry no window rebuild");
    main.Time(1200);Check(main.Full(2,46,56),"real full sameowner refresh");await Frames();Check(label.Text.Contains("X 46.0 / Z 56.0"),"fresh same life can recover");
   }
   else if(scenario is "portal-preview" or "portal-locate")
   {
    Check(label.Text.Contains("选中怪物：Monster [出生点 100]"),"runtime label explicitly names selected source identity");
    var portal=Find<Button>(scenario=="portal-preview"?"WorldMapPortalPreview_77":"WorldMapLocatePortal_77");
    for(Node? p=portal.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer outer){outer.EnsureControlVisible(portal);await Frames();}
    Click(portal);await Frames();Check(!label.Visible&&!label.Text.Contains("X 45.0"),"explicit portal locate retires old monster reader");
    Type(input,"#100");Enter();await Frames();Check(label.Visible&&label.Text.Contains("X 45.0 / Z 55.0")&&label.Text.Contains("出生点 100"),"monster explicitly reselected after portal");
   }
   else if(scenario=="directory")
   {
    var directory=Find<LineEdit>("WorldMapSearch");Check(directory.IsVisibleInTree(),"wide detail directory available");
    Type(directory,"成都");await Frames();
    Check(ReferenceEquals(label,Find<Label>("WorldMapRuntimeMonsterNotice"))&&label.Visible,"directory refilter retains live notice reference");
    Type(input,"#100");Enter();await Frames();Check(label.Visible&&label.Text.Contains("X 45.0 / Z 55.0"),"monster can be explicitly reselected after directory filter");
   }
   else if(scenario=="query"){Type(input,"missing");await Frames();Check(!label.Visible,"new query retires selected runtime detail");}
   else if(scenario=="close"){view.Close();await Frames();Check(!view.IsOpen,"close retires reader");}
   else
   {
    main.Retire(scenario);await Frames();Check(!label.Text.Contains("X 45.0")&&label.Text.Contains("仅保留来源出生点"),"Main identity/life failure removes coordinates "+scenario);
    Check(ReferenceEquals(input,Find<LineEdit>("WorldMapEntitySearch")),"retirement no window rebuild");
   }
   if(scenario!="close")Check(sourceMarker.Position==originalPosition,"static marker never moved to runtime pose");
   Check(requests==0,"position provider never sends actions");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="real pose state, exact Main owner/provider/source match in dependency shell; actual Enter; not fullMain/OS/server"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
