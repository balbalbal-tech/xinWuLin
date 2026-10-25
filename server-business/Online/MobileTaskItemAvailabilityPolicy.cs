using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost;

// Only present under the trusted accept-only catalog opt-in. No client/save field
// can authorize this version or its source identities.
internal sealed record StoredMobileTaskItemAvailabilityProof(int Version,int TaskId,int ConditionSourceId,
    uint OwnerId,int OwnerGeneration,long PlayerRevision,string CatalogIdentity,string ItemCatalogIdentity,
    string TaskDefinitionIdentity,string DefinitionIdentity,int Genre,int Detail,int Particular,int Required,
    int Available,string PrefixIdentity);
internal static class MobileTaskItemAvailabilityPolicy
{
    internal const int ProofVersion=1;
    // Called by the actual replay loop only AFTER it has source/action-validated
    // every grant in this complete prefix and advanced eligible location events.
    internal static StoredMobileTaskItemAvailabilityProof? FromValidatedPrefix(StarterStoryMobileV2Catalog catalog,
        IReadOnlyList<SourceItemGrantReceipt> grants,IReadOnlyList<Jianxia2.Shared.SourceItemLocationReceipt> locations,
        uint owner,int generation,long revision,int taskId,StarterStoryCondition condition)
    {
        if(!catalog.AcceptItemAvailabilityEnabled||!catalog.Story.Definitions.TryGetValue(taskId,out var task)||
            task.Conditions is null||!task.Conditions.Accept.Contains(condition)||
            task.Conditions.Finish.Any(x=>x.Kind==StarterStoryConditionKind.SourceItemAvailability)||
            condition.Kind!=StarterStoryConditionKind.SourceItemAvailability||condition.Item is not{} key||condition.Value is <1 or >32767)
            throw new InvalidDataException("task_item_accept_proof_domain");
        var observed=GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog.SourceItems,grants,locations,owner,generation,revision,key);
        if(observed.Count is not{} count)throw new InvalidDataException("task_item_prefix_unknown:"+observed.Status);
        if(count<condition.Value)return null;
        var definition=catalog.SourceItems.RequireGrant(key);
        string prefix=SourceItemCatalog.Digest(JsonSerializer.Serialize(new{Version=ProofVersion,catalog.Identity,
            Owner=owner,Generation=generation,Revision=revision,
            Grants=grants.OrderBy(g=>g.Context.PlayerRevisionAfter).ThenBy(g=>g.InstanceId).ToArray(),
            Locations=locations.OrderBy(e=>e.Sequence).ToArray()}));
        return new(ProofVersion,taskId,condition.SourceId,owner,generation,revision,catalog.Identity,catalog.SourceItems.Identity,
            task.SourceRuleIdentity!,definition.Identity,key.Genre,key.Detail,key.Particular,condition.Value,count,prefix);
    }
    internal static StoredMobileTaskItemAvailabilityProof? Current(OnlineState state,StarterStoryMobileV2Catalog catalog,
        StoredAdventurePlayer expectedPlayer,int taskId,StarterStoryCondition condition)
    {
        if(!catalog.AcceptItemAvailabilityEnabled||!state.AdventurePlayers.TryGetValue(expectedPlayer.CharacterId,out var player)||
            !ReferenceEquals(player,expectedPlayer)||player.MobileTaskFlow is null)
            throw new InvalidDataException("task_item_current_owner");
        // Establish authority here, not via a caller-supplied bool or saved token.
        // Replay uses FromValidatedPrefix directly, so this cannot recurse.
        MobileTaskFlowPolicy.Validate(state,catalog);
        var grants=MobileTaskSourceItemPolicy.Receipts(player);var locations=player.MobileTaskFlow.EquipmentReceipts;
        var proof=FromValidatedPrefix(catalog,grants,locations,player.CharacterId,player.CharacterGeneration,player.Revision,taskId,condition);
        var actual=GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog.SourceItems,player,grants,locations,condition.Item!.Value);
        if(actual.Count is not{} count)throw new InvalidDataException("task_item_current_unknown:"+actual.Status);
        if((proof is null&&count>=condition.Value)||(proof is not null&&proof.Available!=count))
            throw new InvalidDataException("task_item_current_prefix_mismatch");
        return proof;
    }
}
