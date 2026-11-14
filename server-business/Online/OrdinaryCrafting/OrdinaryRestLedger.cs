namespace Jianxia2.BusinessHost.OrdinaryCrafting;

// Projection from an already independently validated crafting receipt. Does not
// replace original source/product/skill/position/owner/receipt validation.
internal sealed record CraftStaminaProjection(string Id,int RecipeId,long StartActorRevision,long StartPlayerRevision,
    long TerminalActorRevision,long TerminalPlayerRevision,string Status,string CancelId="");
internal static class OrdinaryRestLedger
{
    private sealed record Event(long Actor,long Player,int Kind,int Delta,RestRecord? Rest,string Id);
    internal static bool Validate(int policyVersion,uint character,int generation,int stamina,
        IReadOnlyList<CraftStaminaProjection> crafts,IReadOnlyList<RestRecord> rests)
    {
        if(policyVersion!=OrdinaryRestModel.Version||character==0||generation<1||stamina is <0 or >100||crafts.Count>128||rests.Count>64)return false;
        HashSet<string> ids=[];List<Event> events=[];
        long craftActor=0,craftPlayer=0;bool craftPending=false;
        foreach(var c in crafts.OrderBy(x=>x.StartPlayerRevision))
        {
            if(!OrdinaryRestModel.Id(c.Id)||!ids.Add(c.Id)||c.RecipeId is not (1 or 2)||c.StartActorRevision<1||c.StartPlayerRevision<1)return false;
            if(craftPending||c.StartActorRevision<=craftActor||c.StartPlayerRevision<=craftPlayer)return false;
            if(c.CancelId!=""&&(c.Status!="cancelled"||!OrdinaryRestModel.Id(c.CancelId)||!ids.Add(c.CancelId)))return false;
            int cost=c.RecipeId==1?2:10;
            events.Add(new(c.StartActorRevision,c.StartPlayerRevision,0,-cost,null,c.Id));
            if(c.Status=="pending") {craftPending=true;if(c.TerminalActorRevision!=0||c.TerminalPlayerRevision!=0)return false;}
            else if(c.Status is "completed" or "cancelled")
            {
                if(c.TerminalActorRevision<=c.StartActorRevision||c.TerminalPlayerRevision<=c.StartPlayerRevision)return false;
                events.Add(new(c.TerminalActorRevision,c.TerminalPlayerRevision,1,c.Status=="cancelled"?cost:0,null,c.Id));
                craftActor=c.TerminalActorRevision;craftPlayer=c.TerminalPlayerRevision;
            }
            else return false;
        }
        long previousRestTerminalActor=0,previousRestTerminalPlayer=0,previousRestTerminalUtc=0;int pending=0;
        Dictionary<string,long> epochTerminalMonotonic=[];
        // Persisted order is authoritative: never sort away a hidden pending record.
        foreach(var r in rests)
        {
            var c=r.Start;
            if(!OrdinaryRestModel.Id(c.Id)||c.RestId!=c.Id||!ids.Add(c.Id)||c.Character!=character||c.Generation!=generation||
                c.ActorRevision<1||c.PlayerRevision<1||c.ActorRevision>long.MaxValue-2||c.PlayerRevision>long.MaxValue-2||
                c.ActorRevision<previousRestTerminalActor||c.PlayerRevision<previousRestTerminalPlayer||pending!=0||
                r.StartHash!=OrdinaryRestModel.Hash(c,"start")||r.StaminaAtStart is <0 or >=100||
                r.OwnerSession is not {Length:>0 and <=128}||!OrdinaryRestModel.Id(r.ExecutionEpoch)||r.Position is not {Length:>0 and <=256}||
                r.StartedUtcMs<0||r.StartedUtcMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-10000||r.StartedMonotonicMs<0||r.StartedMonotonicMs>long.MaxValue-10000)return false;
            if(r.StartedUtcMs<previousRestTerminalUtc||epochTerminalMonotonic.TryGetValue(r.ExecutionEpoch,out var previousMono)&&r.StartedMonotonicMs<previousMono)return false;
            events.Add(new(c.ActorRevision+1,c.PlayerRevision+1,2,0,r,c.Id));
            if(r.Status=="pending")
            {
                pending++;if(r.Reason!=""||r.Credit!=0||r.StaminaAtTerminal!=0||r.TerminalActorRevision!=0||r.TerminalPlayerRevision!=0||r.TerminalUtcMs!=0||r.TerminalMonotonicMs!=0||r.Cancel is not null||r.CancelHash!="")return false;
                continue;
            }
            if(r.TerminalActorRevision<c.ActorRevision+2||r.TerminalPlayerRevision<c.PlayerRevision+2||r.TerminalUtcMs<r.StartedUtcMs||r.TerminalUtcMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||r.TerminalMonotonicMs<r.StartedMonotonicMs||r.StaminaAtTerminal is <0 or >100)return false;
            previousRestTerminalActor=r.TerminalActorRevision;previousRestTerminalPlayer=r.TerminalPlayerRevision;
            previousRestTerminalUtc=r.TerminalUtcMs;epochTerminalMonotonic[r.ExecutionEpoch]=r.TerminalMonotonicMs;
            if(r.Status=="completed")
            {
                if(r.Reason!=""||r.Cancel is not null||r.CancelHash!=""||r.TerminalActorRevision!=c.ActorRevision+2||r.TerminalPlayerRevision!=c.PlayerRevision+2||
                    r.TerminalUtcMs-r.StartedUtcMs<10000||r.TerminalMonotonicMs-r.StartedMonotonicMs<10000||r.StaminaAtTerminal!=r.StaminaAtStart||r.Credit!=Math.Min(20,100-r.StaminaAtTerminal))return false;
            }
            else if(r.Status=="cancelled")
            {
                if(r.Credit!=0||r.Reason is not ("rest_cancelled" or "rest_owner_interrupted" or "rest_clock_interrupted" or "rest_activity_interrupted" or "rest_revision_interrupted"))return false;
                if(r.Reason=="rest_cancelled")
                {
                    if(r.Cancel is not {} cancel||!OrdinaryRestModel.Id(cancel.Id)||!ids.Add(cancel.Id)||cancel.RestId!=c.Id||cancel.Character!=character||cancel.Generation!=generation||cancel.ActorRevision!=r.TerminalActorRevision-1||cancel.PlayerRevision!=r.TerminalPlayerRevision-1||r.CancelHash!=OrdinaryRestModel.Hash(cancel,"cancel"))return false;
                }
                else if(r.Cancel is not null||r.CancelHash!="")return false;
            }
            else return false;
            events.Add(new(r.TerminalActorRevision,r.TerminalPlayerRevision,3,r.Credit,r,c.Id));
        }
        long actor=0,player=0;int balance=100;string? activeCraft=null,activeRest=null;
        foreach(var e in events.OrderBy(e=>e.Player))
        {
            if(e.Actor<=actor||e.Player<=player)return false;
            switch(e.Kind)
            {
                case 0: if(activeCraft is not null||activeRest is not null)return false;activeCraft=e.Id;break;
                case 1: if(activeCraft!=e.Id||activeRest is not null)return false;activeCraft=null;break;
                case 2: if(activeCraft is not null||activeRest is not null)return false;activeRest=e.Id;break;
                case 3: if(activeRest!=e.Id||activeCraft is not null)return false;activeRest=null;break;
                default:return false;
            }
            if(e.Rest is {} r&&(e.Kind==2?balance!=r.StaminaAtStart:balance!=r.StaminaAtTerminal))return false;
            balance+=e.Delta;if(balance is <0 or >100)return false;actor=e.Actor;player=e.Player;
        }
        return balance==stamina;
    }
}
