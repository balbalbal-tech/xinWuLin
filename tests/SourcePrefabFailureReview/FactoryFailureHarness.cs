using Godot;
using Jianxia2.Client.UI;
using System.Text.Json.Nodes;
using System.Reflection;
public partial class FactoryFailureHarness:Node
{
 int checks;string path="";byte[] original=[];Control host=null!;
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);host=new();AddChild(host);Ui.Fill(host);
   path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyNpcMainWindow.json");original=System.IO.File.ReadAllBytes(path);
   var keeper=SourcePrefabView.Create(host,"LegacyNpcMainWindow",exclusiveTextureLifetime:true);keeper.ShowRoot();await Frames();
   Check(keeper.SourceNodeCount>0,"actual original NPC resource opens before fault injection");
   var keeperTexture=Nodes(keeper).OfType<SourcePrefabImage>().First(i=>i.Texture is AtlasTexture).Texture!;
   var keeperFont=Nodes(keeper).OfType<Label>().First().GetThemeFont("font");
   foreach(bool exclusive in new[]{false,true})
   foreach(string fault in new[]{"components","border","color","font","png","input-font","json"})
   {
    var root=JsonNode.Parse(original)!;var nodes=root["nodes"]!.AsArray();
    var components=nodes.SelectMany(n=>n!["components"]!.AsArray()).Where(n=>n is not null).ToArray();
    var sprite=components.First(c=>c!["sprite"] is JsonObject)!["sprite"]!;
    switch(fault)
    {
     case "components":nodes[0]!["components"]=new JsonObject();break;
     case "border":sprite["border"]=new JsonArray(0);break;
     case "color":components.First(c=>c!["kind"]?.GetValue<string>()=="image")!["color"]=new JsonArray(1);break;
     case "font":components.First(c=>c!["kind"]?.GetValue<string>()=="text")!["font"]="res://assets/ui/source/missing-font.ttf";break;
     case "png":sprite["texture"]="res://assets/ui/source/missing-image.png";break;
     case "input-font":var last=nodes.Last()!["components"]!.AsArray();last.Add(new JsonObject{{"kind","toggle"},{"serialized",new JsonObject()},{"id","fault-toggle"},{"group",41},{"interactable",true}});last.Add(new JsonObject{{"kind","input"},{"serialized",new JsonObject()},{"id","fault-input"},{"font","res://assets/ui/source/missing-input.ttf"}});break;
    }
    string json=fault=="json"?"{":root.ToJsonString();
    // Both public file factory and internal retained-JSON factory must own their failures.
    Exception? caught=null;
    try
    {
     if(exclusive){var method=typeof(SourcePrefabView).GetMethod("CreateFromJson",BindingFlags.Static|BindingFlags.NonPublic)!;method.Invoke(null,new object[]{host,"LegacyNpcMainWindow",json,true});}
     else{System.IO.File.WriteAllText(path,json);SourcePrefabView.Create(host,"LegacyNpcMainWindow");}
    }
    catch(TargetInvocationException e){caught=e.InnerException;}
    catch(Exception e){caught=e;}
    if(caught?.Data.Contains("SourcePrefabConstructionCleanupFailure")==true)GD.PrintErr(caught);
    Type expected=fault switch{"components"=>typeof(InvalidOperationException),"border" or "color"=>typeof(IndexOutOfRangeException),"json"=>typeof(System.Text.Json.JsonException),_=>typeof(InvalidDataException)};
    if(fault=="json")GD.Print("JSON parser failure type: "+caught?.GetType().FullName);
    Check((fault=="json"?caught is System.Text.Json.JsonException:caught?.GetType()==expected)&&!caught.Data.Contains("SourcePrefabConstructionCleanupFailure"),$"{fault}/{exclusive}: original {expected.Name} propagates without cleanup failure");
    Check(host.GetChildCount()==1&&GodotObject.IsInstanceValid(keeper)&&keeper.GetParent()==host,$"{fault}/{exclusive}: failed owned root removed, successful sibling untouched");
    Check(GodotObject.IsInstanceValid(keeperTexture)&&keeperTexture.GetWidth()>0&&GodotObject.IsInstanceValid(keeperFont)&&keeperFont.GetStringSize("泉州").X>0,$"{fault}/{exclusive}: sibling texture and shared font remain usable");
    await Frames();
   }
   System.IO.File.WriteAllBytes(path,original);
   var reopened=SourcePrefabView.Create(host,"LegacyNpcMainWindow",exclusiveTextureLifetime:true);reopened.ShowRoot();await Frames();
   Check(reopened.SourceNodeCount==keeper.SourceNodeCount,"valid original view still constructs after repeated failures");
   reopened.QueueFree();keeper.QueueFree();await Frames();Check(host.GetChildCount()==0,"successful views retain normal teardown without orphan roots");
   GD.Print($"PASS TOTAL {checks} SOURCE_PREFAB_FACTORY_FAILURE");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
  finally{if(path.Length>0&&original.Length>0)System.IO.File.WriteAllBytes(path,original);}
 }
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 void Check(bool ok,string m){if(!ok)throw new Exception("FAIL "+m);checks++;GD.Print("PASS "+checks+" "+m);}
}
