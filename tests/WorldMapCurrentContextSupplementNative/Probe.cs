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
 async Task ClickItem(ItemList list,MouseButton button)
 {
  for(Node? n=list.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(list);await Frames();}
  var at=list.GlobalPosition+list.GetItemRect(0).GetCenter();Check(list.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"source row visible");
  for(Node? n=list.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"row inside clip");
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=true,ButtonMask=button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=false},true);await Frames();
 }
 WorldMapCatalog Catalog()=>new("current-context",[new(2,"成都"),new(25,"泉州")],[],
  Enumerable.Range(1,125).Select(i=>new WorldMapCatalogNpc(2,(uint)i,"Book "+i,50+i*.01,50,Monster:true,PrototypeId:123)).ToArray());
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCurrentContextSupplementNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB pin "+p.Name);
  using var data=JsonDocument.Parse(File.ReadAllText("../../server/data/unity_npcs.json"));
  var rows=data.RootElement.GetProperty("npcs").EnumerateArray().Where(e=>e.GetProperty("spawn").GetProperty("map_id").GetUInt32()==25).Select(e=>
  {var p=e.GetProperty("spawn");return new WorldMapCatalogNpc(25,p.GetProperty("spawnId").GetUInt32(),e.GetProperty("name").GetString()!,p.GetProperty("x").GetDouble(),p.GetProperty("z").GetDouble(),SourceNpc:true,EntityId:p.GetProperty("spawnId").GetUInt32(),PrototypeId:p.GetProperty("entry").GetUInt32(),SourceRecordSha256:new string('a',64));}).ToArray();
  var catalogue=new WorldMapCatalog("source25",[new(2,"成都"),new(25,"泉州")],[],rows);
  var expected=WorldMapCuratedNpc.Find(catalogue,25).Select(x=>x.SpawnId).ToArray();Check(rows.Length==65&&expected.Length==51,"verified export subset65/51");
  foreach(int width in new[]{1920,560})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(catalogue);view.SetLocation(25,20,30,7);Check(view.Open(),"open curated context");await Frames();
   Call("SelectDetail",(uint)25,null);await Frames();
   var oldAll=Find<ItemList>("WorldMapNpcList");Set("_npcKind",WorldMapEntityKind.Curated);Call("BuildWindow");
   oldAll.EmitSignal(ItemList.SignalName.ItemClicked,0L,Vector2.Zero,(long)MouseButton.Left);Check(requests==0,"old all-mode NPC callback retired at curated rebuild");await Frames();
   var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==51,"curated51 before departure");
   for(int i=0;i<51;i++)Check(list.GetItemText(i).Contains("["+expected[i]+"]"),"exact curated current identity/order");
   var field=Find<LineEdit>("WorldMapEntitySearch");field.Text="#22611";field.EmitSignal(LineEdit.SignalName.TextChanged,"#22611");await Frames();
   Set("_localZoomStep",3);Call("BuildWindow");await Frames();list=Find<ItemList>("WorldMapNpcList");
   Call("SelectDetail",(uint)2,null);list.EmitSignal(ItemList.SignalName.ItemClicked,0L,Vector2.Zero,(long)MouseButton.Left);Check(requests==0,"departed curated callback retired");await Frames();
   Click(Find<Button>("WorldMapReturnCurrentContext"));await Frames();
   Check(Get<WorldMapEntityKind>("_npcKind")==WorldMapEntityKind.Curated&&Get<int>("_localZoomStep")==3,"restored curated filter and zoom");
   Check(Find<LineEdit>("WorldMapEntitySearch").Text=="#22611","restored curated live query");
   list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains("[22611]"),"fresh exact curated candidate");
   Check(!Find<Control>("WorldMapEntityPointPreview").Visible,"no highlight restored automatically");
   await ClickItem(list,MouseButton.Left);Check(requests==0,"returned curated left stays read-only");Check(Find<Control>("WorldMapEntityPointPreview").Visible,"actual curated left locates");
   await ClickItem(list,MouseButton.Right);Check(requests==0,"returned curated right stays read-only");
   view.Close();view.SetLocation(2,50,50,7);Check(view.Open(),"same owner new current2 open");await Frames();Call("SelectDetail",(uint)2,null);await Frames();Call("SelectDetail",(uint)25,null);await Frames();
   var oldReturn=Find<Button>("WorldMapReturnCurrentContext");view.SetLocation(25,20,30,7);oldReturn.EmitSignal(BaseButton.SignalName.Pressed);
   Check(Field("_currentMapContext").GetValue(view) is null&&!view.IsOpen,"same owner current2 to25 retires context and cannot reopen");await Frames();
   Check(requests==0,"all channels zero throughout");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="synthetic state setup; actual return/current-position mouse clicks; not Main or OS"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
