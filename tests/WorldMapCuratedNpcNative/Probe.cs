using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,npc,point,portal;
 void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Control target,MouseButton button=MouseButton.Left,int? item=null)
 {
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(target);await Frames();}
  Vector2 at=item is int index?target.GlobalPosition+((ItemList)target).GetItemRect(index).GetCenter():target.GetGlobalRect().GetCenter();
  Check(target.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"physical click target visible "+target.Name);
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"physical target inside clip "+target.Name);
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=true,ButtonMask=button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=false},true);await Frames();
 }
 void Query(string text){var field=Find<LineEdit>("WorldMapEntitySearch");field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}
 void Kind(WorldMapEntityKind kind){var field=Find<OptionButton>("WorldMapEntityKind");field.Select((int)kind);field.EmitSignal(OptionButton.SignalName.ItemSelected,(long)kind);}
 public override async void _Ready(){try{
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapCuratedNpcNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"paired PDB");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"compiled source "+p.Name);
  using var data=JsonDocument.Parse(File.ReadAllText("../../server/data/unity_npcs.json"));
  var rows=data.RootElement.GetProperty("npcs").EnumerateArray().Where(e=>e.GetProperty("spawn").GetProperty("map_id").GetUInt32()==25).Select(e=>
  {var s=e.GetProperty("spawn");return new WorldMapCatalogNpc(25,s.GetProperty("spawnId").GetUInt32(),e.GetProperty("name").GetString()!,s.GetProperty("x").GetDouble(),s.GetProperty("z").GetDouble(),SourceNpc:true,EntityId:s.GetProperty("spawnId").GetUInt32(),PrototypeId:s.GetProperty("entry").GetUInt32(),SourceRecordSha256:new string('a',64));}).ToArray();
  Check(rows.Length==65,"existing map25 source fixture65");
  var expected=WorldMapCuratedNpc.Find(new("expected",[new(25,"泉州")],[],rows),25).Select(x=>x.SpawnId).ToArray();Check(expected.Length==51,"source curated51");
  var observations=new List<object>();
  foreach(int width in new[]{1920,560})
  {
   npc=point=portal=0;GetTree().Root.Size=new(width,1080);GetTree().Root.ContentScaleSize=new(width,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.NpcWalkRequested+=_=>npc++;view.PointWalkRequested+=_=>point++;view.PortalWalkRequested+=_=>portal++;
   view.SetCatalog(new("curated-native",[new(25,"泉州"),new(2,"成都")],[],rows));view.SetLocation(25,20,30,7);Check(view.Open(),"open");await Frames();await Click(Find<Button>("WorldMapSelect_25"));
   var kind=Find<OptionButton>("WorldMapEntityKind");Check(kind.Selected==0,"default still all");Check(!kind.IsItemDisabled(4),"map25 curated option enabled");
   Check(Find<ItemList>("WorldMapNpcList").ItemCount==60,"all65 still paginated60");
   Query("#22611");await Frames();var oldAll=Find<ItemList>("WorldMapNpcList");Check(oldAll.ItemCount==1,"normal exact source entry");await Click(oldAll,item:0);Check(npc==1&&point==0&&portal==0,"ordinary all-mode physical NPC click keeps existing behavior");
   Kind(WorldMapEntityKind.Curated);oldAll.EmitSignal(ItemList.SignalName.ItemClicked,0L,Vector2.Zero,(long)MouseButton.Left);Check(npc==1,"old all-mode callback retired when switching to read-only mode");await Frames();
   Query("");await Frames();var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==51,"curated51 native rows");
   for(int i=0;i<51;i++)Check(list.GetItemText(i).Contains("["+expected[i]+"]"),"source order on actual ItemList");
   Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("并非完整原版目录"),"partial source scope visible");
   Check(kind.Size.X<=width-40,"kind geometry fits viewport margin");
   Query("#22611");await Frames();list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains("[22611]"),"table mapid2 does not wrongly exclude map25 spawn");
   await Click(list,item:0);Check(npc==1&&point==0&&portal==0,"curated physical left click is read-only");Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("NEW 配置点"),"curated left click really locates source point");
   await Click(list,MouseButton.Right,0);Check(npc==1&&point==0&&portal==0,"curated physical right click read-only");
   Query("#99999999");await Frames();Check(Find<ItemList>("WorldMapNpcList").ItemCount==1&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("未找到匹配"),"unknown query stays empty");
   await Click(Find<Button>("WorldMapEntityFilterReset"));Check(Find<OptionButton>("WorldMapEntityKind").Selected==0&&Find<ItemList>("WorldMapNpcList").ItemCount==60,"reset restores all-directory default");
   Query("#22611");Kind(WorldMapEntityKind.Curated);await Frames();var retired=Find<ItemList>("WorldMapNpcList");view.SetLocation(2,20,30,8);retired.EmitSignal(ItemList.SignalName.ItemClicked,0L,Vector2.Zero,(long)MouseButton.Left);Check(!view.IsOpen&&npc==1&&point==0&&portal==0,"owner retirement does not revive curated action");await Frames();
   Check(view.Open(),"reopen unknown source map");await Frames();await Click(Find<Button>("WorldMapSelect_2"));kind=Find<OptionButton>("WorldMapEntityKind");Check(kind.Selected==0&&kind.IsItemDisabled(4),"unknown map keeps all default and disables partial source mode");Kind(WorldMapEntityKind.Curated);Check(kind.Selected==0,"forced unsupported selection returns to existing mode");
   observations.Add(new{width,curatedRows=51,ordinaryControlNpcRequest=npc,curatedRequests=0,point,portal,modeSignalInjected=true,physicalRowClicks=true});
   view.Free();canvas.Free();await Frames();
  }
  var result=new{checks,observations,mainInvoked=false,popupMenuKeyboardTested=false,visualPixelsAccepted=false};File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(result)+"\n");GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
