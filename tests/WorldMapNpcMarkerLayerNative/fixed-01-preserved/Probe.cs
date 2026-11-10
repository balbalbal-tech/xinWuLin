using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;WorldMapCatalog catalog=null!;WorldMapCatalogMap[] maps=[];WorldMapCatalogNpc[] rows=[];WorldMapCatalogPortal[] portals=[];WorldMapCatalogNpc[] npc25=[];
 int checks,requests,modeledSignals;readonly List<object> observations=[];
 void Check(bool ok,string reason){if(!ok)throw new Exception(reason);checks++;}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 CheckBox Choice()=>Find<CheckBox>("WorldMapNpcMarkerLayer");
 Control Marker(uint spawn)=>Find<Control>("WorldMapNpcMarker_"+spawn);
 int VisibleNpcs()=>npc25.Count(r=>Marker(r.SpawnId).IsVisibleInTree());
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Reveal(Control c)
 {
  for(Node? n=c.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(c);await Frames();}
  var at=c.GetGlobalRect().GetCenter();Check(c.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(at),"actual target visible:"+c.Name);
  for(Node? n=c.GetParent();n is not null;n=n.GetParent())if(n is Control clip&&clip.ClipContents)Check(clip.GetGlobalRect().HasPoint(at),"actual target within clip");
 }
 async Task Click(Control c,MouseButton button=MouseButton.Left,int? item=null)
 {
  await Reveal(c);var at=item is int i?c.GlobalPosition+((ItemList)c).GetItemRect(i).GetCenter():c.GetGlobalRect().GetCenter();
  Check(GetViewport().GetVisibleRect().HasPoint(at),"row/button in viewport");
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
  if(target is PopupMenu)Check(!Input.IsKeyPressed(key),"popup key released");
 }
 async Task Query(string text)
 {
  var input=Find<LineEdit>("WorldMapEntitySearch");await Click(input);input.SelectAll();
  GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Keycode=Key.Backspace,Pressed=false},true);
  foreach(char c in text){GetViewport().PushInput(new InputEventKey{Unicode=c,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=c,Pressed=false},true);}await Frames();Check(input.Text==text,"actual typed query");
 }
 async Task Mode(bool original)
 {
  var choice=Choice();if(choice.ButtonPressed!=original)await Click(choice);
  AssertMode(original);
 }
 void AssertMode(bool original)
 {
  var choice=Choice();Check(choice.ButtonPressed==original,"actual checkbox state without corrective action");Check(VisibleNpcs()==(original?55:65),"actual SourceNpc marker count55/65");
  Check(npc25.All(r=>Marker(r.SpawnId).Visible==(!original||WorldMapNpcMarkerQualification.Matches(r))),"each actual marker reflects exact qualification");
  Check(Nodes(view).Count(n=>n.Name.ToString().StartsWith("WorldMapPortalMarker_",StringComparison.Ordinal))==3,"three portal icons retained");
  Check(Nodes(view).OfType<Label>().Count(n=>n.Name.ToString().StartsWith("WorldMapOriginalPortalLabel_",StringComparison.Ordinal)&&n.IsVisibleInTree())==3,"three portal short labels retained");
  Check(Find<Label>("WorldMapNpcMarkerLayerStatus").Text.Contains("来源55")&&Find<Label>("WorldMapNpcMarkerLayerStatus").Text.Contains("来源51"),"55qualification and51curated explained independently");
 }
 void Record(string name)=>observations.Add(new{name,visibleNpcs=VisibleNpcs(),original=Choice().ButtonPressed,requests,viewport=new{width=GetViewport().GetVisibleRect().Size.X,height=GetViewport().GetVisibleRect().Size.Y}});
 async Task Select(uint map){await Click(Find<Button>("WorldMapSelect_"+map));}
 void Stale(CheckBox old,bool value){if(GodotObject.IsInstanceValid(old)){old.EmitSignal(BaseButton.SignalName.Toggled,value);modeledSignals++;}}
 public override async void _Ready()
 {
  try
  {
   SourceIdentity.Run();using var data=JsonDocument.Parse(File.ReadAllText("fixture.json"));using var source=JsonDocument.Parse(File.ReadAllText("qualification.json"));
   maps=JsonSerializer.Deserialize<WorldMapCatalogMap[]>(data.RootElement.GetProperty("maps").GetRawText())!;rows=JsonSerializer.Deserialize<WorldMapCatalogNpc[]>(data.RootElement.GetProperty("rows").GetRawText())!;portals=JsonSerializer.Deserialize<WorldMapCatalogPortal[]>(data.RootElement.GetProperty("portals").GetRawText())!;
   npc25=rows.Where(r=>r.MapId==25&&r.SourceNpc).ToArray();Check(npc25.Length==65&&npc25.All(r=>!r.Monster),"real full65 NPC projection, not curated51 subset");
   var originals=source.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(r=>r.GetProperty("spawn").GetUInt32());Check(originals.Count==65,"all65source comparisons");
   foreach(var row in npc25)
   {
    bool expected=originals[row.SpawnId].GetProperty("originalStaticMarkerEligible").GetBoolean();Check(WorldMapNpcMarkerQualification.Matches(row)==expected,"each65exact role/qualification");
    foreach(var bad in new[]{row with{Name=row.Name+"?"},row with{X=row.X+0.5},row with{Z=row.Z+0.5},row with{PrototypeId=row.PrototypeId+1},row with{EntityId=row.EntityId+1},row with{SourceRecordSha256=new string('a',64)},row with{MapId=2},row with{SourceNpc=false,Monster=true}})
     Check(!WorldMapNpcMarkerQualification.Matches(bad),"identity and legal nonNpc/Monster cannot gain qualification");
   }
   Check(npc25.Count(WorldMapNpcMarkerQualification.Matches)==55,"55 exact source marker qualifiers");
   GetTree().Root.Size=new(1920,1440);GetTree().Root.ContentScaleSize=new(1920,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(1920,1440),"actual wide viewport");
   var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.PointWalkRequested+=_=>requests++;view.NpcWalkRequested+=_=>requests++;view.PortalWalkRequested+=_=>requests++;
   catalog=new WorldMapCatalog("full65-npc-layer",maps,portals,rows);view.SetCatalog(catalog);view.SetLocation(25,51,42,7);Check(view.Open(),"open");await Frames();await Select(25);AssertMode(false);Record("actual-default65");
   Check(WorldMapCuratedNpc.Find(catalog,25).Count==51,"curated51 independent of55 marker qualification");
   await Query("#24838");var list=Find<ItemList>("WorldMapNpcList");Check(list.ItemCount==1&&list.GetItemText(0).Contains("[24838]"),"actual excluded NPC directory row");await Click(list,MouseButton.Right,0);
   Check(Find<Label>("WorldMapNpcActionNotice").Text.Contains("NEW 来源配置点"),"real right click confirmed source point");
   var outline=Find<Control>("WorldMapEntityPointPreview");var pointPosition=outline.Position;Check(outline.Visible,"confirmed outline visible");
   var query=Find<LineEdit>("WorldMapEntitySearch");var x=Find<LineEdit>("WorldMapCoordinateX");var z=Find<LineEdit>("WorldMapCoordinateZ");string oldX=x.Text,oldZ=z.Text;
   await Mode(true);Check(!Marker(24838).Visible,"ineligible icon alone hidden");Check(ReferenceEquals(outline,Find<Control>("WorldMapEntityPointPreview"))&&outline.Visible&&outline.Position==pointPosition,"confirmed point same visible object and position");await Reveal(outline);
   Check(ReferenceEquals(query,Find<LineEdit>("WorldMapEntitySearch"))&&query.Text=="#24838"&&ReferenceEquals(list,Find<ItemList>("WorldMapNpcList"))&&list.ItemCount==1,"query and result list not rebuilt or filtered");
   Check(ReferenceEquals(x,Find<LineEdit>("WorldMapCoordinateX"))&&ReferenceEquals(z,Find<LineEdit>("WorldMapCoordinateZ"))&&x.Text==oldX&&z.Text==oldZ,"coordinate controls and drafts unchanged");Record("55-hidden-icon-confirmation-preserved");
   await Mode(false);Check(outline.Visible&&outline.Position==pointPosition,"restore65 retains confirmation");Record("restore65-in-place");
   await Query("");var kind=Find<OptionButton>("WorldMapEntityKind");await Reveal(kind);kind.GrabFocus();await KeyPress(GetViewport(),Key.Space);var popup=kind.GetPopup();Check(popup.Visible,"real native kind popup");await KeyPress(popup,Key.Up);await KeyPress(popup,Key.Enter);Check(kind.Selected==4&&Find<ItemList>("WorldMapNpcList").ItemCount==51,"real curated51 directory");
   await Mode(true);Check(Find<ItemList>("WorldMapNpcList").ItemCount==51,"mode55 does not replace curated51 list");Record("curated51-independent");
   var oldChoice=Choice();await Click(Find<Button>("WorldMapLocalZoomIn"));AssertMode(true);Check(!GodotObject.IsInstanceValid(oldChoice)||!oldChoice.IsInsideTree(),"zoom retires old control");
   await Click(Find<Button>("WorldMapSortNearbyPortals"));AssertMode(true);await Click(Find<Button>("WorldMapLocalZoomFit"));AssertMode(true);await Click(Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新"));AssertMode(true);Record("zoom-sort-fit-refresh-keeps55");
   GetTree().Root.Size=new(560,1440);GetTree().Root.ContentScaleSize=new(560,1440);await Frames();await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(560,1440),"actual560x1440viewport");AssertMode(true);await Reveal(Choice());Check(Choice().Size.X<=520,"checkbox fits representative compact width");Record("passive-resize-keeps55");
   GetTree().Root.Size=new(1920,1440);GetTree().Root.ContentScaleSize=new(1920,1440);await Frames();await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(1920,1440),"actual wide viewport restored before directory actions");AssertMode(true);Record("wide-restore-keeps55");
   await Select(2);Check(!Nodes(view).Any(n=>n.Name=="WorldMapNpcMarkerLayer"),"unaudited map no qualification selector");await Select(25);AssertMode(false);Record("map-switch-restores-all");
   var choice=Choice();choice.EmitSignal(BaseButton.SignalName.Toggled,true);modeledSignals++;AssertMode(false);Check(VisibleNpcs()==65,"same-generation stale bool ignored");
   var box=choice.GetParent<Control>();box.Hide();choice.SetPressedNoSignal(true);choice.EmitSignal(BaseButton.SignalName.Toggled,true);modeledSignals++;Check(npc25.All(r=>Marker(r.SpawnId).Visible),"hidden selector callback cannot hide icons");choice.SetPressedNoSignal(false);box.Show();await Frames();AssertMode(false);Record("modeled-hidden-and-stale-signals");
   await Mode(true);oldChoice=Choice();catalog=new WorldMapCatalog("replacement-full65",maps,portals,rows);view.SetCatalog(catalog);Stale(oldChoice,true);await Frames();AssertMode(false);Record("catalog-and-old-callback-reset");
   await Mode(true);oldChoice=Choice();view.Close();Stale(oldChoice,true);Check(!view.IsOpen,"old close signal cannot reopen");Check(view.Open(),"reopen");await Frames();await Select(25);AssertMode(false);Record("close-open-restores-all");
   await Mode(true);oldChoice=Choice();view.SetLocation(25,51,42,8);Stale(oldChoice,true);Check(!view.IsOpen,"new owner closes old map");Check(view.Open(),"new-owner reopen");await Frames();await Select(25);AssertMode(false);Record("owner-restores-all");
   await Mode(true);view.SetLocation(2,51,42,8);Check(!view.IsOpen,"current map change closes old context");Check(view.Open(),"new-map reopen");await Frames();await Select(25);AssertMode(false);Record("current-map-restores-all");
   await Mode(true);view.SetExperimentalMapScope(new uint[]{25,2},false,"NEW test display scope");await Frames();AssertMode(false);Record("scope-restores-all");
   await Mode(true);await Select(25);AssertMode(false);Record("explicit-reselect-restores-all");
   Check(requests==0,"layer and readonly test flows emit no gameplay intents");
   File.WriteAllText("fixed-01.PASS.json",JsonSerializer.Serialize(new{checks,observations,requests,modeledSignals,fullSourceNpcs=65,originalQualified=55,separateCurated=51,sourceRowsChecked=65,baseline="4824 View69cf plus444/helper442/c53",scope="map25 only, actual1920/560x1440 representative viewport; modeled stale signals labeled; not Main/network/OS/pixel acceptance"},new JsonSerializerOptions{WriteIndented=true})+"\n");GD.Print($"PASS {checks} NPC marker-layer checks;65/55/65 real icons; requests={requests}; observations={observations.Count}");GetTree().Quit(0);
  }
  catch(Exception e){File.WriteAllText("fixed-01.failure.txt",e.ToString());GD.PrintErr(e);GetTree().Quit(1);}
 }
}
