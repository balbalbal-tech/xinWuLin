namespace Jianxia2.Shared;
public sealed record MobileTaskCashAction(int SourceId,int Amount);
public sealed record MobileTaskCashCapability(int TaskId,string TaskDefinitionIdentity,IReadOnlyList<MobileTaskCashAction> Accept,IReadOnlyList<MobileTaskCashAction> Finish);
public sealed record MobileTaskCashReceipt(int Sequence,uint OwnerId,int OwnerGeneration,int TaskId,string TaskDefinitionIdentity,bool Finish,
    long PlayerRevision,long AcceptedMs,long Before,long Award,long After);
public sealed record MobileTaskCashTaskState(int TaskId,bool Accepted,bool Completed);
public static class MobileTaskCashContract
{
    public static bool CapabilitiesValid(IReadOnlyList<MobileTaskCashCapability>? caps)=>caps is{Count:>0 and <=64}&&
        caps.All(c=>c is not null&&c.TaskId>0&&SourceItemGrantContract.Hash(c.TaskDefinitionIdentity)&&Actions(c.Accept)&&Actions(c.Finish))&&caps.Select(c=>c.TaskId).Distinct().Count()==caps.Count;
    private static bool Actions(IReadOnlyList<MobileTaskCashAction>? a)=>a is{Count:<=32}&&a.All(x=>x is not null&&x.SourceId>0&&x.Amount>0)&&a.Select(x=>x.SourceId).Distinct().Count()==a.Count;
    public static bool IsPossibleBalance(IReadOnlyList<MobileTaskCashCapability>? caps,long value)
    {
        if(!CapabilitiesValid(caps)||value<0)return false;
        var balances=new HashSet<long>{0};
        foreach(var c in caps!)
        {
            long accept=c.Accept.Sum(a=>(long)a.Amount),finish=c.Finish.Sum(a=>(long)a.Amount);
            var next=new HashSet<long>();foreach(long previous in balances){next.Add(previous);next.Add(previous+accept);next.Add(previous+accept+finish);}
            if(next.Count>4096)return false;balances=next;
        }
        return balances.Contains(value);
    }
    public static long Maximum(IReadOnlyList<MobileTaskCashCapability> caps)=>CapabilitiesValid(caps)?caps.Sum(c=>c.Accept.Concat(c.Finish).Sum(a=>(long)a.Amount)):-1;
    public static bool Validate(IReadOnlyList<MobileTaskCashCapability>? caps,IReadOnlyList<MobileTaskCashReceipt>? receipts,
        IReadOnlyList<MobileTaskCashTaskState>? tasks,uint owner,int generation,long revision,long cash)
    {
        if(!CapabilitiesValid(caps)||receipts is null||tasks is null||owner==0||generation<1||revision<1||cash<0||receipts.Count>128||
            receipts.Any(r=>r is null)||tasks.Any(t=>t is null)||tasks.Select(t=>t.TaskId).Distinct().Count()!=tasks.Count)return false;
        long balance=0,lastRevision=0,lastTime=0;int sequence=0;var accepted=new HashSet<int>();var completed=new HashSet<int>();
        foreach(var r in receipts)
        {
            var c=caps!.SingleOrDefault(c=>c.TaskId==r.TaskId);
            if(c is null||r.Sequence!=++sequence||r.OwnerId!=owner||r.OwnerGeneration!=generation||r.TaskDefinitionIdentity!=c.TaskDefinitionIdentity||
                r.PlayerRevision<=lastRevision||r.PlayerRevision>revision||r.AcceptedMs<lastTime||r.Before!=balance||r.Award!=(r.Finish?c.Finish:c.Accept).Sum(a=>(long)a.Amount))return false;
            if(r.Finish){if(!accepted.Remove(r.TaskId)||!completed.Add(r.TaskId))return false;}else if(completed.Contains(r.TaskId)||!accepted.Add(r.TaskId))return false;
            balance+=r.Award;if(r.After!=balance)return false;lastRevision=r.PlayerRevision;lastTime=r.AcceptedMs;
        }
        return balance==cash&&tasks.All(t=>t.Accepted==accepted.Contains(t.TaskId)&&t.Completed==completed.Contains(t.TaskId))&&
            accepted.Concat(completed).All(id=>tasks.Any(t=>t.TaskId==id));
    }
}
