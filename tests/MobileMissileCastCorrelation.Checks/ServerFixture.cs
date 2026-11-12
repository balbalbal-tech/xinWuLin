using System;
using System.Collections.Generic;
using Jianxia2.MobileWorldProtocol;

// This fixture executes only the actual error-routing body with outcome flags.
// No BusinessServer/BusinessStore/peer authentication exists. Authority is a
// throw-only sentinel, so no test can claim an authorized server success.
internal sealed partial class ServerOutcomeFixture
{
    private sealed class StoreFlags
    {
        public bool WholeTransitionUnpublished, WholeTransitionReplacementAttempted;
    }
    private sealed class Scope { public bool Ready = true; }
    private sealed class Peer
    {
        public bool IsClosing, Recovery;
        public bool CombatPracticeAccepted = true;
        public Scope MobileWorld = new();
        public long WholeSelectionEpoch = 1;
        public void EnterRecoveryMode() => Recovery = true;
        public void Close(MobileCloseReason reason) => IsClosing = true;
    }
    private enum MobileCloseReason { InternalException }
    private readonly StoreFlags _store = new();
    private bool _unpublishedRecoveryRequired;
    private bool MobileCombatPracticeEnabled => true;
    private bool MobileAuthority(Peer peer) => throw new NotSupportedException("actual_authority_not_executed");
    private bool MobilePlayerIsDead(Peer peer) => throw new NotSupportedException("actual_player_health_not_executed");
    private void EnterMobileGlobalRecovery() => GlobalRecovery = true;
    private void SendMobile(Peer peer, Packet packet) => Output.Add(packet);
    private void PracticeChanged(Peer peer) => ChangedCount++;
    public bool GlobalRecovery { get; private set; }
    public bool PeerClosed { get; private set; }
    public bool PeerRecovery { get; private set; }
    public int ChangedCount { get; private set; }
    public List<Packet> Output { get; } = new();
    public void Route(bool committed, int display, bool unpublished = false, bool attempted = false, bool recovering = false)
    {
        _store.WholeTransitionUnpublished = unpublished; _store.WholeTransitionReplacementAttempted = attempted;
        _unpublishedRecoveryRequired = recovering;
        var peer = new Peer();
        var request = new MobileSpellCastRequest(display, 7, default, default, 1, default, default);
        try { RouteActualErrorExcerpt(peer, committed, request, peer.MobileWorld, 1, new InvalidOperationException("fixture_publication_failure")); }
        finally { PeerClosed = peer.IsClosing; PeerRecovery = peer.Recovery; }
    }
}
