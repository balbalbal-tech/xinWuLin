using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Pure independent suffix. The old reducer is linked unchanged and must validate
// the complete v3 prefix. This reducer is not an HP/clock/save/packet authority.
internal enum AggregatedQiExtensionReason { LieyangAcceptedCost=1,YangyanPrimaryCommittedGain=2,MeihuaPrimaryCommittedGain=3,JingangAcceptedCost=4 }
internal sealed record AggregatedQiLegacyAnchor(
    [property:JsonRequired] AggregatedQiActivation Activation,[property:JsonRequired] int Current,
    [property:JsonRequired] long Revision,[property:JsonRequired] int ReceiptCount,[property:JsonRequired] string CanonicalSha256);
internal sealed record AggregatedQiExtensionUpgrade(
    [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,[property:JsonRequired] long FirstSequence,
    [property:JsonRequired] string Operation,[property:JsonRequired] string FirstDefinition,[property:JsonRequired] AggregatedQiLegacyAnchor? Legacy);
internal sealed record AggregatedQiExtensionReceipt(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] long ExtensionSequence,[property:JsonRequired] long ResourceSequence,
    [property:JsonRequired] AggregatedQiExtensionReason Reason,[property:JsonRequired] AggregatedQiWitness Parent,
    [property:JsonRequired] string ChangeDigest,[property:JsonRequired] bool StartsExtensionLedger,
    [property:JsonRequired] int CurrentBefore,[property:JsonRequired] long RevisionBefore,
    [property:JsonRequired] int RequestedDelta,[property:JsonRequired] int AppliedDelta,
    [property:JsonRequired] int CurrentAfter,[property:JsonRequired] long RevisionAfter,[property:JsonRequired] long WholeOwnerRevisionAfter);
internal sealed record AggregatedQiExtensionOwner(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicySha256,
    [property:JsonRequired] AggregatedQiExtensionUpgrade Upgrade,[property:JsonRequired] int OpeningCurrent,
    [property:JsonRequired] long OpeningRevision,[property:JsonRequired] int Current,[property:JsonRequired] long Revision,
    [property:JsonRequired] ImmutableArray<AggregatedQiExtensionReceipt> Receipts);
internal sealed record AggregatedQiExtensionProposal(AggregatedQiExtensionOwner After,AggregatedQiExtensionReceipt Receipt,bool IsReplay)
{internal bool GrantsExecutionAuthority=>false;internal bool RequiresSameWholeTransition=>true;}
internal static class AggregatedQiExtensionReducer
{
    internal const int MaximumCombinedReceipts=4096;
    internal static AggregatedQiLegacyAnchor? Anchor(AggregatedQiOwner? legacy)
    {
        if(legacy is null)return null;AggregatedQiReducer.Validate(legacy);
        return new(legacy.Activation,legacy.Current,legacy.Revision,legacy.Receipts.Length,Hash(JsonSerializer.Serialize(legacy)));
    }
    internal static AggregatedQiExtensionOwner Activate(AggregatedQiExtensionOwner? owner,AggregatedQiOwner? legacy,AggregatedQiExtensionUpgrade upgrade)
    {
        ValidateUpgrade(upgrade,legacy);
        if(owner is not null){Validate(owner,legacy);if(owner.Upgrade!=upgrade)throw new InvalidOperationException("aggregated_qi_extension_upgrade_conflict");return owner;}
        int current=legacy?.Current??C.Initial;long revision=legacy?.Revision??0;
        return new(1,C.PolicyId,C.PolicySha256,upgrade,current,revision,current,revision,ImmutableArray<AggregatedQiExtensionReceipt>.Empty);
    }
    internal static AggregatedQiExtensionProposal Stage(AggregatedQiExtensionOwner owner,AggregatedQiOwner? legacy,
        AggregatedQiExtensionReason reason,AggregatedQiWitness witness,long expectedRevision)
    {
        Validate(owner,legacy);ValidateWitness(owner.Upgrade,reason,witness);
        if(legacy is not null&&(legacy.Activation.ActivationOperationId==witness.OperationId||legacy.Receipts.Any(x=>x.Parent.OperationId==witness.OperationId)))throw new InvalidOperationException("aggregated_qi_extension_legacy_operation");
        var previous=owner.Receipts.FirstOrDefault(x=>x.Parent.OperationId==witness.OperationId);
        if(previous is not null)
        {
            if(previous.Reason!=reason||previous.Parent!=witness||previous.ChangeDigest!=Digest(owner.Upgrade,reason,witness))
                throw new InvalidOperationException("aggregated_qi_extension_replay_conflict");
            return new(owner,previous,true);
        }
        if(expectedRevision!=owner.Revision)throw new InvalidOperationException("aggregated_qi_extension_stale_revision");
        if(owner.OpeningRevision+owner.Receipts.Length>=MaximumCombinedReceipts)throw new InvalidOperationException("aggregated_qi_extension_receipt_capacity");
        var last=owner.Receipts.LastOrDefault();var oldLast=legacy?.Receipts.LastOrDefault();
        long parentSequence=last?.Parent.ParentSequence??oldLast?.Parent.ParentSequence??0;
        long time=last?.Parent.CommittedAtMilliseconds??oldLast?.Parent.CommittedAtMilliseconds??0;
        long whole=last?.WholeOwnerRevisionAfter??oldLast?.WholeOwnerRevisionAfter??0;
        if(witness.ParentSequence<=parentSequence||witness.CommittedAtMilliseconds<time||witness.WholeOwnerRevisionBefore<whole)
            throw new InvalidOperationException("aggregated_qi_extension_parent_order");
        int delta=Delta(reason),after=Math.Min(C.Capacity,owner.Current+delta);
        if(after<0)throw new InvalidOperationException("aggregated_qi_insufficient");
        var receipt=new AggregatedQiExtensionReceipt(1,C.PolicyId,C.PolicySha256,owner.Receipts.Length+1,checked(owner.Revision+1),reason,witness,
            Digest(owner.Upgrade,reason,witness),owner.Receipts.Length==0,owner.Current,owner.Revision,delta,after-owner.Current,after,checked(owner.Revision+1),checked(witness.WholeOwnerRevisionBefore+1));
        var next=owner with{Current=after,Revision=receipt.RevisionAfter,Receipts=owner.Receipts.Add(receipt)};Validate(next,legacy);return new(next,receipt,false);
    }
    internal static void Validate(AggregatedQiExtensionOwner owner,AggregatedQiOwner? legacy)
    {
        if(owner is null)throw new InvalidDataException("aggregated_qi_extension_owner_required");
        try{ValidateUpgrade(owner.Upgrade,legacy);}catch(Exception e)when(e is InvalidOperationException or ArgumentException){throw new InvalidDataException("aggregated_qi_extension_upgrade_shape",e);}
        int initial=legacy?.Current??C.Initial;long opening=legacy?.Revision??0;
        if(owner.Version!=1||owner.PolicyId!=C.PolicyId||owner.PolicySha256!=C.PolicySha256||owner.Receipts.IsDefault||
           opening+owner.Receipts.Length>MaximumCombinedReceipts||owner.OpeningCurrent!=initial||owner.OpeningRevision!=opening||
           owner.Revision!=opening+owner.Receipts.Length)throw new InvalidDataException("aggregated_qi_extension_owner_shape");
        int current=initial;long revision=opening,index=0;var oldLast=legacy?.Receipts.LastOrDefault();
        long sequence=oldLast?.Parent.ParentSequence??0,time=oldLast?.Parent.CommittedAtMilliseconds??0,whole=oldLast?.WholeOwnerRevisionAfter??0;
        var operations=new HashSet<string>(legacy?.Receipts.Select(x=>x.Parent.OperationId)??[],StringComparer.Ordinal);
        if(legacy is not null)operations.Add(legacy.Activation.ActivationOperationId);
        foreach(var r in owner.Receipts)
        {
            if(r is null)throw new InvalidDataException("aggregated_qi_extension_receipt_shape");
            try{ValidateWitness(owner.Upgrade,r.Reason,r.Parent);}catch(Exception e)when(e is InvalidOperationException or ArgumentException){throw new InvalidDataException("aggregated_qi_extension_receipt_parent",e);}
            int delta=Delta(r.Reason),after=Math.Min(C.Capacity,current+delta);
            if(r.Version!=1||r.PolicyId!=C.PolicyId||r.PolicySha256!=C.PolicySha256||r.ExtensionSequence!=index+1||r.ResourceSequence!=revision+1||
               r.RevisionBefore!=revision||r.RevisionAfter!=revision+1||r.StartsExtensionLedger!=(index==0)||r.CurrentBefore!=current||
               r.RequestedDelta!=delta||after<0||r.AppliedDelta!=after-current||r.CurrentAfter!=after||
               r.ChangeDigest!=Digest(owner.Upgrade,r.Reason,r.Parent)||!operations.Add(r.Parent.OperationId)||r.Parent.ParentSequence<=sequence||
               r.Parent.CommittedAtMilliseconds<time||r.Parent.WholeOwnerRevisionBefore<whole||r.WholeOwnerRevisionAfter!=r.Parent.WholeOwnerRevisionBefore+1)
                throw new InvalidDataException("aggregated_qi_extension_receipt_history");
            current=after;revision++;index++;sequence=r.Parent.ParentSequence;time=r.Parent.CommittedAtMilliseconds;whole=r.WholeOwnerRevisionAfter;
        }
        if(owner.Current!=current||owner.Revision!=revision)throw new InvalidDataException("aggregated_qi_extension_owner_history");
    }
    private static void ValidateUpgrade(AggregatedQiExtensionUpgrade u,AggregatedQiOwner? legacy)
    {
        if(u is null||u.Character==0||u.Generation<1||u.FirstSequence<1||!Hex(u.Operation,64)||!C.IsResourceDefinition(u.FirstDefinition))
            throw new InvalidOperationException("aggregated_qi_extension_upgrade_identity");
        if(u.Legacy!=Anchor(legacy))throw new InvalidOperationException("aggregated_qi_extension_legacy_anchor");
        if(legacy is not null&&(legacy.Activation.CharacterId!=u.Character||legacy.Activation.CharacterGeneration!=u.Generation||
           u.Operation==legacy.Activation.ActivationOperationId||u.FirstSequence<=legacy.Activation.FirstCastSequence||legacy.Receipts.Any(r=>r.Parent.ParentSequence>=u.FirstSequence)))
            throw new InvalidOperationException("aggregated_qi_extension_legacy_order");
    }
    private static void ValidateWitness(AggregatedQiExtensionUpgrade u,AggregatedQiExtensionReason reason,AggregatedQiWitness w)
    {
        if(w is null||!Hex(w.OperationId,64)||!Hex(w.ParentWitnessDigest,64)||!Hex(w.MovementSession,32)||!Hex(w.TargetSession,32)||
           w.CharacterId!=u.Character||w.CharacterGeneration!=u.Generation||w.ParentSequence<u.FirstSequence||w.TargetEntityId<1||w.TargetCreation<1||
           w.WholeOwnerRevisionBefore is <1 or long.MaxValue||w.CommittedAtMilliseconds<0)
            throw new InvalidOperationException("aggregated_qi_extension_parent_identity");
        if(w.ParentSequence==u.FirstSequence&&(w.OperationId!=u.Operation||w.ParentDefinitionId!=u.FirstDefinition))
            throw new InvalidOperationException("aggregated_qi_extension_upgrade_parent");
        bool cost=reason is AggregatedQiExtensionReason.LieyangAcceptedCost or AggregatedQiExtensionReason.JingangAcceptedCost;
        string? expected=reason switch{AggregatedQiExtensionReason.LieyangAcceptedCost=>C.LieyangDefinitionId,AggregatedQiExtensionReason.YangyanPrimaryCommittedGain=>C.YangyanDefinitionId,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain=>C.MeihuaDefinitionId,AggregatedQiExtensionReason.JingangAcceptedCost=>C.JingangDefinitionId,_=>null};
        if(expected is null||w.ParentDefinitionId!=expected||w.RootOrdinal!=(cost?0:1)||
           w.Phase!=(cost?AggregatedQiParentPhase.AcceptedProposal:AggregatedQiParentPhase.CommittedPrimary)||
           (cost?w.Outcome!=AggregatedQiPrimaryOutcome.NotApplicable:w.Outcome is not(AggregatedQiPrimaryOutcome.Hit or AggregatedQiPrimaryOutcome.Miss)))
            throw new InvalidOperationException("aggregated_qi_extension_parent_phase");
    }
    private static int Delta(AggregatedQiExtensionReason reason)=>reason switch{AggregatedQiExtensionReason.LieyangAcceptedCost=>-1,AggregatedQiExtensionReason.JingangAcceptedCost=>-2,AggregatedQiExtensionReason.YangyanPrimaryCommittedGain or AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain=>1,_=>throw new InvalidDataException("aggregated_qi_extension_reason")};
    private static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(char.IsAsciiHexDigit);
    private static string Digest(AggregatedQiExtensionUpgrade u,AggregatedQiExtensionReason r,AggregatedQiWitness w)=>Hash(JsonSerializer.Serialize(new{C.PolicyId,C.PolicySha256,Upgrade=u,Reason=r,Parent=w}));
    private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
}
