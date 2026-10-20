using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Explicit NEW button-only Gas restoration. No original medicine, NPC, HP/MP,
// runtime resource CAS, cooldown reset, RNG advance or monster reset is implied.
internal static class MobileBladeGasSupplyStorePolicy
{
    internal const int MaximumSupplies=MobileBladeGasSupplyContract.MaximumSupplies;
    private static bool HashText(string? value)=>value is{Length:64}&&value.All(char.IsAsciiHexDigit);

    internal static void ValidateShape(StoredMobileTumoCasts owner,uint id,int generation)
    {
        // Missing list/policy is the exact previously sealed catalog18 shape.
        var rows=owner.GasSupplies;
        if(rows is null)return;
        if(rows.Count>MaximumSupplies||rows.Any(r=>r is null)||
           rows.Select(r=>r.OperationId).Distinct().Count()!=rows.Count||
           rows.Any(r=>owner.Casts.Any(c=>c.OperationId==r.OperationId)))
            throw new InvalidDataException("blade_gas_supply_ledger");
        for(int i=0;i<rows.Count;i++)
        {
            var r=rows[i];
            if(!MobileBladeGasSupplyContract.IsReceiptValid(r)||r.Sequence!=i+1L||
               r.CharacterId!=id||r.Generation!=generation||!HashText(r.OperationId)||!HashText(r.RequestHash)||
               !MobileBladeRootCombatPolicy.IsEpoch(r.MovementSession)||r.MapId is not(25 or 8)||r.AcceptedMs<0||
               r.AfterCastSequence<1||r.AfterCastSequence>owner.Casts.Count||
               i>0&&(r.AfterCastSequence<=rows[i-1].AfterCastSequence||r.AcceptedMs<rows[i-1].AcceptedMs))
                throw new InvalidDataException("blade_gas_supply_receipt");
        }
    }

    // Replay only the gas accounting. This never performs a live refill while
    // loading a save, and never modifies any frozen accepted/impact receipt.
    internal static void ConsumeAfter(StoredMobileTumoCasts owner,uint id,int generation,int afterSequence,
        ref int supplyIndex,ref int gasValue,ref long gasRevision,ref string gasPolicy)
    {
        var rows=owner.GasSupplies;
        if(rows is null||supplyIndex>=rows.Count)return;
        var r=rows[supplyIndex];
        if(r.AfterCastSequence<afterSequence)throw new InvalidDataException("blade_gas_supply_order");
        if(r.AfterCastSequence!=afterSequence)return;
        if(afterSequence<1)throw new InvalidDataException("blade_gas_supply_initial_full");
        var previous=owner.Casts[afterSequence-1];
        var next=afterSequence<owner.Casts.Count?owner.Casts[afterSequence]:null;
        long expectedOwnerRevision=checked(1L+afterSequence+supplyIndex+
            owner.Casts.Take(afterSequence).Sum(c=>MobileBladeRootCombatPolicy.Impacts(c).Count+
                (c.Status=="pending"?0:1)+MobileOrdinaryRootCastPolicy.EventCount(c)));
        var before=new MobileBladeGasState(gasPolicy,1,gasValue,10,gasRevision);
        var after=new MobileBladeGasState(MobileBladeGasSupplyContract.GasPolicyId,1,10,10,checked(gasRevision+1));
        if(r.CharacterId!=id||r.Generation!=generation||previous.Status=="pending"||
           r.AcceptedMs<previous.EndedMs||next is not null&&r.AcceptedMs>next.AcceptedMs||
           gasValue is <0 or >=10||r.GasBefore!=before||r.GasAfter!=after||r.GasAdded!=10-gasValue||
           r.OwnerRevisionBefore!=expectedOwnerRevision||r.OwnerRevisionAfter!=checked(expectedOwnerRevision+1))
            throw new InvalidDataException("blade_gas_supply_history");
        gasValue=10;gasRevision=after.Revision;gasPolicy=after.PolicyId;supplyIndex++;
    }

    // Caller supplies an actual captured same-owner/current-scope lease and
    // keeps that validator through the existing whole-save publication hold.
    internal static MobileBladeGasSupplyReceipt StageSupply(OnlineState next,uint id,int generation,
        string operation,string requestHash,long now,long expectedGasRevision,int expectedGasCurrent,
        long expectedOwnerRevision,string movementSession,int mapId)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(next)||!MobileTumoDemoPolicy.Eligible(next,id)||
           next.AdventurePlayers[id].CharacterGeneration!=generation||!HashText(operation)||!HashText(requestHash)||now<0)
            throw new InvalidOperationException("blade_gas_supply_owner");
        MobileTumoDemoPolicy.Validate(next);
        var owner=next.MobileTumoCasts![id];
        if(owner.GasSupplies?.FirstOrDefault(r=>r.OperationId==operation) is{} prior)
        {
            if(prior.RequestHash!=requestHash)throw new InvalidOperationException("blade_gas_supply_replay_conflict");
            return prior; // Replay precedes pending/full/revision/time gates.
        }
        if(owner.Casts.Any(c=>c.OperationId==operation))throw new InvalidOperationException("blade_gas_supply_operation_conflict");
        if(!MobileBladeRootCombatPolicy.IsEpoch(movementSession)||mapId is not(25 or 8))
            throw new InvalidOperationException("blade_gas_supply_scope");
        if(owner.Casts.LastOrDefault() is{Status:"pending"})throw new InvalidOperationException(MobileBladeGasSupplyContract.PendingError);
        var before=MobileTumoDemoPolicy.Gas(next,id)??throw new InvalidOperationException("blade_gas_supply_owner");
        if(before.Revision!=expectedGasRevision||before.Current!=expectedGasCurrent||owner.Revision!=expectedOwnerRevision)
            throw new InvalidOperationException(MobileBladeGasSupplyContract.StaleError);
        if(before.Current>=10)throw new InvalidOperationException(MobileBladeGasSupplyContract.FullError);
        if((owner.GasSupplies?.Count??0)>=MaximumSupplies||owner.Casts.Count==0)
            throw new InvalidOperationException("blade_gas_supply_capacity");
        if(now<MobileTumoDemoPolicy.MaximumAcceptedMs(next,id)||now<owner.Casts[^1].EndedMs)
            throw new InvalidOperationException("blade_gas_supply_clock_rollback");
        var after=new MobileBladeGasState(MobileBladeGasSupplyContract.GasPolicyId,1,10,10,checked(before.Revision+1));
        var receipt=new MobileBladeGasSupplyReceipt(MobileBladeGasSupplyContract.PolicyId,1,
            (owner.GasSupplies?.Count??0)+1L,operation,requestHash,id,generation,movementSession,mapId,now,
            owner.Casts.Count,owner.Revision,checked(owner.Revision+1),before,10-before.Current,after);
        next.MobileTumoCasts[id]=owner with{Revision=receipt.OwnerRevisionAfter,Gas=10,GasRevision=after.Revision,
            GasPolicyId=after.PolicyId,GasSupplies=[..(owner.GasSupplies??[]),receipt]};
        return receipt;
    }
}
