using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest293Transactions;

internal sealed record Quest293ReceiptData(
    [property:JsonRequired] OrdinaryQuest293Action Action,
    [property:JsonRequired] OrdinaryQuest293Command Request,
    [property:JsonRequired] string BirthManifestSha256,
    [property:JsonRequired] string ParentReceiptSha256,
    [property:JsonRequired] long UnixMs,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] int ActiveSlot,
    [property:JsonRequired] long CounterBefore,
    [property:JsonRequired] long CounterAfter,
    [property:JsonRequired] long ExperienceBefore,
    [property:JsonRequired] long ExperienceAfter,
    [property:JsonRequired] int ObservedFreeCells,
    [property:JsonRequired] long ObservedRemainingWeight,
    [property:JsonRequired] int GrowthCount,
    [property:JsonRequired] string GrowthSha256);

internal sealed record StoredQuest293Receipt(
    [property:JsonRequired] Quest293ReceiptData Data,
    [property:JsonRequired] string Sha256);

internal sealed class StoredQuest293
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public StoredQuest293Receipt Acceptance {get;set;}=null!;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredQuest293Receipt? Completion {get;set;}
}

internal static class Quest293ReceiptCodec
{
    internal static string Hash(Quest293ReceiptData data)=>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(data,BusinessStore.Json));
    internal static StoredQuest293Receipt Create(Quest293ReceiptData data)=>new(data,Hash(data));

    // Exact request replay, including source identity, owner/generation,
    // expected revisions and both prerequisite/parent receipt fingerprints.
    // A caller must still prove authenticated ownership before consulting this.
    internal static StoredQuest293Receipt? Find(StoredQuest293? state,string requestId)
    {
        if(state?.Acceptance?.Data.Request.RequestId==requestId)return state.Acceptance;
        return state?.Completion?.Data.Request.RequestId==requestId?state.Completion:null;
    }
    internal static bool SameRequest(StoredQuest293Receipt receipt,OrdinaryQuest293Action action,
        OrdinaryQuest293Command request)=>receipt.Data.Action==action&&receipt.Data.Request==request;
}
