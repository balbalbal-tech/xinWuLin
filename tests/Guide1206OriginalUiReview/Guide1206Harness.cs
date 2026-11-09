using Godot;
using System.Reflection;
using Expression=System.Linq.Expressions.Expression;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Guide1206Harness:Node
{
 const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 Control view=null!;object context=null!;Type contextType=null!;NewGuide1206BindingInput binding=null!;NewGuide1206DisplayDefinition definition=null!;
 readonly List<NewGuide1206Request> sent=[];readonly Dictionary<uint,NewConfiguredEntityState> actors=[];
 uint questId=1206;object transport=new();long generation=1;NewConfiguredWorldPosition position=null!;bool failRead=false;int checks;int leakedPresses;string notice="",asset="";byte[] backup=[];
 object? Call(string name,params object?[] args){try{return view.GetType().GetMethod(name,Flags)!.Invoke(view,args);}catch(TargetInvocationException e){throw e.InnerException!;}}
 void Check(bool yes,string message){if(!yes)throw new Exception("FAIL "+message);GD.Print("PASS "+(++checks)+" "+message);}
 string Hex(char c)=>new(c,64);
 NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"original identity/fixture geometry",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 void Context(NewConfiguredEntityState npc){position=new(1,10001,1,1,npc.Entity.X,npc.Entity.Z);context=Activator.CreateInstance(contextType,transport,(int)generation,"native-owner",generation,position,true)!;}
 void Fresh(NewConfiguredEntityState npc){generation++;transport=new();Context(npc);Call("Bind",binding,true,binding.Identity);sent.Clear();}
 NewGuide1206Snapshot Snap(string phase,long xp=270)=>new(questId,phase,phase is "Ready" or "Completed"?1:0,xp,xp,2,2,phase=="Completed"?Hex('f'):"");
 NewGuide1206Reply Capability(NewGuide1206Request r,string phase,string action,long revision=10,char hash='a')=>new(1,NewConfiguredGuide1206.Mode,binding.Identity,questId,r.RequestId,"Capability","ok",r.Scope with{RootRevision=revision,RootSha256=Hex(hash)},Snap(phase),new(questId,action,Hex('b'),10000));
 NewGuide1206Reply Commit(NewGuide1206Request r,string phase,long xp=270)=>new(1,NewConfiguredGuide1206.Mode,binding.Identity,questId,r.RequestId,"Committed","ok",r.Scope with{RootRevision=r.Scope.RootRevision+1,RootSha256=Hex('c')},Snap(phase,xp),PersistenceAcknowledged:true);
 NewGuide1206Reply Page(NewGuide1206Request r,int index){var p=definition.BeforePages[index];return new(1,NewConfiguredGuide1206.Mode,binding.Identity,questId,r.RequestId,"Page","ok",r.Scope,Snap("NotAccepted"),Page:new(questId,new string('d',32),p.ConditionIndex,p.GroupId,p.DialogueId,index,7,p.Text,p.TextSha256,Hex((char)('0'+index)),10000));}
 public override async void _Ready()
 {
  try
  {
   questId=uint.Parse(System.Environment.GetEnvironmentVariable("JX2_GUIDE_QA_QUEST")??"1206");
   var config=System.IO.Path.GetFullPath(System.Environment.GetEnvironmentVariable("JX2_GUIDE1206_QA_CONFIG")??"../../config/new-configured-world");binding=NewGuide1206BindingInput.Compile(System.IO.File.ReadAllBytes(config+"/ordinary-guide1206-1209-source-deployment.v2.json"),System.IO.File.ReadAllBytes(config+"/npc-readonly-source.v1.json.gz"),System.IO.File.ReadAllBytes(config+"/talk-family-source-dialogue.v1.json"),System.IO.File.ReadAllBytes(config+"/talk-kill-source-dialogue.v1.json"));definition=binding.RequireGuide(questId);
   var pub=Actor(definition.Publisher);var verifier=Actor(definition.Verifier);actors[pub.Entity.EntityId]=pub;actors[verifier.Entity.EntityId]=verifier;
   var assembly=typeof(NewSourceTaskFormView).Assembly;contextType=assembly.GetType("Jianxia2.Client.Business.NewGuide1206ClientContext")!;view=(Control)Activator.CreateInstance(assembly.GetType("Jianxia2.Client.Business.NewGuide1206ClientView")!)!;
   var canvas=new CanvasLayer();AddChild(canvas);canvas.AddChild(view);GetTree().Root.Size=new(1280,720);Context(pub);
   var method=view.GetType().GetMethod("Configure",Flags)!;var delegateType=method.GetParameters()[1].ParameterType;Func<object?> getter=()=>context;
   var getContext=Expression.Lambda(delegateType,Expression.Convert(Expression.Invoke(Expression.Constant(getter)),delegateType.GetMethod("Invoke")!.ReturnType)).Compile();
   Func<NewGuide1206Request,Task> send=r=>{sent.Add(r);if(failRead&&r.Operation==NewGuide1206Operation.Inspect){failRead=false;return Task.FromException(new IOException("fixture read transport failure"));}return Task.CompletedTask;};Func<uint,NewConfiguredEntityState?> actor=id=>actors.GetValueOrDefault(id);Action<string> status=s=>notice=s;method.Invoke(view,[send,getContext,actor,status]);Fresh(pub);
   Call("Bind",binding,false,null);Call("Activate",questId,pub);Check(sent.Count==0,"default-disabled UI emits no request");Call("Bind",binding,true,Hex('0'));Call("Activate",questId,pub);Check(sent.Count==0,"wrong paired identity remains disabled");Fresh(pub);
   Call("Activate",questId,pub);await Frames();Check(sent.Count==1&&sent[0].Operation==NewGuide1206Operation.Inspect,"opening original task only inspects, never accepts");
   Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/TaskForm.prefab"&&Text().Contains(definition.Title),"original TaskForm uses actual canonical guide title");Check(Text().Contains("原任务正文未提供"),"missing QUEST_DESC explicit, not synthesized");
   await Click(Button("NewSourceTaskAction"));var request=sent.Last();Check(request.Operation==NewGuide1206Operation.Execute&&request.Action=="Accept"&&Button("NewSourceTaskAction").Disabled,"original Accept click starts delivery only and locks");var count=sent.Count;Button("NewSourceTaskAction").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==count,"pending Accept callback cannot duplicate");
   Button? oldConfirm=null; SourcePrefabView? retainedFrame=null;
   for(int i=0;i<7;i++)
   {
    var reply=Page(request,i);count=sent.Count;Call("Receive",reply);
    var newConfirm=Button("NewGuide1206DialogueAcknowledge");
    if(oldConfirm is not null){oldConfirm.EmitSignal(Godot.Button.SignalName.Pressed);Check(!ReferenceEquals(newConfirm,oldConfirm)&&sent.Count==count,"retired prior page cannot ACK the new nonce "+i);}
    newConfirm.EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==count&&newConfirm.Disabled,"new page needs a visible frame before confirmation "+i);
    Check(Button("NewGuide1206DialogueClose").HasFocus(),"new page starts on close "+i);
    var frame=Nodes(view).OfType<SourcePrefabView>().Single();if(retainedFrame is not null)Check(ReferenceEquals(frame,retainedFrame),"consecutive page retains original frame "+i);retainedFrame=frame;
    await Frames();var p=definition.BeforePages[i];Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/DialogueForm.prefab"&&Text().Contains(SourcePrefabView.PlainSourceText(p.Text,"NpcName","PlayerName"))&&Nodes(view).OfType<RichTextLabel>().Single(r=>r.Name=="NewGuide1206DialogueText").GetMeta("unity_source_text").AsString().EndsWith(p.Text),"original DialogueForm exact source page "+i);
    count=sent.Count;await Frames();Check(sent.Count==count,"render never automatically ACK page "+i);var label=Nodes(view).OfType<Label>().Single(l=>l.Name=="NewGuide1206DialogueConfirmLabel");Check(label.GetThemeFont("font").GetStringSize(label.Text,HorizontalAlignment.Left,-1,label.GetThemeFontSize("font_size")).X<=label.Size.X+1,"confirm caption fits original control page "+i);
    await Keypress(Key.Tab);Check(newConfirm.HasFocus()&&sent.Count==count,"Tab reaches explicit confirmation without ACK "+i);
    await Keypress(Key.Tab,true);Check(Button("NewGuide1206DialogueClose").HasFocus()&&sent.Count==count,"Shift-Tab returns to close without ACK "+i);
    await Keypress(Key.Tab);
    GetTree().Root.Size=i%2==0?new(1100,700):new(1280,720);await Frames();Check(newConfirm.HasFocus()&&sent.Count==count,"resize retains focus without sending "+i);
    await Keypress(Key.Enter);request=sent.Last();Check(request.Operation==NewGuide1206Operation.Acknowledge&&request.Action=="Accept"&&request.PageIndex==i&&request.CompletionNonce==reply.Page!.CompletionNonce&&Button("NewGuide1206DialogueAcknowledge").Disabled,"explicit Enter confirms exact page nonce "+i);
    Check(Button("NewGuide1206DialogueClose").HasFocus(),"waiting retains safe close focus "+i);oldConfirm=newConfirm;Button("NewGuide1206DialogueAcknowledge").EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==count+1,"pending ACK cannot duplicate page "+i);
   }
   Call("Receive",Commit(request,"Active"));await Frames();Check(Text().Contains("Active")&&Text().Contains("270")&&Text().Contains("重新核验"),"seventh ACK settles Active without XP grant");count=sent.Count;await Frames();Check(sent.Count==count,"no client Visit or automatic Submit");
   Context(verifier);Call("Activate",questId,verifier);Call("Receive",Capability(sent.Last(),"Ready","Submit",12,'e'));await Frames();await Click(Button("NewSourceTaskAction"));request=sent.Last();Check(request.Action=="Submit","only verifier granted Submit is dispatched");Call("Receive",Commit(request,"Completed",270+definition.Experience));await Frames();Check(Text().Contains($"同根任务累计已得：{270+definition.Experience}")&&Text().Contains($"同根当前可用：{270+definition.Experience}"),"server reward delta receipt displays root without local reward");
   Fresh(pub);Call("Activate",questId,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();await Click(Button("NewSourceTaskAction"));count=sent.Count;await Click(Button("NewSourceTaskClose"));Call("Activate",questId,pub);await Frames();Check(sent.Count==count&&notice.Contains("未确认"),"close/reopen cannot unlock uncertain Execute");
   Fresh(pub);Call("Activate",questId,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();await Click(Button("NewSourceTaskAction"));Call("Receive",Page(sent.Last(),0));await Frames();await Click(Button("NewGuide1206DialogueAcknowledge"));await Click(Button("NewGuide1206DialogueClose"));count=sent.Count;Call("Bind",binding,true,binding.Identity);Call("Activate",questId,pub);Check(sent.Count==count&&notice.Contains("未确认"),"pending ACK close and same-owner rebind remain locked");
   Fresh(pub);asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);Call("Activate",questId,pub);await Frames();Check(notice.Contains("资源不可用")&&Nodes(view).OfType<SourcePrefabView>().Count()==0,"missing original TaskForm retires local presentation only");System.IO.File.WriteAllBytes(asset,backup);backup=[];Call("Activate",questId,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();Check(!Button("NewSourceTaskAction").Disabled,"restored original art can reopen with newly admitted capability");
   Fresh(pub);Call("Activate",questId,pub);var bad=Capability(sent.Last(),"NotAccepted","Accept");asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);bool rejected=false;try{Call("Receive",bad with{Scope=bad.Scope! with{CharacterId="foreign-owner"}});}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid protocol owner plus missing art still throws");System.IO.File.WriteAllBytes(asset,backup);backup=[];
   Fresh(pub);Call("Activate",questId,pub);Call("Receive",Capability(sent.Last(),"NotAccepted","Accept"));await Frames();await Click(Button("NewSourceTaskAction"));request=sent.Last();asset=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyDialogueForm.json");backup=System.IO.File.ReadAllBytes(asset);System.IO.File.Delete(asset);count=sent.Count;Call("Receive",Page(request,0));await Frames();Check(notice.Contains("资源不可用")&&sent.Skip(count).All(r=>r.Operation==NewGuide1206Operation.Cancel)&&Nodes(view).OfType<SourcePrefabView>().Count()==0,"missing DialogueForm never ACKs or commits quest");System.IO.File.WriteAllBytes(asset,backup);backup=[];
   Fresh(verifier);Call("Activate",questId,verifier);var expiring=Capability(sent.Last(),"Ready","Submit",30);Call("Receive",expiring with{Capability=expiring.Capability! with{RemainingMilliseconds=1000}});await Frames();count=sent.Count;
   await ToSignal(GetTree().CreateTimer(1.2),SceneTreeTimer.SignalName.Timeout);await Frames();Check(sent.Count==count&&Text().Contains("许可已过期")&&Text().Contains("重新核验")&&!Button("NewSourceTaskAction").Disabled,"expired unused Guide Submit retains explicit read only");
   await Click(Button("NewSourceTaskAction"));Check(sent.Count==count+1&&sent.Last().Operation==NewGuide1206Operation.Inspect&&sent.Last().Scope.RootRevision==-1,"Guide retry sends only fresh Inspect");Call("Receive",Capability(sent.Last(),"Ready","Submit",31));await Frames();await Click(Button("NewSourceTaskAction"));request=sent.Last();Check(request.Operation==NewGuide1206Operation.Execute&&request.Action=="Submit"&&request.Scope.RootRevision==31,"recovered Guide Submit uses only new capability root");Call("Receive",Commit(request,"Completed",270+definition.Experience));await Frames();Check(Text().Contains($"同根任务累计已得：{270+definition.Experience}"),"recovered Guide completion displays exact source reward receipt");
   Call("Invalidate",false);view.QueueFree();await Frames();GD.Print($"PASS TOTAL {checks} GUIDE{questId}_ORIGINAL_CONTROLS; synthetic admitted source replies, not TCP/Main");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
  finally{if(asset.Length>0&&backup.Length>0)System.IO.File.WriteAllBytes(asset,backup);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 Button Button(string name)=>Nodes(view).OfType<Button>().Single(b=>b.Name==name);
 string Text()=>string.Join("\n",Nodes(view).Where(n=>n is Control c&&c.IsVisibleInTree()).Select(n=>n is Label l?l.Text:n is RichTextLabel r?r.GetParsedText():""));
 async Task Keypress(Key key,bool shift=false){GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true,ShiftPressed=shift},true);await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false,ShiftPressed=shift},true);await Frames();}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override void _UnhandledInput(InputEvent e){if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left})leakedPresses++;}
 async Task Click(Button b){int before=leakedPresses;string name=b.Name;var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();Check(leakedPresses==before,"original pointer press consumed before ground input: "+name);}
}
