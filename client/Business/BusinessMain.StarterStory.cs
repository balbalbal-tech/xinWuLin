using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private StarterStoryReply? _starterStoryReply;
    private StarterStoryPending? _pendingStarterStory;
    private long _starterStoryEpoch;
    private string _starterStoryView = "", _starterNpcIntent = "", _starterPressedNpc = "";
    private readonly SourceClickGesture _starterNpcClick = new();
    private sealed record StarterStoryPending(string Id, ushort Opcode, long Epoch, uint Character, int Generation,
        string MovementSession, long PositionRevision, long Revision, string Token, string NpcKey, ulong Sent = 0, long ItemInstanceId = 0, int ItemGeneration = 0);
    internal Action<StarterStoryReply>? StarterStoryObservedForQa { get; set; }
    private static bool IsStarterStoryOpcode(ushort opcode) => opcode is >= StarterStoryOp.StateRequest and <= StarterStoryOp.Close or StarterStoryOp.TeacherOther or StarterStoryOp.TeamCreate or StarterStoryOp.TeamDisband or StarterStoryOp.UseHeadgear;
    private void InitializeStarterStory()
    {
        _ui.StarterJournalRequested += OpenTaskJournal;
        _ui.StarterJournalRefreshRequested += RefreshTaskJournal;
        _ui.StarterJournalTrackedTaskRequested += OpenTrackedTaskJournal;
        _ui.StarterJournalNavigateRequested += NavigateTaskJournal;
        _ui.StarterJournalNoviceTargetRequested += NavigateTaskJournalNoviceTarget;
        _ui.StarterJournalCraftingRequested += OpenTaskJournalCrafting;
        _ui.StarterJournalTalkRequested += TalkTaskJournal;
        _ui.StarterJournalMapRequested += PreviewTaskJournalContact;
        _ui.StarterJournalRewardRequested += LocateTaskJournalReward;
        _ui.StarterMenuJournalRequested += OpenTaskJournalFromMenu;
        _ui.StarterStoryInventoryRequested += OpenStarterInventory;
        _ui.StarterStoryCloseRequested += () => CloseStarterStory();
        _ui.StarterStoryTaskRequested += CommitStarterTask;
        _ui.StarterStoryEquipmentRequested += CommitStarterEquipment;
        _ui.StarterHeadgearRequested += CommitStarterHeadgear;
        _ui.HeadgearFocusRequested += OpenHeadgearFocus;
        _ui.StarterTeacherOtherRequested += CommitStarterTeacher;
        _ui.StarterTeamRequested += CommitStarterTeam;
    }
    private void RetireStarterStory()
    {
        RetireHeadgearFocus();CloseStarterStory(false); _starterStoryReply = null; _ui?.ResetStarterStoryUi();
    }
    private void CloseStarterStory(bool notify = true)
    {
        _hudJournalJump=null;_journalTalkOrigin=null;_ui?.SetJournalTalkReturn(null);
        if (!LegacyGameplayEnabled) return;
        CloseQuest283();
        if (notify) CancelNpcApproach();
        if (_starterStoryView.Length > 0 || _pendingStarterStory is not null) InvalidateOrdinaryGrowthConditions();
        string token = _starterStoryReply?.Menu?.Session ?? "";
        _craftProductIntent=null;_craftProductReturn=null;_journalRewardIntent=null;
        _starterStoryEpoch++;
        if (_pendingStarterStory is { } pending) _pending.Remove(pending.Id);
        _pendingStarterStory = null; _starterStoryView = _starterNpcIntent = _starterPressedNpc = ""; _starterNpcClick.Cancel();
        if (_starterStoryReply is { } held) _starterStoryReply = held with { Menu = null, InventoryContext = null };
        _ui?.CloseStarterStoryLocally(); _ui?.SetStarterStoryBusy(false);
        // Closing is deliberately untracked. Its reply can never acquire UI
        // ownership or retire the newer request opened immediately afterward.
        if (notify && token.Length > 0 && QuanzhouGameplayReady && _authenticated && _selected != 0 && _connection.Connected)
            _ = _connection.SendAsync(StarterStoryOp.Close, new StarterStoryCloseRequest { RequestId = Guid.NewGuid().ToString("N"), Session = token });
    }
    private bool CanSendStarterStory(ushort opcode) => !_combatTestMode && QuanzhouGameplayReady && _inAdventure && _authenticated && !_leaving && _selected != 0 && _ui.Page == "adventure" &&
        _cachedBusinessState?.CharacterId == _selected && _adventureMovement is { Moving: false, Saved: true } movement &&
        movement.CharacterGeneration == _cachedBusinessState.Generation && _pendingAdventureMovement is null && _pendingQuest283 is null && _pendingStarterStory is null && _pendingStarterTraining is null && _pendingNoviceHunting is null;
    private void TrackStarterStoryRequest(string id, ushort opcode, Versioned request, StarterStorySendFence? sendFence = null)
    {
        if (!IsStarterStoryOpcode(opcode)) return;
        _journalRewardIntent=null;
        var movement = _adventureMovement!;
        var equipment=request as StarterStoryEquipmentRequest;
        _pendingStarterStory = new(id, opcode, _starterStoryEpoch, _selected, _cachedBusinessState!.Generation, movement.Session,
            movement.PositionRevision, request is StarterStoryCommand command ? command.ExpectedRevision : request is StarterStoryOpenRequest open ? open.ExpectedRevision : request is StarterTownTeamRequest team ? team.ExpectedRevision : 0,
            request is StarterStoryCommand commandToken ? commandToken.Session : "", request is StarterStoryOpenRequest npc ? npc.NpcKey : _starterStoryReply?.Menu?.NpcKey ?? "", Time.GetTicksMsec(),equipment?.InstanceId??0,equipment?.ItemGeneration??0);
        // Capture this request before the first synchronous UI callback.
        if(sendFence is not null)sendFence.Pending=_pendingStarterStory;
        _ui.SetStarterStoryBusy(true);
    }
    private void RequestStarterStoryState() { if (CanSendStarterStory(StarterStoryOp.StateRequest)) Send(StarterStoryOp.StateRequest, new EmptyRequest()); }
    private void TalkToNearestStarterNpc()
    {
        var npc = _adventureWorld?.Npcs.Where(n => n.CanContact && n.InteractionImplemented)
            .OrderBy(n => Vec3.Distance(n.Position, _adventureMovement!.Position)).FirstOrDefault();
        if (npc is null) { _ui.SetAdventureNotice("请先走到任务人物身旁，再按 E 交谈"); return; }
        OpenStarterNpc(npc.Key);
    }
    private void OpenStarterNpc(string key)
    {
        if(TryOpenQuest295Npc(key))return;
        if(TryOpenQuest294Npc(key))return;
        if(TryOpenQuest293Npc(key))return;
        if (key == CombatTestContract.NpcKey) { OpenCombatTestNpc(); return; }
        CancelCombatTestNpc();
        if (key == Quest283Contract.XuanCi) { OpenQuest283Npc(key); return; }
        if (FactionTravelAssets.IsTravelNpc(key)) { OpenFactionTravelNpc(key); return; }
        CancelFactionTravelNavigation(); CloseQuest283();
        CloseActiveSkills();CloseCombatSkills();
        if (!CanSendStarterStory(StarterStoryOp.StateRequest)) { _ui.SetAdventureNotice("请先停止行走，再与附近的人交谈"); return; }
        if (_adventureWorld?.Npcs.Any(n => n.Key == key && n.CanContact && n.InteractionImplemented) != true) { _ui.SetAdventureNotice("请先走到对方身旁"); return; }
        CloseStarterStory(); _starterStoryView = "npc"; _starterNpcIntent = key; RequestStarterStoryState();
    }
    private void OpenStarterInventory()
    {
        if(CombatTestOwner){OpenCombatTestItems();return;}
        // Opening needs a new read slot; keep an existing inventory close toggle unchanged.
        if(_starterStoryView!="inventory"&&_pending.Count>=32)return;
        CancelFactionTravelNavigation(); CloseQuest283();
        CloseActiveSkills();CloseCombatSkills();
        if (_starterStoryView == "inventory") { CloseStarterStory(); return; }
        if (!CanSendStarterStory(StarterStoryOp.StateRequest)) { _ui.SetAdventureNotice("请先停止行走，再打开背包"); return; }
        CloseStarterStory(); _starterStoryView = "inventory"; RequestStarterStoryState();
    }
    private void CommitStarterTask(StarterStoryMenu menu, StarterStoryTaskState task, bool finish)
    {
        if (task.TaskId == Quest283Contract.TaskId) { CommitQuest283(menu, task, finish); return; }
        ushort opcode = finish ? StarterStoryOp.Finish : StarterStoryOp.Accept;
        if (!CanSendStarterStory(opcode) || _starterStoryView != "npc" || _starterStoryReply?.Menu is not { } current || current.Session != menu.Session || current.Revision != menu.Revision ||
            current.CharacterId != menu.CharacterId || current.Generation != menu.Generation || current.Tasks.SingleOrDefault(t => t.TaskId == task.TaskId) is not { } offered ||
            !(finish ? offered.CanFinish : offered.CanAccept) || menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) return;
        Send(opcode, new StarterStoryTaskRequest { Session = menu.Session, ExpectedRevision = menu.Revision, TaskId = task.TaskId });
    }
    private void CommitStarterHeadgear(StarterStoryInventoryContext context,StarterStoryItemState item)
    {
        if(!CanSendStarterStory(StarterStoryOp.UseHeadgear)||_starterStoryView!="inventory"||!ReferenceEquals(context,_starterStoryReply?.InventoryContext)||
            _starterStoryReply?.State?.Items.Contains(item)!=true||item.BagCell<0||context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        Send(StarterStoryOp.UseHeadgear,new StarterHeadgearRequest{Session=context.Session,ExpectedRevision=context.Revision,
            ExpectedActorRevision=_cachedBusinessState!.Revision,InstanceId=item.InstanceId,ItemGeneration=item.Generation,OperationId=Guid.NewGuid().ToString("N")});
    }
    private void CommitStarterEquipment(StarterStoryInventoryContext context, StarterStoryItemState item, bool equip)
    {
        if (item.Genre != 0 || item.Detail != 0 || item.Particular != 10015 || item.SourceCatalogSha256 != StarterStoryEnvelope.Catalog) return;
        ushort opcode = equip ? StarterStoryOp.Equip : StarterStoryOp.Unequip;
        if (!CanSendStarterStory(opcode) || _starterStoryView != "inventory" || !ReferenceEquals(context, _starterStoryReply?.InventoryContext) ||
            _starterStoryReply?.State?.Items.Contains(item) != true || context.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) return;
        Send(opcode, new StarterStoryEquipmentRequest { Session = context.Session, ExpectedRevision = context.Revision,
            InstanceId = item.InstanceId, ItemGeneration = item.Generation, EquipmentSlot = 2 });
    }
    private bool CurrentStarterMenuMatches(StarterStoryMenu menu) => _starterStoryReply?.Menu is { } current &&
        current.Session == menu.Session && current.Revision == menu.Revision && current.CharacterId == menu.CharacterId && current.Generation == menu.Generation;
    private void CommitStarterTeacher(StarterStoryMenu menu)
    {
        if (!CanSendStarterStory(StarterStoryOp.TeacherOther) || _starterStoryView != "npc" || !CurrentStarterMenuMatches(menu) ||
            menu.NpcKey != "martial-teacher" || menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) return;
        Send(StarterStoryOp.TeacherOther, new StarterStoryCommand { Session = menu.Session, ExpectedRevision = menu.Revision });
    }
    private void CommitStarterTeam(StarterStoryMenu menu, bool create)
    {
        ushort opcode = create ? StarterStoryOp.TeamCreate : StarterStoryOp.TeamDisband;
        if (!CanSendStarterStory(opcode) || _starterStoryView != "npc" || !CurrentStarterMenuMatches(menu) ||
            _starterStoryReply?.State is not { StarterTown.Adopted: true } state || menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) return;
        Send(opcode, new StarterTownTeamRequest { ExpectedRevision = state.Revision,
            OperationId = state.Revision.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + Guid.NewGuid().ToString("N") });
    }
    private bool StarterStoryOwnerCurrent(StarterStoryPending pending) => pending.Epoch == _starterStoryEpoch && pending.Character == _selected &&
        pending.Generation == _cachedBusinessState?.Generation && _adventureMovement is { Moving: false, Saved: true } movement &&
        movement.Session == pending.MovementSession && movement.PositionRevision == pending.PositionRevision;
    private void HandleStarterStoryPacket(Packet packet)
    {
        if (!StarterStoryEnvelope.TryReply(packet, out var reply) || !_inAdventure || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState is not { } actor || _adventureMovement is not { } movement) return;
        bool changed = packet.Opcode == StarterStoryOp.Changed;
        StarterStoryPending? pending = null;
        if (changed)
        {
            if (reply.RequestOpcode != StarterStoryOp.Changed || reply.RequestId.Length != 0 || reply.WasReplay || reply.Effects.Count != 0 || _starterStoryReply is null || _pendingStarterStory is not null) return;
        }
        else
        {
            pending = _pendingStarterStory;
            if (pending is null || pending.Id != reply.RequestId || pending.Opcode != reply.RequestOpcode || !StarterStoryOwnerCurrent(pending) ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (pending.Token.Length > 0 && pending.Token != (reply.RequestOpcode is StarterStoryOp.Equip or StarterStoryOp.Unequip or StarterStoryOp.UseHeadgear
                ? _starterStoryReply?.InventoryContext?.Session : _starterStoryReply?.Menu?.Session)) return;
        }
        // Cached corroboration does not renew the old reply's UI ownership.
        if (!changed && reply.State?.Quest283 is not null && RetireExpiredQuest283(includeStory: true)) return;
        if (reply.State is { } state)
        {
            if (!Quest283StoryCurrent(state)) { ReconcileQuest283Story(packet, state); return; }
            if (!OrdinaryGrowthStoryCurrent(state))
            { if (!changed) { CloseStarterStory(false); _ui.SetAdventureNotice("角色状态已更新，请重新打开窗口"); } return; }
            if (!StarterStoryEnvelope.MatchesPlayerBranch(state,actor.Adventure) || state.CharacterId != _selected || state.Generation != actor.Generation || state.Revision < (actor.Adventure?.Revision ?? 0) ||
                state.Revision < (_starterStoryReply?.State?.Revision ?? 0) || state.Revision < (pending?.Revision ?? 0)) return;
            if (_starterStoryReply?.State is { } previous && state.Revision == previous.Revision && !WireJson.Encode(state).SequenceEqual(WireJson.Encode(previous))) return;
            if (pending is not null && reply.Accepted && !reply.WasReplay && pending.Opcode is StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Equip or StarterStoryOp.Unequip or StarterStoryOp.TeacherOther or StarterStoryOp.UseHeadgear && state.Revision <= pending.Revision) return;
        }
        else if (reply.Accepted) return;
        if (reply.Menu is { } menu)
        {
            if (movement.Moving || menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() || _adventureWorld?.Npcs.Any(n => n.Key == menu.NpcKey && n.CanContact && n.InteractionImplemented) != true) return;
            if (!changed && pending?.Opcode == StarterStoryOp.Open && menu.NpcKey != pending.NpcKey) return;
            if (changed && menu.Session != _starterStoryReply?.Menu?.Session) return;
        }
        // Retire the matched pending before UI callbacks, but never let those
        // callbacks transfer this old reply into a newly opened view or owner.
        long replyEpoch=_starterStoryEpoch,replyConnection=_connectionGeneration,replyAuthentication=_authenticationGeneration;
        uint replyOwner=_selected;int replyGeneration=actor.Generation;
        string replyView=_starterStoryView,replyIntent=_starterNpcIntent;
        var expectedReply=_starterStoryReply;
        bool ReplyCurrent()=>replyEpoch==_starterStoryEpoch&&replyConnection==_connectionGeneration&&replyAuthentication==_authenticationGeneration&&
            _selected==replyOwner&&_cachedBusinessState?.Generation==replyGeneration&&_authenticated&&!_leaving&&_inAdventure&&
            _ui.Page=="adventure"&&ReferenceEquals(movement,_adventureMovement)&&_starterStoryView==replyView&&_starterNpcIntent==replyIntent&&
            _pendingStarterStory is null&&ReferenceEquals(expectedReply,_starterStoryReply);
        if (!changed) { _pending.Remove(reply.RequestId); _pendingStarterStory = null; _ui.SetStarterStoryBusy(false); }
        if(!ReplyCurrent())return;
        // An unsolicited update may revoke existing ownership, never create it.
        if (changed && _starterStoryView == "" || movement.Moving)
            reply = reply with { Menu = null, InventoryContext = null };
        _starterStoryReply = reply;expectedReply=reply; if (reply.State is { } growthPlayer) OrdinaryGrowthStoryObserved(growthPlayer);
        if(!ReplyCurrent())return;
        if (reply.State?.Tasks.Any(t => t.TaskId == 282 && t.Completed) == true && _quest283State?.PlayerRevision != reply.State.Revision) _quest283RefreshWanted = true;
        StarterTrainingStoryObserved(reply);if(!ReplyCurrent())return;
        NoviceHuntingStoryObserved(reply);if(!ReplyCurrent())return;
        StarterStoryObservedForQa?.Invoke(reply);if(!ReplyCurrent())return;
        _ui.ObserveAdventureHudTasks(reply, _adventureWorld?.Npcs ?? []);
        if(!ReplyCurrent())return;
        if (!reply.Accepted || !reply.Saved)
        {
            // Background Changed while walking may revoke an already-closed story view.
            // It has no authority to cancel the newer NPC movement intent.
            CloseStarterStory(!changed || _starterStoryView.Length > 0); if (!changed) _ui.SetAdventureNotice("操作尚未完成：" + reply.Code, true); return;
        }
        if (pending?.Opcode == StarterStoryOp.StateRequest && _starterStoryView == "npc" && _starterNpcIntent.Length > 0 && reply.State is { } current)
        {
            string key = _starterNpcIntent; _starterNpcIntent = "";
            Send(StarterStoryOp.Open, new StarterStoryOpenRequest { NpcKey = key, ExpectedRevision = current.Revision });
            if (_pendingStarterStory is { Opcode: StarterStoryOp.Open } sent && sent.NpcKey == key) FaceDispatchedNpc(key);
            return;
        }
        if (_starterStoryView == "npc")
        {
            if (reply.Menu is { } shown)
            {
                _ui.SetJournalTalkReturn(_journalTalkOrigin is{} origin&&JournalTalkOriginCurrent(origin)&&shown.NpcKey==origin.NpcKey?ReturnFromJournalTalk:null);
                if(!ReplyCurrent())return;
                _ui.ShowStarterStoryMenu(shown, actor.Name, reply.State?.StarterTown,reply.State);if(!ReplyCurrent())return;
                _ui.ObserveOrdinarySparringMenu(shown);if(!ReplyCurrent())return;
            }
            else { CloseStarterStory(false); _ui.SetAdventureNotice("交谈已结束，请重新与附近的人交谈"); }
        }
        else if (_starterStoryView == "journal" && reply.State is { } journal)
        {
            int requestedTask=TakeTrackedTaskJournal(pending,journal);
            _ui.ShowTaskJournal(journal, _adventureWorld?.Npcs ?? [], selectionChanged:requestedTask>0,actorName: actor.Name, gender: actor.Adventure?.Gender ?? "male",explicitTaskId:requestedTask,noviceTargetAvailable:id=>CanNavigateTaskJournalNoviceTarget(journal,id),craftingAvailable:id=>CanOpenTaskJournalCrafting(journal,id));
            if(!ReplyCurrent())return;
            if(requestedTask>0&&!journal.Tasks.Any(t=>t.TaskId==requestedTask))
                _ui.SetAdventureNotice("新确认的任务记录中未找到所点任务；未使用旧详情");
        }
        else if (_starterStoryView == "inventory" && reply.State is { } inventory && reply.InventoryContext is { } context)
        {
            long equipmentFocus=pending is null?0:StarterEquipmentFocus.From(reply,pending.Id,pending.Opcode,pending.ItemInstanceId,
                pending.ItemGeneration,pending.Character,pending.Generation,pending.Revision,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            long rewardFocus=TakeTaskJournalReward(reply,pending);
            if(!ReplyCurrent())return;
            long selectedFocus=equipmentFocus>0?equipmentFocus:rewardFocus>0?rewardFocus:TakeOrdinaryCraftingProduct(reply,pending);
            if(!ReplyCurrent())return;
            var returnToCrafting=CraftProductReturnFor(inventory,context);
            if(!ReplyCurrent())return;
            _ui.ShowStarterInventory(inventory, context,selectedFocus,returnToCrafting.Recipe,returnToCrafting.Return);
        }
        if(!ReplyCurrent())return;
        if (!changed && pending?.Opcode is StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Equip or StarterStoryOp.Unequip or StarterStoryOp.TeacherOther or StarterStoryOp.TeamCreate or StarterStoryOp.TeamDisband or StarterStoryOp.UseHeadgear)
        {
            string message = pending.Opcode switch { StarterStoryOp.Accept => "任务已接受", StarterStoryOp.Finish => "任务已完成", StarterStoryOp.Equip => "装备已穿戴", StarterStoryOp.TeacherOther => "已与武师交谈", StarterStoryOp.TeamCreate => "队伍已建立", StarterStoryOp.TeamDisband => "队伍已解散", StarterStoryOp.UseHeadgear => "NEW固定基础头饰已领取（未装备）", _ => "装备已卸下" };
            var gains = reply.Effects.Where(e => e.Kind is "experience" or "cash").Select(e => (e.Kind == "experience" ? "经验 +" : "铜钱 +") + (e.After - e.Before));
            bool hasReward = reply.Effects.Any(e => (e.Kind is "experience" or "cash") && e.After > e.Before);
            _ui.SetAdventureNotice(message + " · 已保存" + (gains.Any() ? " · " + string.Join(" · ", gains) : "") + (reply.Effects.Any(e=>e.SourceId==7003)?" · 原7003待证；独立NEW仓库资格请向保管人确认":"") + (reply.Effects.Any(e=>e.SourceId==1099)?" · 请打开任务日志核对后续283状态；是否可接取或交付以当前菜单为准":""), hasReward);
        }
    }
    private void StarterStoryMovementObserved()
    {
        if (_adventureMovement is not { } movement) return;
        if (movement.Moving || _pendingStarterStory is { } p && !StarterStoryOwnerCurrent(p) ||
            _starterStoryReply?.Menu is { } menu && _adventureWorld?.Npcs.Any(n => n.Key == menu.NpcKey && n.CanContact) == false)
            CloseStarterStory(false);
    }
    private void ProcessStarterStory()
    {
        ProcessNpcApproach();
        if (_starterStoryView == "") return;
        // NpcMainWindow.RunFunc bounds its RPC at 5f. Retire presentation ownership,
        // never infer failure or resend a possibly committed mutation with a new ID.
        // A fresh reopen obtains server state; a late reply cannot own that window.
        if (_pendingStarterStory is { } pending && unchecked(Time.GetTicksMsec() - pending.Sent) >= 5000)
        {
            bool readOnly = pending.Opcode is StarterStoryOp.StateRequest or StarterStoryOp.Open;
            bool journalRead = _starterStoryView=="journal"&&pending.Opcode==StarterStoryOp.StateRequest;
            bool inventoryRead = _starterStoryView=="inventory"&&pending.Opcode==StarterStoryOp.StateRequest;
            CloseStarterStory();
            _ui.SetAdventureNotice(journalRead ? "任务记录读取超时，请按 F6 重新打开核对；不会自动重试" : inventoryRead ? "背包读取超时，请按 I 或 F4 重新打开核对；不会自动重试" : readOnly ? "交谈响应超时，请重新与对方交谈" : "尚未收到操作结果，请重新打开窗口核对服务器状态", true);
            return;
        }
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (_starterStoryReply?.Menu is { } menu && menu.ExpiresUnixMs <= now || _starterStoryView == "inventory" && _starterStoryReply?.InventoryContext is { } context && context.ExpiresUnixMs <= now)
        { CloseStarterStory(); _ui.SetAdventureNotice("窗口已过期，请重新打开", true); return; }
        if(_starterStoryView=="journal")_ui.RefreshTaskJournalNoviceTarget(); // Local eligibility projection only; no query/rebuild.
    }
    private bool StarterStoryActionMatches(ActionResult result) => _pendingStarterStory is { } pending && pending.Id == result.RequestId && pending.Opcode == result.RequestOpcode && StarterStoryOwnerCurrent(pending);
    private void StarterStoryActionFailure(ActionResult result)
    { if (IsStarterStoryOpcode(result.RequestOpcode) && StarterStoryActionMatches(result)) { CloseStarterStory(false); _ui.SetAdventureNotice("操作尚未完成：" + result.Error, true); } }
    private bool StarterStoryInput(InputEvent input)
    {
        if (!_inAdventure || _ui.Page != "adventure") return false;
        if (_ui.StarterBagKeyboardInput(input)) { GetViewport().SetInputAsHandled(); return true; }
        if (input is InputEventKey { Pressed: true, Echo: false } key && !_ui.TextFocused)
        {
            if (key.Keycode == Key.Escape && _npcApproach is not null) { StopAdventureMovement(); GetViewport().SetInputAsHandled(); return true; }
            if (key.Keycode == Key.Escape && _ui.FactionTravelOpen) { CloseFactionTravel(); GetViewport().SetInputAsHandled(); return true; }
            if (key.Keycode == Key.Escape && (_quest283View != "" || _pendingQuest283 is not null || _starterStoryView != "" || _ui.ModalOpen)) { CloseStarterStory(); GetViewport().SetInputAsHandled(); return true; }
            if (key.Keycode == Key.F6) { OpenTaskJournal(); GetViewport().SetInputAsHandled(); return true; }
            if (key.Keycode is Key.I or Key.F4 or Key.F3) { OpenStarterInventory(); GetViewport().SetInputAsHandled(); return true; }
            if (key.Keycode == Key.E && !_ui.ModalOpen) { TalkToNearestStarterNpc(); GetViewport().SetInputAsHandled(); return true; }
        }
        if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse || !_adventure.IsReady || _ui.ModalOpen || SourceClickGesture.IsPointerOverGui(GetViewport(), mouse.Position)) return false;
        if (mouse.Pressed)
        {
            _starterPressedNpc = ""; _starterNpcClick.Cancel();
            if (!_adventure.TryStarterNpc(mouse.Position, out string npc)) return false;
            _starterPressedNpc = npc; _starterNpcClick.Begin(mouse, GetViewport().GetScreenTransform()); GetViewport().SetInputAsHandled(); return true;
        }
        if (_starterPressedNpc.Length == 0) return false;
        string pressed = _starterPressedNpc; _starterPressedNpc = "";
        if (_starterNpcClick.TryRelease(mouse) && _adventure.TryStarterNpc(mouse.Position, out string released) && released == pressed) ApproachStarterNpc(pressed);
        GetViewport().SetInputAsHandled(); return true;
    }
}
