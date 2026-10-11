using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using Jianxia2.Shared;
using Capture = Jianxia2.BusinessHost.CombatTestPassive.CapacityV3.Capacity1228HostSourceCapture;

// PREPARED, NOT EXECUTED. Uses only the coordinator API declared in its contract.
internal static class CoordinatorCases
{
    internal const string HistoricalSha256 = "4aa711bbde43e3355c390334fc2a10fb7249615792328eaeaa397c05f8c19629";
    internal const int HistoricalBytes = 861842;
    internal const string NearCapacitySha256 = "6cc18f8258e40ac37b3ea1c145bb7508327c387db7641b48f6c1456d92e61922";
    internal const int NearCapacityBytes = 775032;
    private sealed class DefiniteWriteFailure : IOException { }
    private sealed class UnknownPublicationFailure : IOException { }
    private static readonly DateTimeOffset InitialUtc = new(2026, 10, 12, 0, 0, 0, TimeSpan.Zero);
    private static HostFixtureClock Time() => new(InitialUtc);
    private static string Nonce() => Guid.NewGuid().ToString("N");
    private static Capacity1228HostCoordinator New(HostFixture f) =>
        new(f.Store, f.Movement, f.CombatExecutor, f.Maps, f.Time, f.NoSelectedOwners, f.AuthorizeCoordinator, f.SelectedOwners);
    private static StoredPassive1228HostSourceLedger Source(OnlineState state, uint id) =>
        StoredCapacity1228HostModel.ReadSource(state.Capacity1228World!.Owners[id].Source.Prefix).Ledger;
    private static string Digest<T>(T value) => Passive1228HostSourceLedger.Digest(value);
    private static string Prefix(JsonElement value) => Convert.ToHexString(SHA256.HashData(Passive1228StoredWorld.CompactRawTokens(value)));
    private static string BusinessFingerprint(OnlineState state)
    {
        var root = JsonNode.Parse(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json))!.AsObject();
        root.Remove("Passive1228World");
        return Digest(root);
    }
    private static void Reject(Action action, string label, Action<bool, string> check)
    {
        bool rejected = false;
        try { action(); }
        catch (Exception error) when (error is InvalidDataException or InvalidOperationException or ArgumentException or JsonException or OverflowException)
        { rejected = true; }
        check(rejected, label);
    }
    private static bool OriginalUnchanged(HostFixture f, HostFixtureSnapshot before) =>
        File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(before.Bytes) &&
        PreparedWholeTransition.Fingerprint(f.Store.State) == PreparedWholeTransition.Fingerprint(before.State);
    private static HostFixtureOwner Bind(HostFixture f, Capacity1228HostCoordinator coordinator, uint id)
    {
        var owner = f.SelectStoredOwnerStandIn(id);
        var movement = f.BindMovement(owner);
        if (!movement.Saved || movement.Moving || movement.LastSequence != 0)
            throw new InvalidOperationException("fixture_original_bind_session_zero_required");
        coordinator.Bind(owner.Caller, owner.TestIdentityStandIn);
        return owner;
    }
    internal static void RunHistorical(string root, string maps, string report, string historical,
        Action<bool, string> check, Action<string> step)
    {
        step("historical_recovery"); HistoricalRecovery(root, maps, report, historical, check);
        step("startup_guards"); StartupGuards(root, maps, report, historical, check);
        step("recovery_definite_failure"); RecoveryDefiniteFailure(root, maps, report, historical, check);
        step("recovery_unknown_publication"); RecoveryUnknownFailure(root, maps, report, historical, check);
        step("binding_failure"); BindingFailure(root, maps, report, historical, check);
        step("lifecycle_cold_joins"); LifecycleColdJoins(root, maps, report, historical, check);
    }
    internal static void RunMultiowner(string root, string maps, string report,
        Action<bool, string> check, Action<string> step)
    {
        step("source_built_two_owner_prior");
        string prior = BuildTwoOwnerPrior(root, maps, report, check);
        step("skipped_coordinator_bind"); SkippedCoordinatorBind(root, maps, report, prior, check);
        step("two_owner_original_frames"); TwoOwnerFrames(root, maps, report, prior, check);
        step("two_owner_partial_retry"); PartialFrame(root, maps, report, prior, check);
        step("two_owner_unknown_publication"); UnknownFrame(root, maps, report, prior, check);
        step("pending_membership_change"); PendingMembership(root, maps, report, prior, check);
        step("pending_membership_final_fence"); PendingFinalFence(root, maps, report, prior, check);
        step("pending_same_session_stop"); PendingSameSessionStop(root, maps, report, prior, check);
        step("pump_at_entry_fairness"); PumpFairness(root, maps, report, prior, check);
    }
    internal static void RunNearCapacity(string root, string maps, string report, string nearCapacity,
        Action<bool, string> check, Action<string> step)
    {
        step("near_capacity_actual_source"); NearCapacityRecovery(root, maps, report, nearCapacity, check);
    }
    private static void HistoricalRecovery(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "historical-recovery"), time);
        var before = f.Snapshot();
        var verified = f.ColdBridge.Validate(before.State);
        uint openId = verified.Single(x => x.Value.Closed is null).Key;
        uint closedId = verified.Single(x => x.Value.Closed is not null).Key;
        var oldOpen = verified[openId]; var oldClosed = verified[closedId].Closed!;
        var oldWorld = before.State.Capacity1228World!;
        check(oldWorld.AcceptedFrame == 20700 && Source(before.State, openId).Records[^1].AcceptedFrame == 180 &&
            oldOpen.Current.Context.Online && oldClosed.Current.Context.Online && oldClosed.Phase == CapacityPhase.ClosedInTown,
            "historical_actual_unequal_online_frontiers");
        Reject(() => _ = new Capture.Clock(time, f.Store), "historical_old_clock_rejects_unequal_frontiers", check);
        check(f.Store.CapacityWriteAttemptEpoch == 0 && OriginalUnchanged(f, before), "historical_open_and_old_clock_do_not_write");
        var coordinator = New(f);
        check(coordinator.Phase == "Recovering" && !coordinator.Faulted && coordinator.PendingFrame is null,
            "historical_initial_recovering_phase");
        Reject(coordinator.Start, "historical_start_before_recover_rejected", check);
        int replacements = 0;
        f.Store.BeforeReplace = () => replacements++;
        try { coordinator.Recover(); } finally { f.Store.BeforeReplace = null; }
        var after = f.Snapshot(); var now = f.ColdBridge.Validate(after.State);
        check(coordinator.Phase == "Binding" && !coordinator.Faulted && replacements == 1 &&
            after.State.Capacity1228World!.CommitRevision == oldWorld.CommitRevision + 1 &&
            after.State.Capacity1228World!.AcceptedFrame == oldWorld.AcceptedFrame && after.MatchesLiveSnapshot,
            "historical_recovery_one_all_owner_saved_commit");
        check(BusinessFingerprint(before.State) == BusinessFingerprint(after.State), "historical_recovery_no_business_hp_revision_receipt_drift");
        foreach (uint id in verified.Keys)
        {
            var prior = verified[id].Current;
            var expected = prior with { Context = prior.Context with { Online = false },
                Movement = prior.Movement with { Moving = false, DestinationX = prior.Movement.X, DestinationZ = prior.Movement.Z } };
            if (now[id].Current != expected) throw new InvalidOperationException("historical_exact_disconnect_projection");
        }
        check(now.Values.All(x => !x.Current.Context.Online), "historical_all_online_owners_exact_offline_projection");
        var oldRows = Source(before.State, openId).Records; var rows = Source(after.State, openId).Records;
        var restart = rows[^1];
        check(rows.Count == oldRows.Count + 1 && Digest(rows.Take(oldRows.Count).ToArray()) == Digest(oldRows) &&
            restart.Kind == Passive1228HostSourceKind.Lifecycle && restart.Lifecycle is { Kind: PassiveBoundaryKind.Disconnect, Reason: "restart" } &&
            restart.AcceptedFrame == 20700 && restart.CommitRevision == oldWorld.CommitRevision + 1 &&
            restart.Before == oldOpen.Current && restart.After == now[openId].Current,
            "historical_open_restart_is_one_original_lifecycle_source");
        var journal = CombatTestPassive1228Journal.ReadBounded(Passive1228StoredWorld.CompactRawTokens(after.State.Capacity1228World!.Owners[openId].Journal.Prefix));
        var entry = journal.Entries[^1];
        check(entry.Boundary?.Kind == PassiveBoundaryKind.Disconnect && entry.SkippedDueThroughFrame == 20700 &&
            entry.Tick is null && now[openId].Open.LastTickFrame == oldOpen.Open.LastTickFrame &&
            now[openId].Current.Context.Hp == oldOpen.Current.Context.Hp,
            "historical_restart_explicit_skipped_interval_zero_heal");
        var closed = now[closedId].Closed!;
        var oldSegments = before.State.Capacity1228World!.Owners[closedId]; var newSegments = after.State.Capacity1228World!.Owners[closedId];
        check(closed.Sealed == oldClosed.Sealed && closed.Close == oldClosed.Close && closed.ReturnTail == oldClosed.ReturnTail &&
            closed.PhaseBaseline == oldClosed.PhaseBaseline && closed.Sequence == oldClosed.Sequence &&
            Prefix(oldSegments.Source.Prefix) == Prefix(newSegments.Source.Prefix) &&
            Prefix(oldSegments.Window.Prefix) == Prefix(newSegments.Window.Prefix) && Prefix(oldSegments.Journal.Prefix) == Prefix(newSegments.Journal.Prefix) &&
            closed.LatestSession is { Kind: ClosedSessionKind.Disconnect, AcceptedFrame: 20700 } &&
            closed.LatestSession!.CommitRevision == oldWorld.CommitRevision + 1 && closed.LatestSession!.Prior == oldClosed.Current,
            "historical_closed_fixed_slot_preserves_seals_unique_return");
        var decision = Capacity1228HostMeasured.Evaluate(Capacity1228HostMeasured.Capture(before.Bytes),
            Capacity1228HostMeasured.Capture(after.Bytes, true), before.Bytes, null);
        check(decision.Kind == CapacityDecisionKind.Fit, "historical_recovery_whole_candidate_global_fit");
        var beforeBindHp = now[openId].Current.Context.Hp;
        var rebound = Bind(f, coordinator, openId);
        _ = Bind(f, coordinator, closedId);
        var afterBind = f.ColdBridge.Validate(f.Store.State);
        check(afterBind[openId].Current.AuthenticationSession == oldOpen.Current.AuthenticationSession &&
            afterBind[openId].Current.Movement.Session != oldOpen.Current.Movement.Session &&
            afterBind[openId].Current.Movement.Sequence == 0 && afterBind[openId].Current.Context.Online &&
            afterBind[openId].Current.Context.Hp == beforeBindHp && Source(f.Store.State, openId).Records[^1].AcceptedFrame == 20700,
            "historical_original_session_zero_rebind_same_auth_without_catchup");
        coordinator.Start();
        check(coordinator.Phase == "Running" && coordinator.AcceptedFrame == 20700, "historical_start_after_saved_recovery_and_rebind");
        int accepted = coordinator.Pump();
        check(accepted == 1 && coordinator.AcceptedFrame == 20701 && coordinator.PendingFrame is null,
            "historical_new_clock_first_real_frame");
        var stable = f.Snapshot();
        Reject(() => coordinator.Bind(rebound.Caller, rebound.TestIdentityStandIn), "historical_running_dynamic_bind_rejected", check);
        Reject(coordinator.Recover, "historical_running_recovery_rejected", check);
        check(OriginalUnchanged(f, stable), "historical_running_lifecycle_rejections_do_not_write");
        using var cold = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "historical-cold-reopen"), Time());
        check(cold.Snapshot().MatchesLiveSnapshot && PreparedWholeTransition.Fingerprint(cold.Store.State) == PreparedWholeTransition.Fingerprint(f.Store.State),
            "historical_completed_recovery_rebind_exact_cold_reopen");
    }
    private static void StartupGuards(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-other-state"), Time()))
        {
            var before = f.Snapshot();
            var movement = new AdventureMovementService(HostFixture.Clone(f.Store.State), f.Navigation, () => { }, _ => null, f.Time, f.Maps);
            Reject(() => _ = new Capacity1228HostCoordinator(f.Store, movement, f.CombatExecutor, f.Maps, f.Time,
                f.NoSelectedOwners, f.AuthorizeCoordinator, f.SelectedOwners), "startup_wrong_online_state_movement_rejected", check);
            check(OriginalUnchanged(f, before), "startup_wrong_state_no_write");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-ever-bound"), Time()))
        {
            var before = f.Snapshot(); uint id = f.Store.State.Capacity1228World!.Owners.Keys.First();
            var owner = f.SelectStoredOwnerStandIn(id); _ = f.BindMovement(owner); f.DeselectStoredOwnerStandIn(owner);
            Reject(() => _ = New(f), "startup_ever_bound_then_unbound_rejected", check);
            check(OriginalUnchanged(f, before), "startup_ever_bound_rejection_no_write");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-failed-bind"), Time()))
        {
            var before = f.Snapshot(); uint id = f.Store.State.Capacity1228World!.Owners.Keys.First();
            Reject(() => _ = f.Movement.Bind(id, 0), "startup_original_failed_bind_is_real_attempt", check);
            Reject(() => _ = New(f), "startup_failed_bind_attempt_permanently_consumes_witness", check);
            check(OriginalUnchanged(f, before), "startup_failed_bind_no_save_or_hp_mutation");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-selected"), Time()))
        {
            var before = f.Snapshot(); _ = f.SelectStoredOwnerStandIn(f.Store.State.Capacity1228World!.Owners.Keys.First());
            Reject(() => _ = New(f), "startup_nonempty_selected_registry_rejected", check);
            check(OriginalUnchanged(f, before), "startup_nonempty_registry_no_write");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-claim"), Time()))
        {
            var before = f.Snapshot(); _ = New(f);
            Reject(() => _ = New(f), "startup_duplicate_coordinator_claim_rejected", check);
            check(OriginalUnchanged(f, before), "startup_duplicate_claim_no_write");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-prior-write"), Time()))
        {
            var before = f.Snapshot(); f.Store.Save();
            Reject(() => _ = New(f), "startup_previously_written_store_rejected", check);
            check(OriginalUnchanged(f, before) && f.Store.CapacityWriteAttemptEpoch == 1, "startup_same_bytes_write_still_invalidates_fresh_claim");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-incomplete"), Time()))
        {
            var before = f.Snapshot(); f.Store.HasIncompleteSourceSlice = () => true;
            try { Reject(() => _ = New(f), "startup_incomplete_source_slice_rejected", check); }
            finally { f.Store.HasIncompleteSourceSlice = null; }
            check(OriginalUnchanged(f, before), "startup_incomplete_source_no_write");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-final-fence"), Time()))
        {
            var before = f.Snapshot(); var coordinator = New(f); HostFixtureOwner? selected = null;
            f.Store.BeforeReplace = () => selected = f.SelectStoredOwnerStandIn(f.Store.State.Capacity1228World!.Owners.Keys.First());
            try { Reject(coordinator.Recover, "startup_selected_registry_changed_at_final_fence_rejected", check); }
            finally { f.Store.BeforeReplace = null; }
            check(!coordinator.Faulted && coordinator.Phase == "Recovering" && OriginalUnchanged(f, before),
                "startup_final_fence_leaves_all_owners_unpublished");
            f.DeselectStoredOwnerStandIn(selected ?? throw new InvalidOperationException("fixture_final_fence_not_reached"));
            coordinator.Recover();
            check(coordinator.Phase == "Binding" && f.Snapshot().MatchesLiveSnapshot, "startup_final_fence_definite_retry_after_registry_restored");
        }
        using (var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "guard-root-identity"), Time()))
        {
            var before = f.Snapshot(); var coordinator = New(f); var held = f.Store.State;
            var property = typeof(BusinessStore).GetProperty("State", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("fixture_state_property_missing");
            property.SetValue(f.Store, HostFixture.Clone(held));
            try { Reject(coordinator.Recover, "startup_equal_value_replaced_root_reference_rejected", check); }
            finally { property.SetValue(f.Store, held); }
            check(OriginalUnchanged(f, before), "startup_replaced_root_rejection_no_write");
        }
    }
    private static void RecoveryDefiniteFailure(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        using var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "recovery-definite"), Time());
        var before = f.Snapshot(); var coordinator = New(f); bool caught = false;
        f.Store.BeforeReplace = () => throw new DefiniteWriteFailure();
        try { coordinator.Recover(); } catch (DefiniteWriteFailure) { caught = true; }
        finally { f.Store.BeforeReplace = null; }
        check(caught && !coordinator.Faulted && coordinator.Phase == "Recovering" && !f.Store.WholeTransitionUnpublished &&
            !f.Store.HasPreparedWholeHold && f.Store.CapacityWriteAttemptEpoch == 1 && OriginalUnchanged(f, before),
            "recovery_definite_failure_keeps_entire_actual_input_unchanged");
        coordinator.Recover(); var after = f.Snapshot();
        check(coordinator.Phase == "Binding" && after.MatchesLiveSnapshot &&
            after.State.Capacity1228World!.CommitRevision == before.State.Capacity1228World!.CommitRevision + 1,
            "recovery_definite_retry_saves_one_recovery_commit");
        using var offline = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "recovery-already-offline"), Time());
        var offlineBefore = offline.Snapshot(); var next = New(offline); next.Recover();
        check(next.Phase == "Binding" && offline.Store.CapacityWriteAttemptEpoch == 0 && OriginalUnchanged(offline, offlineBefore),
            "recovery_cold_already_offline_appends_nothing");
        next.Start();
        check(next.Pump() == 1 && next.AcceptedFrame == 20701 && OriginalUnchanged(offline, offlineBefore),
            "recovery_all_offline_can_start_without_source_or_hp_write");
    }
    private static void RecoveryUnknownFailure(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        using var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "recovery-unknown"), Time());
        var before = f.Snapshot(); var coordinator = New(f); bool caught = false;
        f.Store.AfterWholeTransitionReplace = () => throw new UnknownPublicationFailure();
        try { coordinator.Recover(); } catch (UnknownPublicationFailure) { caught = true; }
        finally { f.Store.AfterWholeTransitionReplace = null; }
        byte[] replaced = File.ReadAllBytes(f.SaveFile);
        check(caught && coordinator.Faulted && f.Store.WholeTransitionUnpublished &&
            !replaced.AsSpan().SequenceEqual(before.Bytes) &&
            PreparedWholeTransition.Fingerprint(f.Store.State) == PreparedWholeTransition.Fingerprint(before.State),
            "recovery_after_replace_latches_actual_disk_live_split");
        Reject(coordinator.Recover, "recovery_unknown_same_instance_retry_rejected", check);
        Reject(coordinator.Start, "recovery_unknown_same_instance_start_rejected", check);
        check(File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(replaced), "recovery_unknown_rejections_leave_replaced_file_unchanged");
        using var reopened = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "recovery-unknown-cold"), Time());
        var actual = reopened.Snapshot(); var newCoordinator = New(reopened); newCoordinator.Recover();
        check(newCoordinator.Phase == "Binding" && !newCoordinator.Faulted && OriginalUnchanged(reopened, actual) &&
            reopened.ColdBridge.Validate(reopened.Store.State).Values.All(x => !x.Current.Context.Online),
            "recovery_unknown_new_process_uses_actual_offline_saved_file");
    }
    private static void BindingFailure(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        using var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "binding-definite"), Time());
        var coordinator = New(f); coordinator.Recover(); var before = f.Snapshot();
        uint id = f.ColdBridge.Validate(f.Store.State).Single(x => x.Value.Closed is null).Key;
        var owner = f.SelectStoredOwnerStandIn(id); var movement = f.BindMovement(owner); bool caught = false;
        Reject(() => coordinator.Bind(owner.Caller, "unverified-auth-stand-in"), "binding_wrong_auth_rejected_before_pending", check);
        f.Store.BeforeReplace = () => throw new DefiniteWriteFailure();
        try { coordinator.Bind(owner.Caller, owner.TestIdentityStandIn); } catch (DefiniteWriteFailure) { caught = true; }
        finally { f.Store.BeforeReplace = null; }
        check(caught && !coordinator.Faulted && coordinator.Phase == "Binding" && OriginalUnchanged(f, before),
            "binding_definite_failure_does_not_publish_online_state");
        Reject(coordinator.Start, "binding_unsaved_pending_session_blocks_start", check);
        Reject(() => coordinator.Bind(owner.Caller with { Generation = owner.Caller.Generation + 1 }, owner.TestIdentityStandIn),
            "binding_wrong_generation_rejected", check);
        Reject(() => coordinator.Bind(owner.Caller with { Account = "unselected-fixture-account" }, owner.TestIdentityStandIn),
            "binding_wrong_account_rejected", check);
        Reject(() => coordinator.Bind(owner.Caller with { PeerId = owner.Caller.PeerId + 1000 }, owner.TestIdentityStandIn),
            "binding_wrong_peer_session_rejected", check);
        check(OriginalUnchanged(f, before), "binding_wrong_identity_rejections_do_not_write");
        coordinator.Bind(owner.Caller, owner.TestIdentityStandIn);
        check(f.Snapshot().MatchesLiveSnapshot && f.MovementState(owner).Session == movement.Session &&
            Source(f.Store.State, id).Records[^1].Lifecycle?.Kind == PassiveBoundaryKind.Reconnect,
            "binding_same_definite_failed_session_retries_once");
        var saved = f.Snapshot();
        Reject(() => coordinator.Bind(owner.Caller, owner.TestIdentityStandIn), "binding_saved_owner_duplicate_rejected", check);
        check(OriginalUnchanged(f, saved), "binding_duplicate_does_not_append");
        coordinator.Start(); check(coordinator.Phase == "Running", "binding_retry_then_start_succeeds");
    }
    private static string BuildTwoOwnerPrior(string root, string maps, string report, Action<bool, string> check)
    {
        string directory = Path.Combine(report, "source-built-two-owner-prior");
        using (var f = HostFixture.CreateFresh(root, maps, directory, Time()))
        {
            var first = f.CreateOwner(); _ = f.PrepareLevel60Flute(first, false);
            var second = f.CreateOwner(); _ = f.PrepareLevel60Flute(second, false);
            SelectOriginal(f, first); SelectOriginal(f, second);
            var snapshot = f.Snapshot(); var actual = f.ColdBridge.Validate(f.Store.State);
            check(snapshot.MatchesLiveSnapshot && actual.Count == 2 && actual.Values.All(x =>
                x.Closed is null && x.Open.Selected && x.Current.Context.Online && x.Current.Context.Map == 100 &&
                x.Current.Context.Hp == x.Current.Context.MaxHp), "multiowner_prior_real_original_creation_setup_selection");
            check(actual.Keys.All(id => Source(f.Store.State, id).Records is { Count: 1 } &&
                Source(f.Store.State, id).Records[0].Kind == Passive1228HostSourceKind.NpcSelection),
                "multiowner_prior_one_authored_selection_source_each_no_fabricated_damage");
            File.WriteAllText(Path.Combine(directory, "PRIVATE_PROVENANCE.json"), JsonSerializer.Serialize(new
            {
                construction = "original account stand-in, AdventureCreationService, CombatTestService setup, NPC source capture, original whole Store transaction",
                originalSavedSha256 = Convert.ToHexString(SHA256.HashData(snapshot.Bytes)).ToLowerInvariant(),
                originalSavedBytes = snapshot.Bytes.Length,
                actualAuthentication = false, actualTcp = false, syntheticHpMutation = false
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        return Path.Combine(directory, "business-world.json");
    }
    private static void SelectOriginal(HostFixture f, HostFixtureOwner owner)
    {
        _ = f.Open(owner); var before = f.Canonical(owner); var held = f.Store.State;
        var next = HostFixture.Clone(held);
        var selection = new PassiveSelection(Nonce(), 1228, 1, 0, before.Context.ActorRevision,
            before.Context.PlayerRevision, before.Context.CombatReceiptCount);
        var captured = Capture.SelectionCandidate(f.Store, next, owner.Caller, owner.TestIdentityStandIn,
            f.Movement, f.Maps, f.OriginalNpc, selection);
        next.Capacity1228World!.Owners.Add(owner.Id, captured);
        next.Capacity1228World!.CommitRevision++;
        Capture.RebuildOpenProjection(next, owner.Id, f.CombatExecutor, f.Maps);
        _ = f.ColdBridge.Validate(next);
        var saved = f.Store.ReadCapacity1228SavedBuffer();
        var decision = Capacity1228HostMeasured.Evaluate(Capacity1228HostMeasured.Capture(saved),
            Capacity1228HostMeasured.Capture(Capacity1228HostSnapshotCodec.EncodeExact(next, true), true), saved, null);
        if (decision.Kind != CapacityDecisionKind.Fit) throw new InvalidOperationException("fixture_original_selection_does_not_fit");
        string fingerprint = PreparedWholeTransition.Fingerprint(held); int publications = 0;
        f.Store.CommitCombatTest(next, () =>
        {
            if (++publications != 1) throw new InvalidOperationException("fixture_selection_double_publication");
            held.Gameplay.Actors[owner.Id].Revision = next.Gameplay.Actors[owner.Id].Revision;
            held.AdventurePlayers[owner.Id].Revision = next.AdventurePlayers[owner.Id].Revision;
            held.Capacity1228World = next.Capacity1228World;
        }, () =>
        {
            if (!ReferenceEquals(f.Store.State, held) || PreparedWholeTransition.Fingerprint(held) != fingerprint)
                throw new InvalidOperationException("fixture_original_selection_stale_held");
        });
        if (publications != 1 || PreparedWholeTransition.Fingerprint(held) != PreparedWholeTransition.Fingerprint(next))
            throw new InvalidOperationException("fixture_original_selection_exact_publication");
    }
    private static (Capacity1228HostCoordinator Coordinator, HostFixtureOwner[] Owners) StartTwo(HostFixture f)
    {
        var coordinator = New(f); coordinator.Recover();
        var owners = f.Store.State.Capacity1228World!.Owners.Keys.Order().Select(id => Bind(f, coordinator, id)).ToArray();
        if (owners.Length != 2) throw new InvalidOperationException("fixture_exact_two_open_owners_required");
        coordinator.Start(); return (coordinator, owners);
    }
    private static void TwoOwnerFrames(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "two-owner-frames"), time);
        var (coordinator, owners) = StartTwo(f); var before = f.Snapshot();
        var original = f.ColdBridge.Validate(f.Store.State);
        int initial = coordinator.Pump(); long writeEpoch = f.Store.CapacityWriteAttemptEpoch;
        check(initial == 1 && coordinator.AcceptedFrame == 1 && OriginalUnchanged(f, before), "multiowner_initial_no_due_frame_no_write");
        time.Advance(TimeSpan.FromSeconds(10)); int rest = coordinator.Pump();
        var after = f.Snapshot(); var verified = f.ColdBridge.Validate(after.State);
        check(rest == 180 && coordinator.AcceptedFrame == 181 && coordinator.PendingFrame is null &&
            f.Store.CapacityWriteAttemptEpoch == writeEpoch + 2 && after.MatchesLiveSnapshot &&
            after.State.Capacity1228World!.AcceptedFrame == 180,
            "multiowner_all_181_real_frames_two_due_owner_saves");
        var rows = owners.Select(owner => Source(f.Store.State, owner.Id).Records[^1]).ToArray();
        check(rows.All(row => row.Kind == Passive1228HostSourceKind.AcceptedClock && row.AcceptedFrame == 180 &&
            row.Clock is { SavedEpoch: 0, AcceptedCoreFrame: 180 }) && rows[0].CommitRevision + 1 == rows[1].CommitRevision,
            "multiowner_same_original_clock_frame_sorted_owner_commits");
        check(owners.All(owner =>
        {
            var expected = SelectedPassive1228.Tick(original[owner.Id].Open, original[owner.Id].Open.Context.Owner,
                original[owner.Id].Open.Context.MapEpoch, 180);
            return expected.State == verified[owner.Id].Open && verified[owner.Id].Open.Sequence == original[owner.Id].Open.Sequence + 1;
        }), "multiowner_each_result_equals_original_tick_policy");
        check(BusinessFingerprint(before.State) == BusinessFingerprint(after.State), "multiowner_town_full_hp_tick_has_no_invented_heal_or_revision");
        var stable = f.Snapshot(); long savedEpoch = f.Store.CapacityWriteAttemptEpoch;
        check(coordinator.Pump() == 0 && OriginalUnchanged(f, stable) && f.Store.CapacityWriteAttemptEpoch == savedEpoch,
            "multiowner_same_time_pump_no_repeat_no_write");
        using var cold = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "two-owner-cold"), Time());
        check(cold.Snapshot().MatchesLiveSnapshot && PreparedWholeTransition.Fingerprint(cold.Store.State) == PreparedWholeTransition.Fingerprint(f.Store.State),
            "multiowner_same_frame_complete_original_cold_replay");
    }
    private static void PartialFrame(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "partial-frame"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump(); var before = f.Snapshot();
        var original = f.ColdBridge.Validate(f.Store.State); time.Advance(TimeSpan.FromSeconds(10));
        int attempts = 0;
        f.Store.BeforeReplace = () => { if (++attempts == 2) throw new DefiniteWriteFailure(); };
        int accepted;
        try { accepted = coordinator.Pump(); } finally { f.Store.BeforeReplace = null; }
        var partial = f.Snapshot(); var mid = f.ColdBridge.Validate(f.Store.State);
        check(accepted == 178 && attempts == 2 && coordinator.AcceptedFrame == 179 && coordinator.PendingFrame == 180 && !coordinator.Faulted,
            "partial_frame_A_saved_B_definite_failure_retains_exact_180");
        check(partial.MatchesLiveSnapshot && mid[owners[0].Id].Open.Sequence == original[owners[0].Id].Open.Sequence + 1 &&
            mid[owners[1].Id].Open == original[owners[1].Id].Open &&
            partial.State.Capacity1228World!.CommitRevision == before.State.Capacity1228World!.CommitRevision + 1,
            "partial_frame_only_A_saved_no_partial_B_publication");
        string savedA = Digest(partial.State.Capacity1228World!.Owners[owners[0].Id]);
        long epoch = f.Store.CapacityWriteAttemptEpoch;
        int resumed = coordinator.Pump(); var completed = f.Snapshot(); var now = f.ColdBridge.Validate(f.Store.State);
        check(resumed == 2 && coordinator.AcceptedFrame == 181 && coordinator.PendingFrame is null && !coordinator.Faulted &&
            f.Store.CapacityWriteAttemptEpoch == epoch + 1 && completed.MatchesLiveSnapshot,
            "partial_frame_retry_finishes_pending_then_next_real_frame");
        check(Digest(f.Store.State.Capacity1228World!.Owners[owners[0].Id]) == savedA &&
            now[owners[0].Id].Open == mid[owners[0].Id].Open && now[owners[1].Id].Open.Sequence == original[owners[1].Id].Open.Sequence + 1,
            "partial_frame_retry_never_double_A_source_tick_hp_revision");
        check(owners.All(owner => Source(f.Store.State, owner.Id).Records.Count(row => row.Kind == Passive1228HostSourceKind.AcceptedClock && row.AcceptedFrame == 180) == 1),
            "partial_frame_each_owner_has_one_source_at_180");
        check(BusinessFingerprint(before.State) == BusinessFingerprint(completed.State), "partial_frame_no_fabricated_damage_or_business_drift");
    }
    private static void UnknownFrame(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "frame-unknown"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump();
        var original = f.ColdBridge.Validate(f.Store.State); time.Advance(TimeSpan.FromSeconds(10));
        int replacements = 0;
        f.Store.AfterWholeTransitionReplace = () => { if (++replacements == 2) throw new UnknownPublicationFailure(); };
        try { _ = coordinator.Pump(); } finally { f.Store.AfterWholeTransitionReplace = null; }
        byte[] actualDisk = File.ReadAllBytes(f.SaveFile);
        var saved = f.ColdBridge.ReadFile(f.SaveFile); var diskOwners = f.ColdBridge.Validate(saved);
        var liveOwners = f.ColdBridge.Validate(f.Store.State);
        check(replacements == 2 && coordinator.Faulted && coordinator.PendingFrame == 180 && coordinator.AcceptedFrame == 179 &&
            f.Store.WholeTransitionUnpublished &&
            diskOwners[owners[1].Id].Open.Sequence == original[owners[1].Id].Open.Sequence + 1 &&
            liveOwners[owners[1].Id].Open == original[owners[1].Id].Open,
            "frame_after_B_replace_retains_unaccepted_frame_and_unknown_latch");
        Reject(() => _ = coordinator.Pump(), "frame_unknown_retry_same_store_rejected", check);
        check(File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(actualDisk), "frame_unknown_retry_never_overwrites_actual_disk");
        using var reopened = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "frame-unknown-cold"), Time());
        var recovered = New(reopened); recovered.Recover(); var now = reopened.ColdBridge.Validate(reopened.Store.State);
        check(recovered.PendingFrame is null && recovered.AcceptedFrame == 180 && now.Values.All(x => !x.Current.Context.Online) &&
            owners.All(owner => now[owner.Id].Open.LastTickFrame == 180 &&
                Source(reopened.Store.State, owner.Id).Records.Count(row => row.Kind == Passive1228HostSourceKind.AcceptedClock && row.AcceptedFrame == 180) == 1) &&
            reopened.Snapshot().MatchesLiveSnapshot,
            "frame_unknown_new_process_records_restart_without_reconstructed_pending_clock");
    }
    private static void PendingMembership(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "pending-membership"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump(); time.Advance(TimeSpan.FromSeconds(10));
        int writes = 0;
        f.Store.BeforeReplace = () => { if (++writes == 2) throw new DefiniteWriteFailure(); };
        try { _ = coordinator.Pump(); } finally { f.Store.BeforeReplace = null; }
        var before = f.Snapshot();
        f.DeselectStoredOwnerStandIn(owners[1]);
        Reject(() => _ = coordinator.Pump(), "pending_frame_changed_selected_membership_rejected", check);
        check(coordinator.PendingFrame == 180 && coordinator.AcceptedFrame == 179 && OriginalUnchanged(f, before),
            "pending_frame_membership_change_does_not_skip_B_or_repeat_A");
        using var reopen = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "pending-membership-cold"), Time());
        var next = New(reopen); next.Recover(); var restarted = reopen.ColdBridge.Validate(reopen.Store.State);
        check(restarted[owners[0].Id].Open.LastTickFrame == 180 && restarted[owners[1].Id].Open.LastTickFrame == -1 &&
            restarted.Values.All(x => !x.Current.Context.Online) && next.AcceptedFrame == 180 && next.PendingFrame is null,
            "partial_new_process_discards_lost_token_keeps_only_actual_saved_A_tick");
        var bJournal = CombatTestPassive1228Journal.ReadBounded(Passive1228StoredWorld.CompactRawTokens(reopen.Store.State.Capacity1228World!.Owners[owners[1].Id].Journal.Prefix));
        check(bJournal.Entries[^1].Boundary?.Kind == PassiveBoundaryKind.Disconnect &&
            bJournal.Entries[^1].SkippedDueThroughFrame == 180 && bJournal.Entries[^1].Tick is null,
            "partial_new_process_B_unfinished_due_is_explicit_restart_skip");
    }
    private static void PumpFairness(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "pump-fairness"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump(); time.Advance(TimeSpan.FromSeconds(10));
        bool advanced = false;
        f.Store.BeforeReplace = () =>
        {
            if (advanced) return; advanced = true;
            time.Advance(TimeSpan.FromSeconds(10));
        };
        int first;
        try { first = coordinator.Pump(); } finally { f.Store.BeforeReplace = null; }
        check(advanced && first == 180 && coordinator.AcceptedFrame == 181 &&
            owners.All(owner => Source(f.Store.State, owner.Id).Records[^1].AcceptedFrame == 180),
            "pump_slow_save_cannot_extend_fixed_entry_time_frame_bound");
        int second = coordinator.Pump();
        check(second == 180 && coordinator.AcceptedFrame == 361 && coordinator.PendingFrame is null &&
            owners.All(owner => Source(f.Store.State, owner.Id).Records[^1].AcceptedFrame == 360) && f.Snapshot().MatchesLiveSnapshot,
            "pump_next_entry_continues_all_original_frames_and_next_due");
    }
    private static void LifecycleColdJoins(string root, string maps, string report, string historical, Action<bool, string> check)
    {
        using var f = HostFixture.OpenExistingCopy(root, maps, historical, Path.Combine(report, "lifecycle-cold-joins"), Time());
        var coordinator = New(f); coordinator.Recover();
        uint id = f.ColdBridge.Validate(f.Store.State).Single(x => x.Value.Closed is null).Key;
        _ = Bind(f, coordinator, id); var before = f.Snapshot();
        // Rebuild every dependent open projection from the changed SOURCE first,
        // so rejection must come from the new canonical session join, not merely
        // an old journal/window digest left behind by the negative fixture.
        void Tamper(bool reconnect, string field, string label)
        {
            var invalid = HostFixture.Clone(before.State); var owner = invalid.Capacity1228World!.Owners[id];
            var source = JsonNode.Parse(owner.Source.Prefix.GetRawText())!;
            var rows = source["Records"]!.AsArray(); int index = reconnect ? rows.Count - 1 : rows.Count - 2;
            rows[index]!["Lifecycle"]![field] = "inconsistent-fixture-session";
            owner.Source = owner.Source with { Prefix = JsonSerializer.SerializeToElement(source) };
            Capture.RebuildOpenProjection(invalid, id, f.CombatExecutor, f.Maps);
            bool exactJoinRejected = false;
            try { _ = f.ColdBridge.Validate(invalid); }
            catch (InvalidDataException error) when (error.Message == "capacity_v3_host_source_lifecycle_session_join")
            { exactJoinRejected = true; }
            check(exactJoinRejected, label);
        }
        Tamper(false, "PreviousAuthenticationSession", "recovery_cold_disconnect_previous_auth_join_rejected");
        Tamper(false, "CurrentAuthenticationSession", "recovery_cold_disconnect_current_auth_join_rejected");
        Tamper(false, "PreviousMovementSession", "recovery_cold_disconnect_previous_movement_join_rejected");
        Tamper(false, "CurrentMovementSession", "recovery_cold_disconnect_current_movement_join_rejected");
        Tamper(true, "PreviousAuthenticationSession", "binding_cold_reconnect_previous_auth_join_rejected");
        Tamper(true, "CurrentAuthenticationSession", "binding_cold_reconnect_current_auth_join_rejected");
        Tamper(true, "PreviousMovementSession", "binding_cold_reconnect_previous_movement_join_rejected");
        Tamper(true, "CurrentMovementSession", "binding_cold_reconnect_current_movement_join_rejected");
        check(OriginalUnchanged(f, before), "recovery_binding_cold_tamper_probes_never_save");
    }
    private static void SkippedCoordinatorBind(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "skipped-coordinator-bind"), Time());
        var coordinator = New(f); coordinator.Recover(); var before = f.Snapshot();
        var owner = f.SelectStoredOwnerStandIn(f.Store.State.Capacity1228World!.Owners.Keys.First());
        _ = f.BindMovement(owner);
        Reject(coordinator.Start, "binding_runtime_bound_owner_without_saved_coordinator_bind_blocks_start", check);
        check(coordinator.Phase == "Binding" && !coordinator.Faulted && OriginalUnchanged(f, before),
            "binding_skipped_coordinator_bind_does_not_create_clock_or_save");
        coordinator.Bind(owner.Caller, owner.TestIdentityStandIn); coordinator.Start();
        check(coordinator.Phase == "Running" && coordinator.Pump() == 1, "binding_missing_saved_bind_can_be_completed_before_start");
    }
    private static void PendingFinalFence(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "pending-final-fence"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump(); var before = f.Snapshot();
        var original = f.ColdBridge.Validate(f.Store.State); time.Advance(TimeSpan.FromSeconds(10)); int attempts = 0;
        f.Store.BeforeReplace = () => { if (++attempts == 2) f.DeselectStoredOwnerStandIn(owners[0]); };
        int accepted;
        try { accepted = coordinator.Pump(); } finally { f.Store.BeforeReplace = null; }
        var saved = f.Snapshot(); var now = f.ColdBridge.Validate(f.Store.State);
        check(accepted == 178 && attempts == 2 && coordinator.AcceptedFrame == 179 && coordinator.PendingFrame == 180 &&
            !coordinator.Faulted && !f.Store.WholeTransitionUnpublished,
            "pending_B_final_fence_rechecks_already_saved_A_membership");
        check(saved.MatchesLiveSnapshot && saved.State.Capacity1228World!.CommitRevision == before.State.Capacity1228World!.CommitRevision + 1 &&
            now[owners[0].Id].Open.Sequence == original[owners[0].Id].Open.Sequence + 1 && now[owners[1].Id].Open == original[owners[1].Id].Open,
            "pending_A_removed_at_B_replace_never_saves_B_or_accepts_frame");
    }
    private static void PendingSameSessionStop(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "pending-same-session-stop"), time);
        var (coordinator, owners) = StartTwo(f); _ = coordinator.Pump(); time.Advance(TimeSpan.FromSeconds(10)); int attempts = 0;
        f.Store.BeforeReplace = () => { if (++attempts == 2) throw new DefiniteWriteFailure(); };
        try { _ = coordinator.Pump(); } finally { f.Store.BeforeReplace = null; }
        var before = f.Snapshot(); var owner = owners[0]; var movement = f.MovementState(owner);
        var stopped = f.Movement.Stop(owner.Id, owner.Caller.PeerId, new AdventureStopRequest
        {
            RequestId = Nonce(), CharacterId = owner.Id, CharacterGeneration = owner.Caller.Generation,
            Session = movement.Session, Sequence = movement.LastSequence + 1,
            PolicyId = movement.PolicyId, PolicyVersion = movement.PolicyVersion
        });
        var actual = f.MovementState(owner);
        check(stopped.Accepted && actual.Session == movement.Session && actual.LastSequence == movement.LastSequence + 1 &&
            actual.Saved && !actual.Moving && OriginalUnchanged(f, before),
            "pending_original_stop_changes_actual_sequence_without_saved_source");
        Reject(() => _ = coordinator.Pump(), "pending_same_session_A_sequence_change_rejected_on_retry", check);
        check(coordinator.PendingFrame == 180 && coordinator.AcceptedFrame == 179 && OriginalUnchanged(f, before),
            "pending_same_session_stop_cannot_skip_B_or_duplicate_A");
    }

    private static void NearCapacityRecovery(string root, string maps, string report, string prior, Action<bool, string> check)
    {
        var time = Time();
        using var f = HostFixture.OpenExistingCopy(root, maps, prior, Path.Combine(report, "near-capacity-live"), time);
        var input = f.Snapshot(); var inputOwners = f.ColdBridge.Validate(input.State);
        uint[] ids = inputOwners.Keys.Order().ToArray();
        check(ids.Length == 2 && input.State.Capacity1228World!.AcceptedFrame == 18720 &&
            Source(input.State, ids[0]).Records.Count == 107 && Source(input.State, ids[1]).Records.Count == 2 &&
            inputOwners.Values.All(owner => owner.Closed is null && owner.Current.Context.Online),
            "near_capacity_actual_R5_saved_seed_is_not_claimed_R5_pass");
        var (coordinator, _) = StartTwo(f); _ = coordinator.Pump();
        HostFixtureSnapshot lastComplete = f.Snapshot();
        int completedPumps = 0;
        // A bounded observation window, not a fabricated assumption that the
        // near-limit state must occur. If no real budget failure is observed the
        // assertion below fails and the private report preserves the evidence.
        for (int attempt = 0; attempt < 24 && coordinator.PendingFrame is null && !coordinator.Faulted; attempt++)
        {
            time.Advance(TimeSpan.FromSeconds(10)); _ = coordinator.Pump();
            if (coordinator.PendingFrame is null && !coordinator.Faulted)
            {
                lastComplete = f.Snapshot(); completedPumps++;
            }
        }
        var blocked = f.Snapshot();
        byte[] actualFailedSaved = File.ReadAllBytes(f.SaveFile);
        bool unequalSavedFrontiers = ids.Select(id => Source(blocked.State, id).Records[^1].AcceptedFrame).Distinct().Count() != 1;
        File.WriteAllText(Path.Combine(report, "PRIVATE_NEAR_CAPACITY_OBSERVATION.json"), JsonSerializer.Serialize(new
        {
            prior = "actual-R5-timeout-saved-input-not-a-passed-run", completedPumps,
            coordinator.Phase, coordinator.AcceptedFrame, coordinator.PendingFrame, coordinator.Faulted, coordinator.LastFailure,
            savedBytes = blocked.Bytes.Length, savedCommit = blocked.State.Capacity1228World!.CommitRevision,
            savedFrame = blocked.State.Capacity1228World!.AcceptedFrame,
            ownerSourceCounts = ids.Select(id => Source(blocked.State, id).Records.Count).ToArray(),
            ownerSavedFrontiers = ids.Select(id => Source(blocked.State, id).Records[^1].AcceptedFrame).ToArray(),
            unequalSavedFrontiers,
            failedSavedEqualsPriorComplete = actualFailedSaved.AsSpan().SequenceEqual(lastComplete.Bytes),
            recoveryInput = "actual-on-disk-Saved-file-at-budget-refusal-including-any-legitimate-earlier-owner-commit",
            recoveryInputSha256 = Convert.ToHexString(SHA256.HashData(actualFailedSaved)).ToLowerInvariant()
        }, new JsonSerializerOptions { WriteIndented = true }));
        check(coordinator.PendingFrame is not null && !coordinator.Faulted &&
            coordinator.LastFailure.StartsWith("capacity_coordinator_all_owner_reserved_budget_not_fit_", StringComparison.Ordinal),
            "near_capacity_real_original_tick_candidate_observed_nonfit_within_bound");
        check(blocked.MatchesLiveSnapshot && !f.Store.WholeTransitionUnpublished &&
            actualFailedSaved.AsSpan().SequenceEqual(blocked.Bytes) &&
            ids.All(id => Source(blocked.State, id).Records[^1].AcceptedFrame <= blocked.State.Capacity1228World!.AcceptedFrame) &&
            ids.Max(id => Source(blocked.State, id).Records[^1].AcceptedFrame) == blocked.State.Capacity1228World!.AcceptedFrame,
            "near_capacity_budget_failure_retains_actual_saved_owner_frontiers");
        // The prior complete original buffer is comparison evidence only. The
        // recovery input below is copied directly from the ACTUAL failure-time
        // Store file, even if an earlier owner saved a legitimate partial frame.
        File.WriteAllBytes(Path.Combine(report, "PRIVATE_PRIOR_COMPLETE_ORIGINAL_BUFFER.bin"), lastComplete.Bytes);
        using var reopened = HostFixture.OpenExistingCopy(root, maps, f.SaveFile, Path.Combine(report, "near-capacity-recovery"), Time());
        var before = reopened.Snapshot(); var startup = New(reopened); bool nonfit = false; int replacements = 0;
        reopened.Store.BeforeReplace = () => replacements++;
        try { startup.Recover(); }
        catch (InvalidOperationException error) when (error.Message.StartsWith("capacity_coordinator_all_owner_reserved_budget_not_fit_", StringComparison.Ordinal))
        { nonfit = true; }
        finally { reopened.Store.BeforeReplace = null; }
        check(nonfit && startup.Phase == "Recovering" && !startup.Faulted && replacements == 0 && reopened.Store.CapacityWriteAttemptEpoch == 0,
            "near_capacity_real_restart_disconnect_nonfit_rejected_before_any_replace");
        check(OriginalUnchanged(reopened, before) && reopened.Snapshot().MatchesLiveSnapshot &&
            Digest(reopened.Store.State.Capacity1228World!.Owners) == Digest(before.State.Capacity1228World!.Owners) &&
            reopened.ColdBridge.Validate(reopened.Store.State).Values.All(owner => owner.Closed is null && owner.Current.Context.Online),
            "near_capacity_restart_failure_preserves_every_owner_and_exact_saved_bytes");
        check(File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(actualFailedSaved), "near_capacity_actual_failure_time_saved_source_remains_unchanged");
    }

}
