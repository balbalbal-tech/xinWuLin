using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerWeaponSkillPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? PlayerWeaponSkillSha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? PlayerWeaponSkillFirstSequence{get;init;}
}
// Inventory grants and skill activation are independent receipts. Old owners
// omit all three fields. First successful116/722 cast activates this policy in
// the same whole commit as its one MP debit; merely selecting a skill does not.
internal static class MobilePlayerRootWeaponPolicy
{
    private static bool Matches(StoredMobileTumoCast c)=>MobilePlayerRootWeaponContract.Find(c.DefinitionId) is not null;
    internal static void Validate(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Matches);
        if(first is null)
        {
            if(owner.PlayerWeaponSkillPolicyId is not null||owner.PlayerWeaponSkillSha256 is not null||owner.PlayerWeaponSkillFirstSequence is not null)
                throw new InvalidDataException("player_weapon_skill_marker_without_receipt");
            return;
        }
        if(owner.PlayerWeaponSkillPolicyId!=MobilePlayerRootWeaponContract.PolicyId||owner.PlayerWeaponSkillSha256!=MobilePlayerRootWeaponContract.Sha256||owner.PlayerWeaponSkillFirstSequence!=first.Sequence)
            throw new InvalidDataException("player_weapon_skill_receipt_policy");
        foreach(var c in owner.Casts.Where(Matches))
        {
            var slot=MobilePlayerRootWeaponContract.Find(c.DefinitionId)!;
            if(c.SourceSkillId!=slot.GsSkillId||c.DisplaySkillId!=slot.ClientSkillId||!PlayerSkillCatalog.Matches(slot.GsSkillId,slot.ClientSkillId))
                throw new InvalidDataException("player_weapon_skill_receipt_identity");
        }
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition definition)
    {
        if(!MobilePlayerRootWeaponContract.MatchesDefinition(definition))return owner;
        var first=owner.Casts.FirstOrDefault(Matches)??throw new InvalidOperationException("player_weapon_skill_accept_receipt_required");
        if(owner.PlayerWeaponSkillPolicyId is not null){Validate(owner);return owner;}
        if(owner.PlayerWeaponSkillSha256 is not null||owner.PlayerWeaponSkillFirstSequence is not null)
            throw new InvalidOperationException("player_weapon_skill_partial_marker");
        return owner with{PlayerWeaponSkillPolicyId=MobilePlayerRootWeaponContract.PolicyId,PlayerWeaponSkillSha256=MobilePlayerRootWeaponContract.Sha256,PlayerWeaponSkillFirstSequence=first.Sequence};
    }
}
