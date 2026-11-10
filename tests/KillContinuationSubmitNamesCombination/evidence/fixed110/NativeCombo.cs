using Godot;
using System.Text.Json;
using System.IO.Compression;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class NativeCombo:Node
{
 int checks;void Check(bool ok,string text){if(!ok)throw new Exception(text);GD.Print($"PASS {++checks}: {text}");}
 static string Hex(char c)=>new(c,64);
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static string Condition(Node n)=>Nodes(n).OfType<RichTextLabel>().Single(x=>x.Name=="NewSourceTaskCondition").GetParsedText();
 static string Reward(Node n)=>Nodes(n).OfType<RichTextLabel>().Single(x=>x.Name=="NewSourceTaskReward").GetParsedText();
 static Button Action(Node n)=>Nodes(n).OfType<Button>().Single(x=>x.Name=="NewSourceTaskAction");
 static NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"real source identity/synthetic pose",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 static NewConfiguredWorldPosition Position(NewConfiguredEntityState npc)=>new(npc.Entity.ClientMapId,NewConfiguredWorldContract.RuntimeMapId(npc.Entity.ClientMapId),1,1,npc.Entity.X,npc.Entity.Z);
 public override async void _Ready()
 {
  try
  {
   Proof.Verify();var prepared=PrepareInputs();var canvas=new CanvasLayer();AddChild(canvas);
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,600)})
   {
    GetTree().Root.Size=size;GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.ContentScaleSize=size;await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),$"actual viewport {size}");
    foreach(uint quest in new uint[]{1205,1208})await RunCase(canvas,prepared.Guide,prepared.Kill,prepared.Names,quest,size.X==960);
   }
   canvas.QueueFree();await Frames();GD.Print($"ALL {checks} PASS; exact three-feature client combination; synthetic contexts/replies/menu callback, no Main/Host/TCP acceptance");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task RunCase(CanvasLayer canvas,NewGuide1206BindingInput guideBinding,NewKillTaskClientBinding killBinding,NewKillTaskTargetNames names,uint quest,bool keyboard)
 {
  uint next=quest==1205?1206u:1209u;var def=killBinding.Definitions.Single(d=>d.QuestId==quest);var npc=Actor(def.Verifier);var successor=guideBinding.RequireGuide(next);
  Check(successor.Publisher==def.Verifier,$"{quest} actual source successor publisher equals verifier");
  NewKillTaskClientContext killContext=new(new object(),1,"kill-owner",1,Position(npc),true);List<NewKillTaskRequest> killSent=[];
  NewGuide1206ClientContext? guideContext=null;NewConfiguredEntityState? guideActor=null;List<NewGuide1206Request> guideSent=[];
  var guide=new NewGuide1206ClientView();canvas.AddChild(guide);guide.Configure(r=>{guideSent.Add(r);return Task.CompletedTask;},()=>guideContext,id=>guideActor?.Entity.EntityId==id?guideActor:null,_=>{});guide.Bind(guideBinding,true,guideBinding.Identity);
  var kill=new NewDefaultKillClientView();canvas.AddChild(kill);kill.Configure(r=>{killSent.Add(r);return Task.CompletedTask;},()=>killContext,id=>id==npc.Entity.EntityId?npc:null,_=>{});
  int menus=0;uint menuQuest=0;NewConfiguredEntityState? menuNpc=null;
  // Main gate/OpenNpc are explicit spies here. Its unchanged methods retain separate116 evidence.
  kill.ConfigureContinuation((q,n)=>q==quest&&n==npc,(q,n)=>{menus++;menuQuest=q;menuNpc=n;kill.Invalidate(false);});
  NewSourceTaskTrackerSnapshot? tracker=null;kill.ConfigureTracker((s,_)=>tracker=s,_=>{},_=>{});kill.Bind(killBinding,names);kill.Activate(quest,npc);await Frames();
  Check(killSent.Count==1&&killSent[0].Operation==NewKillTaskOperation.Inspect&&guideSent.Count==0,$"{quest} explicit Kill Inspect only");
  Check(Condition(kill).Contains("天阴死卫（原型 1087）"),$"{quest} merged View displays real source label before reply");
  var read=killSent.Last();kill.Receive(new(1,NewConfiguredKillTask.Mode,killBinding.Identity,quest,read.RequestId,"Capability","ok",read.Scope with{RootRevision=2,RootSha256=Hex('a')},new(quest,"Ready","Kill",0,def.TargetPrototypeId,def.RequiredCount,def.RequiredCount,70,60,2,quest==1205?2:3,""),new(quest,"Submit",Hex('b'),10000)));await Frames();
  Check(tracker?.ConfirmedObjective.Contains("天阴死卫（原型 1087）")==true,$"{quest} admitted tracker still has name");
  Check(!Action(kill).Disabled&&!Condition(kill).Contains("正在等待提交结果"),$"{quest} ready action before explicit Submit");
  await Activate(Action(kill),keyboard);var submit=killSent.Last();Check(killSent.Count==2&&submit.Operation==NewKillTaskOperation.Execute&&submit.Action=="Submit",$"{quest} real input sends one Submit");
  Check(Condition(kill).Contains("正在等待提交结果")&&Condition(kill).Contains("下方经验为上次确认值")&&Condition(kill).Contains("天阴死卫（原型 1087）"),$"{quest} merged pending status and source name coexist");
  Check(Reward(kill).Contains("累计已得：70")&&Action(kill).Disabled,$"{quest} pending retains confirmed reward and disables action");
  int sentBefore=killSent.Count;await Frames();Check(killSent.Count==sentBefore&&guideSent.Count==0&&menus==0,$"{quest} pending render performs no continuation or automatic request");
  kill.Receive(new(1,NewConfiguredKillTask.Mode,killBinding.Identity,quest,submit.RequestId,"Committed","ok",submit.Scope with{RootRevision=3,RootSha256=Hex('c')},new(quest,"Completed","Kill",0,def.TargetPrototypeId,def.RequiredCount,def.RequiredCount,70+def.SourceExperience,60+def.SourceExperience,2,quest==1205?2:3,Hex('f')),PersistenceAcknowledged:true));await Frames();
  Check(!Condition(kill).Contains("正在等待提交结果")&&Reward(kill).Contains($"累计已得：{70+def.SourceExperience}"),$"{quest} only committed receipt updates reward");
  Check(Condition(kill).Contains("后续任务菜单"),$"{quest} merged continuation condition survives name and pending changes");
  var panel=Nodes(kill).OfType<SourcePrefabView>().Single(x=>x.IsVisibleInTree());
  var continuationLabel=panel.At<Label>("$FinishBtn/Label");
  Check(ReferenceEquals(panel.Component<Button>("$FinishBtn"),Action(kill)),$"{quest} exact source finish slot owns current action Button");
  Check(continuationLabel is not null&&continuationLabel.IsVisibleInTree()&&continuationLabel.Text=="查看后续任务",$"{quest} exact source finish Label is visible with continuation caption");
  Check(menus==0&&guideSent.Count==0,$"{quest} completed display does not auto open or Inspect Guide");
  await Activate(Action(kill),keyboard);Check(menus==1&&menuQuest==quest&&menuNpc==npc&&!kill.IsOpen,$"{quest} actual continuation click only invokes same NPC menu spy and retires form");
  Check(killSent.Count==sentBefore&&guideSent.Count==0,$"{quest} menu click emits no Kill or Guide operation");
  kill.Bind(killBinding);kill.Activate(quest,npc);await Frames();Check(Condition(kill).Contains("原型 1087")&&!Condition(kill).Contains("天阴死卫"),$"{quest} fresh binding without names falls back after continuation");kill.Invalidate(false);kill.QueueFree();await Frames();

  // Separate explicitly admitted Ready fixture, NOT progress/acceptance caused by the menu click.
  guideActor=Actor(successor.Verifier);guideContext=new(new object(),1,"guide-owner",1,Position(guideActor),true);guide.Bind(guideBinding,true,guideBinding.Identity);guide.Activate(next,guideActor);await Frames();
  Check(guideSent.Count==1&&guideSent[0].Operation==NewGuide1206Operation.Inspect,$"Guide{next} separate explicit verifier Inspect");
  var gr=guideSent.Last();guide.Receive(new(1,NewConfiguredGuide1206.Mode,guideBinding.Identity,next,gr.RequestId,"Capability","ok",gr.Scope with{RootRevision=2,RootSha256=Hex('a')},new(next,"Ready",1,270,260,2,next==1206?2:3,""),new(next,"Submit",Hex('b'),10000)));await Frames();
  Check(!Action(guide).Disabled,$"Guide{next} separate admitted Submit available");await Activate(Action(guide),keyboard);var gs=guideSent.Last();Check(guideSent.Count==2&&gs.Operation==NewGuide1206Operation.Execute&&gs.Action=="Submit",$"Guide{next} real input sends only Submit");
  Check(Condition(guide).Contains("正在等待提交结果")&&Condition(guide).Contains("下方经验为上次确认值")&&Reward(guide).Contains("累计已得：270")&&Action(guide).Disabled,$"Guide{next} final Guide pending text keeps confirmed values");
  int guideBefore=guideSent.Count;await Frames();Check(guideSent.Count==guideBefore,$"Guide{next} no automatic retry while pending");
  guide.Receive(new(1,NewConfiguredGuide1206.Mode,guideBinding.Identity,next,gs.RequestId,"Committed","ok",gs.Scope with{RootRevision=3,RootSha256=Hex('c')},new(next,"Completed",1,270+successor.Experience,260+successor.Experience,2,next==1206?2:3,Hex('f')),PersistenceAcknowledged:true));await Frames();
  Check(!Condition(guide).Contains("正在等待提交结果")&&Reward(guide).Contains($"累计已得：{270+successor.Experience}"),$"Guide{next} committed receipt alone changes reward");
  Check(!guideSent.Any(x=>x.Action=="Accept"||x.Operation==NewGuide1206Operation.Acknowledge),$"Guide{next} no implicit acceptance or dialogue acknowledgement");guide.Invalidate(false);guide.QueueFree();await Frames();
 }
 static (NewGuide1206BindingInput Guide,NewKillTaskClientBinding Kill,NewKillTaskTargetNames Names) PrepareInputs()
 {
  string dir="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world";byte[] R(string n)=>File.ReadAllBytes(Path.Combine(dir,n));
  var guide=NewGuide1206BindingInput.Compile(R("ordinary-guide1206-1209-source-deployment.v2.json"),R("npc-readonly-source.v1.json.gz"),R("talk-family-source-dialogue.v1.json"),R("talk-kill-source-dialogue.v1.json"));var kill=new NewKillTaskClientOwnedInput(guide.FourTaskPresentation).Kill;
  using var packed=JsonDocument.Parse(R("population.packed.v1.json"));var compressed=Convert.FromBase64String(packed.RootElement.GetProperty("data").GetString()!);using var input=new MemoryStream(compressed);using var zip=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();byte[] buffer=new byte[8192];int n;
  while((n=zip.Read(buffer))!=0){if(output.Length+n>64*1024*1024)throw new Exception("population_decode_limit");output.Write(buffer,0,n);}var population=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(output.ToArray(),new JsonSerializerOptions(JsonSerializerDefaults.Web))!;var names=NewKillTaskTargetNames.From(population.Entities);
  // Actual Guide production API requires its validated binding (and owned NPC source).
  // Extra population decode buffers/documents/streams do not escape this synchronous method.
  return (guide,kill,names);
 }
 async Task Activate(Button button,bool keyboard)
 {
  if(keyboard){button.GrabFocus();await Frames();Check(GetViewport().GuiGetFocusOwner()==button,"actual focused action button");GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true});await Frames();GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false});await Frames();}
  else{var pos=button.GetGlobalRect().GetCenter();Check(button.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(pos),"visible actual action point");GetViewport().PushInput(new InputEventMouseMotion{Position=pos,GlobalPosition=pos});GetViewport().PushInput(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=true});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=false});await Frames();}
 }
}
