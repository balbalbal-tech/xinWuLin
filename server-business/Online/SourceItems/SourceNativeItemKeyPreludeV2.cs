using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost.SourceItems;

public enum SourceNativeItemPreludeSkipV2 { EmptyNameColumn1, EmptyGenreColumn2 }
public enum SourceNativeItemGetterExecutionV2 { Reached, NotReachedAfterEarlierNegativeStatus }
public sealed record SourceNativeItemGetterObservationV2(int PhysicalColumn, string? SourceCell,
    SourceNativeItemGetterExecutionV2 Execution, int? ReturnStatus, int? Int32Output,
    bool CallerDefaultWritten, string? StringOutput, uint GetterAddress, uint CallerNegativeStatusBranch);
public sealed record SourceNativeItemTableShapeV2(SourceNativeItemTemplateTablePin Source,
    int ParsedHeightIncludingHeader, int ParsedWidth, int DataRowStart, int DataRowEndInclusive)
{
    public string Precondition => SourceNativeItemKeyPreludeV2.PinnedBytesPrecondition;
    public SourceNativeItemUnprovenOutcome LoadSuccess => SourceNativeItemUnprovenOutcome.Unknown;
}
public sealed record SourceNativeItemUnsupportedPreludeRowV2(SourceNativeItemTemplateKeyRow RawDeclaration,
    SourceNativeItemTableShapeV2 TableShape, SourceNativeItemPreludeSkipV2 Skip,
    IReadOnlyList<SourceNativeItemGetterObservationV2> GetterSequence)
{
    public bool KeyStoresReached => false;
    public bool RuntimeEnabled => false;
    public string Precondition => SourceNativeItemKeyPreludeV2.PinnedBytesPrecondition;
    public SourceNativeItemUnprovenOutcome LoadSuccess => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome RowEligibility => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome NativeDuplicateOutcome => SourceNativeItemUnprovenOutcome.Unknown;
}

/// <summary>
/// V2 conditional prelude evidence for the 127 unsupported V1 rows only.
/// Never changes V1 declarations, canonical keys or existing drop reference queries.
/// </summary>
public sealed class SourceNativeItemKeyPreludeV2
{
    public const int Version = 2;
    public const string PinnedBytesPrecondition = "if_KTabFile_parses_these_exact_pinned_untransformed_bytes_successfully_not_a_runtime_load_claim";
    public const string EvidenceRevision = SourceNativeItemTemplateKeyConfiguration.SourceRevision;
    public const uint CellGetterAddress = 0xf5b6f0;
    public const uint StringGetterAddress = 0xf5add4;
    public const uint IntegerGetterAddress = 0xf5afd8;
    public const uint RowCountGetterAddress = 0xf5a89a;
    public const uint TableParserAddress = 0xf5a90c;
    public SourceNativeItemTemplateKeyConfiguration LegacyDeclarations { get; }
    public IReadOnlyList<SourceNativeItemTableShapeV2> TableShapes { get; }
    public IReadOnlyList<SourceNativeItemUnsupportedPreludeRowV2> Rows { get; }
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "conditional_prelude_skip_only_no_added_key_no_load_or_full_eligibility_or_duplicate_outcome";

    private SourceNativeItemKeyPreludeV2(SourceNativeItemTemplateKeyConfiguration source,
        List<SourceNativeItemTableShapeV2> shapes, List<SourceNativeItemUnsupportedPreludeRowV2> rows)
    { LegacyDeclarations = source; TableShapes = shapes.AsReadOnly(); Rows = rows.AsReadOnly(); }

    public static SourceNativeItemKeyPreludeV2 Read(SourceNativeItemTemplateKeyConfiguration source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var shapes = new List<SourceNativeItemTableShapeV2>();
        var rows = new List<SourceNativeItemUnsupportedPreludeRowV2>();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        foreach (var table in source.Tables)
        {
            // V1 already authenticates every row and the complete original byte stream.
            // In this fixed domain: no embedded TAB/CR/LF/NUL, CRLF or LF row boundaries,
            // a final line ending, and no header-width inference for short rows.
            if (!table.Source.FinalLineEnding || table.Source.LineEnding is not ("CRLF" or "LF")) throw Bad("physical_format");
            int width = table.RawHeader.GetProperty("cells").GetArrayLength();
            foreach (var declaration in table.Rows)
            {
                var cells = declaration.RawConfiguration.GetProperty("cells");
                width = Math.Max(width, cells.GetArrayLength());
                if (cells.EnumerateArray().Any(c => c.GetString() is not { } value || value.IndexOfAny(['\0', '\t', '\r', '\n']) >= 0))
                    throw Bad("cell_domain");
            }
            int height = checked(table.Rows.Count + 1);
            if (height != table.Source.PhysicalRowsIncludingHeader || width < 4) throw Bad("shape");
            var shape = new SourceNativeItemTableShapeV2(table.Source, height, width, 2, height);
            shapes.Add(shape);
            foreach (var declaration in table.Rows.Where(r => r.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields))
            {
                var cells = declaration.RawConfiguration.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
                string? Cell(int column) => cells.Length >= column ? cells[column - 1] : null;
                string name = Cell(1) ?? "";
                // Missing cells WITHIN parsed table dimensions have zero-length metadata,
                // not the out-of-range getter status 0. All rows here are in range.
                bool nameEmpty = name.Length == 0;
                if (!nameEmpty && !string.IsNullOrEmpty(Cell(2))) throw Bad("unsupported_row_outside_proven_skip_domain");
                var sequence = new List<SourceNativeItemGetterObservationV2>();
                if (nameEmpty)
                {
                    // String getter writes its empty caller default and returns -1 unchanged.
                    sequence.Add(new(1, Cell(1), SourceNativeItemGetterExecutionV2.Reached, -1, null, true, "", StringGetterAddress, 0x78a385));
                }
                else
                {
                    byte[] nameBytes = encoding.GetBytes(name);
                    if (nameBytes.Length >= 32) throw Bad("name_output_truncation_outside_bounded_skip_rows");
                    sequence.Add(new(1, name, SourceNativeItemGetterExecutionV2.Reached, 1, null, false, name, StringGetterAddress, 0x78a385));
                }
                for (int column = 2; column <= 4; column++)
                {
                    uint branch = column == 2 ? 0x78a3cau : column == 3 ? 0x78a41bu : 0x78a46cu;
                    bool reached = !nameEmpty && column == 2;
                    // Default output 0 does NOT become a stored key: the caller branches on -1 first.
                    sequence.Add(reached
                        ? new(column, Cell(column), SourceNativeItemGetterExecutionV2.Reached, -1, 0, true, null, IntegerGetterAddress, branch)
                        : new(column, Cell(column), SourceNativeItemGetterExecutionV2.NotReachedAfterEarlierNegativeStatus, null, null, false, null, IntegerGetterAddress, branch));
                }
                rows.Add(new(declaration, shape, nameEmpty ? SourceNativeItemPreludeSkipV2.EmptyNameColumn1 : SourceNativeItemPreludeSkipV2.EmptyGenreColumn2, sequence.AsReadOnly()));
            }
        }
        if (shapes.Count != 29 || shapes.Sum(t => t.ParsedHeightIncludingHeader) != 30372 || rows.Count != 127 ||
            rows.Count(r => r.Skip == SourceNativeItemPreludeSkipV2.EmptyNameColumn1) != 123 ||
            rows.Count(r => r.Skip == SourceNativeItemPreludeSkipV2.EmptyGenreColumn2) != 4) throw Bad("fixed_coverage");
        return new(source, shapes, rows);
    }
    private static InvalidDataException Bad(string detail) => new("native_item_key_prelude_v2_" + detail);
}
