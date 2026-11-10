using Godot;
using System.Text.Json;
using System.IO.Compression;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class NativeNames:Node
{
 int checks;void Check(bool ok,string label){if(!ok)throw new Exception(label);GD.Print($"PASS {++checks}: {label}");}
 static string Hex(char c)=>new(c,64);
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"source identity/synthetic pose",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 public override async void _Ready()
 {
  try
  {
   Proof.Verify();
   var (binding,names)=PrepareInputs();
   var canvas=new CanvasLayer();AddChild(canvas);
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,600)})
   {
    GetTree().Root.Size=size;GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.ContentScaleSize=size;await Frames();
    Check(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),$"actual viewport {size}");
    foreach(uint quest in new uint[]{1205,1208})
    {
     var def=binding.Definitions.Single(d=>d.QuestId==quest);var npc=Actor(def.Verifier);List<NewKillTaskRequest> sent=[];NewSourceTaskTrackerSnapshot? tracker=null;
     NewKillTaskClientContext context=new(new object(),1,"fixture-owner",1,new(npc.Entity.ClientMapId,NewConfiguredWorldContract.RuntimeMapId(npc.Entity.ClientMapId),1,1,npc.Entity.X,npc.Entity.Z),true);
     var view=new NewDefaultKillClientView();canvas.AddChild(view);
     view.Configure(r=>{sent.Add(r);return Task.CompletedTask;},()=>context,id=>id==npc.Entity.EntityId?npc:null,_=>{});
     view.ConfigureTracker((snapshot,_)=>tracker=snapshot,_=>{},_=>{});view.Bind(binding,names);view.Activate(quest,npc);await Frames();
     Check(sent.Count==1&&sent[0].Operation==NewKillTaskOperation.Inspect,$"{quest} actual view sends only explicit Inspect");
     Check(Condition(view).Contains("天阴死卫（原型 1087）"),$"{quest} real rendered pending source label");
     Check(tracker is null,$"{quest} source name does not create tracker before admitted reply");
     void Reply()
     {
      var r=sent.Last();view.Receive(new(1,NewConfiguredKillTask.Mode,binding.Identity,quest,r.RequestId,"Snapshot","ok",r.Scope with{RootRevision=2,RootSha256=Hex('a')},new(quest,"Active","Kill",0,def.TargetPrototypeId,def.RequiredCount,1,70,60,2,quest==1205?2:3,"")));
     }
     Reply();await Frames();
     Check(Condition(view).Contains("天阴死卫（原型 1087）")&&Condition(view).Contains("实际击杀进度 1/3"),$"{quest} source label plus admitted progress");
     Check(tracker is not null&&tracker.ConfirmedObjective.Contains("天阴死卫（原型 1087）"),$"{quest} actual admitted tracker export label");
     int before=sent.Count;await Frames();Check(sent.Count==before,$"{quest} rendering sends no extra requests");
     var action=Nodes(view).OfType<Button>().Single(b=>b.Name=="NewSourceTaskAction");Check(!action.Disabled,$"{quest} actual existing re-inspect control enabled");
     if(size.X==1280)await Click(action);else {action.GrabFocus();await Frames();Check(GetViewport().GuiGetFocusOwner()==action,$"{quest} actual keyboard focus");await Enter();}
     Check(sent.Count==before+1&&sent.Last().Operation==NewKillTaskOperation.Inspect,$"{quest} actual input only re-inspects");Reply();await Frames();
     view.Invalidate(false);await Frames();Check(!view.IsOpen,$"{quest} existing close gate remains");
     view.Bind(binding);view.Activate(quest,npc);await Frames();Check(!Condition(view).Contains("天阴死卫")&&Condition(view).Contains("原型 1087"),$"{quest} new binding without names clears old label");
     view.Invalidate(false);view.QueueFree();await Frames();
    }
   }
   canvas.QueueFree();await Frames();GD.Print($"ALL {checks} PASS; actual View/coordinator/reducer/UI, synthetic owned context/replies; no Main/Host/TCP acceptance");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static (NewKillTaskClientBinding Binding,NewKillTaskTargetNames Names) PrepareInputs()
 {
  string dir="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world";byte[] R(string n)=>File.ReadAllBytes(Path.Combine(dir,n));
  var binding=NewGuide1206BindingInput.Compile(R("ordinary-guide1206-1209-source-deployment.v2.json"),R("npc-readonly-source.v1.json.gz"),R("talk-family-source-dialogue.v1.json"),R("talk-kill-source-dialogue.v1.json"));
  var owned=new NewKillTaskClientOwnedInput(binding.FourTaskPresentation);
  using var packed=JsonDocument.Parse(R("population.packed.v1.json"));var compressed=Convert.FromBase64String(packed.RootElement.GetProperty("data").GetString()!);
  using var input=new MemoryStream(compressed);using var zip=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();byte[] buffer=new byte[8192];int count;
  while((count=zip.Read(buffer))!=0){if(output.Length+count>64*1024*1024)throw new Exception("population_decode_limit");output.Write(buffer,0,count);}
  var population=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(output.ToArray(),new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
  var names=NewKillTaskTargetNames.From(population.Entities);
  // Return only copied client definitions and the immutable-by-interface name index.
  // No Composite, population array, decoded buffers, document or stream escapes.
  return (owned.Kill,names);
 }
 static string Condition(Node view)=>Nodes(view).OfType<RichTextLabel>().Single(x=>x.Name=="NewSourceTaskCondition").GetParsedText();
 async Task Click(Button button){var p=button.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false});await Frames();}
 async Task Enter(){GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true});await Frames();GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false});await Frames();}
}
