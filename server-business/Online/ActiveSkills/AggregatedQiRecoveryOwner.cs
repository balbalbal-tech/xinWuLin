using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
namespace Jianxia2.BusinessHost.ActiveSkills;

// New recovery-only independent suffix. Structural proposals do not prove an
// actual accepted cast, empty historical save, live target or durable commit.
internal enum AggregatedQiRecoveryReason{LieyangAcceptedCost=1,YangyanPrimaryCommittedGain=2,MeihuaPrimaryCommittedGain=3,JingangAcceptedCost=4}
internal enum AggregatedQiRecoveryPrefixKind{TrulyEmpty=0,DirectLegacyV3=3,HighestExtensionV4=4}
internal sealed record AggregatedQiRecoveryPrefix(
 [property:JsonRequired] AggregatedQiRecoveryPrefixKind Kind,[property:JsonRequired] uint Character,[property:JsonRequired] int Generation,
 [property:JsonRequired] int Current,[property:JsonRequired] long Revision,[property:JsonRequired] int ReceiptCount,
 [property:JsonRequired] long HighestParentSequence,[property:JsonRequired] long LastCommittedMilliseconds,[property:JsonRequired] long LastWholeRevision,
 [property:JsonRequired] string CanonicalSha256);
internal sealed record AggregatedQiRecoveryUpgrade(
 [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,[property:JsonRequired] long FirstSequence,
 [property:JsonRequired] string Operation,[property:JsonRequired] string FirstDefinition,[property:JsonRequired] AggregatedQiRecoveryPrefix Prefix);
internal sealed record AggregatedQiRecoveryReceipt(
 [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
 [property:JsonRequired] long SuffixSequence,[property:JsonRequired] long ResourceSequence,
 [property:JsonRequired] AggregatedQiRecoveryReason Reason,[property:JsonRequired] AggregatedQiWitness Parent,
 [property:JsonRequired] string ChangeDigest,[property:JsonRequired] int CurrentBefore,[property:JsonRequired] long RevisionBefore,
 [property:JsonRequired] int RequestedDelta,[property:JsonRequired] int AppliedDelta,[property:JsonRequired] int CurrentAfter,
 [property:JsonRequired] long RevisionAfter,[property:JsonRequired] long WholeOwnerRevisionAfter);
internal sealed record AggregatedQiRecoveryOwner(
 [property:JsonRequired] int Epoch,[property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
 [property:JsonRequired] AggregatedQiRecoveryUpgrade Upgrade,[property:JsonRequired] int OpeningCurrent,[property:JsonRequired] long OpeningRevision,
 [property:JsonRequired] int Current,[property:JsonRequired] long Revision,[property:JsonRequired] ImmutableArray<AggregatedQiRecoveryReceipt> Receipts);
internal sealed record AggregatedQiRecoveryProposal(AggregatedQiRecoveryOwner After,AggregatedQiRecoveryReceipt Receipt,bool IsReplay)
{internal bool GrantsExecutionAuthority=>false;internal bool RequiresSameWholeTransition=>true;}
internal static class AggregatedQiRecoveryReducer
{
 internal const int MaximumCombinedReceipts=4096;
 internal static AggregatedQiRecoveryPrefix Anchor(AggregatedQiOwner? legacy,AggregatedQiExtensionOwner? extension)
 {
  if(legacy is not null)AggregatedQiReducer.Validate(legacy);
  if(extension is not null)AggregatedQiExtensionReducer.Validate(extension,legacy);
  var oldLast=legacy?.Receipts.LastOrDefault();var last=extension?.Receipts.LastOrDefault();
  long parent=Math.Max(legacy?.Activation.FirstCastSequence??0,extension?.Upgrade.FirstSequence??0);
  parent=Math.Max(parent,Math.Max(oldLast?.Parent.ParentSequence??0,last?.Parent.ParentSequence??0));
  return new(extension is not null?AggregatedQiRecoveryPrefixKind.HighestExtensionV4:legacy is not null?AggregatedQiRecoveryPrefixKind.DirectLegacyV3:AggregatedQiRecoveryPrefixKind.TrulyEmpty,
   extension?.Upgrade.Character??legacy?.Activation.CharacterId??0,extension?.Upgrade.Generation??legacy?.Activation.CharacterGeneration??0,
   extension?.Current??legacy?.Current??C.Initial,extension?.Revision??legacy?.Revision??0,
   (legacy?.Receipts.Length??0)+(extension?.Receipts.Length??0),parent,
   Math.Max(oldLast?.Parent.CommittedAtMilliseconds??0,last?.Parent.CommittedAtMilliseconds??0),
   Math.Max(oldLast?.WholeOwnerRevisionAfter??0,last?.WholeOwnerRevisionAfter??0),Hash(JsonSerializer.Serialize(new{Legacy=legacy,Extension=extension})));
 }
 internal static AggregatedQiRecoveryOwner Activate(AggregatedQiRecoveryOwner? owner,AggregatedQiOwner? legacy,
  AggregatedQiExtensionOwner? extension,AggregatedQiRecoveryUpgrade upgrade)
 {
  ValidateUpgrade(upgrade,legacy,extension);
  if(owner is not null){Validate(owner,legacy,extension);if(owner.Upgrade!=upgrade)throw new InvalidOperationException("qi_recovery_upgrade_conflict");return owner;}
  var prefix=upgrade.Prefix;
  return new(C.Epoch,C.Version,C.PolicyId,C.PolicySha256,upgrade,prefix.Current,prefix.Revision,prefix.Current,prefix.Revision,[]);
 }
 internal static AggregatedQiRecoveryProposal Stage(AggregatedQiRecoveryOwner owner,AggregatedQiOwner? legacy,
  AggregatedQiExtensionOwner? extension,AggregatedQiRecoveryReason reason,AggregatedQiWitness witness,long expectedRevision)
 {
  Validate(owner,legacy,extension);ValidateWitness(owner.Upgrade,reason,witness);
  if(PrefixOperations(legacy,extension).Contains(witness.OperationId))throw new InvalidOperationException("qi_recovery_prefix_operation");
  var previous=owner.Receipts.FirstOrDefault(x=>x.Parent.OperationId==witness.OperationId);
  if(previous is not null)
  {
   if(previous.Reason!=reason||previous.Parent!=witness||previous.ChangeDigest!=Digest(owner.Upgrade,reason,witness))throw new InvalidOperationException("qi_recovery_replay_conflict");
   return new(owner,previous,true);
  }
  if(expectedRevision!=owner.Revision)throw new InvalidOperationException("qi_recovery_stale_revision");
  if(owner.Upgrade.Prefix.ReceiptCount+owner.Receipts.Length>=MaximumCombinedReceipts)throw new InvalidOperationException("qi_recovery_receipt_capacity");
  var last=owner.Receipts.LastOrDefault();var prefix=owner.Upgrade.Prefix;
  if(witness.ParentSequence<=(last?.Parent.ParentSequence??prefix.HighestParentSequence)||
   witness.CommittedAtMilliseconds<(last?.Parent.CommittedAtMilliseconds??prefix.LastCommittedMilliseconds)||
   witness.WholeOwnerRevisionBefore<(last?.WholeOwnerRevisionAfter??prefix.LastWholeRevision))throw new InvalidOperationException("qi_recovery_parent_order");
  int delta=Delta(reason,witness),after=Math.Min(C.Capacity,owner.Current+delta);if(after<0)throw new InvalidOperationException("aggregated_qi_insufficient");
  var receipt=new AggregatedQiRecoveryReceipt(C.Version,C.PolicyId,C.PolicySha256,owner.Receipts.Length+1,checked(owner.Revision+1),reason,witness,
   Digest(owner.Upgrade,reason,witness),owner.Current,owner.Revision,delta,after-owner.Current,after,checked(owner.Revision+1),checked(witness.WholeOwnerRevisionBefore+1));
  var next=owner with{Current=after,Revision=receipt.RevisionAfter,Receipts=owner.Receipts.Add(receipt)};Validate(next,legacy,extension);return new(next,receipt,false);
 }
 internal static void Validate(AggregatedQiRecoveryOwner owner,AggregatedQiOwner? legacy,AggregatedQiExtensionOwner? extension)
 {
  if(owner is null)throw new InvalidDataException("qi_recovery_owner_missing");
  try{ValidateUpgrade(owner.Upgrade,legacy,extension);}catch(Exception e)when(e is InvalidOperationException or ArgumentException){throw new InvalidDataException("qi_recovery_upgrade_shape",e);}
  var p=owner.Upgrade.Prefix;
  if(owner.Epoch!=C.Epoch||owner.Version!=C.Version||owner.PolicyId!=C.PolicyId||owner.PolicySha256!=C.PolicySha256||owner.Receipts.IsDefault||
   p.ReceiptCount+owner.Receipts.Length>MaximumCombinedReceipts||owner.OpeningCurrent!=p.Current||owner.OpeningRevision!=p.Revision||
   owner.Revision!=p.Revision+owner.Receipts.Length)throw new InvalidDataException("qi_recovery_owner_shape");
  int current=p.Current,index=0;long revision=p.Revision,parent=p.HighestParentSequence,time=p.LastCommittedMilliseconds,whole=p.LastWholeRevision;
  var operations=PrefixOperations(legacy,extension);
  foreach(var r in owner.Receipts)
  {
   if(r is null)throw new InvalidDataException("qi_recovery_receipt_shape");
   try{ValidateWitness(owner.Upgrade,r.Reason,r.Parent);}catch(Exception e)when(e is InvalidOperationException or ArgumentException){throw new InvalidDataException("qi_recovery_parent_shape",e);}
   int delta=Delta(r.Reason,r.Parent),after=Math.Min(C.Capacity,current+delta);
   if(r.Version!=C.Version||r.PolicyId!=C.PolicyId||r.PolicySha256!=C.PolicySha256||r.SuffixSequence!=index+1||r.ResourceSequence!=revision+1||
    r.CurrentBefore!=current||r.RevisionBefore!=revision||r.RequestedDelta!=delta||after<0||r.AppliedDelta!=after-current||r.CurrentAfter!=after||r.RevisionAfter!=revision+1||
    r.WholeOwnerRevisionAfter!=r.Parent.WholeOwnerRevisionBefore+1||r.ChangeDigest!=Digest(owner.Upgrade,r.Reason,r.Parent)||!operations.Add(r.Parent.OperationId)||
    r.Parent.ParentSequence<=parent||r.Parent.CommittedAtMilliseconds<time||r.Parent.WholeOwnerRevisionBefore<whole)throw new InvalidDataException("qi_recovery_receipt_history");
   current=after;revision++;index++;parent=r.Parent.ParentSequence;time=r.Parent.CommittedAtMilliseconds;whole=r.WholeOwnerRevisionAfter;
  }
  if(owner.Current!=current||owner.Revision!=revision)throw new InvalidDataException("qi_recovery_owner_history");
 }
 private static void ValidateUpgrade(AggregatedQiRecoveryUpgrade u,AggregatedQiOwner? legacy,AggregatedQiExtensionOwner? extension)
 {
  if(u is null||u.Character==0||u.Generation<1||u.FirstSequence<1||!Hex(u.Operation,64)||!C.IsResourceDefinition(u.FirstDefinition)||u.Prefix is null)
   throw new InvalidOperationException("qi_recovery_upgrade_identity");
  if(u.Prefix!=Anchor(legacy,extension))throw new InvalidOperationException("qi_recovery_prefix_anchor");
  if(u.Prefix.Kind!=AggregatedQiRecoveryPrefixKind.TrulyEmpty&&(u.Prefix.Character!=u.Character||u.Prefix.Generation!=u.Generation))
   throw new InvalidOperationException("qi_recovery_prefix_character");
  if(u.FirstSequence<=u.Prefix.HighestParentSequence||PrefixOperations(legacy,extension).Contains(u.Operation))throw new InvalidOperationException("qi_recovery_prefix_order");
 }
 private static void ValidateWitness(AggregatedQiRecoveryUpgrade u,AggregatedQiRecoveryReason reason,AggregatedQiWitness w)
 {
  if(w is null||!Hex(w.OperationId,64)||!Hex(w.ParentWitnessDigest,64)||!Hex(w.MovementSession,32)||!Hex(w.TargetSession,32)||
   w.CharacterId!=u.Character||w.CharacterGeneration!=u.Generation||w.ParentSequence<u.FirstSequence||w.TargetEntityId<1||w.TargetCreation<1||
   w.WholeOwnerRevisionBefore is <1 or long.MaxValue||w.CommittedAtMilliseconds<0)throw new InvalidOperationException("qi_recovery_parent_identity");
  if(w.ParentSequence==u.FirstSequence?(w.OperationId!=u.Operation||w.ParentDefinitionId!=u.FirstDefinition):w.OperationId==u.Operation)
   throw new InvalidOperationException("qi_recovery_upgrade_parent");
  bool cost=reason is AggregatedQiRecoveryReason.LieyangAcceptedCost or AggregatedQiRecoveryReason.JingangAcceptedCost;
  string? expected=reason switch{AggregatedQiRecoveryReason.LieyangAcceptedCost=>C.LieyangDefinitionId,AggregatedQiRecoveryReason.YangyanPrimaryCommittedGain=>C.YangyanDefinitionId,
   AggregatedQiRecoveryReason.MeihuaPrimaryCommittedGain=>C.MeihuaDefinitionId,AggregatedQiRecoveryReason.JingangAcceptedCost=>C.JingangDefinitionId,_=>null};
  if(expected is null||C.ExecutionFamilyId(w.ParentDefinitionId)!=expected||w.RootOrdinal!=(cost?0:1)||w.Phase!=(cost?AggregatedQiParentPhase.AcceptedProposal:AggregatedQiParentPhase.CommittedPrimary)||
   (cost?w.Outcome!=AggregatedQiPrimaryOutcome.NotApplicable:w.Outcome is not(AggregatedQiPrimaryOutcome.Hit or AggregatedQiPrimaryOutcome.Miss)))throw new InvalidOperationException("qi_recovery_parent_phase");
 }
 private static HashSet<string> PrefixOperations(AggregatedQiOwner? legacy,AggregatedQiExtensionOwner? extension)
 {
  var set=new HashSet<string>(StringComparer.Ordinal);
  if(legacy is not null){set.Add(legacy.Activation.ActivationOperationId);foreach(var r in legacy.Receipts)set.Add(r.Parent.OperationId);}
  if(extension is not null){set.Add(extension.Upgrade.Operation);foreach(var r in extension.Receipts)set.Add(r.Parent.OperationId);}return set;
 }
 private static int Delta(AggregatedQiRecoveryReason reason,AggregatedQiWitness witness)
 {
  if(reason is AggregatedQiRecoveryReason.YangyanPrimaryCommittedGain or AggregatedQiRecoveryReason.MeihuaPrimaryCommittedGain)return 1;
  if(reason is not(AggregatedQiRecoveryReason.LieyangAcceptedCost or AggregatedQiRecoveryReason.JingangAcceptedCost))throw new InvalidDataException("qi_recovery_reason");
  var cost=ConfiguredSkillResourceCost.RequireDefinitionId(witness.ParentDefinitionId);
  if(cost.Kind!="aggregated_qi")throw new InvalidDataException("qi_recovery_cost_capability");
  return -cost.Amount;
 }
 private static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(char.IsAsciiHexDigit);
 private static string Digest(AggregatedQiRecoveryUpgrade u,AggregatedQiRecoveryReason r,AggregatedQiWitness w)=>Hash(JsonSerializer.Serialize(new{C.PolicyId,C.PolicySha256,Upgrade=u,Reason=r,Parent=w,RequestedDelta=Delta(r,w)}));
 private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
}
