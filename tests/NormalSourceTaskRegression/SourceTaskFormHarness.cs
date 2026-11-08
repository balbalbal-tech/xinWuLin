using Godot;
using Jianxia2.Client.UI;
public partial class SourceTaskFormHarness:Node
{
 sealed class Adapter:INewSourceTaskFormAdapter
 {
  public NewSourceTaskFormSnapshot? Current{get;set;}
  public bool Admitted=true;public int Requests,Dismissals;public NewSourceTaskFormSnapshot? Requested;public NewSourceTaskFormAction? Action;
  public readonly HashSet<NewSourceTaskFormSnapshot> Settled=new(ReferenceEqualityComparer.Instance);
  public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot s)=>Settled.Contains(s);
  public bool IsCurrent(NewSourceTaskFormSnapshot s)=>Admitted&&ReferenceEquals(Current,s);
  public void Request(NewSourceTaskFormSnapshot s,NewSourceTaskFormAction a){if(!IsCurrent(s)||!s.CanExecute||s.Waiting||s.OutcomeUnknown)throw new Exception("fake coordinator rejected stale intent");Requests++;Requested=s;Action=a;}
  public void Dismiss(NewSourceTaskFormSnapshot s){Dismissals++;}
 }
 NewSourceTaskFormView view=null!;readonly Adapter adapter=new();int checks;string path="";byte[] original=[];
 NewSourceTaskFormSnapshot Sample(object owner,long revision,NewSourceTaskFormAction? action=null,bool allowed=false)=>new(owner,revision,61001,"配置任务甲 · 测试展示","仅展示控制器已核验的条件；测试样本，不是原任务正文。","已知奖励：测试适配器确认的经验字段；本组件不发奖。",null,action,allowed,false,false);
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1280,720);var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);var owner=new object();
   adapter.Current=Sample(owner,1);Check(view.Show(adapter),"admitted family-neutral snapshot opens original TaskForm");await Frames();
   var form=Nodes(view).OfType<SourcePrefabView>().Single();Check(form.SourcePath=="Assets/Resources/TaskForm.prefab","actual original TaskForm source retained without fixed1201 identity");
   Check(Text().Contains("配置任务甲")&&Text().Contains("QUEST_DESC")&&Text().Contains("原任务正文未提供"),"dynamic title and explicit missing original description, no invented prose");
   Check(!form.Object("$awardGrid?")!.IsVisibleInTree()&&form.Component<Button>("$helpBtn")!.Disabled,"unknown item rewards and unavailable help remain nonexecuting");
   var disabled=Find<Button>("NewSourceTaskAction")!;disabled.EmitSignal(Button.SignalName.Pressed);Check(adapter.Requests==0,"no action or capability remains display-only");
   adapter.Current=Sample(owner,2,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();var accept=Find<Button>("NewSourceTaskAction")!;
   await Click(accept);Check(adapter.Requests==1&&adapter.Action==NewSourceTaskFormAction.Accept&&ReferenceEquals(adapter.Requested,adapter.Current),"actual authored accept button forwards exact admitted snapshot and action once");
   accept.EmitSignal(Button.SignalName.Pressed);Check(adapter.Requests==1&&accept.Disabled,"same snapshot duplicate callback locked before sender returns");
   var issuedAccept=adapter.Current!;adapter.Current=Sample(owner,3,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==1&&Find<Button>("NewSourceTaskAction")!.Disabled,"direct Show new ready cannot bypass issued request before a Waiting display exists");
   adapter.Current=issuedAccept;view.Show(adapter);await Frames();
   await Click(Find<Button>("NewSourceTaskBack")!);Check(!view.IsOpen&&adapter.Dismissals==1,"original back dismisses presentation, never completes a quest");
   view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==1,"close and reopen same snapshot cannot unlock duplicate submission");
   adapter.Current=Sample(owner,3,NewSourceTaskFormAction.Accept,false)with{Waiting=true};view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskClose")!);
   adapter.Current=Sample(owner,4,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==1&&Find<Button>("NewSourceTaskAction")!.Disabled,"closing pending execution cannot unlock same authenticated owner with a new display revision");
   var waitingOwner=new object();adapter.Current=Sample(waitingOwner,1,NewSourceTaskFormAction.Accept,false)with{Waiting=true};view.Show(adapter);
   adapter.Current=Sample(waitingOwner,2,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();Check(Find<Button>("NewSourceTaskAction")!.Disabled,"direct Show replacement preserves old Waiting without Close or Process");
   var exitOwner=new object();adapter.Current=Sample(exitOwner,1,NewSourceTaskFormAction.Accept,false)with{Waiting=true};view.Show(adapter);canvas.RemoveChild(view);canvas.AddChild(view);
   adapter.Current=Sample(exitOwner,2,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();Check(Find<Button>("NewSourceTaskAction")!.Disabled,"ExitTree and remount do not reset unresolved owner");
   var newOwner=new object();adapter.Current=Sample(newOwner,1,NewSourceTaskFormAction.Submit,true)with{QuestId=61002,Title="配置任务乙",SourceDescription="测试适配器提供的已核验正文；不属于原 QUEST_DESC。"};view.Show(adapter);await Frames();
   Check(Text().Contains("配置任务乙")&&!Text().Contains("原任务正文未提供"),"different admitted family displays its supplied source description without fixed task constants");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440)}){GetTree().Root.Size=size;await Frames();Check(GetViewport().GetVisibleRect().HasPoint(Find<Button>("NewSourceTaskAction")!.GetGlobalRect().GetCenter()),"original action stays pointer-reachable after resize "+size);}
   await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==2&&adapter.Action==NewSourceTaskFormAction.Submit,"authored finish slot forwards controller-selected Submit, not derived phase");
   var issuedSubmit=adapter.Current!;adapter.Current=Sample(newOwner,2,NewSourceTaskFormAction.BeginTalk,true);view.Show(adapter);await Frames();
   Check(Find<Button>("NewSourceTaskAction")!.Disabled,"same owner next action awaits exact prior request settlement, not new display ready");
   adapter.Settled.Add(issuedSubmit);view.Show(adapter);await Frames();Check(!Find<Button>("NewSourceTaskAction")!.Disabled,"controller exact old-request definitive result permits newly admitted capability");
   var old=Find<Button>("NewSourceTaskAction")!;
   adapter.Current=Sample(new object(),1,NewSourceTaskFormAction.BeginTalk,true);view.Show(adapter);old.EmitSignal(Button.SignalName.Pressed);Check(adapter.Requests==2,"detached old callback cannot execute after owner replacement");await Frames();
   await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==3&&adapter.Action==NewSourceTaskFormAction.BeginTalk,"authored finish slot forwards explicit BeginTalk without completing or acknowledging dialogue");
   adapter.Current=adapter.Current! with{DisplayRevision=2,CanExecute=false,OutcomeUnknown=true};view.Show(adapter);await Frames();var unknown=adapter.Current;
   await Click(Find<Button>("NewSourceTaskClose")!);adapter.Current=unknown with{DisplayRevision=3,CanExecute=true,OutcomeUnknown=false};view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==3,"unknown outcome persists across close and false-ready same-owner replacement");
   adapter.Current=Sample(new object(),1,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();var stale=Find<Button>("NewSourceTaskAction")!;adapter.Admitted=false;stale.EmitSignal(Button.SignalName.Pressed);await Frames();Check(!view.IsOpen&&adapter.Requests==3,"lost current coordinator owner retires panel and blocks stale callback");
   adapter.Admitted=true;adapter.Current=Sample(new object(),1);view.Show(adapter);await Frames();GetViewport().PushInput(new InputEventKey{Pressed=true,Keycode=Key.Escape},true);await Frames();Check(!view.IsOpen,"Escape dismisses only presentation");
   view.Show(adapter);view._Notification((int)NotificationApplicationFocusOut);Check(!view.IsOpen,"focus loss retires original task view");
   path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyTaskForm.json");original=System.IO.File.ReadAllBytes(path);System.IO.File.Delete(path);
   adapter.Current=Sample(new object(),1,NewSourceTaskFormAction.Accept,true)with{Waiting=true};bool shape=false;try{view.Show(adapter);}catch(InvalidDataException e){shape=e.Message=="source_task_form_display_shape";}Check(shape&&!view.IsOpen,"invalid admitted presentation plus missing resource rejects shape before asset handling");
   adapter.Current=Sample(new object(),1);bool missing=false;try{view.Show(adapter);}catch(NewSourceTaskFormResourceException){missing=true;}Check(missing&&!view.IsOpen&&view.GetChildCount()==0,"missing original resource propagates locally with no orphan panel or unlocked action");
   System.IO.File.WriteAllBytes(path,original);Check(view.Show(adapter),"same session restored original resource opens valid admitted display");await Frames();view.Close();await Frames();Check(view.GetChildCount()==0,"normal retained resource teardown leaves no child root");
   Check(adapter.Requests==3,"no extra implicit Inspect/ACK/reward or replay actions");
   var resolvedOwner=new object();adapter.Current=Sample(resolvedOwner,1,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);var rejected=adapter.Current!;
   adapter.Current=Sample(resolvedOwner,2,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();Check(Find<Button>("NewSourceTaskAction")!.Disabled,"new capability display alone cannot prove previous rejected outcome");
   adapter.Settled.Add(rejected);view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==5&&ReferenceEquals(adapter.Requested,adapter.Current),"matched definitive controller outcome allows exact new snapshot action, not old request replay");
   var secondIssued=adapter.Current!;adapter.Current=secondIssued with{DisplayRevision=3,CanExecute=false,OutcomeUnknown=true};view.Show(adapter);var secondUnknown=adapter.Current!;
   adapter.Current=Sample(resolvedOwner,4,NewSourceTaskFormAction.Accept,true);view.Show(adapter);await Frames();Check(Find<Button>("NewSourceTaskAction")!.Disabled,"older settled receipt cannot clear a newer unknown request on same owner");
   adapter.Settled.Add(secondIssued);adapter.Settled.Add(secondUnknown);view.Show(adapter);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(adapter.Requests==6,"all exact unresolved request presentations must be definitively reconciled before next action");
   view.Close();await Frames();
   var sharedOwner=new object();var oldWaiting=Sample(sharedOwner,1,NewSourceTaskFormAction.Accept,false)with{Waiting=true};adapter.Current=oldWaiting;view.Show(adapter);
   var replacement=new Adapter{Current=Sample(sharedOwner,2,NewSourceTaskFormAction.Accept,true)};replacement.Settled.Add(oldWaiting);view.Show(replacement);await Frames();Check(Find<Button>("NewSourceTaskAction")!.Disabled,"new adapter cannot prove old adapter request outcome by claiming same snapshot settled");
   adapter.Settled.Add(oldWaiting);view.Show(replacement);await Frames();await Click(Find<Button>("NewSourceTaskAction")!);Check(replacement.Requests==1,"only original adapter exact settlement permits replacement controller current action");
   replacement.Admitted=false;Find<Button>("NewSourceTaskClose")!.EmitSignal(Button.SignalName.Pressed);Check(!view.IsOpen&&replacement.Dismissals==0,"stale close retires locally without sending old owner cancellation intent");await Frames();
   foreach(var action in Enum.GetValues<NewSourceTaskFormAction>())
   {
    var keyboardAdapter=new Adapter{Current=Sample(new object(),1,action,true)};
    view.Show(keyboardAdapter);await Frames();
    Check(Find<Button>("NewSourceTaskClose")!.HasFocus()&&keyboardAdapter.Requests==0,$"{action}: opening focuses safe close without sending");
    await KeyPress(Key.Tab);
    var keyboardAction=Find<Button>("NewSourceTaskAction")!;
    Check(keyboardAction.HasFocus()&&!keyboardAction.HasThemeStyleboxOverride("focus"),$"{action}: Tab exposes visible focus on original admitted action");
    GetTree().Root.Size=(int)action%2==0?new(1920,1080):new(1280,720);await Frames();
    Check(keyboardAction.HasFocus(),$"{action}: viewport resize preserves exact action keyboard focus");
    await KeyPress(Key.Enter);
    Check(keyboardAdapter.Requests==1&&keyboardAdapter.Action==action&&ReferenceEquals(keyboardAdapter.Requested,keyboardAdapter.Current),$"{action}: Enter forwards exact admitted snapshot once");
    keyboardAction.EmitSignal(Button.SignalName.Pressed);
    Check(keyboardAdapter.Requests==1&&keyboardAction.Disabled&&Find<Button>("NewSourceTaskClose")!.HasFocus(),$"{action}: issued latch disables repeat and restores safe focus");
    var issued=keyboardAdapter.Current!;
    keyboardAdapter.Current=issued with{DisplayRevision=2,CanExecute=false,OutcomeUnknown=true};view.Show(keyboardAdapter);await Frames();
    await KeyPress(Key.Tab);
    Check(Find<Button>("NewSourceTaskBack")!.HasFocus(),$"{action}: unknown outcome excludes action from keyboard cycle");
    await KeyPress(Key.Enter);Check(!view.IsOpen&&keyboardAdapter.Requests==1,$"{action}: keyboard back only dismisses pending presentation");
    keyboardAdapter.Current=issued with{DisplayRevision=3};view.Show(keyboardAdapter);await Frames();
    Check(Find<Button>("NewSourceTaskAction")!.Disabled&&keyboardAdapter.Requests==1,$"{action}: reopening ready display cannot unlock unresolved request");
    view.Close();await Frames();
   }
   GD.Print($"PASS TOTAL {checks} FAMILY_NEUTRAL_ORIGINAL_TASKFORM");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
  finally{if(path.Length>0&&original.Length>0)System.IO.File.WriteAllBytes(path,original);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 T? Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().FirstOrDefault(n=>n.Name==name);
 string Text()=>string.Join("\n",Nodes(view).Where(n=>n is Control c&&c.IsVisibleInTree()).Select(n=>n is Label l?l.Text:n is RichTextLabel r?r.GetParsedText():""));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task KeyPress(Key key){GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false},true);await Frames();}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 void Check(bool ok,string message){if(!ok)throw new Exception("FAIL "+message);checks++;GD.Print("PASS "+checks+" "+message);}
}
