using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int npcRequests;int checks;long epoch=7;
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
 async Task Type(LineEdit field,string value)
 {
  await Click(field);field.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char ch in value){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}
  await Frames();Check(field.Text==value,"native keyboard input preserved: "+value);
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
  using var receipt=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://combined-layout-receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapPortalEvidenceNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();
  Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded PE identity");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));
  Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB paired with PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())Check(docs.Any(d=>d.Path==row.Name&&d.Hash==row.Value.GetString()),"actual current/override compiled source: "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(NewConfiguredPortalFeedback).Assembly==typeof(Probe).Assembly,"View and feedback are candidate source, not old DLL");
  GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.PortalWalkRequested+=requests.Add;view.NpcWalkRequested+=_=>npcRequests++;
  view.SetCatalog(Catalog());await Open(2,2);await SearchInputs();
  Unknown(102,false,false);
  var blocked=Find<Button>("WorldMapPortal_103");Check(blocked.Disabled&&blocked.GetTooltip().Contains("诊断码：target_not_navigable"),"known failure retains actual diagnostic");
  Check(RowLabel(103).Text.Contains(NewConfiguredPortalFeedback.Blocked("target_not_navigable")),"known failure label preserved");
  blocked.EmitSignal(Button.SignalName.Pressed);Check(requests.Count==0,"known blocked callback refused");
  var known=Find<Button>("WorldMapPortal_101");Check(!known.Disabled&&known.GetTooltip().StartsWith("请求步行"),"known available current entry enabled");
  await Click(known);Check(requests.Count==1&&requests[0]==new WorldMapPortalSelection("known",2,101,epoch),"explicit native click retains exact admitted portal request");
  var stale=known;view.SetExperimentalMapScope([2],true,"测试范围限制");stale.EmitSignal(Button.SignalName.Pressed);Check(requests.Count==1,"scope rebuild retires old callback");await Frames();
  Unknown(102,false,true);Check(Find<Button>("WorldMapPortal_101").Disabled,"known out-of-scope target still disabled");
  view.SetExperimentalMapScope(null,true,"");await Frames();
  await Open(2,14);Unknown(104,true,false);
  await Click(Find<Button>("WorldMapPortal_104"));Check(requests.Count==1,"native click on disabled remote unknown sends nothing");
  await Open(14,14);Unknown(104,false,false);Check(requests.Count==1,"arriving alone does not turn retained evidence into permission");
  // Only a replacement observed catalog may supply Available=true; arrival cannot.
  var oldUnknown=Find<Button>("WorldMapPortal_104");view.SetCatalog(Catalog(true));oldUnknown.EmitSignal(Button.SignalName.Pressed);Check(requests.Count==1,"catalog replacement retires previous evidence callback");await Frames();
  var observed=Find<Button>("WorldMapPortal_104");Check(!observed.Disabled&&!observed.GetTooltip().Contains("待核验"),"new observed catalog replaces unknown state");
  await Click(observed);Check(requests.Count==2&&requests[^1]==new WorldMapPortalSelection("future",14,104,epoch),"new observed catalog supports explicit current-map request");
  var at=await Down(observed);view.SetLocation(14,50,50,++epoch);observed.EmitSignal(Button.SignalName.Pressed);await Up(at);Check(!view.IsOpen&&requests.Count==2,"owner change retires held old callback");
  await Open(14,14);observed=Find<Button>("WorldMapPortal_104");at=await Down(observed);view.Close();observed.EmitSignal(Button.SignalName.Pressed);await Up(at);Check(requests.Count==2,"close retires queued/held callbacks");
  await Open(2,2);GetTree().Root.Size=new(560,800);GetTree().Root.ContentScaleSize=new(560,800);await Frames();await Frames();
  Unknown(102,false,false);
  var panel=Find<PanelContainer>("WorldMapPanel");
  var focus=GetViewport().GuiGetFocusOwner();
  object? Private(string name)=>typeof(ConfiguredWorldMapView).GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.GetValue(view);
  var trace=new{checksBeforePanel=checks,viewport=GetViewport().GetVisibleRect().ToString(),rootSize=GetTree().Root.Size.ToString(),rootScaleSize=GetTree().Root.ContentScaleSize.ToString(),viewRect=view.GetRect().ToString(),viewGlobal=view.GetGlobalRect().ToString(),panelRect=panel.GetRect().ToString(),panelGlobal=panel.GetGlobalRect().ToString(),panelTransform=panel.GetGlobalTransform().ToString(),focus=focus?.GetPath().ToString(),pendingResize=Private("_pendingResizeGeneration")?.ToString(),pendingQueued=Private("_pendingResizeQueued")?.ToString(),resizeButtons=Private("_resizeButtons")?.ToString(),controls=Nodes(panel).OfType<Control>().Select(c=>new{path=c.GetPath().ToString(),type=c.GetType().Name,visible=c.IsVisibleInTree(),local=c.GetRect().ToString(),global=c.GetGlobalRect().ToString(),minimum=c.GetMinimumSize().ToString(),combinedMinimum=c.GetCombinedMinimumSize().ToString(),customMinimum=c.CustomMinimumSize.ToString(),focus=c.HasFocus()}).ToArray()};
  string traceJson=JsonSerializer.Serialize(trace,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(ProjectSettings.GlobalizePath("res://combined-layout-geometry.json"),traceJson);GD.Print(traceJson);
  Check(panel.Size.X<=560&&panel.Size.X>0,"narrow panel remains within viewport width");
  var localInput=Find<LineEdit>("WorldMapEntitySearch");Check(localInput.GetTooltip().Contains("#123")&&localInput.Size.X>0&&localInput.Size.X<=560,"narrow local input has complete tooltip and bounded geometry");
  var unknownLabel=RowLabel(102);Check(unknownLabel.Text.Contains("是否可通行仍未知")&&unknownLabel.Size.X>0&&unknownLabel.Size.X<=560,"narrow unknown row full text and bounded geometry");
  Check(unknownLabel.Size.X>=200&&unknownLabel.Size.Y<400&&unknownLabel.Size.Y>=unknownLabel.GetLineCount()*unknownLabel.GetLineHeight(),"unknown text gets readable width and complete bounded height");
  foreach(string name in new[]{"WorldMapLocatePortal_102","WorldMapPortalPreview_102","WorldMapPortal_102"})
  {
   var button=Find<Button>(name);
   for(Node? ancestor=button.GetParent();ancestor is not null;ancestor=ancestor.GetParent())if(ancestor is ScrollContainer scroll){scroll.EnsureControlVisible(button);await Frames();}
   var rect=button.GetGlobalRect();Check(rect.Position.X>=0&&rect.End.X<=560&&rect.Position.Y>=0&&rect.End.Y<=800,"narrow original action entirely inside viewport: "+name);
  }
  records.Add(new{width=560,panelWidth=panel.Size.X,inputWidth=localInput.Size.X,labelWidth=unknownLabel.Size.X,tooltip=localInput.GetTooltip(),pixelVerified=false});
  Check(npcRequests==0&&requests.Count==2,"combined search/narrow layout never adds action requests");
  view.Free();canvas.Free();
  File.WriteAllText(ProjectSettings.GlobalizePath("res://combined-layout-native-text.json"),JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true}));
  var result=new{checks,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),controlledCatalog=true,currentSourceOverrides=true,nativePointer=true,mainInvoked=false,serverInvoked=false,visualAccepted=false,portalRequests=requests.Count};
  File.WriteAllText(ProjectSettings.GlobalizePath("res://combined-layout-PASS.json"),JsonSerializer.Serialize(result));GD.Print(JsonSerializer.Serialize(result));GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
