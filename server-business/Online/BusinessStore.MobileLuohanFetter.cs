using System.Text.Json.Serialization;
using System.Security.Cryptography;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredSourcePrimaryFetterPlan? SourcePrimaryFetterPlan{get;init;}
    // Null preserves old serialized bytes and old no-fetter replay contracts.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredLuohanFetterPlan? LuohanFetterPlan{get;init;}
}
internal sealed record StoredLuohanFetterPlan([property:JsonRequired]int Version,
    [property:JsonRequired]string PolicyId,[property:JsonRequired]string Sha256);
internal sealed record StoredSourcePrimaryFetterPlan([property:JsonRequired]int Version,
    [property:JsonRequired]int SourceSkillId,[property:JsonRequired]string PolicyId,[property:JsonRequired]string Sha256,
    [property:JsonRequired]uint CharacterId,[property:JsonRequired]string Entropy,[property:JsonRequired]int Roll,[property:JsonRequired]string BindingSha256);
internal static class MobileLuohanFetterStorePolicy
{
    internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast cast,bool chase,Func<byte[]>? sourceEntropyForTest=null)
    {
        if(chase&&(cast.SourceSkillId is 36 or 39))return StageSourceAccepted(next,id,cast,sourceEntropyForTest);
        if(!chase||cast.SourceSkillId!=35||cast.SkillLevel!=1||(cast.TargetUid??28732)!=28732)return cast;
        if(cast.Status!="pending"||cast.LuohanFetterPlan is not null||cast.TargetSessionEpoch is null||cast.TargetCreation<1)
            throw new InvalidOperationException("luohan_fetter_acceptance");
        var ledger=next.MobileTumoCasts![id];
        if(!ReferenceEquals(ledger.Casts.Last(),cast))throw new InvalidOperationException("luohan_fetter_acceptance_owner");
        var after=cast with{LuohanFetterPlan=new(1,MobileLuohanFetterContract.PolicyId,MobileLuohanFetterContract.Sha256)};
        ValidateCast(after);
        next.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),after]};return after;
    }
    private static void ValidateSource(int skill)
    {
        if(skill==36)ActiveSkills.JiayeRootCombatArithmetic.ValidateSource();
        else if(skill==39)ActiveSkills.WenshuRootCombatArithmetic.ValidateSource();
        else throw new InvalidDataException("source_primary_fetter_skill");
    }
    private static StoredMobileTumoCast StageSourceAccepted(OnlineState next,uint id,StoredMobileTumoCast cast,Func<byte[]>? sourceEntropyForTest)
    {
        if(cast.SkillLevel!=1||(cast.TargetUid??28732)!=28732)return cast;
        if(cast.Status!="pending"||cast.LuohanFetterPlan is not null||cast.SourcePrimaryFetterPlan is not null||cast.TargetSessionEpoch is null||cast.TargetCreation<1)
            throw new InvalidOperationException("source_primary_fetter_acceptance");
        int skill=cast.SourceSkillId!.Value;ValidateSource(skill);
        var ledger=next.MobileTumoCasts![id];
        if(!ReferenceEquals(ledger.Casts.Last(),cast))throw new InvalidOperationException("source_primary_fetter_owner");
        byte[] bytes=sourceEntropyForTest is null?RandomNumberGenerator.GetBytes(32):sourceEntropyForTest();
        if(bytes is not{Length:32})throw new InvalidOperationException("source_primary_fetter_entropy_source");
        string entropy=Convert.ToHexString(bytes).ToLowerInvariant();
        var after=cast with{SourcePrimaryFetterPlan=new(2,skill,MobileSourcePrimaryFetterContract.PolicyId(skill),MobileSourcePrimaryFetterContract.Sha256(skill),id,entropy,
            MobileSourcePrimaryFetterContract.Roll(skill,entropy),MobileSourcePrimaryFetterContract.Binding(skill,entropy,id,cast.OperationId,cast.Sequence,cast.TargetCreation,cast.TargetSessionEpoch,(cast.TargetUid??28732)))};
        ValidateCast(after,id);next.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),after]};return after;
    }
    internal static void Validate(OnlineState state)
    {foreach(var pair in (state.MobileTumoCasts??[]))foreach(var cast in pair.Value.Casts)ValidateCast(cast,pair.Key);}
    internal static void ValidateCast(StoredMobileTumoCast cast,uint? character=null)
    {
        if(cast.SourcePrimaryFetterPlan is{} source)
        {
            if(cast.LuohanFetterPlan is not null||source.Version!=2||source.Entropy is not{Length:64}||source.Entropy.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))||source.Roll is <0 or >99||source.BindingSha256?.Length!=64||source.SourceSkillId is not (36 or 39)||cast.SourceSkillId!=source.SourceSkillId||cast.SkillLevel!=1||
                (cast.TargetUid??28732)!=28732||cast.TargetSessionEpoch is null||source.PolicyId!=MobileSourcePrimaryFetterContract.PolicyId(source.SourceSkillId)||
                source.Sha256!=MobileSourcePrimaryFetterContract.Sha256(source.SourceSkillId))throw new InvalidDataException("source_primary_fetter_plan_identity");
            ValidateSource(source.SourceSkillId);
            if(source.CharacterId==0||character is{} id&&source.CharacterId!=id||source.Roll!=MobileSourcePrimaryFetterContract.Roll(source.SourceSkillId,source.Entropy)||
                source.BindingSha256!=MobileSourcePrimaryFetterContract.Binding(source.SourceSkillId,source.Entropy,source.CharacterId,cast.OperationId,cast.Sequence,cast.TargetCreation,cast.TargetSessionEpoch,cast.TargetUid??28732))
                throw new InvalidDataException("source_primary_fetter_frozen_binding");
        }
        if(cast.LuohanFetterPlan is not{} p)return; // Legacy records never gain a plan during load.
        if(p.Version!=1||p.PolicyId!=MobileLuohanFetterContract.PolicyId||p.Sha256!=MobileLuohanFetterContract.Sha256||
            cast.SourceSkillId!=35||cast.SkillLevel!=1||(cast.TargetUid??28732)!=28732||cast.TargetSessionEpoch is null)
            throw new InvalidDataException("luohan_fetter_plan_identity");
        _=MobileLuohanFetterContract.Draw(cast.OperationId,cast.Sequence,cast.TargetCreation);
    }
}
