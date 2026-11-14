using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryQuest293State? _quest293State;
    private OrdinaryQuest293WireCommand? _quest293Mutation;
    private string _quest293MutationAccount="";
    private bool _quest293Unknown;
    private long _quest293Epoch;
    private sealed record Quest293Wire(string Id,ushort Opcode,long Connection,long Authentication,long Epoch,uint Character,int Generation,long Started,long UiRevision);
    private Quest293Wire? _quest293Wire;
    private Task? _quest293Send;
    private Func<bool>? _quest293ReadCurrent;
    private bool Quest293Current(Quest293Wire w)=>w.Connection==_connectionGeneration&&w.Authentication==_authenticationGeneration&&
        w.Epoch==_quest293Epoch&&w.Character==_selected&&_cachedBusinessState?.Generation==w.Generation&&_authenticated&&!_leaving;
    private void OpenQuest293(Quest283State state)
    {
        if(!ReferenceEquals(state,_quest283State)||state.Phase!="completed"||!Quest283SessionOwner)return;
        ReadQuest293();
    }
    private void ReadQuest293()
    {
        if(!Quest283SessionOwner||_quest293Wire is not null||_pending.Count>=32)return;
        SendQuest293(OrdinaryQuest293Op.Read,new OrdinaryQuest293ReadRequest{RequestId=Guid.NewGuid().ToString("N")});
    }
    private void CommitQuest293()
    {
        if(!Quest283Owner||_quest293Wire is not null||_pending.Count>=32||Quest283ForeignBusy||_pendingStarterStory is not null||
            _pendingAdventureMovement is not null||_adventureMovement is not {Saved:true,Moving:false})return;
        if(_quest293Mutation is { } old)
        {
            if(!_quest293Unknown||_quest293MutationAccount!=_adventureAccount||old.Command.CharacterId!=_selected||
                old.Command.Generation!=_cachedBusinessState?.Generation)return;
            SendQuest293(OrdinaryQuest293Op.Commit,old with{RequestId=Guid.NewGuid().ToString("N")});return;
        }
        if(_quest293State is not {Saved:true,Identity:not null,Completion283Sha256:not null,CompletionSha256:null} state||
            state.CharacterId!=_selected||state.Generation!=_cachedBusinessState?.Generation)return;
        var action=state.AcceptanceSha256 is null?OrdinaryQuest293Action.Accept:OrdinaryQuest293Action.Finish;
        var command=new OrdinaryQuest293Command(Guid.NewGuid().ToString("N"),state.CharacterId,state.Generation,state.ActorRevision,
            state.PlayerRevision,state.Identity,state.Completion283Sha256,state.AcceptanceSha256);
        _quest293Mutation=new(){Action=action,Command=command,RequestId=Guid.NewGuid().ToString("N")};
        _quest293MutationAccount=_adventureAccount;
        SendQuest293(OrdinaryQuest293Op.Commit,_quest293Mutation);
        if(!_quest293Unknown)_quest293Mutation=null; // preflight did not attempt a send
    }
    private void SendQuest293(ushort opcode,Versioned request)
    {
        if(!_connection.Connected||!Quest283SessionOwner||_pending.Count>=32)return;
        if(opcode==OrdinaryQuest293Op.Read)
        {
            if(_adventureMovement is not { } captured)return;
            var path=_pathClient;long input=path?.LastInputSequence??0;
            var map=_adventure.Map;long adventure=_adventureEpoch;string? mapEpoch=_travelState?.MapEpoch;
            _quest293ReadCurrent=()=>_pendingAdventureMovement is null&&
                (!PathOwnsInput||ReferenceEquals(path,_pathClient)&&path is not null&&NpcFacingPathIsConfirmedIdle(path,captured,input))&&
                adventure==_adventureEpoch&&ReferenceEquals(map,_adventure.Map)&&_travelState?.MapEpoch==mapEpoch&&
                _adventureMovement is { } latest&&latest.Session==captured.Session&&latest.GsMap==captured.GsMap&&
                latest.ClientMap==captured.ClientMap&&latest.PositionRevision==captured.PositionRevision&&latest.Moving==captured.Moving;
        }
        var w=new Quest293Wire(request.RequestId,opcode,_connectionGeneration,_authenticationGeneration,_quest293Epoch,_selected,
            _cachedBusinessState!.Generation,Environment.TickCount64,_ui.CombatTestNavigationRevision);
        _quest293Wire=w;_pending.Add(w.Id,new(opcode,w.Connection,w.Authentication,w.Character));
        if(opcode==OrdinaryQuest293Op.Commit){_quest293Unknown=true;_ui.SetStatus("293操作已尝试发送，等待精确持久回执；关闭不会取消。",false);}
        try{_quest293Send=_connection.SendAsync(opcode,request);_=_quest293Send.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}
        catch(Exception){RetireQuest293Wire();}
    }
    private void RetireQuest293Wire()
    {if(_quest293Wire is { } w)_pending.Remove(w.Id);_quest293ReadCurrent=null;_quest293Wire=null;_quest293Send=null;}
    private void RetireQuest293()
    {
        RetireQuest294();
        ++_quest293Epoch;RetireQuest293NpcRead();RetireQuest293Wire();_quest293State=null;_ui?.RetireQuest293Ui();
        if(_quest293Mutation is not null)_quest293Unknown=true;
    }
    private void ProcessQuest293()
    {
        ProcessQuest294();
        if(_quest293Wire is not { } w)return;
        if(!Quest293Current(w)){RetireQuest293();return;}
        if(w.Opcode==OrdinaryQuest293Op.Read&&(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest293NpcReadCurrent(w)||_quest293ReadCurrent?.Invoke()!=true))
        {RetireQuest293NpcRead();RetireQuest293Wire();return;}
        if(_quest293Send?.IsFaulted==true||_quest293Send?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
        {RetireQuest293Wire();if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest293("请求结果未确认；不会自动重试。");}
    }
    private void ShowQuest293(string notice)
    {
        if(_quest293State is { } state&&state.CharacterId==_selected&&state.Generation==_cachedBusinessState?.Generation)
            _ui.ShowQuest293(state,_quest293Unknown,ReadQuest293,CommitQuest293,notice);
    }
    private void HandleQuest293State(Packet packet)
    {
        if(_quest293Wire is not {Opcode:OrdinaryQuest293Op.Read} w||!Quest293Current(w))return;
        if(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest293NpcReadCurrent(w)||_quest293ReadCurrent?.Invoke()!=true){RetireQuest293NpcRead();RetireQuest293Wire();return;}
        OrdinaryQuest293State state;
        try{state=packet.Json<OrdinaryQuest293State>();}catch(JsonException){return;}
        if(state.Version!=1||state.RequestId!=w.Id||state.Code is null)return;
        RetireQuest293Wire();
        if(state.CharacterId!=w.Character||state.Generation!=w.Generation||state.Identity is not {Version:1,Policy:"NEW-ordinary-quest293-fresh-v1",SourceSha256:"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"}||state.ActorRevision<1||state.PlayerRevision<1)
        {_ui.SetStatus("293暂不可用："+state.Code,true);return;}
        _quest293State=state;ShowQuest293("上次服务端确认记录；现场资格仍需点击时重新核验。");
    }
    private void HandleQuest293Reply(Packet packet)
    {
        if(_quest293Wire is not {Opcode:OrdinaryQuest293Op.Commit} w||!Quest293Current(w)||_quest293Mutation is not { } attempted)return;
        OrdinaryQuest293WireReply wire;
        try{wire=packet.Json<OrdinaryQuest293WireReply>();}catch(JsonException){return;}
        var reply=wire.Reply;
        if(wire.Version!=1||wire.RequestId!=w.Id||reply is null||reply.Request!=attempted.Command||reply.Action!=attempted.Action||reply.Code is null)return;
        RetireQuest293Wire();
        if(reply.Outcome==OrdinaryQuest293Outcome.OutcomeUnknown){if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest293("服务端结果未确认；保留原操作标识。");return;}
        if(reply.Outcome==OrdinaryQuest293Outcome.Committed)
        {
            if(reply.Code!=""||reply.ReceiptSha256 is not {Length:64}||reply.ActorRevision!=attempted.Command.ActorRevision+1||
                reply.PlayerRevision!=attempted.Command.PlayerRevision+1)return;
        }
        else if(reply.Outcome!=OrdinaryQuest293Outcome.NotCommitted||reply.Code.Length==0||reply.ReceiptSha256 is not null||reply.ActorRevision!=0||reply.PlayerRevision!=0)return;
        _quest293Mutation=null;_quest293Unknown=false;_quest293State=null;
        _ui.SetStatus(reply.Outcome==OrdinaryQuest293Outcome.Committed?"293操作已持久确认。":"293未执行："+reply.Code,reply.Outcome!=OrdinaryQuest293Outcome.Committed);
        // Commit safety ownership survives UI closure, but display ownership does not.
        if(_ui.CombatTestNavigationRevision==w.UiRevision)ReadQuest293();
    }
}
