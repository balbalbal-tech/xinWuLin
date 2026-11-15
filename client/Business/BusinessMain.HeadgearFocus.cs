using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private readonly HeadgearFocusAttempt _headgearAttempt=new();
    private OrdinaryHeadgearFocusView? _headgearView;
    private sealed record HeadgearWire(string Account,string Id,ushort Opcode,long Connection,long Authentication,uint Character,int Generation,long Started,long Ui);
    private HeadgearWire? _headgearWire;
    private Task? _headgearSend;
    private bool HeadgearOwner=>LegacyGameplayEnabled&&_authenticated&&!_leaving&&_selected!=0&&_cachedBusinessState is{Generation:>0};
    private bool HeadgearCurrent(HeadgearWire w)=>HeadgearOwner&&w.Account==_adventureAccount&&w.Connection==_connectionGeneration&&w.Authentication==_authenticationGeneration&&w.Character==_selected&&w.Generation==_cachedBusinessState!.Generation;
    private void OpenHeadgearFocus(StarterStoryInventoryContext context,StarterStoryItemState item)
    {
        if(!CanSendStarterStory(StarterStoryOp.StateRequest)||_starterStoryView!="inventory"||!ReferenceEquals(context,_starterStoryReply?.InventoryContext)||
           _starterStoryReply?.State?.Items.Contains(item)!=true||context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        ReadHeadgearFocus();
    }
    private void ReadHeadgearFocus()
    {
        if(!HeadgearOwner||_headgearWire is not null)return;
        SendHeadgearFocus(OrdinaryHeadgearFocusOp.Read,new OrdinaryHeadgearFocusReadRequest{RequestId=Guid.NewGuid().ToString("N")});
    }
    private void ChangeHeadgearFocus()
    {
        if(!HeadgearOwner||_headgearWire is not null||_pendingStarterStory is not null||_pendingAdventureMovement is not null||_adventureMovement is not{Saved:true,Moving:false})return;
        if(_headgearAttempt.Command is null)
        {
            if(_headgearView is not{} state||state.CharacterId!=_selected||state.Generation!=_cachedBusinessState!.Generation||!_headgearAttempt.Prepare(_adventureAccount,state,!state.Equipped))return;
        }
        if(!_headgearAttempt.Owns(_adventureAccount,_selected,_cachedBusinessState!.Generation))return;
        SendHeadgearFocus(OrdinaryHeadgearFocusOp.Change,new OrdinaryHeadgearFocusChangeRequest{RequestId=Guid.NewGuid().ToString("N"),Command=_headgearAttempt.Command!});
    }
    private void SendHeadgearFocus(ushort opcode,Versioned request)
    {
        if(!HeadgearOwner||!_connection.Connected||_pending.Count>=32||_headgearWire is not null)return;
        var w=new HeadgearWire(_adventureAccount,request.RequestId,opcode,_connectionGeneration,_authenticationGeneration,_selected,_cachedBusinessState!.Generation,Environment.TickCount64,_ui.CombatTestNavigationRevision);
        _headgearWire=w;_pending.Add(w.Id,new(opcode,w.Connection,w.Authentication,w.Character));
        try{_headgearSend=_connection.SendAsync(opcode,request);_=_headgearSend.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);}
        catch(Exception){RetireHeadgearWire();}
    }
    private void RetireHeadgearWire(){if(_headgearWire is{} w)_pending.Remove(w.Id);if(_headgearSend?.IsFaulted==true)_=_headgearSend.Exception;_headgearWire=null;_headgearSend=null;}
    private void RetireHeadgearFocus(){RetireHeadgearWire();_headgearView=null;_headgearAttempt.Retire();_ui?.RetireHeadgearFocusUi();}
    private void ProcessHeadgearFocus()
    {
        if(_headgearWire is not{} w)return;
        if(!HeadgearCurrent(w)){RetireHeadgearFocus();return;}
        if(_headgearSend?.IsFaulted==true||_headgearSend?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
        {RetireHeadgearWire();if(w.Ui==_ui.CombatTestNavigationRevision)ShowHeadgearFocus("结果未确认；关闭不取消，只能核对原操作。");}
    }
    private void ShowHeadgearFocus(string notice)
    {
        if(_headgearView is{} s&&HeadgearOwner&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState!.Generation)
            _ui.ShowHeadgearFocus(s,_headgearAttempt.Owns(_adventureAccount,_selected,s.Generation),ReadHeadgearFocus,ChangeHeadgearFocus,notice);
    }
    private void HandleHeadgearFocusState(Packet packet)
    {
        if(_headgearWire is not{Opcode:OrdinaryHeadgearFocusOp.Read} w||!HeadgearCurrent(w))return;
        OrdinaryHeadgearFocusWireState reply;
        try{reply=packet.Json<OrdinaryHeadgearFocusWireState>();}catch(JsonException){return;}
        if(reply.Version==1&&reply.RequestId==w.Id&&reply.State is{CharacterId:0,Code.Length:>0})
        {RetireHeadgearWire();if(w.Ui==_ui.CombatTestNavigationRevision)_ui.SetStatus("头饰状态不可用："+reply.State.Code,true);return;}
        if(reply.Version!=1||reply.RequestId!=w.Id||!HeadgearFocusAttempt.Valid(reply.State)||reply.State.CharacterId!=w.Character||reply.State.Generation!=w.Generation)return;
        RetireHeadgearWire();if(w.Ui!=_ui.CombatTestNavigationRevision)return;
        _headgearView=reply.State;ShowHeadgearFocus("上次服务端确认状态；资格在实际请求时重新检查。");
    }
    private void HandleHeadgearFocusReply(Packet packet)
    {
        if(_headgearWire is not{Opcode:OrdinaryHeadgearFocusOp.Change} w||!HeadgearCurrent(w))return;
        OrdinaryHeadgearFocusWireReply wire;
        try{wire=packet.Json<OrdinaryHeadgearFocusWireReply>();}catch(JsonException){return;}
        if(wire.Version!=1||wire.RequestId!=w.Id||wire.Reply is not{} reply||reply.Request!=_headgearAttempt.Command||!HeadgearFocusAttempt.Valid(reply.State))return;
        bool settled=_headgearAttempt.Settle(_adventureAccount,reply);RetireHeadgearWire();
        if(reply.State.CharacterId!=w.Character||reply.State.Generation!=w.Generation||w.Ui!=_ui.CombatTestNavigationRevision)return;
        _headgearView=reply.State;ShowHeadgearFocus(settled?(reply.Outcome==OrdinaryHeadgearFocusOutcome.Committed?"原操作已持久确认；下方为当前状态。":"原操作未执行："+reply.Code):"结果未确认；保留原操作标识。");
    }
}
