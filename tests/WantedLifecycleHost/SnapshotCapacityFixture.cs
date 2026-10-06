using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

// NEW explicitly synthetic capacity data using only existing, validated fields.
// The wide recipes, metadata and retained messages are not claimed to be an
// authentic old-server history. Actors 1/2 and their actual accepted quests are
// preserved; all filler belongs to additional owned fixture actors.
internal static class SnapshotCapacityFixture
{
    private const uint FirstFiller = 3, LastFiller = 1000;
    private const uint MessageOwner = LastFiller;
    private const string Provenance = "NEW explicit whole-snapshot capacity fixture; no historical gameplay claim";
    private const int ActorMargin = 16 * 1024, LifecycleMargin = 64 * 1024, MetadataMargin = 4096;
    private static readonly string WideObservation = new('中', 512);

    internal sealed record Sizes(int SnapshotBytes, int MetadataBytes, int ActorBytes,
        int TrainingBytes, int LifecycleBytes, int EventCount, int FillerEventCount,
        int LargestEventBytes, int CharacterCount, int LifecycleCount);

    // Call only during trusted fixture setup, with no concurrently running server.
    // lifecycleDataRoot is checked so this fixture never substitutes unknown item
    // or task definitions. No Lua invocation or native/GS execution occurs here.
    internal static Sizes Populate(OnlineState state, string lifecycleDataRoot, int targetBytes)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Characters.Count != 2 || !state.Characters.ContainsKey(1) || !state.Characters.ContainsKey(2) ||
            state.WantedLifecycles.Count != 2 || state.Wanted.Count != 0 || state.WantedTurnIns.Count != 0 ||
            state.Training.Count != 0 || state.WantedMapEntries.Count != 0 ||
            state.Gameplay.Events.Count > 8 ||
            new uint[] { 1, 2 }.Any(id => !state.WantedLifecycles.TryGetValue(id, out var p) ||
                p.Tasks[1100] != 1 || p.Timer500 is not { State: "running" }))
            throw new InvalidOperationException("capacity_fixture_requires_two_actual_live_quests");

        _ = WantedTaskAccess.LoadLifecycleVerified(Path.Combine(lifecycleDataRoot, "TaskSources"));
        var catalog = TurnInItemCatalog.LoadVerified(Path.Combine(lifecycleDataRoot, "ItemSources"));
        string actor1 = JsonSerializer.Serialize(state.Gameplay.Actors[1], BusinessStore.Json);
        string actor2 = JsonSerializer.Serialize(state.Gameplay.Actors[2], BusinessStore.Json);
        string profile1 = JsonSerializer.Serialize(state.WantedLifecycles[1], BusinessStore.Json);
        string profile2 = JsonSerializer.Serialize(state.WantedLifecycles[2], BusinessStore.Json);
        var credentials = state.Accounts[state.Characters[1].Account];

        for (uint id = FirstFiller; id <= LastFiller; id++)
        {
            string account = "capacity_" + ((id - FirstFiller) / 4).ToString("D3");
            state.Accounts.TryAdd(account, new()
            {
                Username = account, Salt = credentials.Salt,
                PasswordHash = credentials.PasswordHash, Iterations = credentials.Iterations
            });
            state.Characters.Add(id, new(id, account, "Capacity " + id,
                "new-test-fixture", Provenance, []));
            state.Gameplay.Actors.Add(id, new()
            {
                Id = id, Generation = 1, Level = 70, Map = 100, X = 1, Y = 1,
                Skills = new() { [3] = new(3, 1, 99, 0) },
                Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] }
            });
            // Same legal maximal-width two-exchange shape already exercised by
            // TrainingLifecycleChecks; arithmetic is independently validated.
            state.Training.Add(id, new(TrainingService.ProfileId, 1, id.ToString("x32"),
                long.MaxValue - 1, 63, "active", 123, 113, uint.MaxValue, uint.MaxValue,
                [new(1, 100, 70, 69, true, 99, false, 67, 67, 180, 113),
                 new(2, 90, 60, 59, true, 99, false, 57, 57, 180, 123)]));
        }
        state.NextCharacterId = LastFiller + 1;

        int fillerCount = checked((int)(LastFiller - FirstFiller + 1));
        Maximize(fillerCount * 256, count => SetRecipes(state, count),
            () => NpcLearningService.ActorDataBytes(state.Gameplay),
            NpcLearningService.MaximumActorDataBytes - ActorMargin);
        int metadataSlots = checked((int)(LastFiller - FirstFiller)) * (512 - Provenance.Length);
        Maximize(metadataSlots, count => SetMetadata(state, count),
            () => BusinessStore.MetadataBytes(state), BusinessStore.MetadataLimit - MetadataMargin);

        var originals = state.WantedLifecycles.ToDictionary(x => x.Key, x => x.Value);
        var idleProfiles = Enumerable.Range((int)FirstFiller, fillerCount)
            .Select(id => IdleProfile(checked((uint)id))).ToArray();
        Maximize(fillerCount, count =>
        {
            state.WantedLifecycles = originals.ToDictionary(x => x.Key, x => x.Value);
            foreach (var profile in idleProfiles.Take(count)) state.WantedLifecycles.Add(profile.CharacterId, profile);
        }, () => JsonSerializer.SerializeToUtf8Bytes(state.WantedLifecycles, BusinessStore.Json).Length,
            WantedLifecycleService.MaximumBytes - LifecycleMargin);

        foreach (var profile in state.WantedLifecycles.Values)
            new TurnInInventory(profile.Inventory, catalog).Validate();

        // Exactly 120 events leave one real NPC Open below the archive trigger:
        // PrepareEventRoom archives only when the count is already greater120.
        while (state.Gameplay.Events.Count < NpcLearningService.EventWindow - NpcLearningService.ReservedEventsPerEntry)
        {
            state.Gameplay.Events.Add(Message(state.Gameplay.NextSequence++, 0));
        }
        var result = Retune(state, targetBytes);
        if (actor1 != JsonSerializer.Serialize(state.Gameplay.Actors[1], BusinessStore.Json) ||
            actor2 != JsonSerializer.Serialize(state.Gameplay.Actors[2], BusinessStore.Json) ||
            profile1 != JsonSerializer.Serialize(state.WantedLifecycles[1], BusinessStore.Json) ||
            profile2 != JsonSerializer.Serialize(state.WantedLifecycles[2], BusinessStore.Json))
            throw new InvalidOperationException("capacity_fixture_changed_seed_authority");
        return result;
    }

    // Changes only this fixture's retained message payloads and at most three
    // ASCII characters in its own provenance. Existing event identities/order,
    // seed actors, task values, inventories, timers and registrations stay intact.
    internal static Sizes Retune(OnlineState state, int targetBytes)
    {
        if (targetBytes < 1 || targetBytes >= WantedLifecycleService.MaximumSnapshotBytes ||
            !state.Characters.TryGetValue(MessageOwner, out var owner) || owner.ProvenanceKind != "new-test-fixture" ||
            !owner.ProvenanceDescription.StartsWith(Provenance, StringComparison.Ordinal))
            throw new InvalidOperationException("capacity_fixture_retune_context");
        var indexes = state.Gameplay.Events.Select((entry, index) => (entry, index))
            .Where(x => x.entry.Player == MessageOwner && x.entry.Kind == "Say").Select(x => x.index).ToArray();
        if (indexes.Length == 0) throw new InvalidOperationException("capacity_fixture_messages_missing");
        state.Characters[MessageOwner] = owner with { ProvenanceDescription = Provenance };
        foreach (int index in indexes)
            state.Gameplay.Events[index] = Message(state.Gameplay.Events[index].Sequence, 0);
        int currentBytes = SnapshotBytes(state);
        if (currentBytes > targetBytes) throw new InvalidOperationException("capacity_fixture_target_below_base");

        foreach (int index in indexes)
        {
            long sequence = state.Gameplay.Events[index].Sequence;
            int maximum = LargestPayload(sequence);
            int oldBytes = EmbeddedEventBytes(state.Gameplay.Events[index]);
            Maximize(maximum, count => state.Gameplay.Events[index] = Message(sequence, count),
                () => EmbeddedEventBytes(state.Gameplay.Events[index]), oldBytes + targetBytes - currentBytes);
            currentBytes += EmbeddedEventBytes(state.Gameplay.Events[index]) - oldBytes;
            if (targetBytes - currentBytes < 4) break;
        }
        int remaining = targetBytes - currentBytes;
        if (remaining is < 0 or > 3) throw new InvalidOperationException("capacity_fixture_target_above_message_capacity");
        state.Characters[MessageOwner] = owner with { ProvenanceDescription = Provenance + new string('x', remaining) };
        BusinessStore.Validate(state);
        var result = Measure(state);
        if (result.SnapshotBytes != targetBytes) throw new InvalidOperationException("capacity_fixture_exact_size_mismatch");
        return result;
    }

    internal static Sizes Measure(OnlineState state) => new(SnapshotBytes(state), BusinessStore.MetadataBytes(state),
        NpcLearningService.ActorDataBytes(state.Gameplay), JsonSerializer.SerializeToUtf8Bytes(state.Training, BusinessStore.Json).Length,
        JsonSerializer.SerializeToUtf8Bytes(state.WantedLifecycles, BusinessStore.Json).Length,
        state.Gameplay.Events.Count, state.Gameplay.Events.Count(e => e.Player == MessageOwner && e.Kind == "Say"),
        state.Gameplay.Events.Count == 0 ? 0 : state.Gameplay.Events.Max(EventBytes), state.Characters.Count, state.WantedLifecycles.Count);

    private static StoredWantedLifecycle IdleProfile(uint id)
    {
        var input = FixtureData.Profile(id);
        return new()
        {
            CharacterId = id, CharacterGeneration = 1, ProfileGeneration = id, Revision = 1,
            ProvenanceKind = "new-test-fixture", ProvenanceDescription = WideObservation,
            OfficerAuthorized = false, Reputation = input.Reputation, PlayerSex = input.PlayerSex,
            Tasks = input.Tasks, VerificationBinding = new() { Kind = "known-nil", Observation = WideObservation },
            Calendar = new() { OffsetMinutes = 0, TimeZoneObservation = WideObservation },
            MissionSlots = input.MissionSlots, TaskAccessCodes = input.TaskAccessCodes,
            TaskObserverMode = input.TaskObserverMode, Inventory = input.Inventory, Stage = "idle"
        };
    }

    private static void SetRecipes(OnlineState state, int count)
    {
        for (uint id = FirstFiller; id <= LastFiller; id++)
        {
            int take = Math.Min(count, 256); count -= take;
            state.Gameplay.Actors[id].Economy!.Skill3Recipes = Enumerable.Range(0, take).Select(n => long.MaxValue - n).ToList();
        }
    }
    private static void SetMetadata(OnlineState state, int count)
    {
        // The final filler actor is reserved for exact byte tuning.
        for (uint id = FirstFiller; id < LastFiller; id++)
        {
            int take = Math.Min(count, 512 - Provenance.Length); count -= take;
            state.Characters[id] = state.Characters[id] with { ProvenanceDescription = Provenance + new string('中', take) };
        }
    }
    private static LearningEvent Message(long sequence, int payloadBytes)
    {
        var chunks = new List<string>();
        while (payloadBytes > 0)
        {
            int count = Math.Min(4096, payloadBytes); payloadBytes -= count;
            chunks.Add(Convert.ToBase64String(Encoding.ASCII.GetBytes(new string('A', count))));
        }
        string title = chunks.Count == 0 ? "" : chunks[0];
        return new(sequence, MessageOwner, "Say", title, chunks.Skip(1).ToList());
    }
    private static int LargestPayload(long sequence)
    {
        int low = 0, high = 5 * 4096;
        while (low < high)
        {
            int middle = low + (high - low + 1) / 2;
            if (EventBytes(Message(sequence, middle)) <= NpcLearningService.MaximumEventBytes) low = middle;
            else high = middle - 1;
        }
        return low;
    }
    private static void Maximize(int maximum, Action<int> apply, Func<int> size, int limit)
    {
        int low = 0, high = maximum;
        apply(0);
        if (size() > limit) throw new InvalidOperationException("capacity_fixture_base_over_section_limit");
        while (low < high)
        {
            int middle = low + (high - low + 1) / 2;
            apply(middle);
            if (size() <= limit) low = middle; else high = middle - 1;
        }
        apply(low);
    }
    private static int SnapshotBytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json).Length;
    private static int EventBytes(LearningEvent entry) => JsonSerializer.SerializeToUtf8Bytes(new { Events = new[] { entry } }, BusinessStore.Json).Length;
    // Match OnlineState.Gameplay.Events indentation exactly. Replacement deltas
    // then avoid repeatedly serializing the entire multi-megabyte fixture.
    private static int EmbeddedEventBytes(LearningEvent entry) =>
        JsonSerializer.SerializeToUtf8Bytes(new { Gameplay = new { Events = new[] { entry } } }, BusinessStore.Json).Length;
}
