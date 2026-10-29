using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class HudMapEntryProbe:Node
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
   output=OS.GetEnvironment("HUD_MAP_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceHudView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("HUD_MAP_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewConfiguredEntity).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("HUD_MAP_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);
   var hud=new NewConfiguredSourceHudView();canvas.AddChild(hud);int mapRequests=0;hud.Configure(()=>mapRequests++,()=>{},()=>{});hud.Present(true,null,null,true,false,false);await Frames();
   var source=hud.GetChildren().OfType<SourcePrefabView>().Single();var map=source.Component<Button>("$WorldMapBtn")!;
   await Click(map);Check(map.Name=="SourceHudWorldMap"&&mapRequests==1,"actual_original_map_button_emits_one_request");
   hud.Present(true,null,null,false,false,false);await Frames();await Click(map);Check(map.Disabled&&mapRequests==1,"unavailable_map_button_does_not_emit");
   hud.Present(false,null,null,false,false,false);await Frames();Check(!hud.Visible&&mapRequests==1,"hidden_hud_has_no_visible_map_entry");
   hud.Present(true,null,null,true,false,false);await Frames();await Click(map);Check(mapRequests==2&&!map.Disabled,"restored_original_map_entry_works_once");
   hud.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual original HUD map input with controlled admission booleans; no Main world/Host/teleport/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
