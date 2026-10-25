using Jianxia2.BusinessHost.SourceItems;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record GsTaskSourceRow(string Table, int Line, int Id, IReadOnlyList<string> Cells, string Origin);
internal sealed record GsTaskAdmission(int Id, string Name, int SourceLine, string Origin, IReadOnlyList<string> RawCells,
    IReadOnlyList<string> Diagnostics, StarterStoryDefinition? Definition);
internal sealed record TaskNpcRole(string Name, string Key, uint SourceSpawnId, int EntryId, uint ModelId, string Model,
    uint MapId, int SourceMapId, double X, double Z, bool EnabledForMobile, string Classification);
internal sealed class TaskRuntimeBindings
{
    public int SchemaVersion { get; init; }
    public bool EquipmentLocationEnabled {get;init;}
    public bool CashRewardsEnabled {get;init;}
    // Trusted opt-in; existing binding bytes omit it and keep conjunction-only admission.
    public bool ConditionExpressionsEnabled {get;init;}
    public bool AcceptItemAvailabilityEnabled {get;init;}
    public string Classification { get; init; } = "";
    public TaskNpcRole[] NpcRoles { get; init; } = [];
}

// Full immutable raw-source inventory + whole-task admission. Parsing is NOT
// execution. Unsupported referenced semantics deny the whole task; no effect or
// condition is silently removed. Scripts are authenticated bytes, never run.
internal sealed class GsTaskSourceCatalog
{
    internal IReadOnlyDictionary<string, IReadOnlyList<GsTaskSourceRow>> Tables { get; }
    internal IReadOnlyList<GsTaskAdmission> Admissions { get; }
    internal GsTaskReferenceIndex SourceReferences { get; }
    internal GsTaskProgressSourceIndex ProgressSources { get; }
    internal IReadOnlyList<GsTaskCompletionBinding> CompletionBitmapBindings { get; }
    internal IReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>> EffectiveTables { get; }
    internal IReadOnlyList<TaskNpcRole> NpcRoles { get; }
    internal string Identity { get; }
    internal bool EquipmentLocationEnabled {get;}
    internal bool CashRewardsEnabled {get;}
    internal bool AcceptItemAvailabilityEnabled {get;}
    private GsTaskSourceCatalog(Dictionary<string, IReadOnlyList<GsTaskSourceRow>> tables, List<GsTaskAdmission> admissions,
        TaskNpcRole[] roles, string identity, Dictionary<string,List<GsTaskSourceRow>> effective, bool equipment, bool cash, GsTaskProgressSourceIndex progressSources, bool acceptItems)
    { AcceptItemAvailabilityEnabled=acceptItems;CompletionBitmapBindings=GsTaskCompletionBitmap.Project(effective["main"],Adventure.AdventureInitialPolicy.TaskIds);ProgressSources=progressSources;SourceReferences=new GsTaskReferenceIndex(tables);EquipmentLocationEnabled=equipment;CashRewardsEnabled=cash;Tables = new ReadOnlyDictionary<string, IReadOnlyList<GsTaskSourceRow>>(tables); Admissions = admissions.AsReadOnly(); NpcRoles = Array.AsReadOnly(roles); Identity = identity; EffectiveTables = new ReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>>(effective.ToDictionary(x=>x.Key,x=>(IReadOnlyList<GsTaskSourceRow>)x.Value.AsReadOnly())); }

    internal static GsTaskSourceCatalog Compile(IReadOnlyDictionary<string, string[]> sources, string resourceRoot, string sourceManifestIdentity, SourceItemCatalog? itemCatalog=null)
    {
        itemCatalog??=SourceItemCatalog.Shipping;
        var tables = new Dictionary<string, IReadOnlyList<GsTaskSourceRow>>(StringComparer.Ordinal);
        foreach (var (name, file, key) in new[] { ("main", "gtask_main.txt", 1), ("condition", "gtask_condition.txt", 0),
            ("prize", "gtask_prize.txt", 0), ("dialog", "gtask_dialog.txt", 0) })
        {
            var rows = new List<GsTaskSourceRow>();
            var lines = sources["settings/gtask/" + file];
            for (int n = 0; n < lines.Length; n++)
            {
                var cells = lines[n].Split('\t');
                if (cells.Length <= key || !Digits(cells[key]) || !int.TryParse(cells[key], NumberStyles.None, CultureInfo.InvariantCulture, out int id)) continue;
                rows.Add(new(name, n + 1, id, Array.AsReadOnly(cells), "original-gs-pinned"));
            }
            tables.Add(name, rows.AsReadOnly());
        }
        string sourceConfiguration = Path.Combine(resourceRoot, "source-task-configuration.v1.json.gz");
        if (File.Exists(sourceConfiguration)) tables = SourceTaskConfiguration.LoadFile(sourceConfiguration, tables);
        byte[] bindingBytes = ReadBounded(Path.Combine(resourceRoot, "task-runtime-bindings.json"));
        using(var bindingDoc=JsonDocument.Parse(bindingBytes))RequireUniqueProperties(bindingDoc.RootElement);
        var bindings = JsonSerializer.Deserialize<TaskRuntimeBindings>(bindingBytes, new JsonSerializerOptions { PropertyNameCaseInsensitive = true, UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow })
            ?? throw new InvalidDataException("task_bindings_missing");
        if (bindings.SchemaVersion != 2 || bindings.Classification != "NEW-reconstruction-semantic-bindings" ||
            bindings.NpcRoles is null || bindings.NpcRoles.Length is < 1 or > 32 || bindings.NpcRoles.Any(x=>x is null) || bindings.NpcRoles.Select(x => x.Name).Distinct().Count() != bindings.NpcRoles.Length ||
            bindings.NpcRoles.Select(x => x.Key).Distinct().Count() != bindings.NpcRoles.Length ||
            bindings.NpcRoles.Select(x => x.SourceSpawnId).Distinct().Count() != bindings.NpcRoles.Length ||
            bindings.NpcRoles.Any(x => string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Key) || x.Key.Length > 32 || !x.Key.All(ch=>char.IsAsciiLetterOrDigit(ch)||ch=='-'||ch=='_') || x.Name.Length>128 ||
                x.SourceSpawnId == 0 || x.EntryId <= 0 || x.ModelId == 0 || string.IsNullOrWhiteSpace(x.Model) || x.MapId == 0 || x.SourceMapId <= 0 ||
                !double.IsFinite(x.X) || !double.IsFinite(x.Z) || x.Classification != "NEW-semantic-role-not-native-GS-template"))
            throw new InvalidDataException("task_bindings_shape");
        // Optional server-owned NEW content is separate from pinned GS bytes. It
        // must label itself; its exact bytes bind the catalog and fresh world.
        string overlayPath = Path.Combine(resourceRoot, "task-content-overrides.json");
        byte[] overlay = ReadOptionalNewContent(overlayPath);
        var effective = tables.ToDictionary(x => x.Key, x => x.Value.ToList(), StringComparer.Ordinal);
        if (overlay.Length != 0) ApplyNewContent(overlay, effective);
        string identity = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sourceManifestIdentity+"\n"+itemCatalog.Identity)
            .Concat(bindingBytes).Concat(overlay).ToArray())).ToLowerInvariant();
        var conditions = Index(effective["condition"], false);
        var prizes = Index(effective["prize"], false);
        var dialogs = Index(effective["dialog"], true);
        var mains = Index(effective["main"], false);
        var admissions = new List<GsTaskAdmission>();
        foreach (var main in effective["main"])
        {
            var denied = new List<string>(); var c = main.Cells.Concat(Enumerable.Repeat("", Math.Max(0, 14-main.Cells.Count))).ToArray();
            if (main.Cells.Count is not (13 or 14)) denied.Add("main:column_count");
            if (mains[Key(main, false)].Count != 1) denied.Add("main:duplicate_id");
            if (c[2] != "0") denied.Add("main:nonzero_or_missing_task_flag_unsupported");
            if (c[11] != "-1") denied.Add("main:cancel_operation_unsupported");
            if (c[12] != "-1") denied.Add("main:skip_operation_unsupported");
            TaskSpaceReserve Reserve(string text,string phase) {
                if(text.Length==0)return new(0,0);
                string[] parts=text.Split(';');
                if(parts.Length!=2||!Digits(parts[0])||!Digits(parts[1])||!int.TryParse(parts[0],out int cells)||!int.TryParse(parts[1],out int weight)||cells>64||weight>2_000_000_000)
                {denied.Add("main:"+phase+":reserve_policy_unsupported");return new(0,0);}
                return new(cells,weight);
            }
            var acceptReserve=Reserve(c[9],"accept");var finishReserve=Reserve(c[10],"finish");
            if (c[13].Length != 0) denied.Add("main:cancel_action_unsupported");
            if (main.Id is < 1 or > 1240) denied.Add("storage:outside_original_bitmap");
            else if ((main.Id-1)/31 != 8) denied.Add("storage:current_initialized_bitmap_unsupported");
            var from = bindings.NpcRoles.SingleOrDefault(x => x.Name == c[3]);
            var to = bindings.NpcRoles.SingleOrDefault(x => x.Name == c[4]);
            if (from is null) denied.Add("npc:giver:binding_missing");
            if (to is null) denied.Add("npc:recipient:binding_missing");
            var ac = Resolve(c[5], conditions, "acceptConditions", denied, bindings.ConditionExpressionsEnabled);
            var fc = Resolve(c[6], conditions, "finishConditions", denied, bindings.ConditionExpressionsEnabled);
            var aa = Resolve(c[7], prizes, "acceptActions", denied);
            var fa = Resolve(c[8], prizes, "finishActions", denied);
            foreach (var r in ac.Concat(fc).DistinctBy(x => x.Id))
                try { StarterStoryConditionRules.Compile(r.Id.ToString(CultureInfo.InvariantCulture), "", JsonRows([r]), bindings.ConditionExpressionsEnabled, bindings.AcceptItemAvailabilityEnabled, itemCatalog); }
                catch (InvalidDataException ex) { denied.Add("condition:" + Cell(r,1) + ":" + ex.Message + ":row=" + r.Id); }
            foreach (var r in aa.Concat(fa).DistinctBy(x => x.Id))
                try { StarterStoryActionRules.Compile(r.Id.ToString(CultureInfo.InvariantCulture), "", JsonRows([r]),itemCatalog); }
                catch (InvalidDataException ex) { denied.Add("prize:" + Cell(r,1) + ":" + ex.Message + ":row=" + r.Id); }
            var dialogRows = new List<GsTaskSourceRow>();
            (IReadOnlyList<string> Talk,string Tip,IReadOnlyList<string> Raw) Dialogue(string kind)
            {
                if (!dialogs.TryGetValue(main.Id + ":" + kind, out var found)) return (Array.Empty<string>(), "", Array.Empty<string>());
                if (found.Count != 1) { denied.Add("dialog:duplicate:" + kind); return (Array.Empty<string>(), "", Array.Empty<string>()); }
                var r = found[0]; if (r.Cells.Count != 25) { denied.Add("dialog:column_count:" + kind); return (Array.Empty<string>(), "", Array.Empty<string>()); }
                dialogRows.Add(r);
                return (Array.AsReadOnly(r.Cells.Skip(2).Take(20).TakeWhile(x => x.Length != 0).ToArray()), r.Cells[23],r.Cells);
            }
            var acceptTalk = Dialogue("get_talk"); var finishTalk = Dialogue("finish_talk");
            string origin = new[]{main}.Concat(ac).Concat(fc).Concat(aa).Concat(fa).Concat(dialogRows).Any(x=>x.Origin!="original-gs-pinned")
                ? "NEW-reconstruction-content-not-original-GS" : "original-gs-pinned";
            StarterStoryDefinition? definition = null;
            if (denied.Count == 0)
            try { definition = new(main.Id, c[0], c[3], c[4], from!.Key, to!.Key, acceptTalk.Talk, finishTalk.Talk,
                    acceptTalk.Tip, finishTalk.Tip, main.Line) { SourceRuleIdentity = identity, SourceOrigin=origin,
                    RawAcceptDialogueRow=acceptTalk.Raw,RawFinishDialogueRow=finishTalk.Raw,AcceptReserve=acceptReserve,FinishReserve=finishReserve,
                    Actions = StarterStoryActionRules.Compile(c[7], c[8], JsonRows(aa.Concat(fa).DistinctBy(x=>x.Id)),itemCatalog),
                    Conditions = StarterStoryConditionRules.Compile(c[5], c[6], JsonRows(ac.Concat(fc).DistinctBy(x=>x.Id)),bindings.ConditionExpressionsEnabled,bindings.AcceptItemAvailabilityEnabled,itemCatalog) }; }
            catch(InvalidDataException ex) { denied.Add("compiler:combined_rules:"+ex.Message); }
            admissions.Add(new(main.Id, c[0], main.Line, origin, main.Cells, Array.AsReadOnly(denied.Distinct().ToArray()), definition));
        }
        // Authoring/reference validation is separate from whole-task execution admission.
        var progressSources=new GsTaskProgressSourceIndex(effective.ToDictionary(x=>x.Key,x=>(IReadOnlyList<GsTaskSourceRow>)x.Value),
            GsKillTriggerCatalog.LoadFile(Path.Combine(resourceRoot,"source-kill-trigger.v1.json")));
        return new(tables, admissions, bindings.NpcRoles, identity,effective,bindings.EquipmentLocationEnabled,bindings.CashRewardsEnabled,progressSources,bindings.AcceptItemAvailabilityEnabled);
    }
    private static List<GsTaskSourceRow> Resolve(string expression, Dictionary<string,List<GsTaskSourceRow>> table, string phase, List<string> denied, bool conditionExpressions=false)
    {
        if (expression.Length == 0) return [];
        if (expression.Length > 512 || (conditionExpressions
            ? GsTaskExpressionSyntax.Parse(expression).Status != "structured-syntax-only-not-admission"
            : !Regex.IsMatch(expression, @"\A[0-9]+(?:&[0-9]+)*\z", RegexOptions.CultureInvariant)))
        { denied.Add(phase + ":expression_unsupported"); }
        var output = new List<GsTaskSourceRow>(); var seen = new HashSet<int>();
        foreach (Match token in Regex.Matches(expression, "[0-9]+", RegexOptions.CultureInvariant))
        {
            if (!int.TryParse(token.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id < 1)
            { denied.Add(phase + ":reference_domain"); continue; }
            if (!seen.Add(id)) { denied.Add(phase + ":duplicate_reference:" + id); continue; }
            if (!table.TryGetValue(id.ToString(CultureInfo.InvariantCulture), out var found)) { denied.Add(phase + ":missing_reference:" + id); continue; }
            if (found.Count != 1) { denied.Add(phase + ":ambiguous_reference:" + id); continue; }
            output.Add(found[0]);
        }
        if (output.Count > 32) denied.Add(phase + ":reference_budget");
        return output;
    }
    private static string Cell(GsTaskSourceRow r,int index) => r.Cells.Count > index ? r.Cells[index] : "<missing>";
    private static bool Digits(string text) => text.Length>0 && text.All(char.IsAsciiDigit);
    private static string Key(GsTaskSourceRow r,bool dialog) => r.Id.ToString(CultureInfo.InvariantCulture) + (dialog ? ":" + Cell(r,1) : "");
    private static Dictionary<string,List<GsTaskSourceRow>> Index(IEnumerable<GsTaskSourceRow> rows,bool dialog) => rows.GroupBy(x=>Key(x,dialog)).ToDictionary(x=>x.Key,x=>x.ToList());
    private static JsonElement JsonRows(IEnumerable<GsTaskSourceRow> rows) => JsonSerializer.SerializeToElement(rows.Select(r=>new{line=r.Line,cells=r.Cells}));
    private static byte[] ReadBounded(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return ReadBoundedStream(stream);
    }
    private static byte[] ReadBoundedStream(Stream stream)
    {
        // Capture once on the opened handle: later growth cannot enlarge allocation.
        // This bounds consumption, not atomicity of same-length concurrent rewrites.
        long length = stream.Length;
        if (length is < 2 or > 2_000_000) throw new InvalidDataException("task_configuration_budget");
        var bytes = new byte[(int)length];
        try { stream.ReadExactly(bytes); }
        catch (EndOfStreamException ex) { throw new InvalidDataException("task_configuration_changed", ex); }
        if (stream.ReadByte() != -1) throw new InvalidDataException("task_configuration_changed");
        return bytes;
    }
    private static void RequireUniqueProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object) {
            var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var property in value.EnumerateObject()) {if(!names.Add(property.Name))throw new InvalidDataException("task_configuration_duplicate_property");RequireUniqueProperties(property.Value);}
        } else if(value.ValueKind==JsonValueKind.Array)foreach(var child in value.EnumerateArray())RequireUniqueProperties(child);
    }
    // Optional means genuinely absent, never a swallowed path/access failure.
    // Do not treat a disappearing file after observation as an absent override.
    private static byte[] ReadOptionalNewContent(string path)
    {
        FileAttributes attributes;
        try { attributes = File.GetAttributes(path); }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
        catch (UnauthorizedAccessException ex) { throw new InvalidDataException("task_configuration_access", ex); }
        catch (IOException ex) { throw new InvalidDataException("task_configuration_io", ex); }
        if ((attributes & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("task_configuration_reparse_point");
        if ((attributes & FileAttributes.Directory) != 0) throw new InvalidDataException("task_configuration_path_not_file");
        try { return ReadBounded(path); }
        catch (UnauthorizedAccessException ex) { throw new InvalidDataException("task_configuration_access", ex); }
        catch (IOException ex) { throw new InvalidDataException("task_configuration_io", ex); }
    }
    private static void ApplyNewContent(byte[] bytes,Dictionary<string,List<GsTaskSourceRow>> tables)
    {
        using var doc=JsonDocument.Parse(bytes);var root=doc.RootElement;RequireUniqueProperties(root);
        if(root.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("task_configuration_shape");
        if(root.EnumerateObject().Any(x=>x.Name is not("schemaVersion" or "classification" or "tables")))throw new InvalidDataException("task_configuration_property");
        if(!root.TryGetProperty("schemaVersion",out var schema)||schema.ValueKind!=JsonValueKind.Number||!schema.TryGetInt32(out int version)||version!=1||
            !root.TryGetProperty("classification",out var classification)||classification.ValueKind!=JsonValueKind.String||classification.GetString()!="NEW-reconstruction-content-not-original-GS")
            throw new InvalidDataException("task_configuration_classification");
        if(!root.TryGetProperty("tables",out var contentTables)||contentTables.ValueKind!=JsonValueKind.Object)
            throw new InvalidDataException("task_configuration_table");
        foreach(var property in contentTables.EnumerateObject())
        {
            if(!tables.TryGetValue(property.Name,out var rows)||property.Value.ValueKind!=JsonValueKind.Array||property.Value.GetArrayLength()>4096)
                throw new InvalidDataException("task_configuration_table");
            var replaced=new HashSet<string>();
            foreach(var value in property.Value.EnumerateArray())
            {
                if(value.ValueKind!=JsonValueKind.Array)throw new InvalidDataException("task_configuration_row");
                var cells=value.EnumerateArray().Select(x=>x.ValueKind==JsonValueKind.String?x.GetString()!:throw new InvalidDataException("task_configuration_cell")).ToArray();
                int key=property.Name=="main"?1:0;
                if(cells.Length<=key||!Digits(cells[key])||!int.TryParse(cells[key],out int id)||id<=0||cells.Any(x=>x.Length>8192))throw new InvalidDataException("task_configuration_row");
                var row=new GsTaskSourceRow(property.Name,0,id,Array.AsReadOnly(cells),"NEW-reconstruction-content-not-original-GS");
                string compound=Key(row,property.Name=="dialog");if(!replaced.Add(compound))throw new InvalidDataException("task_configuration_duplicate");
                rows.RemoveAll(x=>Key(x,property.Name=="dialog")==compound);rows.Add(row);
            }
        }
    }
}
