using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json.Nodes;
public partial class NpcResourceHarness:Node
{
 int checks,reads;NewConfiguredNpcReadView view=null!;
 static string H(char c)=>new(c,64);
 NewConfiguredNpcReadResult Result()=>new(1,H('a'),1,1,1,1,100013154,13154,1001,1,H('b'),30,"原NPC",H('c'),"Menu","","源资料",["原资料未执行"],[new("service:test","仅浏览","service")],0,1);
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);await Frames();
   view.Show(Result(),(_,_)=>reads++);await Frames();Check(view.IsOpen&&view.GetChildren().OfType<SourcePrefabView>().Count()==1,"actual original NPC form mounts");view.Close();await Frames();
   string path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyNpcMainWindow.json");string original=System.IO.File.ReadAllText(path);
   foreach(string kind in new[]{"components-not-array","node-not-object","short-sprite-border","malformed-json","missing-close-control"})
   {
    Exception? error=null;
    try
    {
     var json=JsonNode.Parse(original)!;
     if(kind=="components-not-array")json["nodes"]![0]!["components"]=new JsonObject();
     else if(kind=="node-not-object")json["nodes"]![0]=1;
     else if(kind=="short-sprite-border")foreach(var n in json["nodes"]!.AsArray())foreach(var component in n!["components"]!.AsArray())if(component!["sprite"] is JsonObject sprite){sprite["border"]=new JsonArray(1);break;}
     System.IO.File.WriteAllText(path,kind=="malformed-json"?"{":kind=="missing-close-control"?original.Replace("$closeBtn","$missingClose"):json.ToJsonString());
     try{view.Show(Result(),(_,_)=>reads++);}catch(Exception e){error=e;}
    }
    finally{System.IO.File.WriteAllText(path,original);}
    Check(error is NewConfiguredNpcReadAssetException,kind+" remains local typed failure instead of Main packet rejection: "+error?.GetType().Name);
    Check(!view.IsOpen&&view.GetChildren().OfType<SourcePrefabView>().Count()==0,kind+" removes any partial original panel and model");
    Check(view.MouseFilter==Control.MouseFilterEnum.Ignore,kind+" root never blocks reconnect");
    view.Show(Result(),(_,_)=>reads++);await Frames();Check(view.IsOpen,kind+" explicit retry mounts restored resource");view.Close();
   }
   var png=ProjectSettings.GlobalizePath("res://assets/ui/source/UI_BG_2_75b384c0e0.png");System.IO.File.Move(png,png+".held");
   try
   {
    Exception? invalid=null;try{view.Show(Result() with{ExecutionEnabled=true},(_,_)=>reads++);}catch(Exception e){invalid=e;}
    Check(invalid is InvalidDataException&&invalid is not NewConfiguredNpcReadAssetException,"missing resource plus invalid execution contract still fails admission");
    invalid=null;try{view.Show(Result() with{Choices=[new("same","a","service"),new("same","b","service")]},(_,_)=>reads++);}catch(Exception e){invalid=e;}
    Check(invalid is InvalidDataException&&invalid is not NewConfiguredNpcReadAssetException,"missing resource plus duplicate choice remains protocol failure");
    invalid=null;try{view.Show(Result(),(_,_)=>reads++);}catch(Exception e){invalid=e;}
    Check(invalid is NewConfiguredNpcReadAssetException&&!view.IsOpen,"valid result with missing texture closes admitted model locally");
   }
   finally{System.IO.File.Move(png+".held",png);}
   view.Show(Result(),(_,_)=>reads++);await Frames();view.Close();Check(!view.IsOpen,"ordinary close remains available");Check(reads==0,"failed render never sends read or gameplay request");await Frames();
   GD.Print($"PASS TOTAL {checks} ORIGINAL_NPC_RESOURCE");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Frames(){for(int i=0;i<2;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Check(bool ok,string message){if(!ok)throw new Exception("FAIL "+message);checks++;GD.Print("PASS "+checks+" "+message);}
}
