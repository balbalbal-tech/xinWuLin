using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat;

namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // The exclusive stopped-store lease is already held by this owner. This is
    // never a network operation and cannot replace an existing combat player.
    internal IReadOnlyList<uint> ImportWantedCombat(TrustedWantedCombatImport input, WantedCombatProfiles profiles)
    {
        var proposal = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        var added = WantedWorldService.Import(proposal, input, profiles);
        OnlineSnapshotCapacity.RequireImportRoom(proposal);
        Write(proposal);
        State = proposal;
        return added;
    }
}
