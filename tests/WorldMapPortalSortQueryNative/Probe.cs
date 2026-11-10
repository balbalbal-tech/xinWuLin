using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks,requests;
 void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapPortalSortQueryNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));
  var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"compiled pin "+p.Name);
  var records=new List<object>();
  void ClickAt(Vector2 at)
  {
   GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);
   GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left},true);
   GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false,ButtonMask=0},true);
  }
  Vector2 Position(Control c)
  {
   Vector2 at=c.GetGlobalRect().GetCenter();Check(c.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"target visible "+c.Name);
   for(Node? n=c.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"target inside clip "+c.Name);
   return at;
  }
  void Type(LineEdit field,string value)
  {
   field.SelectAll();GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
   foreach(char ch in value){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
   Check(field.Text==value,"native keyboard writes current query");
  }
  foreach(bool immediate in new[]{false,true})
  {
   GetTree().Root.Size=new(1920,1440);GetTree().Root.ContentScaleSize=new(1920,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(new WorldMapCatalog("sort-query",[new(2,"成都"),new(3,"南门")],[new("far",2,10,"远入口",20,20,3),new("near",2,11,"近入口",49,49,3)],[
    new(2,123,"Exact guard",50,50,SourceNpc:true,EntityId:1,PrototypeId:555,SourceRecordSha256:new string('a',64)),
    new(2,9123,"Other guard",51,51,Monster:true,PrototypeId:123)]));view.SetLocation(2,50,50,7);
   Check(view.Open(),"open");await Frames();ClickAt(Position(Find<Button>("WorldMapSelect_2")));await Frames();
   Check(Nodes(view).Where(n=>n.Name.ToString().StartsWith("WorldMapPortalRow_")).Select(n=>n.Name.ToString()).SequenceEqual(new[]{"WorldMapPortalRow_10","WorldMapPortalRow_11"}),"initial portals use spawn order");
   var field=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(field));await Frames();Type(field,"#9123");await Frames();
   Check(Find<ItemList>("WorldMapNpcList").ItemCount==1&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[9123]"),"established old query");
   var sort=Find<Button>("WorldMapSortNearbyPortals");Check(!sort.Disabled,"nearby sort action enabled");var sortAt=Position(sort);int textChanged=0;field.TextChanged+=_=>textChanged++;
   Type(field,"#123");int callbacksImmediatelyAfterTyping=textChanged;
   if(!immediate)await Frames();
   ClickAt(sortAt);await Frames();
   var after=Find<LineEdit>("WorldMapEntitySearch");bool rebuilt=!ReferenceEquals(field,after);
   var list=Find<ItemList>("WorldMapNpcList");bool exact=list.ItemCount==1&&list.GetItemText(0).Contains("[123]");
   records.Add(new{action="nearby portal sort",immediate,callbacksImmediatelyAfterTyping,rebuilt,query=after.Text,exact,requests});
   File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   Check(Nodes(view).Where(n=>n.Name.ToString().StartsWith("WorldMapPortalRow_")).Select(n=>n.Name.ToString()).SequenceEqual(new[]{"WorldMapPortalRow_11","WorldMapPortalRow_10"}),"physical nearby-sort actually reorders portals by distance");
   Check(rebuilt,"visible native nearby-sort rebuilds");Check(requests==0,"portal sorting causes no gameplay request");
   Check(after.Text=="#123"&&exact,"portal sorting preserves latest entity query and corresponding result");
   view.Free();canvas.Free();await Frames();
  }
  foreach(bool changeQuery in new[]{false,true})
  {
   GetTree().Root.Size=new(1920,1440);GetTree().Root.ContentScaleSize=new(1920,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   var npcs=Enumerable.Range(0,122).Select(i=>new WorldMapCatalogNpc(2,(uint)(1000+i),i<61?"A guard":"B guard",50,50)).ToArray();
   view.SetCatalog(new WorldMapCatalog("page-sort",[new(2,"成都"),new(3,"南门")],[new("far",2,10,"远入口",20,20,3),new("near",2,11,"近入口",49,49,3)],npcs));view.SetLocation(2,50,50,7);
   Check(view.Open(),"page case open");await Frames();ClickAt(Position(Find<Button>("WorldMapSelect_2")));await Frames();
   var field=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(field));await Frames();Type(field,"guard");await Frames();
   var next=Nodes(view).OfType<Button>().Single(b=>b.Text=="下一页");Check(!next.Disabled,"real next page enabled");ClickAt(Position(next));await Frames();
   Check(Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[1060]"),"real second page before sort");
   ClickAt(Position(field));await Frames();var sortAt=Position(Find<Button>("WorldMapSortNearbyPortals"));
   if(changeQuery)Type(field,"A guard");
   ClickAt(sortAt);await Frames();
   var actual=Find<LineEdit>("WorldMapEntitySearch").Text;var list=Find<ItemList>("WorldMapNpcList");
   Check(actual==(changeQuery?"A guard":"guard"),"page case latest query retained");
   Check(list.GetItemText(0).Contains(changeQuery?"[1000]":"[1060]"),"changed query resets page0; unchanged query keeps page1");
   Check(list.ItemCount==60,"page remains full and not trivial single-result clamp");
   Check(Nodes(view).Where(n=>n.Name.ToString().StartsWith("WorldMapPortalRow_")).Select(n=>n.Name.ToString()).SequenceEqual(new[]{"WorldMapPortalRow_11","WorldMapPortalRow_10"}),"page case actual sort order");
   Check(requests==0,"page case no gameplay requests");
   records.Add(new{changeQuery,query=actual,first=list.GetItemText(0),count=list.ItemCount,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
