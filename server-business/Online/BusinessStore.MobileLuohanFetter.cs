using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    // Null preserves old serialized bytes and old no-fetter replay contracts.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredLuohanFetterPlan? LuohanFetterPlan{get;init;}
}
internal sealed record StoredLuohanFetterPlan([property:JsonRequired]int Version,
    [property:JsonRequired]string PolicyId,[property:JsonRequired]string Sha256);
internal static class MobileLuohanFetterStorePolicy
{
    internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast cast,bool chase)
    {
        if(!chase||cast.SourceSkillId!=35||cast.SkillLevel!=1||(cast.TargetUid??28732)!=28732)return cast;
        if(cast.Status!="pending"||cast.LuohanFetterPlan is not null||cast.TargetSessionEpoch is null||cast.TargetCreation<1)
            throw new InvalidOperationException("luohan_fetter_acceptance");
        var ledger=next.MobileTumoCasts![id];
        if(!ReferenceEquals(ledger.Casts.Last(),cast))throw new InvalidOperationException("luohan_fetter_acceptance_owner");
        var after=cast with{LuohanFetterPlan=new(1,MobileLuohanFetterContract.PolicyId,MobileLuohanFetterContract.Sha256)};
        ValidateCast(after);
        next.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),after]};return after;
    }
    internal static void Validate(OnlineState state)
    {foreach(var ledger in (state.MobileTumoCasts??[]).Values)foreach(var cast in ledger.Casts)ValidateCast(cast);}
    internal static void ValidateCast(StoredMobileTumoCast cast)
    {
        if(cast.LuohanFetterPlan is not{} p)return; // Legacy records never gain a plan during load.
        if(p.Version!=1||p.PolicyId!=MobileLuohanFetterContract.PolicyId||p.Sha256!=MobileLuohanFetterContract.Sha256||
            cast.SourceSkillId!=35||cast.SkillLevel!=1||(cast.TargetUid??28732)!=28732||cast.TargetSessionEpoch is null)
            throw new InvalidDataException("luohan_fetter_plan_identity");
        _=MobileLuohanFetterContract.Draw(cast.OperationId,cast.Sequence,cast.TargetCreation);
    }
}
