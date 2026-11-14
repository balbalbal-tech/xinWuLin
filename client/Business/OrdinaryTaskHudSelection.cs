using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Local display preference only. Caller supplies already validated snapshots.
internal sealed class OrdinaryTaskHudSelection
{
    private (uint Character,int Generation,int GsMap,int ClientMap,string Session)? owner;
    private long revision;
    internal int Selection {get;private set;} // 0 automatic, -1 explicitly off, >0 exact task.
    internal StarterStoryState? State {get;private set;}
    internal bool InScope=>owner is {GsMap:100,ClientMap:10025};
    internal bool ObserveOwner(uint character,int generation,int gsMap,int clientMap,string session,long playerRevision)
    {
        var next=(character,generation,gsMap,clientMap,session);
        bool changed=owner!=next;
        if(changed){Reset();owner=next;}
        if(character==0||generation<1||string.IsNullOrEmpty(session)||playerRevision<1||!InScope){State=null;return true;}

        // Same-scope movement/player revisions do not invalidate historical task display.
        // Only owner/map/session retirement clears it; a normal new task reply updates it.
        return changed;
    }
    internal bool Observe(StarterStoryState state)
    {
        if(!InScope||owner is not{} o||state.CharacterId!=o.Character||state.Generation!=o.Generation||state.Revision<revision)return false;
        revision=state.Revision;State=state;return true;
    }
    internal bool Choose(StarterStoryState shown,int taskId)
    {
        if(!ReferenceEquals(shown,State)||!InScope||taskId < -1)return false;
        if(taskId>0&&!shown.Tasks.Any(t=>t.TaskId==taskId&&t.Accepted&&!t.Completed))return false;
        Selection=taskId;return true;
    }
    internal StarterStoryTaskState? SelectedTask=>State is not{} s||Selection==-1?null:
        Selection==0?s.Tasks.Where(t=>t.Accepted&&!t.Completed).OrderBy(t=>t.TaskId).FirstOrDefault():
        s.Tasks.SingleOrDefault(t=>t.TaskId==Selection&&t.Accepted&&!t.Completed);
    internal void Reset(){owner=null;revision=0;Selection=0;State=null;}
}
