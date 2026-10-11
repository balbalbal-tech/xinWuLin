using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using Jianxia2.BusinessScripts;

// DRAFT PREPARED ASSERTIONS ONLY. No SDK/build/test execution has been performed.
// These are real Host serialization, original receipt replay and concrete reserve
// provider checks. Negative v1/v2 envelopes are test-only clones of a newly created
// Host snapshot, not historical saves, migrations, live v3 gameplay or TCP proof.
internal static class CodecCases
{
    internal static void Run(HostFixture f, Action<bool, string> check)
    {
        ArgumentNullException.ThrowIfNull(f);
        ArgumentNullException.ThrowIfNull(check);
        byte[] savedBefore = BoundedFile.Read(f.SaveFile, Capacity1228ByteBudget.WholeLimit);
        string liveBefore = PreparedWholeTransition.Fingerprint(f.Store.State);
        var captured = f.Snapshot();
        var actual = captured.State;
        check(captured.MatchesLiveSnapshot && savedBefore.AsSpan().SequenceEqual(captured.Bytes), "codec_actual_saved_populated_snapshot");
        check(actual.Capacity1228World is { Owners.Count: 0 } && actual.Passive1228World is null &&
            actual.CombatTestWorld is not null && actual.CombatTestWorld.Players.Any(pair =>
                actual.Gameplay.Actors[pair.Key].Level == 60 && actual.AdventurePlayers[pair.Key].Position.Map == 100 &&
                CombatTestItemPolicy.EquippedStats(actual.AdventurePlayers[pair.Key]).WeaponType == 12 &&
                pair.Value.Learned.GetValueOrDefault(1228) == 1 && pair.Value.Receipts.Count >= 4),
            "codec_requires_real_prepared_unselected_npc_owner");

        string directory = Path.Combine(f.SaveDirectory, "codec-case-files");
        if (Directory.Exists(directory) || File.Exists(directory))
            throw new InvalidOperationException("codec_fresh_case_directory_required");
        Directory.CreateDirectory(directory);

        // Populate this v1 serializer fixture from actual player, inventory and
        // original command receipts. Only the envelope changes in this CLONE.
        var v1 = HostFixture.Clone(actual);
        v1.Capacity1228World = null;
        v1.Passive1228World = null;
        v1.Mode = BusinessStore.Mode;
        v1.Version = 1;
        BusinessStore.Validate(v1);
        byte[] originalV1 = JsonSerializer.SerializeToUtf8Bytes(v1, BusinessStore.LegacyJson);
        byte[] dispatchedV1 = JsonSerializer.SerializeToUtf8Bytes(v1, BusinessStore.Json);
        check(originalV1.AsSpan().SequenceEqual(dispatchedV1), "codec_populated_v1_original_and_dispatch_bytes_identical");
        var roundV1 = JsonSerializer.Deserialize<OnlineState>(originalV1, BusinessStore.Json)
            ?? throw new InvalidDataException("codec_v1_roundtrip_empty");
        BusinessStore.Validate(roundV1);
        check(roundV1.Version == 1 && roundV1.Mode == BusinessStore.Mode && roundV1.Capacity1228World is null && roundV1.Passive1228World is null,
            "codec_v1_roundtrip_preserves_original_envelope");
        check(originalV1.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(roundV1, BusinessStore.Json)) &&
            originalV1.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(roundV1, BusinessStore.LegacyJson)),
            "codec_populated_v1_roundtrip_bytes_identical");

        // The live file was produced by the explicit fresh v3 Store and real
        // pre-selection Command transactions, not by a handcrafted model.
        byte[] exactV3 = Capacity1228HostSnapshotCodec.EncodeExact(actual);
        check(exactV3.AsSpan().SequenceEqual(savedBefore), "codec_v3_exact_encoding_is_actual_store_file");
        var decoded = Capacity1228HostSnapshotCodec.DecodeExact(savedBefore);
        _ = f.ColdBridge.Validate(decoded);
        check(savedBefore.AsSpan().SequenceEqual(Capacity1228HostSnapshotCodec.EncodeExact(decoded)), "codec_actual_v3_decode_reencode_identical");
        var coldActual = f.ColdBridge.ReadFile(f.SaveFile);
        check(savedBefore.AsSpan().SequenceEqual(Capacity1228HostSnapshotCodec.EncodeExact(coldActual)), "codec_actual_v3_cold_readback_original_replay");
        var clone = HostFixture.Clone(actual);
        check(clone.Capacity1228World is not null && !ReferenceEquals(clone, actual) &&
            !ReferenceEquals(clone.Capacity1228World, actual.Capacity1228World) && clone.Passive1228World is null &&
            exactV3.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(clone, BusinessStore.Json)),
            "codec_actual_json_clone_retains_typed_v3_world");
        check(PreparedWholeTransition.Fingerprint(clone) == PreparedWholeTransition.Fingerprint(actual),
            "codec_original_fingerprint_retains_v3_world");
        using (var document = JsonDocument.Parse(exactV3))
            check(document.RootElement.GetProperty("Passive1228World").GetProperty("SchemaVersion").GetInt32() == 3 &&
                !document.RootElement.TryGetProperty("Capacity1228World", out _), "codec_v3_uses_exact_external_world_name");

        string reopenDirectory = Path.Combine(directory, "valid-v3-reopen");
        Directory.CreateDirectory(reopenDirectory);
        string reopenedFile = Path.Combine(reopenDirectory, "business-world.json");
        WriteFresh(reopenedFile, exactV3);
        using (var reopened = new BusinessStore(reopenDirectory, f.Worlds.Snapshot().Select(world => world.Map).ToHashSet(), f.Maps,
            combatTestEnabled: true, passive1228Enabled: false, passive1228CapacityV3: true, capacityColdBridge: f.ColdBridge))
        {
            check(reopened.State.Capacity1228World is not null && reopened.State.Version == 3 &&
                exactV3.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reopened.State, BusinessStore.Json)),
                "codec_explicit_store_reopen_retains_actual_v3_world");
        }
        check(exactV3.AsSpan().SequenceEqual(File.ReadAllBytes(reopenedFile)), "codec_successful_cold_open_did_not_rewrite_bytes");

        // A schema-valid unselected v2 envelope makes rejection specific to the
        // v3 reader boundary. It does not relabel an old fixture as new evidence.
        var v2 = HostFixture.Clone(v1);
        v2.Version = 2;
        v2.Mode = Passive1228StoredWorld.OnlineMode;
        var v2CombatWorld = v2.CombatTestWorld ?? throw new InvalidDataException("codec_v2_combat_world_missing");
        v2.Passive1228World = new() { WorldId = v2CombatWorld.WorldId, CreatedUnixMs = v2CombatWorld.CreatedUnixMs };
        BusinessStore.Validate(v2);
        byte[] validV2 = JsonSerializer.SerializeToUtf8Bytes(v2, BusinessStore.Json);
        using (var document = JsonDocument.Parse(validV2)) Passive1228StoredWorld.ValidateRawSnapshot(document.RootElement);
        check(validV2.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(v2, BusinessStore.LegacyJson)),
            "codec_existing_v2_serializer_branch_unchanged");

        RejectBytes(originalV1, "v1", f, directory, check);
        RejectBytes(validV2, "v2", f, directory, check);
        RejectBytes(Change(exactV3, root => { root["Version"] = 1; root["Mode"] = BusinessStore.Mode; }),
            "mixed_v1_root_v3_world", f, directory, check);
        RejectBytes(Change(validV2, root => { root["Version"] = 3; root["Mode"] = CapacityMeasuredTicket.RuntimeMode; }),
            "mixed_v3_root_v2_world", f, directory, check);
        RejectBytes(Change(exactV3, root => root["Capacity1228World"] = root["Passive1228World"]!.DeepClone()),
            "mixed_private_clr_world_field", f, directory, check);
        RejectBytes(Change(exactV3, root => root["FutureUnrecognizedSlot"] = 1), "unknown_root_field", f, directory, check);
        RejectBytes(Change(exactV3, root => root["Passive1228World"]!.AsObject()["FutureUnrecognizedSlot"] = 1),
            "unknown_world_field", f, directory, check);
        RejectBytes(DuplicateRootVersion(exactV3, escaped: false), "duplicate_root_version", f, directory, check);
        RejectBytes(DuplicateRootVersion(exactV3, escaped: true), "duplicate_escaped_root_version", f, directory, check);

        // Legal trailing JSON whitespace changes only actual buffer occupancy.
        // No invented huge source field or guessed model headroom is involved.
        int overLimit = checked(Capacity1228ByteBudget.WholeLimit + 1);
        if (exactV3.Length >= overLimit) throw new InvalidOperationException("codec_small_valid_snapshot_required");
        var padded = new byte[overLimit];
        exactV3.CopyTo(padded, 0);
        padded.AsSpan(exactV3.Length).Fill((byte)' ');
        check(Capacity1228HostSnapshotCodec.EncodeExact(Capacity1228HostSnapshotCodec.DecodeExact(padded, privateCandidate: true))
            .AsSpan().SequenceEqual(exactV3), "codec_4mib_plus_one_padding_preserves_actual_model");
        RejectBytes(padded, "4mib_plus_one_persisted_reader", f, directory, check);
        Reject(() => _ = CapacityMeasuredTicket.Capture(padded, new Capacity1228HostLegacyReservations()),
            "codec_persisted_capture_rejects_raw_4mib_plus_one", check);
        Reject(() => _ = CapacityMeasuredTicket.CaptureCandidate(padded, new Capacity1228HostLegacyReservations()),
            "codec_candidate_requires_explicit_private_provider", check);
        var saved = CapacityMeasuredTicket.Capture(exactV3, new Capacity1228HostLegacyReservations());
        var candidate = CapacityMeasuredTicket.CaptureCandidate(padded, new Capacity1228HostLegacyReservations(privateCandidate: true));
        check(saved.Protected && saved.WholeBytes == exactV3.Length, "codec_actual_saved_capture_is_protected");
        check(candidate.WholeBytes == overLimit && candidate.SnapshotSha256 == CapacityMeasuredTicket.Digest(padded) &&
            candidate.SnapshotSha256 != saved.SnapshotSha256 && !candidate.Protected && candidate.Reasons() == CapacityCause.WholeBytes,
            "codec_private_capture_reports_actual_raw_wholebytes");
        var global = CapacityMeasuredTicket.Evaluate(saved, candidate, exactV3, currentOwner: null);
        check(global.Kind == CapacityDecisionKind.RejectNoReservation && (global.Reasons & CapacityCause.WholeBytes) != 0,
            "codec_oversized_global_candidate_rejects_without_owner_close");
        var hostSaved = Capacity1228HostMeasured.Capture(exactV3);
        var hostCandidate = Capacity1228HostMeasured.Capture(padded, candidate: true);
        var hostDecision = Capacity1228HostMeasured.Evaluate(hostSaved, hostCandidate, exactV3, owner: null);
        check(hostCandidate.Pure.WholeBytes == overLimit && hostDecision.Kind == CapacityDecisionKind.RejectNoReservation &&
            (hostDecision.Reasons & CapacityCause.WholeBytes) != 0, "codec_concrete_host_measurement_also_rejects_oversized_global_candidate");

        check(savedBefore.AsSpan().SequenceEqual(File.ReadAllBytes(f.SaveFile)) &&
            liveBefore == PreparedWholeTransition.Fingerprint(f.Store.State), "codec_all_probes_leave_original_save_and_live_state_unchanged");
    }

    // Caller prepares this actual owner via original travel-out first. No owner,
    // travel receipt, selected source, or return obligation is synthesized here.
    internal static void RunFieldReserve(HostFixture f, HostFixtureOwner owner, Action<bool, string> check)
    {
        ArgumentNullException.ThrowIfNull(f);
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(check);
        var captured = f.Snapshot();
        var actual = captured.State;
        string before = PreparedWholeTransition.Fingerprint(f.Store.State);
        check(captured.MatchesLiveSnapshot && actual.Capacity1228World is not null && !actual.Capacity1228World.Owners.ContainsKey(owner.Id) &&
            actual.AdventurePlayers[owner.Id].Position.Map == 105 && CombatTestService.HasReturnReservation(actual, owner.Id),
            "reserve_actual_unselected_field_owner");
        var combatWorld = actual.CombatTestWorld ?? throw new InvalidDataException("reserve_combat_world_missing");
        var row = combatWorld.Players[owner.Id];
        var combat = row.Combat;
        check(combat is not null && row.Receipts.Any(receipt => receipt.Action == "travel-out" &&
            combat.Resolutions.Any(resolution => resolution.Intent.OperationId == receipt.OperationId &&
                resolution.Intent.Action == "travel-out" && resolution.Intent.TargetMap == 105)),
            "reserve_field_owner_has_original_departure_receipt_and_resolution");
        var provider = new Capacity1228HostLegacyReservations();
        var obligations = provider.ReadOtherObligations(captured.Bytes);
        var fieldItems = obligations.Items.Where(item => item.Kind == "combat-return").ToArray();
        var expectedOwners = combatWorld.Players.Keys.Where(id => CombatTestService.HasReturnReservation(actual, id)).ToHashSet();
        check(obligations.SnapshotSha256 == CapacityMeasuredTicket.Digest(captured.Bytes), "reserve_concrete_provider_binds_actual_whole_buffer");
        check(fieldItems.Count(item => item.Owner == owner.Id) == 1 &&
            fieldItems.Single(item => item.Owner == owner.Id).Bytes == 16 * 1024 &&
            CombatTestService.ReturnSnapshotReserveBytes == 16 * 1024, "reserve_unselected_field_owner_retains_original_16kib_once");
        check(fieldItems.Select(item => item.Owner).ToHashSet().SetEquals(expectedOwners) &&
            fieldItems.Length == expectedOwners.Count && fieldItems.All(item => item.Bytes == CombatTestService.ReturnSnapshotReserveBytes),
            "reserve_all_actual_field_owners_covered_once");
        check(fieldItems.Sum(item => item.Bytes) == CombatTestService.ReturnReserveBytes(actual), "reserve_aggregate_equals_original_return_function");
        check(CombatTestService.ReturnActorReserveBytes(actual) == checked(expectedOwners.Count * 512L) &&
            CombatTestService.ReturnActorGrowthBytes == 512 && OnlineSnapshotCapacity.CanAdmitActor(actual, 0),
            "reserve_original_512byte_actor_obligation_checked_separately");
        var measured = CapacityMeasuredTicket.Capture(captured.Bytes, provider);
        check(!measured.Owners.Any(item => item.Owner == owner.Id) && measured.LegacyAndHeaderReserve >= fieldItems.Sum(item => item.Bytes),
            "reserve_unselected_owner_obligation_survives_without_passive_projection");
        check(captured.Bytes.AsSpan().SequenceEqual(File.ReadAllBytes(f.SaveFile)) && before == PreparedWholeTransition.Fingerprint(f.Store.State),
            "reserve_readonly_probe_leaves_original_snapshot_unchanged");
    }

    internal static void Reject(Action action, string label, Action<bool, string> check)
    {
        bool rejected = false;
        try { action(); }
        catch (Exception error) when (error is InvalidDataException or JsonException or DecoderFallbackException) { rejected = true; }
        // Do not classify arbitrary programming errors, missing assets, I/O
        // failures or failed assertions as successful schema rejection.
        check(rejected, label);
    }

    private static void RejectBytes(byte[] raw, string name, HostFixture f, string directory, Action<bool, string> check)
    {
        byte[] inputBefore = raw.ToArray();
        byte[] actualSaveBefore = BoundedFile.Read(f.SaveFile, Capacity1228ByteBudget.WholeLimit);
        string liveBefore = PreparedWholeTransition.Fingerprint(f.Store.State);
        string path = Path.Combine(directory, name + ".json");
        WriteFresh(path, raw);
        Reject(() => _ = Capacity1228HostSnapshotCodec.DecodeExact(raw), "codec_" + name + "_strict_reader_rejected", check);
        Reject(() => _ = f.ColdBridge.ReadFile(path), "codec_" + name + "_cold_file_rejected", check);
        check(inputBefore.AsSpan().SequenceEqual(raw) && inputBefore.AsSpan().SequenceEqual(File.ReadAllBytes(path)),
            "codec_" + name + "_rejection_preserves_fixture_bytes");
        check(actualSaveBefore.AsSpan().SequenceEqual(File.ReadAllBytes(f.SaveFile)) && liveBefore == PreparedWholeTransition.Fingerprint(f.Store.State),
            "codec_" + name + "_rejection_preserves_actual_save");
    }
    private static byte[] Change(byte[] actual, Action<JsonObject> change)
    {
        var root = JsonNode.Parse(actual)?.AsObject() ?? throw new InvalidDataException("codec_negative_root_empty");
        change(root);
        return JsonSerializer.SerializeToUtf8Bytes(root, BusinessStore.Json);
    }
    private static byte[] DuplicateRootVersion(byte[] actual, bool escaped)
    {
        if (actual.Length == 0 || actual[0] != (byte)'{') throw new InvalidDataException("codec_original_root_token");
        string duplicate = escaped ? "\"\\u0056ersion\":3," : "\"Version\":3,";
        byte[] prefix = Encoding.UTF8.GetBytes("{" + duplicate);
        var result = new byte[checked(actual.Length + prefix.Length - 1)];
        prefix.CopyTo(result, 0);
        actual.AsSpan(1).CopyTo(result.AsSpan(prefix.Length));
        return result;
    }
    private static void WriteFresh(string path, byte[] bytes)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        stream.Flush(true);
    }
}
