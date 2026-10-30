using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using System.Reflection;

public partial class Quest1201Harness : Node
{
    private NewConfiguredQuest1201Client client=null!;
    private NewConfiguredWorldPosition position=new(1,1000001,10,20,0,0);
    private readonly List<(ushort Code,NewConfiguredQuest1201Request Request)> sent=[];
    private int checks,token;
    private bool failSend;
    private NewConfiguredQuest1201Scope scope=null!;
    private string capability="";
    private static string Hash(char c)=>new(c,64);
    public override async void _Ready()
    {
        try
        {
            var layer=new CanvasLayer();AddChild(layer);client=new();layer.AddChild(client);
            client.Configure((code,r)=>{sent.Add((code,r));return failSend?Task.FromException(new IOException("harness_send_failure")):Task.CompletedTask;},()=>position,_=>{});
            await Frames();
            Open("Active","BeginTalk");await Frames();
            var begin=Find<Button>("NewQuest1201BeginTalk");
            Check(begin is not null&&!begin.Disabled,"original TaskForm BeginTalk button enabled by server cap");
            Check(Find<SourcePrefabView>("NewQuest1201SourcePanel")!.IsAncestorOf(begin!),"BeginTalk belongs to authored TaskForm, not screen overlay");
            Check(client.GetChildren().All(n=>n is not Button),"coordinator has no detached debug button");
            Check(Find<SourcePrefabView>("NewQuest1201SourcePanel")!.At<Label>("$FinishBtn/Label")!.Text=="开始对白","authored label describes BeginTalk, not premature completion");
            Check(Find<Button>("NewQuest1201Accept")!.IsVisibleInTree()==false,"overlapping accept slot hidden during Active");
            int before=sent.Count;await Click(begin!);
            Check(sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.BeginTalk,"real GUI click emits one BeginTalk opcode");
            var request=sent[^1].Request;
            Check(request.Action=="BeginTalk"&&request.Capability==capability&&request.MapEpoch==scope.MapEpoch&&request.WorldRevision==scope.WorldRevision&&request.EntityId==scope.EntityId&&request.ExpectedCheckpoint==scope.CheckpointSha256,"BeginTalk preserves exact cap and owner/epoch/checkpoint");
            Check(Find<SourcePrefabView>("NewQuest1201SourcePanel") is null&&client.IsOpen,"BeginTalk closes TaskForm and waits for correlated dialogue");
            Check(sent.All(x=>x.Code!=NewConfiguredQuest1201Protocol.Acknowledge),"opening dialogue does not acknowledge or complete");
            client.Receive(Page(request));await Frames(3);
            var confirm=Find<Button>("NewQuest1201ConditionConfirm");Check(confirm is not null&&!confirm.Disabled,"correlated original DialogueForm waits for visible frame then explicit confirmation");
            before=sent.Count;await Click(confirm!);
            Check(sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Acknowledge,"explicit dialogue confirmation emits only ACK");
            confirm!.EmitSignal(BaseButton.SignalName.Pressed);
            Check(sent.Count==before+1,"repeat dialogue click cannot ACK twice");
            client.Invalidate();await Frames();

            foreach(string closeName in new[]{"NewQuest1201Close","NewQuest1201Back"})
            {
                Open("Active","BeginTalk");await Frames();var old=Find<Button>("NewQuest1201BeginTalk")!;
                var close=Find<Button>(closeName)!;before=sent.Count;close.EmitSignal(BaseButton.SignalName.Pressed);
                Check(!client.IsOpen&&sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Cancel,closeName+" retires owner and cancels");
                old.EmitSignal(BaseButton.SignalName.Pressed);Check(sent.Count==before+1,closeName+" stale detached action cannot reopen");
                await Frames();
            }
            Open("Active","BeginTalk");await Frames();before=sent.Count;
            client._UnhandledKeyInput(new InputEventKey{Keycode=Key.Escape,Pressed=true});
            Check(!client.IsOpen&&sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Cancel,"Escape closes and cancels without BeginTalk");await Frames();
            Open("Active","BeginTalk");await Frames();before=sent.Count;
            client._Notification((int)NotificationApplicationFocusOut);
            Check(!client.IsOpen&&sent.Count==before+1,"focus loss retires BeginTalk");await Frames();
            Open("Active","BeginTalk");await Frames();before=sent.Count;
            position=position with{MapEpoch=position.MapEpoch+1};client._Process(0);
            Check(!client.IsOpen&&sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Cancel,"new map epoch cancels source action");await Frames();

            Open("Active","BeginTalk");await Frames();var stale=Find<Button>("NewQuest1201BeginTalk")!;
            client.Activate(Entity(false),position);var latest=sent[^1].Request;before=sent.Count;
            stale.EmitSignal(BaseButton.SignalName.Pressed);Check(sent.Count==before,"switch NPC cannot use prior TaskForm action");
            Check(latest.PrototypeId==1001&&sent[^1].Code==NewConfiguredQuest1201Protocol.Inspect,"switch NPC performs new authority inspection only");
            client.Invalidate();await Frames();
            Open("Active",null);await Frames();begin=Find<Button>("NewQuest1201BeginTalk")!;before=sent.Count;
            Check(begin.Disabled,"Active phase without capability remains disabled");begin.EmitSignal(BaseButton.SignalName.Pressed);
            Check(sent.Count==before,"disabled BeginTalk signal does not send");client.Invalidate();await Frames();

            Open("Active","BeginTalk",1);await Frames();begin=Find<Button>("NewQuest1201BeginTalk")!;
            await ToSignal(GetTree().CreateTimer(1.1),SceneTreeTimer.SignalName.Timeout);await Frames();before=sent.Count;
            Check(begin.Disabled,"short server capability expires in original slot");begin.EmitSignal(BaseButton.SignalName.Pressed);Check(sent.Count==before,"expired cap cannot send");client.Invalidate();await Frames();

            Open("Ready","Submit");await Frames();var submit=Find<Button>("NewQuest1201Submit")!;
            Check(!submit.Disabled&&Find<Button>("NewQuest1201BeginTalk") is null,"Ready retains original Submit action only");
            Check(Find<SourcePrefabView>("NewQuest1201SourcePanel")!.At<Label>("$FinishBtn/Label")!.Text=="完成任务","Ready preserves original completion label");
            before=sent.Count;await Click(submit);Check(sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Execute&&sent[^1].Request.Action=="Submit","Submit still uses Execute, not BeginTalk");client.Invalidate();await Frames();
            Open("NotAccepted","Accept");await Frames();var accept=Find<Button>("NewQuest1201Accept")!;
            Check(!accept.Disabled&&accept.IsVisibleInTree(),"publisher Accept slot unchanged");before=sent.Count;await Click(accept);
            Check(sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.Execute&&sent[^1].Request.Action=="Accept","Accept still uses Execute");client.Invalidate();await Frames();

            Open("Active","BeginTalk");await Frames();begin=Find<Button>("NewQuest1201BeginTalk")!;
            before=sent.Count;begin.EmitSignal(BaseButton.SignalName.Pressed);request=sent[^1].Request;
            client.Invalidate();int retired=sent.Count;client.Receive(Page(request));await Frames();
            Check(!client.IsOpen&&Find<SourcePrefabView>("NewQuest1201ConditionSourcePanel") is null&&sent.Count==retired,"late PageIssued after close cannot reopen or ack");

            Open("Active","BeginTalk");await Frames();begin=Find<Button>("NewQuest1201BeginTalk")!;
            failSend=true;before=sent.Count;begin.EmitSignal(BaseButton.SignalName.Pressed);await Frames();failSend=false;
            Check(sent.Count==before+1&&sent[^1].Code==NewConfiguredQuest1201Protocol.BeginTalk&&!client.IsOpen,"send failure closes, never retries or marks progress");
            GD.Print($"PASS {checks} Godot TaskForm/Client lifecycle checks; isolated source classes and exact Git assets, synthetic server responses, no live TCP/server/Windows/GPU assertion.");
            GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
    private void Open(string phase,string? action,int ttl=30)
    {
        client.Activate(Entity(phase!="NotAccepted"),position);var r=sent[^1].Request;
        scope=new(Hash('a')[..32],1,r.ClientMapId,r.MapEpoch,r.WorldRevision,r.EntityId,r.SourceSpawnId,r.PrototypeId,r.Generation,
            phase=="NotAccepted"?NewQuest1201ViewSource.PublisherRecordSha256:NewQuest1201ViewSource.VerifierRecordSha256,phase=="NotAccepted"?0:1,Hash('c'));
        capability=(++token).ToString("x64");
        client.Receive(new(1,r.RequestId,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicySha256,1201,"Snapshot","ok",scope,
            new(phase,phase=="Ready"?1:0,0,action is null?null:new(action,capability,ttl),null)));
    }
    private NewConfiguredEntityState Entity(bool verifier)=>new(new(verifier?100013420u:100013154u,verifier?13420u:13154u,1,verifier?1002u:1001u,1001,"原NPC","Npc",0,0,0,0,"test",false,null,null,null,null,"NPC",verifier?NewQuest1201ViewSource.VerifierRecordSha256:NewQuest1201ViewSource.PublisherRecordSha256),1,true);
    private NewConfiguredQuest1201Result Page(NewConfiguredQuest1201Request request)=>new(1,request.RequestId,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicySha256,1201,"PageIssued","ok",scope,null,
        new(Guid.NewGuid().ToString("N"),1201200,1201200,0,1,NewQuest1201ConditionModel.SourceText,NewQuest1201ConditionModel.SourceTextSha256,Guid.NewGuid().ToString("N")+"abcdefghijk",DateTimeOffset.UtcNow.AddSeconds(20)));
    private T? Find<T>(string name)where T:Node=>Nodes(client).OfType<T>().FirstOrDefault(x=>x.Name==name);
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
    private async Task Frames(int count=2){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        Vector2 p=button.GetGlobalRect().GetCenter();
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=p,GlobalPosition=p});await Frames();
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=p,GlobalPosition=p});await Frames();
    }
    private void Check(bool value,string name){checks++;if(!value)throw new Exception("FAIL "+name);GD.Print("PASS "+name);}
}
