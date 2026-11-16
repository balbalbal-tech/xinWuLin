using Godot;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW focus continuity after this explicit history-filter rebuild only.
    private void RestoreTaskJournalHistoryFilterFocus(StarterStoryState state,long previousEpoch,int phase)
    {
        var current=_journalHistoryFilterChoice;var panel=_sourcePanel;
        if(_journalRenderEpoch!=previousEpoch+1||Page!="adventure"||_section!="starter-journal"||_starterBusy||
            _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||_journalHistoryRevision!=state.Revision||
            _journalHistoryPhase!=phase||_journalHistorySelected!=0||current is null||panel is null||
            !GodotObject.IsInstanceValid(current)||current.IsQueuedForDeletion()||
            !GodotObject.IsInstanceValid(panel)||panel.IsQueuedForDeletion()||!panel.IsInsideTree()||!panel.IsVisibleInTree()||
            !current.IsInsideTree()||!current.IsVisibleInTree()||current.Disabled||!panel.IsAncestorOf(current))return;
        // Do not steal a newer explicit focus choice made during synchronous rebuilding.
        var focus=current.GetViewport()?.GuiGetFocusOwner();
        if(focus is not null&&!ReferenceEquals(focus,current))return;
        current.GrabFocus(); // Last operation: focus callbacks may replace this panel.
    }
}
