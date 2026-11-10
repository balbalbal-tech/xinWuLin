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
  foreach(int width in new[]{1920,560})foreach(int edge in Enumerable.Range(0,8))
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   var row=new WorldMapCatalogNpc(2,100,"Monster",10,20,Monster:true,EntityId:1,PrototypeId:9,SourceRecordSha256:new string('c',64));
   var catalog=new WorldMapCatalog("runtime-point-legend",[new(2,"成都")],[],[row]);
   view.SetCatalog(catalog);view.SetLocation(2,50,50,1);var main=new NewConfiguredWorldMain();main.Install(view,catalog);Check(view.Open(),"open");await Frames();
   Call("SelectDetail",(uint)2,null);await Frames();Set("_localZoomStep",8);Call("BuildWindow");await Frames();
   var input=Find<LineEdit>("WorldMapEntitySearch");Type(input,"#100");Enter();await Frames();
   var cyan=Find<Control>("WorldMapRuntimeSnapshotPoint");var gold=Find<Control>("WorldMapEntityPointPreview");var birth=Find<Control>("WorldMapNpcMarker_100");
   var goldAt=gold.Position;var birthAt=birth.Position;var scroll=Find<ScrollContainer>("WorldMapLocalImageScroll");
   var map=OriginalWorldMapLocalMap.Resolve(2)!;double midX=(map.MinX+map.MaxX)/2,midZ=(map.MinZ+map.MaxZ)/2;
   var positions=new(double X,double Z)[]{(map.MinX,midZ),(map.MaxX,midZ),(midX,map.MinZ),(midX,map.MaxZ),(map.MinX,map.MinZ),(map.MinX,map.MaxZ),(map.MaxX,map.MinZ),(map.MaxX,map.MaxZ)};
   var at=positions[edge];int horizontal=scroll.ScrollHorizontal,vertical=scroll.ScrollVertical;
   main.Time(200);Check(main.Full(2,at.X,at.Z),"real full accepts exact edge coordinate");await Frames();
   var size=Get<Vector2>("_detailImageSize");var expected=new Vector2((float)((at.X-map.MinX)/(map.MaxX-map.MinX)*size.X),(float)((1-(at.Z-map.MinZ)/(map.MaxZ-map.MinZ))*size.Y));
   Check(cyan.Visible&&(cyan.Position+cyan.Size/2).DistanceTo(expected)<.02f,"confirmed point is exact projection, not caption-clamped");
   Check(gold.Position==goldAt&&birth.Position==birthAt,"source positions unchanged");
   Check(scroll.ScrollHorizontal==horizontal&&scroll.ScrollVertical==vertical,"edge update does not auto-scroll");
   var caption=Find<Label>("WorldMapRuntimeSnapshotCaption");var offset=cyan.Position+caption.Position;
   Check(offset.X>=-.02f&&offset.Y>=-.02f&&offset.X+caption.Size.X<=size.X+.02f&&offset.Y+caption.Size.Y<=size.Y+.02f,"caption entirely within original canvas");
   var notice=Find<Label>("WorldMapRuntimeMonsterNotice");
   Check(notice.Visible&&notice.Text.Contains("金色圆框＝来源出生点定位")&&notice.Text.Contains("青色方框＝服务端确认快照")&&notice.Text.Contains("服务端最近确认位置"),"persistent textual color/source distinction without hover");
   Check(notice.Size.X<=width-40&&notice.Size.Y>=notice.GetCombinedMinimumSize().Y,"wrapped persistent legend fits width and height");
   var button=Find<Button>("WorldMapLocateRuntimeSnapshot");Check(button.Size.X<=width-40&&!button.Disabled,"explicit button remains available");
   for(Node? p=button.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer outer){outer.EnsureControlVisible(button);await Frames();}
   Click(button);await Frames();
   Check(WorldMapLocalZoom.TryCenter(map,at.X,at.Z,size.X,size.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target),"edge target accepted");
   Check(Math.Abs(scroll.ScrollHorizontal-target.Horizontal)<2&&Math.Abs(scroll.ScrollVertical-target.Vertical)<2,"actual explicit button centers with original edge clamp");
   Check(requests==0,"legend/caption/explicit scroll issue no request");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="real owner/provider/pose state in dependency shell; persistent color legend and eight edge/corner caption geometry at two widths; actual explicit button; not fullMain/OS/server"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
