using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Optional independent owner. Absence in historical saves means never activated,
// not zero, not a fresh grant, and never the old Shaolin Gas resource.
internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<uint,StoredAggregatedQiOwner>? MobileAggregatedQi {get;set;}
}
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredAggregatedQiCast? AggregatedQi {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileLieyangTwoPlan? LieyangTwo {get;init;}
}
// Every DTO member, even zero-valued counters, is required in persisted JSON.
// The reducer's permissive constructor defaults are never the save authority.
internal sealed record StoredAggregatedQiActivation(
    [property:JsonRequired] uint CharacterId,[property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] long FirstCastSequence,[property:JsonRequired] string ActivationOperationId,
    [property:JsonRequired] string ParentDefinitionId);
internal sealed record StoredAggregatedQiWitness(
    [property:JsonRequired] string OperationId,[property:JsonRequired] string ParentDefinitionId,
    [property:JsonRequired] long ParentSequence,[property:JsonRequired] int RootOrdinal,
    [property:JsonRequired] uint CharacterId,[property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] string MovementSession,[property:JsonRequired] long TargetEntityId,
    [property:JsonRequired] long TargetCreation,[property:JsonRequired] string TargetSession,
    [property:JsonRequired] AggregatedQiParentPhase Phase,[property:JsonRequired] AggregatedQiPrimaryOutcome Outcome,
    [property:JsonRequired] string ParentWitnessDigest,[property:JsonRequired] long WholeOwnerRevisionBefore,
    [property:JsonRequired] long CommittedAtMilliseconds);
internal sealed record StoredAggregatedQiReceipt(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] long ResourceSequence,[property:JsonRequired] AggregatedQiReason Reason,
    [property:JsonRequired] StoredAggregatedQiWitness Parent,[property:JsonRequired] string ChangeDigest,
    [property:JsonRequired] bool StartsResourceLedger,[property:JsonRequired] int CurrentBefore,
    [property:JsonRequired] long RevisionBefore,[property:JsonRequired] int RequestedDelta,
    [property:JsonRequired] int AppliedDelta,[property:JsonRequired] int CurrentAfter,
    [property:JsonRequired] long RevisionAfter,[property:JsonRequired] long WholeOwnerRevisionAfter);
internal sealed record StoredAggregatedQiOwner(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] StoredAggregatedQiActivation Activation,[property:JsonRequired] int Current,
    [property:JsonRequired] long Revision,[property:JsonRequired] StoredAggregatedQiReceipt[] Receipts);
internal sealed record StoredAggregatedQiCast(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] string MovementSession,[property:JsonRequired] long AcceptedPlayerRevisionBefore,
    [property:JsonRequired] long? PrimaryPlayerRevisionBefore);

// Separate internal slot resolver. Public catalogue21/current lookup stays frozen.
// Catalog must negotiate a new route before a peer can select these identities.
internal static class MobileAggregatedQiDefinitions
{
    internal static bool IsResourceDefinition(string? id)=>id is AggregatedQiReducer.YangyanDefinition or AggregatedQiReducer.LieyangDefinition;
    internal static bool IsYangyanFamily(string? id)=>id is AggregatedQiReducer.YangyanDefinition or MobilePlayerRootBatch2Contract.YangyanDefinitionId;
    private static MobileBladeActionDefinition BaseYangyan()=>MobileAggregatedQiRootContract.Yangyan();
    private static MobileBladeActionDefinition BaseLieyang()=>MobileAggregatedQiRootContract.Lieyang();
    internal static MobileBladeActionDefinition? Find(bool endurance,string? id)
    {
        var d=id switch{AggregatedQiReducer.YangyanDefinition=>BaseYangyan(),AggregatedQiReducer.LieyangDefinition=>BaseLieyang(),_=>null};
        if(d is null||!endurance)return d;
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        return d with{ConfigurationDigest=Digest(FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={d.ConfigurationDigest}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8"))};
    }
    internal static MobileBladeActionDefinition? Find(OnlineState s,string? id)=>MobileBladeRootCombatPolicy.WorldEnabled(s)?Find(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(s),id):null;
    internal static bool IsExactShape(MobileBladeActionDefinition d)=>d==Find(false,d.DefinitionId)||d==Find(true,d.DefinitionId);
    private static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
}

internal static class MobileAggregatedQiStorePolicy
{
    internal static MobileAggregatedQiView View(OnlineState state,uint id)=>state.MobileAggregatedQi?.GetValueOrDefault(id) is{} owner?
        new(AggregatedQiReducer.PolicyId,1,AggregatedQiReducer.PolicySha256,true,owner.Current,AggregatedQiReducer.Capacity,owner.Revision):MobileAggregatedQiRootContract.Inactive();
    internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast cast,string? movementSession)
    {
        if(!MobileAggregatedQiDefinitions.IsResourceDefinition(cast.DefinitionId))
        {
            if(movementSession is not null||cast.AggregatedQi is not null)throw new InvalidOperationException("aggregated_qi_nonpolicy_admission");
            if(next.MobileAggregatedQi?.ContainsKey(id)==true&&cast.DefinitionId==MobilePlayerRootBatch2Contract.YangyanDefinitionId)
                throw new InvalidOperationException("aggregated_qi_legacy_yangyan_after_activation");
            return cast;
        }
        if(!MobileBladeRootCombatPolicy.IsEpoch(movementSession))throw new InvalidOperationException("aggregated_qi_movement_session_required");
        var player=next.AdventurePlayers[id];
        var prior=next.MobileTumoCasts![id].Casts.FirstOrDefault(c=>MobileAggregatedQiDefinitions.IsResourceDefinition(c.DefinitionId));
        var stored=next.MobileAggregatedQi?.GetValueOrDefault(id);
        if((prior is null)!=(stored is null))throw new InvalidOperationException("aggregated_qi_owner_history_mismatch");
        var activation=stored is null?new AggregatedQiActivation(id,player.CharacterGeneration,cast.Sequence,cast.OperationId,cast.DefinitionId!):ToPure(stored).Activation;
        var owner=AggregatedQiReducer.Activate(stored is null?null:ToPure(stored),activation);
        var after=cast with{AggregatedQi=new(1,AggregatedQiReducer.PolicyId,AggregatedQiReducer.PolicySha256,movementSession!,player.Revision,null)};
        if(cast.DefinitionId==AggregatedQiReducer.LieyangDefinition)
            owner=AggregatedQiReducer.Stage(owner,activation,AggregatedQiReason.LieyangAcceptedCost,Witness(id,player.CharacterGeneration,after,false),owner.Revision).After;
        (next.MobileAggregatedQi??=[])[id]=FromPure(owner);
        return after;
    }
    internal static StoredMobileTumoCast StagePrimary(OnlineState next,uint id,StoredMobileTumoCast cast)
    {
        if(cast.DefinitionId!=AggregatedQiReducer.YangyanDefinition)return cast;
        if(cast.AggregatedQi is not{} stamp||stamp.PrimaryPlayerRevisionBefore is not null||cast.RootImpact is null||
           next.MobileAggregatedQi?.GetValueOrDefault(id) is not{} stored)
            throw new InvalidOperationException("aggregated_qi_primary_owner_or_duplicate");
        var owner=ToPure(stored);var p=next.AdventurePlayers[id];
        var after=cast with{AggregatedQi=stamp with{PrimaryPlayerRevisionBefore=p.Revision}};
        var gain=AggregatedQiReducer.Stage(owner,owner.Activation,AggregatedQiReason.YangyanPrimaryCommittedGain,Witness(id,p.CharacterGeneration,after,true),owner.Revision);
        next.MobileAggregatedQi![id]=FromPure(gain.After);
        return after;
    }
    // This validates actual accepted/impact journal binding, not only a supplied
    // resource digest. It never executes, grants, repairs or replays on load.
    internal static void Validate(OnlineState state)
    {
        var owners=state.MobileAggregatedQi;
        if(owners is not null&&(owners.Count==0||owners.Values.Any(v=>v is null)||!MobileBladeRootCombatPolicy.WorldEnabled(state)||owners.Keys.Any(id=>!state.Characters.ContainsKey(id))))
            throw new InvalidDataException("aggregated_qi_membership");
        foreach(var (id,casts) in state.MobileTumoCasts??[])
        {
            var all=casts.Casts;var resource=all.Where(c=>MobileAggregatedQiDefinitions.IsResourceDefinition(c.DefinitionId)).ToArray();
            if(all.Any(c=>!MobileAggregatedQiDefinitions.IsResourceDefinition(c.DefinitionId)&&c.AggregatedQi is not null))
                throw new InvalidDataException("aggregated_qi_stamp_forbidden");
            var stored=owners?.GetValueOrDefault(id);
            if(resource.Length==0){if(stored is not null)throw new InvalidDataException("aggregated_qi_owner_without_cast");continue;}
            if(stored is null)throw new InvalidDataException("aggregated_qi_owner_missing_for_cast");
            var actual=ToPure(stored);AggregatedQiReducer.Validate(actual);
            var p=state.AdventurePlayers[id];var first=resource[0];
            var activation=new AggregatedQiActivation(id,p.CharacterGeneration,first.Sequence,first.OperationId,first.DefinitionId!);
            if(actual.Activation!=activation||all.Any(c=>c.Sequence>=first.Sequence&&c.DefinitionId==MobilePlayerRootBatch2Contract.YangyanDefinitionId))
                throw new InvalidDataException("aggregated_qi_activation_or_old_definition");
            var expected=AggregatedQiReducer.Activate(null,activation);
            foreach(var c in resource)
            {
                if(c.AggregatedQi is not{} stamp||stamp.Version!=1||stamp.PolicyId!=AggregatedQiReducer.PolicyId||stamp.PolicySha256!=AggregatedQiReducer.PolicySha256||
                    !MobileBladeRootCombatPolicy.IsEpoch(stamp.MovementSession)||stamp.AcceptedPlayerRevisionBefore<1||stamp.AcceptedPlayerRevisionBefore>=p.Revision||
                    c.PhysicalAttack is null||c.WeaponGuid!=c.PhysicalAttack.WeaponGuid||c.WeaponSerial!=c.PhysicalAttack.WeaponSerial||
                    stamp.PrimaryPlayerRevisionBefore is long primary&&(primary<=stamp.AcceptedPlayerRevisionBefore||primary>=p.Revision))
                    throw new InvalidDataException("aggregated_qi_cast_binding");
                if(c.DefinitionId==AggregatedQiReducer.LieyangDefinition)
                {
                    if(stamp.PrimaryPlayerRevisionBefore is not null)throw new InvalidDataException("aggregated_qi_lieyang_gain_forbidden");
                    expected=AggregatedQiReducer.Stage(expected,activation,AggregatedQiReason.LieyangAcceptedCost,Witness(id,p.CharacterGeneration,c,false),expected.Revision).After;
                }
                else
                {
                    if((c.RootImpact is null)!=(stamp.PrimaryPlayerRevisionBefore is null))throw new InvalidDataException("aggregated_qi_primary_receipt_pair");
                    if(c.RootImpact is not null)expected=AggregatedQiReducer.Stage(expected,activation,AggregatedQiReason.YangyanPrimaryCommittedGain,Witness(id,p.CharacterGeneration,c,true),expected.Revision).After;
                }
            }
            if(JsonSerializer.Serialize(FromPure(expected),BusinessStore.Json)!=JsonSerializer.Serialize(stored,BusinessStore.Json))
                throw new InvalidDataException("aggregated_qi_actual_journal_mismatch");
        }
    }
    private static AggregatedQiWitness Witness(uint id,int generation,StoredMobileTumoCast c,bool primary)
    {
        var stamp=c.AggregatedQi??throw new InvalidDataException("aggregated_qi_stamp_missing");
        var impact=primary?c.RootImpact??throw new InvalidDataException("aggregated_qi_primary_missing"):null;
        // Hash only immutable accepted fields, never terminal status or later hits.
        string accepted=Digest(JsonSerializer.Serialize(new{c.Sequence,c.OperationId,c.RequestHash,c.DefinitionId,c.ConfigurationDigest,c.Serial,c.AcceptedMs,
            c.SourceSkillId,c.DisplaySkillId,c.SkillLevel,c.WeaponGuid,c.WeaponSerial,c.TargetUid,c.TargetCreation,c.TargetSessionEpoch,
            c.MpBefore,c.MpAfter,c.CooldownReadyAtMs,c.PhysicalAttack,stamp.MovementSession,stamp.AcceptedPlayerRevisionBefore},BusinessStore.Json));
        string digest=primary?Digest(accepted+"|"+JsonSerializer.Serialize(impact,BusinessStore.Json)):accepted;
        return new(c.OperationId,c.DefinitionId!,c.Sequence,primary?1:0,id,generation,stamp.MovementSession,
            c.TargetUid??MobileBladeRootCombatContract.TargetUid,c.TargetCreation,c.TargetSessionEpoch!,
            primary?AggregatedQiParentPhase.CommittedPrimary:AggregatedQiParentPhase.AcceptedProposal,
            primary?(impact!.Trace.HitDraw.Passed?AggregatedQiPrimaryOutcome.Hit:AggregatedQiPrimaryOutcome.Miss):AggregatedQiPrimaryOutcome.NotApplicable,
            digest,primary?stamp.PrimaryPlayerRevisionBefore!.Value:stamp.AcceptedPlayerRevisionBefore,impact?.ResolvedMs??c.AcceptedMs);
    }
    private static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    internal static AggregatedQiOwner ToPure(StoredAggregatedQiOwner s)
    {
        if(s.Activation is null||s.Receipts is null||s.Receipts.Any(r=>r is null||r.Parent is null))throw new InvalidDataException("aggregated_qi_dto_null");
        var a=s.Activation;
        return new(s.Version,s.PolicyId,s.PolicySha256,new(a.CharacterId,a.CharacterGeneration,a.FirstCastSequence,a.ActivationOperationId,a.ParentDefinitionId),s.Current,s.Revision,
            s.Receipts.Select(r=>{var p=r.Parent;return new AggregatedQiReceipt(r.Version,r.PolicyId,r.PolicySha256,r.ResourceSequence,r.Reason,
                new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds),
                r.ChangeDigest,r.StartsResourceLedger,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter);}).ToImmutableArray());
    }
    internal static StoredAggregatedQiOwner FromPure(AggregatedQiOwner s)
    {
        var a=s.Activation;
        return new(s.Version,s.PolicyId,s.PolicySha256,new(a.CharacterId,a.CharacterGeneration,a.FirstCastSequence,a.ActivationOperationId,a.ParentDefinitionId),s.Current,s.Revision,
            s.Receipts.Select(r=>{var p=r.Parent;return new StoredAggregatedQiReceipt(r.Version,r.PolicyId,r.PolicySha256,r.ResourceSequence,r.Reason,
                new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds),
                r.ChangeDigest,r.StartsResourceLedger,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter);}).ToArray());
    }
}
