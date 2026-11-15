using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryQuest294State? _quest294State;
    private OrdinaryQuest294WireCommand? _quest294Mutation;
    private string _quest294MutationAccount="";
    private bool _quest294Unknown;
    private long _quest294Epoch;
    private sealed record Quest294Wire(string Id,ushort Opcode,long Connection,long Authentication,long Epoch,uint Character,int Generation,long Started,long UiRevision);
    private Quest294Wire? _quest294Wire;
    private Task? _quest294Send;
    private Func<bool>? _quest294ReadCurrent;
    private bool Quest294Current(Quest294Wire w)=>w.Connection==_connectionGeneration&&w.Authentication==_authenticationGeneration&&
        w.Epoch==_quest294Epoch&&w.Character==_selected&&_cachedBusinessState?.Generation==w.Generation&&_authenticated&&!_leaving;
    private void OpenQuest294(OrdinaryQuest293State state)
    {
        if(!ReferenceEquals(state,_quest293State)||state.CompletionSha256 is null||!Quest283SessionOwner)return;
        ReadQuest294();
    }
    private void ReadQuest294()
    {
        if(!Quest283SessionOwner||_quest294Wire is not null||_pending.Count>=32)return;
        SendQuest294(OrdinaryQuest294Op.Read,new OrdinaryQuest294ReadRequest{RequestId=Guid.NewGuid().ToString("N")});
    }
    private void CommitQuest294()
    {
        if(!Quest283Owner||_quest294Wire is not null||_pending.Count>=32||Quest283ForeignBusy||_pendingStarterStory is not null||
            _pendingAdventureMovement is not null||_adventureMovement is not {Saved:true,Moving:false})return;
        if(_quest294Mutation is { } old)
        {
            if(!_quest294Unknown||_quest294MutationAccount!=_adventureAccount||old.Command.CharacterId!=_selected||
                old.Command.Generation!=_cachedBusinessState?.Generation)return;
            SendQuest294(OrdinaryQuest294Op.Commit,old with{RequestId=Guid.NewGuid().ToString("N")});return;
        }
        if(_quest294State is not {Saved:true,Identity:not null,Completion293Sha256:not null,CompletionSha256:null} state||
            state.CharacterId!=_selected||state.Generation!=_cachedBusinessState?.Generation)return;
        var action=state.AcceptanceSha256 is null?OrdinaryQuest294Action.Accept:OrdinaryQuest294Action.Finish;
        var command=new OrdinaryQuest294Command(Guid.NewGuid().ToString("N"),state.CharacterId,state.Generation,state.ActorRevision,
            state.PlayerRevision,state.Identity,state.Completion293Sha256,state.AcceptanceSha256);
        _quest294Mutation=new(){Action=action,Command=command,RequestId=Guid.NewGuid().ToString("N")};
        _quest294MutationAccount=_adventureAccount;
        SendQuest294(OrdinaryQuest294Op.Commit,_quest294Mutation);
        if(!_quest294Unknown)_quest294Mutation=null; // preflight did not attempt a send
    }
    private void SendQuest294(ushort opcode,Versioned request)
    {
        if(!_connection.Connected||!Quest283SessionOwner||_pending.Count>=32)return;
        if(opcode==OrdinaryQuest294Op.Read)
        {
            if(_adventureMovement is not { } captured)return;
            var path=_pathClient;long input=path?.LastInputSequence??0;
            var map=_adventure.Map;long adventure=_adventureEpoch;string? mapEpoch=_travelState?.MapEpoch;
            _quest294ReadCurrent=()=>_pendingAdventureMovement is null&&
                (!PathOwnsInput||ReferenceEquals(path,_pathClient)&&path is not null&&NpcFacingPathIsConfirmedIdle(path,captured,input))&&
                adventure==_adventureEpoch&&ReferenceEquals(map,_adventure.Map)&&_travelState?.MapEpoch==mapEpoch&&
                _adventureMovement is { } latest&&latest.Session==captured.Session&&latest.GsMap==captured.GsMap&&
                latest.ClientMap==captured.ClientMap&&latest.PositionRevision==captured.PositionRevision&&latest.Moving==captured.Moving;
        }
        var w=new Quest294Wire(request.RequestId,opcode,_connectionGeneration,_authenticationGeneration,_quest294Epoch,_selected,
            _cachedBusinessState!.Generation,Environment.TickCount64,_ui.CombatTestNavigationRevision);
        _quest294Wire=w;_pending.Add(w.Id,new(opcode,w.Connection,w.Authentication,w.Character));
        if(opcode==OrdinaryQuest294Op.Commit){_quest294Unknown=true;_ui.SetStatus("294操作已尝试发送，等待精确持久回执；关闭不会取消。",false);}
        try{_quest294Send=_connection.SendAsync(opcode,request);_=_quest294Send.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}
        catch(Exception){RetireQuest294Wire();}
    }
    private void RetireQuest294Wire()
    {if(_quest294Wire is { } w)_pending.Remove(w.Id);_quest294ReadCurrent=null;_quest294Wire=null;_quest294Send=null;}
    private void RetireQuest294()
    {
        RetireQuest295();
        ++_quest294Epoch;RetireQuest294NpcRead();RetireQuest294Wire();_quest294State=null;_ui?.RetireQuest294Ui();
        if(_quest294Mutation is not null)_quest294Unknown=true;
    }
    private void ProcessQuest294()
    {
        ProcessQuest295();
        if(_quest294Wire is not { } w)return;
        if(!Quest294Current(w)){RetireQuest294();return;}
        if(w.Opcode==OrdinaryQuest294Op.Read&&(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest294NpcReadCurrent(w)||_quest294ReadCurrent?.Invoke()!=true))
        {RetireQuest294NpcRead();RetireQuest294Wire();return;}
        if(_quest294Send?.IsFaulted==true||_quest294Send?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
        {RetireQuest294Wire();if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest294("请求结果未确认；不会自动重试。");}
    }
    private void ShowQuest294(string notice)
    {
        if(_quest294State is { } state&&state.CharacterId==_selected&&state.Generation==_cachedBusinessState?.Generation)
            _ui.ShowQuest294(state,_quest294Unknown,ReadQuest294,CommitQuest294,notice);
    }
    private void HandleQuest294State(Packet packet)
    {
        if(_quest294Wire is not {Opcode:OrdinaryQuest294Op.Read} w||!Quest294Current(w))return;
        if(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest294NpcReadCurrent(w)||_quest294ReadCurrent?.Invoke()!=true){RetireQuest294NpcRead();RetireQuest294Wire();return;}
        OrdinaryQuest294State state;
        try{state=packet.Json<OrdinaryQuest294State>();}catch(JsonException){return;}
        if(state.Version!=1||state.RequestId!=w.Id||state.Code is null)return;
        RetireQuest294Wire();
        if(state.CharacterId!=w.Character||state.Generation!=w.Generation||state.Identity is not {Version:1,Policy:"NEW-ordinary-quest293-fresh-v1",SourceSha256:"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"}||state.ActorRevision<1||state.PlayerRevision<1)
        {_ui.SetStatus("294暂不可用："+state.Code,true);return;}
        _quest294State=state;ShowQuest294("上次服务端确认记录；现场资格仍需点击时重新核验。");
    }
    private void HandleQuest294Reply(Packet packet)
    {
        if(_quest294Wire is not {Opcode:OrdinaryQuest294Op.Commit} w||!Quest294Current(w)||_quest294Mutation is not { } attempted)return;
        OrdinaryQuest294WireReply wire;
        try{wire=packet.Json<OrdinaryQuest294WireReply>();}catch(JsonException){return;}
        var reply=wire.Reply;
        if(wire.Version!=1||wire.RequestId!=w.Id||reply is null||reply.Request!=attempted.Command||reply.Action!=attempted.Action||reply.Code is null)return;
        RetireQuest294Wire();
        if(reply.Outcome==OrdinaryQuest294Outcome.OutcomeUnknown){if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest294("服务端结果未确认；保留原操作标识。");return;}
        if(reply.Outcome==OrdinaryQuest294Outcome.Committed)
        {
            if(reply.Code!=""||reply.ReceiptSha256 is not {Length:64}||reply.ActorRevision!=attempted.Command.ActorRevision+1||
                reply.PlayerRevision!=attempted.Command.PlayerRevision+1)return;
        }
        else if(reply.Outcome!=OrdinaryQuest294Outcome.NotCommitted||reply.Code.Length==0||reply.ReceiptSha256 is not null||reply.ActorRevision!=0||reply.PlayerRevision!=0)return;
        _quest294Mutation=null;_quest294Unknown=false;_quest294State=null;
        _ui.SetStatus(reply.Outcome==OrdinaryQuest294Outcome.Committed?"294操作已持久确认。":"294未执行："+reply.Code,reply.Outcome!=OrdinaryQuest294Outcome.Committed);
        // Commit safety ownership survives UI closure, but display ownership does not.
        if(_ui.CombatTestNavigationRevision==w.UiRevision)ReadQuest294();
    }
}
