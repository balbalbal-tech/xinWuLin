using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

// Synthetic accounting-only projections, not fabricated source combat traces.
// Full journal arithmetic and real TCP supply are tested separately.
internal static class GasHistoryChecks
{
    internal static int Run()
    {
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks++;Console.WriteLine("PASS GAS_HISTORY "+name);}
        const uint id=1;
        var old=new StoredMobileTumoCast{Sequence=1,DefinitionId=MobilePlayerRootExtensionContract.WuyingDefinitionId,
            Status="resolved",AcceptedMs=10,EndedMs=11,RootImpact=new()};
        for(int count=0;count<=3;count++)
        {
            var current=new StoredMobileTumoCast{Sequence=2,DefinitionId=MobilePlayerRootBatch2Contract.WuyingDefinitionId,
                Status=count==3?"resolved":"cancelled",AcceptedMs=20,EndedMs=21,
                WuyingThree=MobileWuyingThreePolicy.Create() with{Impacts=Enumerable.Range(1,count).Select(i=>
                    new StoredMobileWuyingThreeImpact{Ordinal=i,SourceSkillId=MobileWuyingThreePolicy.SourceFor(i),
                        ElapsedFromFirstMs=MobileWuyingThreePolicy.DelayFor(i),Impact=new()}).ToList()}};
            var before=new MobileBladeGasState(MobileLuohanRootContract.GasPolicyId,1,4,10,3);
            var after=new MobileBladeGasState(MobileBladeGasSupplyContract.GasPolicyId,1,10,10,4);
            long expected=6+count; // initial1 + two admissions + old1/newN impacts + two terminals.
            var receipt=new MobileBladeGasSupplyReceipt(MobileBladeGasSupplyContract.PolicyId,1,1,
                new string('a',64),new string('b',64),id,1,new string('c',32),8,22,2,
                expected,expected+1,before,6,after);
            var owner=new StoredMobileTumoCasts{Character=id,Generation=1,Revision=expected+1,
                Casts=[old,current],GasSupplies=[receipt],Gas=10,GasRevision=4,GasPolicyId=after.PolicyId};
            string raw=JsonSerializer.Serialize(owner,BusinessStore.Json);
            void Replay(StoredMobileTumoCasts candidate)
            {
                int cursor=0,gas=4;long revision=3;string policy=before.PolicyId;
                MobileBladeGasSupplyStorePolicy.ConsumeAfter(candidate,id,1,2,ref cursor,ref gas,ref revision,ref policy);
                Check(cursor==1&&gas==10&&revision==4&&policy==after.PolicyId,"exact_refill_after_prefix_"+count);
            }
            Replay(owner);
            Replay(owner); // Cold replay checks; neither call mutates the saved owner.
            Check(JsonSerializer.Serialize(owner,BusinessStore.Json)==raw,"replay_does_not_rewrite_history_"+count);
            void Reject(StoredMobileTumoCasts bad,string name)
            {
                bool rejected=false;int cursor=0,gas=4;long revision=3;string policy=before.PolicyId;
                try{MobileBladeGasSupplyStorePolicy.ConsumeAfter(bad,id,1,2,ref cursor,ref gas,ref revision,ref policy);}
                catch(InvalidDataException e){rejected=e.Message=="blade_gas_supply_history";}
                Check(rejected&&cursor==0&&gas==4&&revision==3&&policy==before.PolicyId,name+"_"+count);
            }
            Reject(owner with{GasSupplies=[receipt with{OwnerRevisionBefore=expected+1,OwnerRevisionAfter=expected+2}]},"reject_revision_inflation");
            if(count>0)Reject(owner with{GasSupplies=[receipt with{OwnerRevisionBefore=6,OwnerRevisionAfter=7}]},"reject_old_two_slot_undercount");
            Reject(owner with{GasSupplies=[receipt with{GasBefore=before with{Current=5},GasAdded=5}]},"reject_gas_rewrite");
            Reject(owner with{Casts=[old,current with{Status="pending",EndedMs=0}]},"reject_pending_refill");
            var next=current with{Sequence=3,AcceptedMs=30,EndedMs=31};
            long nextRevision=9+2*count; // initial + three admissions + two v2 prefixes + old hit + three terminals + prior supply.
            var second=receipt with{Sequence=2,OperationId=new string('d',64),AcceptedMs=32,AfterCastSequence=3,
                OwnerRevisionBefore=nextRevision,OwnerRevisionAfter=nextRevision+1,
                GasBefore=after with{Current=7,Revision=5},GasAdded=3,GasAfter=after with{Revision=6}};
            var mixed=owner with{Casts=[old,current,next],GasSupplies=[receipt,second]};
            int supplyIndex=1,gasValue=7;long gasRevision=5;string gasPolicy=after.PolicyId;
            MobileBladeGasSupplyStorePolicy.ConsumeAfter(mixed,id,1,3,ref supplyIndex,ref gasValue,ref gasRevision,ref gasPolicy);
            Check(supplyIndex==2&&gasValue==10&&gasRevision==6,"second_refill_counts_prior_supply_and_all_segments_"+count);
        }
        Console.WriteLine("GAS_HISTORY_FINALPASS "+checks);return checks;
    }
}
