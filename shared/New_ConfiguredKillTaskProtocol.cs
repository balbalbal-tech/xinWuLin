using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW inactive component. No packet numbers or Host handler are registered here.
// Clients may inspect a server projection or execute an opaque Accept/Submit
// capability. There is deliberately no client death/progress/page-ACK operation.
public static class NewConfiguredKillTask
{
 public const string Mode = "NEW-configured-source-kill-task-fresh-v1";
 public const int Version = 1, LifetimeMilliseconds = 10000;
 private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
 { PropertyNameCaseInsensitive = false, NumberHandling = JsonNumberHandling.Strict,
   UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 16 };
 public static NewKillTaskRequest DecodeRequest(ReadOnlyMemory<byte> input)
 { var r = Decode<NewKillTaskRequest>(input, 8192); if (!RequestShape(r)) throw Bad("request_shape"); return r; }
 public static NewKillTaskReply DecodeReply(ReadOnlyMemory<byte> input)
 { var r = Decode<NewKillTaskReply>(input, 65536); if (!ReplyShape(r)) throw Bad("reply_shape"); return r; }
 private static T Decode<T>(ReadOnlyMemory<byte> input, int maximum)
 {
  if (input.Length < 1 || input.Length > maximum) throw Bad("wire_budget");
  byte[] owned = input.ToArray(); using var document = JsonDocument.Parse(owned, new JsonDocumentOptions { MaxDepth = 16 });
  if (document.RootElement.ValueKind != JsonValueKind.Object) throw Bad("wire_object");
  Unique(document.RootElement); return JsonSerializer.Deserialize<T>(owned, Options) ?? throw Bad("wire_null");
 }
 private static void Unique(JsonElement value)
 {
  if (value.ValueKind == JsonValueKind.Object)
  { var names = new HashSet<string>(StringComparer.Ordinal); foreach (var p in value.EnumerateObject()) { if (!names.Add(p.Name)) throw Bad("duplicate"); Unique(p.Value); } }
  else if (value.ValueKind == JsonValueKind.Array) foreach (var x in value.EnumerateArray()) Unique(x);
 }
 public static bool Hex(string? s, int length) => s is not null && s.Length == length && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool ScopeShape(NewKillTaskScope? s, bool captureRoot = false) => s is not null && s.QuestId > 0 &&
  !string.IsNullOrWhiteSpace(s.CharacterId) && s.CharacterId.Length <= 128 && s.ConnectionGeneration > 0 && s.MapId > 0 &&
  s.MapEpoch > 0 && s.WorldRevision >= 0 && s.EntityId > 0 && s.SpawnId > 0 && s.PrototypeId > 0 && s.Generation > 0 && Hex(s.SourceSha256, 64) &&
  ((s.RootRevision >= 0 && Hex(s.RootSha256, 64)) || (captureRoot && s.RootRevision == -1 && s.RootSha256 == ""));
 public static bool RequestShape(NewKillTaskRequest? r)
 {
  if (r is null || r.Version != Version || r.Mode != Mode || !Hex(r.BindingIdentity, 64) || r.QuestId == 0 || r.RequestId <= 0 ||
      !Enum.IsDefined(r.Operation) || !ScopeShape(r.Scope, r.Operation == NewKillTaskOperation.Inspect) || r.Scope.QuestId != r.QuestId ||
      r.CancelThroughRequestId < 0 || r.CancelThroughRequestId > r.RequestId) return false;
  return r.Operation switch
  {
   NewKillTaskOperation.Inspect => r.Action == "" && r.Token == "" && r.CancelThroughRequestId == 0,
   NewKillTaskOperation.Execute => r.Action is "Accept" or "Submit" && Hex(r.Token, 64) && r.CancelThroughRequestId == 0,
   NewKillTaskOperation.Cancel => r.Action == "" && r.Token == "",
   _ => false
  };
 }
 public static bool SnapshotShape(NewKillTaskSnapshot? s) => s is not null && s.QuestId > 0 && s.ConditionKind == "Kill" && s.ConditionIndex == 0 &&
  s.TargetPrototypeId > 0 && s.RequiredCount is > 0 and <= 10000 && s.CreditedCount >= 0 && s.CreditedCount <= s.RequiredCount &&
  s.GenericExperience >= 0 && s.RootExperience >= 0 && s.Level >= 1 && s.Career is >= 0 and <= 22 &&
  (s.Phase switch { "NotAccepted" => s.CreditedCount == 0, "Active" => s.CreditedCount < s.RequiredCount, "Ready" or "Completed" => s.CreditedCount == s.RequiredCount, _ => false }) &&
  (s.Phase == "Completed" ? Hex(s.RewardReceiptId, 64) : s.RewardReceiptId == "");
 public static bool ReplyShape(NewKillTaskReply? r)
 {
  if (r is null || r.Version != Version || r.Mode != Mode || !Hex(r.BindingIdentity, 64) || r.QuestId == 0 || r.RequestId <= 0 ||
      r.Code is null || r.Code.Length > 160 || r.Status is not("Rejected" or "Snapshot" or "Capability" or "Committed" or "Cancelled") ||
      r.PersistenceAcknowledged != (r.Status == "Committed")) return false;
  if (r.Status == "Rejected") return r.Scope is null && r.Snapshot is null && r.Capability is null;
  if (!ScopeShape(r.Scope) || r.Scope!.QuestId != r.QuestId || !SnapshotShape(r.Snapshot) || r.Snapshot!.QuestId != r.QuestId) return false;
  if ((r.Status == "Capability") != (r.Capability is not null)) return false;
  if (r.Capability is { } c && (c.QuestId != r.QuestId || !Hex(c.Token, 64) || c.RemainingMilliseconds is <= 0 or > LifetimeMilliseconds ||
      !(c.Action == "Accept" && r.Snapshot.Phase == "NotAccepted" || c.Action == "Submit" && r.Snapshot.Phase == "Ready"))) return false;
  return true;
 }
 private static InvalidDataException Bad(string code) => new("kill_task_" + code);
}
public enum NewKillTaskOperation { Inspect, Execute, Cancel }
public sealed record NewKillTaskScope(uint QuestId, string CharacterId, long ConnectionGeneration, uint MapId, long MapEpoch, long WorldRevision,
 uint EntityId, uint SpawnId, uint PrototypeId, long Generation, string SourceSha256, long RootRevision, string RootSha256);
public sealed record NewKillTaskRequest(int Version, string Mode, string BindingIdentity, uint QuestId, long RequestId, NewKillTaskOperation Operation,
 NewKillTaskScope Scope, string Action = "", string Token = "", long CancelThroughRequestId = 0);
public sealed record NewKillTaskSnapshot(uint QuestId, string Phase, string ConditionKind, int ConditionIndex, uint TargetPrototypeId,
 int RequiredCount, int CreditedCount, long GenericExperience, long RootExperience, int Level, int Career, string RewardReceiptId);
public sealed record NewKillTaskCapability(uint QuestId, string Action, string Token, int RemainingMilliseconds);
public sealed record NewKillTaskReply(int Version, string Mode, string BindingIdentity, uint QuestId, long RequestId, string Status, string Code,
 NewKillTaskScope? Scope = null, NewKillTaskSnapshot? Snapshot = null, NewKillTaskCapability? Capability = null, bool PersistenceAcknowledged = false);
