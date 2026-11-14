using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;
internal sealed partial class OrdinaryCraftingService
{
    private OrdinaryRestState? RestView(OrdinaryCraftingCaller caller,StoredAdventurePlayer p,LearningActor a)
    {
        if(p.RestCreation is null)return null;
        var c=p.OrdinaryCrafting;
        if(!OrdinaryRestCreationPolicy.Known(p.RestCreation.Intent)||c is not null&&!OrdinaryCraftingRestHistory.PolicyMatches(state,p,c))
            throw new InvalidDataException("rest_projection_policy");
        var history=c?.RestReceipts;
        var pending=OrdinaryCraftingRestHistory.Pending(p);
        var last=history?.LastOrDefault(r=>r.Status!="pending");
        string start=!restEnabled?"rest_not_enabled":c is null?"rest_full_initial_stamina":
            !IsSaved||!otherSaved()?"rest_save_pending":authorize(caller,true)??"";
        string cancel=pending is null?"rest_not_pending":!IsSaved||!otherSaved()?"rest_save_pending":authorize(caller,false)??"";
        if(c is not null)
        {
            try
            {
                var observation=ObserveRest(caller,p,a);
                if(start.Length==0)start=p.Revision>AdventureInitialPolicy.MaximumRevision-2?"rest_revision_exhausted":OrdinaryRestModel.PreviewStart(history!,observation);
                if(cancel.Length==0&&(pending!.OwnerSession!=observation.OwnerSession||pending.ExecutionEpoch!=observation.ExecutionEpoch))cancel="rest_cancel_stale";
            }
            catch(Exception e) when(e is OverflowException or InvalidOperationException){start="rest_clock_unsupported";cancel="rest_clock_unsupported";}
        }
        return new(OrdinaryRestDefinitions.Identity,start.Length==0,start,cancel.Length==0,cancel,
            OrdinaryRestModel.MaximumAttempts-(history?.Count??0),
            pending is null?null:new(pending.Start.Id,pending.StartedUtcMs,checked(pending.StartedUtcMs+OrdinaryRestModel.DurationMs)),
            last is null?null:new(last.Start.Id,last.Status,last.Reason,last.Credit,last.TerminalActorRevision,last.TerminalPlayerRevision,last.Cancel?.Id));
    }
}
