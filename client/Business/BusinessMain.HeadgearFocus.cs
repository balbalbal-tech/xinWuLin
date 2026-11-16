using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private readonly HeadgearFocusAttempt _headgearAttempt=new();
    private OrdinaryHeadgearFocusView? _headgearView;
    private sealed record HeadgearWire(string Account,string Id,ushort Opcode,long Connection,long Authentication,uint Character,int Generation,long Started,long Ui) { public object? Notice { get; set; } }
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
        if(LoafBlocksItemOpcode(opcode))return;
        if(!HeadgearOwner||!_connection.Connected||_pending.Count>=32||_headgearWire is not null)return;
        var w=new HeadgearWire(_adventureAccount,request.RequestId,opcode,_connectionGeneration,_authenticationGeneration,_selected,_cachedBusinessState!.Generation,Environment.TickCount64,_ui.CombatTestNavigationRevision);
        _headgearWire=w;_pending.Add(w.Id,new(opcode,w.Connection,w.Authentication,w.Character));
        try
        {
            _headgearSend=_connection.SendAsync(opcode,request);_=_headgearSend.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);
        }
        catch(Exception)
        {
            if(!ReferenceEquals(w,_headgearWire))return;
            RetireHeadgearWire();
            ShowHeadgearUnconfirmed(w);return;
        }
        if(ReferenceEquals(w,_headgearWire)&&HeadgearCurrent(w)&&w.Ui==_ui.CombatTestNavigationRevision)
            w.Notice=_ui.WriteOwnedAdventureNotice(opcode==OrdinaryHeadgearFocusOp.Read?"正在核对头饰状态；尚未确认结果。":"头饰穿脱请求已提交；等待服务器确认，关闭不取消。");
    }
    private void ShowHeadgearUnconfirmed(HeadgearWire w)
    {
        if(!HeadgearCurrent(w)||w.Ui!=_ui.CombatTestNavigationRevision||_headgearWire is not null)return;
        string notice=w.Opcode==OrdinaryHeadgearFocusOp.Read
            ?"本次只读核对未取得结果；未发送新的穿脱请求。"
            :"穿脱结果未确认；关闭不取消，只能核对原操作。";
        if(_headgearView is{} s&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState!.Generation)
        {if(FinishHeadgearNotice(w,notice))ShowHeadgearFocus(notice);}
        else if(w.Notice is{} token)_ui.ReplaceOwnedAdventureNotice(token,notice,()=>HeadgearCurrent(w)&&w.Ui==_ui.CombatTestNavigationRevision&&_headgearWire is null);
        else _ui.SetAdventureNotice(notice); // Synchronous send failure before a wait notice existed.
    }
    private bool FinishHeadgearNotice(HeadgearWire w,string notice)
    {
        bool Current()=>HeadgearCurrent(w)&&w.Ui==_ui.CombatTestNavigationRevision&&_headgearWire is null;
        if(!Current())return false;
        if(w.Notice is{} token)_ui.ReplaceOwnedAdventureNoticeNow(token,notice,Current);
        return Current(); // A synchronous notice callback must not transfer this reply to a new view.
    }
    private void RetireHeadgearWire(){if(_headgearWire is{} w)_pending.Remove(w.Id);if(_headgearSend?.IsFaulted==true)_=_headgearSend.Exception;_headgearWire=null;_headgearSend=null;}
    private void RetireHeadgearFocus(){RetireHeadgearWire();_headgearView=null;_headgearAttempt.Retire();_ui?.RetireHeadgearFocusUi();}
    private void ProcessHeadgearFocus()
    {
        if(_headgearWire is not{} w)return;
        if(!HeadgearCurrent(w)){RetireHeadgearFocus();return;}
        if(_headgearSend?.IsFaulted==true||_headgearSend?.IsCanceled==true||Environment.TickCount64-w.Started>=30000)
        {RetireHeadgearWire();ShowHeadgearUnconfirmed(w);}
    }
    private void ShowHeadgearFocus(string notice)
    {
        if(_headgearView is{} s&&HeadgearOwner&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState!.Generation)
            _ui.ShowHeadgearFocus(s,_headgearAttempt.Owns(_adventureAccount,_selected,s.Generation),ReadHeadgearFocus,ChangeHeadgearFocus,notice);
        else if(HeadgearOwner)_ui.SetAdventureNotice(notice);
    }
    private void HandleHeadgearFocusState(Packet packet)
    {
        if(_headgearWire is not{Opcode:OrdinaryHeadgearFocusOp.Read} w||!HeadgearCurrent(w))return;
        OrdinaryHeadgearFocusWireState reply;
        try{reply=packet.Json<OrdinaryHeadgearFocusWireState>();}catch(JsonException){return;}
        if(reply.Version==1&&reply.RequestId==w.Id&&reply.State is{CharacterId:0,Code.Length:>0})
        {RetireHeadgearWire();if(w.Ui==_ui.CombatTestNavigationRevision){if(!FinishHeadgearNotice(w,"头饰状态不可用："+HeadgearFocusReason(reply.State.Code)))return;_ui.SetStatus("头饰状态不可用："+HeadgearFocusReason(reply.State.Code),true);}return;}
        if(reply.Version!=1||reply.RequestId!=w.Id||!HeadgearFocusAttempt.Valid(reply.State)||reply.State.CharacterId!=w.Character||reply.State.Generation!=w.Generation)return;
        RetireHeadgearWire();if(w.Ui!=_ui.CombatTestNavigationRevision)return;
        if(!FinishHeadgearNotice(w,"头饰状态已核对；穿脱资格仍以实际请求确认。"))return;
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
        if(!FinishHeadgearNotice(w,settled?(reply.Outcome==OrdinaryHeadgearFocusOutcome.Committed?"头饰原操作已持久确认。":"头饰原操作未执行："+HeadgearFocusReason(reply.Code)):"头饰结果未确认；保留原操作标识。"))return;
        _headgearView=reply.State;ShowHeadgearFocus(settled?(reply.Outcome==OrdinaryHeadgearFocusOutcome.Committed?"原操作已持久确认；下方为当前状态。":"原操作未执行："+HeadgearFocusReason(reply.Code)):"结果未确认；保留原操作标识。");
    }
    // Explain only a reported server rejection; this is not an eligibility check or retry decision.
    private static string HeadgearFocusReason(string code)
    {
        string? detail=code switch
        {
            "headgear_disabled" => "当前服务未开放头饰查询或穿脱入口；不表示已持久装备效果被撤销",
            "headgear_fresh_character_required" or "headgear_owner_or_birth_required" => "需要当前角色对应的明确头饰出生授权，不能为旧角色补领",
            "headgear_ordinary_owner_required" => "当前普通角色会话不可用，请确认角色连接状态",
            "headgear_revision_stale" or "headgear_location_stale" => "角色版本或物品位置已变化，请重新读取头饰状态后再选择操作",
            "headgear_other_save_pending" => "其他操作尚未完成保存，请等待确认后重新读取",
            "headgear_pending_activity" => "角色当前状态或已有活动不允许穿脱，请先等待技能、制作、休息或成长操作确认",
            "headgear_item_not_eligible" => "物品身份、来源或所需等级未通过校验；不能仅据此确定是哪项条件",
            "headgear_bag_required" => "装备前头饰必须在行囊而非仓库；卸下时行囊须有空格，请核对当前位置和空格",
            "headgear_operation_conflict" => "原操作标识与已保存内容不一致，未提交新的穿脱操作",
            "headgear_history_full" or "headgear_revision_exhausted" or "headgear_snapshot_capacity" => "本次操作所需记录容量不足，重复请求不会增加容量",
            "headgear_clock_unsupported" => "服务器时间与已保存历史不一致，暂不能确认新的穿脱",
            _ => null
        };
        return detail is null ? code : detail+"（"+code+"）";
    }

}
