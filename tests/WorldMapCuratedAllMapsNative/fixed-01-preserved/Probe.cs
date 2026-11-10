using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;WorldMapCatalog catalog=null!;WorldMapCatalogMap[] maps=[];WorldMapCatalogNpc[] actual=[];
 int checks,requests;readonly List<object> observations=[];
 void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Control target,MouseButton button=MouseButton.Left,int? item=null)
 {
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(target);await Frames();}
  Vector2 at=item is int index?target.GlobalPosition+((ItemList)target).GetItemRect(index).GetCenter():target.GetGlobalRect().GetCenter();
  Check(target.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"native click target visible:"+target.Name);
  for(Node? n=target.GetParent();n is not null;n=n.GetParent())if(n is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(at),"native click within clip:"+target.Name);
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=true,ButtonMask=button==MouseButton.Left?MouseButtonMask.Left:MouseButtonMask.Right},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=button,Pressed=false},true);await Frames();
 }
 async Task KeyPress(Viewport target,Key key)
 {
  var down=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true,WindowId=target is Window w?w.GetWindowId():GetTree().Root.GetWindowId()};
  if(target is PopupMenu){Input.ParseInputEvent(down);Input.FlushBufferedEvents();}else target.PushInput(down,true);await Frames();
  Viewport release=target is Window window&&!window.Visible?GetViewport():target;
  var up=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false,WindowId=release is Window rw?rw.GetWindowId():GetTree().Root.GetWindowId()};
  if(target is PopupMenu){Input.ParseInputEvent(up);Input.FlushBufferedEvents();}else release.PushInput(up,true);await Frames();
  if(target is PopupMenu)Check(!Input.IsKeyPressed(key),"native popup key hold released");
 }
 async Task<PopupMenu> OpenKind()
 {
  var kind=Find<OptionButton>("WorldMapEntityKind");
  for(Node? n=kind.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer s){s.EnsureControlVisible(kind);await Frames();}
  kind.GrabFocus();await Frames();Check(kind.HasFocus(),"real kind control focused");await KeyPress(GetViewport(),Key.Space);
  var popup=kind.GetPopup();Check(popup.Visible,"native Space opened popup");return popup;
 }
 async Task Curated(){var popup=await OpenKind();await KeyPress(popup,Key.Up);await KeyPress(popup,Key.Enter);Check(Find<OptionButton>("WorldMapEntityKind").Selected==4&&!popup.Visible,"native popup chose curated");}
 async Task All(){var popup=await OpenKind();await KeyPress(popup,Key.Down);await KeyPress(popup,Key.Enter);Check(Find<OptionButton>("WorldMapEntityKind").Selected==0&&!popup.Visible,"native popup restored all");}
 async Task Query(string text)
 {
  var input=Find<LineEdit>("WorldMapEntitySearch");await Click(input);Check(input.HasFocus(),"real query field focused");input.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char ch in text){GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=ch,Pressed=false},true);}await Frames();Check(input.Text==text,"real keyboard query text");
 }
 async Task<CanvasLayer> Open(uint map,int width=1920,bool partial67=false)
 {
  GetTree().Root.Size=new(width,1440);GetTree().Root.ContentScaleSize=new(width,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(width,1440),"actual viewport size after frame");
  var omitted=WorldMapCuratedSourceIndex.Rows.Where(r=>r.Map==67).Select(r=>r.Spawn).ToHashSet();
  var rows=partial67?actual.Where(r=>r.MapId!=67||!omitted.Contains(r.SpawnId)).ToArray():actual;
  catalog=new("actual-five-map-representative"+(partial67?"-controlled-missing67":""),maps,[],rows);
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.NpcWalkRequested+=_=>requests++;view.PointWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
  view.SetCatalog(catalog);view.SetLocation(25,20,30,7);Check(view.Open(),"opened representative catalog");await Frames();await Click(Find<Button>("WorldMapSelect_"+map));
  var kind=Find<OptionButton>("WorldMapEntityKind");Check(kind.Selected==0,"all remains default");Check(kind.GetItemText(4)=="原版精选（只读）","map-neutral native label");return canvas;
 }
 void Notice(uint map,int current,int query)
 {
  string text=Find<Label>("WorldMapNpcActionNotice").Text;
  Check(text.Contains("原版精选来源候选 "+WorldMapCuratedNpc.SourceCandidateCountFor(map)),"correct original source count");
  Check(text.Contains("当前目录匹配 "+current),"separate current matching count");Check(text.Contains("当前查询 "+query),"separate current query count");
 }
 async Task Close(CanvasLayer canvas){view.Free();canvas.Free();await Frames();}
 void Record(string scenario,uint map,int width,int visible)=>observations.Add(new{scenario,map,width,actualViewportWidth=GetViewport().GetVisibleRect().Size.X,actualViewportHeight=GetViewport().GetVisibleRect().Size.Y,visible,requests});
 public override async void _Ready()
 {
  try
  {
   SourceIdentity.Run();using var fixture=JsonDocument.Parse(File.ReadAllText("fixture.json"));
   maps=fixture.RootElement.GetProperty("maps").EnumerateArray().Select(e=>new WorldMapCatalogMap(e.GetProperty("Id").GetUInt32(),e.GetProperty("Name").GetString()!)).ToArray();
   actual=JsonSerializer.Deserialize<WorldMapCatalogNpc[]>(fixture.RootElement.GetProperty("rows").GetRawText())!;
   Check(actual.Single(r=>r.MapId==67&&r.SpawnId==46351) is{Monster:true,SourceNpc:false},"actual excluded row remains Monster");
   foreach(var scenario in new[]{(Map:25u,Width:1920),(Map:2u,Width:1920),(Map:67u,Width:1920),(Map:67u,Width:560)})
   {
    var canvas=await Open(scenario.Map,scenario.Width);var expected=WorldMapCuratedNpc.Find(catalog,scenario.Map);Check(expected.Count==(scenario.Map==25?51:scenario.Map==2?57:33),"actual per-map exact matches");
    await Curated();Notice(scenario.Map,expected.Count,expected.Count);var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==expected.Count,"native curated row count");
    for(int i=0;i<expected.Count;i++)Check(list.GetItemText(i).Contains("["+expected[i].SpawnId+"]"),"native source order exact");
    Check(Find<OptionButton>("WorldMapEntityKind").Size.X<=scenario.Width-40,"native kind fits width");
    if(scenario.Map==67)
    {
     await Query("#46351");Notice(67,33,0);Check(!Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[46351]"),"real Monster excluded from curated");
     await All();Check(Find<ItemList>("WorldMapNpcList").ItemCount==1&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("怪")&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("[46351]"),"same actual Monster still exists in all directory");await Curated();Notice(67,33,0);
    }
    await Query("#"+expected[0].SpawnId);Notice(scenario.Map,expected.Count,1);list=Find<ItemList>("WorldMapNpcList");
    await Click(list,item:0);Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("NEW 来源配置点"),"physical curated left click really locates existing image; actual notice="+Find<Label>("WorldMapNpcActionNotice").Text);Check(requests==0,"curated left no gameplay request");
    await Click(list,MouseButton.Right,0);Check(requests==0,"curated right readonly");
    await Query("#4294967295");Notice(scenario.Map,expected.Count,0);Check(Find<ItemList>("WorldMapNpcList").ItemCount==1&&Find<ItemList>("WorldMapNpcList").GetItemText(0).Contains("未找到匹配"),"zero query does not invent row");
    Record("actual-map-curated-and-zero-query",scenario.Map,scenario.Width,expected.Count);await Close(canvas);
   }
   {
    var canvas=await Open(1);Check(Find<OptionButton>("WorldMapEntityKind").IsItemDisabled(4),"unsupported map1 curated disabled");var popup=await OpenKind();await KeyPress(popup,Key.Up);await KeyPress(popup,Key.Enter);Check(Find<OptionButton>("WorldMapEntityKind").Selected!=4&&requests==0,"native navigation cannot enter disabled curated mode");Record("no-source-map",1,1920,0);await Close(canvas);
   }
   {
    var canvas=await Open(501);await Curated();Notice(501,1,1);var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1,"qualified missing-image map retains readonly directory");await Click(list,item:0);Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("不可定位")&&requests==0,"missing image refuses location without invented resource or request");Record("missing-image-source-map",501,1920,1);await Close(canvas);
   }
   {
    var canvas=await Open(67,partial67:true);await Curated();Notice(67,0,0);Check(Find<ItemList>("WorldMapNpcList").ItemCount==1,"controlled missing-current context has only placeholder");await Query("#46351");Notice(67,0,0);Check(requests==0,"source counts cannot recreate omitted current NPC");Record("controlled-partial-catalog",67,1920,0);await Close(canvas);
   }
   {
    var canvas=await Open(67);await Curated();var list=Find<ItemList>("WorldMapNpcList");var popup=await OpenKind();view.SetLocation(2,20,30,8);
    if(GodotObject.IsInstanceValid(list))list.EmitSignal(ItemList.SignalName.ItemClicked,0L,Vector2.Zero,(long)MouseButton.Left);
    await Frames();Check(!view.IsOpen&&(!GodotObject.IsInstanceValid(popup)||!popup.Visible),"real owner retirement closes old popup");await KeyPress(GetViewport(),Key.Enter);Check(!view.IsOpen&&requests==0,"late native Enter and modeled old row callback cannot revive action");Record("retired-owner",67,1920,0);await Close(canvas);
   }
   Check(requests==0,"all observed game-request events remain zero");
   File.WriteAllText("PASS.json",JsonSerializer.Serialize(new{checks,requests,observations,nativePopupAndQuery=true,physicalRowClicks=true,oneRetiredSignalModeled=true,source758Current757=true,baseline="442 View666a+ExplicitDrafts+SourcePointc53 plus3 UI hunks",fullMain=false,osInput=false,pixelAcceptance=false,scope="five-map actual population subset; one controlled omission context"},new JsonSerializerOptions{WriteIndented=true})+"\n");GD.Print($"PASS {checks} native checks across {observations.Count} representative cases; requests={requests}");GetTree().Quit(0);
  }
  catch(Exception e){File.WriteAllText("failure.txt",e.ToString());GD.PrintErr(e);GetTree().Quit(1);}
 }
}
