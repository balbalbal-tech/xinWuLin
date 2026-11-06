using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatProfile;

// This module defines an isolated NEW test domain. None of these numbers are original actor stats.
public static class NewTestProfile
{
    public const string PolicyId = "NEW-isolated-unarmed-test-profile-v1";
    public const string StorageNamespace = "new-combat-test-v1"; // Identifier only; no storage is opened.
    public const int MinimumLevel = 1, MaximumLevel = 20;

    public static CharacterCreation CreateFreshTestCharacter(Guid scenarioId, Guid characterId, int testLevel = 1)
    {
        if (scenarioId == Guid.Empty || characterId == Guid.Empty) return new(false, "identity_required", null);
        if (testLevel is < MinimumLevel or > MaximumLevel) return new(false, "test_level_outside_NEW_domain", null);
        int growth = testLevel - 1;
        // NEW balancing baseline: fixed attack endpoints; no random damage range is invented.
        var attributes = new TestAttributes(25 + 3 * growth, 90 + 2 * growth,
            100 + growth, 5 + growth, 100 + 10 * growth);
        return new(true, "created_fresh_test_snapshot", new(scenarioId, characterId, testLevel, attributes));
    }

    public static ProfileProposalResult ProposeAttack(FreshTestCharacter? attacker, FreshTestCharacter? target,
        long expectedAttackerRevision, long expectedTargetRevision, uint probabilitySeed)
    {
        ProfileProposalResult Reject(string code) => new(false, code, null);
        if (attacker is null || target is null) return Reject("fresh_test_snapshot_required");
        if (attacker.ScenarioId != target.ScenarioId) return Reject("scenario_mismatch");
        if (attacker.CharacterId == target.CharacterId) return Reject("self_target_rejected");
        if (attacker.Revision != expectedAttackerRevision || target.Revision != expectedTargetRevision)
            return Reject("snapshot_revision_mismatch");

        KnownNumber Actor(FreshTestCharacter who, string field, int value) => new(value, InputOrigin.NewTemporary,
            $"{PolicyId}:{who.ScenarioId:N}/{who.CharacterId:N}@{who.Revision}:{field}");
        KnownNumber Rule(string field, int value) => new(value, InputOrigin.NewTemporary, $"{PolicyId}:rule:{field}");
        TestAttributes a = attacker.Attributes, t = target.Attributes;
        var input = new DamageInput(PhysicalDamageDomain.KnownUnarmedNoSpecialStatesV1,
            new(Actor(attacker, "attack.minimum", a.Attack), Actor(attacker, "attack.maximum", a.Attack)),
            new(Actor(attacker, "hit", a.Hit), Actor(target, "dodge", t.Dodge), Rule("hit.bonus", 0),
                Rule("hit.reduction", 0), Rule("hit.coefficientA", 10), Rule("hit.coefficientB", 10),
                Rule("hit.minimumRate", 5), Rule("hit.maximumRate", 95)),
            new(Actor(target, "fixedDefense", t.FixedDefense), Rule("defense.percent", 0), Rule("defense.penetration", 0)),
            new(Rule("series.attacker", 0), Rule("series.target", 0)),
            new(Rule("critical.chanceA", 5), Rule("critical.chanceB", 0), Rule("critical.chanceReduction", 0),
                Rule("critical.damageA", 40), Rule("critical.damageB", 0), Rule("critical.damageReduction", 0)),
            new(Rule("destiny.attackerBonus", 0), Rule("destiny.targetReduction", 0)),
            new(Rule("caller.groupPercent", 0), Rule("caller.percent", 0), Rule("caller.flat", 0)),
            Actor(target, "hp", target.CurrentHp));
        var arithmetic = PhysicalDamageResolver.Resolve(input, new(probabilitySeed, null));
        if (!arithmetic.Accepted) return Reject("arithmetic_rejected:" + arithmetic.Code);
        return new(true, "proposal_only_not_committed", new(attacker, target, input, arithmetic));
    }
}

public sealed record TestAttributes(int Attack, int Hit, int Dodge, int FixedDefense, int MaximumHp);
public sealed record CharacterCreation(bool Accepted, string Code, FreshTestCharacter? Character);

// Only this module's fresh-test factory creates snapshots. There is deliberately no old-save importer,
// JSON constructor, arbitrary attribute constructor, level-up path, HP setter or persistence method.
// This construction boundary prevents accidental mixing; it is NOT user/session authentication.
public sealed class FreshTestCharacter
{
    internal FreshTestCharacter(Guid scenarioId, Guid characterId, int level, TestAttributes attributes)
    { ScenarioId = scenarioId; CharacterId = characterId; Level = level; Attributes = attributes; }
    public string ProfileId => NewTestProfile.PolicyId;
    public string StorageNamespace => NewTestProfile.StorageNamespace;
    public Guid ScenarioId { get; }
    public Guid CharacterId { get; }
    public int Level { get; }
    public long Revision => 0; // Only fresh immutable snapshots are supported by this version.
    public TestAttributes Attributes { get; }
    public int CurrentHp => Attributes.MaximumHp;
}

public sealed record ProfileProposalResult(bool Accepted, string Code, TestAttackProposal? Proposal);
public sealed class TestAttackProposal
{
    internal TestAttackProposal(FreshTestCharacter attacker, FreshTestCharacter target,
        DamageInput inputs, DamageResolution arithmetic)
    {
        ScenarioId = attacker.ScenarioId; AttackerId = attacker.CharacterId; TargetId = target.CharacterId;
        AttackerRevision = attacker.Revision; TargetRevision = target.Revision;
        Inputs = inputs; Arithmetic = arithmetic;
    }
    public string ProfileId => NewTestProfile.PolicyId;
    public string StorageNamespace => NewTestProfile.StorageNamespace;
    public Guid ScenarioId { get; }
    public Guid AttackerId { get; }
    public Guid TargetId { get; }
    public long AttackerRevision { get; }
    public long TargetRevision { get; }
    public DamageInput Inputs { get; }
    public DamageResolution Arithmetic { get; }
    // No Apply method: target HP and RNG must be committed together by a future authoritative owner.
}
