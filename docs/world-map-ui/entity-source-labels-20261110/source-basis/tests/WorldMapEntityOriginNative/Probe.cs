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
 void Type(LineEdit field,string text)
 {
  field.GrabFocus();field.Edit();field.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char ch in text){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
  Check(field.Text==text,"actual engine typing writes latest text");
 }
 void Enter(){GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=false},true);}
 bool Highlight()=>Nodes(view).OfType<Control>().Any(n=>n.Name=="WorldMapEntityPointPreview"&&n.Visible);
 async Task ClickItem(ItemList list,MouseButton button)
 {
  for(Node? n=list.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(list);await Frames();}
  var at=list.GlobalPosition+list.GetItemRect(0).GetCenter();Check(list.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"source row visible");
  for(Node? n=list.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"row inside clip");
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=true,ButtonMask=button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=false},true);await Frames();
 }
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapEntityOriginNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  using var source=JsonDocument.Parse(File.ReadAllText("../../server/data/unity_npcs.json"));
  var sourceRows=source.RootElement.GetProperty("npcs").EnumerateArray().Where(e=>e.GetProperty("spawn").GetProperty("map_id").GetUInt32()==25).Select(e=>
  {var p=e.GetProperty("spawn");return new WorldMapCatalogNpc(25,p.GetProperty("spawnId").GetUInt32(),e.GetProperty("name").GetString()!,p.GetProperty("x").GetDouble(),p.GetProperty("z").GetDouble(),SourceNpc:true,EntityId:p.GetProperty("spawnId").GetUInt32(),PrototypeId:p.GetProperty("entry").GetUInt32(),SourceRecordSha256:new string('a',64));}).ToArray();
  var monster=new WorldMapCatalogNpc(25,900001,"Moving test monster",20,30,Monster:true,PrototypeId:900);
  var other=new WorldMapCatalogNpc(25,900002,"Other configured point",22,32);
  var rows=sourceRows.Concat(new[]{monster,other}).ToArray();
  foreach(int width in new[]{1920,560})
  {
   int baseline=requests;GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests+=100;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests+=1000;
   view.SetCatalog(new("origin-labels",[new(25,"泉州")],[],rows));view.SetLocation(25,20,30,7);Check(view.Open(),"open");await Frames();Call("SelectDetail",(uint)25,null);await Frames();
   var legend=Find<Label>("WorldMapEntitySourceLegend");Check(legend.IsVisibleInTree()&&legend.Size.X<=width-40,"legend visible layout width");
   Check(legend.Text.Contains("怪物＝来源出生点")&&legend.Text.Contains("NPC/其他＝来源配置点")&&legend.Text.Contains("未接入实体运行时位置或生死状态"),"persistent distinction no live claim");
   Check(Find<LineEdit>("WorldMapEntitySearch").TooltipText.Contains("未接入实体运行时位置或生死状态"),"query explains source not runtime");
   foreach(var row in rows)
   {
    var marker=Find<Control>("WorldMapNpcMarker_"+row.SpawnId);
    Check(marker.TooltipText.Contains(row.Monster?"来源出生点":"来源配置点"),"each actual marker source label");
    Check(marker.TooltipText.Contains("未接入实体运行时位置或生死状态"),"each marker no live claim");
   }
   foreach(var tuple in new[]{(Id:22611u,Label:"来源配置点"),(Id:900001u,Label:"来源出生点"),(Id:900002u,Label:"来源配置点")})
   {
    var field=Find<LineEdit>("WorldMapEntitySearch");
    for(Node? n=field.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(field);await Frames();}
    Type(field,"#"+tuple.Id);Enter();await Frames();
    var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains(tuple.Label),"visible source row label");
    Check(list.GetItemText(0).Contains("["+tuple.Id+"]"),"no identity altered");Check(Highlight(),"explicit read-only location still works");
    var notice=Find<Label>("WorldMapNpcActionNotice");Check(notice.Text.Contains("NEW "+tuple.Label)&&notice.Text.Contains("未接入实体运行时位置或生死状态"),"preview same source terminology");
    Check(Find<OptionButton>("WorldMapEntityPointPicker").GetItemText(1).Contains(tuple.Label),"picker same source terminology");Check(requests==baseline,"labels and Enter no new request");
   }
   var input=Find<LineEdit>("WorldMapEntitySearch");Type(input,"#22611");await Frames();await ClickItem(Find<ItemList>("WorldMapNpcList"),MouseButton.Left);Check(requests==baseline+1,"ordinary NPC existing left-click event positive control");
   var kind=Find<OptionButton>("WorldMapEntityKind");kind.Select(4);kind.EmitSignal(OptionButton.SignalName.ItemSelected,4L);await Frames();
   input=Find<LineEdit>("WorldMapEntitySearch");Type(input,"");await Frames();var curated=Find<ItemList>("WorldMapNpcList");Check(curated.ItemCount==51,"real curated51 remains source subset");
   for(int i=0;i<curated.ItemCount;i++)Check(curated.GetItemText(i).Contains("来源配置点"),"curated row explicit source label");
   Type(input,"#22611");Enter();await Frames();await ClickItem(Find<ItemList>("WorldMapNpcList"),MouseButton.Left);Check(requests==baseline+1,"curated left remains read-only");
   Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("NEW 来源配置点"),"curated location language");view.Free();canvas.Free();await Frames();
  }
  Check(requests==2,"only two explicit old NPC positive controls, no point or portal request");
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="labels only; two old NPC click controls; actual engine Enter and clicks; no runtime pose feed or fullMain"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
