using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int npcRequests;int pointRequests;int checks;long epoch=7;
 readonly List<WorldMapPortalSelection> requests=[];
 readonly List<object> records=[];
 void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task<Vector2> Down(Control control)
 {
  // Detail rows have both an inner portal scroll and the outer detail scroll.
  for(Node? p=control.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer s){s.EnsureControlVisible(control);await Frames();}
  var at=control.GetGlobalRect().GetCenter();
  Check(control.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"native control visible: "+control.Name);
  for(Node? p=control.GetParent();p is not null;p=p.GetParent())if(p is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(at),"native point inside clip");
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();return at;
 }
 async Task Up(Vector2 at){GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 async Task Click(Control c)=>await Up(await Down(c));
 WorldMapCatalog Catalog(bool observed=false)=>new("portal-evidence-current",[new(2,"成都"),new(14,"汴京府东"),new(25,"泉州")],
 [new("known",2,101,"已核验入口",50,50,14),
  new("current-unknown",2,102,"本图来源待核验",51,51,25,"NEW-worlddb-retained-portal-link-v1",false,"只读资料；当前地图尚未接入此传送点"){AvailabilityKnown=false},
  new("blocked",2,103,"已核验阻挡",52,52,14,"原版传送点",false,"target_not_navigable"),
  new("future",14,104,"远图来源待核验",50,50,25,"NEW-worlddb-retained-portal-link-v1",observed,observed?"":"只读资料；当前地图尚未接入此传送点"){AvailabilityKnown=observed}],
 [new(2,123,"Exact guard",50,50,SourceNpc:true,EntityId:1,PrototypeId:555,SourceRecordSha256:new string('a',64)),
  new(2,9123,"#123",51,51,Monster:true,PrototypeId:123)]);
 async Task Open(uint current,uint selected)
 {
  view.Close();view.SetLocation(current,50,50,++epoch);Check(view.Open(),"open current owner");await Frames();
  await Click(Find<Button>("WorldMapSelect_"+selected));
 }
 Label RowLabel(uint spawn)=>Nodes(Find<Container>("WorldMapPortalRow_"+spawn)).OfType<Label>().Single();
 void Unknown(uint spawn,bool remote,bool scope)
 {
  var action=Find<Button>("WorldMapPortal_"+spawn);string text=RowLabel(spawn).Text,hint=action.GetTooltip();
  Check(text.Contains("待核验")&&text.Contains("是否可通行仍未知")&&!text.Contains("当前不可用"),"row distinguishes unknown from known blocked");
  Check(hint.Contains("待核验")&&!hint.Contains("诊断码")&&!hint.Contains("导航未通过"),"native tooltip preserves unknown evidence without fabricated rejection");
  Check(hint.Contains(scope?"当前范围未开放":remote?"需先到达来源地图核验":"请核对本图实际入口"),"native tooltip context matches scope/current/remote");
  Check(action.Disabled,"unknown entrance remains disabled");
  int before=requests.Count;action.EmitSignal(Button.SignalName.Pressed);Check(requests.Count==before,"even direct unknown callback cannot bypass admission");
  records.Add(new{spawn,remote,scope,text,hint,disabled=action.Disabled});
 }
 readonly List<object> timing=[];
 void TraceInput(string stage,LineEdit field)
 {
  object? Private(string name)=>typeof(ConfiguredWorldMapView).GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.GetValue(view);
  var state=(WorldMapWindowState)Private("_state")!;
  bool valid=GodotObject.IsInstanceValid(field);
  timing.Add(new{stage,checks,valid,inTree=valid&&field.IsInsideTree(),queued=valid&&field.IsQueuedForDeletion(),text=valid?field.Text:null,fieldIdentity=valid?field.GetInstanceId():0,currentInputSame=ReferenceEquals(field,Private("_search")),selected=state.SelectedMapId,current=state.CurrentMapId,owner=state.OwnerEpoch,generation=state.ViewGeneration,mapRowsGeneration=Private("_mapRowsGeneration")?.ToString(),focus=GetViewport().GuiGetFocusOwner()?.GetPath().ToString()});
  string trace=JsonSerializer.Serialize(timing,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(ProjectSettings.GlobalizePath("res://fixed01-timing.json"),trace);GD.Print(JsonSerializer.Serialize(timing[^1]));
 }
 async Task Type(LineEdit field,string value,Action? beforeFrames=null)
 {
  bool callbackRan=false;
  TraceInput("before_focus",field);field.TextChanged+=_=>
  {
   TraceInput("text_changed_after_original_handler",field);
   if(!callbackRan&&field.Text==value)
   {
    callbackRan=true;TraceInput("before_post_change_callback",field);beforeFrames?.Invoke();TraceInput("after_post_change_callback",field);
   }
  };
  await Click(field);TraceInput("after_native_focus",field);field.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char ch in value){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
  TraceInput("after_keys_waiting_for_change",field);await Frames();TraceInput("after_frames",field);Check(field.Text==value,"native keyboard input preserved: "+value);
 }
 uint[] Directory()=>Nodes(view).OfType<Button>().Where(x=>x.Name.ToString().StartsWith("WorldMapSelect_")).Select(x=>uint.Parse(x.Name.ToString()[15..])).Order().ToArray();
 async Task SearchInputs()
 {
  var input=Find<LineEdit>("WorldMapSearch");
  foreach(var value in new[]{"#25","map:25"}){await Type(input,value);Check(Directory().SequenceEqual(new uint[]{25}),"exact directory result: "+value);}
  foreach(var value in new[]{"实体:#123","entity:prototype:123"}){await Type(input,value);Check(Directory().SequenceEqual(new uint[]{2}),"entity directory result: "+value);}
  await Type(input,"#25x");Check(Directory().Length==0,"invalid explicit ID cannot broaden");
  await Type(input,"");await Click(Find<Button>("WorldMapSelect_2"));
  var local=Find<LineEdit>("WorldMapEntitySearch");
  await Type(local,"#123");var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains("[123]"),"local exact spawn excludes literal name and substring");
  await Type(local,"原型:123");list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains("[9123]"),"local modern prototype remains distinct");
  var kind=Find<OptionButton>("WorldMapEntityKind");kind.Select(1);kind.EmitSignal(OptionButton.SignalName.ItemSelected,1L);await Frames();
  Check(Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("未找到"),"source NPC role filter composes with prototype");
  await Type(local,"#123");Check(Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[123]"),"source NPC role filter retains exact row");
  kind.Select(0);kind.EmitSignal(OptionButton.SignalName.ItemSelected,0L);await Type(local,"");
  Check(requests.Count==0&&npcRequests==0,"typing and role changes dispatch no actions");
 }
 public override async void _Ready(){try{
  using var receipt=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://fixed01-receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapDirectoryEnterNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())Check(docs.Any(d=>d.Path==row.Name&&d.Hash==row.Value.GetString()),"actual current/override compiled source: "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(NewConfiguredPortalFeedback).Assembly==typeof(Probe).Assembly,"View and feedback are candidate source, not old DLL");
  GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.PortalWalkRequested+=requests.Add;view.NpcWalkRequested+=_=>npcRequests++;view.PointWalkRequested+=_=>pointRequests++;
  view.SetCatalog(Catalog());
  var state=(WorldMapWindowState)typeof(ConfiguredWorldMapView).GetField("_state",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(view)!;
  foreach(int width in new[]{560,1920})foreach(var scenario in new[]{(Immediate:false,Query:"map:25",Expected:25u),(Immediate:true,Query:"map:25",Expected:25u),(Immediate:true,Query:"map:999",Expected:2u),(Immediate:true,Query:"2",Expected:2u),(Immediate:true,Query:" ",Expected:2u)})
  {
   bool immediate=scenario.Immediate;
   view.Close();GetTree().Root.Size=new(width,800);GetTree().Root.ContentScaleSize=new(width,800);await Frames();
   view.SetLocation(2,50,50,++epoch);Check(view.Open(),"open fresh directory");await Frames();
   var input=Find<LineEdit>("WorldMapSearch");await Type(input,"map:14");
   Check(Directory().SequenceEqual(new uint[]{14}),"settled first unique result is map14");
   if(!immediate)await Type(input,scenario.Query);
   else
   {
   input.SelectAll();GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
   foreach(char ch in scenario.Query){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
   }
   TraceInput(immediate?"new_query_immediate_enter":"new_query_settled_enter",input);
   GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,Pressed=false},true);
   await Frames();
   records.Add(new{width,immediate,query=scenario.Query,expectedSelected=scenario.Expected,current=state.CurrentMapId,selected=state.SelectedMapId,owner=state.OwnerEpoch,portalRequests=requests.Count,npcRequests,pointRequests});
   File.WriteAllText(ProjectSettings.GlobalizePath("res://fixed01-native-text.json"),JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true}));
   Check(state.SelectedMapId==scenario.Expected,"native Enter uses latest query; no stale unique result for ambiguous/empty/missing input");
   Check(state.CurrentMapId==2&&requests.Count==0&&npcRequests==0&&pointRequests==0,"Enter changes only read-only selection");
  }
  view.Free();canvas.Free();
  File.WriteAllText(ProjectSettings.GlobalizePath("res://fixed01-native-text.json"),JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true}));
  var result=new{checks,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),controlledCatalog=true,currentSourceOverrides=true,nativePointer=true,mainInvoked=false,serverInvoked=false,visualAccepted=false,portalRequests=requests.Count};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://fixed01-PASS.json"),JsonSerializer.Serialize(result));GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
