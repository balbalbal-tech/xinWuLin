using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class NativeNames:Node
{
 int checks;void Check(bool b,string t){if(!b)throw new Exception(t);GD.Print($"PASS {++checks}: {t}");}
 static string Hex(char c)=>new(c,64);
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"source identity/synthetic pose",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 static Button Button(Node n,string name)=>Nodes(n).OfType<Button>().Single(x=>x.Name==name&&x.IsVisibleInTree());
 static RichTextLabel Body(Node n)=>Nodes(n).OfType<RichTextLabel>().Single(x=>x.Name=="NewGuide1206DialogueText"&&x.IsVisibleInTree());
 public override async void _Ready()
 {
  try
  {
   Proof.Verify();var binding=Prepare();var canvas=new CanvasLayer();AddChild(canvas);
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,600)})
   {
    GetTree().Root.Size=size;GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.ContentScaleSize=size;await Frames();Check(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),$"actual viewport {size}");
    foreach(uint quest in new uint[]{1206,1209})await Run(canvas,binding,quest,size.X==960,false);
   }
   await Run(canvas,binding,1206,true,true);canvas.QueueFree();await Frames();GD.Print($"ALL {checks} PASS; four real seven-page UI flows plus separate fallback/owner fixture; synthetic receipts, no Main/Host acceptance");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static NewGuide1206BindingInput Prepare()
 {
  string dir="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world";byte[] R(string n)=>File.ReadAllBytes(Path.Combine(dir,n));
  return NewGuide1206BindingInput.Compile(R("ordinary-guide1206-1209-source-deployment.v2.json"),R("npc-readonly-source.v1.json.gz"),R("talk-family-source-dialogue.v1.json"),R("talk-kill-source-dialogue.v1.json"));
 }
 async Task Run(CanvasLayer canvas,NewGuide1206BindingInput binding,uint quest,bool keyboard,bool fallbackOwner)
 {
  var d=binding.RequireGuide(quest);var npc=Actor(d.Publisher);string initial=fallbackOwner?"":keyboard?"侠[color=red]客[/color]":"普通侠客";
  NewGuide1206ClientContext context=new(new object(),1,"owner",1,new(1,10001,1,1,npc.Entity.X,npc.Entity.Z),true){PlayerDisplayName=initial};List<NewGuide1206Request> sent=[];
  var view=new NewGuide1206ClientView();canvas.AddChild(view);view.Configure(r=>{sent.Add(r);return Task.CompletedTask;},()=>context,id=>id==npc.Entity.EntityId?npc:null,_=>{});view.Bind(binding,true,binding.Identity);view.Activate(quest,npc);await Frames();
  Check(sent.Count==1&&sent[0].Operation==NewGuide1206Operation.Inspect,$"{quest} explicit initial Inspect");var inspect=sent.Last();
  NewGuide1206Snapshot Snap(string phase="NotAccepted")=>new(quest,phase,0,70,60,2,quest==1206?2:3,"");
  view.Receive(new(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,inspect.RequestId,"Capability","ok",inspect.Scope with{RootRevision=2,RootSha256=Hex('a')},Snap(),new(quest,"Accept",Hex('b'),10000)));await Frames();await Activate(Button(view,"NewSourceTaskAction"),keyboard);
  var begin=sent.Last();Check(sent.Count==2&&begin.Operation==NewGuide1206Operation.Execute&&begin.Action=="Accept","native explicit Accept starts source pages");
  NewGuide1206Page Page(int i){var p=d.BeforePages[i];return new(quest,new('d',32),p.ConditionIndex,p.GroupId,p.DialogueId,i,d.BeforePages.Length,p.Text,p.TextSha256,Hex("cdef012"[i]),10000);}
  NewGuide1206Reply Reply(NewGuide1206Request r,int i)=>new(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,r.RequestId,"Page","ok",r.Scope,Snap(),Page:Page(i));
  view.Receive(Reply(begin,0));await Frames();
  for(int i=0;i<(fallbackOwner?2:7);i++)
  {
   var p=Page(i);var body=Body(view);string expectedPlayer=string.IsNullOrWhiteSpace(context.PlayerDisplayName)?"PlayerName":context.PlayerDisplayName!;
   Check(body.GetMeta("unity_source_text").AsString().Contains(p.Text,StringComparison.Ordinal),$"{quest}/{i} raw source page text kept separately");
   if(p.Text.Contains("PlayerName"))Check(body.GetParsedText().Contains(expectedPlayer,StringComparison.Ordinal),$"{quest}/{i} actual player display including literal brackets/fallback");
   if(p.Text.Contains("NpcName"))Check(body.GetParsedText().Contains(d.Publisher.Name,StringComparison.Ordinal)&&!body.GetParsedText().Contains("NpcName"),$"{quest}/{i} actual source publisher name");
   var button=Button(view,"NewGuide1206DialogueAcknowledge");Check(!button.Disabled,$"{quest}/{i} actual page allows explicit ACK after mounting");
   if(fallbackOwner&&i==1)context=context with{PlayerDisplayName="新名字[b]字面[/b]"};
   int count=sent.Count;await Activate(button,keyboard);var ack=sent.Last();
   Check(sent.Count==count+1&&ack.Operation==NewGuide1206Operation.Acknowledge&&ack.PageIndex==i&&ack.CompletionNonce==p.CompletionNonce&&ack.DialogueId==p.DialogueId&&ack.Scope==begin.Scope,$"{quest}/{i} explicit ACK retains source nonce/scope");
   var waiting=Body(view);Check(Button(view,"NewGuide1206DialogueAcknowledge").Disabled&&waiting.GetMeta("unity_source_text").AsString().Contains(p.Text),$"{quest}/{i} waiting locks button and preserves raw page");
   string waitingPlayer=string.IsNullOrWhiteSpace(context.PlayerDisplayName)?"PlayerName":context.PlayerDisplayName!;
   if(p.Text.Contains("PlayerName"))Check(waiting.GetParsedText().Contains(waitingPlayer,StringComparison.Ordinal),$"{quest}/{i} current and waiting display name agree");
   int pending=sent.Count;Button(view,"NewGuide1206DialogueAcknowledge").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==pending,$"{quest}/{i} live waiting signal cannot duplicate ACK");
   if(fallbackOwner&&i==1)
   {
    context=context with{CharacterId="replacement",PlayerDisplayName="other-owner"};await Frames();view.Receive(Reply(ack,2));await Frames();
    Check(!Nodes(view).OfType<RichTextLabel>().Any(x=>x.Name=="NewGuide1206DialogueText"&&x.IsVisibleInTree()),"old owner/late reply cannot show previous names");
    Check(sent.Count==pending,"owner retirement/late reply sends no automatic request");break;
   }
   if(i<6)
   {
    var old=Button(view,"NewGuide1206DialogueAcknowledge");view.Receive(Reply(ack,i+1));
    // Explicit same-frame still-live old callback model, not an OS click on freed memory.
    Check(GodotObject.IsInstanceValid(old),"old page control still live for same-frame callback fixture");old.EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==pending,"retired page callback cannot acknowledge next page");await Frames();
   }
   else
   {
    view.Receive(new(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,ack.RequestId,"Committed","ok",ack.Scope with{RootRevision=3,RootSha256=Hex('f')},Snap("Active"),PersistenceAcknowledged:true));await Frames();
    Check(!Nodes(view).OfType<RichTextLabel>().Any(x=>x.Name=="NewGuide1206DialogueText"&&x.IsVisibleInTree()),"synthetic final accepted receipt retires seven-page dialogue");
    Check(sent.Count==9&&sent.Count(x=>x.Operation==NewGuide1206Operation.Acknowledge)==7,"exact Inspect/Accept/seven explicit ACKs, no added name request");
   }
  }
  view.Invalidate(false);view.QueueFree();await Frames();
 }
 async Task Activate(Button button,bool keyboard)
 {
  if(keyboard){button.GrabFocus();await Frames();Check(GetViewport().GuiGetFocusOwner()==button,"actual focused action/ACK button");GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=true});await Frames();GetViewport().PushInput(new InputEventKey{Keycode=Key.Enter,PhysicalKeycode=Key.Enter,Pressed=false});await Frames();}
  else{var pos=button.GetGlobalRect().GetCenter();bool clipped=false;for(Node? n=button.GetParent();n is not null;n=n.GetParent())if(n is Control c&&c.ClipContents&&!c.GetGlobalRect().HasPoint(pos))clipped=true;Check(button.IsVisibleInTree()&&!clipped&&GetViewport().GetVisibleRect().HasPoint(pos),"actual action/ACK point visible inside viewport/clip ancestors");GetViewport().PushInput(new InputEventMouseMotion{Position=pos,GlobalPosition=pos});GetViewport().PushInput(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=true});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=false});await Frames();}
 }
}
