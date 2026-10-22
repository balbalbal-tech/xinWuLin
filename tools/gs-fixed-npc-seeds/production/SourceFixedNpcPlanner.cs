using Jianxia2.Server.GS.SourceSpawnCatalog;
using static Jianxia2.Shared.SourceWorld.FixedNpcs.SourceFixedNpcBytes;

namespace Jianxia2.Shared.SourceWorld.FixedNpcs;

/// <summary>
/// Independent, read-only GS100 fixed-seed profile. The catalog is cross-checked, never trusted as a hash label.
/// Every required file is copied and verified against reviewed hard pins before any template or record is bound.
/// No Shared live types, world, native root, script registry, graphics, navigation or wire dependency is accepted.
/// </summary>
public static class SourceFixedNpcPlanner
{
    public const string ContractVersion = "source-fixed-npc-seed-plan-v1";
    public const string SourceRepository = "https://github.com/balbalbal-tech/gs";
    public const string PinnedRevisionSha1 = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string TablePath = "\\settings\\npcs.txt";
    public const string PinnedTableSha256 = "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
    public const string PinnedHeaderSha256 = "f50f41c33444a4a1dd9549d0100bb61a3b48566421d4d88dbaa498cf5a5a175a";
    public const string MapStem = "江南区\\泉州";
    public const int MaximumWitnessBytes = 1024 * 1024;
    public static SourceFixedNpcPlan Compile(New_GsSpawnCatalog catalog, IReadOnlyDictionary<string, byte[]> originalFiles)
    {
        ArgumentNullException.ThrowIfNull(catalog); ArgumentNullException.ThrowIfNull(originalFiles);
        Require(catalog.MapId == 100 && catalog.MapStem == MapStem && catalog.RevisionLabel == PinnedRevisionSha1, "catalog_identity");
        Require(catalog.MapListLine == 9 && catalog.RegionRect == new New_GsSourceRect(76, 85, 105, 102), "catalog_map_route");
        Require(catalog.Sorts.Count == 0 && catalog.DynamicRecords.Count == 0 && catalog.DatHeaderWords.Count == 0, "unexpected_dynamic_records");
        Require(originalFiles.Count == Gs100FixedNpcEvidence.Files.Length, "witness_file_set");
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal); int total = 0;
        foreach (var pin in Gs100FixedNpcEvidence.Files) {
            Require(originalFiles.TryGetValue(pin.Path, out var input) && input is not null, "missing_witness:" + pin.Path);
            Require(input!.Length == pin.Bytes, "file_length:" + pin.Path); total = checked(total + input.Length); Require(total <= MaximumWitnessBytes, "witness_budget");
            byte[] snapshot = input.ToArray(); Require(Sha(snapshot) == pin.Sha256 && GitBlob(snapshot) == pin.GitBlob, "file_pin:" + pin.Path); files.Add(pin.Path, snapshot);
        }
        Require(catalog.Sources.Count == Gs100FixedNpcEvidence.Files.Length && catalog.Sources.Select(s => s.VirtualPath).Distinct(StringComparer.Ordinal).Count() == catalog.Sources.Count, "catalog_source_set");
        foreach (var pin in Gs100FixedNpcEvidence.Files) {
            var source = catalog.Sources.SingleOrDefault(s => s.VirtualPath == pin.Path);
            Require(source is not null && source.ByteCount == pin.Bytes && source.ContentSha256 == pin.Sha256, "catalog_file_pin:" + pin.Path);
            // Origin.SourceId and revision claims are deliberately not evidence of byte membership.
        }
        var table = ParseTable(files[TablePath]); Require(catalog.TemplateHeaders.SequenceEqual(table.Headers), "catalog_headers");
        Require(catalog.TemplateRows.Count == table.Rows.Length && catalog.TemplateRows.Select(r => r.PhysicalLine).Distinct().Count() == table.Rows.Length, "catalog_template_rows");
        var rowsByHash = table.Rows.GroupBy(r => r.KeyHash).ToDictionary(g => g.Key, g => g.ToArray());
        var templates = new Dictionary<int, SourceFixedNpcTemplateSeed>(); var seeds = new List<SourceFixedNpcSeed>();
        Require(catalog.Regions.Count == 540 && catalog.Regions.Select(r => r.VirtualPath).Distinct(StringComparer.Ordinal).Count() == 540, "catalog_region_grid");
        var pinnedRegionPaths = Gs100FixedNpcEvidence.Files.Where(f => f.Path.EndsWith("_Region_S.dat", StringComparison.Ordinal)).Select(f => f.Path).ToHashSet(StringComparer.Ordinal);
        foreach (var r in catalog.Regions) Require(pinnedRegionPaths.Contains(r.VirtualPath) || (r.Missing && r.FixedNpcs.Count == 0), "unreviewed_region");
        foreach (var pin in Gs100FixedNpcEvidence.Files.Where(f => pinnedRegionPaths.Contains(f.Path)).OrderBy(f => f.Path, StringComparer.Ordinal)) {
            string[] path = pin.Path.Split('\\'); int y = int.Parse(path[^2].AsSpan(2), System.Globalization.CultureInfo.InvariantCulture);
            int x = int.Parse(path[^1].AsSpan(0, 3), System.Globalization.CultureInfo.InvariantCulture);
            var region = catalog.Regions.SingleOrDefault(r => r.VirtualPath == pin.Path);
            Require(region is not null && !region.Missing && region.X == x && region.Y == y && region.Source!.VirtualPath == pin.Path && region.Source.ContentSha256 == pin.Sha256 && region.Source.ByteCount == pin.Bytes, "catalog_region_source");
            var parsed = ParseRegion(files[pin.Path]);
            Require(region!.DirectoryWords.SequenceEqual(parsed.Directory) && region.NpcHeaderWords.SequenceEqual(parsed.Header) && region.FixedNpcs.Count == parsed.Records.Length, "catalog_region_header");
            for (int i = 0; i < parsed.Records.Length; i++) {
                var record = parsed.Records[i]; var raw = record.Data; var claimed = region.FixedNpcs[i];
                ValidateRecordClaim(claimed, record);
                Require(rowsByHash.TryGetValue(raw.KeyHash, out var members) && members.Length == 1 && members[0].Cells[0] == raw.Key, "unknown_or_ambiguous_template");
                var row = members![0]; var claimRow = claimed.Template.UniqueRow;
                Require(claimed.Template.Resolution == New_GsTemplateResolution.Unique && claimed.Template.Candidates.Count == 1 && claimRow is not null, "catalog_unresolved_template");
                ValidateRowClaim(claimRow!, row); var tableClaim = catalog.TemplateRows.SingleOrDefault(r => r.PhysicalLine == row.Line);
                Require(tableClaim is not null, "catalog_missing_template_row"); ValidateRowClaim(tableClaim!, row);
                if (!templates.TryGetValue(row.Line, out var seedTemplate)) {
                    seedTemplate = new(row.Line, row.Bytes, table.Headers, row.Cells); templates.Add(row.Line, seedTemplate);
                    // This pin's evidence is for exact empty values. Do not generalize col48 or indirect state effects.
                    Require(new[] {5, 10, 40, 46, 48, 53}.All(c => row.Cells[c - 1].Length == 0), "audited_empty_profile");
                }
                Require(raw.X / 512 == x && raw.Y / 1024 == y, "native_region_mismatch");
                seeds.Add(new(pin, x, y, parsed.Directory, parsed.Header, i, record.Offset, record.Bytes, seedTemplate, raw));
            }
        }
        Require(seeds.Count == 38 && templates.Count == 20, "audited_population_count");
        Require(seeds.Select(s => s.OriginIdentitySha256).Distinct().Count() == seeds.Count, "duplicate_origin");
        return new(templates.Values.OrderBy(t => t.PhysicalLine).ToArray(), seeds.ToArray());
    }
    private static void ValidateRowClaim(New_GsTemplateRow claim, Row actual)
    {
        Require(claim.PhysicalLine == actual.Line && claim.RawRowSha256 == Sha(actual.Bytes) && claim.Cells.SequenceEqual(actual.Cells)
            && claim.NativeLookupHash == actual.KeyHash && claim.TemplateKey == actual.Cells[0], "catalog_row_membership");
    }
    private static void ValidateRecordClaim(New_GsFixedNpc claim, RegionRecord actual)
    {
        var r = actual.Data;
        Require(claim.Index == actual.Index && claim.FileOffset == actual.Offset && claim.RecordSha256 == Sha(actual.Bytes), "catalog_record_location_hash");
        Require(claim.Template.RawKey == r.Key && claim.Template.RawKeyHash == r.KeyHash, "catalog_record_template");
        Require(claim.DisplayName == r.Name && claim.X == r.X && claim.Y == r.Y && claim.Raw72 == r.Raw72 && claim.Raw74 == r.Raw74 && claim.Raw76 == r.Raw76 &&
            claim.Script == r.Script && claim.ScriptByteCount == r.ScriptLength && string.Equals(claim.ScriptRawHex, Hex(actual.Bytes.AsSpan(80)), StringComparison.OrdinalIgnoreCase), "catalog_record_values");
    }
}
