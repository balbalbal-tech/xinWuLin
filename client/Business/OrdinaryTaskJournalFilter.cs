using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal enum OrdinaryJournalFilter { All, Active, NotAccepted, Completed }
internal sealed class OrdinaryTaskJournalFilter
{
    private readonly Dictionary<OrdinaryJournalFilter,int> selections=new();
    internal OrdinaryJournalFilter Mode{get;private set;}
    internal bool SetMode(int value){if(value<0||value>3)return false;Mode=(OrdinaryJournalFilter)value;return true;}
    internal bool Includes(StarterStoryTaskState task)=>Mode switch{
        OrdinaryJournalFilter.Active=>task.Accepted&&!task.Completed,
        OrdinaryJournalFilter.NotAccepted=>!task.Accepted&&!task.Completed,
        OrdinaryJournalFilter.Completed=>task.Completed,_=>true};
    internal IReadOnlyList<StarterStoryTaskState> Rows(StarterStoryState state)=>TaskJournalModel.Ordered(state).Where(Includes).ToArray();
    internal int Select(StarterStoryState state)
    {
        var rows=Rows(state);
        if(selections.TryGetValue(Mode,out int intended))return rows.Any(t=>t.TaskId==intended)?intended:0;
        int first=rows.FirstOrDefault()?.TaskId??0;if(first!=0)selections[Mode]=first;return first;
    }
    internal bool Choose(StarterStoryState state,int id)
    {if(!state.Tasks.Any(t=>t.TaskId==id&&Includes(t)))return false;selections[Mode]=id;return true;}
    internal void Reset(){Mode=OrdinaryJournalFilter.All;selections.Clear();}
}
