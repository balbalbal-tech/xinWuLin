using System.Collections.ObjectModel;
using System.Globalization;

namespace Jianxia2.BusinessHost.SourceItems;

public enum SourceNativeItemBaseScalarParseStatus
{
    EmptyCellDefaultZero, CanonicalSignedInt32, UnsupportedMissingColumn, UnsupportedIntegerDomain
}
public enum SourceNativeItemBaseScalarInitialWriteStatus
{
    InitialWriteEvidence, UnsupportedKeyDeclaration, UnsupportedScalarDomain
}

/// <summary>Bits written at the pinned initial-write instruction, not a signed gameplay value or final item state.</summary>
public sealed record SourceNativeItemBaseScalarInitialWriteField(int PhysicalColumn, string? RawText,
    SourceNativeItemBaseScalarParseStatus ParseStatus, int? StrictParsedInt32, int? GetterInt32,
    int? TemplateInt32, int TemplateOffset, int TemplateWidthBits, int ItemOffset,
    int InitialStoredWidthBits, uint? InitialStoredBits);

public sealed record SourceNativeItemBaseScalarInitialWriteRow(SourceNativeItemTemplateKeyRow Declaration,
    SourceNativeItemBaseScalarInitialWriteStatus Status,
    SourceNativeItemBaseScalarInitialWriteField? Column5,
    SourceNativeItemBaseScalarInitialWriteField? Column6)
{
    public string Precondition => SourceNativeItemBaseScalarInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition;
    public SourceNativeItemUnprovenOutcome LaterFamilyHelperPreservation => SourceNativeItemUnprovenOutcome.Unknown;
    public bool RuntimeEnabled => false;
}
public sealed record SourceNativeItemBaseScalarInitialWriteTable(SourceNativeItemTemplateKeyTable Declarations,
    IReadOnlyList<SourceNativeItemBaseScalarInitialWriteRow> Rows);

/// <summary>
/// Domain-neutral common-loader columns 5/6 to template +AC/+A8 and constructor INITIAL writes
/// +4CC (16 bits)/+4D0 (32 bits). Later family-helper overwrite closure remains unproven.
/// Reuses exact owned native declarations, never rewrites sourceKey, admits an item or selects a duplicate winner.
/// </summary>
public sealed class SourceNativeItemBaseScalarInitialWriteConfiguration
{
    public const string PinnedBytesAndSelectionPrecondition = "if_exact_pinned_untransformed_bytes_load_and_this_declaration_template_is_selected_not_a_load_or_winner_claim";
    public const string EvidenceScope = "common_loader_constructor_initial_write_only_later_family_helper_preservation_unproven";
    public const string SupportedIntegerDomain = "empty_cell_default_zero_or_canonical_signed_ascii_int32_no_plus_leading_zero_negative_zero_whitespace_prefix_or_overflow";
    private static readonly Lazy<SourceNativeItemBaseScalarInitialWriteConfiguration> current =
        new(() => Load(SourceNativeItemTemplateKeyConfiguration.Current));
    public static SourceNativeItemBaseScalarInitialWriteConfiguration Current => current.Value;
    public SourceNativeItemTemplateKeyConfiguration Declarations { get; }
    public IReadOnlyList<SourceNativeItemBaseScalarInitialWriteTable> Tables { get; }
    public IReadOnlyList<SourceNativeItemBaseScalarInitialWriteRow> Rows { get; }
    public int InitialWriteRows { get; }
    public int CanonicalInitialWriteRows { get; }
    public int NativeOnlyInitialWriteRows => InitialWriteRows - CanonicalInitialWriteRows;
    public int UnsupportedKeyRows => Declarations.UnsupportedRows;
    public bool RuntimeEnabled => false;
    private readonly IReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemBaseScalarInitialWriteRow> owned;

    private SourceNativeItemBaseScalarInitialWriteConfiguration(SourceNativeItemTemplateKeyConfiguration declarations,
        List<SourceNativeItemBaseScalarInitialWriteTable> tables)
    {
        Declarations = declarations;
        Tables = Array.AsReadOnly(tables.ToArray());
        Rows = Array.AsReadOnly(tables.SelectMany(t => t.Rows).ToArray());
        InitialWriteRows = Rows.Count(r => r.Status == SourceNativeItemBaseScalarInitialWriteStatus.InitialWriteEvidence);
        CanonicalInitialWriteRows = Rows.Count(r => r.Status == SourceNativeItemBaseScalarInitialWriteStatus.InitialWriteEvidence && r.Declaration.CanonicalSourceKey.HasValue);
        var index = new Dictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemBaseScalarInitialWriteRow>(ReferenceEqualityComparer.Instance);
        foreach (var row in Rows) index.Add(row.Declaration, row);
        owned = new ReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemBaseScalarInitialWriteRow>(index);
    }

    // A structurally identical caller-created record is not a declaration owned by this exact configuration.
    public SourceNativeItemBaseScalarInitialWriteRow ForDeclaration(SourceNativeItemTemplateKeyRow declaration) =>
        owned.TryGetValue(declaration, out var found) ? found : throw Bad("foreign_declaration");

    // Preserve every declaration in initializer-call/physical-line order. No winner, fallback or canonical-key synthesis.
    public IReadOnlyList<SourceNativeItemBaseScalarInitialWriteRow> FindParsedDeclarations(SourceDropItemTuple key) =>
        Array.AsReadOnly(Declarations.FindParsedDeclarations(key).Select(ForDeclaration).ToArray());
    public IReadOnlyList<SourceNativeItemBaseScalarInitialWriteRow> FindStoredDeclarations(SourceNativeItemStoredKey key) =>
        Array.AsReadOnly(Declarations.FindStoredDeclarations(key).Select(ForDeclaration).ToArray());

    internal static SourceNativeItemBaseScalarInitialWriteConfiguration Load(SourceNativeItemTemplateKeyConfiguration declarations)
    {
        var tables = new List<SourceNativeItemBaseScalarInitialWriteTable>();
        foreach (var table in declarations.Tables)
        {
            // The owner already authenticates exact source bytes, row hashes and blobs. These are explicit identities,
            // not newline autodetection: 28 CRLF tables, and only left_pearl.txt is LF, all with final separator.
            string expectedLineEnding = table.Source.SourcePath == "settings/item/left_pearl.txt" ? "LF" : "CRLF";
            if (table.Source.LineEnding != expectedLineEnding || !table.Source.FinalLineEnding) throw Bad("line_ending_identity");
            var rows = new List<SourceNativeItemBaseScalarInitialWriteRow>();
            foreach (var declaration in table.Rows)
            {
                if (declaration.Status != SourceNativeItemDeclarationStatus.DeclaredKey)
                {
                    rows.Add(new(declaration, SourceNativeItemBaseScalarInitialWriteStatus.UnsupportedKeyDeclaration, null, null));
                    continue;
                }
                var cells = declaration.RawConfiguration.GetProperty("cells");
                var column5 = ReadField(5, cells.GetArrayLength() >= 5 ? cells[4].GetString() : null);
                var column6 = ReadField(6, cells.GetArrayLength() >= 6 ? cells[5].GetString() : null);
                var status = column5.InitialStoredBits.HasValue && column6.InitialStoredBits.HasValue
                    ? SourceNativeItemBaseScalarInitialWriteStatus.InitialWriteEvidence
                    : SourceNativeItemBaseScalarInitialWriteStatus.UnsupportedScalarDomain;
                rows.Add(new(declaration, status, column5, column6));
            }
            tables.Add(new(table, Array.AsReadOnly(rows.ToArray())));
        }
        var result = new SourceNativeItemBaseScalarInitialWriteConfiguration(declarations, tables);
        if (result.Tables.Count != 29 || result.Rows.Count != 30343 || result.InitialWriteRows != 30216 ||
            result.CanonicalInitialWriteRows != 30132 || result.NativeOnlyInitialWriteRows != 84 || result.UnsupportedKeyRows != 127)
            throw Bad("pinned_coverage");
        return result;
    }

    internal static SourceNativeItemBaseScalarInitialWriteField ReadField(int column, string? raw)
    {
        if (column is not (5 or 6)) throw Bad("physical_column");
        SourceNativeItemBaseScalarParseStatus status;
        int? parsed = null, getter = null;
        if (raw is null) status = SourceNativeItemBaseScalarParseStatus.UnsupportedMissingColumn;
        else if (raw.Length == 0) { status = SourceNativeItemBaseScalarParseStatus.EmptyCellDefaultZero; getter = 0; }
        else if (int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) &&
            value.ToString(CultureInfo.InvariantCulture) == raw)
        { status = SourceNativeItemBaseScalarParseStatus.CanonicalSignedInt32; parsed = value; getter = value; }
        else status = SourceNativeItemBaseScalarParseStatus.UnsupportedIntegerDomain;
        uint? bits = getter.HasValue ? column == 5 ? unchecked((ushort)getter.Value) : unchecked((uint)getter.Value) : null;
        return new(column, raw, status, parsed, getter, getter, column == 5 ? 0xac : 0xa8, 32,
            column == 5 ? 0x4cc : 0x4d0, column == 5 ? 16 : 32, bits);
    }
    private static InvalidDataException Bad(string reason) => new("native_item_base_scalar_initial_write_" + reason);
}
