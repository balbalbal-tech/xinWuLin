using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Research.ShaolinTeacher;

// Detached source observations, never an ordinary-player save or grant API.
// In particular, a LifeSkill/BusinessSkill integer cannot implicitly become this type.
public readonly record struct GsCombatSkillId
{
    public const string SourceNamespace = "gs-combat@5988037fa7f800370581c30c23d3b12a37655a9c";
    public int Value { get; }
    public GsCombatSkillId(int value)
    {
        if (value is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(value));
        Value = value;
    }
}

public enum ObservedOwnership { Unknown, Unlearned, Learned }

public sealed record CombatSkillObservation
{
    public GsCombatSkillId Id { get; }
    public ObservedOwnership Ownership { get; }
    public int BaseLevel { get; }
    public int EffectiveLevel { get; }
    public CombatSkillObservation(GsCombatSkillId id, ObservedOwnership ownership, int baseLevel, int effectiveLevel)
    {
        if (id.Value is < 1 or > 65535 || !Enum.IsDefined(ownership) ||
            baseLevel is < 0 or > 255 || effectiveLevel is < 0 or > 255 ||
            (ownership == ObservedOwnership.Learned ? baseLevel == 0 : baseLevel != 0 || effectiveLevel != 0))
            throw new ArgumentException("invalid_combat_observation");
        Id = id; Ownership = ownership; BaseLevel = baseLevel; EffectiveLevel = effectiveLevel;
    }
}

// Missing observations stay unknown. Only an explicit Unlearned observation means zero.
// This avoids treating a truncated life-skill-only snapshot as a combat learned list.
public sealed class DetachedCombatObservations
{
    private readonly ReadOnlyDictionary<GsCombatSkillId, CombatSkillObservation> entries;
    public DetachedCombatObservations(IEnumerable<CombatSkillObservation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var copy = new Dictionary<GsCombatSkillId, CombatSkillObservation>();
        foreach (var item in observations)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (!copy.TryAdd(item.Id, item)) throw new ArgumentException("duplicate_combat_observation");
        }
        entries = new(copy);
    }
    public CombatSkillObservation? Get(GsCombatSkillId id) => entries.GetValueOrDefault(id);
}

public sealed record DetachedTeacherPlayer(int Faction, int Route, int Level, long Experience, long? Cash);
public sealed record TeacherPrerequisite(int SkillId, int EffectiveLevel);
public sealed record TeacherKeypoint(int SkillLevel, int PlayerLevel, int Experience, int DisplayedReputation);

public sealed class TeacherDefinition
{
    public int SkillId { get; }
    public string Name { get; }
    public int ConfiguredMaxLevel { get; }
    public int TeacherMaxLevel { get; }
    public int Relationship { get; }
    public IReadOnlyList<TeacherPrerequisite> Prerequisites { get; }
    public IReadOnlyList<TeacherKeypoint> Keypoints { get; }
    public bool HasSourceMaximumConflict => ConfiguredMaxLevel != TeacherMaxLevel;
    internal TeacherDefinition(CatalogEntry entry)
    {
        SkillId = entry.SkillId; Name = entry.Name; ConfiguredMaxLevel = entry.ConfiguredMaxLevel;
        TeacherMaxLevel = entry.TeacherMaxLevel; Relationship = entry.Relationship;
        Prerequisites = Array.AsReadOnly(entry.Prerequisites.ToArray());
        Keypoints = Array.AsReadOnly(entry.Keypoints.ToArray());
    }
}

public sealed record TeacherCalculation(int CurrentEffectiveLevel, int ThresholdQueryLevel,
    int RequiredPlayerLevel, long ExperienceCost, double CashAdmissionThreshold, long CashDebit,
    int DisplayedReputation, bool ReputationEnforced);

public sealed record DetachedTeacherQuote(GsCombatSkillId Skill, string Status, int? SourceCheckCode,
    TeacherCalculation? Calculation, string? SourceMutationBranch)
{
    // Never confuse a successful source predicate with permission or runtime admission.
    public bool ProductionAdmitted => false;
}

internal sealed record CatalogEntry(int SkillId, string Name, int ConfiguredMaxLevel, int TeacherMaxLevel,
    int Relationship, TeacherPrerequisite[] Prerequisites, TeacherKeypoint[] Keypoints);
internal sealed record CatalogDocument(string Schema, string SourceCommit, int TeacherFaction,
    int TeacherRoute, CatalogEntry[] Skills);

public sealed class ShaolinTeacherQuotes
{
    public const string Policy = "DETACHED-GS-Shaolin-teacher-quotes-v1";
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private readonly ReadOnlyDictionary<int, TeacherDefinition> definitions;
    public IReadOnlyDictionary<int, TeacherDefinition> Definitions => definitions;
    private ShaolinTeacherQuotes(IEnumerable<TeacherDefinition> rows) =>
        definitions = new(rows.ToDictionary(row => row.SkillId));

    public static ShaolinTeacherQuotes Load(string candidateRoot)
    {
        byte[]? verifiedCatalog = null;
        foreach (var (path, expected) in new[] {
            ("source/teacher.lua", "38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3"),
            ("source/skill_tree.lua", "e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361"),
            ("source/faction_head.lua", "5bedf6886a05fcad40f1014592d71fddad72dc245baa7060774d6361f3c66b41"),
            ("source/skills.txt", "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5"),
            ("source/teacher-catalog.json", "13894f7f5224058878ab13e799148bbd0ec29c15bbe230c18d6737c25194f7ec") })
        {
            var bytes = File.ReadAllBytes(Path.Combine(candidateRoot, path.Replace('/', Path.DirectorySeparatorChar)));
            if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("teacher_source_identity:" + path);
            if (path == "source/teacher-catalog.json") verifiedCatalog = bytes;
        }
        var document = JsonSerializer.Deserialize<CatalogDocument>(
            verifiedCatalog ?? throw new InvalidDataException("teacher_catalog_unverified"), new JsonSerializerOptions {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow })
            ?? throw new InvalidDataException("teacher_catalog_missing");
        if (document.Schema != Policy || document.SourceCommit != SourceCommit ||
            document.TeacherFaction != 1 || document.TeacherRoute != 4 ||
            !document.Skills.Select(row => row.SkillId).SequenceEqual(Enumerable.Range(33, 12)))
            throw new InvalidDataException("teacher_catalog_domain");
        return new(document.Skills.Select(row => new TeacherDefinition(row)));
    }

    public DetachedTeacherQuote Quote(GsCombatSkillId skill, DetachedTeacherPlayer? player,
        DetachedCombatObservations observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        DetachedTeacherQuote Stop(string status, int? sourceCode = null, TeacherCalculation? math = null) =>
            new(skill, status, sourceCode, math, null);
        if (!definitions.TryGetValue(skill.Value, out var definition)) return Stop("unsupported_combat_skill");
        // NEW boundary: a cross-file disagreement is not repaired by picking either maximum.
        if (definition.HasSourceMaximumConflict) return Stop("source_maximum_conflict");
        if (player is null) return Stop("player_context_unknown");
        if (player.Level is < 1 or > 120 || player.Experience < 0 || player.Cash < 0)
            return Stop("invalid_detached_player");
        // Source 玄苦.main, followed by faction_head.learn_skill. These are access gates,
        // not invented return codes from canlearnskill.
        if (player.Faction != 1 || player.Route != 4) return Stop("teacher_faction1_route4_required");
        var current = observations.Get(skill);
        if (current is null || current.Ownership == ObservedOwnership.Unknown)
            return Stop("combat_ownership_unknown");
        if (current.EffectiveLevel >= definition.TeacherMaxLevel)
            return Stop("teacher_menu_maximum_boundary");
        var math = Calculate(definition, current.EffectiveLevel);
        // Preserve the original canlearnskill failure order: level, EXP, prerequisites, cash.
        if (player.Level < math.RequiredPlayerLevel) return Stop("player_level_insufficient", 2, math);
        if (player.Experience < math.ExperienceCost) return Stop("experience_insufficient", 3, math);
        var prerequisites = CheckPrerequisites(definition, current.Ownership, observations);
        if (prerequisites is null) return Stop("prerequisite_ownership_unknown", null, math);
        if (!prerequisites.Value) return Stop("prerequisite_insufficient", 5, math);
        if (player.Cash is not long cash) return Stop("cash_unknown", null, math);
        if (cash < math.CashAdmissionThreshold) return Stop("cash_insufficient", 6, math);
        return new(skill, "source_predicate_satisfied_production_blocked", 1, math,
            current.Ownership == ObservedOwnership.Unlearned ? "LearnSkill" : "LevelUpSkill");
    }

    private static bool? CheckPrerequisites(TeacherDefinition definition, ObservedOwnership current,
        DetachedCombatObservations observations)
    {
        // HaveLearnedSkill is ownership, not EffectiveLevel > 0.
        if (current == ObservedOwnership.Learned || definition.Prerequisites.Count == 0) return true;
        bool unknown = false;
        foreach (var prerequisite in definition.Prerequisites)
        {
            var entry = observations.Get(new(prerequisite.SkillId));
            if (entry is null || entry.Ownership == ObservedOwnership.Unknown) { unknown = true; continue; }
            bool meets = entry.EffectiveLevel >= prerequisite.EffectiveLevel;
            if (definition.Relationship == 0 && meets) return true;
            if (definition.Relationship == 1 && !meets) return false;
        }
        if (unknown) return null;
        return definition.Relationship == 1;
    }

    public TeacherCalculation Calculate(GsCombatSkillId skill, int currentEffectiveLevel)
    {
        if (!definitions.TryGetValue(skill.Value, out var definition))
            throw new ArgumentOutOfRangeException(nameof(skill));
        if (definition.HasSourceMaximumConflict) throw new InvalidDataException("source_maximum_conflict");
        return Calculate(definition, currentEffectiveLevel);
    }

    private static TeacherCalculation Calculate(TeacherDefinition definition, int current)
    {
        if (current < 0 || current >= definition.TeacherMaxLevel)
            throw new ArgumentOutOfRangeException(nameof(current));
        int next = current + 1;
        float level = InterpolateFiniteSource(definition.Keypoints, next, row => row.PlayerLevel);
        float reputation = InterpolateFiniteSource(definition.Keypoints, next, row => row.DisplayedReputation);
        // All admitted source tables/levels produce exact integer float32 thresholds.
        if (level != MathF.Truncate(level)) throw new InvalidDataException("noninteger_source_level");
        // Products are exact in binary64 over this finite source domain; no generic Lua evaluator.
        double cost = Math.Floor(definition.Keypoints[0].Experience +
            (current - 1d) * current * definition.Keypoints[1].Experience / 2d);
        return new(current, next, checked((int)level), checked((long)cost), cost / 2d,
            checked((long)Math.Floor(cost / 2d)), checked((int)MathF.Floor(reputation)), false);
    }

    private static float InterpolateFiniteSource(IReadOnlyList<TeacherKeypoint> points, int requested,
        Func<TeacherKeypoint, int> column)
    {
        float x = requested;
        for (int i = 0; i + 1 < points.Count; i++)
        {
            float x0 = points[i].SkillLevel, x1 = points[i + 1].SkillLevel;
            float y0 = column(points[i]), y1 = column(points[i + 1]);
            if (x == x0) return y0;
            if (x == x1) return y1;
            if (x > x0 && x < x1)
            {
                // Native subss/divss/subss/mulss/addss order, no FMA or final floor.
                float dy = y1 - y0, dx = x1 - x0, slope = dy / dx, t = x - x0;
                float product = t * slope;
                return product + y0;
            }
        }
        throw new InvalidDataException("native_linear_no_matching_segment");
    }

    public static void RequireProductionAdmission() => throw new InvalidOperationException(
        "ordinary_combat_ownership; authenticated_teacher_contact; Route4/source302/reset; " +
        "atomic_EXP_cash_learn_effective_recompute; native_skill_consumers_resources; cold_load_replay");
}
