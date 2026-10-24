using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredSubSkillProfile? SubSkillProfile {get;set;}
}
internal sealed record StoredSubSkillProfile([property:JsonRequired] string Id,[property:JsonRequired] string Sha256);
internal sealed record StoredSubSkillZeroModifiers(
    [property:JsonRequired] int? Attribute9f,[property:JsonRequired] int? Add105,[property:JsonRequired] int? AddE3,
    [property:JsonRequired] int? RecordSigned16,[property:JsonRequired] int? ByteBonus,
    [property:JsonRequired] string StateDomain);
internal sealed record StoredSubSkillAcceptance(
    [property:JsonRequired] string ProfileId,[property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] string ExecutionDefinitionSha256,[property:JsonRequired] string AcceptedIdentitySha256,
    [property:JsonRequired] StoredSubSkillZeroModifiers Modifiers,[property:JsonRequired] uint Seed);
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredSubSkillAcceptance? SubSkillAcceptance {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SubSkillSelectionTrace? SubSkillSelection {get;init;}
}
// NEW closed, fresh-only gameplay profile. Zero modifiers are an explicit rule,
// NOT recovered native actor memory. Unsupported states fail rather than disappear.
internal static class MobileSubSkillProfile
{
    internal const string Id="NEW-jingang2376-sub2380-zero-modifier-replacement-v1";
    internal const string Rules="fresh-only;source2376L1->2380L1;sub1-P30-factor20;sub2-absent-P0;"+
        "NEW-zero-9f-105-e3-recordSigned16-byteBonus;no-selfsupport-wuxiang-chanyuan-state;"+
        "NEW-SHA256-domain-separated-complete-accepted-cast-low24-little-endian-byte-seed;"+
        "retained-byte-RNG-order50-no-zero-or-hundred-skip;selected-replaces-not-adds;"+
        "NEW-cleanup3-monotonic866-single-accepted-NPC;cost2-once-at-accept;"+
        "child-Type1-five350-factor100-UseAR0-no-hit-draw;NEW-finite-defense4,3,10-series100-critical0-destiny1000;"+
        "NEW-primary-LCG-independent;no-extra-cost-no-next-no-state-no-AOE;";
    internal static readonly string Hash=Digest(Encoding.UTF8.GetBytes(Id+";"+Rules+JingangSource.RootSha256+JingangSource.ChildSha256));
    private static readonly StoredSubSkillZeroModifiers Zero=new(0,0,0,0,0,"NEW-no-modifier-state-v1");
    internal static bool Enabled(OnlineState s)=>s.SubSkillProfile==new StoredSubSkillProfile(Id,Hash);
    internal static void RequireHandshake(bool enabled,string? hash)
    {if(hash!=(enabled?Hash:null))throw new InvalidDataException("sub_skill_profile_capability_mismatch");}
    internal static void Open(OnlineState s,bool enabled,bool existing)
    {
        if(enabled&&!existing)
        {
            if(s.Characters.Count!=0||s.AdventurePlayers.Count!=0||s.MobileTumoCasts?.Values.Any(c=>c.Casts.Count!=0)==true)
                throw new InvalidDataException("sub_skill_profile_fresh_only");
            s.SubSkillProfile=new(Id,Hash);
        }
        if(enabled!=Enabled(s)||!enabled&&s.SubSkillProfile is not null)throw new InvalidDataException("sub_skill_profile_fresh_matching_save_required");
        Validate(s);
    }
    internal static void Validate(OnlineState s)
    {
        if(s.SubSkillProfile is not null&&!Enabled(s))throw new InvalidDataException("sub_skill_profile_identity");
        if(Enabled(s))
        {
            if(!MobileBladeRootCombatPolicy.RegisteredCostWorldEnabled(s)||RegisteredSkillTargetStore.Enabled(s))
                throw new InvalidDataException("sub_skill_profile_world_domain");
            JingangSource.ValidateSource();
            foreach(var m in s.MobileMetricRecords.Values)
                if(m.SelfSupport is not null||m.Wuxiang is not null||m.Chanyuan is not null)
                    throw new InvalidDataException("sub_skill_profile_unsupported_state");
        }
        foreach(var pair in s.MobileTumoCasts??[])foreach(var c in pair.Value.Casts)ValidateAccepted(s,pair.Key,c);
    }
    private static string DefinitionHash(StoredMobileTumoCast c)=>Digest(JsonSerializer.SerializeToUtf8Bytes(new{
        Domain=Id,Profile=Hash,c.DefinitionId,c.ConfigurationDigest,c.SourceSkillId,c.DisplaySkillId,c.SkillLevel,c.ManaCost,
        Root=JingangSource.RootSha256,Child=JingangSource.ChildSha256,Rules},BusinessStore.Json));
    // Full immutable acceptance envelope. Mutable lifecycle/HP/primary-gain fields
    // are intentionally excluded; their own existing Store validators remain authoritative.
    private static byte[] Identity(OnlineState s,uint id,StoredMobileTumoCast c)=>JsonSerializer.SerializeToUtf8Bytes(new{
        Domain="NEW-sub-selection-accept-v1",Profile=Hash,ExecutionDefinition=DefinitionHash(c),World=s.MobileTumoWorld,
        Character=id,Generation=s.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.OperationId,c.RequestHash,c.Serial,c.AcceptedMs,
        c.MpBefore,c.MpAfter,c.MaxMp,c.GasBefore,c.GasAfter,c.GasCost,c.Requirement,c.Cooldown,c.CooldownReadyAtMs,
        c.WeaponGuid,c.WeaponSerial,c.TargetCreation,c.TargetSessionEpoch,c.TargetUid,c.TargetHealth,c.TargetDefense,c.RegisteredTarget,
        c.JingangSnapshot,c.DachengPassive,c.ConfiguredAttack,
        Qi=c.AggregatedQiRecovery is {} q?q with{PrimaryPlayerRevisionBefore=null,PrimaryGainSourceSkill=null}:null,
        Modifiers=Zero},BusinessStore.Json);
    private static StoredSubSkillAcceptance Expected(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        var bytes=SHA256.HashData(Identity(s,id,c));
        return new(Id,Hash,DefinitionHash(c),Convert.ToHexString(bytes).ToLowerInvariant(),Zero,
            (uint)(bytes[0]|bytes[1]<<8|bytes[2]<<16));
    }
    internal static StoredMobileTumoCast Accept(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Enabled(s)||!MobileJingangRootPolicy.Is(c))return c;
        // Validate current world/state before accepting or spending selection RNG.
        Validate(s);
        if(c.AggregatedQiRecovery is null||c.SourceSkillId!=2376||c.SkillLevel!=1||c.ConfiguredAttack is not null)
            throw new InvalidDataException("sub_skill_profile_accept_domain");
        return c with{SubSkillAcceptance=Expected(s,id,c)};
    }
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Enabled(s)||!MobileJingangRootPolicy.Is(c))
        {if(c.SubSkillAcceptance is not null||c.SubSkillSelection is not null)throw new InvalidDataException("sub_skill_stamp_forbidden");return;}
        if(c.SourceSkillId!=2376||c.SkillLevel!=1||c.AggregatedQiRecovery is null||c.ConfiguredAttack is not null||c.SubSkillAcceptance!=Expected(s,id,c))
            throw new InvalidDataException("sub_skill_accept_identity_or_modifier");
        if(c.SubSkillSelection is not null&&c.SubSkillSelection!=Selection(c))throw new InvalidDataException("sub_skill_selection_replay");
        if((c.RootImpact is not null)!=(c.SubSkillSelection is not null))throw new InvalidDataException("sub_skill_selection_impact_pair");
    }
    internal static SubSkillSelectionTrace Selection(StoredMobileTumoCast c)
    {
        if(c.SubSkillAcceptance is not{} a||a.ProfileId!=Id||a.ProfileSha256!=Hash||a.Modifiers!=Zero)
            throw new InvalidDataException("sub_skill_selection_accept_required");
        return SubSkillSelection.Resolve(JingangSource.SkillId,JingangSource.SubSkillId,JingangSource.SubSkillProbability,JingangSource.SubSkillFactorRaw,new(0,0,0,0,0),true,a.Seed);
    }
    internal static StoredMobileTumoCast SelectForImpact(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        ValidateAccepted(s,id,c);
        return c.SubSkillAcceptance is null?c:c with{SubSkillSelection=Selection(c)};
    }
    internal static BladeRootCombatTrace Resolve(StoredMobileTumoCast c,int hp,uint probability,uint external,MobileBladeTargetHealthPolicy health)
    {
        var selection=Selection(c);
        if(c.RootImpact is not null&&c.SubSkillSelection!=selection)throw new InvalidDataException("sub_skill_selection_missing_for_dispatch");
        return selection.SelectedSkill==2376
            ?JingangRootCombatArithmetic.Resolve(c.JingangSnapshot!,true,hp,probability,external,health,c.DachengPassive).Combat
            :FiniteNpcSubSkillArithmetic.Resolve(FiniteNpcSubSkillArithmetic.JingangChild,c.JingangSnapshot!,true,hp,probability,health,c.DachengPassive);
    }
    internal static bool ValidTrace(StoredMobileTumoCast c)=>c.SubSkillAcceptance is null
        ?c.RootImpact!.Trace.SourceSkillId==2376&&c.RootImpact.Trace.Contract==JingangRootCombatArithmetic.Contract
        :c.SubSkillSelection==Selection(c)&&c.RootImpact!.Trace.SourceSkillId==c.SubSkillSelection.SelectedSkill&&
         c.RootImpact.Trace.Contract==(c.SubSkillSelection.SelectedSkill==2376?JingangRootCombatArithmetic.Contract:FiniteNpcSubSkillArithmetic.Contract);
    private static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
