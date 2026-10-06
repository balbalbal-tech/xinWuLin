using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.WantedQuest;

// A receipt of a trusted movement that really changed maps, never a request to move.
// Its registration identity cannot be reused by a later wanted assignment.
internal sealed class StoredWantedMapEntry
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public long ProfileRevision { get; set; }
    [JsonRequired] public long RegionHandle { get; set; }
    [JsonRequired] public string RegionRegistrationId { get; set; } = "";
    [JsonRequired] public int PreviousMap { get; set; }
    [JsonRequired] public int EnteredMap { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
}

internal static class WantedMapEntryPersistence
{
    internal const int MaximumEntries = WantedLifecycleService.MaximumProfiles;
    internal const int MaximumBytes = 512 * 1024, ReceiptReserveBytes = 1024;
    // One position-updated event, the receipt and numeric actor-field growth fit
    // here. Event archival, when necessary, happens before movement is applied.
    internal const int MovementSnapshotReserveBytes = 4096;

    internal sealed class Movement(StoredWantedMapEntry receipt, int x, int y)
    {
        private bool _captured;
        internal void Capture(OnlineState state)
        {
            if (_captured) return;
            var actor = state.Gameplay.Actors[receipt.CharacterId];
            // The preparation save may run before MoveWorld. Only its exact
            // post-movement revision and destination are evidence of arrival.
            if (actor.Generation != receipt.CharacterGeneration || actor.Revision != receipt.ActorRevision ||
                actor.Map != receipt.EnteredMap || actor.X != x || actor.Y != y) return;
            state.WantedMapEntries.Add(receipt.CharacterId, receipt);
            _captured = true;
        }
    }

    internal static string Prepare(OnlineState state, uint actorId, int map, int x, int y, out Movement? movement)
    {
        movement = null;
        var actor = state.Gameplay.Actors[actorId];
        if (actor.Map == map || actor.Revision == long.MaxValue || !state.WantedLifecycles.TryGetValue(actorId, out var profile) ||
            profile.Region600 is not { State: "registered" } region || region.TargetMap != map) return "";
        // The first actual entry is enough. Departing or revisiting this same
        // registration neither replaces the evidence nor grows the queue.
        if (state.WantedMapEntries.ContainsKey(actorId)) return "";
        if (state.WantedMapEntries.Count >= MaximumEntries ||
            JsonSerializer.SerializeToUtf8Bytes(state.WantedMapEntries, BusinessStore.Json).Length > MaximumBytes - ReceiptReserveBytes)
            return "wanted_map_entry_budget";
        // The production NPC owner's shared admission runs after any safe history
        // rotation and before MoveWorld; its delta includes this pending receipt.
        movement = new(new()
        {
            CharacterId = actorId, CharacterGeneration = actor.Generation,
            ProfileGeneration = profile.ProfileGeneration, ProfileRevision = profile.Revision,
            RegionHandle = region.Handle, RegionRegistrationId = region.RegistrationId,
            PreviousMap = actor.Map, EnteredMap = map, ActorRevision = actor.Revision + 1
        }, x, y);
        return "";
    }

    internal static bool MatchesRegistration(StoredWantedMapEntry receipt, StoredWantedLifecycle profile) =>
        receipt.CharacterId == profile.CharacterId && receipt.CharacterGeneration == profile.CharacterGeneration &&
        receipt.ProfileGeneration == profile.ProfileGeneration && profile.Region600 is { } region &&
        receipt.RegionHandle == region.Handle && receipt.RegionRegistrationId == region.RegistrationId && receipt.EnteredMap == region.TargetMap;

    internal static void Validate(OnlineState state)
    {
        if (state.WantedMapEntries is null || state.WantedMapEntries.Count > MaximumEntries)
            throw new InvalidDataException("wanted_map_entry_store_schema");
        foreach (var (id, receipt) in state.WantedMapEntries)
        {
            if (receipt is null || id == 0 || receipt.CharacterId != id || !state.Characters.ContainsKey(id) ||
                !state.Gameplay.Actors.TryGetValue(id, out var actor) || actor.Generation != receipt.CharacterGeneration ||
                !state.WantedLifecycles.TryGetValue(id, out var profile) || !MatchesRegistration(receipt, profile) ||
                receipt.ProfileRevision < 2 || receipt.ProfileRevision > profile.Revision ||
                receipt.ActorRevision < 2 || receipt.ActorRevision > actor.Revision ||
                (receipt.ActorRevision == actor.Revision && actor.Map != receipt.EnteredMap) ||
                receipt.PreviousMap == receipt.EnteredMap || !WantedLifecycleWorlds.All.Contains(receipt.PreviousMap) ||
                !WantedLifecycleWorlds.Source.Contains(receipt.EnteredMap) ||
                receipt.RegionRegistrationId is not { Length: 64 } || !receipt.RegionRegistrationId.All(char.IsAsciiHexDigit))
                throw new InvalidDataException("wanted_map_entry_receipt_schema");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(state.WantedMapEntries, BusinessStore.Json).Length > MaximumBytes)
            throw new InvalidDataException("wanted_map_entry_store_budget");
    }

    // Called only inside a whole-snapshot commit. The caller restores these on
    // any write failure, so an uncommitted reservation never discards arrival.
    internal static bool HasResolved(OnlineState state) => state.WantedMapEntries.Values.Any(receipt => IsResolved(state, receipt));

    internal static StoredWantedMapEntry[] RemoveResolved(OnlineState state)
    {
        var resolved = state.WantedMapEntries.Values.Where(receipt => IsResolved(state, receipt)).ToArray();
        foreach (var receipt in resolved) state.WantedMapEntries.Remove(receipt.CharacterId);
        return resolved;
    }

    private static bool IsResolved(OnlineState state, StoredWantedMapEntry receipt)
    {
        var profile = state.WantedLifecycles[receipt.CharacterId];
        return profile.Region600!.State is "fired" or "cancelled" ||
            profile.Timer500 is { State: "fired", Callback: "TimeOut" };
    }

    internal static void Restore(OnlineState state, IEnumerable<StoredWantedMapEntry> receipts)
    {
        foreach (var receipt in receipts) state.WantedMapEntries.Add(receipt.CharacterId, receipt);
    }
}
