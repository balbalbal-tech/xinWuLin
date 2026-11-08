using Godot;
using Jianxia2.Client.UI;
public partial class WorldMapHarness:Node
{
 ConfiguredWorldMapView view=null!;int checks,backgroundClicks;readonly List<WorldMapPortalSelection> requests=[];
 readonly WorldMapCatalog catalog=new("fixture-source-directory",[new(8,"泉州府西"),new(25,"泉州"),new(170,"洞房花烛")],
 [new("portal-open",25,101,"传送NPC",20,30,8),new("portal-blocked",25,102,"未开放NPC",20,30,170,Available:false,AvailabilityCode:"blocked"),new("remote-portal",8,103,"远图NPC",0,0,25)],[]);
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);var canvas=new CanvasLayer();AddChild(canvas);
   var background=new Button{Text="Reconnect",Position=new(1700,5),Size=new(200,50)};canvas.AddChild(background);background.Pressed+=()=>backgroundClicks++;
   view=new();canvas.AddChild(view);view.PortalWalkRequested+=r=>requests.Add(r);view.SetCatalog(catalog);view.SetLocation(25,20,30,1);await Frames();
   Check(view.Open(),"opens for admitted current map");await Frames();
   Check(Find<TextureRect>("OriginalWorldTexture")?.Texture is{} texture&&texture.GetWidth()==788&&texture.GetHeight()==588,"original world art dimensions retained");
   Check(Find<Button>("WorldMapSelect_25")?.Text.StartsWith("● ")==true,"current map highlighted in list");
   Check(Nodes(view).OfType<TextureRect>().Any(t=>t.Texture is AtlasTexture a&&a.Region==new Rect2(193,579,26,30)),"original current-map flag atlas region retained");
   var oldRow=Find<Button>("WorldMapSelect_8")!;var search=Find<LineEdit>("WorldMapSearch")!;
   search.Text="25";search.EmitSignal(LineEdit.SignalName.TextChanged,"25");
   Check(Find<Button>("WorldMapSelect_8") is null&&Find<Button>("WorldMapSelect_25") is not null,"search filters actual map buttons");
   oldRow.EmitSignal(Button.SignalName.Pressed); // queued callback from the removed row, before deferred disposal
   Check(Find<ScrollContainer>("WorldMapRegionScroll") is not null,"removed map row cannot navigate after search replacement");
   await Frames();await Click(Find<Button>("WorldMapSelect_25")!);
   Check(Find<Control>("WorldMapLocalCanvas") is not null,"real current-map click shows calibrated original local image");
   for(int i=0;i<8;i++)await Click(Find<Button>("WorldMapLocalZoomIn")!);
   var imageScroll=Find<ScrollContainer>("WorldMapLocalImageScroll")!;
   var imageCanvas=Find<Control>("WorldMapLocalCanvas")!;
   imageScroll.ScrollVertical=(int)((imageScroll.GetVScrollBar().MaxValue-imageScroll.GetVScrollBar().Page)*.65);
   imageScroll.ScrollHorizontal=(int)Math.Max(0,(imageScroll.GetHScrollBar().MaxValue-imageScroll.GetHScrollBar().Page)*.6);
   Check(WorldMapLocalZoom.TryViewportCenter(imageCanvas.CustomMinimumSize.X,imageCanvas.CustomMinimumSize.Y,
     imageScroll.GetHScrollBar().Page,imageScroll.GetVScrollBar().Page,imageScroll.ScrollHorizontal,imageScroll.ScrollVertical,out var zoomAnchor),"capture real panned viewport");
   await Click(Find<Button>("WorldMapLocalZoomOut")!);
   imageScroll=Find<ScrollContainer>("WorldMapLocalImageScroll")!;imageCanvas=Find<Control>("WorldMapLocalCanvas")!;
   Check(WorldMapLocalZoom.TryRestoreViewportCenter(zoomAnchor,imageCanvas.CustomMinimumSize.X,imageCanvas.CustomMinimumSize.Y,
     imageScroll.GetHScrollBar().Page,imageScroll.GetVScrollBar().Page,out var expected)&&
     Math.Abs(imageScroll.ScrollHorizontal-expected.Horizontal)<2&&Math.Abs(imageScroll.ScrollVertical-expected.Vertical)<2,
     "real zoom restores panned image center after deferred layout");
   Check(requests.Count==0,"zoom emits no portal requests");
   await Click(Find<Button>("WorldMapLocalZoomFit")!);
   imageScroll=Find<ScrollContainer>("WorldMapLocalImageScroll")!;
   Check(imageScroll.ScrollVertical==0&&imageScroll.ScrollHorizontal==0,"fit returns to bounded zero scroll");
   var available=Find<Button>("WorldMapPortal_101")!;var blocked=Find<Button>("WorldMapPortal_102")!;
   Check(!available.Disabled&&blocked.Disabled,"only current available portal offers walk request");
   await Click(available);Check(requests.Count==1&&requests[0]==new WorldMapPortalSelection("portal-open",25,101,1),"actual pointer emits exact portal identity and epoch, not teleport");
   view.Close();available.EmitSignal(Button.SignalName.Pressed);Check(requests.Count==1&&!view.IsOpen,"closed-window portal callback cannot repeat request");await Frames();await Click(background);Check(backgroundClicks==1,"close removes full-screen pointer blocker");
   view.Open();await Frames();await Click(Find<Button>("WorldMapSelect_8")!);Check(Find<Button>("WorldMapPortal_103")!.Disabled,"remote map portal is read-only");
   view.SetLocation(8,1,2,2);Check(!view.IsOpen,"map epoch change closes previous world-map window");view.Open();await Frames();
   Check(Find<Button>("WorldMapSelect_8")!.Text.StartsWith("● "),"new map highlight uses new authoritative location");
   GetViewport().PushInput(new InputEventKey{Pressed=true,Keycode=Key.Escape},true);await Frames();Check(!view.IsOpen,"Escape closes and releases map input");
   view.SetCatalog(new("replacement",[new(25,"泉州")],[],[]));Check(!view.Open(),"removed current map cannot reopen stale catalog");
   view.SetCatalog(catalog);view.SetLocation(25,20,30,3);view.Open();await Frames();await Click(Find<Button>("WorldMapSelect_25")!);
   Find<Button>("WorldMapLocalZoomIn")!.EmitSignal(Button.SignalName.Pressed);
   view.Close();view.Open();await Frames();
   Check(Find<Control>("WorldMapLocalCanvas") is null&&Find<ScrollContainer>("WorldMapRegionScroll") is not null,
     "retired zoom callback does not mutate reopened overview");
   Check(requests.Count==1,"selection/filter/close/epoch changes issue no other portal requests");await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_WORLD_MAP_ADAPTER");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 T? Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().FirstOrDefault(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 void Check(bool ok,string m){if(!ok)throw new Exception("FAIL "+m);checks++;GD.Print("PASS "+checks+" "+m);}
}
