using Jianxia2.BusinessHost.SourceItems;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost.StarterStory;

// Finite source-rule implementation, not original Lua execution or original native
// API equivalence. Every source and extracted dialogue is closed by checked hashes.
internal sealed class StarterStoryCatalog
{
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string SourceSha256 = "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    internal const string ManifestSha256 = "bfb37d6cad40025f5217d1a05db81146a331ce5117211d34ed3cf51ebab7deaf";
    internal const string WeaponSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal const string ResourceRelativePath = "StarterStory/Resources";
    internal const int RewardGenre = 0, RewardDetail = 0, RewardParticular = 10015,
        RewardWeight = 35, RewardRequiredLevel = 1, RewardEquipmentSlot = 2;
    internal const string RewardName = "侠少护腕";
    // Immutable values from the pinned original row, not configurable grants or task overlays.
    internal sealed class OriginalRewardDescriptor
    {
        internal string Name { get; }
        internal int Genre { get; }
        internal int Detail { get; }
        internal int Particular { get; }
        internal int Weight { get; }
        internal int RequiredLevel { get; }
        private OriginalRewardDescriptor(string[] cells)
        {
            Name = cells[0];
            Genre = int.Parse(cells[1], CultureInfo.InvariantCulture);
            Detail = int.Parse(cells[2], CultureInfo.InvariantCulture);
            Particular = int.Parse(cells[3], CultureInfo.InvariantCulture);
            Weight = int.Parse(cells[4], CultureInfo.InvariantCulture);
            RequiredLevel = int.Parse(cells[14], CultureInfo.InvariantCulture);
            // Frozen capability boundary: reading source values must not widen admission.
            if (Name != RewardName || Genre != RewardGenre || Detail != RewardDetail ||
                Particular != RewardParticular || Weight != RewardWeight || RequiredLevel != RewardRequiredLevel)
                throw new InvalidDataException("starter_original_reward_domain");
        }
        internal static OriginalRewardDescriptor FromVerifiedWeapon(JsonElement weapon)
        {
            var row = weapon.GetProperty("rows").EnumerateArray().Single();
            if (weapon.GetProperty("path").GetString() != "settings/item/weapon.txt" || row.GetProperty("line").GetInt32() != 988)
                throw new InvalidDataException("starter_original_reward_row");
            return new(Cells(row));
        }
    }
    internal OriginalRewardDescriptor OriginalReward { get; }
    private readonly ReadOnlyDictionary<int, StarterStoryDefinition> definitions;
    internal IReadOnlyDictionary<int, StarterStoryDefinition> Definitions => definitions;
    internal SourceItemCatalog SourceItems {get;private init;}=SourceItemCatalog.Shipping;
    internal GsTaskSourceCatalog? SourceAdmission { get; private init; }
    internal Jianxia2.BusinessHost.CityTour.CityTourCatalog? CityTour { get; }
    internal Jianxia2.BusinessHost.StarterTraining.StarterTrainingCatalog? Training { get; }
    internal Jianxia2.BusinessHost.StarterTown.StarterTownCatalog? Town { get; }
    internal Jianxia2.BusinessHost.NoviceHunting.NoviceCatalog? Novice { get; private set; }
    internal StarterStoryCatalog WithNovice(string root)
    {
        if(Town is null || Novice is not null)throw new InvalidOperationException("novice_requires_town");
        var novice=Jianxia2.BusinessHost.NoviceHunting.NoviceCatalog.Load(root);
        var combined=definitions.ToDictionary(x=>x.Key,x=>x.Value);
        foreach(var task in novice.Definitions.Values)combined.Add(task.Id,task);
        return new(combined,OriginalReward,CityTour,Training,Town){Novice=novice};
    }
    private StarterStoryCatalog(Dictionary<int, StarterStoryDefinition> values, OriginalRewardDescriptor originalReward, Jianxia2.BusinessHost.CityTour.CityTourCatalog? cityTour = null, Jianxia2.BusinessHost.StarterTraining.StarterTrainingCatalog? training = null, Jianxia2.BusinessHost.StarterTown.StarterTownCatalog? town = null)
    { OriginalReward = originalReward; definitions = new(values); CityTour = cityTour; Training = training; Town = town; }
    internal StarterStoryCatalog WithCityTour(string root)
    {
        if (CityTour is not null) throw new InvalidOperationException("city_catalog_already_enabled");
        var city = Jianxia2.BusinessHost.CityTour.CityTourCatalog.Load(root, includeFemale: true);
        var combined = definitions.ToDictionary(pair => pair.Key, pair => pair.Value);
        foreach (var task in city.Definitions.Values) combined.Add(task.Story.Id, task.Story);
        return new(combined, OriginalReward, city);
    }

    internal StarterStoryCatalog WithStarterTraining(string root)
    {
        if (CityTour is null || Training is not null) throw new InvalidOperationException("starter_training_requires_city");
        var training = Jianxia2.BusinessHost.StarterTraining.StarterTrainingCatalog.Load(root);
        var combined = definitions.ToDictionary(pair => pair.Key, pair => pair.Value);
        combined.Add(training.Definition.Id, training.Definition);
        return new(combined, OriginalReward, CityTour, training);
    }

    internal StarterStoryCatalog WithStarterTown(string root)
    {
        if (Training is null || Town is not null) throw new InvalidOperationException("starter_town_requires_training");
        var town = Jianxia2.BusinessHost.StarterTown.StarterTownCatalog.Load(root);
        var combined = definitions.ToDictionary(pair => pair.Key, pair => pair.Value);
        foreach (var task in town.Definitions.Values) combined.Add(task.Id, task);
        return new(combined, OriginalReward, CityTour, Training, town);
    }

    internal static StarterStoryCatalog Load(string resourceRoot, SourceItemCatalog? sourceItems=null)
        => LoadVerified(resourceRoot, sourceItems, ordinaryMobileProfile: false);

    // Current TaskFlowVersion=0 Mobile owns the pinned first-slice contract.
    // This is a separate present-day profile, not an old-save/client reader.
    internal static StarterStoryCatalog LoadOrdinaryMobileProfile(string resourceRoot)
        => LoadVerified(resourceRoot, null, ordinaryMobileProfile: true);

    private static StarterStoryCatalog LoadVerified(string resourceRoot, SourceItemCatalog? sourceItems, bool ordinaryMobileProfile)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceRoot);
        byte[] manifest = ReadVerified(Path.Combine(resourceRoot, "manifest.json"), 3878, ManifestSha256);
        byte[] contract = ReadVerified(Path.Combine(resourceRoot, "first-slice-source-contract.json"), 13324, SourceSha256);
        using var parsedManifest = JsonDocument.Parse(manifest);
        var manifestRoot = parsedManifest.RootElement;
        if (manifestRoot.GetProperty("sourceCommit").GetString() != SourceCommit ||
            manifestRoot.GetProperty("sourceContractSha256").GetString() != SourceSha256 ||
            manifestRoot.GetProperty("originalExecuted").GetBoolean()) throw new InvalidDataException("starter_source_manifest");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var sources = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var entry in manifestRoot.GetProperty("files").EnumerateArray())
        {
            string relative = entry.GetProperty("path").GetString()!;
            byte[] raw = ReadVerified(Path.Combine(resourceRoot, "original", relative), entry.GetProperty("bytes").GetInt32(),
                entry.GetProperty("sha256").GetString()!, entry.GetProperty("gitBlob").GetString());
            // Only the five tabular inputs are decoded. Script bytes establish
            // provenance and are not executed; globalfunctions contains verified
            // GB18030 characters outside GBK, which must never be "repaired".
            sources.Add(relative, relative.EndsWith(".txt", StringComparison.Ordinal)
                ? gbk.GetString(raw).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n') : Array.Empty<string>());
        }
        if (sources.Count != 10) throw new InvalidDataException("starter_source_closure");
        using var parsed = JsonDocument.Parse(contract);
        var root = parsed.RootElement;
        if (root.GetProperty("sourceCommit").GetString() != SourceCommit) throw new InvalidDataException("starter_contract_commit");
        foreach (var (property, path) in new[] {
            ("tasks", "settings/gtask/gtask_main.txt"), ("conditions", "settings/gtask/gtask_condition.txt"),
            ("actionsAndRewards", "settings/gtask/gtask_prize.txt"), ("dialogs", "settings/gtask/gtask_dialog.txt") })
            foreach (var row in root.GetProperty(property).EnumerateArray()) VerifyRow(row, sources[path]);
        foreach (var row in root.GetProperty("weapon").GetProperty("rows").EnumerateArray())
            VerifyRow(row, sources["settings/item/weapon.txt"]);
        var originalReward = OriginalRewardDescriptor.FromVerifiedWeapon(root.GetProperty("weapon"));
        // Server-owned current deployment content; never a save/client-selected path.
        string itemRoot=Path.Combine(resourceRoot,"source-item-grants");
        if(sourceItems is null&&Directory.Exists(itemRoot))
            {
            var sidecar=new FileInfo(Path.Combine(itemRoot,"source-item-capabilities.sha256"));
            if(!sidecar.Exists||sidecar.LinkTarget is not null||sidecar.Length is <64 or >66)throw new InvalidDataException("task_item_policy_sidecar");
            sourceItems=SourceItemCatalog.LoadDirectory(itemRoot,File.ReadAllText(sidecar.FullName).Trim());
        }
        sourceItems??=SourceItemCatalog.Shipping;
        if (ordinaryMobileProfile)
        {
            // NEW configurable task content belongs exclusively to the current task schema.
            // Never silently present an ignored overlay as ordinary-profile support.
            string overlay = Path.Combine(resourceRoot, "task-content-overrides.json");
            if (File.Exists(overlay) || Directory.Exists(overlay))
                throw new InvalidDataException("mobile_starter_original_profile_overlay_unsupported");
            return CompileOrdinaryMobileProfile(root, sourceItems, originalReward);
        }
        var compiled = GsTaskSourceCatalog.Compile(sources, resourceRoot, ManifestSha256,sourceItems);
        var definitions = compiled.Admissions.Where(x => x.Definition is not null).ToDictionary(x => x.Id, x => x.Definition!);
        if (definitions.Count == 0) throw new InvalidDataException("task_catalog_no_supported_definitions");
        return new(definitions, originalReward) { SourceAdmission = compiled,SourceItems=sourceItems };
    }

    private static StarterStoryCatalog CompileOrdinaryMobileProfile(JsonElement root, SourceItemCatalog sourceItems, OriginalRewardDescriptor originalReward)
    {
        // All rows below have already passed the shared manifest, contract SHA,
        // original-file SHA/Git-blob and exact-row checks above. Keep that identity
        // distinct from the configurable full-catalog identity used by the current task schema.
        var definitions = new Dictionary<int, StarterStoryDefinition>();
        foreach (var row in root.GetProperty("tasks").EnumerateArray())
        {
            string[] cells = Cells(row);
            int id = int.Parse(cells[1], CultureInfo.InvariantCulture);
            if (id is < 261 or > 263 || cells[2] != "0" || cells[9] != "3;50" || cells[10] != "3;50" || cells[11] != "-1" || cells[12] != "-1")
                throw new InvalidDataException("starter_task_domain");
            // Bind only the already authenticated, frozen original phase cells.
            // Keep the 3;50 gate above; this is not broader configurable reserve admission.
            string[] acceptReserve = cells[9].Split(';');
            string[] finishReserve = cells[10].Split(';');
            string[] accept = Cells(root.GetProperty("dialogs").EnumerateArray().Single(d => Cells(d)[0] == cells[1] && Cells(d)[1] == "get_talk"));
            string[] finish = Cells(root.GetProperty("dialogs").EnumerateArray().Single(d => Cells(d)[0] == cells[1] && Cells(d)[1] == "finish_talk"));
            // Preserve original contiguous dialogue cells3..22 and tip cell24.
            definitions.Add(id, new(id, cells[0], cells[3], cells[4], OrdinaryNpcKey(cells[3]), OrdinaryNpcKey(cells[4]),
                Array.AsReadOnly(accept.Skip(2).Take(20).TakeWhile(s => s.Length != 0).ToArray()),
                Array.AsReadOnly(finish.Skip(2).Take(20).TakeWhile(s => s.Length != 0).ToArray()),
                accept[23], finish[23], row.GetProperty("line").GetInt32())
                {
                    SourceRuleIdentity = SourceSha256,
                    AcceptReserve = new(int.Parse(acceptReserve[0], CultureInfo.InvariantCulture), int.Parse(acceptReserve[1], CultureInfo.InvariantCulture)),
                    FinishReserve = new(int.Parse(finishReserve[0], CultureInfo.InvariantCulture), int.Parse(finishReserve[1], CultureInfo.InvariantCulture)),
                    RawAcceptDialogueRow = Array.AsReadOnly(accept), RawFinishDialogueRow = Array.AsReadOnly(finish),
                    Actions = StarterStoryActionRules.Compile(cells[7], cells[8], root.GetProperty("actionsAndRewards"), sourceItems),
                    Conditions = StarterStoryConditionRules.Compile(cells[5], cells[6], root.GetProperty("conditions"))
                });
        }
        if (definitions.Count != 3) throw new InvalidDataException("starter_task_count");
        return new(definitions, originalReward) { SourceItems = sourceItems };
    }

    private static string OrdinaryNpcKey(string name) => name switch { "野叟" => "yesou", "武器店老板" => "weapons", _ => throw new InvalidDataException("starter_npc_domain") };
    private static string[] Cells(JsonElement row) => row.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
    private static void VerifyRow(JsonElement row, string[] lines)
    {
        int index = row.GetProperty("line").GetInt32() - 1;
        if (index < 0 || index >= lines.Length || !lines[index].Split('\t').SequenceEqual(Cells(row)))
            throw new InvalidDataException("starter_source_row_mismatch");
    }
    private static byte[] ReadVerified(string path, int length, string sha256, string? gitBlob = null)
    {
        if (length is < 1 or > 1024 * 1024) throw new InvalidDataException("starter_source_budget");
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length != length) throw new InvalidDataException("starter_source_length");
        var bytes = new byte[length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha256)
            throw new InvalidDataException("starter_source_hash");
        if (gitBlob is not null)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0")); hash.AppendData(bytes);
            if (Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant() != gitBlob) throw new InvalidDataException("starter_source_git_blob");
        }
        return bytes;
    }
}
