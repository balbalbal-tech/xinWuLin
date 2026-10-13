using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class CombatTestSkillSyncEnvelope
{
    private static readonly string[] Fields = "version requestId requestOpcode accepted saved code characterId generation skillSession revision baseRevision catalogSha256 contentSha256 baseHash count mode data".Split(' ');
    internal static bool TryReply(Packet packet, out CombatTestSkillSyncReply reply)
    {
        reply = null!;
        if (packet.Opcode is not (CombatTestSkillSyncOp.Reply or CombatTestSkillSyncOp.Changed) || packet.Payload.Length > 45740) return false;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload, new JsonDocumentOptions { MaxDepth = 4 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return false;
            var props = root.EnumerateObject().ToArray();
            if (props.Length != Fields.Length || props.Select(p => p.Name).Distinct().Count() != Fields.Length || props.Any(p => !Fields.Contains(p.Name))) return false;
            foreach (string field in new[] { "requestId", "code", "skillSession", "catalogSha256", "contentSha256", "baseHash", "mode", "data" })
                if (root.GetProperty(field).ValueKind != JsonValueKind.String) return false;
            foreach (string field in new[] { "version", "requestOpcode", "characterId", "generation", "revision", "baseRevision", "count" })
                if (root.GetProperty(field).ValueKind != JsonValueKind.Number) return false;
            if (!root.GetProperty("version").TryGetInt32(out _) || !root.GetProperty("requestOpcode").TryGetUInt16(out _) ||
                !root.GetProperty("characterId").TryGetUInt32(out _) || !root.GetProperty("generation").TryGetInt32(out _) ||
                !root.GetProperty("revision").TryGetInt64(out _) || !root.GetProperty("baseRevision").TryGetInt64(out _) || !root.GetProperty("count").TryGetInt32(out _)) return false;
            foreach (string field in new[] { "accepted", "saved" })
                if (root.GetProperty(field).ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
            var data = root.GetProperty("data");
            if (data.ValueKind != JsonValueKind.String || data.GetString()!.Length > 43692 || packet.Payload.Length - data.GetRawText().Length > 2048) return false;
            foreach (var property in props.Where(p => p.Name != "data" && p.Value.ValueKind == JsonValueKind.String))
                if (property.Value.GetString() is not {} text || text.Length > 128 || text.Any(c => c < 32 || c > 126)) return false;
            var value = packet.Json<CombatTestSkillSyncReply>();
            if (value.Version != 1 || value.RequestOpcode != CombatTestSkillSyncOp.Query || value.Count < 0 || value.Count > CombatTestSkillSyncCodec.MaximumCount || value.Data is null ||
                value.RequestId is null || (packet.Opcode == CombatTestSkillSyncOp.Reply ? !Hex(value.RequestId,32) : value.RequestId.Length != 0) ||
                value.Revision < 0 || value.BaseRevision < 0) return false;
            reply = value; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or ArgumentException) { return false; }
    }
    private static bool Hex(string value, int size) => value.Length == size && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
