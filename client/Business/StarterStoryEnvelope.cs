using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW wire boundary. The source data are displayed, never evaluated as
// client instructions. Exact envelopes reject duplicate/unknown/missing fields.
internal static class StarterStoryEnvelope
{
    internal const string Catalog = "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    internal const string CityCatalog = "97f3b65ebf106d53e49a74495527fed4d8b5ffc8b1cfd733a6bf6b9b4ef07085";
    internal const string FemaleCityCatalog = "d5db7cc602d0a8b32064a8cc3470ec65b14871fc20d444e177944f54bb776941";
    private static readonly int[] FemaleCityTasks = [261,262,263,265,267,268,269,270,271,272];
    private static readonly int[] CityTasks = [261,262,263,264,266,268,269,270,271,272];
    private static readonly string[] NpcKeys = ["yesou","weapons","mens-clothing","womens-clothing","accessories","medicine","general-store","city-guard","martial-teacher","restaurant","escort","storage","baixiaosheng"];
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
                Array(s.GetProperty("tasks"), TaskShape, 20) && Array(s.GetProperty("items"), i => AdventureEnvelope.Object(i, "instanceId", "generation", "genre", "detail", "particular", "name", "quantity", "bagCell", "equipmentSlot", "weight", "requiredLevel", "sourceCatalogSha256"), 120))) return false;
            if (!Optional(root.GetProperty("menu"), m => AdventureEnvelope.Object(m, "session", "characterId", "generation", "revision", "npcKey", "npcName", "sourceSpawnId", "sourceEntryId", "expiresUnixMs", "tasks") && Array(m.GetProperty("tasks"), TaskShape, 20))) return false;
            if (!Optional(root.GetProperty("inventoryContext"), c => AdventureEnvelope.Object(c, "session", "characterId", "generation", "revision", "expiresUnixMs"))) return false;
            if (!Array(root.GetProperty("effects"), e => AdventureEnvelope.Object(e, "kind", "sourceId", "before", "after", "detail"), 32)) return false;
            var parsed = packet.Json<StarterStoryReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 || parsed.Effects is null ||
                parsed.RequestOpcode is not (>= StarterStoryOp.StateRequest and <= StarterStoryOp.Close) and not (StarterStoryOp.TeacherOther or StarterStoryOp.TeamCreate or StarterStoryOp.TeamDisband or StarterStoryOp.UseHeadgear) and not StarterStoryOp.Changed ||
                !SwitchValid(parsed) ||
                parsed.Accepted && (!parsed.Enabled || parsed.State is null) || !parsed.Accepted && parsed.Effects.Count != 0 || parsed.WasReplay && parsed.Effects.Count != 0) return false;
            if (parsed.State is { } s && !StateValid(s)) return false;
            if (parsed.Menu is { } m && (parsed.State is not { } owner || !SameOwner(owner, m.CharacterId, m.Generation, m.Revision) || !Token(m.Session) || m.ExpiresUnixMs <= 0 || !TasksValid(m.Tasks) || !TaskSetForCatalog(m.Tasks,owner.SourceCatalogSha256,owner.StarterTraining is not null,owner.StarterTown is not null,owner.NoviceHunting is not null) || m.Tasks.Count != owner.Tasks.Count || owner.SourceCatalogSha256 == Catalog && m.NpcKey is not ("yesou" or "weapons") || !MenuNpcValid(m) || owner.SourceCatalogSha256 == FemaleCityCatalog && m.NpcKey == "mens-clothing" || owner.SourceCatalogSha256 != FemaleCityCatalog && m.NpcKey == "womens-clothing")) return false;
            if (parsed.InventoryContext is { } inventory && (parsed.State is not { } inventoryOwner || !SameOwner(inventoryOwner, inventory.CharacterId, inventory.Generation, inventory.Revision) || !Token(inventory.Session) || inventory.ExpiresUnixMs <= 0 || inventory.Session == parsed.Menu?.Session)) return false;
            if (parsed.Effects.Any(e => e is null || string.IsNullOrEmpty(e.Kind) || e.Kind.Length > 64 || e.Detail is null || e.Detail.Length > 512)) return false;
            reply = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    private static bool StateShape(JsonElement s)
    {
        string[] basic = ["characterId","generation","revision","level","experience","cash","freeCells","currentWeight","maximumWeight","task3359","task3378","tasks","items","mainTaskNew1B","sourceCatalogSha256","policyId"];
        var keys = basic.ToList();
        if (s.TryGetProperty("mainTaskNew6B", out _)) { keys.Add("mainTaskNew6B"); keys.Add("inventoryVersion"); }
        else if (!s.TryGetProperty("sourceCatalogSha256", out var source) || source.GetString() != Catalog) return false;
        if (s.TryGetProperty("starterTraining", out var training))
        {
            keys.Add("starterTraining");
            if (!AdventureEnvelope.Object(training,"policyId","sourceCatalogSha256","adopted","killCount","requiredKills","triggerCompleted","mainTaskNew11B")) return false;
        }
        if (s.TryGetProperty("starterTown", out var town))
        {
            keys.Add("starterTown");
            if (!AdventureEnvelope.Object(town,"policyId","sourceCatalogSha256","adopted","omittedUnknownActionIds","teacherVisited","mainTaskNew16B","team") ||
                !Array(town.GetProperty("omittedUnknownActionIds"), id => id.ValueKind == JsonValueKind.Number, 2) ||
                !Optional(town.GetProperty("team"), team => AdventureEnvelope.Object(team,"teamId","policyId","leaderId","leaderGeneration","createdAtRevision","members") &&
                    Array(team.GetProperty("members"), member => AdventureEnvelope.Object(member,"characterId","generation"), 1))) return false;
        }
        if(s.TryGetProperty("noviceHunting",out var novice))
        {
            keys.Add("noviceHunting");
            var fields=new List<string>{"policyId","sourceCatalogSha256","adopted","omitted7003"};
            if(novice.TryGetProperty("heldVerifiedTailCount",out var held))
            {
                fields.Add("heldVerifiedTailCount");
                if(held.ValueKind!=JsonValueKind.Number||!held.TryGetInt32(out int count)||count is <0 or >5)return false;
            }
            if(!AdventureEnvelope.Object(novice,fields.ToArray()))return false;
        }
        if (s.TryGetProperty("quest283", out var quest283))
        {
            keys.Add("quest283");
            if (!AdventureEnvelope.Object(quest283, "policy", "sourcePrizeSha256", "characterId", "generation", "actorRevision", "playerRevision",
                "phase", "acceptanceOperationId", "acceptanceReceiptSha256", "completionOperationId", "completionReceiptSha256", "completionExperience") ||
                quest283.GetProperty("characterId").ValueKind != JsonValueKind.Number || !quest283.GetProperty("characterId").TryGetUInt32(out _) ||
                quest283.GetProperty("generation").ValueKind != JsonValueKind.Number || !quest283.GetProperty("generation").TryGetInt32(out _) ||
                new[] { "actorRevision", "playerRevision", "completionExperience" }.Any(key =>
                    quest283.GetProperty(key).ValueKind != JsonValueKind.Number || !quest283.GetProperty(key).TryGetInt64(out _))) return false;
        }
        if (s.TryGetProperty("journalRewards", out var journal))
        {
            keys.Add("journalRewards");
            if (!AdventureEnvelope.Object(journal, "characterId", "generation", "revision", "receipts") ||
                !Array(journal.GetProperty("receipts"), receipt => AdventureEnvelope.Object(receipt,
                    "taskId", "completedRevision", "experience", "cash", "items") &&
                    Array(receipt.GetProperty("items"), item => AdventureEnvelope.Object(item,
                        "instanceId", "generation", "prizeId", "name", "quantity"), 1), 17)) return false;
        }
        if(s.TryGetProperty("continuationJournal",out var continuation))
        {
            keys.Add("continuationJournal");
            if(!AdventureEnvelope.Object(continuation,"version","characterId","generation","revision","rows")||
                !Array(continuation.GetProperty("rows"),r=>AdventureEnvelope.Object(r,"taskId","acceptedRevision","acceptanceSha256","phase","completedRevision","completionSha256","experience"),4))return false;
        }
        return AdventureEnvelope.Object(s, keys.ToArray());
    }
    private static bool SwitchValid(StarterStoryReply reply)
    {
        if (!reply.Enabled) return reply.SwitchPolicy == "original-switch-unknown";
        if (reply.SwitchPolicy is not ("new-explicit-starter261-263-enable-v1" or "new-explicit-starter261-272-enable-v1" or "new-explicit-starter261-273-enable-v1" or "new-explicit-starter261-278-enable-v1" or "new-explicit-starter261-282-enable-v1")) return false;
        return reply.State is not { } s ||
            (s.StarterTown is not null) == (reply.SwitchPolicy is "new-explicit-starter261-278-enable-v1" or "new-explicit-starter261-282-enable-v1") &&
            (s.StarterTraining is not null) == (reply.SwitchPolicy is "new-explicit-starter261-273-enable-v1" or "new-explicit-starter261-278-enable-v1" or "new-explicit-starter261-282-enable-v1") &&
            (s.SourceCatalogSha256 is CityCatalog or FemaleCityCatalog) == (reply.SwitchPolicy != "new-explicit-starter261-263-enable-v1");
    }
    private static bool SourceStateValid(StarterStoryState s)
    {
        if (s.SourceCatalogSha256 == Catalog) return s.PolicyId == "new-original-starter261-263-atomic-v1" &&
            s.Tasks is { Count: 3 } && s.MainTaskNew6B == 0 && s.InventoryVersion == 1;
        if (!(s.SourceCatalogSha256 == CityCatalog && s.PolicyId == "new-original-citytour264-272-unopened-rewards-v1" ||
            s.SourceCatalogSha256 == FemaleCityCatalog && s.PolicyId == "new-original-female-citytour265-272-unopened-rewards-v2") || s.Tasks is null || s.Tasks.Count != (s.NoviceHunting is not null ? 20 : s.StarterTown is not null ? 16 : s.StarterTraining is null ? 10 : 11) ||
            s.MainTaskNew6B is not (0 or 1)) return false;
        bool adopted = s.Tasks.Any(t => t is not null && t.TaskId >= 264 && (t.Accepted || t.Completed));
        return s.InventoryVersion == (adopted ? 2 : 1) && s.MainTaskNew6B ==
            (s.Tasks.Any(t => t is { TaskId: 268 } && (t.Accepted || t.Completed)) ? 1 : 0);
    }
    private static bool MenuNpcValid(StarterStoryMenu m) => (m.NpcKey, m.NpcName, m.SourceSpawnId, m.SourceEntryId) is
        ("yesou", "野叟", 24849, 1116) or ("weapons", "武器店老板", 24834, 1438) or
        ("mens-clothing", "男装店老板", 24831, 1441) or ("womens-clothing", "女装店老板", 24878, 1442) or ("accessories", "饰品店老板", 24855, 1443) or
        ("medicine", "药店老板", 24884, 1439) or ("general-store", "杂货店老板", 24879, 1440) or
        ("city-guard", "城门卫兵", 24854, 1484) or ("martial-teacher", "武师", 24843, 1152) or ("restaurant", "酒楼老板", 24869, 1466) or ("escort", "镖师", 24873, 1462) or ("storage", "物品保管人", 24881, 2318) or (OrdinaryStorageNpcIdentity.NorthKey, OrdinaryStorageNpcIdentity.NorthName, OrdinaryStorageNpcIdentity.NorthSpawnId, OrdinaryStorageNpcIdentity.NorthEntryId) or (OrdinaryStorageNpcIdentity.EastKey, OrdinaryStorageNpcIdentity.EastName, OrdinaryStorageNpcIdentity.EastSpawnId, OrdinaryStorageNpcIdentity.EastEntryId) or ("baixiaosheng","百晓生",24870,1467);
    private static bool SameOwner(StarterStoryState state, uint id, int generation, long revision) => state.CharacterId == id && state.Generation == generation && state.Revision == revision;
    internal static bool MatchesPlayerBranch(StarterStoryState state, AdventurePlayerSummary? player) =>
        AdventureEnvelope.PlayerValid(player) && player!.CharacterId == state.CharacterId && player.CharacterGeneration == state.Generation &&
        (state.SourceCatalogSha256 == Catalog || player.Gender == "male" && state.SourceCatalogSha256 == CityCatalog ||
            player.Gender == "female" && state.SourceCatalogSha256 == FemaleCityCatalog);
    internal static bool StateValid(StarterStoryState s) => s.CharacterId > 0 && s.Generation > 0 && s.Revision > 0 && s.Level > 0 && s.Experience >= 0 && s.Cash >= 0 &&
        s.FreeCells is >= 0 and <= 120 && s.CurrentWeight >= 0 && s.MaximumWeight >= s.CurrentWeight && s.Task3359 >= 0 && s.Task3359 <= (s.Quest283 is not null ? 21 : s.NoviceHunting is not null ? 20 : s.StarterTown is not null ? 16 : s.StarterTraining is not null ? 11 : s.SourceCatalogSha256 is CityCatalog or FemaleCityCatalog ? 10 : 3) && s.Task3378 is >= int.MinValue and <= int.MaxValue &&
        s.MainTaskNew1B is 0 or 1 && SourceStateValid(s) && TasksValid(s.Tasks) && TaskJournalReceiptRules.Valid(s) && OrdinaryContinuationJournalRules.Valid(s) && TrainingStoryValid(s) && TownStoryValid(s) && NoviceStoryValid(s) && TaskSetForCatalog(s.Tasks,s.SourceCatalogSha256,s.StarterTraining is not null,s.StarterTown is not null,s.NoviceHunting is not null) && s.Items is not null && s.Items.Count <= 120 &&
        s.Items.Select(i => i?.InstanceId).Distinct().Count() == s.Items.Count && s.Items.All(i => i is not null && i.InstanceId > 0 && i.Generation > 0 && i.Quantity > 0 && i.BagCell >= -1 && i.EquipmentSlot >= 0 &&
            (i.BagCell >= 0) != (i.EquipmentSlot > 0) && !string.IsNullOrEmpty(i.Name) && i.Name.Length <= 128 && i.Weight >= 0 && i.RequiredLevel >= 0 && i.SourceCatalogSha256 is not null && ItemValid(i, s)) &&
        s.Items.Where(i => i.BagCell >= 0).Select(i => i.BagCell).Distinct().Count() == s.Items.Count(i => i.BagCell >= 0) &&
        s.Items.Where(i => i.EquipmentSlot > 0).Select(i => i.EquipmentSlot).Distinct().Count() == s.Items.Count(i => i.EquipmentSlot > 0);
    private static bool ItemValid(StarterStoryItemState i, StarterStoryState s) =>
        (i.Genre, i.Detail, i.Particular, i.Name, i.Weight, i.RequiredLevel) switch
        {
            (0, 0, 10015, "侠少护腕", 35, 1) => i.SourceCatalogSha256 == Catalog && i.Quantity == 1 && i.EquipmentSlot is 0 or 2,
            (2, 96, 1, "新手上衣包", 0, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == s.SourceCatalogSha256 && (s.SourceCatalogSha256 is CityCatalog or FemaleCityCatalog) && i.Quantity is >= 1 and <= 9999 && i.EquipmentSlot == 0,
            (0, 102, 45, "新手玉佩", 2, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == s.SourceCatalogSha256 && (s.SourceCatalogSha256 is CityCatalog or FemaleCityCatalog) && i.Quantity == 1 && i.EquipmentSlot == 0,
            (1, 0, 2, "金创散", 0, 1) => s.InventoryVersion == 2 && i.SourceCatalogSha256 == s.SourceCatalogSha256 && (s.SourceCatalogSha256 is CityCatalog or FemaleCityCatalog) && i.Quantity is >= 1 and <= 999 && i.EquipmentSlot == 0,
            (2,1,2,"兔尾",0,1) or (2,96,79,"新手头饰包",0,1) => s.NoviceHunting is not null && i.SourceCatalogSha256=="3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3" && i.Quantity==1 && i.EquipmentSlot==0,
            (1,0,1,"绷带",0,1) => i.SourceCatalogSha256=="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812" && i.Generation==1 && i.Quantity==1 && i.EquipmentSlot==0 && i.BagCell is >=0 and <64,
            (1,1,1,"窝头",0,1) => i.SourceCatalogSha256=="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812" && i.Quantity==1 && i.EquipmentSlot==0,
            // Read-only location projection. Mutation still requires the separate fresh-birth HeadgearFocus reply.
            (0,103,2,"风雨巾",5,8) => s.NoviceHunting is not null && i.SourceCatalogSha256=="d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439" && i.Quantity==1 && (i.EquipmentSlot==0 || i.EquipmentSlot==16 && i.Generation==1 && s.SourceCatalogSha256==CityCatalog),
            (0,103,38,"彩木发簪",5,8) => s.NoviceHunting is not null && i.SourceCatalogSha256=="d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439" && i.Quantity==1 && i.EquipmentSlot==0,
            _ => false
        };
    private static bool TasksValid(IReadOnlyList<StarterStoryTaskState>? tasks) => tasks is not null &&
        (tasks.Count == 3 && tasks.Select(t => t?.TaskId).Order().SequenceEqual(new int?[] {261,262,263}) ||
         tasks.Count is 10 or 11 or 16 or 20 && new[] {CityTasks, FemaleCityTasks}.Any(branch =>
            tasks.Select(t => t?.TaskId).Order().SequenceEqual((tasks.Count == 20 ? branch.Concat(Enumerable.Range(273,10)) : tasks.Count == 16 ? branch.Concat(Enumerable.Range(273,6)) : tasks.Count == 11 ? branch.Append(273) : branch).Select(id => (int?)id)))) &&
        tasks.All(t => t is not null && !string.IsNullOrEmpty(t.Name) && t.Name.Length <= 128 && NpcKeys.Contains(t.FromNpcKey) && NpcKeys.Contains(t.ToNpcKey) && TaskRouteValid(t) &&
            !(t.Accepted && t.Completed) && !(t.CanAccept && (t.Accepted || t.Completed)) && !(t.CanFinish && (!t.Accepted || t.Completed || !t.ObjectiveMet)) &&
            t.AcceptCode is not null && t.FinishCode is not null && DialogValid(t.AcceptDialogue) && DialogValid(t.FinishDialogue));
    private static bool TaskSetForCatalog(IReadOnlyList<StarterStoryTaskState> tasks,string hash,bool training = false,bool town = false,bool novice=false)
    {
        IEnumerable<int> expected=hash==FemaleCityCatalog?FemaleCityTasks:hash==CityCatalog?CityTasks:new[]{261,262,263};
        if(training)expected=expected.Append(273);
        if(town)expected=expected.Concat(Enumerable.Range(274,5));
        if(novice)expected=expected.Concat(Enumerable.Range(279,4));
        return tasks.Select(t=>t?.TaskId).Order().SequenceEqual(expected.Select(i=>(int?)i));
    }
    private static bool TrainingStoryValid(StarterStoryState s)
    {
        if(s.StarterTraining is not {} training)return true;
        if(s.SourceCatalogSha256 is not (CityCatalog or FemaleCityCatalog) || training.PolicyId!="starter-training-targets-v1" ||
            training.SourceCatalogSha256!="0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7" || training.RequiredKills!=3 ||
            training.KillCount is <0 or >3 || training.TriggerCompleted!=(training.KillCount==3) || training.MainTaskNew11B!=(training.Adopted?1:0) || s.Tasks is null)return false;
        var task=s.Tasks.SingleOrDefault(t=>t is {TaskId:273});
        return task is not null && training.Adopted==(task.Accepted||task.Completed) && (!task.Completed||training.TriggerCompleted) &&
            (training.Adopted?s.Task3359>=11:s.Task3359<=10 && training.KillCount==0) && (!training.Adopted || s.Tasks.Where(t=>t.TaskId<273).All(t=>t.Completed));
    }
    private static bool TownStoryValid(StarterStoryState s)
    {
        if (s.StarterTown is not { } town) return true;
        if (s.StarterTraining is null || town.PolicyId != "new-original-starter274-278-atomic-v1" ||
            town.SourceCatalogSha256 != "86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a" ||
            town.OmittedUnknownActionIds is null || !town.OmittedUnknownActionIds.SequenceEqual(town.Adopted ? new[] {7001,7002} : System.Array.Empty<int>())) return false;
        var first = s.Tasks.SingleOrDefault(t => t.TaskId == 274); var last = s.Tasks.SingleOrDefault(t => t.TaskId == 278);
        if (first is null || last is null || town.Adopted != (first.Accepted || first.Completed) ||
            town.MainTaskNew16B != (last.Accepted || last.Completed ? 1 : 0) || first.Completed && !town.TeacherVisited ||
            s.Task3378 != (first.Accepted && town.TeacherVisited ? 1 : 0) || !town.Adopted && (town.TeacherVisited || town.Team is not null)) return false;
        return town.Team is not { } team || team.PolicyId == "new-ordinary-owned-solo-team-v1" && team.LeaderId == s.CharacterId &&
            team.LeaderGeneration == s.Generation && team.CreatedAtRevision > 0 && team.CreatedAtRevision <= s.Revision &&
            team.TeamId == $"solo:{s.CharacterId}:{s.Generation}:{team.CreatedAtRevision}" && team.Members is {Count:1} &&
            team.Members[0] is { } member && member.CharacterId == s.CharacterId && member.Generation == s.Generation;
    }
    private static bool NoviceStoryValid(StarterStoryState s)
    {
        if(s.NoviceHunting is not {} n)return true;
        var task=s.Tasks.SingleOrDefault(t=>t.TaskId==279);
        return s.StarterTown is not null && n.PolicyId=="new-novice279-282-finite-hunting-v1" && n.SourceCatalogSha256=="3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3" && task is not null && n.Adopted==(task.Accepted||task.Completed) && n.Omitted7003==task.Completed &&
            (n.HeldVerifiedTailCount is null || n.HeldVerifiedTailCount is >=0 and <=5 &&
                (n.Adopted || n.HeldVerifiedTailCount==0) &&
                (!task.Accepted || task.ObjectiveMet==(n.HeldVerifiedTailCount>=5)));
    }
    private static bool TaskRouteValid(StarterStoryTaskState t) => (t.TaskId, t.FromNpcKey, t.ToNpcKey) is
        (261, "yesou", "yesou") or (262, "yesou", "weapons") or (263, "weapons", "weapons") or
        (264, "weapons", "mens-clothing") or (266, "mens-clothing", "accessories") or
        (265, "weapons", "womens-clothing") or (267, "womens-clothing", "accessories") or
        (268, "accessories", "medicine") or (269, "medicine", "general-store") or
        (270, "general-store", "yesou") or (271, "yesou", "city-guard") or (272, "city-guard", "martial-teacher") or (273,"martial-teacher","martial-teacher") or (274,"martial-teacher","martial-teacher") or
        (275,"martial-teacher","restaurant") or (276,"restaurant","escort") or (277,"escort","yesou") or (278,"yesou","storage") or (279,"storage","storage") or (280,"storage","baixiaosheng") or (281,"baixiaosheng","yesou") or (282,"yesou","yesou");
    private static bool DialogValid(IReadOnlyList<string>? pages) => pages is not null && pages.Count <= 20 && pages.All(p => p is not null && p.Length <= 8192);
}
