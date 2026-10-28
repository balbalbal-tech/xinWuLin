using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;

var checks = new HashSet<string>(StringComparer.Ordinal);
void Check(bool value, string name)
{
    if (!value || !checks.Add(name)) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS " + name);
}
void Reject(Action action, string name)
{
    try { action(); }
    catch (Exception e) when (e is InvalidDataException or JsonException)
    { Check(true, name); return; }
    throw new InvalidOperationException("Unexpected acceptance: " + name);
}
var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
byte[] Encode<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, json);
string hash = new('a', 64);
var captured = new NewKillTaskScope(1205, "test-character", 1, 1, 1, 0,
    100013421, 13421, 1003, 1, hash, -1, "");
var inspect = new NewKillTaskRequest(1, NewConfiguredKillTask.Mode, hash, 1205, 1,
    NewKillTaskOperation.Inspect, captured);
Check(NewConfiguredKillTask.DecodeRequest(Encode(inspect)) == inspect, "inspect_capture_root_roundtrip");
var owned = captured with { RootRevision = 10, RootSha256 = hash };
foreach (string action in new[] { "Accept", "Submit" })
{
    var request = inspect with { Operation = NewKillTaskOperation.Execute, Scope = owned, Action = action, Token = hash };
    Check(NewConfiguredKillTask.DecodeRequest(Encode(request)) == request, action + "_shape_roundtrip_not_authorization");
}
var cancel = inspect with { Operation = NewKillTaskOperation.Cancel, Scope = owned, CancelThroughRequestId = 1 };
Check(NewConfiguredKillTask.DecodeRequest(Encode(cancel)) == cancel, "cancel_roundtrip");
foreach (var (name, request) in new (string, NewKillTaskRequest)[]
{
    ("wrong_version", inspect with { Version = 2 }),
    ("wrong_mode", inspect with { Mode = "legacy" }),
    ("invalid_binding", inspect with { BindingIdentity = "ABC" }),
    ("zero_request", inspect with { RequestId = 0 }),
    ("undefined_operation", inspect with { Operation = (NewKillTaskOperation)99 }),
    ("cross_quest_scope", inspect with { Scope = captured with { QuestId = 1208 } }),
    ("zero_connection", inspect with { Scope = captured with { ConnectionGeneration = 0 } }),
    ("zero_epoch", inspect with { Scope = captured with { MapEpoch = 0 } }),
    ("invalid_source_hash", inspect with { Scope = captured with { SourceSha256 = "bad" } }),
    ("execute_requires_captured_root", inspect with { Operation = NewKillTaskOperation.Execute, Action = "Accept", Token = hash }),
    ("inspect_cannot_carry_token", inspect with { Token = hash }),
    ("no_credit_death_action", inspect with { Operation = NewKillTaskOperation.Execute, Scope = owned, Action = "CreditDeath", Token = hash }),
    ("no_talk_ack_action", inspect with { Operation = NewKillTaskOperation.Execute, Scope = owned, Action = "Talk", Token = hash }),
    ("cancel_cannot_cancel_future", cancel with { CancelThroughRequestId = 2 })
}) Reject(() => NewConfiguredKillTask.DecodeRequest(Encode(request)), name);
string valid = Encoding.UTF8.GetString(Encode(inspect));
Reject(() => NewConfiguredKillTask.DecodeRequest(Encoding.UTF8.GetBytes(valid.Insert(1, "\"deathId\":\"forged\","))), "unknown_death_field");
Reject(() => NewConfiguredKillTask.DecodeRequest(Encoding.UTF8.GetBytes(valid.Insert(1, "\"version\":1,"))), "duplicate_top_level");
Reject(() => NewConfiguredKillTask.DecodeRequest(Encoding.UTF8.GetBytes(valid.Replace("\"scope\":{", "\"scope\":{\"questId\":1205,"))), "duplicate_nested_scope");
Reject(() => NewConfiguredKillTask.DecodeRequest(Encoding.UTF8.GetBytes(valid.Replace("\"version\":1", "\"version\":\"1\""))), "numeric_string_not_integer");
Reject(() => NewConfiguredKillTask.DecodeRequest(Array.Empty<byte>()), "empty_request");
Reject(() => NewConfiguredKillTask.DecodeRequest(new byte[8193]), "request_over_wire_budget");
Reject(() => NewConfiguredKillTask.DecodeRequest(Encoding.UTF8.GetBytes("[]")), "request_root_not_object");
var snapshot = new NewKillTaskSnapshot(1205, "Ready", "Kill", 0, 1087, 3, 3, 70, 60, 1, 2, "");
var reply = new NewKillTaskReply(1, NewConfiguredKillTask.Mode, hash, 1205, 1, "Capability", "ready", owned,
    snapshot, new(1205, "Submit", hash, 10000));
Check(NewConfiguredKillTask.DecodeReply(Encode(reply)) == reply, "ready_submit_reply_roundtrip");
Reject(() => NewConfiguredKillTask.DecodeReply(Encode(reply with { Capability = reply.Capability! with { RemainingMilliseconds = 10001 } })), "capability_ttl_over_limit");
Reject(() => NewConfiguredKillTask.DecodeReply(Encode(reply with { Snapshot = snapshot with { CreditedCount = 2 } })), "ready_must_have_full_progress");
var complete = reply with { Status = "Committed", Capability = null, PersistenceAcknowledged = true,
    Snapshot = snapshot with { Phase = "Completed", GenericExperience = 270, RootExperience = 260, RewardReceiptId = hash } };
Check(NewConfiguredKillTask.DecodeReply(Encode(complete)) == complete, "completed_ack_reply_roundtrip");
Reject(() => NewConfiguredKillTask.DecodeReply(Encode(complete with { PersistenceAcknowledged = false })), "committed_requires_ack");
Reject(() => NewConfiguredKillTask.DecodeReply(Encode(complete with { Snapshot = complete.Snapshot! with { RewardReceiptId = "" } })), "completed_requires_reward_receipt");
Reject(() => NewConfiguredKillTask.DecodeReply(new byte[65537]), "reply_over_wire_budget");
Console.WriteLine($"PASS {checks.Count} protocol-only checks; no Store, Combat, Host, UI, source binding or authorization claim.");
