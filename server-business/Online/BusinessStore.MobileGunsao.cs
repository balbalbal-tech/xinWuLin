using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record GunsaoAttributeWitness(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,
    [property:JsonRequired] string PolicyHash,[property:JsonRequired] string WorldPolicy,
    [property:JsonRequired] string WorldHash,[property:JsonRequired] uint Character,
    [property:JsonRequired] int Generation,[property:JsonRequired] int Level,
    [property:JsonRequired] int Route,[property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,[property:JsonRequired] long WeaponOwnerRevision,
    [property:JsonRequired] int? Strength,[property:JsonRequired] int? RootBone,
    [property:JsonRequired] int? Dexterity,[property:JsonRequired] int? Energy,
    [property:JsonRequired] int? Observe);
internal sealed record GunsaoRootSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] GunsaoAttributeWitness Attributes,
    [property:JsonRequired] BladePhysicalAttackSnapshot Stick);
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public GunsaoRootSnapshot? GunsaoSnapshot{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GunsaoPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? GunsaoPolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? GunsaoPolicyFirstSequence{get;init;}
}
internal static class MobileGunsaoRootPolicy
{
    private static bool Matches(StoredMobileTumoCast c)=>MobileGunsaoRootContract.IsGunsao(c.DefinitionId);
    internal static uint WireGuid(uint id)=>RootWeaponLiveCombatAdapter.WireGuid(116,id);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Matches);
        if(first is null)
        {
            if(owner.GunsaoPolicyId is not null||owner.GunsaoPolicySha256 is not null||owner.GunsaoPolicyFirstSequence is not null)
                throw new InvalidDataException("gunsao_marker_without_receipt");
            return;
        }
        if(owner.GunsaoPolicyId!=MobileGunsaoRootContract.PolicyId||owner.GunsaoPolicySha256!=MobileGunsaoRootContract.Sha256||owner.GunsaoPolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("gunsao_first_receipt_policy");
        foreach(var c in owner.Casts.Where(Matches))
            if(c.SourceSkillId!=2337||c.DisplaySkillId!=11803)throw new InvalidDataException("gunsao_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition d)
    {
        if(!MobileGunsaoRootContract.MatchesDefinition(d))return owner;
        var first=owner.Casts.FirstOrDefault(Matches)??throw new InvalidOperationException("gunsao_accept_receipt_required");
        if(owner.GunsaoPolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.GunsaoPolicySha256 is not null||owner.GunsaoPolicyFirstSequence is not null)
            throw new InvalidOperationException("gunsao_partial_marker");
        return owner with{GunsaoPolicyId=MobileGunsaoRootContract.PolicyId,GunsaoPolicySha256=MobileGunsaoRootContract.Sha256,GunsaoPolicyFirstSequence=first.Sequence};
    }
    // Explicit NEW finite producer. No scalar default inside the arithmetic;
    // no claim that ten is recovered original birth/current native attributes.
    private static GunsaoAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileTumoWorld is not{} world||
            !s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
            a.Level!=1||p.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("gunsao_finite_world_producer_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,MobileGunsaoRootContract.ValuePolicyId,MobileGunsaoRootContract.ValueSha256,
            world.Policy,world.Sha256,id,p.CharacterGeneration,a.Level,p.Route,a.Revision,p.Revision,owner.Revision,
            10,10,10,10,10);
    }
    internal static void ValidateShape(GunsaoRootSnapshot? snapshot)
    {
        if(snapshot is not{Version:1,Attributes:{} a,Stick:{} stick}||
            a.Version!=1||a.PolicyId!=MobileGunsaoRootContract.ValuePolicyId||a.PolicyHash!=MobileGunsaoRootContract.ValueSha256||
            string.IsNullOrEmpty(a.WorldPolicy)||a.WorldPolicy.Length>256||a.WorldHash is not{Length:64}||!a.WorldHash.All(char.IsAsciiHexDigit)||
            a.Character is 0 or >0xFFFFFF||a.Generation<1||a.Level!=1||a.Route!=0||
            a.ActorRevision<1||a.PlayerRevision<1||a.WeaponOwnerRevision<1||
            a.Strength!=10||a.RootBone!=10||a.Dexterity!=10||a.Energy!=10||a.Observe!=10||
            stick.InventoryRevision!=a.WeaponOwnerRevision||stick.WeaponGuid!=WireGuid(a.Character)||
            stick.PlayerLevel!=a.Level||stick.PlayerRoute!=a.Route)
            throw new InvalidDataException("gunsao_explicit_attribute_snapshot_required");
        RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(116,stick,stick);
        if(stick.Attributes.Strength18!=a.Strength||stick.Attributes.Vitalty21!=a.RootBone||
            stick.Attributes.Dexterity19!=a.Dexterity||stick.Attributes.Energy20!=a.Energy||stick.Attributes.Observe22!=a.Observe)
            throw new InvalidDataException("gunsao_attribute_stick_snapshot_mismatch");
    }
    internal static GunsaoRootSnapshot Capture(OnlineState s,uint id)
    {
        var witness=Produce(s,id);
        var snapshot=new GunsaoRootSnapshot(1,witness,GunsaoRootCombatArithmetic.Capture(s,id));
        ValidateShape(snapshot);return snapshot;
    }
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Matches(c))
        {
            if(c.GunsaoSnapshot is not null)throw new InvalidDataException("gunsao_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=2337||c.DisplaySkillId!=11803||c.SkillLevel!=1||c.ManaCost!=MobileTumoDemoPolicy.DefinitionFor(s,c).ManaCost||
            c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||
            c.WuyingThree is not null||c.MeihuaSnapshot is not null||c.LieyangTwo is not null||
            c.QiongtuSnapshot is not null||c.JingangSnapshot is not null||c.OrdinaryMissile is not null)
            throw new InvalidDataException("gunsao_snapshot_source_exclusivity");
        ValidateShape(c.GunsaoSnapshot);var snap=c.GunsaoSnapshot!;
        GunsaoRootCombatArithmetic.ValidateSnapshot(s,id,snap.Stick);
        if(snap.Stick.WeaponGuid!=c.WeaponGuid||snap.Stick.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("gunsao_accepted_weapon_mismatch");
        var now=Produce(s,id);var accepted=snap.Attributes;
        if(accepted.ActorRevision>now.ActorRevision||accepted.PlayerRevision>now.PlayerRevision||accepted.WeaponOwnerRevision>now.WeaponOwnerRevision||
            accepted!=now with{ActorRevision=accepted.ActorRevision,PlayerRevision=accepted.PlayerRevision,WeaponOwnerRevision=accepted.WeaponOwnerRevision})
            throw new InvalidDataException("gunsao_historical_attribute_producer_changed");
    }
}
