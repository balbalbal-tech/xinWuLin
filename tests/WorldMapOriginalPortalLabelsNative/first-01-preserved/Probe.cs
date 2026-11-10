using Godot;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Security.Cryptography;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;WorldMapCatalogMap[] maps=[];WorldMapCatalogNpc[] rows=[];WorldMapCatalogPortal[] portals=[];
 int checks,pointIntents,npcIntents,portalIntents;bool pointAuthority=true;readonly List<object> observations=[];
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 T Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().Single(n=>n.Name==name);
 Label[] Labels()=>Nodes(view).OfType<Label>().Where(n=>n.Name.ToString().StartsWith("WorldMapOriginalPortalLabel_",StringComparison.Ordinal)).ToArray();
 void Check(bool ok,string reason){if(!ok)throw new Exception(reason);checks++;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Reveal(Control control)
 {
  for(Node? n=control.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(control);await Frames();}
  Check(control.IsVisibleInTree(),"actual control visible:"+control.Name);var at=control.GetGlobalRect().GetCenter();Check(GetViewport().GetVisibleRect().HasPoint(at),"control inside actual viewport");
  for(Node? n=control.GetParent();n is not null;n=n.GetParent())if(n is Control c&&c.ClipContents)Check(c.GetGlobalRect().HasPoint(at),"control inside actual clip");
 }
 async Task ClickAt(Vector2 at)
 {
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true,ButtonMask=MouseButtonMask.Left},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
 async Task Click(Control c){await Reveal(c);await ClickAt(c.GetGlobalRect().GetCenter());}
 async Task<CanvasLayer> Open(int width=1920,uint current=25,uint selected=25,WorldMapCatalogPortal[]? replacements=null)
 {
  GetTree().Root.Size=new(width,1440);GetTree().Root.ContentScaleSize=new(width,1440);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(width,1440),"actual viewport after frames");
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
  view.PointWalkRequested+=r=>{pointIntents++;pointAuthority&=view.CurrentPointRequest(r);};view.NpcWalkRequested+=_=>npcIntents++;view.PortalWalkRequested+=_=>portalIntents++;
  view.SetCatalog(new WorldMapCatalog("portal-short-label-native",maps,replacements??portals,rows));view.SetLocation(current,51,42,7);Check(view.Open(),"open");await Frames();await Click(Find<Button>("WorldMapSelect_"+selected));return canvas;
 }
 async Task Close(CanvasLayer canvas){view.Free();canvas.Free();await Frames();}
 async Task Layout(int expected)
 {
  var labels=Labels();Check(labels.Length==expected,"actual label count expected "+expected+" actual "+labels.Length);if(expected==0)return;
  var holder=Find<Control>("WorldMapLocalCanvas");var markers=holder.GetChildren().OfType<Control>().Where(c=>c.Name.ToString().StartsWith("WorldMapNpcMarker_",StringComparison.Ordinal)||c.Name.ToString().StartsWith("WorldMapPortalMarker_",StringComparison.Ordinal)).ToArray();
  foreach(var label in labels)
  {
   Check(label.MouseFilter==Control.MouseFilterEnum.Ignore,"label does not intercept GUI input");Check(label.GetThemeFontSize("font_size")==14&&label.GetThemeFont("font").GetStringSize(label.Text,fontSize:14).X>0,"actual inherited font shapes original text");
   Check(label.Text==(label.Name.ToString() switch {"WorldMapOriginalPortalLabel_281"=>"罗浮山","WorldMapOriginalPortalLabel_282"=>"泉州府北","WorldMapOriginalPortalLabel_283"=>"泉州府西",_=>"unrecognized"}),"exact original short text");
   Check(new Rect2(Vector2.Zero,holder.Size).Encloses(label.GetRect().Grow(1)),"actual label inside image edges");
   foreach(var marker in markers){Check(!label.GetRect().Grow(1).Intersects(marker.GetRect().Grow(2)),"label not over static marker");Check(label.GetIndex()<marker.GetIndex(),"label drawn below marker");}
   Check(label.GetIndex()>0,"label above image");await Reveal(label);
  }
  for(int i=0;i<labels.Length;i++)for(int j=i+1;j<labels.Length;j++)Check(!labels[i].GetRect().Grow(1).Intersects(labels[j].GetRect().Grow(1)),"labels do not overlap");
 }
 void Record(string name)=>observations.Add(new{name,labels=Labels().Select(l=>new{text=l.Text,x=l.Position.X,y=l.Position.Y,w=l.Size.X,h=l.Size.Y}).ToArray(),viewport=new{width=GetViewport().GetVisibleRect().Size.X,height=GetViewport().GetVisibleRect().Size.Y},pointIntents,npcIntents,portalIntents});
 public override async void _Ready()
 {
  try
  {
   SourceIdentity.Run();using var doc=JsonDocument.Parse(File.ReadAllText("fixture.json"));maps=JsonSerializer.Deserialize<WorldMapCatalogMap[]>(doc.RootElement.GetProperty("maps").GetRawText())!;rows=JsonSerializer.Deserialize<WorldMapCatalogNpc[]>(doc.RootElement.GetProperty("rows").GetRawText())!;portals=JsonSerializer.Deserialize<WorldMapCatalogPortal[]>(doc.RootElement.GetProperty("portals").GetRawText())!;
   Check(portals.Length==3&&portals.All(p=>!p.Available&&!p.AvailabilityKnown),"controlled availability unknown; metadata not travel permission");
   // The copied target asset only, never the source donor. Restore even on assertion failure.
   string asset=ProjectSettings.GlobalizePath("res://assets/ui/source/worldmap/local/25.png"),held=asset+".missing-phase";Check(File.Exists(asset)&&!File.Exists(held),"exclusive missing-resource phase");var assetHash=SHA256.HashData(File.ReadAllBytes(asset));
   File.Move(asset,held);
   try{var canvas=await Open();await Layout(0);Check(!Nodes(view).Any(n=>n.Name=="WorldMapLocalCanvas"),"real missing-map image prevents canvas");Check(Nodes(view).OfType<Label>().Any(l=>l.Text.Contains("未匹配区域地图图片")),"actual missing-image explanation");Record("copied-map25-image-missing");await Close(canvas);}
   finally{if(File.Exists(held))File.Move(held,asset);Check(SHA256.HashData(File.ReadAllBytes(asset)).SequenceEqual(assetHash),"copied resource restored exactly");}
   foreach(int width in new[]{1920,560})
   {
    var canvas=await Open(width);await Layout(3);Record("three-visible-fit");var old=Labels();await Click(Find<Button>("WorldMapLocalZoomIn"));await Layout(3);Check(old.All(l=>!GodotObject.IsInstanceValid(l)||!l.IsInsideTree()),"zoom retires old labels");Record("zoom-rebuilt");
    old=Labels();await Click(Find<Button>("WorldMapLocalZoomFit"));await Layout(3);Check(old.All(l=>!GodotObject.IsInstanceValid(l)||!l.IsInsideTree()),"fit retires old labels");
    await Click(Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新"));await Layout(3);Record("fit-refresh-rebuilt");
    var label=Labels().First();await Reveal(label);var at=label.GetGlobalRect().GetCenter();int before=pointIntents;await ClickAt(at);Check(pointIntents==before+1,"label click passes to unchanged current-map point intent");
    label.Visible=false;await Frames();await ClickAt(at);Check(pointIntents==before+2,"same point without label has same native intent");label.Visible=true;
    await Click(Find<TextureRect>("WorldMapPortalMarker_281"));Check(pointIntents==before+3,"existing portal icon retains underlying point-click behavior");Check(npcIntents==0&&portalIntents==0,"no NPC or teleport request introduced");Record("input-pass-through-compared");
    old=Labels();view.SetLocation(2,51,42,8);await Frames();Check(!view.IsOpen&&old.All(l=>!GodotObject.IsInstanceValid(l)||!l.IsInsideTree()),"owner retirement removes labels");await Close(canvas);
   }
   {
    var canvas=await Open(current:2);await Layout(3);int before=pointIntents;await Click(Labels()[0]);Check(pointIntents==before,"remote-map label does not enable point walking");Record("remote-map-readonly");await Close(canvas);
   }
   {
    var canvas=await Open(selected:2);await Layout(0);Record("other-map-no-labels");await Close(canvas);
   }
   {
    var changed=new[]{portals[0] with{Name=portals[0].Name+"?"},portals[1] with{Key=portals[1].Key+"?"},portals[2] with{X=portals[2].X+0.5}};
    var canvas=await Open(replacements:changed);await Layout(0);Check(Nodes(view).Count(n=>n.Name.ToString().StartsWith("WorldMapPortalMarker_",StringComparison.Ordinal))==3,"metadata mismatch does not remove existing icons");Record("three-exact-mismatch-counterexamples");await Close(canvas);
   }
   {
    var canvas=await Open(replacements:new[]{portals[0] with{TargetMapId=9},portals[1],portals[2]});await Layout(2);Check(Labels().All(l=>l.Name!="WorldMapOriginalPortalLabel_281"),"target mismatch omitted");Record("target-mismatch");await Close(canvas);
   }
   {
    var canvas=await Open();var old=Labels();view.SetCatalog(new WorldMapCatalog("replacement-without-first",maps,portals.Skip(1),rows));await Frames();Check(old.All(l=>!GodotObject.IsInstanceValid(l)||!l.IsInsideTree()),"catalog replacement retires labels");view.SetLocation(25,51,42,9);Check(view.Open(),"reopen replacement catalog");await Frames();await Click(Find<Button>("WorldMapSelect_25"));await Layout(2);Record("catalog-replacement-no-invention");await Close(canvas);
   }
   Check(pointIntents==6&&pointAuthority&&npcIntents==0&&portalIntents==0,"only expected current native point intents, no gameplay transport invoked");
   File.WriteAllText("PASS.json",JsonSerializer.Serialize(new{checks,observations,pointIntents,npcIntents,portalIntents,pointAuthority,baseline="444 combination with c53,not229",scope="3 original map25 labels; representative1920/560x1440; local point-intent fixture not Main/network",fullMain=false,osInput=false,pixelAcceptance=false},new JsonSerializerOptions{WriteIndented=true})+"\n");GD.Print($"PASS {checks} original portal label native checks; pointIntents={pointIntents}; NPC={npcIntents}; portal={portalIntents}");GetTree().Quit(0);
  }
  catch(Exception e){File.WriteAllText("failure.txt",e.ToString());GD.PrintErr(e);GetTree().Quit(1);}
 }
}
