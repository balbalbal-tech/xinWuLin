using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest294Transactions;

internal sealed record Quest294ReceiptData(
    [property:JsonRequired] OrdinaryQuest294Action Action,
    [property:JsonRequired] OrdinaryQuest294Command Request,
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

internal sealed record StoredQuest294Receipt(
    [property:JsonRequired] Quest294ReceiptData Data,
    [property:JsonRequired] string Sha256);

internal sealed class StoredQuest294
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public StoredQuest294Receipt Acceptance {get;set;}=null!;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredQuest294Receipt? Completion {get;set;}
}

internal static class Quest294ReceiptCodec
{
    internal static string Hash(Quest294ReceiptData data)=>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(data,BusinessStore.Json));
    internal static StoredQuest294Receipt Create(Quest294ReceiptData data)=>new(data,Hash(data));

    // Exact request replay, including source identity, owner/generation,
    // expected revisions and both prerequisite/parent receipt fingerprints.
    // A caller must still prove authenticated ownership before consulting this.
    internal static StoredQuest294Receipt? Find(StoredQuest294? state,string requestId)
    {
        if(state?.Acceptance?.Data.Request.RequestId==requestId)return state.Acceptance;
        return state?.Completion?.Data.Request.RequestId==requestId?state.Completion:null;
    }
    internal static bool SameRequest(StoredQuest294Receipt receipt,OrdinaryQuest294Action action,
        OrdinaryQuest294Command request)=>receipt.Data.Action==action&&receipt.Data.Request==request;
}
