using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW wire boundary. The source data are displayed, never evaluated as
// client instructions. Exact envelopes reject duplicate/unknown/missing fields.
internal static class StarterStoryEnvelope
{
    internal const string Catalog = "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    internal static bool Token(string? value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);
    private static bool TaskShape(JsonElement task) => AdventureEnvelope.Object(task, "taskId", "name", "fromNpcKey", "toNpcKey", "accepted", "completed", "objectiveMet", "canAccept", "canFinish", "acceptCode", "finishCode", "acceptDialogue", "finishDialogue");
    private static bool Array(JsonElement value, Func<JsonElement, bool> check, int maximum) => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() <= maximum && value.EnumerateArray().All(check);
    private static bool Optional(JsonElement value, Func<JsonElement, bool> check) => value.ValueKind == JsonValueKind.Null || check(value);
    internal static bool TryReply(Packet packet, out StarterStoryReply reply)
    {
        reply = null!;
        try
        {
            using var document = JsonDocument.Parse(packet.Payload); var root = document.RootElement;
            if (!AdventureEnvelope.Object(root, "version", "requestId", "requestOpcode", "enabled", "accepted", "saved", "wasReplay", "code", "switchPolicy", "state", "menu", "inventoryContext", "effects")) return false;
            if (!Optional(root.GetProperty("state"), s => AdventureEnvelope.Object(s, "characterId", "generation", "revision", "level", "experience", "cash", "freeCells", "currentWeight", "maximumWeight", "task3359", "task3378", "tasks", "items", "mainTaskNew1B", "sourceCatalogSha256", "policyId") &&
                Array(s.GetProperty("tasks"), TaskShape, 3) && Array(s.GetProperty("items"), i => AdventureEnvelope.Object(i, "instanceId", "generation", "genre", "detail", "particular", "name", "quantity", "bagCell", "equipmentSlot", "weight", "requiredLevel", "sourceCatalogSha256"), 120))) return false;
            if (!Optional(root.GetProperty("menu"), m => AdventureEnvelope.Object(m, "session", "characterId", "generation", "revision", "npcKey", "npcName", "sourceSpawnId", "sourceEntryId", "expiresUnixMs", "tasks") && Array(m.GetProperty("tasks"), TaskShape, 3))) return false;
            if (!Optional(root.GetProperty("inventoryContext"), c => AdventureEnvelope.Object(c, "session", "characterId", "generation", "revision", "expiresUnixMs"))) return false;
            if (!Array(root.GetProperty("effects"), e => AdventureEnvelope.Object(e, "kind", "sourceId", "before", "after", "detail"), 32)) return false;
            var parsed = packet.Json<StarterStoryReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 || parsed.Effects is null ||
                parsed.RequestOpcode is not (>= StarterStoryOp.StateRequest and <= StarterStoryOp.Close) and not StarterStoryOp.Changed ||
                parsed.SwitchPolicy != (parsed.Enabled ? "new-explicit-starter261-263-enable-v1" : "original-switch-unknown") ||
                parsed.Accepted && (!parsed.Enabled || parsed.State is null) || !parsed.Accepted && parsed.Effects.Count != 0 || parsed.WasReplay && parsed.Effects.Count != 0) return false;
            if (parsed.State is { } s && !StateValid(s)) return false;
            if (parsed.Menu is { } m && (parsed.State is not { } owner || !SameOwner(owner, m.CharacterId, m.Generation, m.Revision) || !Token(m.Session) || m.ExpiresUnixMs <= 0 || !TasksValid(m.Tasks) ||
                (m.NpcKey, m.NpcName, m.SourceSpawnId, m.SourceEntryId) is not ("yesou", "野叟", 24849, 1116) and not ("weapons", "武器店老板", 24834, 1438))) return false;
            if (parsed.InventoryContext is { } inventory && (parsed.State is not { } inventoryOwner || !SameOwner(inventoryOwner, inventory.CharacterId, inventory.Generation, inventory.Revision) || !Token(inventory.Session) || inventory.ExpiresUnixMs <= 0 || inventory.Session == parsed.Menu?.Session)) return false;
            if (parsed.Effects.Any(e => e is null || string.IsNullOrEmpty(e.Kind) || e.Kind.Length > 64 || e.Detail is null || e.Detail.Length > 512)) return false;
            reply = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    private static bool SameOwner(StarterStoryState state, uint id, int generation, long revision) => state.CharacterId == id && state.Generation == generation && state.Revision == revision;
    internal static bool StateValid(StarterStoryState s) => s.CharacterId > 0 && s.Generation > 0 && s.Revision > 0 && s.Level > 0 && s.Experience >= 0 && s.Cash >= 0 &&
        s.FreeCells is >= 0 and <= 120 && s.CurrentWeight >= 0 && s.MaximumWeight >= s.CurrentWeight && s.Task3359 is >= 0 and <= 3 && s.Task3378 is >= int.MinValue and <= int.MaxValue &&
        s.MainTaskNew1B is 0 or 1 && s.SourceCatalogSha256 == Catalog && s.PolicyId == "new-original-starter261-263-atomic-v1" && TasksValid(s.Tasks) && s.Items is not null && s.Items.Count <= 120 &&
        s.Items.Select(i => i?.InstanceId).Distinct().Count() == s.Items.Count && s.Items.All(i => i is not null && i.InstanceId > 0 && i.Generation > 0 && i.Quantity > 0 && i.BagCell >= -1 && i.EquipmentSlot >= 0 &&
            (i.BagCell >= 0) != (i.EquipmentSlot > 0) && !string.IsNullOrEmpty(i.Name) && i.Name.Length <= 128 && i.Weight >= 0 && i.RequiredLevel >= 0 && i.SourceCatalogSha256 is not null);
    private static bool TasksValid(IReadOnlyList<StarterStoryTaskState>? tasks) => tasks is { Count: 3 } && tasks.Select(t => t?.TaskId).Order().SequenceEqual(new int?[] { 261, 262, 263 }) &&
        tasks.All(t => t is not null && !string.IsNullOrEmpty(t.Name) && t.Name.Length <= 128 && t.FromNpcKey is "yesou" or "weapons" && t.ToNpcKey is "yesou" or "weapons" &&
            !(t.Accepted && t.Completed) && !(t.CanAccept && (t.Accepted || t.Completed)) && !(t.CanFinish && (!t.Accepted || t.Completed || !t.ObjectiveMet)) &&
            t.AcceptCode is not null && t.FinishCode is not null && DialogValid(t.AcceptDialogue) && DialogValid(t.FinishDialogue));
    private static bool DialogValid(IReadOnlyList<string>? pages) => pages is not null && pages.Count <= 20 && pages.All(p => p is not null && p.Length <= 8192);
}
