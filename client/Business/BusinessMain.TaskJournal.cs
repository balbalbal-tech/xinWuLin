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
        if (_starterStoryView == "journal") { CloseStarterStory(); return; }
        if (!TaskJournalReadAvailable || !CanSendStarterStory(StarterStoryOp.StateRequest))
        { _ui.SetAdventureNotice("请先停止行走并等待当前操作结束，再打开任务日志"); return; }
        CloseActiveSkills(); CloseCombatSkills(); CloseStarterStory();
        _starterStoryView = "journal"; RequestStarterStoryState();
    }
    private void NavigateTaskJournal(StarterStoryState displayed, int taskId)
    {
        // Retired row callbacks and cross-character displays cannot navigate.
        if (_starterStoryView != "journal" || !TaskJournalReadAvailable || !ReferenceEquals(displayed, _starterStoryReply?.State) ||
            !CanSendStarterStory(StarterStoryOp.StateRequest) || _adventureWorld is not { Saved: true } world ||
            world.CharacterId != displayed.CharacterId || world.CharacterGeneration != displayed.Generation ||
            world.Self.Revision != displayed.Revision || !CanSendAdventureMovement(AdventureMovementOp.Move)) return;
        var task = displayed.Tasks.SingleOrDefault(t => t.TaskId == taskId);
        var contact = task is null ? null : TaskJournalModel.Contact(task, world.Npcs);
        if (contact is null) return;
        // Send only the normal server-validated movement intent. Never teleport,
        // auto-talk/accept/finish, infer a missing map, or navigate a gated task.
        CloseStarterStory(); MoveAdventure(contact.Position);
        _ui.SetAdventureNotice("前往" + contact.Name + "；到达后按 E 交谈");
    }
}
