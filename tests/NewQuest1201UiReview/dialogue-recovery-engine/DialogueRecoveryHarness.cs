using Godot;
using Jianxia2.Client.UI;
using System.Reflection;
public partial class DialogueRecoveryHarness:Node
{
    private int reconnects,acks,closed,checks;
    private long next;
    private NewQuest1201ConditionDialogueView dialogue=null!;
    private readonly NewQuest1201ViewScope scope=new(1,1,10,100013420,13420,1002,1,NewQuest1201ViewSource.VerifierRecordSha256,1,new string('c',64));
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1920,1080);
            var canvas=new CanvasLayer();AddChild(canvas);
            var reconnect=new Button{Text="重新连接",Position=new(900,20),Size=new(180,50)};canvas.AddChild(reconnect);reconnect.Pressed+=()=>reconnects++;
            dialogue=new();canvas.AddChild(dialogue);dialogue.Closed+=_=>closed++;await Frames();
            Check(dialogue.MouseFilter==Control.MouseFilterEnum.Ignore&&!dialogue.IsOpen,"closed dialogue does not block header");
            await Click(reconnect);Check(reconnects==1,"positive control header GUI click before any pending request");reconnects=0;
            var request=Expect();await Frames();await Click(reconnect);
            Check(reconnects==1,"pending invisible dialogue allows explicit reconnect click");
            Check(dialogue.IsOpen&&dialogue.Pending&&dialogue.GetChildCount()==0,"pending logical modal remains open with no source panel");
            Check(acks==0,"reconnect availability never acknowledges source page");
            dialogue.Close();Check(!dialogue.IsOpen&&closed==1,"explicit recovery close retires pending owner");
            Check(!dialogue.Show(Page(request),scope)&&!dialogue.IsOpen,"late page after recovery close cannot reopen");
            await Click(reconnect);Check(reconnects==2,"header remains reachable after closed late reply");

            var old=Expect();var current=Expect();
            Check(closed==2&&dialogue.IsOpen,"replacement retires earlier pending view only");
            Check(!dialogue.Show(Page(old),scope)&&dialogue.IsOpen,"replaced old page cannot take over new request");
            await Click(reconnect);Check(reconnects==3&&dialogue.Pending,"replaced pending request still leaves header accessible");
            Check(dialogue.Show(Page(current),scope),"only matching server page mounts source DialogueForm");await Frames(3);
            Check(dialogue.MouseFilter==Control.MouseFilterEnum.Stop&&dialogue.GetChildCount()==1,"mounted source page retains original modal input behavior");
            var confirm=Find<Button>("NewQuest1201ConditionConfirm")!;
            Check(!confirm.Disabled,"mounted page still requires visible frame before confirmation");
            await Click(reconnect);Check(reconnects==3,"visible original dialogue is not made click-through by pending fix");
            // The original backdrop close can dismiss the page before the header receives the click.
            if(!dialogue.IsOpen){current=Expect();Check(dialogue.Show(Page(current),scope),"original backdrop dismissal permits a fresh correlated page");await Frames(3);confirm=Find<Button>("NewQuest1201ConditionConfirm")!;}
            await Click(confirm);Check(acks==1&&confirm.Disabled,"real source confirmation sends one ACK and locks");
            var close=Find<Button>("NewQuest1201ConditionClose")!;await Click(close);
            Check(!dialogue.IsOpen&&dialogue.MouseFilter==Control.MouseFilterEnum.Ignore,"original close releases visible and pending-ACK overlay");
            await Click(reconnect);Check(reconnects==4,"explicit reconnect reachable after source close");

            request=Expect();var malformed=Page(request);malformed=malformed with{Page=malformed.Page with{CompletionNonce="bad"}};
            Check(!dialogue.Show(malformed,scope)&&dialogue.IsOpen&&dialogue.Pending,"malformed page is rejected without entering visual modal");
            await Click(reconnect);Check(reconnects==5,"malformed reply does not install invisible mouse blocker");
            dialogue.Dismiss(NewQuest1201DialogueDismissal.Unavailable);
            Check(!dialogue.Show(Page(request),scope),"late reply after unavailable/failure stays retired");
            request=Expect();dialogue._UnhandledKeyInput(new InputEventKey{Keycode=Key.Escape,Pressed=true});
            Check(!dialogue.IsOpen&&!dialogue.Show(Page(request),scope),"Escape during wait retires late delivery");
            request=Expect();dialogue._Notification((int)NotificationApplicationFocusOut);
            Check(!dialogue.IsOpen&&!dialogue.Show(Page(request),scope),"focus loss during wait retires late delivery");
            request=Expect();Check(!dialogue.RequireCurrentScope(scope with{MapEpoch=11})&&!dialogue.IsOpen,"scope change closes pending wait");
            Check(!dialogue.Show(Page(request),scope),"scope-retired reply cannot reopen");
            request=Expect();var model=typeof(NewQuest1201ConditionDialogueView).GetField("model",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(dialogue)!;
            typeof(NewQuest1201ConditionModel).GetField("begunAt",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(model,TimeProvider.System.GetTimestamp()-31*TimeProvider.System.TimestampFrequency);
            dialogue._Process(0);Check(!dialogue.IsOpen&&!dialogue.Show(Page(request),scope),"expired pending request cannot revive old panel");
            await Click(reconnect);Check(reconnects==6&&acks==1,"all retirement paths leave explicit recovery reachable, no extra ACK");
            GD.Print($"PASS {checks} original DialogueForm pending-recovery engine checks; synthetic authority pages, no live TCP/Windows/GPU claim.");
            GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
    private NewQuest1201TalkRequest Expect()
    {
        var request=new NewQuest1201TalkRequest(++next,new string('a',32),scope,NewQuest1201ViewMode.NewExecutionCandidate,true,true);
        dialogue.ExpectPage(request,_=>acks++,_=>{});return request;
    }
    private NewQuest1201TalkEnvelope Page(NewQuest1201TalkRequest request)=>new(request.RequestId,request.CharacterId,scope,true,
        new(Guid.NewGuid().ToString("N"),1201,NewQuest1201ViewSource.PolicySha256,1201200,1201200,0,1,NewQuest1201ConditionModel.SourceText,NewQuest1201ConditionModel.SourceTextSha256,Guid.NewGuid().ToString("N")+"abcdefghijk",DateTimeOffset.UtcNow.AddSeconds(20)));
    private T? Find<T>(string name)where T:Node=>Nodes(dialogue).OfType<T>().FirstOrDefault(x=>x.Name==name);
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
    private async Task Frames(int count=2){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var p=button.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=p,GlobalPosition=p},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=p,GlobalPosition=p},true);await Frames();
    }
    private void Check(bool value,string name){checks++;if(!value)throw new Exception("FAIL "+name);GD.Print("PASS "+name);}
}
