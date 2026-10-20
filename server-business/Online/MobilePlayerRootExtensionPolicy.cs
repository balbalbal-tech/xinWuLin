using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
// Additive per-owner activation, never a rewrite of the catalog18 world marker.
// The first accepted new root records this exact extension in the same durable
// debit/target/cooldown receipt transaction. Old owners need no migration.
internal static class MobilePlayerRootExtensionPolicy
{
    internal static bool IsExtension(StoredMobileTumoCast c)=>MobilePlayerRootExtensionContract.Find(c.DefinitionId) is not null;
    internal static void Validate(StoredMobileTumoCasts owner)
    {
        bool has=owner.Casts.Any(IsExtension);
        if(has?owner.PlayerSkillExtensionPolicyId!=MobilePlayerRootExtensionContract.PolicyId||owner.PlayerSkillExtensionSha256!=MobilePlayerRootExtensionContract.Sha256:
            owner.PlayerSkillExtensionPolicyId is not null||owner.PlayerSkillExtensionSha256 is not null)
            throw new InvalidDataException("player_root_extension_receipt_policy");
        foreach(var c in owner.Casts.Where(IsExtension))
            if(c.SourceSkillId is not int gs||c.DisplaySkillId is not int client||!MobilePlayerRootExtensionContract.MatchesIdentity(gs,client))
                throw new InvalidDataException("player_root_extension_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition definition)=>
        MobilePlayerRootExtensionContract.MatchesDefinition(definition)?owner with{
            PlayerSkillExtensionPolicyId=MobilePlayerRootExtensionContract.PolicyId,
            PlayerSkillExtensionSha256=MobilePlayerRootExtensionContract.Sha256}:owner;
}
