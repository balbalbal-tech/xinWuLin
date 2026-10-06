using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal IReadOnlyList<uint> ImportWantedWarrantVip(TrustedWantedWarrantVipImport input)
    {
        if (input is null || input.Version != 1 || input.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") ||
            !WantedWarrantService.Metadata(input.ProvenanceDescription, 512) || input.Observations is not { Count: >= 1 and <= 100 })
            throw new InvalidDataException("wanted_warrant_vip_import_schema");
        var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        List<uint> ids = [];
        foreach (var observation in input.Observations)
        {
            if (observation is null || !next.Characters.ContainsKey(observation.CharacterId) ||
                !next.Gameplay.Actors.TryGetValue(observation.CharacterId, out var actor) || actor.Generation != observation.CharacterGeneration ||
                !next.WantedLifecycles.TryGetValue(observation.CharacterId, out var lifecycle) || lifecycle.ProfileGeneration != observation.ProfileGeneration ||
                lifecycle.Tasks[1100] != 0 || lifecycle.Stage != "idle" || lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired ||
                lifecycle.Timer500 is { State: "running" or "registered" } || lifecycle.Region600 is { State: "registered" or "running" } ||
                next.WantedMapEntries.ContainsKey(observation.CharacterId) || next.WantedWarrants.ContainsKey(observation.CharacterId))
                throw new InvalidDataException("wanted_warrant_vip_import_owner_or_state");
            next.WantedWarrants.Add(observation.CharacterId, new()
            {
                CharacterId = observation.CharacterId, CharacterGeneration = observation.CharacterGeneration,
                ProfileGeneration = observation.ProfileGeneration, Vip = new()
                {
                    ObservationVersion = observation.ObservationVersion, ObservationRevision = observation.ObservationRevision,
                    Task1300 = observation.Task1300, Task1301 = observation.Task1301, ClockPolicyId = observation.ClockPolicyId,
                    ObservedAtUtc = observation.ObservedAtUtc, ProvenanceKind = input.ProvenanceKind, ProvenanceDescription = input.ProvenanceDescription
                }
            });
            ids.Add(observation.CharacterId);
        }
        WantedWarrantService.Validate(next);
        long pendingReserve = checked((long)next.WantedWarrants.Values.Count(p => WantedWarrantService.Pending(p.Receipt)) * WantedWarrantService.InvocationReserveBytes);
        if (JsonSerializer.SerializeToUtf8Bytes(next.WantedWarrants, Json).Length + pendingReserve > WantedWarrantService.MaximumBytes)
            throw new InvalidDataException("wanted_warrant_store_budget");
        OnlineSnapshotCapacity.RequireImportRoom(next);
        Write(next); State = next; return ids;
    }
}
