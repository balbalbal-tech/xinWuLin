using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
namespace Jianxia2.BusinessHost;

// Optional recovery-v5 suffix. Not registered by the common28 load or request path.
// The entire proposal must share the actual accepted/primary HP/MP whole-commit.
internal sealed partial class OnlineState
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<uint,StoredAggregatedQiRecoveryOwner>? MobileAggregatedQiRecovery{get;set;}
}
internal sealed partial record StoredMobileTumoCast
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredAggregatedQiRecoveryCast? AggregatedQiRecovery{get;init;}
}
internal sealed record StoredAggregatedQiRecoveryPrefix(
 [property:JsonRequired] AggregatedQiRecoveryPrefixKind Kind,[property:JsonRequired] uint Character,[property:JsonRequired] int Generation,
 [property:JsonRequired] int Current,[property:JsonRequired] long Revision,[property:JsonRequired] int ReceiptCount,
 [property:JsonRequired] long HighestParentSequence,[property:JsonRequired] long LastCommittedMilliseconds,[property:JsonRequired] long LastWholeRevision,
 [property:JsonRequired] string CanonicalSha256);
internal sealed record StoredAggregatedQiRecoveryUpgrade(
 [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,[property:JsonRequired] long FirstSequence,
 [property:JsonRequired] string Operation,[property:JsonRequired] string FirstDefinition,[property:JsonRequired] StoredAggregatedQiRecoveryPrefix Prefix);
internal sealed record StoredAggregatedQiRecoveryReceipt(
 [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
 [property:JsonRequired] long SuffixSequence,[property:JsonRequired] long ResourceSequence,
 [property:JsonRequired] AggregatedQiRecoveryReason Reason,[property:JsonRequired] StoredAggregatedQiWitness Parent,
 [property:JsonRequired] string ChangeDigest,[property:JsonRequired] int CurrentBefore,[property:JsonRequired] long RevisionBefore,
 [property:JsonRequired] int RequestedDelta,[property:JsonRequired] int AppliedDelta,[property:JsonRequired] int CurrentAfter,
 [property:JsonRequired] long RevisionAfter,[property:JsonRequired] long WholeOwnerRevisionAfter);
internal sealed record StoredAggregatedQiRecoveryOwner(
 [property:JsonRequired] int Epoch,[property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
 [property:JsonRequired] StoredAggregatedQiRecoveryUpgrade Upgrade,[property:JsonRequired] int OpeningCurrent,[property:JsonRequired] long OpeningRevision,
 [property:JsonRequired] int Current,[property:JsonRequired] long Revision,[property:JsonRequired] StoredAggregatedQiRecoveryReceipt[] Receipts);
internal sealed record StoredAggregatedQiRecoveryCast(
 [property:JsonRequired] int Epoch,[property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
 [property:JsonRequired] string MovementSession,[property:JsonRequired] long AcceptedPlayerRevisionBefore,
 [property:JsonRequired] long? PrimaryPlayerRevisionBefore,[property:JsonRequired] int? PrimaryGainSourceSkill);

internal static class MobileAggregatedQiRecoveryDefinitions
{
 internal static bool Is(string? id)=>C.IsResourceDefinition(id);
 internal static int Family(string? id)=>C.ExecutionFamilyId(id) switch
 {
  C.YangyanDefinitionId=>2458,C.LieyangDefinitionId=>1056,C.MeihuaDefinitionId=>2374,C.JingangDefinitionId=>2376,
  _=>MobileAggregatedQiExtensionDefinitions.Family(id)
 };
 internal static bool Related(string? a,string? b)=>Family(a) is >0 and var family&&family==Family(b);
 internal static MobileBladeActionDefinition? Find(bool endurance,string? id)=>MobileAggregatedQiRecoveryWireContract.Expected(endurance?MobileBladeRootEnduranceContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode,id);
 internal static MobileBladeActionDefinition? Find(OnlineState s,string? id)
 {
  // Exact existing world markers/hashes are required, not an arbitrary bool.
  string? mode=MobileBladeRootCombatPolicy.SingleWorldEnabled(s)?MobileBladeRootCombatContract.RuntimeMode:
   MobileBladeRootCombatPolicy.FieldWorldEnabled(s)?MobileBladeRootFieldContract.RuntimeMode:
   MobileBladeRootCombatPolicy.EnduranceWorldEnabled(s)?MobileBladeRootEnduranceContract.RuntimeMode:null;
  return MobileAggregatedQiRecoveryWireContract.Expected(mode,id);
 }

}
internal static class MobileAggregatedQiRecoveryStorePolicy
{
 private static AggregatedQiOwner? Legacy(OnlineState s,uint id)=>s.MobileAggregatedQi?.GetValueOrDefault(id) is{} owner?MobileAggregatedQiStorePolicy.ToPure(owner):null;
 private static AggregatedQiExtensionOwner? Extension(OnlineState s,uint id)=>s.MobileAggregatedQiExtensions?.GetValueOrDefault(id) is{} owner?MobileAggregatedQiExtensionStorePolicy.ToPure(owner):null;
 internal static MobileAggregatedQiView View(OnlineState s,uint id)
 {
  if(s.MobileAggregatedQiRecovery?.GetValueOrDefault(id) is{} r)return new(C.PolicyId,C.Version,C.PolicySha256,true,r.Current,C.Capacity,r.Revision);
  // Highest prior balance is read-through only. No migration or initial grant.
  var old=MobileAggregatedQiExtensionStorePolicy.View(s,id);
  return new(C.PolicyId,C.Version,C.PolicySha256,old.Activated,old.Current,C.Capacity,old.Revision);
 }
 private static void PrefixHistory(OnlineState s,uint id,long first)
 {
  var all=s.MobileTumoCasts![id].Casts;
  var v3=all.Where(c=>MobileAggregatedQiDefinitions.IsResourceDefinition(c.DefinitionId)).ToArray();
  var v4=all.Where(c=>MobileAggregatedQiExtensionContract.IsResourceDefinition(c.DefinitionId)).ToArray();
  if((v3.Length==0)!=(s.MobileAggregatedQi?.ContainsKey(id)!=true)||(v4.Length==0)!=(s.MobileAggregatedQiExtensions?.ContainsKey(id)!=true))
   throw new InvalidDataException("aggregated_qi_recovery_prefix_history_missing");
  if(v3.Any(c=>c.Sequence>=first)||v4.Any(c=>c.Sequence>=first))throw new InvalidDataException("aggregated_qi_recovery_prefix_after_upgrade");
  // The older policies validate actual historic casts, not just supplied hashes.
  MobileAggregatedQiStorePolicy.Validate(s);MobileAggregatedQiExtensionStorePolicy.Validate(s);
 }
 internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast c,string? session,bool publicationComplete)
 {
  if(!C.IsResourceDefinition(c.DefinitionId)||c.AggregatedQi is not null||c.AggregatedQiExtension is not null||c.AggregatedQiRecovery is not null)
   throw new InvalidOperationException("aggregated_qi_recovery_unregistered_parent");
  if(!publicationComplete)throw new InvalidOperationException("aggregated_qi_recovery_publication_incomplete");
  if(!MobileBladeRootCombatPolicy.IsEpoch(session))throw new InvalidOperationException("aggregated_qi_recovery_movement_session_required");
  var prior=next.MobileTumoCasts![id].Casts;
  if(prior.Any(x=>x.Status=="pending"||x.EndedMs>c.AcceptedMs))throw new InvalidOperationException("aggregated_qi_recovery_upgrade_pending");
  var p=next.AdventurePlayers[id];var stored=next.MobileAggregatedQiRecovery?.GetValueOrDefault(id);
  var existing=prior.Where(x=>C.IsResourceDefinition(x.DefinitionId)).ToArray();
  if((existing.Length==0)!=(stored is null))throw new InvalidOperationException("aggregated_qi_recovery_owner_history_mismatch");
  long first=stored?.Upgrade.FirstSequence??c.Sequence;PrefixHistory(next,id,first);
  var legacy=Legacy(next,id);var extension=Extension(next,id);
  var upgrade=stored is null?new AggregatedQiRecoveryUpgrade(id,p.CharacterGeneration,c.Sequence,c.OperationId,c.DefinitionId!,AggregatedQiRecoveryReducer.Anchor(legacy,extension)):ToPure(stored).Upgrade;
  var owner=AggregatedQiRecoveryReducer.Activate(stored is null?null:ToPure(stored),legacy,extension,upgrade);
  var after=c with{AggregatedQiRecovery=new(C.Epoch,C.Version,C.PolicyId,C.PolicySha256,session!,p.Revision,null,null)};
  if(CostReason(c) is{} cost)owner=AggregatedQiRecoveryReducer.Stage(owner,legacy,extension,cost,Witness(id,p.CharacterGeneration,after,false),owner.Revision).After;
  (next.MobileAggregatedQiRecovery??=[])[id]=FromPure(owner);return after;
 }
 internal static StoredMobileTumoCast StagePrimary(OnlineState next,uint id,StoredMobileTumoCast c)
 {
  if(GainReason(c) is not{} reason)return c;
  if(c.AggregatedQiRecovery is not{} stamp||stamp.PrimaryPlayerRevisionBefore is not null||stamp.PrimaryGainSourceSkill is not null||c.RootImpact is null||
     c.AggregatedQi is not null||c.AggregatedQiExtension is not null||next.MobileAggregatedQiRecovery?.GetValueOrDefault(id) is not{} stored)
   throw new InvalidOperationException("aggregated_qi_recovery_primary_pair");
  var p=next.AdventurePlayers[id];var owner=ToPure(stored);var legacy=Legacy(next,id);var extension=Extension(next,id);
  var after=c with{AggregatedQiRecovery=stamp with{PrimaryPlayerRevisionBefore=p.Revision,PrimaryGainSourceSkill=c.SourceSkillId==2374?2377:2481}};
  next.MobileAggregatedQiRecovery![id]=FromPure(AggregatedQiRecoveryReducer.Stage(owner,legacy,extension,reason,Witness(id,p.CharacterGeneration,after,true),owner.Revision).After);return after;
 }
 internal static void Validate(OnlineState s)
 {
  var owners=s.MobileAggregatedQiRecovery;
  if(owners is not null&&(owners.Count==0||owners.Values.Any(x=>x is null)||!MobileBladeRootCombatPolicy.WorldEnabled(s)||
     owners.Keys.Any(id=>!s.Characters.ContainsKey(id)||s.MobileTumoCasts?.ContainsKey(id)!=true)))throw new InvalidDataException("aggregated_qi_recovery_membership");
  foreach(var (id,ledger) in s.MobileTumoCasts??[])
  {
   var all=ledger.Casts;var resource=all.Where(c=>C.IsResourceDefinition(c.DefinitionId)).ToArray();var stored=owners?.GetValueOrDefault(id);
   if(all.Any(c=>!C.IsResourceDefinition(c.DefinitionId)&&c.AggregatedQiRecovery is not null))throw new InvalidDataException("aggregated_qi_recovery_stamp_forbidden");
   if(resource.Length==0){if(stored is not null)throw new InvalidDataException("aggregated_qi_recovery_owner_without_cast");continue;}
   if(stored is null)throw new InvalidDataException("aggregated_qi_recovery_owner_missing");
   var first=resource[0];var p=s.AdventurePlayers[id];PrefixHistory(s,id,first.Sequence);
   if(all.Any(c=>c.Sequence<first.Sequence&&(c.Status=="pending"||c.EndedMs>first.AcceptedMs))||
      all.Any(c=>c.Sequence>=first.Sequence&&!C.IsResourceDefinition(c.DefinitionId)&&MobileAggregatedQiRecoveryDefinitions.Family(c.DefinitionId)>0))
    throw new InvalidDataException("aggregated_qi_recovery_upgrade_history");
   var legacy=Legacy(s,id);var extension=Extension(s,id);var actual=ToPure(stored);AggregatedQiRecoveryReducer.Validate(actual,legacy,extension);
   var upgrade=new AggregatedQiRecoveryUpgrade(id,p.CharacterGeneration,first.Sequence,first.OperationId,first.DefinitionId!,AggregatedQiRecoveryReducer.Anchor(legacy,extension));
   if(actual.Upgrade!=upgrade)throw new InvalidDataException("aggregated_qi_recovery_actual_upgrade");
   var expected=AggregatedQiRecoveryReducer.Activate(null,legacy,extension,upgrade);
   foreach(var c in resource)
   {
    if(c.AggregatedQi is not null||c.AggregatedQiExtension is not null||c.AggregatedQiRecovery is not{} stamp||stamp.Epoch!=C.Epoch||stamp.Version!=C.Version||stamp.PolicyId!=C.PolicyId||stamp.PolicySha256!=C.PolicySha256||
       !MobileBladeRootCombatPolicy.IsEpoch(stamp.MovementSession)||stamp.AcceptedPlayerRevisionBefore<1||stamp.AcceptedPlayerRevisionBefore>=p.Revision||
       stamp.PrimaryPlayerRevisionBefore is long before&&(before<=stamp.AcceptedPlayerRevisionBefore||before>=p.Revision))
     throw new InvalidDataException("aggregated_qi_recovery_cast_binding");
    if(CostReason(c) is{} cost)
    {
     if(stamp.PrimaryPlayerRevisionBefore is not null||stamp.PrimaryGainSourceSkill is not null)throw new InvalidDataException("aggregated_qi_recovery_cost_gain_forbidden");
     expected=AggregatedQiRecoveryReducer.Stage(expected,legacy,extension,cost,Witness(id,p.CharacterGeneration,c,false),expected.Revision).After;
    }
    else if(GainReason(c) is{} gain)
    {
     if((c.RootImpact is null)!=(stamp.PrimaryPlayerRevisionBefore is null)||
        (c.RootImpact is null?stamp.PrimaryGainSourceSkill is not null:stamp.PrimaryGainSourceSkill!=(c.SourceSkillId==2374?2377:2481)))throw new InvalidDataException("aggregated_qi_recovery_gain_pair");
     if(c.RootImpact is not null)expected=AggregatedQiRecoveryReducer.Stage(expected,legacy,extension,gain,Witness(id,p.CharacterGeneration,c,true),expected.Revision).After;
    }
    else throw new InvalidDataException("aggregated_qi_recovery_unknown_reason");
   }
   if(JsonSerializer.Serialize(FromPure(expected),BusinessStore.Json)!=JsonSerializer.Serialize(stored,BusinessStore.Json))throw new InvalidDataException("aggregated_qi_recovery_actual_journal");
  }
 }
 private static AggregatedQiRecoveryReason? CostReason(StoredMobileTumoCast c)=>C.ExecutionFamilyId(c.DefinitionId) switch{C.LieyangDefinitionId=>AggregatedQiRecoveryReason.LieyangAcceptedCost,C.JingangDefinitionId=>AggregatedQiRecoveryReason.JingangAcceptedCost,_=>null};
 private static AggregatedQiRecoveryReason? GainReason(StoredMobileTumoCast c)=>C.ExecutionFamilyId(c.DefinitionId) switch{C.YangyanDefinitionId=>AggregatedQiRecoveryReason.YangyanPrimaryCommittedGain,C.MeihuaDefinitionId=>AggregatedQiRecoveryReason.MeihuaPrimaryCommittedGain,_=>null};
 private static AggregatedQiWitness Witness(uint id,int generation,StoredMobileTumoCast c,bool primary)
 {
  var stamp=c.AggregatedQiRecovery??throw new InvalidDataException("aggregated_qi_recovery_stamp_missing");
  var impact=primary?c.RootImpact??throw new InvalidDataException("aggregated_qi_recovery_primary_missing"):null;
  var cost=ConfiguredSkillResourceCost.RequireDefinitionId(c.DefinitionId!);
  string accepted=Hash(JsonSerializer.Serialize(new{C.PolicyId,C.PolicySha256,c.Sequence,c.OperationId,c.RequestHash,c.DefinitionId,c.ConfigurationDigest,c.Serial,c.AcceptedMs,
   cost.Identity,cost.Kind,cost.Amount,c.SourceSkillId,c.DisplaySkillId,c.SkillLevel,c.WeaponGuid,c.WeaponSerial,c.TargetUid,c.TargetCreation,c.TargetSessionEpoch,
   c.MpBefore,c.MpAfter,c.CooldownReadyAtMs,c.PhysicalAttack,c.MeihuaSnapshot,c.JingangSnapshot,stamp.MovementSession,stamp.AcceptedPlayerRevisionBefore},BusinessStore.Json));
  string digest=primary?Hash(accepted+"|"+JsonSerializer.Serialize(impact,BusinessStore.Json)+"|gainSource="+stamp.PrimaryGainSourceSkill):accepted;
  return new(c.OperationId,c.DefinitionId!,c.Sequence,primary?1:0,id,generation,stamp.MovementSession,c.TargetUid??MobileBladeRootCombatContract.TargetUid,c.TargetCreation,c.TargetSessionEpoch!,
   primary?AggregatedQiParentPhase.CommittedPrimary:AggregatedQiParentPhase.AcceptedProposal,
   primary?(impact!.Trace.HitDraw.Passed?AggregatedQiPrimaryOutcome.Hit:AggregatedQiPrimaryOutcome.Miss):AggregatedQiPrimaryOutcome.NotApplicable,
   digest,primary?stamp.PrimaryPlayerRevisionBefore!.Value:stamp.AcceptedPlayerRevisionBefore,impact?.ResolvedMs??c.AcceptedMs);
 }
 private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
 private static AggregatedQiWitness P(StoredAggregatedQiWitness p)=>new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds);
 private static StoredAggregatedQiWitness S(AggregatedQiWitness p)=>new(p.OperationId,p.ParentDefinitionId,p.ParentSequence,p.RootOrdinal,p.CharacterId,p.CharacterGeneration,p.MovementSession,p.TargetEntityId,p.TargetCreation,p.TargetSession,p.Phase,p.Outcome,p.ParentWitnessDigest,p.WholeOwnerRevisionBefore,p.CommittedAtMilliseconds);
 internal static AggregatedQiRecoveryOwner ToPure(StoredAggregatedQiRecoveryOwner s)
 {
  if(s.Upgrade is null||s.Upgrade.Prefix is null||s.Receipts is null||s.Receipts.Any(r=>r is null||r.Parent is null))throw new InvalidDataException("aggregated_qi_recovery_dto_null");
  var u=s.Upgrade;var a=u.Prefix;
  return new(s.Epoch,s.Version,s.PolicyId,s.PolicySha256,new(u.Character,u.Generation,u.FirstSequence,u.Operation,u.FirstDefinition,new(a.Kind,a.Character,a.Generation,a.Current,a.Revision,a.ReceiptCount,a.HighestParentSequence,a.LastCommittedMilliseconds,a.LastWholeRevision,a.CanonicalSha256)),
   s.OpeningCurrent,s.OpeningRevision,s.Current,s.Revision,s.Receipts.Select(r=>new AggregatedQiRecoveryReceipt(r.Version,r.PolicyId,r.PolicySha256,r.SuffixSequence,r.ResourceSequence,r.Reason,P(r.Parent),r.ChangeDigest,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter)).ToImmutableArray());
 }
 internal static StoredAggregatedQiRecoveryOwner FromPure(AggregatedQiRecoveryOwner s)
 {
  var u=s.Upgrade;var a=u.Prefix;
  return new(s.Epoch,s.Version,s.PolicyId,s.PolicySha256,new(u.Character,u.Generation,u.FirstSequence,u.Operation,u.FirstDefinition,new(a.Kind,a.Character,a.Generation,a.Current,a.Revision,a.ReceiptCount,a.HighestParentSequence,a.LastCommittedMilliseconds,a.LastWholeRevision,a.CanonicalSha256)),
   s.OpeningCurrent,s.OpeningRevision,s.Current,s.Revision,s.Receipts.Select(r=>new StoredAggregatedQiRecoveryReceipt(r.Version,r.PolicyId,r.PolicySha256,r.SuffixSequence,r.ResourceSequence,r.Reason,S(r.Parent),r.ChangeDigest,r.CurrentBefore,r.RevisionBefore,r.RequestedDelta,r.AppliedDelta,r.CurrentAfter,r.RevisionAfter,r.WholeOwnerRevisionAfter)).ToArray());
 }
}
