using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record StoredRootMedicineExecutionV2(
    [property:JsonRequired] long LegacyRevision,[property:JsonRequired] string LegacySha256,
    [property:JsonRequired] IReadOnlyList<MobileRootMedicineUseReceipt> Uses);
internal static partial class MobileRootMedicinePolicy
{
    internal static IEnumerable<MobileRootMedicineUseReceipt> AllUses(StoredMobileRootMedicine owner)=>owner.Uses.Concat(owner.ExecutionV2?.Uses??[]).Concat(owner.ConfiguredV3?.Uses??[]);
    internal static long LatestUseMs(StoredMobileRootMedicine owner)=>AllUses(owner).LastOrDefault()?.AcceptedMs??0;
    private static string LegacyDigest(StoredMobileRootMedicine owner,long revision)=>Convert.ToHexString(SHA256.HashData(
        JsonSerializer.SerializeToUtf8Bytes(owner with{Version=1,Revision=revision,ExecutionV2=null},BusinessStore.Json))).ToLowerInvariant();
    private static bool VersionShape(StoredMobileRootMedicine owner)
    {
        if(owner.Uses is null)return false;
        if(owner.Version==3)return Version3Shape(owner);
        if(owner.ConfiguredV3 is not null)return false;
        if(owner.Version==1)return owner.ExecutionV2 is null&&owner.Uses.All(u=>u is not null&&u.PolicyVersion==1&&u.Execution is null);
        return owner.Version==2&&owner.ExecutionV2 is{} v&&v.Uses is{Count:>=1 and<=200}&&
            v.LegacyRevision==1L+owner.Uses.Count&&v.LegacySha256==LegacyDigest(owner,v.LegacyRevision)&&
            owner.Uses.All(u=>u is not null&&u.PolicyVersion==1&&u.Execution is null)&&v.Uses.All(u=>u is not null&&u.PolicyVersion==2&&u.Execution is not null);
    }
    internal static MobileRootMedicineUseReceipt StageUseV2(OnlineState next,uint id,int generation,string operation,string requestHash,
        long now,long expectedMedicineRevision,MobileRootMedicineItem expectedItem,int expectedHp,int maxHp,int expectedMp,int maxMp,
        string movementSession,int mapId,MobileMedicineExecution execution)
    {
        var m=Require(next,id,generation,operation,requestHash,now,movementSession,mapId);
        var owner=m.RootMedicine??throw new InvalidOperationException("root_medicine_not_supplied");
        if(AllUses(owner).FirstOrDefault(u=>u.OperationId==operation) is{} prior)
        {if(prior.RequestHash!=requestHash)throw new InvalidOperationException("root_medicine_replay_conflict");return prior;}
        if(owner.Version==3)throw new InvalidOperationException("root_medicine_v3_required");
        if(owner.Grant.OperationId==operation)throw new InvalidOperationException("root_medicine_operation_conflict");
        RequireAvailable(next,id,m,now);
        if(owner.Revision!=expectedMedicineRevision||!MobileRootMedicineContract.IsItemValid(expectedItem,id)||
            Items(next,id).SingleOrDefault(i=>i.SourceInstanceId==expectedItem.SourceInstanceId)!=expectedItem||
            m.Resources.Hp!=expectedHp||m.Resources.MaxHp!=maxHp||m.Resources.Mp!=expectedMp||m.Resources.MaxMp!=maxMp)
            throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
        if(!MobileRootMedicineV2Contract.Matches(execution,expectedItem)||MobileMedicineDefinitionRegistry.For(expectedItem.SourceInstanceId)!=execution)
            throw new InvalidOperationException("root_medicine_execution_changed");
        int count=AllUses(owner).Count();if(count>=MobileRootMedicineContract.MaximumUses)throw new InvalidOperationException("root_medicine_exhausted");
        var(afterHp,afterMp)=MobileRootMedicineV2Contract.Apply(execution,expectedHp,expectedMp);
        var r=NextRevisions(next,id,m);MobileRootMedicineItem? after=expectedItem.Count==1?null:expectedItem with{Count=expectedItem.Count-1};
        var use=new MobileRootMedicineUseReceipt(MobileRootMedicineV2Contract.PolicyId,2,count+1L,operation,requestHash,id,generation,movementSession,mapId,now,
            owner.Revision,checked(owner.Revision+1),expectedItem,after,expectedHp,afterHp,maxHp,expectedMp,afterMp,maxMp,r.Player,r.Actor,r.Metric){Execution=execution};
        var extension=owner.ExecutionV2??new(owner.Revision,LegacyDigest(owner,owner.Revision),[]);
        var inventory=next.AdventurePlayers[id].Inventory;var item=inventory.Items[expectedItem.SourceInstanceId];
        item.Quantity--;if(item.Quantity==0){inventory.Items.Remove(item.InstanceId);inventory.BagSlots[(int)expectedItem.Slot]=0;}
        Publish(next,id,m,owner with{Version=2,Revision=use.RevisionAfter,ExecutionV2=extension with{Uses=[..extension.Uses,use]}},r,
            m.Resources with{Hp=afterHp,Mp=afterMp});return use;
    }
}
