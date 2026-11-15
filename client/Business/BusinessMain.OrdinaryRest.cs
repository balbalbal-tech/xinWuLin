using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private Task? _restSendTask;
    private readonly OrdinaryRestMutationAttempt _restMutation=new();
    private bool RestRetryAvailable=>CraftingOwner&&_connection.Connected&&_pendingOrdinaryCrafting is null&&_pending.Count<32&&
        _cachedBusinessState is{} current&&_restMutation.SameOwner(_adventureAccount,_selected,current.Generation);
    private void RetryOrdinaryRest()
    {
        if(OrdinaryLoafDiscardBlocksWrites||!RestRetryAvailable||_restMutation.Request is not{} request)return;
        ushort op=_restMutation.Opcode;string id=request.RequestId;
        if(_pending.ContainsKey(id))return;
        _pendingOrdinaryCrafting=new(id,op,_connectionGeneration,_authenticationGeneration,_selected,request.Generation,request,Time.GetTicksMsec());
        _pending.Add(id,new(op,_connectionGeneration,_authenticationGeneration,_selected));
        var pending=_pendingOrdinaryCrafting;var transport=_connection;
        int receiveGeneration=transport.CaptureReceiveLease().Generation;
        var tracked=_pending[id];
        _craftingNotice="正在重试原休息请求，不创建新请求…";RefreshOrdinaryCrafting();
        // Refresh may retire this owner or install a different pending request.
        // Only the captured original command can cross this explicit retry boundary.
        if(pending is null||!ReferenceEquals(pending,_pendingOrdinaryCrafting)||!ReferenceEquals(transport,_connection)||
            !transport.Connected||transport.CaptureReceiveLease().Generation!=receiveGeneration||!CraftingCurrent(pending)||
            !_pending.TryGetValue(id,out var current)||!ReferenceEquals(current,tracked)||
            !Match(id,op,out var matched)||!ReferenceEquals(matched,tracked)||matched.Character!=pending.Character)return;
        SendRestWire(pending);
    }
    private void SendRestWire(CraftingPending pending)
    {
        if(LoafBlocksItemOpcode(pending.Opcode))return;
        _restSendTask=null;
        try
        {
            _restSendTask=_connection.SendAsync(pending.Opcode,pending.Request);
            _=_restSendTask.ContinueWith(t=>{_=t.Exception;},TaskContinuationOptions.OnlyOnFaulted);
        }
        catch(Exception){RetireRestWire(pending);}
    }
    private void RetireRestWire(CraftingPending pending)
    {
        if(!ReferenceEquals(_pendingOrdinaryCrafting,pending))return;
        if(_restSendTask?.IsFaulted==true)_=_restSendTask.Exception;
        _pending.Remove(pending.Id);_pendingOrdinaryCrafting=null;_restSendTask=null;
        _craftingConfirmed=false;_craftingNotice="休息结果未确认，请显式重试原请求";RefreshOrdinaryCrafting();
    }
}
