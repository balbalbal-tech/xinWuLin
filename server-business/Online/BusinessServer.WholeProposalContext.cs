using Jianxia2.BusinessHost.ActiveSkills;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private long _wholeSelectionEpoch;
    private bool CaptureWholeProposalSourcesSaved()
    {
        lock (_gate) return !_ordinaryCombatFaulted && _ordinaryStorage?.Faulted != true && _starterStory?.Faulted != true &&
            _npc.IsSaved && (_wanted?.IsSaved ?? true) && (_wantedTurnIn?.IsSaved ?? true) && (_wantedLifecycle?.IsSaved ?? true) &&
            (_wantedWorld?.IsSaved ?? true) && (_wantedWarrant?.IsSaved ?? true) && (_wantedRecovery?.IsSaved ?? true) &&
            (_playerGrowth?.IsSaved ?? true) && (_combatSkills?.IsSaved ?? true) && (_ordinaryGrowth?.IsSaved ?? true) &&
            (_ordinaryCrafting?.IsSaved ?? true) && (_adventureMovement?.IsSaved ?? true);
    }
    // Runtime authentication is re-read at prepare/apply and immediately before
    // replacement. The typed live-rabbit adapter explicitly opts eligible ordinary
    // owners in; unpromoted practice-only owners retain their legacy path.
    internal WholeHostSession? CaptureWholeHostSession(uint id)
    {
        lock (_gate)
        {
        if (_disposed || _stop.IsCancellationRequested) return null;
        if (!_selected.TryGetValue(id, out long peerId) || !_peers.TryGetValue(peerId, out var peer) ||
            peer.Character != id || peer.TravelTerminal || peer.Stop.IsCancellationRequested || !HasLiveIdentity(peer) ||
            !_store.State.Gameplay.Actors.TryGetValue(id, out var actor)) return null;
        return new(id, actor.Generation, peer.Id, peer.WholeSelectionEpoch);
        }
    }
}
