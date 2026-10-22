using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record MingjingAttributeWitness(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,
    [property:JsonRequired] string PolicyHash,[property:JsonRequired] string WorldPolicy,
    [property:JsonRequired] string WorldHash,[property:JsonRequired] uint Character,
    [property:JsonRequired] int Generation,[property:JsonRequired] int Level,
    [property:JsonRequired] int Route,[property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,[property:JsonRequired] long WeaponOwnerRevision,
    [property:JsonRequired] int? Strength,[property:JsonRequired] int? RootBone,
    [property:JsonRequired] int? Dexterity,[property:JsonRequired] int? Energy,
    [property:JsonRequired] int? Observe);
internal sealed record MingjingRootSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] MingjingAttributeWitness Attributes,
    [property:JsonRequired] LuohanMagicAttackSnapshot Staff);
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MingjingRootSnapshot? MingjingSnapshot{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? MingjingPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? MingjingPolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? MingjingPolicyFirstSequence{get;init;}
}
internal static class MobileMingjingRootPolicy
{
    private static bool Matches(StoredMobileTumoCast c)=>MobileMingjingRootContract.IsMingjing(c.DefinitionId);
    internal static uint WireGuid(uint id)=>MobileFuhuWeaponCatalog.WireGuid(id);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Matches);
        if(first is null)
        {
            if(owner.MingjingPolicyId is not null||owner.MingjingPolicySha256 is not null||owner.MingjingPolicyFirstSequence is not null)
                throw new InvalidDataException("mingjing_marker_without_receipt");
            return;
        }
        if(owner.MingjingPolicyId!=MobileMingjingRootContract.PolicyId||owner.MingjingPolicySha256!=MobileMingjingRootContract.Sha256||owner.MingjingPolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("mingjing_first_receipt_policy");
        foreach(var c in owner.Casts.Where(Matches))
            if(c.SourceSkillId!=2367||c.DisplaySkillId!=11049)throw new InvalidDataException("mingjing_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition d)
    {
        if(!MobileMingjingRootContract.MatchesDefinition(d))return owner;
        var first=owner.Casts.FirstOrDefault(Matches)??throw new InvalidOperationException("mingjing_accept_receipt_required");
        if(owner.MingjingPolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.MingjingPolicySha256 is not null||owner.MingjingPolicyFirstSequence is not null)
            throw new InvalidOperationException("mingjing_partial_marker");
        return owner with{MingjingPolicyId=MobileMingjingRootContract.PolicyId,MingjingPolicySha256=MobileMingjingRootContract.Sha256,MingjingPolicyFirstSequence=first.Sequence};
    }
    // Explicit NEW finite producer. No scalar default inside the arithmetic;
    // no claim that ten is recovered original birth/current native attributes.
    private static MingjingAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileTumoWorld is not{} world||
            !s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
            a.Level!=1||p.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("mingjing_finite_world_producer_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,MobileMingjingRootContract.ValuePolicyId,MobileMingjingRootContract.ValueSha256,
            world.Policy,world.Sha256,id,p.CharacterGeneration,a.Level,p.Route,a.Revision,p.Revision,owner.Revision,
            10,10,10,10,10);
    }
    internal static void ValidateShape(MingjingRootSnapshot? snapshot)
    {
        if(snapshot is not{Version:1,Attributes:{} a,Staff:{} staff}||
            a.Version!=1||a.PolicyId!=MobileMingjingRootContract.ValuePolicyId||a.PolicyHash!=MobileMingjingRootContract.ValueSha256||
            string.IsNullOrEmpty(a.WorldPolicy)||a.WorldPolicy.Length>256||a.WorldHash is not{Length:64}||!a.WorldHash.All(char.IsAsciiHexDigit)||
            a.Character is 0 or >0xFFFFFF||a.Generation<1||a.Level!=1||a.Route!=0||
            a.ActorRevision<1||a.PlayerRevision<1||a.WeaponOwnerRevision<1||
            a.Strength!=10||a.RootBone!=10||a.Dexterity!=10||a.Energy!=10||a.Observe!=10||
            staff.InventoryRevision!=a.WeaponOwnerRevision||staff.WeaponGuid!=WireGuid(a.Character)||
            staff.PlayerLevel!=a.Level||staff.PlayerRoute!=a.Route)
            throw new InvalidDataException("mingjing_explicit_attribute_snapshot_required");
        MingjingRootCombatArithmetic.ValidatePreparedStaff(staff);
        if(staff.Attributes.Strength18!=a.Strength||staff.Attributes.Vitalty21!=a.RootBone||
            staff.Attributes.Dexterity19!=a.Dexterity||staff.Attributes.Energy20!=a.Energy||staff.Attributes.Observe22!=a.Observe)
            throw new InvalidDataException("mingjing_attribute_staff_snapshot_mismatch");
    }
    internal static MingjingRootSnapshot Capture(OnlineState s,uint id)
    {
        var witness=Produce(s,id);
        var snapshot=new MingjingRootSnapshot(1,witness,MingjingRootCombatArithmetic.Capture(s,id));
        ValidateShape(snapshot);return snapshot;
    }
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Matches(c))
        {
            if(c.MingjingSnapshot is not null)throw new InvalidDataException("mingjing_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=2367||c.DisplaySkillId!=11049||c.SkillLevel!=1||c.ManaCost!=MobileTumoDemoPolicy.DefinitionFor(s,c).ManaCost||
            c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||
            c.WuyingThree is not null||c.MeihuaSnapshot is not null||c.LieyangTwo is not null||
            c.QiongtuSnapshot is not null||c.JingangSnapshot is not null||c.GunsaoSnapshot is not null||c.OrdinaryMissile is not null)
            throw new InvalidDataException("mingjing_snapshot_source_exclusivity");
        ValidateShape(c.MingjingSnapshot);var snap=c.MingjingSnapshot!;
        MingjingRootCombatArithmetic.ValidateSnapshot(s,id,snap.Staff);
        if(snap.Staff.WeaponGuid!=c.WeaponGuid||snap.Staff.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("mingjing_accepted_weapon_mismatch");
        var now=Produce(s,id);var accepted=snap.Attributes;
        if(accepted.ActorRevision>now.ActorRevision||accepted.PlayerRevision>now.PlayerRevision||accepted.WeaponOwnerRevision>now.WeaponOwnerRevision||
            accepted!=now with{ActorRevision=accepted.ActorRevision,PlayerRevision=accepted.PlayerRevision,WeaponOwnerRevision=accepted.WeaponOwnerRevision})
            throw new InvalidDataException("mingjing_historical_attribute_producer_changed");
    }
}
