using System.Diagnostics.CodeAnalysis;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Pure cut ordering and cast-balance replay; no root, store, clock, network or save execution.
internal static partial class OrdinaryEarlyGasRecoveryPolicy
{
    internal const string Id=Jianxia2.Shared.OrdinaryEarlyGasContract.Policy;
    internal const int WaitMs=10000;
    private static void Require([DoesNotReturnIf(false)]bool ok,string code)
    {if(!ok)throw new InvalidDataException("ordinary_early_gas_"+code);}
    // Compare before cuts. Every participating mutation consumes one revision in all three domains.
    internal static bool Ordered(StoredOrdinaryEarlyGasRecovery r,long actor,long player,long combat,long time)
    {
        var q=r.Intent;
        return q.ExpectedCombatRevision<combat
            ?q.ExpectedActorRevision<actor&&q.ExpectedPlayerRevision<player&&r.AcceptedUnixMs<=time
            :q.ExpectedCombatRevision>combat&&q.ExpectedActorRevision>actor&&q.ExpectedPlayerRevision>player&&r.AcceptedUnixMs>=time;
    }
    // Called only by the authenticated full cast replay, immediately after its terminal cast.
    internal static void Advance(StoredOrdinaryEarlyGasRecovery? r,StoredOrdinaryGasRecoveries? later,
        long completedSequence,long lastCompletedMs,ref int gas)
    {
        if(r is null||r.Intent.CastSequenceCut!=completedSequence)return;
        Require(!(later?.Receipts??[]).Any(x=>x.Intent.CastSequenceCut==completedSequence),"double_credit_cut");
        Require(gas==0&&r.GasBefore==0&&r.GasAfter==10&&lastCompletedMs>=0&&
            lastCompletedMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-WaitMs&&
            r.AcceptedUnixMs>=lastCompletedMs+WaitMs,"zero_balance_before_credit");
        gas=10;
    }
}
