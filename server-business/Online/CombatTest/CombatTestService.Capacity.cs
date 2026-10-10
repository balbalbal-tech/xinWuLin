using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.CombatTest;
internal sealed partial class CombatTestService
{
    // NEW bounded-history rule: every field owner retains one durable safe return.
    // The bytes cover the receipt, normalized combat resolution and scalar changes.
    // Movement and every other actor's admission must preserve these reservations.
    internal const int ReturnSnapshotReserveBytes = 16 * 1024;
    internal const int ReturnActorGrowthBytes = 512;
    internal static bool HasReturnReservation(OnlineState state, uint id) =>
        state.CombatTestWorld?.Players.ContainsKey(id) == true &&
        state.AdventurePlayers.TryGetValue(id, out var p) && p.Position.Map != 100;
    internal static long ReturnReserveBytes(OnlineState state) => checked(
        (long)(state.CombatTestWorld?.Players.Keys.Count(id => HasReturnReservation(state, id)) ?? 0) * ReturnSnapshotReserveBytes);
    internal static long ReturnActorReserveBytes(OnlineState state) => checked(
        (long)(state.CombatTestWorld?.Players.Keys.Count(id => HasReturnReservation(state, id)) ?? 0) * ReturnActorGrowthBytes);
    internal static string MutationCapacityCode(OnlineState state, uint id, string action)
    {
        var world = state.CombatTestWorld!;
        var t = world.Players.GetValueOrDefault(id);
        var a = state.Gameplay.Actors[id]; var p = state.AdventurePlayers[id];
        bool reserveReturn = action != "travel-return" && (action == "travel-out" || HasReturnReservation(state, id));
        int remaining = reserveReturn ? 1 : 0;
        if (a.Revision >= AdventureInitialPolicy.MaximumRevision - 1 - remaining ||
            p.Revision >= AdventureInitialPolicy.MaximumRevision - 1 - remaining ||
            t?.Revision >= AdventureInitialPolicy.MaximumRevision - 1 - remaining ||
            t?.Receipts.Count >= MaximumReceipts - remaining || t is null && world.Players.Count >= MaximumPlayers)
            return reserveReturn ? "combat_test_return_capacity_reserved" : "combat_test_capacity";
        return "";
    }
}
