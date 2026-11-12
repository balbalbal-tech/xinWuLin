using Jianxia2.BusinessHost;
BusinessServer.RunGateChecks();
namespace Jianxia2.BusinessHost
{
public sealed partial class BusinessServer
{
    private sealed class Fixture : IDisposable
    {
        internal BusinessServer Server { get; } = new();
        internal Peer Peer { get; } = new();
        internal MobileSelection Scope { get; } = new();
        internal const string Token = "current-session";
        internal Fixture()
        {
            Peer.MobileWorld = Scope;
            Server._peers.Add(Peer.Id, Peer);
            Server._store.State.AdventurePlayers.Add(1, new());
            Server._store.State.Gameplay.Actors.Add(1, new());
            Server._store.State.MobileMetricRecords.Add(1, new());
            Server._mobilePracticeSessions.Add(Peer.Id, (Scope, Token));
            ReplaceLease();
        }
        internal void ReplaceLease(object? host = null, object? selection = null, int link = 0)
        {
            var backing = Scope.Registry.Backing;
            var lease = new MobilePlayerSenderLease(host ?? Server, Peer, selection ?? Scope, Scope.Registry,
                Scope.Runtime!, backing.PlayerLifetime, backing.PlayerAddress, Peer.Id, 5, 7, 23, link, 1);
            Scope.PlayerConnection = lease;
            if (link >= 0 && link < 1800) Server._mobilePlayerLinks[link] = lease;
        }
        internal MobilePracticeAvailabilityView Capture(string token = Token)
        { lock (Server._gate) return Server.CaptureMobilePracticeAvailability(Peer, token); }
        internal string Append(string legacy)
        { lock (Server._gate) return Server.AppendMobilePracticeAvailability(Peer, Token, legacy); }
        public void Dispose() => Peer.Stop.Dispose();
    }
    internal static void RunGateChecks()
    {
        int checks = 0;
        void Assert(bool condition) { if (!condition) throw new Exception("gate_assertion_failed"); }
        void Check(string label, Action test)
        { BoundaryProbe.Reset(); test(); checks++; Console.WriteLine("CHECK " + label); }
        void Unknown(MobilePracticeAvailabilityView view)
        {
            Assert(view.Evidence == MobilePracticeEvidence.Unavailable && view.Owner is null &&
                view.Persistent39Level is null && view.Persistent42Level is null &&
                view.Session39 == MobilePractice39Session.Unknown && !view.Learning42Supported && !view.Casting42Supported);
            Assert(BoundaryProbe.GrowthCalls == 0 && BoundaryProbe.SkillCalls == 0 && BoundaryProbe.AdmissionCalls == 0);
        }
        void Unavailable(Action<Fixture> mutate)
        { using var f = new Fixture(); mutate(f); Unknown(f.Capture()); }
        void Throws<T>(Action action, string? message = null) where T : Exception
        {
            try { action(); } catch (T e) { Assert(message is null || e.Message == message); return; }
            throw new Exception("expected_exception_" + typeof(T).Name);
        }
        Check("gate_required_before_any_evidence", () => {
            using var f = new Fixture(); Throws<InvalidOperationException>(() => f.Server.CaptureMobilePracticeAvailability(f.Peer, Fixture.Token), "mobile_practice_availability_gate_required");
            Assert(f.Scope.Registry.CurrentChecks == 0);
        });
        Check("unsaved_unknown_without_sender_read", () => { using var f = new Fixture(); f.Server.AllBusinessSaved = false; Unknown(f.Capture()); Assert(f.Scope.Registry.CurrentChecks == 0); });
        Check("unpublished_unknown_without_sender_read", () => { using var f = new Fixture(); f.Server._store.WholeTransitionUnpublished = true; Unknown(f.Capture()); Assert(f.Scope.Registry.CurrentChecks == 0); });
        Check("missing_or_unready_scope_unknown", () => {
            Unavailable(f => f.Peer.MobileWorld = null); Unavailable(f => f.Scope.Ready = false);
            Unavailable(f => f.Scope.SpeedReady = false); Unavailable(f => f.Scope.PlayerConnection = null);
        });
        Check("missing_practice_session_unknown", () => Unavailable(f => f.Server._mobilePracticeSessions.Clear()));
        Check("copied_session_scope_not_authority", () => Unavailable(f => f.Server._mobilePracticeSessions[f.Peer.Id] = (new object(), Fixture.Token)));
        Check("mismatched_session_token_unknown", () => { using var f = new Fixture(); Unknown(f.Capture("old-session")); });
        Check("disabled_metric_or_retired_lease_unknown", () => { Unavailable(f => f.Server.MobileMetricEnabled = false); Unavailable(f => f.Scope.PlayerConnection!.Retired = true); });
        Check("foreign_host_lease_unknown", () => Unavailable(f => f.ReplaceLease(host: new object())));
        Check("lease_link_bounds_rejected", () => { Unavailable(f => f.ReplaceLease(link: -1)); Unavailable(f => f.ReplaceLease(link: 1800)); });
        Check("replaced_registered_link_unknown", () => Unavailable(f => f.Server._mobilePlayerLinks[0] = null));
        Check("unregistered_peer_unknown", () => Unavailable(f => f.Server._peers.Clear()));
        Check("same_id_replaced_peer_unknown", () => Unavailable(f => f.Server._peers[f.Peer.Id] = new Peer()));
        Check("changed_selection_epoch_unknown", () => Unavailable(f => f.Peer.WholeSelectionEpoch++));
        Check("external_authority_denial_preserved", () => Unavailable(f => f.Peer.Authority = false));
        Check("copied_lease_selection_unknown", () => Unavailable(f => f.ReplaceLease(selection: new object())));
        Check("replaced_runtime_identity_unknown", () => Unavailable(f => f.Scope.Runtime = new()));
        Check("replaced_registry_identity_unknown", () => Unavailable(f => f.Scope.Registry = new()));
        Check("selection_character_mismatch_unknown", () => Unavailable(f => f.Scope.Character = 2));
        Check("registry_current_denial_preserved", () => Unavailable(f => f.Scope.Registry.Current = false));
        Check("replaced_backing_lifetime_unknown", () => Unavailable(f => f.Scope.Registry.Backing.PlayerLifetime = new()));
        Check("changed_backing_address_unknown", () => Unavailable(f => f.Scope.Registry.Backing.PlayerAddress++));
        Check("changed_runtime_slot_generation_unknown", () => Unavailable(f => f.Scope.Runtime!.SlotGeneration++));
        Check("closing_peer_maps_to_unknown", () => { using var f = new Fixture(); f.Peer.Stop.Cancel(); Unknown(f.Capture()); Assert(f.Scope.Registry.BackingReads == 1); });
        Check("peer_character_absent_or_mismatched_unknown", () => { Unavailable(f => f.Peer.Character = null); Unavailable(f => f.Peer.Character = 2); });
        Check("missing_actor_or_metric_unknown", () => { Unavailable(f => f.Server._store.State.Gameplay.Actors.Clear()); Unavailable(f => f.Server._store.State.MobileMetricRecords.Clear()); Unavailable(f => f.Server._store.State.MobileMetricRecords[1] = null!); });
        Check("player_actor_metric_generations_must_match", () => { Unavailable(f => f.Server._store.State.AdventurePlayers[1].CharacterGeneration++); Unavailable(f => f.Server._store.State.Gameplay.Actors[1].Generation++); Unavailable(f => f.Server._store.State.MobileMetricRecords[1].CharacterGeneration++); });
        Check("unsupported_profile_not_unlearned", () => {
            Action<Fixture>[] changes = [f => f.Server._store.State.MobileEquipmentCombatWorld = new(), f => f.Server._store.State.MobileMetricRecords[1].GrowthPolicy = "other", f => f.Server._store.State.Gameplay.Actors[1].Level = 3, f => f.Server._store.State.AdventurePlayers[1].Sect = 1, f => f.Server._store.State.AdventurePlayers[1].Route = 1];
            foreach (var change in changes) { using var f = new Fixture(); change(f); var view = f.Capture(); Assert(view.Evidence == MobilePracticeEvidence.UnsupportedProfile && view.Owner is null && view.Persistent39Level is null && view.Persistent42Level is null && BoundaryProbe.GrowthCalls == 0); }
        });
        Check("real_require_owner_invalid_potential_becomes_unknown", () => Unavailable(f => f.Server._store.State.Gameplay.Actors[1].Potential = 0));
        Check("unexpected_failures_are_not_success_or_unknown", () => {
            using var f = new Fixture(); f.Scope.Registry.Failure = new InvalidOperationException("unrelated"); Throws<InvalidOperationException>(() => f.Capture(), "unrelated");
            f.Scope.Registry.Failure = new IOException("storage"); Throws<IOException>(() => f.Capture(), "storage");
            f.Scope.Registry.Failure = null; f.Server._disposed = true; Throws<ObjectDisposedException>(() => f.Capture());
            f.Server._disposed = false; f.Server._store.State.AdventurePlayers.Clear(); Throws<KeyNotFoundException>(() => f.Capture());
        });
        Check("unknown_append_preserves_legacy_and_owner_state", () => {
            using var f = new Fixture(); f.Server._store.State.Gameplay.Actors[1].Potential = 0;
            var state = f.Server._store.State; var player = state.AdventurePlayers[1]; var actor = state.Gameplay.Actors[1]; var metric = state.MobileMetricRecords[1]; var lease = f.Scope.PlayerConnection;
            var result = f.Append("legacy-exact");
            Assert(result == "legacy-exact" + MobilePracticeAvailabilityView.Marker + MobilePracticeAvailabilityView.Unavailable().Summary());
            Assert(ReferenceEquals(player, state.AdventurePlayers[1]) && ReferenceEquals(actor, state.Gameplay.Actors[1]) && ReferenceEquals(metric, state.MobileMetricRecords[1]) && ReferenceEquals(lease, f.Scope.PlayerConnection));
            Assert(player.Revision == 13 && actor.Revision == 11 && metric.Revision == 17 && metric.PracticeSkill is null && f.Server._mobilePracticeSessions[f.Peer.Id].Token == Fixture.Token);
        });
        Check("omitted_growth_receipt_admission_never_fake_success", () => {
            using var f = new Fixture(); Throws<FixtureBoundaryException>(() => f.Capture(), "growth_validation_not_in_fixture");
            Assert(BoundaryProbe.GrowthCalls == 1 && BoundaryProbe.SkillCalls == 0 && BoundaryProbe.AdmissionCalls == 0);
        });
        Assert(checks == 32);
        Console.WriteLine("PASS availability_adapter_gate 32");
    }
}
}
