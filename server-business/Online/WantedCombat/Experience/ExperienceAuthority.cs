using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.WantedCombat.Experience;

// Evidence is explicitly supplied, immutable after construction, and never inferred
// from HP, a missing JSON member, the actor's level, or a prior host default.
public sealed record KnownExperiencePolicy
{
    [JsonRequired] public required int Version { get; init; }
    [JsonRequired] public required string ProvenanceKind { get; init; }
    [JsonRequired] public required string Observation { get; init; }
    [JsonRequired] public required int ConfiguredGlobalCap { get; init; }
    [JsonRequired] public required string CatalogSha256 { get; init; }

    public void Validate(OrdinaryExperienceCatalog? catalog = null)
    {
        if (Version != 1 || !ExperienceAuthority.Provenance(ProvenanceKind) || !ExperienceAuthority.Observation(Observation) ||
            CatalogSha256 != ExperienceAuthority.PinnedCatalogSha256)
            throw new InvalidDataException("wanted_experience_policy_schema");
        if (catalog is not null && catalog.Sha256 != CatalogSha256)
            throw new InvalidDataException("wanted_experience_catalog_binding");
    }
}

public sealed record KnownExperienceFacts
{
    [JsonRequired] public required int Selector { get; init; }
    [JsonRequired] public required bool Predicate5 { get; init; }
    [JsonRequired] public required bool Predicate6 { get; init; }
    [JsonRequired] public required string Observation { get; init; }
    [JsonRequired] public required string ProvenanceKind { get; init; }

    public void Validate()
    {
        if (Selector != 0 || !ExperienceAuthority.Provenance(ProvenanceKind) || !ExperienceAuthority.Observation(Observation))
            throw new InvalidDataException("wanted_experience_facts_schema");
    }
}

public sealed record TrustedWantedExperienceImport
{
    [JsonRequired] public int Version { get; init; }
    [JsonRequired] public KnownExperiencePolicy Policy { get; init; } = null!;
    [JsonRequired] public List<ImportedWantedExperiencePlayer> Players { get; init; } = [];
}

public sealed record ImportedWantedExperiencePlayer
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int CharacterGeneration { get; init; }
    [JsonRequired] public long ExpectedCombatRevision { get; init; }
    [JsonRequired] public KnownExperienceFacts Facts { get; init; } = null!;
}

public static class ExperienceAuthority
{
    public const string SourcePolicy = "source-ordinary-exp-v1";
    public const string PinnedCatalogSha256 = "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511";
    internal static bool Provenance(string? value) => value is "new-test-fixture" or "trusted-existing-state" or "new-host-policy";
    internal static bool Observation(string? value) => value is { Length: > 0 and <= 512 } &&
        !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);

    // Only BusinessStore calls this with a private whole-state clone while holding
    // its exclusive stopped-store lease. No request handler imports these facts.
    internal static IReadOnlyList<uint> Import(OnlineState proposal, TrustedWantedExperienceImport input, OrdinaryExperienceCatalog catalog)
    {
        if (input is null || input.Version != 1 || input.Policy is null || input.Players is not { Count: >= 1 and <= 100 })
            throw new InvalidDataException("wanted_experience_import_schema");
        ArgumentNullException.ThrowIfNull(catalog);
        input.Policy.Validate(catalog);
        var world = proposal.WantedCombat ?? throw new InvalidDataException("wanted_experience_combat_unknown");
        if (world.ExperiencePolicy is { } established)
        {
            established.Validate(catalog);
            if (established != input.Policy) throw new InvalidDataException("wanted_experience_policy_already_established");
        }

        // Validate the entire batch first. A bad later row cannot even modify the
        // proposal's earlier row, policy, threshold or revision.
        HashSet<uint> ids = [];
        foreach (var entry in input.Players)
        {
            if (entry is null || !ids.Add(entry.CharacterId)) throw new InvalidDataException("wanted_experience_import_duplicate_or_null");
            if (entry.Facts is null) throw new InvalidDataException("wanted_experience_facts_unknown");
            entry.Facts.Validate();
            if (!proposal.Characters.TryGetValue(entry.CharacterId, out var owned) || owned.Id != entry.CharacterId ||
                !proposal.Accounts.ContainsKey(owned.Account) ||
                !proposal.Gameplay.Actors.TryGetValue(entry.CharacterId, out var actor) || actor.Id != entry.CharacterId ||
                !world.Players.TryGetValue(entry.CharacterId, out var player) || player.CharacterId != entry.CharacterId ||
                entry.CharacterGeneration != actor.Generation || player.CharacterGeneration != actor.Generation ||
                entry.ExpectedCombatRevision < 1 || entry.ExpectedCombatRevision != player.Revision || player.Revision == long.MaxValue)
                throw new InvalidDataException("wanted_experience_import_actor_or_revision");
            if (player.ExperienceFacts is not null) throw new InvalidDataException("wanted_experience_facts_already_established");
            if (actor.Level is < 1 or > 99 || player.ObservedLevel != actor.Level || player.Experience < 0 || player.Experience > catalog.StorageCap)
                throw new InvalidDataException("wanted_experience_import_actor_domain");
            RequireNoInterruptedSource(proposal, entry.CharacterId);
        }

        world.ExperiencePolicy ??= input.Policy;
        foreach (var entry in input.Players)
        {
            var player = world.Players[entry.CharacterId];
            player.ExperienceFacts = entry.Facts;
            player.NextLevelExperience = catalog.Threshold(proposal.Gameplay.Actors[entry.CharacterId].Level + 1);
            player.Revision = checked(player.Revision + 1);
        }
        WantedWorldService.Validate(world, proposal, profiles: null, experienceCatalog: catalog);
        OnlineSnapshotCapacity.RequireImportRoom(proposal);
        if (JsonSerializer.SerializeToUtf8Bytes(world, BusinessStore.Json).LongLength + WantedWorldService.SnapshotReserveBytes(proposal) > WantedWorldService.MaximumBytes)
            throw new InvalidDataException("wanted_combat_reserved_store_budget");
        return input.Players.Select(player => player.CharacterId).ToArray();
    }

    private static void RequireNoInterruptedSource(OnlineState state, uint id)
    {
        if ((state.WantedLifecycles.TryGetValue(id, out var lifecycle) &&
             (lifecycle.RecoveryRequired || lifecycle.RecoveryBlocked || lifecycle.PendingEntry != "" || lifecycle.PendingEffect != "" ||
              lifecycle.PreActiveFailure is not null || lifecycle.Stage is "interrupted" or "accepting")) ||
            (state.Wanted.TryGetValue(id, out var assignment) && assignment.PendingEntry != "") ||
            (state.WantedTurnIns.TryGetValue(id, out var turnIn) && (turnIn.PendingEntry != "" || turnIn.PendingEffect != "")) ||
            state.WantedCombat!.Entities.Values.Any(entity => entity.OwnerCharacterId == id && entity.Death is { State: not "completed" }))
            throw new InvalidDataException("wanted_experience_import_source_pending");
    }
}
