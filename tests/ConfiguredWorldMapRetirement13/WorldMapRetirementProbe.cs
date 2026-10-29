using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class WorldMapRetirementProbe:Node
{
 private readonly List<string> checks=[];private string output="";private SubViewport viewport=null!;
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 private async Task Click(Button b){var at=(b.GetGlobalTransform()*new Rect2(Vector2.Zero,b.Size)).GetCenter();if(!new Rect2(Vector2.Zero,new Vector2(1440,900)).HasPoint(at))throw new Exception("button_not_in_viewport");viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=false,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("WORLD_MAP_OUTPUT");if(output=="")throw new Exception("output_required");
   Check(typeof(ConfiguredWorldMapView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("WORLD_MAP_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewConfiguredEntity).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("WORLD_MAP_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);var view=new ConfiguredWorldMapView();canvas.AddChild(view);
   // Controlled presentation catalog, not a server admission or a new portal grant.
   // Names/calibration come from existing original source map records; the portal is
   // an isolated UI callback fixture, never connected to Main or a transport.
   var maps=new[]{new WorldMapCatalogMap(25,OriginalWorldMapLocalMap.Resolve(25)!.Name,25,"NativeNavigationAvailable"),new WorldMapCatalogMap(3,OriginalWorldMapLocalMap.Resolve(3)!.Name,3,"NotConverted")};
   var portal=new WorldMapCatalogPortal("controlled-local-ui",25,25,"受控只读传送点",30,30,3,"TEST_ONLY_NO_SERVER",true);
   var catalog=new WorldMapCatalog("controlled-v1",maps,new[]{portal},Array.Empty<WorldMapCatalogNpc>());int requests=0,closed=0;view.PortalWalkRequested+=_=>requests++;view.OpenChanged+=open=>{if(!open)closed++;};view.SetCatalog(catalog);view.SetLocation(25,30,30,7);
   Check(view.Open()&&view.IsOpen,"known_current_map_opens");await Frames();
   var world=Nodes(view).OfType<TextureRect>().Single(x=>x.Name=="OriginalWorldTexture");var title=Nodes(view).OfType<Control>().Single(x=>x.Name=="OriginalWorldMapTitleBand");Check(world.Texture is ImageTexture&&world.Texture.GetWidth()==788&&world.Texture.GetHeight()==588&&Nodes(title).OfType<TextureRect>().Any(x=>x.Texture?.GetWidth()==2048),"actual_original_world_and_title_textures");
   Check(Nodes(view).OfType<Label>().Any(x=>x.Text.StartsWith("当前：泉州")&&x.Text.Contains("30.0")),"current_source_map_name_and_observed_coordinates");
   await Click(Nodes(view).OfType<Button>().Single(x=>x.Name=="WorldMapSelect_3"));Check(Nodes(view).Any(x=>x.Name=="WorldMapLocalCanvas")&&Nodes(view).OfType<Label>().Any(x=>x.Text.Contains("配置参考"))&&requests==0,"configured_other_map_read_only_detail_no_travel");
   await Click(Nodes(view).OfType<Button>().Single(x=>x.Text=="← 世界地图"));Check(Nodes(view).Any(x=>x.Name=="OriginalWorldTexture")&&requests==0,"real_back_button_returns_world_without_request");
   await Click(Nodes(view).OfType<Button>().Single(x=>x.Text=="当前位置"));var oldPortal=Nodes(view).OfType<Button>().Single(x=>x.Name=="WorldMapPortal_25");
   var state=(WorldMapWindowState)typeof(ConfiguredWorldMapView).GetField("_state",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(view)!;long prior=state.ViewGeneration;
   view.SetCatalog(new WorldMapCatalog("controlled-v2",maps,new[]{portal},Array.Empty<WorldMapCatalogNpc>()));oldPortal.EmitSignal(BaseButton.SignalName.Pressed);
   Check(view.IsOpen&&state.ViewGeneration>prior&&requests==0&&closed==0,"valid_catalog_refresh_stays_open_old_portal_generation_rejected");await Frames();
   var stalePortal=Nodes(view).OfType<Button>().Single(x=>x.Name=="WorldMapPortal_25");view.SetCatalog(new WorldMapCatalog("controlled-current-removed",new[]{maps[1]},Array.Empty<WorldMapCatalogPortal>(),Array.Empty<WorldMapCatalogNpc>()));stalePortal.EmitSignal(BaseButton.SignalName.Pressed);
   Check(!view.IsOpen&&!view.Visible&&closed==1&&state.CurrentMapId==25&&state.OwnerEpoch==7&&state.X==30&&state.Z==30,"removed_current_map_closes_once_without_rewriting_location");
   Check(requests==0&&state.RequestPortal(portal.Key,25,25,prior) is null&&view.GetChildCount()==0,"retired_portal_callbacks_and_owned_window_cleared");
   Check(!view.Open()&&!view.Visible&&closed==1,"cannot_reopen_until_current_map_returns");
   view.SetCatalog(catalog);Check(view.Open(),"valid_catalog_restores_open_permission");await Frames();
   viewport.PushInput(new InputEventKey{Pressed=true,Keycode=Key.Escape},true);await Frames();viewport.PushInput(new InputEventKey{Pressed=false,Keycode=Key.Escape},true);await Frames();Check(!view.IsOpen&&!view.Visible&&closed==2&&requests==0,"native_escape_closes_without_portal_request");
   view.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual native world-map resource/control/lifetime smoke with controlled read-only catalog; not Host/teleport admission/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
