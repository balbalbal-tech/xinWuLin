using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

internal sealed partial class OrdinaryCraftingService
{
    // Authoritative ordinary-root API. The explicit C wire adapter delegates here;
    // feature enablement never replaces owner, policy, replay or commit checks.
    private readonly HashSet<(uint Character,int Generation,string Request)> restInterrupted=[];
    private RestObservation ObserveRest(OrdinaryCraftingCaller caller,StoredAdventurePlayer p,LearningActor a)
    {
        long frequency=time.TimestampFrequency,timestamp=time.GetTimestamp();
        long mono=frequency>0&&timestamp>=0?checked((long)((decimal)timestamp*1000/frequency)):-1;
        bool admitted=authorize(caller,true) is null;
        return new(caller.CharacterId,caller.Generation,a.Revision,p.Revision,p.OrdinaryCrafting!.Stamina,
            caller.OwnerToken.ToString(CultureInfo.InvariantCulture),epoch,OrdinaryCraftingRestHistory.Position(p.Position),Now,mono,
            p.Hp>0,admitted,a.Travel is {FightState:0},admitted&&OrdinaryCraftingPolicy.Pending(p) is null&&
            p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is not {Completed:false});
    }
    private bool RestOwner(OrdinaryCraftingCaller caller,out StoredAdventurePlayer p,out LearningActor a,out string code)
    {
        if(!Owner(caller,out p,out a,out code))return false;
        if(p.RestCreation is null||p.OrdinaryCrafting is not{} c||!OrdinaryCraftingRestHistory.PolicyMatches(state,p,c))
        {code="rest_fresh_policy_required";return false;}
        return true;
    }
    private static bool CraftUsesId(StoredAdventurePlayer p,string id)=>p.OrdinaryCrafting!.Receipts.Any(r=>r.RequestId==id||r.CancelRequestId==id);
    internal OrdinaryCraftingResult StartRest(OrdinaryCraftingCaller caller,RestCommand request)
    {
        if(!RestOwner(caller,out var p,out var a,out var code))return Reject(code);
        if(request is null||CraftUsesId(p,request.Id))return Reject("rest_id_conflict");
        if(!restEnabled&&!p.OrdinaryCrafting!.RestReceipts!.Any(r=>r.Start.Id==request.Id&&r.StartHash==OrdinaryRestModel.Hash(request,"start")))
            return Reject("rest_not_enabled");
        if(!otherSaved()||!IsSaved)return Reject("rest_save_pending",false);
        try
        {
            BusinessStore.Validate(state);
            var observation=ObserveRest(caller,p,a);
            var plan=OrdinaryRestModel.Start(p.OrdinaryCrafting!.Version,p.OrdinaryCrafting.RestReceipts!,request,observation);
            return ApplyRest(caller,p,a,plan,null,true,()=>OrdinaryRestModel.Start(p.OrdinaryCrafting.Version,p.OrdinaryCrafting.RestReceipts!,request,ObserveRest(caller,p,a)));
        }
        catch(Exception e) when(e is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {return Reject("rest_admission_failed");}
    }
    internal OrdinaryCraftingResult CancelRest(OrdinaryCraftingCaller caller,RestCommand request)
    {
        if(!RestOwner(caller,out var p,out var a,out var code))return Reject(code);
        if(request is null||CraftUsesId(p,request.Id))return Reject("rest_id_conflict");
        if(!otherSaved()||!IsSaved)return Reject("rest_save_pending",false);
        try
        {
            BusinessStore.Validate(state);
            var history=p.OrdinaryCrafting!.RestReceipts!;
            var record=history.SingleOrDefault(r=>r.Start.Id==request.RestId);
            if(record is null)return Reject("rest_not_pending");
            var plan=OrdinaryRestModel.Cancel(record,request,ObserveRest(caller,p,a),history);
            return ApplyRest(caller,p,a,plan,record,false,()=>OrdinaryRestModel.Cancel(record,request,ObserveRest(caller,p,a),history));
        }
        catch(Exception e) when(e is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {return Reject("rest_admission_failed");}
    }
    private OrdinaryCraftingResult TickRest(OrdinaryCraftingCaller caller,StoredAdventurePlayer p,LearningActor a,bool interrupt)
    {
        var record=OrdinaryCraftingRestHistory.Pending(p);
        if(record is null)return Reject("rest_not_pending");
        if(interrupt)restInterrupted.Add((caller.CharacterId,caller.Generation,record.Start.Id));
        if(!otherSaved()||!IsSaved)return Reject("rest_save_pending",false);
        try
        {
            BusinessStore.Validate(state);
            RestPlan Reevaluate()
            {
                var observation=ObserveRest(caller,p,a);
                if(restInterrupted.Contains((caller.CharacterId,caller.Generation,record.Start.Id)))observation=observation with{NoPending=false};
                return OrdinaryRestModel.Advance(record,observation);
            }
            return ApplyRest(caller,p,a,Reevaluate(),record,false,Reevaluate);
        }
        catch(Exception e) when(e is InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {return Reject("rest_admission_failed");}
    }
    private OrdinaryCraftingResult ApplyRest(OrdinaryCraftingCaller caller,StoredAdventurePlayer held,LearningActor actor,
        RestPlan plan,RestRecord? previous,bool start,Func<RestPlan> reevaluate)
    {
        if(!plan.Accepted)return Reject(plan.Code);
        if(plan.Replay)return new(true,IsSaved&&otherSaved(),plan.Code,true);
        if(plan.Record is null||executing||faulted||!otherSaved())return Reject("rest_commit_unavailable",false);
        // A terminal spends the pending command already included in the aggregate.
        int reserve=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(held)+(start?2:0);
        if(actor.Revision>long.MaxValue-reserve||held.Revision>AdventureInitialPolicy.MaximumRevision-reserve)return Reject("rest_revision_exhausted");
        if(plan.NextActorRevision!=actor.Revision+1||plan.NextPlayerRevision!=held.Revision+1)return Reject("rest_proposal_revision");
        string? denial=authorize(caller,start||plan.Record.Status=="completed");if(denial is not null)return Reject(denial);
        long ar=actor.Revision,pr=held.Revision;var branch=held.OrdinaryCrafting!;executing=true;int published=0;bool handoff=false;
        try
        {
            BusinessStore.Validate(state);
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            var p=next.AdventurePlayers[caller.CharacterId];var a=next.Gameplay.Actors[caller.CharacterId];var rests=p.OrdinaryCrafting!.RestReceipts!;
            if(start)
            {
                if(previous is not null||rests.Any(r=>r.Start.Id==plan.Record.Start.Id))return Reject("rest_proposal_conflict");
                rests.Add(plan.Record);
            }
            else
            {
                int index=rests.FindIndex(r=>r.Start.Id==plan.Record.Start.Id);
                if(index<0||rests[index]!=previous||previous is not {Status:"pending"})return Reject("rest_proposal_conflict");
                rests[index]=plan.Record;
            }
            p.OrdinaryCrafting.Stamina=plan.NextStamina;p.Revision=plan.NextPlayerRevision;a.Revision=plan.NextActorRevision;
            BusinessStore.Validate(next);
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Reject("rest_snapshot_capacity");
            if(ar!=actor.Revision||pr!=held.Revision||!ReferenceEquals(branch,held.OrdinaryCrafting))return Reject("rest_revision_stale");
            denial=authorize(caller,start||plan.Record.Status=="completed");if(denial is not null)return Reject(denial);
            if(!otherSaved())return Reject("rest_save_pending",false);
            // Fresh server observation must still justify the same effect. Time may
            // advance, but no owner/activity/revision change may turn zero into credit.
            var fresh=reevaluate();
            if(!fresh.Accepted||fresh.Replay||fresh.Record is null||fresh.Record.Status!=plan.Record.Status||fresh.Record.Reason!=plan.Record.Reason||
                fresh.NextStamina!=plan.NextStamina||fresh.NextActorRevision!=plan.NextActorRevision||fresh.NextPlayerRevision!=plan.NextPlayerRevision)
                return Reject("rest_observation_changed");
            Action publish=()=>
            {
                if(++published!=1){faulted=true;return;}
                held.OrdinaryCrafting=p.OrdinaryCrafting;held.Revision=p.Revision;actor.Revision=a.Revision;
            };
            handoff=true;commit(next,publish);
            if(published!=1||faulted){faulted=true;return Reject("rest_commit_contract_failed",false);}
            return new(true,true,plan.Code);
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            if(handoff||published!=0)faulted=true;
            return Reject(faulted?"rest_commit_contract_failed":"rest_admission_failed",false);
        }
        finally{executing=false;}
    }
}
