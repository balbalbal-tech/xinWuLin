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
 public override async void _Ready(){try{
  var module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapEntitySubmitNative");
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
  var bound=OriginalWorldMapLocalMap.Resolve(2)!;
  var rows=sourceRows.Concat(new WorldMapCatalogNpc[]{new(2,123,"Guard NPC",50,50,SourceNpc:true,EntityId:123,PrototypeId:123,SourceRecordSha256:new string('a',64)),new(2,124,"Guard monster",51,51,Monster:true,PrototypeId:124),new(2,125,"Outside",bound.MaxX+1,bound.MaxZ+1),new(65535,126,"Uncalibrated",50,50)}).ToArray();
  WorldMapCatalog Make()=>new("enter-candidate",[new(2,"成都"),new(25,"泉州"),new(65535,"Unknown")],[],rows);
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"npc-immediate","monster-settled","ambiguous","zero","blank","curated","bounds","unknown","catalog","scope","owner","close"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   uint map=scenario=="curated"?25u:scenario=="unknown"?65535u:2u;
   view.SetCatalog(Make());view.SetLocation(map,50,50,7);Check(view.Open(),"open");await Frames();Call("SelectDetail",map,null);await Frames();
   if(scenario=="curated"){Set("_npcKind",WorldMapEntityKind.Curated);Call("BuildWindow");await Frames();Check(Find<ItemList>("WorldMapNpcList").ItemCount==51,"curated source51 input");}
   var input=Find<LineEdit>("WorldMapEntitySearch");
   for(Node? n=input.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(input);await Frames();}
   Check(input.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(input.GetGlobalRect().GetCenter()),"query visible at width");
   Type(input,"#124");await Frames();
   string query=scenario switch{"npc-immediate"=>"#123","monster-settled"=>"#124","ambiguous"=>"Guard","zero"=>"#999999","blank"=>"","curated"=>"#22611","bounds"=>"#125","unknown"=>"#126",_=>"#123"};
   Type(input,query);if(scenario=="monster-settled")await Frames();
   bool retire=scenario is "catalog" or "scope" or "owner" or "close";
   if(retire)
   {
    if(scenario=="catalog")view.SetCatalog(Make());
    if(scenario=="scope")view.SetExperimentalMapScope(new uint[]{2,25},false,"fixture source scope");
    if(scenario=="owner")view.SetLocation(map,50,50,8);
    if(scenario=="close")view.Close();
    input.EmitSignal(LineEdit.SignalName.TextSubmitted,query);Check(!Highlight(),"retired submission cannot locate");await Frames();
    if(scenario is "owner" or "close")Check(!view.IsOpen,"retired submit cannot reopen");
   }
   else
   {
    Enter();await Frames();bool expected=scenario is "npc-immediate" or "monster-settled" or "curated";
    Check(Highlight()==expected,"unique explicit submit location "+scenario);
    Check(Get<string>("_npcQuery")==query,"latest rather than old query used");Check(requests==0,"submit never acts");
    if(expected)
    {
     Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("NEW 配置点"),"read-only explanation");
     input.EmitSignal(LineEdit.SignalName.TextChanged,query);Check(Highlight(),"same-value delayed notification preserves location");
     input.EmitSignal(LineEdit.SignalName.TextChanged,"stale notification");Check(Highlight()&&Get<string>("_npcQuery")==query,"stale notification does not change latest query");
     Type(input,"#999999");await Frames();Check(!Highlight(),"real newer query retires location");
    }
    else Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains(scenario is "bounds" or "unknown"?"不可定位":"零项或多项"),"non-locate reason shown");
   }
   Check(requests==0,"all three gameplay channels zero");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="actual engine typing and Enter; reflection view/mode setup; injected delayed/stale callbacks; not OS/Main"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
