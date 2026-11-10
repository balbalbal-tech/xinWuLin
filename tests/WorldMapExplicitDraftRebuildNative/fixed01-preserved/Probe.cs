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
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapExplicitDraftRebuildNative");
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
  WorldMapCatalog Catalog()=>new("explicit-rebuild",[new(2,"成都"),new(3,"少林")],[],
   new[]{2u,3u}.SelectMany(map=>new[]{new WorldMapCatalogNpc(map,123,"Exact guard",50,50,SourceNpc:true,EntityId:map,PrototypeId:555,SourceRecordSha256:new string('a',64)),new WorldMapCatalogNpc(map,9123,"Other guard",51,51,Monster:true,PrototypeId:123)}));
  async Task<CanvasLayer> OpenMap(uint selected)
  {
   GetTree().Root.Size=new(1920,1440);GetTree().Root.ContentScaleSize=new(1920,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   view.SetCatalog(Catalog());view.SetLocation(2,50,50,7);Check(view.Open(),"open baseline context");await Frames();
   ClickAt(Position(Find<Button>("WorldMapSelect_"+selected)));await Frames();return canvas;
  }
  Button Refresh()=>Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新");
  // Normal owner/map retirement controls precede the first expected preservation failure.
  foreach(bool changeMap in new[]{false,true})
  {
   var canvas=await OpenMap(2);var query=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(query));await Frames();Type(query,"#123");await Frames();
   var x=Find<LineEdit>("WorldMapCoordinateX");ClickAt(Position(x));await Frames();Type(x,"55");
   uint current=changeMap?3u:2u;view.SetLocation(current,20,30,changeMap?7:8);Check(!view.IsOpen,"owner or map retirement closed view");
   Check(view.Open(),"fresh owner/map open");await Frames();ClickAt(Position(Find<Button>("WorldMapSelect_"+current)));await Frames();
   ClickAt(Position(Refresh()));await Frames();
   Check(Find<LineEdit>("WorldMapEntitySearch").Text=="","new owner/map does not restore old entity query");
   Check(Find<LineEdit>("WorldMapCoordinateX").Text=="20","new owner/map does not restore old coordinate draft");
   Check(requests==0,"retirement control no requests");records.Add(new{control="retirement",changeMap,current,requests});
   File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");view.Free();canvas.Free();await Frames();
  }
  foreach(bool immediate in new[]{false,true})
  foreach(string scope in new[]{"local-entity","local-x","local-z","remote-entity"})
  {
   bool remote=scope=="remote-entity",entity=scope.EndsWith("entity");var canvas=await OpenMap(remote?3u:2u);
   Check(remote?!Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"):Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"),"coordinate controls restricted to current map");
   var field=Find<LineEdit>(entity?"WorldMapEntitySearch":scope=="local-x"?"WorldMapCoordinateX":"WorldMapCoordinateZ");
   ClickAt(Position(field));await Frames();Type(field,entity?"#9123":"51");await Frames();
   var at=Position(Refresh());int events=0;field.TextChanged+=_=>events++;string wanted=entity?"#123":"52.25";Type(field,wanted);int immediateEvents=events;
   if(!immediate)await Frames();ClickAt(at);await Frames();
   var next=Find<LineEdit>(entity?"WorldMapEntitySearch":scope=="local-x"?"WorldMapCoordinateX":"WorldMapCoordinateZ");bool rebuilt=!ReferenceEquals(field,next);
   bool exact=!entity||Find<ItemList>("WorldMapNpcList").ItemCount==1&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[123]");
   records.Add(new{scope,immediate,immediateEvents,rebuilt,text=next.Text,exact,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   Check(rebuilt&&view.IsOpen,"physical same-catalog Refresh rebuilds detail");Check(requests==0,"explicit Refresh no gameplay requests");
   Check(next.Text==wanted&&exact,"explicit same-context Refresh preserves latest raw input");
   view.Free();canvas.Free();await Frames();
  }
  // Additional representative caller checks; all baseline cases above remain unchanged.
  async Task<CanvasLayer> OpenPortalMap(uint selected=2)
  {
   var canvas=await OpenMap(2);
   view.SetCatalog(new WorldMapCatalog("helper-portals",[new(2,"成都"),new(3,"少林")],
    [new("far",2,10,"远入口",20,20,3),new("near",2,11,"近入口",49,49,3)],Catalog().Npcs));await Frames();
   if(selected!=2){ClickAt(Position(Find<Button>("WorldMapSelect_"+selected)));await Frames();}
   return canvas;
  }
  async Task<Vector2> ActionAt(string action)
  {
   if(action=="WorldMapLocalZoomOut"||action=="WorldMapLocalZoomFit")
   {ClickAt(Position(Find<Button>("WorldMapLocalZoomIn")));await Frames();}
   var button=action=="refresh"?Refresh():Find<Button>(action);Check(!button.Disabled,"explicit action enabled "+action);return Position(button);
  }
  foreach(var scenario in new[]{("WorldMapLocalZoomIn","entity",false),("WorldMapLocalZoomOut","x",false),("WorldMapLocalZoomFit","z",false),("WorldMapSortNearbyPortals","x",false),("WorldMapLocalZoomIn","entity",true),("WorldMapLocalZoomFit","entity",true)})
  {
   var(action,kind,remote)=scenario;var canvas=await OpenPortalMap(remote?3u:2u);var actionAt=await ActionAt(action);
   var field=Find<LineEdit>(kind=="entity"?"WorldMapEntitySearch":kind=="x"?"WorldMapCoordinateX":"WorldMapCoordinateZ");
   ClickAt(Position(field));await Frames();Type(field,kind=="entity"?"#9123":"51");await Frames();
   Type(field,kind=="entity"?"#123":"52.25");ClickAt(actionAt);await Frames();
   var next=Find<LineEdit>(kind=="entity"?"WorldMapEntitySearch":kind=="x"?"WorldMapCoordinateX":"WorldMapCoordinateZ");
   Check(!ReferenceEquals(field,next),"explicit action rebuilt controls");Check(next.Text==(kind=="entity"?"#123":"52.25"),"caller keeps latest draft "+action);
   if(remote)Check(!Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"),"remote helper does not invent coordinate controls");
   if(kind=="entity")Check(Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[123]"),"caller result follows latest query");
   if(action=="WorldMapSortNearbyPortals")Check(Nodes(view).Where(n=>n.Name.ToString().StartsWith("WorldMapPortalRow_")).Select(n=>n.Name.ToString()).SequenceEqual(new[]{"WorldMapPortalRow_11","WorldMapPortalRow_10"}),"physical sort actually reordered portals");
   Check(requests==0,"explicit caller no gameplay requests");records.Add(new{action,kind,remote,text=next.Text,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   view.Free();canvas.Free();await Frames();
  }
  foreach(string action in new[]{"WorldMapLocalZoomIn","WorldMapSortNearbyPortals","refresh"})
  foreach(bool changeQuery in new[]{false,true})
  {
   var canvas=await OpenPortalMap();var npcs=Enumerable.Range(0,122).Select(i=>new WorldMapCatalogNpc(2,(uint)(1000+i),i<61?"A guard":"B guard",50,50)).ToArray();
   view.SetCatalog(new WorldMapCatalog("helper-pages",[new(2,"成都"),new(3,"少林")],[new("far",2,10,"远入口",20,20,3),new("near",2,11,"近入口",49,49,3)],npcs));await Frames();
   var field=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(field));await Frames();Type(field,"guard");await Frames();
   var next=Nodes(view).OfType<Button>().Single(b=>b.Text=="下一页");Check(!next.Disabled,"next page enabled");ClickAt(Position(next));await Frames();
   Check(Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[1060]"),"real page2 before explicit rebuild");
   ClickAt(Position(field));await Frames();var at=await ActionAt(action);if(changeQuery)Type(field,"A guard");ClickAt(at);await Frames();
   var list=Find<ItemList>("WorldMapNpcList");Check(list.GetItemText(0).Contains(changeQuery?"[1000]":"[1060]"),"changed page0 unchanged page1 "+action);Check(list.ItemCount==60,"not accidental single result clamp");
   if(action=="WorldMapSortNearbyPortals")Check(Nodes(view).Where(n=>n.Name.ToString().StartsWith("WorldMapPortalRow_")).Select(n=>n.Name.ToString()).SequenceEqual(new[]{"WorldMapPortalRow_11","WorldMapPortalRow_10"}),"physical sort actually reordered portals");
   Check(requests==0,"pagination no request");records.Add(new{action,changeQuery,first=list.GetItemText(0),requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");
   view.Free();canvas.Free();await Frames();
  }
  foreach(bool replaceCatalog in new[]{false,true})
  {
   var canvas=await OpenPortalMap();var query=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(query));await Frames();Type(query,"#9123");await Frames();Type(query,"#123");
   if(replaceCatalog){view.SetCatalog(Catalog());await Frames();Check(Find<LineEdit>("WorldMapEntitySearch").Text=="#9123","public SetCatalog does not capture pending text");}
   else{view.Close();Check(view.Open(),"reopen after Close");await Frames();ClickAt(Position(Find<Button>("WorldMapSelect_2")));await Frames();Check(Find<LineEdit>("WorldMapEntitySearch").Text=="","Close does not revive query");}
   Check(Find<LineEdit>("WorldMapCoordinateX").Text=="50","lifecycle coordinate draft fresh");Check(requests==0,"lifecycle no requests");
   records.Add(new{replaceCatalog,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");view.Free();canvas.Free();await Frames();
  }
  foreach(string axis in new[]{"X","Z"})
  {
   var canvas=await OpenPortalMap();var field=Find<LineEdit>("WorldMapCoordinate"+axis);ClickAt(Position(field));await Frames();var at=await ActionAt(axis=="X"?"WorldMapLocalZoomIn":"refresh");Type(field,"NaN");ClickAt(at);await Frames();
   var next=Find<LineEdit>("WorldMapCoordinate"+axis);Check(next.Text=="NaN","invalid raw draft retained");Check(Find<Button>("WorldMapCoordinateWalk").Disabled,"invalid remains disabled");ClickAt(Position(next));await Frames();
   GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=false},true);await Frames();Check(requests==0,"NaN and Enter no requests");
   records.Add(new{invalidAxis=axis,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");view.Free();canvas.Free();await Frames();
  }
  {
   var canvas=await OpenMap(2);view.SetCatalog(new WorldMapCatalog("missing-image",[new(2,"成都"),new(65535,"未校准图")],[],[new(65535,123,"Exact",50,50),new(65535,9123,"Other",50,50)]));await Frames();
   ClickAt(Position(Find<Button>("WorldMapSelect_65535")));await Frames();Check(!Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"),"missing image no coordinates");
   var field=Find<LineEdit>("WorldMapEntitySearch");ClickAt(Position(field));await Frames();Type(field,"#9123");await Frames();var at=Position(Refresh());Type(field,"#123");ClickAt(at);await Frames();
   Check(Find<LineEdit>("WorldMapEntitySearch").Text=="#123","missing image still retains entity query");Check(!Nodes(view).Any(n=>n.Name=="WorldMapCoordinateX"),"helper does not synthesize missing coordinates");Check(requests==0,"missing image no requests");
   records.Add(new{missingImage=true,requests});File.WriteAllText(ProjectSettings.GlobalizePath("res://observation.json"),JsonSerializer.Serialize(records)+"\n");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
