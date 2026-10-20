using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
namespace Jianxia2.BusinessHost;

internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredAggregatedQiExtensionOwner>? MobileAggregatedQiExtensions{get;set;}
}
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredAggregatedQiExtensionCast? AggregatedQiExtension{get;init;}
}
internal sealed record StoredAggregatedQiLegacyAnchor(
    [property:JsonRequired] StoredAggregatedQiActivation Activation,[property:JsonRequired] int Current,
    [property:JsonRequired] long Revision,[property:JsonRequired] int ReceiptCount,[property:JsonRequired] string CanonicalSha256);
internal sealed record StoredAggregatedQiExtensionUpgrade(
    [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,[property:JsonRequired] long FirstSequence,
    [property:JsonRequired] string Operation,[property:JsonRequired] string FirstDefinition,[property:JsonRequired] StoredAggregatedQiLegacyAnchor? Legacy);
internal sealed record StoredAggregatedQiExtensionReceipt(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] long ExtensionSequence,[property:JsonRequired] long ResourceSequence,
    [property:JsonRequired] AggregatedQiExtensionReason Reason,[property:JsonRequired] StoredAggregatedQiWitness Parent,
    [property:JsonRequired] string ChangeDigest,[property:JsonRequired] bool StartsExtensionLedger,
    [property:JsonRequired] int CurrentBefore,[property:JsonRequired] long RevisionBefore,
    [property:JsonRequired] int RequestedDelta,[property:JsonRequired] int AppliedDelta,
    [property:JsonRequired] int CurrentAfter,[property:JsonRequired] long RevisionAfter,[property:JsonRequired] long WholeOwnerRevisionAfter);
internal sealed record StoredAggregatedQiExtensionOwner(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] StoredAggregatedQiExtensionUpgrade Upgrade,[property:JsonRequired] int OpeningCurrent,
    [property:JsonRequired] long OpeningRevision,[property:JsonRequired] int Current,[property:JsonRequired] long Revision,
    [property:JsonRequired] StoredAggregatedQiExtensionReceipt[] Receipts);
internal sealed record StoredAggregatedQiExtensionCast(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] string MovementSession,[property:JsonRequired] long AcceptedPlayerRevisionBefore,
    [property:JsonRequired] long? PrimaryPlayerRevisionBefore,[property:JsonRequired] int? PrimaryGainSourceSkill);

internal static class MobileAggregatedQiExtensionDefinitions
{
    internal static bool Is(string? id)=>C.IsResourceDefinition(id);
    internal static bool IsHistoricalFamily(string? id)=>id is MobileAggregatedQiRootContract.YangyanDefinitionId or MobileAggregatedQiRootContract.LieyangDefinitionId or
        MobilePlayerRootBatch2Contract.YangyanDefinitionId or MobileMeihuaRootContract.DefinitionId;
    internal static int Family(string? id)=>id switch
    {
        C.YangyanDefinitionId or MobileAggregatedQiRootContract.YangyanDefinitionId or MobilePlayerRootBatch2Contract.YangyanDefinitionId=>2458,
        C.LieyangDefinitionId or MobileAggregatedQiRootContract.LieyangDefinitionId=>1056,
        C.MeihuaDefinitionId or MobileMeihuaRootContract.DefinitionId=>2374,
        C.JingangDefinitionId=>2376,_=>0
    };
    internal static bool Related(string? left,string? right)=>Family(left) is >0 and var family&&family==Family(right);
    internal static MobileBladeActionDefinition? Find(bool endurance,string? id)
    {
        var d=C.Find(id);if(d is null||!endurance)return d;var h=MobileBladeRootEnduranceContract.TargetHealth;
        return d with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={d.ConfigurationDigest}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8"))))};
    }
    internal static MobileBladeActionDefinition? Find(OnlineState state,string? id)=>MobileBladeRootCombatPolicy.WorldEnabled(state)?Find(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state),id):null;
}
internal static class MobileAggregatedQiExtensionStorePolicy
{
    private static AggregatedQiOwner? Legacy(OnlineState s,uint id)=>s.MobileAggregatedQi?.GetValueOrDefault(id) is{} owner?MobileAggregatedQiStorePolicy.ToPure(owner):null;
    internal static MobileAggregatedQiView View(OnlineState s,uint id)
    {
        // Read-through before explicit upgrade preserves an already existing
        // balance. This projection does not persist an extension marker.
        if(s.MobileAggregatedQiExtensions?.GetValueOrDefault(id) is{} e)return new(C.PolicyId,1,C.PolicySha256,true,e.Current,C.Capacity,e.Revision);
        if(s.MobileAggregatedQi?.GetValueOrDefault(id) is{} old)return new(C.PolicyId,1,C.PolicySha256,true,old.Current,C.Capacity,old.Revision);
        return new(C.PolicyId,1,C.PolicySha256,false,null,C.Capacity,null);
    }
    private static void LegacyHistory(OnlineState s,uint id,long first)
    {
        var all=s.MobileTumoCasts![id].Casts;var old=all.Where(c=>MobileAggregatedQiDefinitions.IsResourceDefinition(c.DefinitionId)).ToArray();
        if((old.Length==0)!=(s.MobileAggregatedQi?.ContainsKey(id)!=true))throw new InvalidDataException("aggregated_qi_extension_legacy_history_missing");
        if(old.Any(c=>c.Sequence>=first))throw new InvalidDataException("aggregated_qi_extension_legacy_after_upgrade");
    }
    internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast c,string? session,bool publicationComplete)
    {
        if(!C.IsResourceDefinition(c.DefinitionId))throw new InvalidOperationException("aggregated_qi_extension_unregistered_parent");
        if(!publicationComplete)throw new InvalidOperationException("aggregated_qi_extension_publication_incomplete");
        if(!MobileBladeRootCombatPolicy.IsEpoch(session))throw new InvalidOperationException("aggregated_qi_extension_movement_session_required");
        var prior=next.MobileTumoCasts![id].Casts;
        if(prior.Any(x=>x.Status=="pending"||x.EndedMs>c.AcceptedMs))throw new InvalidOperationException("aggregated_qi_extension_upgrade_pending");
        var p=next.AdventurePlayers[id];var stored=next.MobileAggregatedQiExtensions?.GetValueOrDefault(id);
        long first=stored?.Upgrade.FirstSequence??c.Sequence;LegacyHistory(next,id,first);
        var legacy=Legacy(next,id);var upgrade=stored is null?new AggregatedQiExtensionUpgrade(id,p.CharacterGeneration,c.Sequence,c.OperationId,c.DefinitionId!,AggregatedQiExtensionReducer.Anchor(legacy)):ToPure(stored).Upgrade;
        var owner=AggregatedQiExtensionReducer.Activate(stored is null?null:ToPure(stored),legacy,upgrade);
        var after=c with{AggregatedQiExtension=new(1,C.PolicyId,C.PolicySha256,session!,p.Revision,null,null)};
        if(CostReason(c) is{} cost)owner=AggregatedQiExtensionReducer.Stage(owner,legacy,cost,Witness(id,p.CharacterGeneration,after,false),owner.Revision).After;
        // No state write happens before the exact debit proposal has succeeded.
        (next.MobileAggregatedQiExtensions??=[])[id]=FromPure(owner);return after;
    }
    internal static StoredMobileTumoCast StagePrimary(OnlineState next,uint id,StoredMobileTumoCast c)
    {
        if(GainReason(c) is not{} reason)return c;
        if(c.AggregatedQiExtension is not{} stamp||stamp.PrimaryPlayerRevisionBefore is not null||stamp.PrimaryGainSourceSkill is not null||c.RootImpact is null||
           next.MobileAggregatedQiExtensions?.GetValueOrDefault(id) is not{} stored)throw new InvalidOperationException("aggregated_qi_extension_primary_pair");
        var p=next.AdventurePlayers[id];var owner=ToPure(stored);var legacy=Legacy(next,id);
        var after=c with{AggregatedQiExtension=stamp with{PrimaryPlayerRevisionBefore=p.Revision,PrimaryGainSourceSkill=c.SourceSkillId==2374?2377:2481}};
        next.MobileAggregatedQiExtensions![id]=FromPure(AggregatedQiExtensionReducer.Stage(owner,legacy,reason,Witness(id,p.CharacterGeneration,after,true),owner.Revision).After);return after;
    }
    internal static void Validate(OnlineState s)
    {
        var owners=s.MobileAggregatedQiExtensions;
        if(owners is not null&&(owners.Count==0||owners.Values.Any(x=>x is null)||!MobileBladeRootCombatPolicy.WorldEnabled(s)||owners.Keys.Any(id=>!s.Characters.ContainsKey(id))))throw new InvalidDataException("aggregated_qi_extension_membership");
        foreach(var (id,ledger) in s.MobileTumoCasts??[])
        {
            var all=ledger.Casts;var resource=all.Where(c=>C.IsResourceDefinition(c.DefinitionId)).ToArray();var stored=owners?.GetValueOrDefault(id);
            if(all.Any(c=>!C.IsResourceDefinition(c.DefinitionId)&&c.AggregatedQiExtension is not null))throw new InvalidDataException("aggregated_qi_extension_stamp_forbidden");
            if(resource.Length==0){if(stored is not null)throw new InvalidDataException("aggregated_qi_extension_owner_without_cast");continue;}
            if(stored is null)throw new InvalidDataException("aggregated_qi_extension_owner_missing");
            var first=resource[0];var p=s.AdventurePlayers[id];LegacyHistory(s,id,first.Sequence);
            if(all.Any(c=>c.Sequence<first.Sequence&&(c.Status=="pending"||c.EndedMs>first.AcceptedMs))||
               all.Any(c=>c.Sequence>=first.Sequence&&MobileAggregatedQiExtensionDefinitions.IsHistoricalFamily(c.DefinitionId)))
                throw new InvalidDataException("aggregated_qi_extension_upgrade_history");
            var legacy=Legacy(s,id);var actual=ToPure(stored);AggregatedQiExtensionReducer.Validate(actual,legacy);
            var upgrade=new AggregatedQiExtensionUpgrade(id,p.CharacterGeneration,first.Sequence,first.OperationId,first.DefinitionId!,AggregatedQiExtensionReducer.Anchor(legacy));
            if(actual.Upgrade!=upgrade)throw new InvalidDataException("aggregated_qi_extension_actual_upgrade");
            var expected=AggregatedQiExtensionReducer.Activate(null,legacy,upgrade);
            foreach(var c in resource)
            {
                if(c.AggregatedQi is not null||c.AggregatedQiExtension is not{} stamp||stamp.Version!=1||stamp.PolicyId!=C.PolicyId||stamp.PolicySha256!=C.PolicySha256||
                   !MobileBladeRootCombatPolicy.IsEpoch(stamp.MovementSession)||stamp.AcceptedPlayerRevisionBefore<1||stamp.AcceptedPlayerRevisionBefore>=p.Revision||
                   stamp.PrimaryPlayerRevisionBefore is long before&&(before<=stamp.AcceptedPlayerRevisionBefore||before>=p.Revision))
                    throw new InvalidDataException("aggregated_qi_extension_cast_binding");
                if(CostReason(c) is{} cost)
                {
                    if(stamp.PrimaryPlayerRevisionBefore is not null||stamp.PrimaryGainSourceSkill is not null)throw new InvalidDataException("aggregated_qi_extension_cost_gain_forbidden");
                    expected=AggregatedQiExtensionReducer.Stage(expected,legacy,cost,Witness(id,p.CharacterGeneration,c,false),expected.Revision).After;
                }
                else if(GainReason(c) is{} gain)
                {
                    if((c.RootImpact is null)!=(stamp.PrimaryPlayerRevisionBefore is null)||
                       (c.RootImpact is null?stamp.PrimaryGainSourceSkill is not null:stamp.PrimaryGainSourceSkill!=(c.SourceSkillId==2374?2377:2481)))
                        throw new InvalidDataException("aggregated_qi_extension_gain_pair");
                    if(c.RootImpact is not null)expected=AggregatedQiExtensionReducer.Stage(expected,legacy,gain,Witness(id,p.CharacterGeneration,c,true),expected.Revision).After;
                }
                else throw new InvalidDataException("aggregated_qi_extension_unknown_reason");
            }
            if(JsonSerializer.Serialize(FromPure(expected),BusinessStore.Json)!=JsonSerializer.Serialize(stored,BusinessStore.Json))throw new InvalidDataException("aggregated_qi_extension_actual_journal");
        }
    }
    private static AggregatedQiExtensionReason? CostReason(StoredMobileTumoCast c)=>c.DefinitionId switch{C.LieyangDefinitionId=>AggregatedQiExtensionReason.LieyangAcceptedCost,C.JingangDefinitionId=>AggregatedQiExtensionReason.JingangAcceptedCost,_=>null};
    private static AggregatedQiExtensionReason? GainReason(StoredMobileTumoCast c)=>c.DefinitionId switch{C.YangyanDefinitionId=>AggregatedQiExtensionReason.YangyanPrimaryCommittedGain,C.MeihuaDefinitionId=>AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,_=>null};
    private static AggregatedQiWitness Witness(uint id,int generation,StoredMobileTumoCast c,bool primary)
    {
        var stamp=c.AggregatedQiExtension??throw new InvalidDataException("aggregated_qi_extension_stamp_missing");
        var impact=primary?c.RootImpact??throw new InvalidDataException("aggregated_qi_extension_primary_missing"):null;
        string accepted=Hash(JsonSerializer.Serialize(new{c.Sequence,c.OperationId,c.RequestHash,c.DefinitionId,c.ConfigurationDigest,c.Serial,c.AcceptedMs,
            c.SourceSkillId,c.DisplaySkillId,c.SkillLevel,c.WeaponGuid,c.WeaponSerial,c.TargetUid,c.TargetCreation,c.TargetSessionEpoch,
            c.MpBefore,c.MpAfter,c.CooldownReadyAtMs,c.PhysicalAttack,c.MeihuaSnapshot,c.JingangSnapshot,stamp.MovementSession,stamp.AcceptedPlayerRevisionBefore},BusinessStore.Json));
        string digest=primary?Hash(accepted+"|"+JsonSerializer.Serialize(impact,BusinessStore.Json)+"|gainSource="+stamp.PrimaryGainSourceSkill):accepted;
        return new(c.OperationId,c.DefinitionId!,c.Sequence,primary?1:0,id,generation,stamp.MovementSession,c.TargetUid??MobileBladeRootCombatContract.TargetUid,c.TargetCreation,c.TargetSessionEpoch!,
            primary?AggregatedQiParentPhase.CommittedPrimary:AggregatedQiParentPhase.AcceptedProposal,
            primary?(impact!.Trace.HitDraw.Passed?AggregatedQiPrimaryOutcome.Hit:AggregatedQiPrimaryOutcome.Miss):AggregatedQiPrimaryOutcome.NotApplicable,
            digest,primary?stamp.PrimaryPlayerRevisionBefore!.Value:stamp.AcceptedPlayerRevisionBefore,impact?.ResolvedMs??c.AcceptedMs);
    }
    private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    private static AggregatedQiActivation P(StoredAggregatedQiActivation a)=>new(a.CharacterId,a.CharacterGeneration,a.FirstCastSequence,a.ActivationOperationId,a.ParentDefinitionId);
    private static StoredAggregatedQiActivation S(AggregatedQiActivation a)=>new(a.CharacterId,a.CharacterGeneration,a.FirstCastSequence,a.ActivationOperationId,a.ParentDefinitionId);
    private static AggregatedQiWitness P(StoredAggregatedQiWitness p)=>new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds);
    private static StoredAggregatedQiWitness S(AggregatedQiWitness p)=>new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds);
    internal static AggregatedQiExtensionOwner ToPure(StoredAggregatedQiExtensionOwner s)
    {
        if(s.Upgrade is null||s.Receipts is null||s.Receipts.Any(r=>r is null||r.Parent is null)||s.Upgrade.Legacy is{} a&&a.Activation is null)throw new InvalidDataException("aggregated_qi_extension_dto_null");
        var u=s.Upgrade;var l=u.Legacy;
        return new(s.Version,s.PolicyId,s.PolicySha256,new(u.Character,u.Generation,u.FirstSequence,u.Operation,u.FirstDefinition,l is null?null:new(P(l.Activation),l.Current,l.Revision,l.ReceiptCount,l.CanonicalSha256)),
            s.OpeningCurrent,s.OpeningRevision,s.Current,s.Revision,s.Receipts.Select(r=>new AggregatedQiExtensionReceipt(r.Version,r.PolicyId,r.PolicySha256,r.ExtensionSequence,r.ResourceSequence,r.Reason,P(r.Parent),r.ChangeDigest,r.StartsExtensionLedger,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter)).ToImmutableArray());
    }
    internal static StoredAggregatedQiExtensionOwner FromPure(AggregatedQiExtensionOwner s)
    {
        var u=s.Upgrade;var l=u.Legacy;
        return new(s.Version,s.PolicyId,s.PolicySha256,new(u.Character,u.Generation,u.FirstSequence,u.Operation,u.FirstDefinition,l is null?null:new(S(l.Activation),l.Current,l.Revision,l.ReceiptCount,l.CanonicalSha256)),
            s.OpeningCurrent,s.OpeningRevision,s.Current,s.Revision,s.Receipts.Select(r=>new StoredAggregatedQiExtensionReceipt(r.Version,r.PolicyId,r.PolicySha256,r.ExtensionSequence,r.ResourceSequence,r.Reason,S(r.Parent),r.ChangeDigest,r.StartsExtensionLedger,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter)).ToArray());
    }
}
