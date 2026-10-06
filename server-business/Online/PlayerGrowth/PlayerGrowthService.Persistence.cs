using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.WantedRecovery;
namespace Jianxia2.BusinessHost.PlayerGrowth;

internal sealed partial class PlayerGrowthService
{
    internal const int MaximumProfiles = 1000, MaximumBytes = 1024 * 1024, SnapshotGrowthReserveBytes = 16 * 1024;
    internal static bool Pending(StoredPlayerGrowth p) => p.Receipt is { Phase: "Reserved" or "ArithmeticApplied" or "CallbackDispatching" } ||
        p.Receipt is { Phase: "Completed" } && p.Timer is { Phase: "Waiting" or "Dispatching" };
    internal static bool IsIsolated(OnlineState state, uint id) => state.PlayerGrowth.TryGetValue(id, out var p) &&
        (p.Receipt is { Phase: not "Completed" } || p.Timer is { Phase: "Dispatching" or "Blocked" });
    internal static long ProtectedSectionBytes(OnlineState state) =>
        JsonSerializer.SerializeToUtf8Bytes(state.PlayerGrowth, BusinessStore.Json).LongLength +
        (long)state.PlayerGrowth.Values.Count(Pending) * SnapshotGrowthReserveBytes;
    internal static IReadOnlyList<uint> Import(OnlineState proposal, TrustedPlayerGrowthImport input, OrdinaryExperienceCatalog catalog)
    {
        if (input is null || input.Version != 1 || input.Players is not { Count: >= 1 and <= 100 }) throw new InvalidDataException("player_growth_import_schema");
        HashSet<uint> ids = [];
        foreach (var entry in input.Players)
        {
            if (entry is null || !ids.Add(entry.CharacterId) || entry.Context is null || entry.Policy is null) throw new InvalidDataException("player_growth_import_duplicate_or_unknown");
            entry.Context.Validate(); entry.Policy.Validate();
            if (!proposal.Characters.ContainsKey(entry.CharacterId) || !proposal.Gameplay.Actors.TryGetValue(entry.CharacterId, out var actor) ||
                !proposal.WantedLifecycles.TryGetValue(entry.CharacterId, out var life) ||
                proposal.WantedCombat?.Players.TryGetValue(entry.CharacterId, out var combat) != true || combat is null ||
                entry.CharacterGeneration != actor.Generation || entry.ProfileGeneration != life.ProfileGeneration || entry.ExpectedActorRevision != actor.Revision ||
                entry.ExpectedLifecycleRevision != life.Revision || entry.ExpectedCombatRevision != combat.Revision || actor.Revision > long.MaxValue - 32 || combat.Revision > long.MaxValue - 32)
                throw new InvalidDataException("player_growth_import_actor_or_revision");
            if (proposal.PlayerGrowth.ContainsKey(entry.CharacterId) || actor.Potential is not null) throw new InvalidDataException("player_growth_already_known");
            if (actor.Level != 86 || combat.ObservedLevel != 86 || combat.ExperienceFacts?.Selector != 0 || proposal.WantedCombat.ExperiencePolicy is null ||
                combat.NextLevelExperience != catalog.Threshold(87) || combat.Experience is < 0 or > 2000000000 || entry.Potential is < 0 or > int.MaxValue ||
                combat.Profile != entry.Policy.BaseProfile || entry.Context.NextTriggerHandle == int.MaxValue)
                throw new InvalidDataException("player_growth_import_domain");
            entry.Policy.Derive(entry.Context.Tasks[3510] + 74, 2).Validate();
            if (PendingWork(proposal, entry.CharacterId) || WantedRecoveryService.IsIsolated(proposal, entry.CharacterId)) throw new InvalidDataException("player_growth_source_pending");
            ValidateBook(entry.Context, entry.CharacterId, actor.Generation);
        }
        foreach (var entry in input.Players)
        {
            var actor = proposal.Gameplay.Actors[entry.CharacterId]; actor.Potential = entry.Potential; actor.Revision++;
            proposal.WantedCombat!.Players[entry.CharacterId].Revision++;
            proposal.PlayerGrowth.Add(entry.CharacterId, new() { CharacterId = entry.CharacterId, CharacterGeneration = entry.CharacterGeneration,
                ProfileGeneration = entry.ProfileGeneration, Policy = entry.Policy,
                Context = JsonSerializer.Deserialize<PlayerGrowthContext>(JsonSerializer.SerializeToUtf8Bytes(entry.Context, BusinessStore.Json), BusinessStore.Json)! });
        }
        Validate(proposal);
        if (ProtectedSectionBytes(proposal) > MaximumBytes) throw new InvalidDataException("player_growth_reserved_store_budget");
        OnlineSnapshotCapacity.RequireImportRoom(proposal); return ids.ToArray();
    }
    internal static bool PendingWork(OnlineState state, uint id) =>
        state.WantedMapEntries.ContainsKey(id) ||
        state.WantedLifecycles.TryGetValue(id, out var life) && (life.RecoveryRequired || life.RecoveryBlocked || life.PendingEntry.Length != 0 || life.PendingEffect.Length != 0 || life.PreActiveFailure is not null || life.Tasks[1100] == 2) ||
        state.WantedCombat?.Entities.Values.Any(e => e.OwnerCharacterId == id && (e.Status == "fighting" || e.Death is { State: not "completed" })) == true ||
        state.WantedWarrants.TryGetValue(id, out var warrant) && (WantedWarrantService.Pending(warrant.Receipt) || warrant.Receipt is { Phase: "Interrupted" });

    internal static void Validate(OnlineState state)
    {
        if (state.PlayerGrowth is null || state.PlayerGrowth.Count > MaximumProfiles) throw new InvalidDataException("player_growth_store_schema");
        HashSet<string> bookIds = []; HashSet<int> bookIndexes = [];
        foreach (var (id, p) in state.PlayerGrowth)
        {
            if (p is null || p.CharacterId != id || !state.Characters.ContainsKey(id) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                p.CharacterGeneration != actor.Generation || !state.WantedLifecycles.TryGetValue(id, out var life) || p.ProfileGeneration != life.ProfileGeneration ||
                state.WantedCombat?.Players.TryGetValue(id, out var combat) != true || combat is null || actor.Potential is null ||
                p.Revision is < 1 or > WantedLifecycleService.MaximumRevision || p.Policy is null || p.Context is null || p.Effects is null || p.Effects.Count > 2 ||
                combat.ExperienceFacts?.Selector != 0 || state.WantedCombat.ExperiencePolicy is null)
                throw new InvalidDataException("player_growth_owner_schema");
            p.Policy.Validate(); p.Context.Validate(); ValidateBook(p.Context, id, actor.Generation);
            if (p.Context.OwnedBook is { } book && (!bookIds.Add(book.ItemIdentity) || !bookIndexes.Add(book.ItemIndex))) throw new InvalidDataException("player_growth_book_duplicate_owner");
            for (int n = 0; n < p.Effects.Count; n++)
            {
                var e = p.Effects[n];
                if (e is null || (n == 0 ? e.Name != "state_destiny_attack_point_add" || e.Amount != p.Context.Tasks[3510] + 74 || e.SourceId != 122745 :
                    e.Name != "state_ignore_poison_damage" || e.Amount != 100 || e.SourceId != 222890)) throw new InvalidDataException("player_growth_effect_schema");
            }
            if (p.Receipt is not { } r)
            {
                if (actor.Level != 86 || p.Effects.Count != 0 || p.Timer is not null || combat.Profile != p.Policy.BaseProfile) throw new InvalidDataException("player_growth_unstarted_schema");
                continue;
            }
            if (r.OperationId is not { Length: 64 } || !r.OperationId.All(char.IsAsciiHexDigit) || r.AcceptedRevision < 1 || r.AcceptedRevision >= p.Revision ||
                r.ActorRevision < 1 || r.ActorRevision > actor.Revision || r.LifecycleRevision < 1 || r.LifecycleRevision > life.Revision ||
                r.CombatRevision < 1 || r.CombatRevision > combat.Revision || r.ExperienceBefore is < 477764379 or > 2000000000 || r.PotentialBefore is < 0 or > int.MaxValue - 11 ||
                r.AcceptedRevision > WantedLifecycleService.MaximumRevision - 32 || r.ActorRevision > WantedLifecycleService.MaximumRevision - 32 ||
                r.CombatRevision > WantedLifecycleService.MaximumRevision - 32 || r.HpBefore < 1 || r.HpBefore > p.Policy.BaseProfile.Stats.MaxHp ||
                r.Task3510Before != p.Context.Tasks[3510] || r.Task1538Before is < int.MinValue or > int.MaxValue || r.Task2499Before is < int.MinValue or > int.MaxValue ||
                r.ReadSpeedBefore is < 0 or > 9999999 || p.Context.UpgradeForbidden || p.Context.PkEnmity > 0 ||
                r.Phase is not ("Reserved" or "ArithmeticApplied" or "CallbackDispatching" or "Completed" or "Blocked") ||
                r.Code is null || r.Code.Length > 96 || r.Code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_') ||
                r.SourceReceipts is null || r.SourceReceipts.Count > 7 || r.SourceReceipts.Any(s => s is null) ||
                r.CallbackCompleted && !r.ArithmeticApplied || r.CallbackCompleted != (r.Phase == "Completed") ||
                r.Phase == "Reserved" && r.ArithmeticApplied || (r.Phase is "ArithmeticApplied" or "CallbackDispatching") && !r.ArithmeticApplied ||
                actor.Level != (r.ArithmeticApplied ? 87 : 86) || actor.Potential != r.PotentialBefore + (r.ArithmeticApplied ? 11 : 0) ||
                !r.ArithmeticApplied && (p.Effects.Count != 0 || p.Timer is not null || r.SourceReceipts.Count != 0))
                throw new InvalidDataException("player_growth_receipt_schema");
            string[] order = ["CreateTrigger2024", "ContinueTimer2024", "CastStateDestiny", "CastStatePoison", "SetTask1538", "SetReadSpeed", "SetTask2499"];
            if (!r.SourceReceipts.SequenceEqual(order.Take(r.SourceReceipts.Count)) || r.CallbackCompleted && r.SourceReceipts.Count < 5 ||
                p.Effects.Count != Math.Clamp(r.SourceReceipts.Count - 2, 0, 2) || (p.Timer is not null) != (r.SourceReceipts.Count >= 1) ||
                r.Phase == "ArithmeticApplied" && r.SourceReceipts.Count != 0 || !r.CallbackCompleted && r.SourceReceipts.Count > 5)
                throw new InvalidDataException("player_growth_source_prefix_schema");
            if (p.Context.Tasks[1538] != (r.SourceReceipts.Count < 5 ? r.Task1538Before : unchecked((int)(unchecked((uint)(int)r.Task1538Before) & 0xffffff00u))) ||
                p.Context.ReadSpeed != (r.SourceReceipts.Count < 6 ? r.ReadSpeedBefore : 9999999) ||
                p.Context.Tasks[2499] != (r.SourceReceipts.Count < 7 ? r.Task2499Before : p.Timer!.TaskValue) ||
                !r.CallbackCompleted && (combat.Hp != r.HpBefore || combat.Experience != r.ExperienceBefore - (r.ArithmeticApplied ? 477764379 : 0)))
                throw new InvalidDataException("player_growth_effect_prefix_binding");
            var expectedProfile = r.ArithmeticApplied ? p.Policy.Derive(p.Effects.FirstOrDefault()?.Amount ?? 0, p.Effects.Count) : p.Policy.BaseProfile;
            if (combat.Profile != expectedProfile || combat.NextLevelExperience != (r.ArithmeticApplied ? 554206680 : 477764379)) throw new InvalidDataException("player_growth_refresh_binding");
            if (p.Timer is { } timer && (timer.Handle < 1 || timer.Handle != (long)p.Context.NextTriggerHandle - 1 ||
                timer.Phase is not ("Created" or "Waiting" or "Dispatching" or "Completed" or "Blocked") ||
                (timer.DueUtc is not null) != (r.SourceReceipts.Count >= 2) || timer.DueUtc?.Offset is { } offset && offset != TimeSpan.Zero ||
                timer.Phase != "Created" && timer.DueUtc is null || timer.ReadSpeedApplied != (r.SourceReceipts.Count >= 6) || timer.TaskApplied != (r.SourceReceipts.Count >= 7) ||
                (timer.Phase == "Created") != (r.SourceReceipts.Count == 1) || timer.Phase == "Waiting" && r.SourceReceipts.Count > 5 ||
                timer.Phase == "Completed" && r.SourceReceipts.Count is not (5 or 7) ||
                timer.TaskApplied != (timer.TaskValue is not null) || timer.TaskValue is < 0 or > int.MaxValue ||
                timer.ReadSpeedApplied && p.Context.ReadSpeed != 9999999 || (timer.Phase is "Dispatching" or "Completed") && !r.CallbackCompleted))
                throw new InvalidDataException("player_growth_timer_schema");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(state.PlayerGrowth, BusinessStore.Json).Length > MaximumBytes) throw new InvalidDataException("player_growth_store_budget");
    }
    private static void ValidateBook(PlayerGrowthContext context, uint id, int generation)
    {
        if (context.OwnedBook is { } book && (book.CharacterId != id || book.CharacterGeneration != generation || book.ItemIndex != context.EquippedBookIndex ||
            book.EquipmentSlot != 11 || !ExperienceAuthority.Observation(book.Provenance) || !book.Provenance.StartsWith("NEW ", StringComparison.Ordinal) ||
            book.ItemIdentity is not { Length: >= 1 and <= 96 } || book.ItemIdentity.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_'))))
            throw new InvalidDataException("player_growth_book_ownership");
    }
}
