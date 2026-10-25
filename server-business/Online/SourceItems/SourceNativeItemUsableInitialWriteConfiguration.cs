using System.Collections.ObjectModel;
using System.Globalization;

namespace Jianxia2.BusinessHost.SourceItems;

public enum SourceNativeItemUsableIntegerStatus
{
    EmptyCellDefaultZero, CanonicalSignedInt32, UnsupportedMissingColumn, UnsupportedIntegerDomain
}
public enum SourceNativeItemUsableInitialWriteStatus { InitialWriteEvidence, UnsupportedIntegerDomain }
public enum SourceNativeItemUsableTemplateArithmetic { IdentityInt32, Wrap32Multiply18, Wrap32Subtract1 }
public enum SourceNativeItemUsableConstructorArithmetic { IdentityInt32, Wrap32Add1 }
public sealed record SourceNativeItemUsableStoredWrite(int ItemOffset, int WidthBits, uint InstructionAddress, uint? StoredBits);
public sealed record SourceNativeItemUsableInitialWriteField(int PhysicalColumn, string? RawText,
    SourceNativeItemUsableIntegerStatus ParseStatus, int? StrictParsedInt32, int? GetterInt32,
    uint ProducerCallAddress, int TemplateOffset, int TemplateWidthBits,
    SourceNativeItemUsableTemplateArithmetic TemplateArithmetic, int? TemplateInt32,
    SourceNativeItemUsableConstructorArithmetic ConstructorArithmetic, int? ConstructorInt32,
    IReadOnlyList<SourceNativeItemUsableStoredWrite> InitialWrites);
public enum SourceNativeItemUsableConditionalWritePredicate { Column18StoredLow16Nonzero, Column18StoredSigned16Positive }
public sealed record SourceNativeItemUsableConditionalWrite(int ItemOffset, int WidthBits, uint InstructionAddress,
    SourceNativeItemUsableConditionalWritePredicate Predicate, bool? PredicateReached, bool? BranchTaken, uint? WrittenBits);
public sealed record SourceNativeItemUsableInitialWriteRow(SourceNativeItemTemplateKeyRow Declaration,
    SourceNativeItemUsableInitialWriteStatus Status, IReadOnlyList<SourceNativeItemUsableInitialWriteField> Fields,
    IReadOnlyList<SourceNativeItemUsableConditionalWrite> ConditionalWrites)
{
    public string Precondition => SourceNativeItemUsableInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition;
    public SourceNativeItemUnprovenOutcome LaterFinalState => SourceNativeItemUnprovenOutcome.Unknown;
    public bool RuntimeEnabled => false;
}

/// <summary>
/// usable.txt genre1 columns16/17/18/28 only, as initial source-derived constructor writes.
/// Native offsets/arithmetic/bit widths are evidence, not gameplay units, effect execution or admission.
/// Excludes the three genre2 rows; preserves exact declaration ownership and every duplicate.
/// </summary>
public sealed class SourceNativeItemUsableInitialWriteConfiguration
{
    public const string SourcePath = "settings/item/usable.txt";
    public const string SourceSha256 = "3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7";
    public const string SourceGitBlob = "55597aab9f4d748a925bdc056cccb6c22c6d3dcb";
    public const string PinnedBytesAndSelectionPrecondition = "if_exact_pinned_untransformed_bytes_load_and_this_declaration_template_is_selected_constructor_genre_argument_is_1_not_a_load_or_winner_claim";
    public const string EvidenceScope = "usable_genre1_initial_write_metadata_only_no_gameplay_units_effect_resolution_or_later_final_state";
    private static readonly Lazy<SourceNativeItemUsableInitialWriteConfiguration> current = new(() => Load(SourceNativeItemTemplateKeyConfiguration.Current));
    public static SourceNativeItemUsableInitialWriteConfiguration Current => current.Value;
    public SourceNativeItemTemplateKeyConfiguration Declarations { get; }
    public SourceNativeItemTemplateKeyTable SourceTable { get; }
    public IReadOnlyList<SourceNativeItemUsableInitialWriteRow> Rows { get; }
    public IReadOnlyList<SourceNativeItemTemplateKeyRow> ExcludedGenre2Declarations { get; }
    public bool RuntimeEnabled => false;
    private readonly IReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemUsableInitialWriteRow> owned;

    private SourceNativeItemUsableInitialWriteConfiguration(SourceNativeItemTemplateKeyConfiguration declarations,
        SourceNativeItemTemplateKeyTable table, List<SourceNativeItemUsableInitialWriteRow> rows,
        List<SourceNativeItemTemplateKeyRow> excluded)
    {
        Declarations = declarations; SourceTable = table;
        Rows = Array.AsReadOnly(rows.ToArray()); ExcludedGenre2Declarations = Array.AsReadOnly(excluded.ToArray());
        var index = new Dictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemUsableInitialWriteRow>(ReferenceEqualityComparer.Instance);
        foreach (var row in Rows) index.Add(row.Declaration, row);
        owned = new ReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemUsableInitialWriteRow>(index);
    }
    public SourceNativeItemUsableInitialWriteRow ForDeclaration(SourceNativeItemTemplateKeyRow declaration) =>
        owned.TryGetValue(declaration, out var found) ? found : throw Bad("declaration_not_owned_in_genre1_domain");
    public IReadOnlyList<SourceNativeItemUsableInitialWriteRow> FindParsedDeclarations(SourceDropItemTuple key) =>
        Array.AsReadOnly(Declarations.FindParsedDeclarations(key).Where(owned.ContainsKey).Select(ForDeclaration).ToArray());
    public IReadOnlyList<SourceNativeItemUsableInitialWriteRow> FindStoredDeclarations(SourceNativeItemStoredKey key) =>
        Array.AsReadOnly(Declarations.FindStoredDeclarations(key).Where(owned.ContainsKey).Select(ForDeclaration).ToArray());

    internal static SourceNativeItemUsableInitialWriteConfiguration Load(SourceNativeItemTemplateKeyConfiguration declarations)
    {
        var table = declarations.Tables.Single(t => t.Source.SourcePath == SourcePath);
        var pin = table.Source;
        if (pin.SourceSha256 != SourceSha256 || pin.GitBlobSha1 != SourceGitBlob || pin.SourceBytes != 115583 ||
            pin.LineEnding != "CRLF" || !pin.FinalLineEnding || pin.PhysicalRowsIncludingHeader != 481 ||
            pin.DeclaredRows != 480 || pin.UnsupportedRows != 0 || pin.InitializerOrder != 6)
            throw Bad("table_identity");
        var rows = new List<SourceNativeItemUsableInitialWriteRow>(); var excluded = new List<SourceNativeItemTemplateKeyRow>();
        foreach (var declaration in table.Rows)
        {
            if (declaration.Status != SourceNativeItemDeclarationStatus.DeclaredKey ||
                declaration.ParsedInt32Tuple is not { } key || declaration.CanonicalSourceKey != key ||
                declaration.InitializerStoredKey?.AsTuple != key) throw Bad("declaration_identity");
            if (key.Genre == 2) { excluded.Add(declaration); continue; }
            if (key.Genre != 1) throw Bad("genre_domain");
            var cells = declaration.RawConfiguration.GetProperty("cells");
            var fields = Array.AsReadOnly(new[] { 16, 17, 18, 28 }.Select(column =>
                ReadField(column, cells.GetArrayLength() >= column ? cells[column - 1].GetString() : null)).ToArray());
            var conditional = ReadConditionalWrites(fields[2]);
            rows.Add(new(declaration, fields.All(f => f.ConstructorInt32.HasValue)
                ? SourceNativeItemUsableInitialWriteStatus.InitialWriteEvidence : SourceNativeItemUsableInitialWriteStatus.UnsupportedIntegerDomain,
                fields, conditional));
        }
        if (rows.Count != 477 || rows.Any(r => r.Status != SourceNativeItemUsableInitialWriteStatus.InitialWriteEvidence) ||
            excluded.Count != 3 || !excluded.Select(r => r.PhysicalLine).SequenceEqual(new[] { 462, 463, 464 }) ||
            !excluded.Select(r => r.ParsedInt32Tuple!.Value).SequenceEqual(new[] { new SourceDropItemTuple(2, 0, 417), new(2, 0, 418), new(2, 0, 419) }))
            throw Bad("pinned_coverage");
        return new(declarations, table, rows, excluded);
    }

    internal static SourceNativeItemUsableInitialWriteField ReadField(int column, string? raw)
    {
        if (column is not (16 or 17 or 18 or 28)) throw Bad("physical_column");
        SourceNativeItemUsableIntegerStatus status; int? parsed = null, getter = null;
        if (raw is null) status = SourceNativeItemUsableIntegerStatus.UnsupportedMissingColumn;
        else if (raw.Length == 0) { status = SourceNativeItemUsableIntegerStatus.EmptyCellDefaultZero; getter = 0; }
        else if (int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) &&
            value.ToString(CultureInfo.InvariantCulture) == raw)
        { status = SourceNativeItemUsableIntegerStatus.CanonicalSignedInt32; parsed = value; getter = value; }
        else status = SourceNativeItemUsableIntegerStatus.UnsupportedIntegerDomain;
        int? template = getter.HasValue ? column switch { 16 => unchecked(getter.Value * 18), 17 => unchecked(getter.Value - 1), _ => getter.Value } : null;
        int? constructor = template.HasValue ? column == 17 ? unchecked(template.Value + 1) : template.Value : null;
        uint? bits = constructor.HasValue ? column == 16 ? unchecked((uint)constructor.Value) : unchecked((ushort)constructor.Value) : null;
        SourceNativeItemUsableStoredWrite[] writes = column switch
        {
            16 => [new(0x204,32,0x77b8a1,bits),new(0x228,32,0x77b92c,bits),new(0x70,32,0x77b99e,bits)],
            17 => [new(0x90,16,0x77b9b0,bits)], 18 => [new(0x84,16,0x77b9c3,bits)],
            _ => [new(0x9c,16,0x77ba18,bits)]
        };
        return new(column, raw, status, parsed, getter,
            column switch { 16 => 0x78b8bc, 17 => 0x78b91b, 18 => 0x78b9dd, _ => 0x78bdf3 },
            column switch { 16 => 0xd4, 17 => 0xd8, 18 => 0xdc, _ => 0xf0 }, 32,
            column switch { 16 => SourceNativeItemUsableTemplateArithmetic.Wrap32Multiply18, 17 => SourceNativeItemUsableTemplateArithmetic.Wrap32Subtract1, _ => SourceNativeItemUsableTemplateArithmetic.IdentityInt32 }, template,
            column == 17 ? SourceNativeItemUsableConstructorArithmetic.Wrap32Add1 : SourceNativeItemUsableConstructorArithmetic.IdentityInt32,
            constructor, Array.AsReadOnly(writes));
    }
    internal static IReadOnlyList<SourceNativeItemUsableConditionalWrite> ReadConditionalWrites(SourceNativeItemUsableInitialWriteField column18)
    {
        if (column18.PhysicalColumn != 18) throw Bad("conditional_column");
        uint? bits = column18.InitialWrites[0].StoredBits;
        bool? nonzero = bits.HasValue ? bits.Value != 0 : null;
        bool? positive = bits.HasValue ? unchecked((short)bits.Value) > 0 : null;
        // A skipped store is NOT a zero write or a claim about the final value at that offset.
        return Array.AsReadOnly(new[] {
            new SourceNativeItemUsableConditionalWrite(0x221,8,0x77b9e4,SourceNativeItemUsableConditionalWritePredicate.Column18StoredLow16Nonzero,bits.HasValue ? true : null,nonzero,nonzero == true ? 1u : null),
            new SourceNativeItemUsableConditionalWrite(0x1fd,8,0x77ba05,SourceNativeItemUsableConditionalWritePredicate.Column18StoredSigned16Positive,nonzero,positive,positive == true ? 1u : null)
        });
    }
    private static InvalidDataException Bad(string reason) => new("native_item_usable_initial_write_" + reason);
}
