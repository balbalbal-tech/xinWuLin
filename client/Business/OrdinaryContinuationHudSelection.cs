using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Independent, explicit local preference over already confirmed historical data.
internal sealed class OrdinaryContinuationHudSelection
{
    private (uint Character,int Generation,int GsMap,int ClientMap,string Session)? owner;
    private long revision;
    internal int Selection { get; private set; } // zero is explicitly not tracking; never automatic.
    internal StarterStoryState? State { get; private set; }
    internal bool InScope => owner is { GsMap:100, ClientMap:10025 };
    internal bool ObserveOwner(uint character,int generation,int gsMap,int clientMap,string session)
    {
        var next=(character,generation,gsMap,clientMap,session);
        if(owner==next)return false;
        Reset();owner=next;
        return true;
    }
    internal bool Observe(StarterStoryState state)
    {
        if(!InScope||owner is not{} o||o.Character==0||o.Generation<1||string.IsNullOrEmpty(o.Session)||
            state.CharacterId!=o.Character||state.Generation!=o.Generation||state.Revision<1||state.Revision<revision||!OrdinaryContinuationJournalRules.Valid(state))return false;
        revision=state.Revision;State=state;
        if(state.ContinuationJournal?.Rows.Any(r=>r.TaskId==Selection)!=true)Selection=0;
        return true;
    }
    internal bool Choose(StarterStoryState shown,int taskId)
    {
        if(!InScope||!ReferenceEquals(shown,State)||taskId!=0&&shown.ContinuationJournal?.Rows.Any(r=>r.TaskId==taskId)!=true)return false;
        Selection=taskId;return true;
    }
    internal OrdinaryContinuationJournalRow? Selected => State?.ContinuationJournal?.Rows.SingleOrDefault(r=>r.TaskId==Selection);
    internal void ClearSelection()=>Selection=0;
    internal void Reset(){owner=null;revision=0;Selection=0;State=null;}
}
