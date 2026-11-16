using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record HudJournalJump(StarterStoryPending Pending,long Connection,long Authentication,int GsMap,int ClientMap,int TaskId);
    private HudJournalJump? _hudJournalJump;
    private void OpenTrackedTaskJournal(StarterStoryState shown,int taskId,string session)
    {
        _hudJournalJump=null;
        if(_starterStoryView=="journal"||!TaskJournalReadAvailable||!CanSendStarterStory(StarterStoryOp.StateRequest)||
            shown.CharacterId!=_selected||shown.Generation!=_cachedBusinessState?.Generation||_adventureMovement?.Session!=session||
            !shown.Tasks.Any(t=>t.TaskId==taskId)||taskId==283)return;
        long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_starterStoryEpoch;
        int gsMap=_adventureMovement!.GsMap,clientMap=_adventureMovement.ClientMap;
        OpenTaskJournal(); // Existing one explicit StateRequest; no new query or deferred mutation.
        if(connection==_connectionGeneration&&authentication==_authenticationGeneration&&_starterStoryEpoch==epoch+1&&
            _starterStoryView=="journal"&&_selected==shown.CharacterId&&_cachedBusinessState?.Generation==shown.Generation&&
            _adventureMovement?.Session==session&&_adventureMovement.GsMap==gsMap&&_adventureMovement.ClientMap==clientMap&&_pendingStarterStory is{Opcode:StarterStoryOp.StateRequest} pending&&
            pending.Character==shown.CharacterId&&pending.Generation==shown.Generation&&pending.MovementSession==session)
            _hudJournalJump=new(pending,connection,authentication,gsMap,clientMap,taskId);
    }
    private int TakeTrackedTaskJournal(StarterStoryPending? pending,StarterStoryState state)
    {
        if(_hudJournalJump is not{} jump||!ReferenceEquals(jump.Pending,pending))return 0;
        _hudJournalJump=null;
        return jump.Connection==_connectionGeneration&&jump.Authentication==_authenticationGeneration&&
            _starterStoryView=="journal"&&pending!.Epoch==_starterStoryEpoch&&pending.Character==_selected&&
            state.CharacterId==pending.Character&&state.Generation==pending.Generation&&_cachedBusinessState?.Generation==pending.Generation&&
            _adventureMovement?.Session==pending.MovementSession&&_adventureMovement.GsMap==jump.GsMap&&_adventureMovement.ClientMap==jump.ClientMap?jump.TaskId:0;
    }
    // NEW explicit read-only shortcut from a live NPC task menu. No task mutation.
    private void OpenTaskJournalFromMenu(StarterStoryMenu menu,int taskId)
    {
        if(taskId is 283 or 294 or 295||_starterStoryView!="npc"||
            !ReferenceEquals(menu,_starterStoryReply?.Menu)||!CurrentStarterMenuMatches(menu)||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||
            !TaskJournalReadAvailable||!CanSendStarterStory(StarterStoryOp.StateRequest)||
            _starterStoryReply?.State is not{} state||state.CharacterId!=menu.CharacterId||
            state.Generation!=menu.Generation||state.Revision!=menu.Revision||
            _adventureMovement is not{Saved:true,Moving:false} movement)return;
        var task=menu.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is not{Accepted:true,Completed:false}||task.ToNpcKey!=menu.NpcKey||
            !state.Tasks.Any(t=>t.TaskId==taskId&&t.Accepted&&!t.Completed))return;
        // The existing jump captures the exact new read pending and consumes it once.
        // Close/change-character/new navigation invalidates it; no arrival action or polling.
        OpenTrackedTaskJournal(state,taskId,movement.Session);
    }
    private void PreviewTaskJournalContact(StarterStoryState shown,int taskId,AdventureWorldState expectedWorld,string key)
    {
        if(taskId is 283 or 294 or 295||_starterStoryView!="journal"||_ui.TaskJournalSelection!=taskId||
            !ReferenceEquals(shown,_starterStoryReply?.State)||!ReferenceEquals(expectedWorld,_adventureWorld)||
            _pendingStarterStory is not null||_pendingQuest283 is not null||!_authenticated||_leaving||!_inAdventure||
            shown.CharacterId!=_selected||shown.Generation!=_cachedBusinessState?.Generation||
            expectedWorld.CharacterId!=shown.CharacterId||expectedWorld.CharacterGeneration!=shown.Generation||
            expectedWorld.Self.Revision!=shown.Revision||!expectedWorld.Saved||
            _adventureMovement is not {Saved:true,Moving:false} movement)return;
        var task=shown.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is null||task.Completed||TaskJournalModel.Contact(task,expectedWorld.Npcs)?.Key!=key||
            !_ui.CanPreviewOrdinaryReadonlyNpc(expectedWorld,key))return;
        long epoch=_starterStoryEpoch,navigation=_ui.CombatTestNavigationRevision;
        long connection=_connectionGeneration,authentication=_authenticationGeneration;var transport=_connection;
        CloseStarterStory(false); // Local retirement only: no Close RPC, read, move or task request.
        if(_starterStoryEpoch!=epoch+1||_ui.CombatTestNavigationRevision!=navigation+1||_ui.ModalOpen||
            _starterStoryView.Length!=0||_pendingStarterStory is not null||connection!=_connectionGeneration||
            authentication!=_authenticationGeneration||!ReferenceEquals(transport,_connection)||
            !ReferenceEquals(expectedWorld,_adventureWorld)||!ReferenceEquals(movement,_adventureMovement)||
            shown.CharacterId!=_selected||shown.Generation!=_cachedBusinessState?.Generation||
            !_authenticated||_leaving||!_inAdventure)return;
        _ui.OpenOrdinaryReadonlyNpc(expectedWorld,key); // Revalidates the same received snapshot; never adopts a new one.
    }
    private sealed record JournalTalkOrigin(long Connection,long Authentication,long Epoch,uint Character,int Generation,string MovementSession,string NpcKey,int TaskId=0);
    private JournalTalkOrigin? _journalTalkOrigin;
    private bool JournalTalkOriginCurrent(JournalTalkOrigin origin)=>ReferenceEquals(origin,_journalTalkOrigin)&&
        origin.Connection==_connectionGeneration&&origin.Authentication==_authenticationGeneration&&origin.Epoch==_starterStoryEpoch&&
        origin.Character==_selected&&origin.Generation==_cachedBusinessState?.Generation&&
        _authenticated&&!_leaving&&_inAdventure&&_ui.Page=="adventure"&&_starterStoryView=="npc"&&
        _adventureMovement is {Saved:true,Moving:false} m&&m.Session==origin.MovementSession&&m.CharacterGeneration==origin.Generation;
    private void ReturnFromJournalTalk(StarterStoryMenu menu)
    {
        if(_journalTalkOrigin is not{} origin||!JournalTalkOriginCurrent(origin)||menu.NpcKey!=origin.NpcKey||
            !CurrentStarterMenuMatches(menu)||_starterStoryReply?.Menu?.NpcKey!=menu.NpcKey||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||
            !TaskJournalReadAvailable||!CanSendStarterStory(StarterStoryOp.StateRequest))return;
        // Explicit return obtains a fresh snapshot, never old detail or task authority.
        // Far-contact provenance restores that task only if it is still present.
        if(origin.TaskId>0&&_starterStoryReply?.State is{} state&&state.Tasks.Any(t=>t.TaskId==origin.TaskId))
            OpenTrackedTaskJournal(state,origin.TaskId,origin.MovementSession);
        else OpenTaskJournal();
    }
    // Attach return provenance only after this exact arrived approach opens a fresh read.
    private void OpenApproachedTaskContact(NpcApproachIntent intent)
    {
        if(intent.JournalTaskId==0){OpenStarterNpc(intent.Key);return;}
        if(intent.JournalTaskId is 283 or 294 or 295||intent.Character!=_selected||
            intent.Generation!=_cachedBusinessState?.Generation||intent.Epoch!=_adventureEpoch||
            intent.Connection!=_connectionGeneration||intent.Authentication!=_authenticationGeneration||
            intent.JournalEpoch!=_starterStoryEpoch||intent.JournalNavigation!=_ui.CombatTestNavigationRevision||
            _npcApproach is not null||_adventureMovement is not{Saved:true,Moving:false} movement||
            movement.Session!=intent.Session||movement.GsMap!=intent.GsMap||movement.ClientMap!=intent.ClientMap||
            _ui.Page!="adventure"||_ui.ModalOpen)return;
        long epoch=_starterStoryEpoch;var transport=_connection;
        OpenStarterNpc(intent.Key);
        if(ReferenceEquals(transport,_connection)&&intent.Connection==_connectionGeneration&&intent.Authentication==_authenticationGeneration&&
            intent.Character==_selected&&intent.Generation==_cachedBusinessState?.Generation&&
            ReferenceEquals(movement,_adventureMovement)&&_starterStoryEpoch==epoch+1&&_starterStoryView=="npc"&&
            _starterNpcIntent==intent.Key&&_pendingStarterStory is{Opcode:StarterStoryOp.StateRequest} pending&&
            pending.Character==intent.Character&&pending.Generation==intent.Generation&&pending.MovementSession==intent.Session)
            _journalTalkOrigin=new(intent.Connection,intent.Authentication,_starterStoryEpoch,intent.Character,intent.Generation,intent.Session,intent.Key,intent.JournalTaskId);
    }
    // The short RPC must settle; an acknowledged server crafting timer does
    // not block this read-only journal and is never cancelled by it.
    private bool TaskJournalReadAvailable => _pendingOrdinaryCrafting is null && _pendingOrdinaryStorage is null &&
        _pendingOrdinaryGrowth is null && _pendingActiveSkill is null && _pendingCombatSkill is null;
    private void OpenTaskJournal()
    {
        if (_quest283View == "npc" || _pendingQuest283 is not null && _quest283View != "journal") CloseQuest283();
        if (_adventureMovement?.GsMap == 204 || _quest283State is { Phase: "accepted" or "completed" } && _starterStoryReply?.State is null) { OpenQuest283Journal(); return; }
        // Reject a known-full table before retiring the current view. Existing close toggle remains available.
        if (_starterStoryView != "journal" && _pending.Count >= 32)
        { _ui.SetAdventureNotice("请等待当前操作结束，再打开任务日志"); return; }
        CancelFactionTravelNavigation();
        if (_starterStoryView == "journal") { CloseStarterStory(); return; }
        if (!TaskJournalReadAvailable || !CanSendStarterStory(StarterStoryOp.StateRequest))
        { _ui.SetAdventureNotice("请先停止行走并等待当前操作结束，再打开任务日志"); return; }
        CloseActiveSkills(); CloseCombatSkills(); CloseStarterStory();
        _starterStoryView = "journal"; RequestStarterStoryState();
    }
    private void RefreshTaskJournal(StarterStoryState displayed)
    {
        // One explicit read of the current journal, not the F6 open/close toggle.
        // Do not close/reopen or reset local search/selection/scroll to obtain a new snapshot.
        if(_starterStoryView!="journal"||!ReferenceEquals(displayed,_starterStoryReply?.State)||
            displayed.CharacterId!=_selected||displayed.Generation!=_cachedBusinessState?.Generation)return;
        if(!TaskJournalReadAvailable||!CanSendStarterStory(StarterStoryOp.StateRequest))
        {_ui.SetAdventureNotice("请先停止行走并等待当前操作结束，再点击重新读取；未发送请求。");return;}
        RequestStarterStoryState(); // Existing exact pending/busy/timeout/close lifetime and fresh reply checks.
    }
    private void TalkTaskJournal(StarterStoryState displayed,int taskId,string npcKey)
    {
        // An explicit current-row action, never a deferred navigation arrival.
        if(_starterStoryView!="journal"||!TaskJournalReadAvailable||_ui.TaskJournalSelection!=taskId||
            !ReferenceEquals(displayed,_starterStoryReply?.State)||!CanSendStarterStory(StarterStoryOp.StateRequest)||
            _adventureWorld is not{Saved:true} world||world.CharacterId!=displayed.CharacterId||
            world.CharacterGeneration!=displayed.Generation||world.Self.Revision!=displayed.Revision)return;
        var task=displayed.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        var contact=task is null?null:TaskJournalModel.Contact(task,world.Npcs);
        // If the displayed talk action has become stale, do NOT fall back to
        // movement or remember an automatic conversation for a later reply.
        if(contact is null||contact.Key!=npcKey||!contact.CanContact)return;
        long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_starterStoryEpoch;
        var movement=_adventureMovement;
        OpenStarterNpc(contact.Key); // Existing live contact/session/admission path.
        if(connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            ReferenceEquals(movement,_adventureMovement)&&movement is not null&&
            displayed.CharacterId==_selected&&displayed.Generation==_cachedBusinessState?.Generation&&
            _starterStoryEpoch==epoch+1&&_starterStoryView=="npc"&&_starterNpcIntent==contact.Key&&
            _pendingStarterStory is {Opcode:StarterStoryOp.StateRequest})
            _journalTalkOrigin=new(connection,authentication,_starterStoryEpoch,displayed.CharacterId,displayed.Generation,movement.Session,contact.Key);
    }
    private bool CanOpenTaskJournalCrafting(StarterStoryState displayed,int taskId)=>
        taskId==282&&_starterStoryView=="journal"&&_ui.TaskJournalSelection==taskId&&TaskJournalReadAvailable&&
        ReferenceEquals(displayed,_starterStoryReply?.State)&&CanSendStarterStory(StarterStoryOp.StateRequest)&&CraftingOwner&&
        displayed.Tasks.Any(t=>t.TaskId==taskId&&t.Accepted&&!t.Completed&&!t.ObjectiveMet);
    private void OpenTaskJournalCrafting(StarterStoryState displayed,int taskId)
    {
        if(!CanOpenTaskJournalCrafting(displayed,taskId))return;
        // Existing explicit open/read only. Recipe 1 is the existing default;
        // no Start/Rest/Cancel, queue replacement or inferred crafting permission.
        OpenOrdinaryCrafting();
    }
    private bool CanNavigateTaskJournalNoviceTarget(StarterStoryState displayed,int taskId)=>
        _starterStoryView=="journal"&&_ui.TaskJournalSelection==taskId&&TaskJournalReadAvailable&&
        ReferenceEquals(displayed,_starterStoryReply?.State)&&CanSendStarterStory(StarterStoryOp.StateRequest)&&
        CanSendAdventureMovement(AdventureMovementOp.Move)&&
        Task279NoviceNavigation.Resolve(displayed,taskId,_adventureWorld,_adventureMovement,_rabbitTrainingState).CanNavigate;
    private void NavigateTaskJournalNoviceTarget(StarterStoryState displayed,int taskId)
    {
        if(_starterStoryView!="journal"||_ui.TaskJournalSelection!=taskId||!TaskJournalReadAvailable||
            !ReferenceEquals(displayed,_starterStoryReply?.State)||!CanSendStarterStory(StarterStoryOp.StateRequest)||
            !CanSendAdventureMovement(AdventureMovementOp.Move))return;
        var world=_adventureWorld;var movement=_adventureMovement;var hunting=_rabbitTrainingState;
        var objective=Task279NoviceNavigation.Resolve(displayed,taskId,world,movement,hunting);
        if(!objective.CanNavigate){_ui.SetAdventureNotice("狩猎目标尚无可用的当前确认位置，请重新打开任务日志核对后再次明确点击；不会自动移动");return;}
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;
        long epoch=_starterStoryEpoch;
        bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            _selected==displayed.CharacterId&&_cachedBusinessState?.Generation==displayed.Generation&&
            ReferenceEquals(world,_adventureWorld)&&ReferenceEquals(movement,_adventureMovement)&&ReferenceEquals(hunting,_rabbitTrainingState);
        CloseStarterStory();
        if(!Current()||_starterStoryEpoch!=epoch+1||_starterStoryView!=""||!CanSendAdventureMovement(AdventureMovementOp.Move))return;
        MoveAdventure(objective.Destination!.Position);
        // Movement and any attack/pickup remain separate explicit player actions.
    }
    private void NavigateTaskJournal(StarterStoryState displayed, int taskId)
    {
        // Retired row callbacks and cross-character displays cannot navigate.
        if (_starterStoryView != "journal" || !TaskJournalReadAvailable || !ReferenceEquals(displayed, _starterStoryReply?.State) ||
            !CanSendStarterStory(StarterStoryOp.StateRequest) || _adventureWorld is not { Saved: true } world ||
            world.CharacterId != displayed.CharacterId || world.CharacterGeneration != displayed.Generation ||
            world.Self.Revision != displayed.Revision || !CanSendAdventureMovement(AdventureMovementOp.Move)) return;
        var task = displayed.Tasks.SingleOrDefault(t => t.TaskId == taskId);
        if (task is not null && TaskJournalModel.UsesPracticeTargets(task))
        {
            var objective = TaskJournalPracticeNavigation.Resolve(displayed, taskId, world, _adventureMovement, _starterTrainingState);
            if (!objective.CanNavigate)
            {
                // Refresh only. Never remember an automatic move/attack to run
                // when the new reply arrives; another explicit click is required.
                _starterTrainingNeedsRefresh = true;
                RequestStarterStoryState();
                _ui.SetAdventureNotice("木桩目标状态尚未同步，请稍后再次点击任务目标");
                _ui.ShowTaskJournalNavigationPending();
                return;
            }
            CloseStarterStory(); MoveAdventure(objective.Destination!.Position);
            if (_pendingAdventureMovement is { Opcode: AdventureMovementOp.Move })
                _ui.SetAdventureNotice("前往" + objective.Destination.Name + "；到达后点击木桩攻击，不会自动出招");
            return;
        }
        var contact = task is null ? null : TaskJournalModel.Contact(task, world.Npcs);
        if (contact is null) return;
        if(task is not null&&TaskJournalModel.UsesNpcApproach(task))
        {
            if(_ui.TaskJournalSelection!=taskId)return;
            var transport=_connection;var movement=_adventureMovement;
            long epoch=_starterStoryEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration;
            long navigation=_ui.CombatTestNavigationRevision;
            bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
                _selected==displayed.CharacterId&&_cachedBusinessState?.Generation==displayed.Generation&&
                ReferenceEquals(world,_adventureWorld)&&ReferenceEquals(movement,_adventureMovement);
            CloseStarterStory();
            if(!Current()||_starterStoryEpoch!=epoch+1||_starterStoryView!=""||
                _ui.CombatTestNavigationRevision!=navigation+1||_ui.ModalOpen||!CanSendAdventureMovement(AdventureMovementOp.Move))return;
            ApproachStarterNpc(contact.Key,taskId); // Existing saved-arrival/contact path; task ID is local return provenance only.
            return;
        }
        // Send only the normal server-validated movement intent. Never teleport,
        // auto-talk/accept/finish, infer a missing map, or navigate a gated task.
        CloseStarterStory(); MoveAdventure(contact.Position);
        _ui.SetAdventureNotice("前往" + contact.Name + "；到达后按 E 交谈");
    }
}
