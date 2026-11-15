using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryQuest295State? _quest295State;
    private OrdinaryQuest295WireCommand? _quest295Mutation;
    private string _quest295MutationAccount="";
    private bool _quest295Unknown;
    private long _quest295Epoch;
    private sealed record Quest295Wire(string Id,ushort Opcode,long Connection,long Authentication,long Epoch,uint Character,int Generation,long Started,long UiRevision);
    private Quest295Wire? _quest295Wire;
    private Task? _quest295Send;
    private Func<bool>? _quest295ReadCurrent;
    private bool Quest295Current(Quest295Wire w)=>w.Connection==_connectionGeneration&&w.Authentication==_authenticationGeneration&&
        w.Epoch==_quest295Epoch&&w.Character==_selected&&_cachedBusinessState?.Generation==w.Generation&&_authenticated&&!_leaving;
    private void OpenQuest295(OrdinaryQuest294State state)
    {
        if(!ReferenceEquals(state,_quest294State)||state.CompletionSha256 is null||!Quest283SessionOwner)return;
        ReadQuest295();
    }
    private void ReadQuest295()
    {
        if(!Quest283SessionOwner||_quest295Wire is not null||_pending.Count>=32)return;
        SendQuest295(OrdinaryQuest295Op.Read,new OrdinaryQuest295ReadRequest{RequestId=Guid.NewGuid().ToString("N")});
    }
    private void CommitQuest295()
    {
        if(!Quest283Owner||_quest295Wire is not null||_pending.Count>=32||Quest283ForeignBusy||_pendingStarterStory is not null||
            _pendingAdventureMovement is not null||_adventureMovement is not {Saved:true,Moving:false})return;
        if(_quest295Mutation is { } old)
        {
            if(!_quest295Unknown||_quest295MutationAccount!=_adventureAccount||old.Command.CharacterId!=_selected||
                old.Command.Generation!=_cachedBusinessState?.Generation)return;
            SendQuest295(OrdinaryQuest295Op.Commit,old with{RequestId=Guid.NewGuid().ToString("N")});return;
        }
        if(_quest295State is not {Saved:true,Identity:not null,Completion294Sha256:not null,CompletionSha256:null} state||
            state.CharacterId!=_selected||state.Generation!=_cachedBusinessState?.Generation)return;
        var action=state.AcceptanceSha256 is null?OrdinaryQuest295Action.Accept:OrdinaryQuest295Action.Finish;
        var command=new OrdinaryQuest295Command(Guid.NewGuid().ToString("N"),state.CharacterId,state.Generation,state.ActorRevision,
            state.PlayerRevision,state.Identity,state.Completion294Sha256,state.AcceptanceSha256);
        _quest295Mutation=new(){Action=action,Command=command,RequestId=Guid.NewGuid().ToString("N")};
        _quest295MutationAccount=_adventureAccount;
        SendQuest295(OrdinaryQuest295Op.Commit,_quest295Mutation);
        if(!_quest295Unknown)_quest295Mutation=null; // preflight did not attempt a send
    }
    private void SendQuest295(ushort opcode,Versioned request)
    {
        if(!_connection.Connected||!Quest283SessionOwner||_pending.Count>=32)return;
        if(opcode==OrdinaryQuest295Op.Read)
        {
            if(_adventureMovement is not { } captured)return;
            var path=_pathClient;long input=path?.LastInputSequence??0;
            var map=_adventure.Map;long adventure=_adventureEpoch;string? mapEpoch=_travelState?.MapEpoch;
            _quest295ReadCurrent=()=>_pendingAdventureMovement is null&&
                (!PathOwnsInput||ReferenceEquals(path,_pathClient)&&path is not null&&NpcFacingPathIsConfirmedIdle(path,captured,input))&&
                adventure==_adventureEpoch&&ReferenceEquals(map,_adventure.Map)&&_travelState?.MapEpoch==mapEpoch&&
                _adventureMovement is { } latest&&latest.Session==captured.Session&&latest.GsMap==captured.GsMap&&
                latest.ClientMap==captured.ClientMap&&latest.PositionRevision==captured.PositionRevision&&latest.Moving==captured.Moving;
        }
        var w=new Quest295Wire(request.RequestId,opcode,_connectionGeneration,_authenticationGeneration,_quest295Epoch,_selected,
            _cachedBusinessState!.Generation,Environment.TickCount64,_ui.CombatTestNavigationRevision);
        _quest295Wire=w;_pending.Add(w.Id,new(opcode,w.Connection,w.Authentication,w.Character));
        if(opcode==OrdinaryQuest295Op.Commit){_quest295Unknown=true;_ui.SetStatus("295操作已尝试发送，等待精确持久回执；关闭不会取消。",false);}
        try{_quest295Send=_connection.SendAsync(opcode,request);_=_quest295Send.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}
        catch(Exception){RetireQuest295Wire();}
    }
    private void RetireQuest295Wire()
    {if(_quest295Wire is { } w)_pending.Remove(w.Id);_quest295ReadCurrent=null;_quest295Wire=null;_quest295Send=null;}
    private void RetireQuest295()
    {
        ++_quest295Epoch;RetireQuest295NpcRead();RetireQuest295Wire();_quest295State=null;_ui?.RetireQuest295Ui();
        if(_quest295Mutation is not null)_quest295Unknown=true;
    }
    private void ProcessQuest295()
    {
        if(_quest295Wire is not { } w)return;
        if(!Quest295Current(w)){RetireQuest295();return;}
        if(w.Opcode==OrdinaryQuest295Op.Read&&(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest295NpcReadCurrent(w)||_quest295ReadCurrent?.Invoke()!=true))
        {RetireQuest295NpcRead();RetireQuest295Wire();return;}
        if(_quest295Send?.IsFaulted==true||_quest295Send?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
        {RetireQuest295Wire();if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest295("请求结果未确认；不会自动重试。");}
    }
    private void ShowQuest295(string notice)
    {
        if(_quest295State is { } state&&state.CharacterId==_selected&&state.Generation==_cachedBusinessState?.Generation)
            _ui.ShowQuest295(state,_quest295Unknown,ReadQuest295,CommitQuest295,notice);
    }
    private void HandleQuest295State(Packet packet)
    {
        if(_quest295Wire is not {Opcode:OrdinaryQuest295Op.Read} w||!Quest295Current(w))return;
        if(_ui.CombatTestNavigationRevision!=w.UiRevision||!Quest295NpcReadCurrent(w)||_quest295ReadCurrent?.Invoke()!=true){RetireQuest295NpcRead();RetireQuest295Wire();return;}
        OrdinaryQuest295State state;
        try{state=packet.Json<OrdinaryQuest295State>();}catch(JsonException){return;}
        if(state.Version!=1||state.RequestId!=w.Id||state.Code is null)return;
        RetireQuest295Wire();
        if(state.CharacterId!=w.Character||state.Generation!=w.Generation||state.Identity is not {Version:1,Policy:"NEW-ordinary-quest293-fresh-v1",SourceSha256:"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"}||state.ActorRevision<1||state.PlayerRevision<1)
        {_ui.SetStatus("295暂不可用："+state.Code,true);return;}
        _quest295State=state;ShowQuest295("上次服务端确认记录；现场资格仍需点击时重新核验。");
    }
    private void HandleQuest295Reply(Packet packet)
    {
        if(_quest295Wire is not {Opcode:OrdinaryQuest295Op.Commit} w||!Quest295Current(w)||_quest295Mutation is not { } attempted)return;
        OrdinaryQuest295WireReply wire;
        try{wire=packet.Json<OrdinaryQuest295WireReply>();}catch(JsonException){return;}
        var reply=wire.Reply;
        if(wire.Version!=1||wire.RequestId!=w.Id||reply is null||reply.Request!=attempted.Command||reply.Action!=attempted.Action||reply.Code is null)return;
        RetireQuest295Wire();
        if(reply.Outcome==OrdinaryQuest295Outcome.OutcomeUnknown){if(_ui.CombatTestNavigationRevision==w.UiRevision)ShowQuest295("服务端结果未确认；保留原操作标识。");return;}
        if(reply.Outcome==OrdinaryQuest295Outcome.Committed)
        {
            if(reply.Code!=""||reply.ReceiptSha256 is not {Length:64}||reply.ActorRevision!=attempted.Command.ActorRevision+1||
                reply.PlayerRevision!=attempted.Command.PlayerRevision+1)return;
        }
        else if(reply.Outcome!=OrdinaryQuest295Outcome.NotCommitted||reply.Code.Length==0||reply.ReceiptSha256 is not null||reply.ActorRevision!=0||reply.PlayerRevision!=0)return;
        _quest295Mutation=null;_quest295Unknown=false;_quest295State=null;
        _ui.SetStatus(reply.Outcome==OrdinaryQuest295Outcome.Committed?"295操作已持久确认。":"295未执行："+reply.Code,reply.Outcome!=OrdinaryQuest295Outcome.Committed);
        // Commit safety ownership survives UI closure, but display ownership does not.
        if(_ui.CombatTestNavigationRevision==w.UiRevision)ReadQuest295();
    }
}
