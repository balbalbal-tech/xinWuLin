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
  foreach(int width in new[]{1920,560})foreach(string scenario in new[]{"fresh-click","expiry-click","old-button","death","life","receive","source","map","query","portal","close","bounds"})
  {
   GetWindow().Size=new(width,1080);await Frames();var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   var row=new WorldMapCatalogNpc(2,100,"Monster",10,20,Monster:true,EntityId:1,PrototypeId:9,SourceRecordSha256:new string('c',64));
   var catalog=new WorldMapCatalog("runtime-point",[new(2,"成都"),new(25,"泉州")],[new("portal",2,77,"Portal",20,30,25)], [row]);
   view.SetCatalog(catalog);view.SetLocation(2,50,50,1);var main=new NewConfiguredWorldMain();main.Install(view,catalog);Check(view.Open(),"open");await Frames();
   Call("SelectDetail",(uint)2,null);await Frames();Set("_localZoomStep",8);Call("BuildWindow");await Frames();
   var input=Find<LineEdit>("WorldMapEntitySearch");Type(input,"#100");Enter();await Frames();
   var cyan=Find<Control>("WorldMapRuntimeSnapshotPoint");var gold=Find<Control>("WorldMapEntityPointPreview");var birth=Find<Control>("WorldMapNpcMarker_100");
   Check(cyan.Visible&&gold.Visible&&cyan.Position!=gold.Position,"distinct cyan confirmed and gold source points");
   var goldAt=gold.Position;var birthAt=birth.Position;var cyanAt=cyan.Position;var scroll=Find<ScrollContainer>("WorldMapLocalImageScroll");
   var button=Find<Button>("WorldMapLocateRuntimeSnapshot");Check(!button.Disabled&&button.Text=="查看确认快照位置"&&button.Size.X<=width-40,"explicit button readable and enabled");
   void CheckStatic(){Check(gold.Position==goldAt&&birth.Position==birthAt,"source and birth points unchanged");Check(ReferenceEquals(input,Find<LineEdit>("WorldMapEntitySearch")),"no view rebuild");}
   if(scenario=="fresh-click")
   {
    int horizontal=scroll.ScrollHorizontal,vertical=scroll.ScrollVertical;main.Time(200);Check(main.Full(2,70,60),"new full actual state");await Frames();
    Check(cyan.Position!=cyanAt,"only selected cyan moves on confirmed frame");Check(scroll.ScrollHorizontal==horizontal&&scroll.ScrollVertical==vertical,"fresh position does not auto-scroll");CheckStatic();
    for(Node? p=button.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer outer){outer.EnsureControlVisible(button);await Frames();}
    main.Time(300);Check(main.Full(3,120,10),"newer pose after button was drawn");Click(button);await Frames();
    var size=Get<Vector2>("_detailImageSize");Check(WorldMapLocalZoom.TryCenter(OriginalWorldMapLocalMap.Resolve(2),120,10,size.X,size.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var expected),"fresh click target valid");
    Check(Math.Abs(scroll.ScrollHorizontal-expected.Horizontal)<2&&Math.Abs(scroll.ScrollVertical-expected.Vertical)<2,"click reads new pose rather than drawn cache");CheckStatic();
   }
   else if(scenario=="expiry-click")
   {
    for(Node? p=button.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer outer){outer.EnsureControlVisible(button);await Frames();}
    int x=scroll.ScrollHorizontal,y=scroll.ScrollVertical;main.Time(1100);Click(button);Check(!cyan.Visible,"expired click synchronously hides cyan");Check(button.Disabled&&!button.Visible,"expired button retired before next frame");Check(scroll.ScrollHorizontal==x&&scroll.ScrollVertical==y,"expired click cannot scroll old snapshot");await Frames();CheckStatic();
   }
   else if(scenario=="old-button")
   {
    main.Time(1100);Call("RefreshRuntimeMonsterPosition");Check(!cyan.Visible,"expiry hides cyan");main.Time(1200);Check(main.Full(2,70,60),"recover same life");Call("RefreshRuntimeMonsterPosition");
    int x=scroll.ScrollHorizontal,y=scroll.ScrollVertical;button.EmitSignal(BaseButton.SignalName.Pressed);Check(scroll.ScrollHorizontal==x&&scroll.ScrollVertical==y,"old callback cannot become new valid button");await Frames();Check(cyan.Visible,"new valid frame can recreate cyan");CheckStatic();
   }
   else if(scenario=="query"){Type(input,"missing");await Frames();Check(!cyan.Visible,"new query retires cyan");}
   else if(scenario=="portal")
   {
    var portal=Find<Button>("WorldMapPortalPreview_77");for(Node? p=portal.GetParent();p is not null;p=p.GetParent())if(p is ScrollContainer outer){outer.EnsureControlVisible(portal);await Frames();}
    Click(portal);await Frames();Check(!cyan.Visible,"portal selection retires cyan");
   }
   else if(scenario=="close"){view.Close();await Frames();Check(!view.IsOpen,"close retired entire runtime view");}
   else
   {
    if(scenario=="bounds"){main.Time(200);Check(main.Full(2,900,900),"finite wire pose outside map projection");}else main.Retire(scenario);
    Call("RefreshRuntimeMonsterPosition");Check(!cyan.Visible&&!button.Visible&&button.Disabled,"invalid state hides cyan and retires button");
    int x=scroll.ScrollHorizontal,y=scroll.ScrollVertical;button.EmitSignal(BaseButton.SignalName.Pressed);Check(scroll.ScrollHorizontal==x&&scroll.ScrollVertical==y,"invalidated callback cannot scroll");await Frames();CheckStatic();
   }
   Check(requests==0,"snapshot point and button issue no gameplay request");view.Free();canvas.Free();await Frames();
  }
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,scope="real owner/provider/pose state in dependency shell; cyan snapshot and actual explicit button; not fullMain/OS/server"})+"\n");GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
