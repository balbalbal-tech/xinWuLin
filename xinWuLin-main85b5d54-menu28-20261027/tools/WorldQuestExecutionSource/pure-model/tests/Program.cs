using System.Collections.Immutable;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XinWuLin.NewQuest1201;

if (args.Length != 1) { Console.Error.WriteLine("Usage: QuestModel.Tests <pinned-policy.json>"); return 64; }
var policyBytes = File.ReadAllBytes(args[0]);
var policy = PinnedPolicy.Load(policyBytes);
var cases = new List<object>(); var boundarySnapshots = new List<object>(); int failed = 0;
void Check(bool ok, string message = "assertion failed") { if (!ok) throw new Exception(message); }
void Throws(Action action) { try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { return; } throw new Exception("Expected fail-closed exception"); }
void Test(string name, Action action)
{
    try { action(); cases.Add(new { name, status = "PASS" }); }
    catch (Exception e) { failed++; cases.Add(new { name, status = "FAIL", error = e.GetType().Name + ": " + e.Message }); }
}
QuestState Seed() => QuestModel.CreateFreshSeed(policy);
CharacterFixture Fixture(long xp = 0, int level = 1, int career = 1, int count = 0) => new("新侠客", level, career, 0, xp,
    Enumerable.Range(0, count).ToImmutableSortedDictionary(x => "item_" + x.ToString("D4"), _ => 1, StringComparer.Ordinal));
Request Req(QuestAction action, long revision, string id = "operation_1", long epoch = 9, long generation = 5)
{
    var npc = action == QuestAction.Accept ? policy.Publisher : policy.Verifier;
    return new() { SchemaVersion = 1, QuestId = 1201, Action = action, OperationId = id, ExpectedRevision = revision,
        MapId = 1, Epoch = epoch, Generation = generation, EntityId = npc.EntityId, SpawnId = npc.SpawnId,
        PrototypeId = npc.PrototypeId, SourceRecordSha256 = npc.SourceRecordSha256,
        ConditionIndex = action == QuestAction.Talk ? 0 : -1, DialogueGroupId = action == QuestAction.Talk ? 1201200U : 0U };
}
TrustedWorldContext World(QuestAction action) { var n = action == QuestAction.Accept ? policy.Publisher : policy.Verifier; return new(1, 9, 5, n.Position, n, Fixture().Inventory); }
ApplyResult Run(QuestState state, QuestAction action, string id) => QuestModel.Apply(policy, state, Req(action, state.Revision, id), World(action) with { Inventory = state.Genesis.Inventory });
QuestState Ready(QuestState? seed = null) { var a = Run(seed ?? Seed(), QuestAction.Accept, "accept"); Check(a.Success); var b = Run(a.State, QuestAction.Talk, "talk"); Check(b.Success); return b.State; }
QuestState Completed() { var r = Run(Ready(), QuestAction.Submit, "submit"); Check(r.Success); return r.State; }
void Reject(QuestState state, Request req, TrustedWorldContext world, Failure expected)
{
    var before = QuestModel.Serialize(state); var r = QuestModel.Apply(policy, state, req, world);
    Check(!r.Success && r.Failure == expected, $"Expected {expected}; got {r.Failure}");
    Check(ReferenceEquals(r.State, state)); Check(before.SequenceEqual(QuestModel.Serialize(state))); Check(r.Receipt is null);
}
byte[] Mutate(QuestState s, Action<JsonObject> f) { var n = JsonNode.Parse(QuestModel.Serialize(s))!.AsObject(); f(n); return Encoding.UTF8.GetBytes(n.ToJsonString()); }

Test("pinned_policy_and_original_dialogue_rows", () => { Check(Codec.Hash(policyBytes) == PinnedPolicy.RequiredSha256); Check(policy.AcceptDialogue.Length == 4 && policy.TalkDialogue.Length == 1); });
Test("policy_any_byte_change_fails_closed", () => Throws(() => PinnedPolicy.Load(policyBytes.Concat(new byte[] { 32 }).ToArray())));
Test("fresh_seed_only_explicit_fixture", () => { var s = Seed(); Check(s.Phase == QuestPhase.NotAccepted && s.Revision == 0 && s.Experience == 0); Check(s.Genesis.Name == "新侠客" && s.Genesis.Level == 1 && s.Genesis.CareerEnum == 1 && s.Genesis.Sect == 0 && s.Genesis.Inventory.Count == 0); });
Test("accept_copy_on_write", () => { var s = Seed(); var bytes = QuestModel.Serialize(s); var r = Run(s, QuestAction.Accept, "accept"); Check(r.Success && !r.WasReplay && !ReferenceEquals(r.State, s)); Check(r.State.Phase == QuestPhase.Active && r.State.Revision == 1 && r.State.Experience == 0 && r.State.Receipts.Length == 1); Check(bytes.SequenceEqual(QuestModel.Serialize(s))); });
Test("talk_exact_condition_ready_not_rewarded", () => { var s = Ready(); Check(s.Phase == QuestPhase.Ready && s.Revision == 2 && s.Experience == 0); });
Test("submit_atomic_proposal_70xp_one_receipt", () => { var before = Ready(); var r = Run(before, QuestAction.Submit, "submit"); Check(r.Success && r.State.Phase == QuestPhase.Completed && r.State.Experience == 70 && r.State.Revision == 3 && r.State.Receipts.Length == 3); Check(r.Receipt!.ExperienceDelta == 70 && r.ExpectedCheckpointSha256 == before.CheckpointSha256); Check(before.Experience == 0 && before.Phase == QuestPhase.Ready && before.Receipts.Length == 2); });
Test("no_level_up_or_inventory_mutation", () => { var s = Completed(); Check(s.Genesis.Level == 1 && s.Genesis.Inventory.Count == 0 && s.Experience == 70); });
Test("submit_exact_replay_no_double_reward", () => { var s = Completed(); var r = QuestModel.Apply(policy, s, Req(QuestAction.Submit, 2, "submit"), World(QuestAction.Submit)); Check(r.Success && r.WasReplay && ReferenceEquals(r.State, s) && r.State.Experience == 70); });
Test("old_accept_replay_never_rolls_back_completed", () => { var s = Completed(); var r = QuestModel.Apply(policy, s, Req(QuestAction.Accept, 0, "accept"), World(QuestAction.Accept)); Check(r.Success && r.WasReplay && ReferenceEquals(r.State, s) && r.State.Phase == QuestPhase.Completed); });
Test("old_talk_replay_never_rolls_back_completed", () => { var s = Completed(); var r = QuestModel.Apply(policy, s, Req(QuestAction.Talk, 1, "talk"), World(QuestAction.Talk)); Check(r.Success && r.WasReplay && ReferenceEquals(r.State, s)); });
Test("op_id_different_payload_rejected", () => { var s = Completed(); Reject(s, Req(QuestAction.Submit, 3, "submit"), World(QuestAction.Submit), Failure.ReplayConflict); });
Test("completed_new_submit_rejected", () => { var s = Completed(); Reject(s, Req(QuestAction.Submit, 3, "other"), World(QuestAction.Submit), Failure.WrongPhase); });
Test("stale_expected_revision_rejected", () => { var s = Ready(); Reject(s, Req(QuestAction.Submit, 1, "new_submit"), World(QuestAction.Submit), Failure.StaleRevision); });
Test("future_expected_revision_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 1), World(QuestAction.Accept), Failure.StaleRevision));
Test("talk_before_accept_rejected", () => Reject(Seed(), Req(QuestAction.Talk, 0), World(QuestAction.Talk), Failure.WrongPhase));
Test("submit_before_talk_rejected", () => { var s = Run(Seed(), QuestAction.Accept, "accept").State; Reject(s, Req(QuestAction.Submit, 1), World(QuestAction.Submit), Failure.WrongPhase); });
Test("double_accept_new_id_rejected", () => { var s = Run(Seed(), QuestAction.Accept, "accept").State; Reject(s, Req(QuestAction.Accept, 1), World(QuestAction.Accept), Failure.WrongPhase); });
Test("other_quest_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { QuestId = 1204 }, World(QuestAction.Accept), Failure.WrongQuest));
Test("unknown_action_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { Action = (QuestAction)99 }, World(QuestAction.Accept), Failure.InvalidRequest));
Test("zero_action_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { Action = QuestAction.Unknown }, World(QuestAction.Accept), Failure.InvalidRequest));
Test("unsupported_schema_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { SchemaVersion = 2 }, World(QuestAction.Accept), Failure.InvalidRequest));
Test("empty_operation_id_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0, ""), World(QuestAction.Accept), Failure.InvalidRequest));
Test("operation_id_whitespace_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0, "a b"), World(QuestAction.Accept), Failure.InvalidRequest));
Test("operation_id_oversize_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0, new string('a', 97)), World(QuestAction.Accept), Failure.InvalidRequest));
Test("negative_revision_rejected", () => Reject(Seed(), Req(QuestAction.Accept, -1), World(QuestAction.Accept), Failure.InvalidRequest));
Test("talk_wrong_dialogue_group_rejected", () => Reject(Ready(), Req(QuestAction.Talk, 2) with { DialogueGroupId = 1204200 }, World(QuestAction.Talk), Failure.InvalidRequest));
Test("talk_wrong_condition_index_rejected", () => Reject(Seed(), Req(QuestAction.Talk, 0) with { ConditionIndex = 1 }, World(QuestAction.Talk), Failure.InvalidRequest));
Test("accept_extra_condition_parameter_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { ConditionIndex = 0 }, World(QuestAction.Accept), Failure.InvalidRequest));
Test("wrong_entity_id_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { EntityId = 100013420 }, World(QuestAction.Accept), Failure.WrongNpc));
Test("wrong_spawn_id_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { SpawnId = 13420 }, World(QuestAction.Accept), Failure.WrongNpc));
Test("wrong_prototype_id_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { PrototypeId = 1002 }, World(QuestAction.Accept), Failure.WrongNpc));
Test("wrong_source_record_hash_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { SourceRecordSha256 = new string('0', 64) }, World(QuestAction.Accept), Failure.WrongNpc));
Test("wrong_trusted_npc_snapshot_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Npc = policy.Verifier }, Failure.WrongNpc));
Test("spoofed_npc_position_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Npc = policy.Publisher with { Position = new(0, 0, 0) } }, Failure.WrongNpc));
Test("wrong_server_map_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { MapId = 168 }, Failure.WrongWorld));
Test("wrong_request_map_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { MapId = 168 }, World(QuestAction.Accept), Failure.WrongWorld));
Test("old_epoch_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { Epoch = 8 }, World(QuestAction.Accept), Failure.StaleWorld));
Test("old_generation_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0) with { Generation = 4 }, World(QuestAction.Accept), Failure.StaleWorld));
Test("invalid_server_epoch_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Epoch = 0 }, Failure.InvalidContext));
Test("replay_with_stale_world_rejected_no_mutation", () => { var s = Completed(); Reject(s, Req(QuestAction.Accept, 0, "accept"), World(QuestAction.Accept) with { Epoch = 10 }, Failure.StaleWorld); });
Test("range_exact_1_5_allowed", () => { var w = World(QuestAction.Accept); w = w with { PlayerPosition = w.Npc.Position with { X = w.Npc.Position.X + 1.5 } }; Check(QuestModel.Apply(policy, Seed(), Req(QuestAction.Accept, 0), w).Success); });
Test("range_over_1_5_rejected", () => { var w = World(QuestAction.Accept); Reject(Seed(), Req(QuestAction.Accept, 0), w with { PlayerPosition = w.Npc.Position with { X = w.Npc.Position.X + 1.500001 } }, Failure.TooFar); });
Test("range_XZ_only_finite_Y_allowed", () => { var w = World(QuestAction.Accept) with { PlayerPosition = policy.Publisher.Position with { Y = 1000000 } }; Check(QuestModel.Apply(policy, Seed(), Req(QuestAction.Accept, 0), w).Success); });
Test("NaN_position_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { PlayerPosition = new(double.NaN, 0, 0) }, Failure.InvalidContext));
Test("infinite_position_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { PlayerPosition = new(0, double.PositiveInfinity, 0) }, Failure.InvalidContext));
Test("distance_overflow_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { PlayerPosition = new(double.MaxValue, 0, double.MaxValue) }, Failure.TooFar));
Test("level_zero_rejected", () => Reject(QuestModel.CreateIsolatedFixture(policy, Fixture(level: 0)), Req(QuestAction.Accept, 0), World(QuestAction.Accept), Failure.LevelRequirement));
Test("max_level_zero_is_unlimited_NEW_rule", () => Check(Run(QuestModel.CreateIsolatedFixture(policy, Fixture(level: int.MaxValue)), QuestAction.Accept, "accept").Success));
Test("enum2_not_equal_mask2_wrong_career_rejected", () => Reject(QuestModel.CreateIsolatedFixture(policy, Fixture(career: 2)), Req(QuestAction.Accept, 0), World(QuestAction.Accept), Failure.CareerRequirement));
Test("career31_not_shift_wrapped_rejected", () => Reject(QuestModel.CreateIsolatedFixture(policy, Fixture(career: 31)), Req(QuestAction.Accept, 0), World(QuestAction.Accept), Failure.CareerRequirement));
Test("career32_invalid_fixture_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture(career: 32))));
Test("capacity4096_accept_rejected", () => Reject(QuestModel.CreateIsolatedFixture(policy, Fixture(count: 4096)), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture(count: 4096).Inventory }, Failure.InventoryFull));
Test("capacity4095_flow_keeps_inventory_exact", () => { var s = Ready(QuestModel.CreateIsolatedFixture(policy, Fixture(count: 4095))); var r = Run(s, QuestAction.Submit, "submit"); Check(r.Success && r.State.Genesis.Inventory.Count == 4095 && r.State.Experience == 70); });
Test("capacity4097_invalid_fixture_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture(count: 4097))));
Test("nonpositive_inventory_quantity_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture() with { Inventory = Fixture().Inventory.Add("bad", 0) })));
Test("checked_long_XP_overflow_rejected_atomically", () => { var s = Ready(QuestModel.CreateIsolatedFixture(policy, Fixture(xp: long.MaxValue - 69))); Reject(s, Req(QuestAction.Submit, 2, "submit"), World(QuestAction.Submit), Failure.ExperienceOverflow); });
Test("checked_long_XP_max_allowed_without_gameplay_cap", () => { var s = Ready(QuestModel.CreateIsolatedFixture(policy, Fixture(xp: long.MaxValue - 70))); var r = Run(s, QuestAction.Submit, "submit"); Check(r.Success && r.State.Experience == long.MaxValue); });
Test("negative_XP_fixture_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture(xp: -1))));
Test("request_codec_roundtrip", () => { var r = Req(QuestAction.Accept, 0); Check(Codec.ParseRequest(Codec.SerializeRequest(r)) == r); });
Test("unknown_request_field_rejected", () => { var n = JsonNode.Parse(Codec.SerializeRequest(Req(QuestAction.Accept, 0)))!.AsObject(); n["xp"] = 999; Throws(() => Codec.ParseRequest(Encoding.UTF8.GetBytes(n.ToJsonString()))); });
Test("missing_request_revision_rejected", () => { var n = JsonNode.Parse(Codec.SerializeRequest(Req(QuestAction.Accept, 0)))!.AsObject(); n.Remove("expectedRevision"); Throws(() => Codec.ParseRequest(Encoding.UTF8.GetBytes(n.ToJsonString()))); });
Test("duplicate_request_field_rejected", () => { var text = Encoding.UTF8.GetString(Codec.SerializeRequest(Req(QuestAction.Accept, 0))); Throws(() => Codec.ParseRequest(Encoding.UTF8.GetBytes(text[..^1] + ",\"questId\":1201}"))); });
Test("numeric_unknown_enum_wire_rejected", () => { var n = JsonNode.Parse(Codec.SerializeRequest(Req(QuestAction.Accept, 0)))!.AsObject(); n["action"] = 1; Throws(() => Codec.ParseRequest(Encoding.UTF8.GetBytes(n.ToJsonString()))); });
Test("null_request_wire_rejected", () => Throws(() => Codec.ParseRequest("null"u8)));
Test("oversized_wire_rejected", () => Throws(() => Codec.ParseRequest(new byte[2 * 1024 * 1024 + 1])));
Test("all_phases_snapshot_roundtrip", () => { foreach (var s in new[] { Seed(), Run(Seed(), QuestAction.Accept, "accept").State, Ready(), Completed() }) { var restored = QuestModel.Restore(policy, QuestModel.Serialize(s), s.CheckpointSha256); Check(restored.CheckpointSha256 == s.CheckpointSha256 && QuestModel.Serialize(restored).SequenceEqual(QuestModel.Serialize(s))); } });
Test("replay_survives_snapshot_roundtrip", () => { var s = Completed(); s = QuestModel.Restore(policy, QuestModel.Serialize(s), s.CheckpointSha256); var r = QuestModel.Apply(policy, s, Req(QuestAction.Submit, 2, "submit"), World(QuestAction.Submit)); Check(r.Success && r.WasReplay && r.State.Experience == 70); });
Test("snapshot_XP_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["experience"] = 140), s.CheckpointSha256)); });
Test("snapshot_phase_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["phase"] = "ready"), s.CheckpointSha256)); });
Test("snapshot_receipt_reward_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![2]!["experienceDelta"] = 71), s.CheckpointSha256)); });
Test("snapshot_receipt_chain_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![2]!["previousReceiptSha256"] = new string('0', 64)), s.CheckpointSha256)); });
Test("snapshot_receipt_context_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![1]!["context"]!["mapId"] = 168), s.CheckpointSha256)); });
Test("snapshot_receipt_removal_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]!.AsArray().RemoveAt(2)), s.CheckpointSha256)); });
Test("snapshot_missing_nested_scalar_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["genesis"]!.AsObject().Remove("sect")), s.CheckpointSha256)); });
Test("snapshot_unknown_field_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["unrecognized"] = true), s.CheckpointSha256)); });
Test("snapshot_wrong_external_anchor_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, QuestModel.Serialize(s), Seed().CheckpointSha256)); });
Test("rollback_snapshot_rejected_against_current_anchor", () => { var s = Seed(); Throws(() => QuestModel.Restore(policy, QuestModel.Serialize(s), Completed().CheckpointSha256)); });
Test("different_valid_rehashed_history_rejected_by_anchor", () => { var other = Ready(QuestModel.CreateIsolatedFixture(policy, Fixture(xp: 100))); other = Run(other, QuestAction.Submit, "submit").State; Throws(() => QuestModel.Restore(policy, QuestModel.Serialize(other), Completed().CheckpointSha256)); });
Test("simulated_failed_persistence_leaves_current_unchanged", () => { var current = Ready(); var baseline = current; var proposal = Run(current, QuestAction.Submit, "submit"); var persisted = false; if (persisted) current = proposal.State; Check(ReferenceEquals(current, baseline) && current.Experience == 0 && current.Receipts.Length == 2); var retry = Run(current, QuestAction.Submit, "submit"); Check(retry.State.CheckpointSha256 == proposal.State.CheckpointSha256); current = retry.State; Check(current.Experience == 70 && current.Receipts.Length == 3); });
Test("CAS_conflicting_accept_proposal_rejected", () => { var current = Seed(); var a = Run(current, QuestAction.Accept, "accept_a"); var b = Run(current, QuestAction.Accept, "accept_b"); Check(a.ExpectedCheckpointSha256 == current.CheckpointSha256); current = a.State; var canCommitB = b.ExpectedCheckpointSha256 == current.CheckpointSha256; Check(!canCommitB && current.Receipts.Length == 1 && current.Receipts[0].Request.OperationId == "accept_a"); });

Test("current_context_full_inventory_blocks_legal_ready_submit", () => { var s = Ready(); var w = World(QuestAction.Submit) with { Inventory = Fixture(count: 4096).Inventory }; var beforeInventory = QuestModel.InventorySha256(w.Inventory); var originalInventoryBytes = JsonSerializer.SerializeToUtf8Bytes(w.Inventory); Reject(s, Req(QuestAction.Submit, 2, "submit"), w, Failure.InventoryFull); Check(originalInventoryBytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(w.Inventory)) && beforeInventory == QuestModel.InventorySha256(w.Inventory) && w.Inventory.Count == 4096 && s.Genesis.Inventory.Count == 0); });
Test("current_context_inventory_not_overwritten_by_seed", () => { var s = Ready(); var w = World(QuestAction.Submit) with { Inventory = Fixture(count: 12).Inventory }; var digest = QuestModel.InventorySha256(w.Inventory); var r = QuestModel.Apply(policy, s, Req(QuestAction.Submit, 2, "submit"), w); Check(r.Success && r.State.Experience == 70 && r.ExpectedInventorySha256 == digest && r.Receipt!.InventoryEntryCount == 12 && r.Receipt.InventorySha256 == digest && w.Inventory.Count == 12 && s.Genesis.Inventory.Count == 0); });
Test("current_inventory_zero_quantity_failclosed", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture().Inventory.Add("bad", 0) }, Failure.InvalidInventory));
Test("current_inventory_negative_quantity_failclosed", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture().Inventory.Add("bad", -1) }, Failure.InvalidInventory));
Test("current_inventory_invalid_key_failclosed", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture().Inventory.Add(" ", 1) }, Failure.InvalidInventory));
Test("inventory_hash_includes_quantities_not_just_count", () => { var a = Fixture().Inventory.Add("key", 1); var b = Fixture().Inventory.Add("key", 2); Check(a.Count == b.Count && QuestModel.InventorySha256(a) != QuestModel.InventorySha256(b)); });
Test("CAS_inventory_changed_between_apply_and_commit_rejected", () => { var current = Ready(); var w = World(QuestAction.Submit) with { Inventory = Fixture().Inventory.Add("item", 1) }; var proposal = QuestModel.Apply(policy, current, Req(QuestAction.Submit, 2, "submit"), w); Check(proposal.Success); var changedInventory = w.Inventory.SetItem("item", 2); var canCommit = proposal.ExpectedCheckpointSha256 == current.CheckpointSha256 && proposal.ExpectedInventorySha256 == QuestModel.InventorySha256(changedInventory); Check(!canCommit && current.Experience == 0 && current.Phase == QuestPhase.Ready); });
Test("snapshot_mixed_case_inventory_roundtrip_ordinal", () => { var s = Ready(); var inv = Fixture().Inventory.Add("z", 1).Add("A", 2).Add("a", 3).Add("Z", 4); var r = QuestModel.Apply(policy, s, Req(QuestAction.Submit, 2, "submit"), World(QuestAction.Submit) with { Inventory = inv }); Check(r.Success); var restored = QuestModel.Restore(policy, QuestModel.Serialize(r.State), r.State.CheckpointSha256); Check(restored.CheckpointSha256 == r.State.CheckpointSha256 && restored.Receipts[2].InventorySha256 == QuestModel.InventorySha256(inv)); });
Test("receipt_inventory_count_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![2]!["inventoryEntryCount"] = 1), s.CheckpointSha256)); });
Test("receipt_inventory_digest_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![2]!["inventorySha256"] = new string('0', 64)), s.CheckpointSha256)); });
Test("receipt_capacity_decision_tampering_rejected", () => { var s = Completed(); Throws(() => QuestModel.Restore(policy, Mutate(s, n => n["receipts"]![2]!["capacityDecision"] = "SKIPPED"), s.CheckpointSha256)); });

Test("configured_legacy_save_shape_not_silently_imported", () => Throws(() => QuestModel.Restore(policy, Encoding.UTF8.GetBytes("{\"Name\":\"新侠客\",\"Position\":{\"X\":0,\"Y\":0,\"Z\":0},\"Inventory\":{}}"), Seed().CheckpointSha256)));
Test("cancel_not_admitted_as_unknown_wire_action", () => { var n = JsonNode.Parse(Codec.SerializeRequest(Req(QuestAction.Accept, 0)))!.AsObject(); n["action"] = "cancel"; Throws(() => Codec.ParseRequest(Encoding.UTF8.GetBytes(n.ToJsonString()))); });
Test("Talk_fixed_group_does_not_claim_UI_completion_gate", () => { var r = Req(QuestAction.Talk, 1); Check(r.ConditionIndex == 0 && r.DialogueGroupId == 1201200); /* Authentication and actual one-time dialogue completion remain adapter obligations. */ });
Test("null_current_inventory_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = null! }, Failure.InvalidInventory));
Test("current_inventory_oversize_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture(count: 4097).Inventory }, Failure.InvalidInventory));

Test("long_ASCII_4095_keys_full_chain_restores_over_2MiB", () => {
    var inv = Enumerable.Range(0, 4095).ToImmutableSortedDictionary(i => $"k{i:D4}_" + new string('x', 122), _ => int.MaxValue, StringComparer.Ordinal);
    var seed = QuestModel.CreateIsolatedFixture(policy, Fixture() with { Inventory = inv });
    var complete = Run(Ready(seed), QuestAction.Submit, "submit").State;
    var bytes = QuestModel.Serialize(complete); Check(bytes.Length > 2 * 1024 * 1024 && bytes.Length <= Codec.MaxSnapshotBytes);
    var restored = QuestModel.Restore(policy, bytes, complete.CheckpointSha256); Check(restored.Experience == 70 && QuestModel.Serialize(restored).SequenceEqual(bytes));
    boundarySnapshots.Add(new { kind = "ASCII", entriesPerInventory = 4095, keyUtf16Units = 128, inventoryCopies = 4, bytes = bytes.Length });
});
Test("long_Unicode_surrogate_pair_4095_keys_full_chain_restores", () => {
    var tail = string.Concat(Enumerable.Repeat("界😀", 42)) + "界";
    var inv = Enumerable.Range(0, 4095).ToImmutableSortedDictionary(i => ((char)(0x4E00 + i)).ToString() + tail, _ => int.MaxValue, StringComparer.Ordinal);
    Check(inv.Keys.All(k => k.Length == 128));
    var seed = QuestModel.CreateIsolatedFixture(policy, Fixture(xp: long.MaxValue - 70) with { Name = new string('侠', 64), Inventory = inv });
    var complete = Run(Ready(seed), QuestAction.Submit, "submit").State;
    var bytes = QuestModel.Serialize(complete); Check(bytes.Length > 12 * 1024 * 1024 && bytes.Length <= Codec.MaxSnapshotBytes);
    var restored = QuestModel.Restore(policy, bytes, complete.CheckpointSha256); Check(restored.Experience == long.MaxValue && QuestModel.Serialize(restored).SequenceEqual(bytes));
    boundarySnapshots.Add(new { kind = "CJK_and_valid_surrogate_pair", entriesPerInventory = 4095, keyUtf16Units = 128, inventoryCopies = 4, bytes = bytes.Length });
});
Test("lone_high_surrogate_inventory_key_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture() with { Inventory = Fixture().Inventory.Add("x\ud800", 1) })));
Test("lone_low_surrogate_inventory_key_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture() with { Inventory = Fixture().Inventory.Add("x\udfff", 1) })));
Test("lone_surrogate_character_name_rejected", () => Throws(() => QuestModel.CreateIsolatedFixture(policy, Fixture() with { Name = "x\ud800" })));
Test("lone_surrogate_current_inventory_rejected", () => Reject(Seed(), Req(QuestAction.Accept, 0), World(QuestAction.Accept) with { Inventory = Fixture().Inventory.Add("x\ud800", 1) }, Failure.InvalidInventory));
Test("snapshot_16MiB_budget_rejects_larger_input", () => Throws(() => QuestModel.Restore(policy, new byte[Codec.MaxSnapshotBytes + 1], Seed().CheckpointSha256)));
Test("request_16KiB_budget_rejects_larger_input", () => Throws(() => Codec.ParseRequest(new byte[Codec.MaxRequestBytes + 1])));

Console.WriteLine(JsonSerializer.Serialize(new { schemaVersion = 1, status = failed == 0 ? "PASS" : "FAIL",
    total = cases.Count, passed = cases.Count - failed, failed, policySha256 = policy.Sha256,
    implementation = "pure NEW quest1201 proposal model; no Host/engine/save migration", hostIntegrated = false, dialogueCompletionAdapterImplemented = false, capabilityTokensImplemented = false, casPersistenceImplemented = false, engineStarted = false, finalHappyPathExperience = Completed().Experience, maxSnapshotBytes = Codec.MaxSnapshotBytes, maxRequestBytes = Codec.MaxRequestBytes, boundarySnapshots,
    cases }, new JsonSerializerOptions { WriteIndented = true }));
return failed == 0 ? 0 : 1;
