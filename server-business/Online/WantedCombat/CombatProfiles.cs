using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.WantedCombat;

/// <summary>
/// Explicit NEW finite attributes. Missing legacy attributes are never represented by this record.
/// AttackMaximumExclusive is excluded from mode-zero sampling. V1 admits Series zero only.
/// </summary>
public sealed record WantedCombatStats(
    [property: JsonRequired] int MaxHp,
    [property: JsonRequired] int AttackMinimum,
    [property: JsonRequired] int AttackMaximumExclusive,
    [property: JsonRequired] int Hit,
    [property: JsonRequired] int Dodge,
    [property: JsonRequired] int FixedDefense,
    [property: JsonRequired] int PercentDefense,
    [property: JsonRequired] int PenetrationPercent,
    [property: JsonRequired] int Series)
{
    public void Validate()
    {
        // These are NEW admission bounds, chosen to keep every admitted int32 arithmetic stage safe.
        if (MaxHp is < 1 or > 1_000_000 || AttackMinimum is < 1 or > 100_000 ||
            AttackMaximumExclusive <= AttackMinimum || AttackMaximumExclusive > 100_001 ||
            Hit is < 0 or > 1_000_000 || Dodge is < 1 or > 1_000_000 ||
            FixedDefense is < 0 or > 100_000 || PercentDefense is < 0 or > 100 ||
            PenetrationPercent is < 0 or > 100 || Series != 0)
            throw new InvalidDataException("wanted_combat_stats_outside_v1_bounds");
    }
}

/// <summary>
/// A versioned NEW design profile. A player profile is effective only after separate trusted,
/// explicit host import for that player/generation; loading this file grants no such permission.
/// </summary>
public sealed record WantedCombatProfile(
    [property: JsonRequired] string Id,
    [property: JsonRequired] int Revision,
    [property: JsonRequired] string Provenance,
    [property: JsonRequired] WantedCombatStats Stats)
{
    public void Validate()
    {
        if (!WantedCombatProfiles.ValidIdentifier(Id) || !Id.StartsWith("new-", StringComparison.Ordinal) ||
            Revision is < 1 or > 1_000_000 || !WantedCombatProfiles.ValidText(Provenance, 1024) ||
            !Provenance.StartsWith("NEW ", StringComparison.Ordinal) || Stats is null)
            throw new InvalidDataException("wanted_combat_profile_schema");
        Stats.Validate();
    }
}

/// <summary>
/// NEW policy, not original GS target admission. MagicType 10 means ordinary nonproxy magic,
/// not skill ID 10. Fixed fields are rejection gates, not feature switches for legacy branches.
/// </summary>
public sealed record WantedCombatPolicy(
    [property: JsonRequired] string Contract,
    [property: JsonRequired] string TargetPermission,
    [property: JsonRequired] bool RequireSameAuthoritativeMap,
    [property: JsonRequired] string CoordinateSpace,
    [property: JsonRequired] double AttackRadiusRawCoordinates,
    [property: JsonRequired] int PlayerCooldownMilliseconds,
    [property: JsonRequired] int NpcCadenceMilliseconds,
    [property: JsonRequired] int MagicType,
    [property: JsonRequired] bool OrdinaryNonProxy,
    [property: JsonRequired] string SpecialStates,
    [property: JsonRequired] string KillAttribution,
    [property: JsonRequired] string DeathReceipt,
    [property: JsonRequired] string LifecycleOwner,
    [property: JsonRequired] bool LegacyBranchesEnabled)
{
    public const string ContractV1 = "new-wanted-ordinary-v1";
    public const string OwnerOnly = "current-owned-quest-actor-only";

    public void Validate()
    {
        if (Contract != ContractV1 || TargetPermission != OwnerOnly || !RequireSameAuthoritativeMap ||
            CoordinateSpace != "source-raw-world-coordinates" ||
            !double.IsFinite(AttackRadiusRawCoordinates) || AttackRadiusRawCoordinates is <= 0 or > 4096 ||
            PlayerCooldownMilliseconds is < 100 or > 60_000 || NpcCadenceMilliseconds is < 100 or > 60_000 ||
            MagicType != 10 || !OrdinaryNonProxy || SpecialStates != "none" ||
            KillAttribution != OwnerOnly || DeathReceipt != "persistent-once-per-actor" ||
            LifecycleOwner != "server-host" || LegacyBranchesEnabled)
            throw new InvalidDataException("wanted_combat_policy_unsupported");
    }

    /// <summary>
    /// Host-owned raw positions only. NEW Euclidean radius, inclusive at the boundary. This
    /// helper proves neither terrain/passability nor ownership, actor liveness or coordinate mapping.
    /// The host must independently require its current owned quest actor and a live imported player.
    /// </summary>
    public bool IsWithinAttackRadius(int attackerMap, double attackerRawX, double attackerRawY,
        int targetMap, double targetRawX, double targetRawY)
    {
        Validate();
        if (attackerMap <= 0 || attackerMap != targetMap ||
            !double.IsFinite(attackerRawX) || !double.IsFinite(attackerRawY) ||
            !double.IsFinite(targetRawX) || !double.IsFinite(targetRawY)) return false;
        double dx = Math.Abs(attackerRawX - targetRawX), dy = Math.Abs(attackerRawY - targetRawY);
        // Reject nonfinite differences before division. Normalize before squaring so very small
        // but finite configured radii cannot underflow both distance squared and radius squared.
        if (!double.IsFinite(dx) || !double.IsFinite(dy) ||
            dx > AttackRadiusRawCoordinates || dy > AttackRadiusRawCoordinates) return false;
        double nx = dx / AttackRadiusRawCoordinates, ny = dy / AttackRadiusRawCoordinates;
        return nx * nx + ny * ny <= 1;
    }
}

/// <summary>
/// Strict, bounded, immutable NEW configuration. The source catalog supplies template identity;
/// this separate opt-in supplies provisional design values, never recovered original attributes.
/// Store ProfileSetId/Revision/Sha256 with a spawned actor and reject mismatched configuration on
/// resume. Changes require a fresh actor or a separately explicit migration, never silent hot reload.
/// </summary>
public sealed class WantedCombatProfiles
{
    public const int SchemaVersion = 1;
    public const int MaximumBytes = 64 * 1024;
    public const string NewDesignProvenance = "NEW-user-approved-provisional-design";
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 12
    };

    public string ProfileSetId { get; }
    public int Revision { get; }
    public string Sha256 { get; }
    public string Provenance { get; }
    public WantedCombatPolicy Policy { get; }
    public IReadOnlyDictionary<int, WantedCombatProfile> Monsters { get; }
    public IReadOnlyDictionary<int, WantedCombatProfile> Companions { get; }
    // Deliberately named fixture, never a fallback for an unobserved player combat profile.
    public WantedCombatProfile TestPlayerProfile { get; }

    private WantedCombatProfiles(Configuration document, string sha256)
    {
        ProfileSetId = document.ProfileSetId;
        Revision = document.Revision;
        Sha256 = sha256;
        Provenance = document.Provenance;
        Policy = document.Policy;
        TestPlayerProfile = document.TestPlayerProfile;
        Monsters = new ReadOnlyDictionary<int, WantedCombatProfile>(
            document.Monsters.ToDictionary(entry => entry.TemplateId, entry => entry.Profile));
        Companions = new ReadOnlyDictionary<int, WantedCombatProfile>(
            document.Companions.ToDictionary(entry => entry.TemplateId, entry => entry.Profile));
    }

    public WantedCombatProfile RequireMonster(int templateId)
        => Monsters.TryGetValue(templateId, out var profile) ? profile :
            throw new InvalidDataException("wanted_combat_template_not_supported");

    public WantedCombatProfile RequireCompanion(int templateId)
        => Companions.TryGetValue(templateId, out var profile) ? profile :
            throw new InvalidDataException("wanted_combat_companion_template_not_supported");

    public void RequireBinding(string profileSetId, int revision, string sha256)
    {
        if (profileSetId != ProfileSetId || revision != Revision || sha256 != Sha256)
            throw new InvalidDataException("wanted_combat_configuration_binding_mismatch");
    }

    public static WantedCombatProfiles Load(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var bytes = new byte[MaximumBytes + 1];
        int length = stream.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false);
        if (length > MaximumBytes) throw new InvalidDataException("wanted_combat_configuration_budget");
        return ParseBytes(bytes.AsSpan(0, length));
    }

    public static WantedCombatProfiles Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > MaximumBytes) throw new InvalidDataException("wanted_combat_configuration_budget");
        try
        {
            if (StrictUtf8.GetByteCount(json) > MaximumBytes)
                throw new InvalidDataException("wanted_combat_configuration_budget");
            return ParseBytes(StrictUtf8.GetBytes(json));
        }
        catch (EncoderFallbackException exception)
        {
            throw new InvalidDataException("wanted_combat_configuration_encoding", exception);
        }
    }

    private static WantedCombatProfiles ParseBytes(ReadOnlySpan<byte> bytes)
    {
        try
        {
            // Reject malformed UTF-8 rather than accepting replacement characters in provenance.
            _ = StrictUtf8.GetCharCount(bytes);
            using var tree = JsonDocument.Parse(bytes.ToArray(), new JsonDocumentOptions { MaxDepth = 12 });
            RejectDuplicateProperties(tree.RootElement);
            var document = JsonSerializer.Deserialize<Configuration>(bytes, Json)
                ?? throw new InvalidDataException("wanted_combat_configuration_schema");
            Validate(document);
            string sha256 = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            return new(document, sha256);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("wanted_combat_configuration_json", exception);
        }
        catch (DecoderFallbackException exception)
        {
            throw new InvalidDataException("wanted_combat_configuration_encoding", exception);
        }
    }

    private static void Validate(Configuration document)
    {
        if (document.SchemaVersion != SchemaVersion || !ValidIdentifier(document.ProfileSetId) ||
            !document.ProfileSetId.StartsWith("new-", StringComparison.Ordinal) ||
            document.Revision is < 1 or > 1_000_000 || document.ProvenanceKind != NewDesignProvenance ||
            !ValidText(document.Provenance, 2048) || !document.Provenance.StartsWith("NEW ", StringComparison.Ordinal) ||
            document.Policy is null || document.TestPlayerProfile is null || document.Monsters is null ||
            document.Monsters.Length != 4 || document.Companions is null || document.Companions.Length != 1)
            throw new InvalidDataException("wanted_combat_configuration_schema");
        document.Policy.Validate();
        document.TestPlayerProfile.Validate();
        if (!document.TestPlayerProfile.Id.StartsWith("new-test-player-", StringComparison.Ordinal))
            throw new InvalidDataException("wanted_combat_test_player_fixture_identity");
        var templateIds = new HashSet<int>();
        var profileIds = new HashSet<string>(StringComparer.Ordinal) { document.TestPlayerProfile.Id };
        foreach (var entry in document.Monsters)
        {
            if (entry is null || entry.TemplateId is < 1036 or > 1039 ||
                entry.SourceTemplateName != "杀手" + (entry.TemplateId - 966).ToString(System.Globalization.CultureInfo.InvariantCulture) ||
                !templateIds.Add(entry.TemplateId) || entry.Profile is null)
                throw new InvalidDataException("wanted_combat_monster_source_identity");
            entry.Profile.Validate();
            if (!entry.Profile.Id.StartsWith("new-wanted-monster-", StringComparison.Ordinal) ||
                !profileIds.Add(entry.Profile.Id)) throw new InvalidDataException("wanted_combat_duplicate_profile_identity");
        }
        // Source getKillerParLevelArg joins the PRIMARY TABLE'S Level column, not effective actor
        // level or a name suffix. The four admitted primary rows have bucket70 -> companion1006.
        var companion = document.Companions[0];
        if (companion is null || companion.TemplateId != 1006 || companion.SourceTemplateName != "杀手同伴70" ||
            companion.Profile is null)
            throw new InvalidDataException("wanted_combat_companion_source_identity");
        companion.Profile.Validate();
        if (!companion.Profile.Id.StartsWith("new-wanted-companion-", StringComparison.Ordinal) ||
            !profileIds.Add(companion.Profile.Id))
            throw new InvalidDataException("wanted_combat_companion_profile_identity");
    }

    internal static bool ValidIdentifier(string? value)
        => value is { Length: > 0 and <= 96 } &&
            value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
    internal static bool ValidText(string? value, int maximum)
        => value is { Length: > 0 } && value.Length <= maximum && !value.Any(char.IsControl);

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException("wanted_combat_duplicate_json_property");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var child in element.EnumerateArray()) RejectDuplicateProperties(child);
    }

    private sealed record MonsterEntry(
        [property: JsonRequired] int TemplateId,
        [property: JsonRequired] string SourceTemplateName,
        [property: JsonRequired] WantedCombatProfile Profile);
    private sealed record Configuration(
        [property: JsonRequired] int SchemaVersion,
        [property: JsonRequired] string ProfileSetId,
        [property: JsonRequired] int Revision,
        [property: JsonRequired] string ProvenanceKind,
        [property: JsonRequired] string Provenance,
        [property: JsonRequired] WantedCombatPolicy Policy,
        [property: JsonRequired] MonsterEntry[] Monsters,
        [property: JsonRequired] MonsterEntry[] Companions,
        [property: JsonRequired] WantedCombatProfile TestPlayerProfile);
}
