using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW wire boundary. The source data are displayed, never evaluated as
// client instructions. Exact envelopes reject duplicate/unknown/missing fields.
internal static class StarterStoryEnvelope
{
    internal const string Catalog = "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    internal const string CityCatalog = "97f3b65ebf106d53e49a74495527fed4d8b5ffc8b1cfd733a6bf6b9b4ef07085";
    private static readonly int[] CityTasks = [261,262,263,264,266,268,269,270,271,272];
    private static readonly string[] NpcKeys = ["yesou","weapons","mens-clothing","accessories","medicine","general-store","city-guard","martial-teacher"];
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
            if (!Optional(root.GetProperty("state"), s => StateShape(s) &&
                Array(s.GetProperty("tasks"), TaskShape, 10) && Array(s.GetProperty("items"), i => AdventureEnvelope.Object(i, "instanceId", "generation", "genre", "detail", "particular", "name", "quantity", "bagCell", "equipmentSlot", "weight", "requiredLevel", "sourceCatalogSha256"), 120))) return false;
            if (!Optional(root.GetProperty("menu"), m => AdventureEnvelope.Object(m, "session", "characterId", "generation", "revision", "npcKey", "npcName", "sourceSpawnId", "sourceEntryId", "expiresUnixMs", "tasks") && Array(m.GetProperty("tasks"), TaskShape, 10))) return false;
            if (!Optional(root.GetProperty("inventoryContext"), c => AdventureEnvelope.Object(c, "session", "characterId", "generation", "revision", "expiresUnixMs"))) return false;
            if (!Array(root.GetProperty("effects"), e => AdventureEnvelope.Object(e, "kind", "sourceId", "before", "after", "detail"), 32)) return false;
            var parsed = packet.Json<StarterStoryReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 || parsed.Effects is null ||
                parsed.RequestOpcode is not (>= StarterStoryOp.StateRequest and <= StarterStoryOp.Close) and not StarterStoryOp.Changed ||
                !SwitchValid(parsed) ||
                parsed.Accepted && (!parsed.Enabled || parsed.State is null) || !parsed.Accepted && parsed.Effects.Count != 0 || parsed.WasReplay && parsed.Effects.Count != 0) return false;
            if (parsed.State is { } s && !StateValid(s)) return false;
            if (parsed.Menu is { } m && (parsed.State is not { } owner || !SameOwner(owner, m.CharacterId, m.Generation, m.Revision) || !Token(m.Session) || m.ExpiresUnixMs <= 0 || !TasksValid(m.Tasks) || m.Tasks.Count != owner.Tasks.Count || owner.SourceCatalogSha256 == Catalog && m.NpcKey is not ("yesou" or "weapons") || !MenuNpcValid(m))) return false;
            if (parsed.InventoryContext is { } inventory && (parsed.State is not { } inventoryOwner || !SameOwner(inventoryOwner, inventory.CharacterId, inventory.Generation, inventory.Revision) || !Token(inventory.Session) || inventory.ExpiresUnixMs <= 0 || inventory.Session == parsed.Menu?.Session)) return false;
            if (parsed.Effects.Any(e => e is null || string.IsNullOrEmpty(e.Kind) || e.Kind.Length > 64 || e.Detail is null || e.Detail.Length > 512)) return false;
            reply = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    private static bool StateShape(JsonElement s)
    {
        bool extended = AdventureEnvelope.Object(s, "characterId", "generation", "revision", "level", "experience", "cash", "freeCells", "currentWeight", "maximumWeight", "task3359", "task3378", "tasks", "items", "mainTaskNew1B", "sourceCatalogSha256", "policyId", "mainTaskNew6B", "inventoryVersion");
        return extended || s.TryGetProperty("sourceCatalogSha256", out var hash) && hash.GetString() == Catalog &&
            AdventureEnvelope.Object(s, "characterId", "generation", "revision", "level", "experience", "cash", "freeCells", "currentWeight", "maximumWeight", "task3359", "task3378", "tasks", "items", "mainTaskNew1B", "sourceCatalogSha256", "policyId");
    }
    private static bool SwitchValid(StarterStoryReply reply) => !reply.Enabled ? reply.SwitchPolicy == "original-switch-unknown" :
        reply.SwitchPolicy is "new-explicit-starter261-263-enable-v1" or "new-explicit-starter261-272-enable-v1" &&
        (reply.State is null || (reply.State.SourceCatalogSha256 == CityCatalog) == (reply.SwitchPolicy == "new-explicit-starter261-272-enable-v1"));
    private static bool SourceStateValid(StarterStoryState s)
    {
        if (s.SourceCatalogSha256 == Catalog) return s.PolicyId == "new-original-starter261-263-atomic-v1" &&
            s.Tasks is { Count: 3 } && s.MainTaskNew6B == 0 && s.InventoryVersion == 1;
        if (s.SourceCatalogSha256 != CityCatalog || s.PolicyId != "new-original-citytour264-272-unopened-rewards-v1" || s.Tasks is not { Count: 10 } ||
            s.MainTaskNew6B is not (0 or 1)) return false;
        bool adopted = s.Tasks.Any(t => t is not null && t.TaskId >= 264 && (t.Accepted || t.Completed));
        return s.InventoryVersion == (adopted ? 2 : 1) && s.MainTaskNew6B ==
            (s.Tasks.Any(t => t is { TaskId: 268 } && (t.Accepted || t.Completed)) ? 1 : 0);
    }
    private static bool MenuNpcValid(StarterStoryMenu m) => (m.NpcKey, m.NpcName, m.SourceSpawnId, m.SourceEntryId) is
        ("yesou", "野叟", 24849, 1116) or ("weapons", "武器店老板", 24834, 1438) or
        ("mens-clothing", "男装店老板", 24831, 1441) or ("accessories", "饰品店老板", 24855, 1443) or
        ("medicine", "药店老板", 24884, 1439) or ("general-store", "杂货店老板", 24879, 1440) or
        ("city-guard", "城门卫兵", 24854, 1484) or ("martial-teacher", "武师", 24843, 1152);
    private static bool SameOwner(StarterStoryState state, uint id, int generation, long revision) => state.CharacterId == id && state.Generation == generation && state.Revision == revision;
    internal static bool StateValid(StarterStoryState s) => s.CharacterId > 0 && s.Generation > 0 && s.Revision > 0 && s.Level > 0 && s.Experience >= 0 && s.Cash >= 0 &&
        s.FreeCells is >= 0 and <= 120 && s.CurrentWeight >= 0 && s.MaximumWeight >= s.CurrentWeight && s.Task3359 >= 0 && s.Task3359 <= (s.SourceCatalogSha256 == CityCatalog ? 10 : 3) && s.Task3378 is >= int.MinValue and <= int.MaxValue &&
        s.MainTaskNew1B is 0 or 1 && SourceStateValid(s) && TasksValid(s.Tasks) && s.Items is not null && s.Items.Count <= 120 &&
        s.Items.Select(i => i?.InstanceId).Distinct().Count() == s.Items.Count && s.Items.All(i => i is not null && i.InstanceId > 0 && i.Generation > 0 && i.Quantity > 0 && i.BagCell >= -1 && i.EquipmentSlot >= 0 &&
            (i.BagCell >= 0) != (i.EquipmentSlot > 0) && !string.IsNullOrEmpty(i.Name) && i.Name.Length <= 128 && i.Weight >= 0 && i.RequiredLevel >= 0 && i.SourceCatalogSha256 is not null && ItemValid(i, s)) &&
        s.Items.Where(i => i.BagCell >= 0).Select(i => i.BagCell).Distinct().Count() == s.Items.Count(i => i.BagCell >= 0) &&
        s.Items.Where(i => i.EquipmentSlot > 0).Select(i => i.EquipmentSlot).Distinct().Count() == s.Items.Count(i => i.EquipmentSlot > 0);
    private static bool ItemValid(StarterStoryItemState i, StarterStoryState s) =>
        (i.Genre, i.Detail, i.Particular, i.Name, i.Weight, i.RequiredLevel) switch
        {
            (0, 0, 10015, "侠少护腕", 35, 1) => i.SourceCatalogSha256 == Catalog && i.Quantity == 1 && i.EquipmentSlot is 0 or 2,
            (2, 96, 1, "新手上衣包", 0, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == CityCatalog && i.Quantity is >= 1 and <= 9999 && i.EquipmentSlot == 0,
            (0, 102, 45, "新手玉佩", 2, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == CityCatalog && i.Quantity == 1 && i.EquipmentSlot == 0,
            (1, 0, 2, "金创散", 0, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == CityCatalog && i.Quantity is >= 1 and <= 999 && i.EquipmentSlot == 0,
            _ => false
        };
    private static bool TasksValid(IReadOnlyList<StarterStoryTaskState>? tasks) => tasks is not null && (tasks.Count == 3 && tasks.Select(t => t?.TaskId).Order().SequenceEqual(new int?[] { 261, 262, 263 }) ||
            tasks.Count == 10 && tasks.Select(t => t?.TaskId).Order().SequenceEqual(CityTasks.Select(i => (int?)i))) &&
        tasks.All(t => t is not null && !string.IsNullOrEmpty(t.Name) && t.Name.Length <= 128 && NpcKeys.Contains(t.FromNpcKey) && NpcKeys.Contains(t.ToNpcKey) && TaskRouteValid(t) &&
            !(t.Accepted && t.Completed) && !(t.CanAccept && (t.Accepted || t.Completed)) && !(t.CanFinish && (!t.Accepted || t.Completed || !t.ObjectiveMet)) &&
            t.AcceptCode is not null && t.FinishCode is not null && DialogValid(t.AcceptDialogue) && DialogValid(t.FinishDialogue));
    private static bool TaskRouteValid(StarterStoryTaskState t) => (t.TaskId, t.FromNpcKey, t.ToNpcKey) is
        (261, "yesou", "yesou") or (262, "yesou", "weapons") or (263, "weapons", "weapons") or
        (264, "weapons", "mens-clothing") or (266, "mens-clothing", "accessories") or
        (268, "accessories", "medicine") or (269, "medicine", "general-store") or
        (270, "general-store", "yesou") or (271, "yesou", "city-guard") or (272, "city-guard", "martial-teacher");
    private static bool DialogValid(IReadOnlyList<string>? pages) => pages is not null && pages.Count <= 20 && pages.All(p => p is not null && p.Length <= 8192);
}
