using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// A second append-only receipt activation, not a rewrite of catalog19 policy.
// Both markers are independently required exactly when their own receipts exist.
internal static class MobilePlayerRootBatch2Policy
{
    internal static bool IsExtension(StoredMobileTumoCast c)=>MobilePlayerRootBatch2Contract.Find(c.DefinitionId) is not null;
    internal static void Validate(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(IsExtension);
        if(first is null)
        {
            if(owner.PlayerSkillBatch2PolicyId is not null||owner.PlayerSkillBatch2Sha256 is not null||
               owner.PlayerSkillBatch2FirstSequence is not null)
                throw new InvalidDataException("player_root_batch2_marker_without_receipt");
            return;
        }
        if(owner.PlayerSkillBatch2PolicyId!=MobilePlayerRootBatch2Contract.PolicyId||
           owner.PlayerSkillBatch2Sha256!=MobilePlayerRootBatch2Contract.Sha256||
           owner.PlayerSkillBatch2FirstSequence!=first.Sequence)
            throw new InvalidDataException("player_root_batch2_receipt_policy");
        foreach(var c in owner.Casts.Where(IsExtension))
        {
            var slot=MobilePlayerRootBatch2Contract.Find(c.DefinitionId)!;
            if(c.SourceSkillId!=slot.GsSkillId||c.DisplaySkillId!=slot.ClientSkillId||
               !PlayerSkillCatalog.Matches(slot.GsSkillId,slot.ClientSkillId))
                throw new InvalidDataException("player_root_batch2_receipt_identity");
        }
        // New requests cannot choose the replaced v1 identity after activation.
        // Earlier v1 receipts retain their exact one-primary meaning and bytes.
        if(owner.Casts.Any(c=>c.Sequence>=first.Sequence&&c.DefinitionId==MobilePlayerRootExtensionContract.WuyingDefinitionId))
            throw new InvalidDataException("player_root_batch2_legacy_cast_after_activation");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition definition)
    {
        if(!MobilePlayerRootBatch2Contract.MatchesDefinition(definition))return owner;
        var first=owner.Casts.FirstOrDefault(IsExtension)??throw new InvalidOperationException("player_root_batch2_accept_receipt_required");
        if(owner.PlayerSkillBatch2PolicyId is not null)
        {
            Validate(owner);return owner;
        }
        if(owner.PlayerSkillBatch2Sha256 is not null||owner.PlayerSkillBatch2FirstSequence is not null)
            throw new InvalidOperationException("player_root_batch2_partial_marker");
        return owner with{PlayerSkillBatch2PolicyId=MobilePlayerRootBatch2Contract.PolicyId,
            PlayerSkillBatch2Sha256=MobilePlayerRootBatch2Contract.Sha256,PlayerSkillBatch2FirstSequence=first.Sequence};
    }
}
