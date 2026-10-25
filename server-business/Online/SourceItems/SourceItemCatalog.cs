using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.SourceItems;

// Descriptor identity is never an instance ID, a client display ID, or permission to use/equip.
internal readonly record struct SourceItemKey(int Genre, int Detail, int Particular)
{
    public override string ToString() => FormattableString.Invariant($"{Genre}/{Detail}/{Particular}");
}
internal sealed record SourceItemOrigin(string Authority, string Commit, string SourcePath, long Bytes,
    string SourceSha256, string GitBlob, int PhysicalLine, string RowSha256, string Identity);
internal sealed record SourceItemRow(SourceItemOrigin Origin, IReadOnlyList<string> Headers,
    IReadOnlyList<string> Cells, SourceItemKey? Key, string Diagnostic);

// Only the loader constructs admitted definitions. Arrays/cells remain read-only after validation.
internal sealed class SourceItemGrantDefinition
{
    internal SourceItemGrantDefinition(SourceItemRow row, string policyIdentity, int name, int weight, int level,
        int smallArt, int largeArt, int description, int quantity, int[] tail, SourceEquipmentCapability? equipment)
    {
        Row = row; PolicyIdentity = policyIdentity; Key = row.Key!.Value; Equipment=equipment;
        Name = row.Cells[name]; Weight = SourceItemCatalog.Number(row.Cells[weight]);
        RequiredLevelMetadata = SourceItemCatalog.Number(row.Cells[level]);
        SmallArtMetadata = row.Cells[smallArt]; LargeArtMetadata = row.Cells[largeArt]; Description = row.Cells[description];
        Quantity = quantity; NativeArgumentTail = Array.AsReadOnly((int[])tail.Clone());
        Identity = SourceItemCatalog.Digest(FormattableString.Invariant($"{policyIdentity}\n{row.Origin.Identity}\n{CapabilityText}\n{quantity}\n{string.Join(',', tail.Select(v => v.ToString(CultureInfo.InvariantCulture)))}\n{Key.Genre},{Key.Detail},{Key.Particular}\n{Name}\n{Weight}\n{RequiredLevelMetadata}"));
    }
    internal SourceItemKey Key { get; }
    internal SourceItemRow Row { get; }
    internal string PolicyIdentity { get; }
    internal string Identity { get; }
    internal string Name { get; }
    internal int Weight { get; }
    internal int RequiredLevelMetadata { get; }
    internal string SmallArtMetadata { get; }
    internal string LargeArtMetadata { get; }
    internal string Description { get; }
    internal int Quantity { get; }
    internal IReadOnlyList<int> NativeArgumentTail { get; }
    internal int SourceArgumentCount => 4 + NativeArgumentTail.Count;
    internal bool CanGrant => true;
    internal bool CanShowInBag => true;
    internal SourceEquipmentCapability? Equipment {get;}
    internal string CapabilityText => Equipment is {} e ? $"grant,bag-view,equip-location\n{e.NativeSlot}\n{e.InventorySlot}\n{e.Mechanism}" : "grant,bag-view\n0\n0\n";
    internal bool CanEquip => Equipment is not null;
    internal bool CanUse => false;
    internal bool HasExecutableCombatStats => false;
}

internal sealed class SourceItemCatalog
{
    internal const string PolicyId = "NEW-source-item-capabilities-v2";
    internal const string Mechanism = "NEW-singleton-source-items-v2";
    private readonly IReadOnlyDictionary<SourceItemKey, SourceItemGrantDefinition> _grants;
    private SourceItemCatalog(string identity, SourceItemRow[] rows, Dictionary<SourceItemKey, SourceItemGrantDefinition> grants)
    { Identity = identity; Rows = Array.AsReadOnly(rows); _grants = new ReadOnlyDictionary<SourceItemKey, SourceItemGrantDefinition>(grants); }
    internal SourceItemConfiguration? FullConfiguration { get; private set; }
    internal string Identity { get; }
    internal IReadOnlyList<SourceItemRow> Rows { get; }
    internal IReadOnlyDictionary<SourceItemKey, SourceItemGrantDefinition> Grants => _grants;
    internal SourceItemGrantDefinition RequireGrant(SourceItemKey key) => _grants.TryGetValue(key, out var definition)
        ? definition : throw new InvalidOperationException("source_item_grant_capability_missing");

    internal const string ResourceRoot = "SourceItems/Resources";
    private static readonly Lazy<SourceItemCatalog> ShippingCatalog = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, ResourceRoot);
        string hashFile = Path.Combine(root, "source-item-capabilities.sha256");
        NoLinks(hashFile);
        if (new FileInfo(hashFile).Length is < 64 or > 66) throw new InvalidDataException("source_item_policy_pin_file");
        // Trusted deployment file. Never use a client/save field as this authority.
        return LoadDirectory(root, File.ReadAllText(hashFile, Encoding.ASCII).Trim(), SourceItemConfiguration.Current);
    });
    internal static SourceItemCatalog Shipping => ShippingCatalog.Value;
    internal void BindFullConfiguration(SourceItemConfiguration configuration)
    {
        foreach (var row in Rows)
        {
            var configured = configuration.RequireOrigin(row.Origin.SourcePath,row.Origin.PhysicalLine);
            // Existing SourceItemOrigin hashes decoded UTF-8 lines, not original GB18030 row bytes.
            // Preserve that identity scheme; the new configuration separately retains raw byte hashes.
            if (Digest(string.Join("\t",configured.GetProperty("cells").EnumerateArray().Select(x=>x.GetString())))!=row.Origin.RowSha256 ||
                !configured.GetProperty("cells").EnumerateArray().Select(x=>x.GetString()).SequenceEqual(row.Cells))
                throw new InvalidDataException("source_item_full_configuration_row_binding");
        }
        FullConfiguration=configuration; // No change to _grants or equipment capability checks.
    }

    // Two-argument deployment/sidecar consumers must use canonical source evidence,
    // never silently choose loose originals because configuration was omitted.
    internal static SourceItemCatalog LoadDirectory(string directory, string trustedPolicySha256)
        => LoadDirectory(directory,trustedPolicySha256,SourceItemConfiguration.Current);

    // Explicit independent raw-file verification remains available to tooling.
    internal static SourceItemCatalog LoadDirectoryRaw(string directory, string trustedPolicySha256)
        => LoadDirectory(directory,trustedPolicySha256,null);

    internal static SourceItemCatalog LoadDirectory(string directory, string trustedPolicySha256,
        SourceItemConfiguration? configuration)
    {
        string root = Path.GetFullPath(directory), policyPath = Path.Combine(root, "source-item-capabilities.json");
        NoLinks(policyPath);
        if (!Hash(trustedPolicySha256) || new FileInfo(policyPath).Length is < 1 or > 1024 * 1024)
            throw new InvalidDataException("source_item_policy_file");
        byte[] bytes = File.ReadAllBytes(policyPath);
        if (Digest(bytes) != trustedPolicySha256) throw new InvalidDataException("source_item_policy_hash");
        // Shipping uses authenticated canonical rows. The original-file path remains available
        // for standalone byte/schema verification and never becomes a permissive fallback.
        if (configuration is not null) return LoadFromConfiguration(bytes, trustedPolicySha256, configuration);
        using var doc = JsonDocument.Parse(bytes); RejectDuplicateProperties(doc.RootElement);
        var tableArray = doc.RootElement.GetProperty("sources");
        if (tableArray.ValueKind != JsonValueKind.Array || tableArray.GetArrayLength() is < 1 or > 64)
            throw new InvalidDataException("source_item_source_files");
        var sources = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var table in tableArray.EnumerateArray())
        {
            string sourcePath = table.GetProperty("sourcePath").GetString() ?? "";
            if (!PathValid(sourcePath)) throw new InvalidDataException("source_item_source_path");
            string full = Path.Combine(root, "original", sourcePath.Replace('/', Path.DirectorySeparatorChar)); NoLinks(full);
            if (new FileInfo(full).Length is < 1 or > 32 * 1024 * 1024 || !sources.TryAdd(sourcePath, File.ReadAllBytes(full)))
                throw new InvalidDataException("source_item_source_file");
        }
        return Load(bytes, trustedPolicySha256, sources);
    }
    private static void NoLinks(string path)
    {
        var file = new FileInfo(path);
        if (file.LinkTarget is not null) throw new InvalidDataException("source_item_symlink");
        for (var parent = file.Directory; parent is not null; parent = parent.Parent)
            if (parent.LinkTarget is not null) throw new InvalidDataException("source_item_symlink");
    }

    // Pure action capability resolution for the task compiler. It DOES NOT authorize a grant.
    // NEW grant-only reconstruction: raw4 remains raw4, with no invented native defaults.
    // Argument 4 is the literal source count, currently singleton only. Arguments 5..11 are preserved
    // exact native pass-through values; their original semantics are unknown and are NOT executed.
    internal SourceItemGrantDefinition ResolveGrantArguments(string sourceArguments, string sourceRewardName)
    {
        if (sourceArguments is not { Length: >= 1 and <= 512 }) throw new InvalidOperationException("source_item_reward_arguments");
        string[] cells = sourceArguments.Split(',');
        if (cells.Length is not (4 or 11) || cells.Any(c => !int.TryParse(c, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n) ||
            n.ToString(CultureInfo.InvariantCulture) != c)) throw new InvalidOperationException("source_item_reward_arguments");
        int[] args = cells.Select(c => int.Parse(c, CultureInfo.InvariantCulture)).ToArray();
        var definition = RequireGrant(new(args[0], args[1], args[2]));
        if (args.Length != definition.SourceArgumentCount || args[3] != definition.Quantity || !args.Skip(4).SequenceEqual(definition.NativeArgumentTail) || sourceRewardName != definition.Name)
            throw new InvalidOperationException("source_item_reward_not_admitted");
        return definition;
    }

    // trustedPolicySha256 belongs to trusted server deployment, not a client/save supplied field.
    // All source bytes are entire pinned files, never a name-only or extracted-row substitute.
    internal static SourceItemCatalog Load(byte[] policyBytes, string trustedPolicySha256, IReadOnlyDictionary<string, byte[]> sourceBytes)
        => LoadCore(policyBytes, trustedPolicySha256, (_, source) =>
        {
            if (!sourceBytes.TryGetValue(source.SourcePath, out byte[]? bytes) || bytes is null || bytes.LongLength != source.Bytes ||
                Digest(bytes) != source.Sha256 || GitBlob(bytes) != source.GitBlob) throw new InvalidDataException("source_item_whole_source_identity");
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string decoded;
            try { decoded = Encoding.GetEncoding(source.Encoding, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(bytes); }
            catch (DecoderFallbackException e) { throw new InvalidDataException("source_item_source_encoding", e); }
            return Lines(decoded);
        });

    // A canonical source row is data, not permission. The SAME policy admission logic below
    // constructs grant/bag/location definitions; unrelated tables/tuples are not admitted.
    internal static SourceItemCatalog LoadFromConfiguration(byte[] policyBytes, string trustedPolicySha256,
        SourceItemConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var catalog = LoadCore(policyBytes, trustedPolicySha256, (policy, source) =>
        {
            var document = configuration.Document; // Only constructed by hash-authenticated Load/LoadEmbedded.
            if (document.GetProperty("repository").GetString() != policy.Authority ||
                document.GetProperty("commit").GetString() != policy.Commit)
                throw new InvalidDataException("source_item_configuration_authority");
            var tables = document.GetProperty("tables").EnumerateArray()
                .Where(table => table.GetProperty("sourcePath").GetString() == source.SourcePath).ToArray();
            if (tables.Length != 1) throw new InvalidDataException("source_item_configuration_table_missing_or_ambiguous");
            var table = tables[0];
            if (table.GetProperty("status").GetString() != "raw-configuration-imported-no-capabilities" ||
                table.GetProperty("format").GetString() != "tab-separated-physical-lines" ||
                table.GetProperty("encoding").GetString() != source.Encoding ||
                table.GetProperty("bytes").GetInt64() != source.Bytes ||
                table.GetProperty("sha256").GetString() != source.Sha256 ||
                table.GetProperty("gitBlob").GetString() != source.GitBlob)
                throw new InvalidDataException("source_item_configuration_table_identity");
            string[] headers = table.GetProperty("columns").EnumerateArray().Select(cell => cell.GetString()!).ToArray();
            if (headers.Length != source.ColumnCount || Digest(string.Join("\t", headers)) != source.HeaderSha256)
                throw new InvalidDataException("source_item_header_identity");
            var lines = new List<string>();
            foreach (var row in table.GetProperty("rows").EnumerateArray())
            {
                if (row.GetProperty("physicalLine").GetInt32() != lines.Count + 1)
                    throw new InvalidDataException("source_item_configuration_physical_line");
                string[] cells = row.GetProperty("cells").EnumerateArray().Select(cell => cell.GetString()!).ToArray();
                if (cells.Any(cell => cell is null || cell.IndexOfAny(['\t', '\r', '\n']) >= 0))
                    throw new InvalidDataException("source_item_configuration_cell_boundary");
                // Keep empty physical records and original order; the shared parser skips only
                // empty records. Preserve legacy decoded-UTF8 row identities, never raw-byte hashes.
                lines.Add(string.Join("\t", cells));
            }
            if (lines.Count == 0 || lines[0] != string.Join("\t", headers))
                throw new InvalidDataException("source_item_header_identity");
            return lines.ToArray();
        });
        catalog.BindFullConfiguration(configuration);
        return catalog;
    }

    private static SourceItemCatalog LoadCore(byte[] policyBytes, string trustedPolicySha256,
        Func<Policy, Table, string[]> readSourceLines)
    {
        if (!Hash(trustedPolicySha256) || Digest(policyBytes) != trustedPolicySha256) throw new InvalidDataException("source_item_policy_hash");
        using var json = JsonDocument.Parse(policyBytes); RejectDuplicateProperties(json.RootElement);
        var policy = JsonSerializer.Deserialize<Policy>(policyBytes, JsonOptions) ?? throw new InvalidDataException("source_item_policy");
        if (policy.SchemaVersion != 2 || policy.PolicyId != PolicyId || policy.Mechanism != Mechanism ||
            policy.Authority != "balbalbal-tech/gs" || !Hex(policy.Commit, 40) || policy.Sources is not { Length: >= 1 and <= 64 } ||
            policy.Grants is not { Length: >= 1 and <= 4096 }) throw new InvalidDataException("source_item_policy_domain");
        var rows = new List<SourceItemRow>(); var sources = new Dictionary<string, Table>(StringComparer.Ordinal);
        foreach (var source in policy.Sources)
        {
            if (source is null || !PathValid(source.SourcePath) || !sources.TryAdd(source.SourcePath, source) || source.Encoding != "gb18030" ||
                source.HeaderLine != 1 || source.ColumnCount is < 4 or > 256 || !Hash(source.Sha256) || !Hash(source.HeaderSha256) ||
                !Hex(source.GitBlob, 40) || source.Bytes is < 1 or > 32 * 1024 * 1024 ||
                new[] { source.GenreColumn, source.DetailColumn, source.ParticularColumn, source.NameColumn, source.WeightColumn,
                    source.RequiredLevelColumn, source.SmallArtColumn, source.LargeArtColumn, source.DescriptionColumn }
                    .Any(c => c < 0 || c >= source.ColumnCount)) throw new InvalidDataException("source_item_table_schema");
            var lines = readSourceLines(policy, source);
            if (lines.Length < 2 || Digest(lines[0]) != source.HeaderSha256) throw new InvalidDataException("source_item_header_identity");
            var headers = Array.AsReadOnly(lines[0].Split('\t'));
            if (headers.Count != source.ColumnCount) throw new InvalidDataException("source_item_header_columns");
            for (int i = 1; i < lines.Length; i++)
            {
                // Pinned other.txt contains an empty physical line7849. Ignore only empty records;
                // retain the physical index for every subsequent row and reject malformed nonempty rows.
                if (lines[i].Length == 0) continue;
                var cells = Array.AsReadOnly(lines[i].Split('\t'));
                if (cells.Count != source.ColumnCount) throw new InvalidDataException($"source_item_row_columns:{source.SourcePath}:{i + 1}");
                SourceItemKey? key = TryNumber(cells[source.GenreColumn], out int g) && TryNumber(cells[source.DetailColumn], out int d) &&
                    TryNumber(cells[source.ParticularColumn], out int p) ? new(g, d, p) : null;
                string rowHash = Digest(lines[i]);
                string identity = Digest(FormattableString.Invariant($"{policy.Authority}\n{policy.Commit}\n{source.SourcePath}\n{source.Bytes}\n{source.Sha256}\n{source.GitBlob}\n{i + 1}\n{rowHash}"));
                var origin = new SourceItemOrigin(policy.Authority, policy.Commit, source.SourcePath, source.Bytes, source.Sha256,
                    source.GitBlob, i + 1, rowHash, identity);
                rows.Add(new(origin, headers, cells, key, key is null ? "not_a_numeric_item_descriptor" : "parsed_only_not_permission"));
            }
        }
        var grants = new Dictionary<SourceItemKey, SourceItemGrantDefinition>();
        foreach (var grant in policy.Grants)
        {
            if (grant is null || grant.Key is null || !sources.TryGetValue(grant.SourcePath, out var source) || !Hash(grant.RowSha256) ||
                grant.PhysicalLine <= 1 || grant.Capabilities is null || !grant.Capabilities.SequenceEqual(grant.Equipment is null ? new[] { "grant", "bag-view" } : new[] { "grant", "bag-view", "equip-location" }) ||
                grant.Quantity != 1 || !(grant.SourceArgumentCount == 4
                    ? grant.NativeArgumentTail is { Length: 0 } && grant.Equipment is null
                    : grant.SourceArgumentCount == 11 && grant.NativeArgumentTail is { Length: 7 } &&
                      grant.NativeArgumentTail.SequenceEqual(new[] { 1, -1, -1, -1, -1, -1, -1 })))
                throw new InvalidDataException("source_item_capability_unsupported");
            var key = new SourceItemKey(grant.Key.Genre, grant.Key.Detail, grant.Key.Particular);
            var candidates = rows.Where(r => r.Key == key).ToArray();
            if (candidates.Length != 1 || candidates[0] is not { } row || row.Origin.SourcePath != grant.SourcePath ||
                row.Origin.PhysicalLine != grant.PhysicalLine || row.Origin.RowSha256 != grant.RowSha256)
                throw new InvalidDataException("source_item_grant_row_identity_or_ambiguity");
            if (row.Cells[source.NameColumn] is not { Length: >= 1 and <= 128 } name || name.Any(char.IsControl) ||
                !TryNumber(row.Cells[source.WeightColumn], out int weight) || weight > 1_000_000 ||
                !TryNumber(row.Cells[source.RequiredLevelColumn], out int level) || level is < 1 or > 99)
                throw new InvalidDataException("source_item_grant_metadata");
            if(grant.Equipment is not null)SourceEquipmentCatalog.Validate(row,grant.Equipment);
            if (!grants.TryAdd(key, new(row, trustedPolicySha256, source.NameColumn, source.WeightColumn, source.RequiredLevelColumn,
                source.SmallArtColumn, source.LargeArtColumn, source.DescriptionColumn, grant.Quantity, grant.NativeArgumentTail, grant.Equipment)))
                throw new InvalidDataException("source_item_duplicate_grant_definition");
        }
        return new(trustedPolicySha256, rows.ToArray(), grants);
    }
    internal static string Digest(string value) => Digest(Encoding.UTF8.GetBytes(value));
    internal static string Digest(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    internal static bool Hash(string? value) => Hex(value, 64);
    private static bool Hex(string? value, int length) => value?.Length == length && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static int Number(string value) => TryNumber(value, out int n) ? n : throw new InvalidDataException("source_item_integer");
    private static bool TryNumber(string value, out int n) => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out n) && n >= 0 && n <= 1_000_000;
    private static string GitBlob(byte[] value) => Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes(FormattableString.Invariant($"blob {value.Length}\0")).Concat(value).ToArray())).ToLowerInvariant();
    private static string[] Lines(string text)
    {
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        if (lines.Any(l => l.Contains('\r'))) throw new InvalidDataException("source_item_line_endings");
        return lines[^1].Length == 0 ? lines[..^1] : lines;
    }
    private static bool PathValid(string? path) => path is { Length: >= 1 and <= 512 } && !path.StartsWith('/') && !path.Contains('\\') &&
        !path.Any(char.IsControl) && path.Split('/').All(s => s.Length > 0 && s is not "." and not "..");
    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        { var names = new HashSet<string>(StringComparer.Ordinal); foreach (var p in element.EnumerateObject()) { if (!names.Add(p.Name)) throw new InvalidDataException("source_item_duplicate_json_key"); RejectDuplicateProperties(p.Value); } }
        else if (element.ValueKind == JsonValueKind.Array) foreach (var item in element.EnumerateArray()) RejectDuplicateProperties(item);
    }
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private sealed record Policy(int SchemaVersion, string PolicyId, string Mechanism, string Authority, string Commit, Table[] Sources, Capability[] Grants);
    private sealed record Table(string SourcePath, string File, long Bytes, string Sha256, string GitBlob, string Encoding,
        int HeaderLine, int ColumnCount, string HeaderSha256, int GenreColumn, int DetailColumn, int ParticularColumn,
        int NameColumn, int WeightColumn, int RequiredLevelColumn, int SmallArtColumn, int LargeArtColumn, int DescriptionColumn);
    private sealed record Descriptor(int Genre, int Detail, int Particular);
    private sealed record Capability(Descriptor Key, string SourcePath, int PhysicalLine, string RowSha256,
        string[] Capabilities, int Quantity, int[] NativeArgumentTail, SourceEquipmentCapability? Equipment, int SourceArgumentCount = 11);
}
