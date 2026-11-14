using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // The short RPC must settle; an acknowledged server crafting timer does
    // not block this read-only journal and is never cancelled by it.
    private bool TaskJournalReadAvailable => _pendingOrdinaryCrafting is null && _pendingOrdinaryStorage is null &&
        _pendingOrdinaryGrowth is null && _pendingActiveSkill is null && _pendingCombatSkill is null;
    private void OpenTaskJournal()
    {
        if (_quest283View == "npc" || _pendingQuest283 is not null && _quest283View != "journal") CloseQuest283();
        if (_adventureMovement?.GsMap == 204 || _quest283State is { Phase: "accepted" or "completed" } && _starterStoryReply?.State is null) { OpenQuest283Journal(); return; }
        CancelFactionTravelNavigation();
        if (_starterStoryView == "journal") { CloseStarterStory(); return; }
        if (!TaskJournalReadAvailable || !CanSendStarterStory(StarterStoryOp.StateRequest))
        { _ui.SetAdventureNotice("请先停止行走并等待当前操作结束，再打开任务日志"); return; }
        CloseActiveSkills(); CloseCombatSkills(); CloseStarterStory();
        _starterStoryView = "journal"; RequestStarterStoryState();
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
        OpenStarterNpc(contact.Key); // Existing live contact/session/admission path.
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
        // Send only the normal server-validated movement intent. Never teleport,
        // auto-talk/accept/finish, infer a missing map, or navigate a gated task.
        CloseStarterStory(); MoveAdventure(contact.Position);
        _ui.SetAdventureNotice("前往" + contact.Name + "；到达后按 E 交谈");
    }
}
