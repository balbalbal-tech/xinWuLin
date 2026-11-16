using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private OrdinaryCraftingState? _ordinaryCraftingState;
    private CraftingPending? _pendingOrdinaryCrafting;
    private ulong _craftingNextRefresh;
    private bool _craftingConfirmed, _craftingUnavailable;
    private string _craftingNotice = "";
    private sealed record CraftingPending(string Id, ushort Opcode, long Connection, long Authentication, uint Character, int Generation, Versioned Request, ulong Sent);
    internal Action<OrdinaryCraftingReply>? OrdinaryCraftingObservedForQa { get; set; }
    private static bool IsOrdinaryCraftingRequest(ushort op) => op is OrdinaryCraftingOp.StateRequest or OrdinaryCraftingOp.Start or OrdinaryCraftingOp.Cancel or OrdinaryRestOp.Start or OrdinaryRestOp.Cancel;
    private void InitializeOrdinaryCrafting()
    {
        _ui.OrdinaryCraftingOpenRequested += OpenOrdinaryCrafting;
        _ui.OrdinaryCraftingProductRequested += OpenOrdinaryCraftingProduct;
        _ui.OrdinaryCraftingStartRequested += ()=>{StopRestThenCraft("改为手动制作，原后续意图已撤销");StartOrdinaryCraftingSelection();};
        _ui.OrdinaryCraftingCancelRequested += CancelOrdinaryCraftingSelection;
        _ui.OrdinaryRestStartRequested+=()=>{StopRestThenCraft("改为单独休息，未发制作已撤销");SendOrdinaryCrafting(OrdinaryRestOp.Start);};
        _ui.OrdinaryRestCancelRequested+=()=>{StopRestThenCraft("已选择取消休息；未发制作已撤销");SendOrdinaryCrafting(OrdinaryRestOp.Cancel);};
        _ui.OrdinaryRestRetryRequested+=()=>{StopRestThenCraft("只核对原休息请求；后续制作已撤销，不自动恢复");RetryOrdinaryRest();};
        _ui.OrdinaryRestCraftRequested+=StartRestThenOneCraft;
        _ui.OrdinaryRestCraftStopRequested+=()=>{StopRestThenCraft("只撤销未发制作；已发休息仍由服务器处理");RefreshOrdinaryCrafting();};
    }
    private bool CraftingOwner => QuanzhouGameplayReady && OrdinaryGrowthOwnerCurrent && _inAdventure && _ui.Page == "adventure";
    private bool CraftingCurrent(CraftingPending p) => CraftingOwner && p.Connection == _connectionGeneration && p.Authentication == _authenticationGeneration && p.Character == _selected && p.Generation == _cachedBusinessState?.Generation;
    private bool CraftingFresh => _craftingConfirmed && _ordinaryCraftingState is {} s && s.CharacterId == _selected && s.Generation == _cachedBusinessState?.Generation && s.ActorRevision >= _ordinaryGrowthActorRevision && s.PlayerRevision >= _ordinaryGrowthPlayerRevision;
    private OrdinaryCraftingState? SelectedCraftingState => OrdinaryCraftingDefinitions.Select(_ordinaryCraftingState,_ui.OrdinaryCraftingRecipeId);
    private void RetireOrdinaryCrafting()
    {
        StopRestThenCraft("角色或连接已退休；未发制作已撤销");
        _craftingQueue.Reset(); _craftingQueueOwner=null;
        if (_pendingOrdinaryCrafting is {} p) _pending.Remove(p.Id);
        _pendingOrdinaryCrafting = null; _ordinaryCraftingState = null; _craftingNextRefresh = 0; _craftingNotice = ""; _craftingConfirmed = false; _craftingUnavailable=false;
        _ui?.ResetOrdinaryCrafting();
    }
    private void OpenOrdinaryCrafting()=>OpenOrdinaryCraftingAtRecipe(1);
    private void OpenOrdinaryCraftingAtRecipe(int recipeId)
    {
        if (!CraftingOwner || recipeId is not (1 or 2)) return;
        if (_ui.OrdinaryCraftingOpen) { _ui.CloseModal(); return; }
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;uint character=_selected;int? generation=_cachedBusinessState?.Generation;
        bool Current()=>CraftingOwner&&ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&character==_selected&&generation==_cachedBusinessState?.Generation;
        CloseStarterStory(); if(!Current())return;CloseCombatSkills();if(!Current())return;CloseActiveSkills();if(!Current())return;
        _ui.OpenOrdinaryCrafting(recipeId);if(!Current()||!_ui.OrdinaryCraftingOpen||_ui.OrdinaryCraftingRecipeId!=recipeId)return; _craftingNextRefresh = 0;
        SendOrdinaryCrafting(OrdinaryCraftingOp.StateRequest); RefreshOrdinaryCrafting();
    }
    private bool OrdinaryCraftingInput(InputEvent input)
    {
        if (!CraftingOwner || _ui.TextFocused || input is not InputEventKey {Pressed:true,Echo:false} key  ) return false;
        if(key.Keycode == Key.Escape && _ui.OrdinaryCraftingOpen) { _ui.CloseModal(); GetViewport().SetInputAsHandled(); return true; }
        if(key.Keycode != Key.F5) return false;
        OpenOrdinaryCrafting(); GetViewport().SetInputAsHandled(); return true;
    }
    private void SendOrdinaryCrafting(ushort op)
    {
        if(LoafBlocksItemOpcode(op))return;
        if (!LegacyGameplayEnabled) return;
        if (_restMutation.Blocked && op!=OrdinaryCraftingOp.StateRequest) return;
        bool queuedStart=op==OrdinaryCraftingOp.Start && _craftingQueue.Active;
        CheckOrdinaryCraftingQueueOwner();
        if (queuedStart && !_craftingQueue.Active) return;
        if (!CraftingOwner || _pendingOrdinaryCrafting is not null || _pending.Count >= 32) return;
        if (!_connection.Connected) { ConnectionLost(); return; }
        if (op != OrdinaryCraftingOp.StateRequest && (!CraftingFresh || _ordinaryCraftingState is null)) return;
        if (op == OrdinaryCraftingOp.Start && (SelectedCraftingState?.CanStart != true || _pendingStarterStory is not null || _pendingStarterTraining is not null || _pendingNoviceHunting is not null || _pendingOrdinaryGrowth is not null || _pendingAdventureMovement is not null || _adventureMovement is not {Moving:false,Saved:true})) return;
        if (op == OrdinaryCraftingOp.Cancel && _ordinaryCraftingState?.Pending is null) return;
        if(op is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel)
        {
            if(_craftingQueue.Active||_ordinaryCraftingState?.Pending is not null)return;
            if(op==OrdinaryRestOp.Start&&(_ordinaryCraftingState?.Rest?.CanStart!=true||_pendingStarterStory is not null||_pendingStarterTraining is not null||_pendingNoviceHunting is not null||_pendingOrdinaryGrowth is not null||_pendingAdventureMovement is not null||_adventureMovement is not {Moving:false,Saved:true}))return;
            if(op==OrdinaryRestOp.Cancel&&_ordinaryCraftingState?.Rest?.CanCancel!=true)return;
        }
        var s = op == OrdinaryCraftingOp.Start ? SelectedCraftingState : _ordinaryCraftingState; string id = Guid.NewGuid().ToString("N");
        Versioned request = op == OrdinaryCraftingOp.StateRequest ? new EmptyRequest {RequestId=id} : op == OrdinaryCraftingOp.Start ?
            new OrdinaryCraftingStartRequest {RequestId=id,Generation=s!.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,RecipeId=s.Recipe.Id} :
            op==OrdinaryRestOp.Start?new OrdinaryRestStartRequest {RequestId=id,Generation=s!.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision}:
            op==OrdinaryRestOp.Cancel?new OrdinaryRestCancelRequest {RequestId=id,Generation=s!.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,RestRequestId=s.Rest!.Pending!.RequestId}:
            new OrdinaryCraftingCancelRequest {RequestId=id,Generation=s!.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,CraftRequestId=s.Pending!.CraftRequestId};
        if (op == OrdinaryCraftingOp.Start && _craftingQueue.Active && !_craftingQueue.Submitted(id,s!,Time.GetTicksMsec())) return;
        if((op is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel) && !_restMutation.Begin(_adventureAccount,_selected,op,(OrdinaryCraftingCommand)request))return;
        _pendingOrdinaryCrafting = new(id,op,_connectionGeneration,_authenticationGeneration,_selected,_cachedBusinessState!.Generation,request,Time.GetTicksMsec());
        _pending.Add(id,new(op,_connectionGeneration,_authenticationGeneration,_selected));
        var pending=_pendingOrdinaryCrafting;var connection=_connection;
        int wireGeneration=connection.CaptureReceiveLease().Generation;
        _craftingNotice = "等待服务器确认…"; RefreshOrdinaryCrafting();
        // Rendering can synchronously retire an owner/panel or replace pending work.
        // Never send a retired command, or reread a newer pending as this rest request.
        if(LoafBlocksItemOpcode(op)||pending is null||!ReferenceEquals(pending,_pendingOrdinaryCrafting)||!ReferenceEquals(connection,_connection)||
            !connection.Connected||connection.CaptureReceiveLease().Generation!=wireGeneration||!CraftingCurrent(pending)||
            !Match(id,op,out var requestOwner)||requestOwner.Character!=pending.Character)return;
        if(op is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel)SendRestWire(pending);else _ = connection.SendAsync(op,request);
    }
    private void HandleOrdinaryCraftingPacket(Packet packet)
    {
        if (!CraftingOwner || !OrdinaryCraftingEnvelope.TryReply(packet,out var reply)) return;
        bool changed = packet.Opcode == OrdinaryCraftingOp.Changed; var pending = _pendingOrdinaryCrafting;
        if (!changed && (pending is null || !CraftingCurrent(pending) || pending.Id != reply.RequestId || pending.Opcode != reply.RequestOpcode || !Match(reply.RequestId,reply.RequestOpcode,out _))) return;
        var s = reply.State;
        if (s is not null && (s.CharacterId != _selected || s.Generation != _cachedBusinessState?.Generation)) return;
        if (s is {} same && _ordinaryCraftingState is {} prior && same.ActorRevision == prior.ActorRevision && same.PlayerRevision == prior.PlayerRevision &&
            (same.Adopted != prior.Adopted || same.Stamina != prior.Stamina || same.ReservedStamina != prior.ReservedStamina || same.Pending != prior.Pending || same.LastReceipt != prior.LastReceipt || same.Recipe != prior.Recipe || !OrdinaryRestDefinitions.SameDurableState(same.Rest,prior.Rest))) return;
        if(_restCraftIntent.Active&&(!reply.Saved||!reply.Accepted))
            StopRestThenCraft("服务器结果或保存未确认；未发制作已撤销，已发休息不因此取消");
        if(!changed&&(pending!.Opcode is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel))
        {
            bool settled=_restMutation.Settle(reply,_adventureAccount,_selected,_cachedBusinessState!.Generation);
            if(!settled){_pending.Remove(reply.RequestId);_pendingOrdinaryCrafting=null;_craftingConfirmed=false;_craftingNotice="休息结果未确认，请原请求重试";RefreshOrdinaryCrafting();return;}
        }
        if (!changed) { _pending.Remove(reply.RequestId); _pendingOrdinaryCrafting = null; }
        bool fresh = s is not null && s.ActorRevision >= _ordinaryGrowthActorRevision && s.PlayerRevision >= _ordinaryGrowthPlayerRevision &&
            (_ordinaryCraftingState is not {} old || s.ActorRevision >= old.ActorRevision && s.PlayerRevision >= old.PlayerRevision);
        if (fresh) { _ordinaryCraftingState = s; _craftingConfirmed = reply.Saved; }
        _craftingUnavailable=reply.Code=="craft_not_enabled";
        _craftingNextRefresh = Time.GetTicksMsec() + (fresh ? 1000UL : 250UL);
        _craftingNotice = _craftingUnavailable ? "普通制造尚未开放" : !fresh ? "状态已变化，正在同步…" : !reply.Saved ? "保存待确认" : !reply.Accepted ? CraftingNotice(reply.Code) :
            s!.Pending is not null ? "正在制造…" : s.LastReceipt is {Status:"completed"} ? "上次已确认"+OrdinaryCraftingDefinitions.Recipe(s.LastReceipt.RecipeId).Name+"制造完成；当前持有请核对行囊" : s.LastReceipt is {Status:"cancelled"} ? "已取消制造" : "";
        CheckOrdinaryCraftingQueueOwner();
        if (_craftingQueue.Active) _craftingQueue.Observe(fresh?OrdinaryCraftingDefinitions.Select(s,_craftingQueue.RecipeId):null,reply.Accepted,reply.Saved,Time.GetTicksMsec(),!reply.WasReplay);
        OrdinaryCraftingObservedForQa?.Invoke(reply); RefreshOrdinaryCrafting();
        if (fresh && s!.LastReceipt is {Status:"completed"}) InvalidateOrdinaryGrowthConditions();
    }
    private void RefreshOrdinaryCrafting()
    {
        _ui.ObserveLifeSkillJournal(_cachedBusinessState, CraftingOwner && _cachedBusinessState is {} actor &&
            actor.Revision >= _ordinaryGrowthActorRevision && (_ordinaryCraftingState is not {} craft || actor.Revision >= craft.ActorRevision), CraftingFresh && _ordinaryCraftingState is {Adopted:true});
        _ui.ObserveOrdinaryCraftingQueue(_craftingQueue.Active,_craftingQueue.Completed,_craftingQueue.Requested,_craftingQueue.Status,_craftingQueue.RecipeId);
        _ui.ShowOrdinaryCrafting(SelectedCraftingState,_pendingOrdinaryCrafting is not null||_restMutation.Blocked,CraftingFresh,_craftingNotice);
        _ui.ShowOrdinaryRest(_ordinaryCraftingState?.Rest,CraftingFresh,_pendingOrdinaryCrafting is not null,_craftingQueue.Active,_restMutation.Blocked,RestRetryAvailable);
        _ui.ShowRestCraftIntent(CanPlanRestCraft,_restCraftIntent.Active,_restCraftIntent.Status);
        _ui.ObserveCraftProductHistory(_craftingQueue.ConfirmedProducts.Count,CraftProductSelectionReady()&&CraftProductBatchOwnerCurrent(_craftingQueueOwner));
        _ui.RetireInvalidCraftProductChoices();
    }
    private void ProcessOrdinaryCrafting()
    {
        ProcessOrdinaryRestCreation();
        ProcessRestThenCraft(Time.GetTicksMsec());
        CheckOrdinaryCraftingQueueOwner();
        if (!LegacyGameplayEnabled) return;
        if (!CraftingOwner) return;
        if (_craftingUnavailable) { RefreshOrdinaryCrafting(); return; }
        ulong now = Time.GetTicksMsec();
        ProcessOrdinaryCraftingQueue(now);
        if (_pendingOrdinaryCrafting is {} p)
        {
            if (!CraftingCurrent(p)) { RetireOrdinaryCrafting(); return; }
            if(p.Opcode is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel)
            {
                if(_restSendTask?.IsFaulted==true||_restSendTask?.IsCanceled==true||now-p.Sent>=4000)RetireRestWire(p);
            }
            else if (now - p.Sent >= 4000 && _connection.Connected && !LoafBlocksItemOpcode(p.Opcode)) { _pendingOrdinaryCrafting = p with {Sent=now}; _ = _connection.SendAsync(p.Opcode,p.Request); }
        }
        else if ((_ui.OrdinaryCraftingOpen && (!CraftingFresh || SelectedCraftingState is {CanStart:false,Pending:null}) || _ordinaryCraftingState?.Pending is {} timer && timer.DueUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || _ordinaryCraftingState?.Rest?.Pending is not null) && now >= _craftingNextRefresh)
            SendOrdinaryCrafting(OrdinaryCraftingOp.StateRequest);
        RefreshOrdinaryCrafting();
    }
    private bool OrdinaryCraftingActionMatches(ActionResult r) => _pendingOrdinaryCrafting is {} p && CraftingCurrent(p) && p.Id == r.RequestId && p.Opcode == r.RequestOpcode;
    private void OrdinaryCraftingActionFailure(ActionResult r)
    {
        if (!IsOrdinaryCraftingRequest(r.RequestOpcode) || !OrdinaryCraftingActionMatches(r)) return;
        if(r.RequestOpcode is OrdinaryRestOp.Start or OrdinaryRestOp.Cancel)
        { RetireRestWire(_pendingOrdinaryCrafting!);return; }
        StopOrdinaryCraftingQueue("请求失败，后续已停止");
        _pendingOrdinaryCrafting = null; _craftingConfirmed = false; _craftingNextRefresh = Time.GetTicksMsec()+1000; _craftingNotice = CraftingNotice(r.Error); RefreshOrdinaryCrafting();
    }
    private static string CraftingNotice(string code) => code=="craft_not_enabled" ? "普通制造尚未开放" : code.Contains("history_capacity") ? "制造记录已达当前上限" : code=="craft_pending" ? "正在制造，请完成或取消" : code.Contains("stamina") ? "精力不足" : code.Contains("recipe") || code.Contains("skill") ? "尚未学会家传技艺与窝头配方" : code.Contains("bag") || code.Contains("weight") || code.Contains("inventory") ? "行囊空间或负重不足" : code.Contains("movement") ? "请先停止行走" : code.Contains("stale") ? "状态已变化，正在同步…" : "制造条件待确认："+code;
}
