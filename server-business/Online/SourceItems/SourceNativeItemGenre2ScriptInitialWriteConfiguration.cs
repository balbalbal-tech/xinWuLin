using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Jianxia2.BusinessHost.SourceItems;

public enum SourceNativeItemScriptInitialWriteBranch { EmptyTemplateDirectZero, NonemptyTemplateHashCall }

/// <summary>Exact source bytes and conditional initial bits, not a resolved script file or signed script ID.</summary>
public sealed record SourceNativeItemScriptInitialWriteField(string AuthoredScriptFieldText,
    string RawBytesHex, int RawByteCount, int GetterResult, bool EmptyDefaultFallback,
    int RawCopyBytesBeforeForcedNull, int ForcedNullByteOffset, bool WasTruncated,
    string TemplatePayloadBytesHex, string TemplateCStringBytesHex, string HashInputBytesHex,
    SourceNativeItemScriptInitialWriteBranch Branch, uint InitialStoredBits)
{
    public int PhysicalColumn => 24;
    public string SourceEncoding => "gb18030";
    public uint ProducerCallAddress => 0x78bc82;
    public int GetterCapacityBytes => 80;
    public int MaximumPayloadBytes => 79;
    public int FirstNullByteOffset => TemplatePayloadBytesHex.Length / 2;
    public string TemplateProjection => "payload_and_first_null_only_not_full_80byte_buffer";
    public int TemplateOffset => 0x58;
    public int ItemOffset => 0x574;
    public int InitialStoredWidthBits => 32;
    public bool HashCalled => Branch == SourceNativeItemScriptInitialWriteBranch.NonemptyTemplateHashCall;
    public uint? HashCallAddress => HashCalled ? 0x77b212u : null;
    public uint? HashRoutineAddress => HashCalled ? 0xf5680bu : null;
    public uint StoreAddress => HashCalled ? 0x77b21eu : 0x77b22du;
}

public sealed record SourceNativeItemGenre2ScriptInitialWriteRow(SourceNativeItemTemplateKeyRow Declaration,
    SourceNativeItemScriptInitialWriteField Field)
{
    public string Precondition => SourceNativeItemGenre2ScriptInitialWriteConfiguration.PinnedBytesAndSelectionPrecondition;
    public SourceNativeItemUnprovenOutcome ScriptFileExistence => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome ScriptRegistrationOrExecution => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome LaterFinalState => SourceNativeItemUnprovenOutcome.Unknown;
    public bool RuntimeEnabled => false;
}

public sealed record SourceNativeItemScriptIdentityGroup(string Identity,
    IReadOnlyList<SourceNativeItemGenre2ScriptInitialWriteRow> Rows);

/// <summary>
/// Owned genre-2 declarations only: column 24 to template +58, then conditional constructor initial +574.
/// Byte-oriented evidence, not executable Lua, file resolution, gameplay admission or a duplicate winner.
/// All identity groups retain declaration order; no Unicode/path normalization of the authored field.
/// </summary>
public sealed class SourceNativeItemGenre2ScriptInitialWriteConfiguration
{
    public const string PinnedBytesAndSelectionPrecondition = "if_exact_pinned_untransformed_bytes_load_and_this_owned_genre2_declaration_template_is_selected_not_a_load_or_winner_claim";
    public const string EvidenceScope = "genre2_authored_script_field_bytes_and_conditional_constructor_initial_hash_only_not_file_resolution_execution_or_later_final_state";
    private static readonly Lazy<SourceNativeItemGenre2ScriptInitialWriteConfiguration> current =
        new(() => Load(SourceNativeItemTemplateKeyConfiguration.Current));
    public static SourceNativeItemGenre2ScriptInitialWriteConfiguration Current => current.Value;
    public SourceNativeItemTemplateKeyConfiguration Declarations { get; }
    public IReadOnlyList<SourceNativeItemGenre2ScriptInitialWriteRow> Rows { get; }
    public IReadOnlyList<SourceNativeItemTemplateKeyRow> ExcludedDeclarations { get; }
    public int CanonicalRows => Rows.Count(r => r.Declaration.CanonicalSourceKey.HasValue);
    public int NativeOnlyRows => Rows.Count - CanonicalRows;
    public bool RuntimeEnabled => false;
    // Repeated identical declarations are not collisions, but must not be deduplicated either.
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> RawTextDuplicateGroups { get; }
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> TemplatePayloadDuplicateGroups { get; }
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> InitialHashDuplicateGroups { get; }
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> TruncationCollisionGroups { get; }
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> ByteFoldAliasGroups { get; }
    public IReadOnlyList<SourceNativeItemScriptIdentityGroup> HashCollisionGroups { get; }
    private readonly IReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemGenre2ScriptInitialWriteRow> owned;

    private SourceNativeItemGenre2ScriptInitialWriteConfiguration(SourceNativeItemTemplateKeyConfiguration declarations,
        List<SourceNativeItemGenre2ScriptInitialWriteRow> rows, List<SourceNativeItemTemplateKeyRow> excluded)
    {
        Declarations = declarations; Rows = Array.AsReadOnly(rows.ToArray());
        ExcludedDeclarations = Array.AsReadOnly(excluded.ToArray());
        var index = new Dictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemGenre2ScriptInitialWriteRow>(ReferenceEqualityComparer.Instance);
        foreach (var row in Rows) index.Add(row.Declaration, row);
        owned = new ReadOnlyDictionary<SourceNativeItemTemplateKeyRow, SourceNativeItemGenre2ScriptInitialWriteRow>(index);
        RawTextDuplicateGroups = Groups(Rows, r => r.Field.AuthoredScriptFieldText);
        TemplatePayloadDuplicateGroups = Groups(Rows, r => r.Field.TemplatePayloadBytesHex);
        InitialHashDuplicateGroups = Groups(Rows, r => r.Field.InitialStoredBits.ToString("x8", CultureInfo.InvariantCulture));
        TruncationCollisionGroups = Collisions(TemplatePayloadDuplicateGroups, r => r.Field.RawBytesHex);
        ByteFoldAliasGroups = Collisions(Groups(Rows, r => r.Field.HashInputBytesHex), r => r.Field.TemplatePayloadBytesHex);
        // Distinguish the empty direct-zero branch from a hypothetical nonempty hash yielding zero.
        HashCollisionGroups = Collisions(InitialHashDuplicateGroups, r => r.Field.Branch + ":" + r.Field.HashInputBytesHex);
    }

    public SourceNativeItemGenre2ScriptInitialWriteRow ForDeclaration(SourceNativeItemTemplateKeyRow declaration) =>
        owned.TryGetValue(declaration, out var row) ? row : throw Bad("declaration_not_owned_in_genre2_domain");
    public IReadOnlyList<SourceNativeItemGenre2ScriptInitialWriteRow> FindParsedDeclarations(SourceDropItemTuple key) =>
        Array.AsReadOnly(Declarations.FindParsedDeclarations(key).Where(owned.ContainsKey).Select(ForDeclaration).ToArray());
    public IReadOnlyList<SourceNativeItemGenre2ScriptInitialWriteRow> FindStoredDeclarations(SourceNativeItemStoredKey key) =>
        Array.AsReadOnly(Declarations.FindStoredDeclarations(key).Where(owned.ContainsKey).Select(ForDeclaration).ToArray());

    internal static SourceNativeItemGenre2ScriptInitialWriteConfiguration Load(SourceNativeItemTemplateKeyConfiguration declarations)
    {
        var rows = new List<SourceNativeItemGenre2ScriptInitialWriteRow>();
        var excluded = new List<SourceNativeItemTemplateKeyRow>();
        foreach (var table in declarations.Tables)
        {
            // Explicit source identity, not detection or normalization. The owner verifies complete bytes and blobs.
            string expected = table.Source.SourcePath == "settings/item/left_pearl.txt" ? "LF" : "CRLF";
            if (table.Source.LineEnding != expected || !table.Source.FinalLineEnding) throw Bad("line_ending_identity");
            foreach (var declaration in table.Rows)
            {
                if (declaration.Status != SourceNativeItemDeclarationStatus.DeclaredKey || declaration.ParsedInt32Tuple?.Genre != 2)
                { excluded.Add(declaration); continue; }
                if (declaration.InitializerStoredKey?.Genre != 2) throw Bad("stored_genre_identity");
                var cells = declaration.RawConfiguration.GetProperty("cells");
                if (cells.GetArrayLength() < 24) throw Bad("missing_column");
                rows.Add(new(declaration, ReadField(cells[23].GetString())));
            }
        }
        if (rows.Count != 11275 || rows.Count(r => r.Declaration.CanonicalSourceKey.HasValue) != 11239 ||
            rows.Select(r => r.Declaration.Source.SourcePath).Distinct(StringComparer.Ordinal).Count() != 14 ||
            excluded.Count != 19068 || declarations.UnsupportedRows != 127 ||
            rows.Count(r => r.Field.HashCalled) != 8320 || rows.Any(r => r.Field.WasTruncated)) throw Bad("pinned_coverage");
        return new(declarations, rows, excluded);
    }

    internal static SourceNativeItemScriptInitialWriteField ReadField(string? raw)
    {
        if (raw is null || raw.IndexOfAny(['\0', '\t', '\r', '\n']) >= 0) throw Bad("cell_structure");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        byte[] bytes;
        try { bytes = encoding.GetBytes(raw); }
        catch (EncoderFallbackException e) { throw new InvalidDataException("native_item_genre2_script_initial_write_encoding", e); }
        int payloadLength = Math.Min(bytes.Length, 79);
        byte[] payload = bytes.AsSpan(0, payloadLength).ToArray();
        // Deliberately do not decode a truncated payload: byte 79 can split a multibyte source character.
        byte[] cString = new byte[payloadLength + 1]; payload.CopyTo(cString, 0);
        byte[] hashInput = FoldHashBytes(payload);
        bool empty = payloadLength == 0;
        return new(raw, Hex(bytes), bytes.Length, empty ? -1 : 1, empty,
            Math.Min(bytes.Length, 80), empty || bytes.Length >= 80 ? 79 : bytes.Length, bytes.Length >= 80,
            Hex(payload), Hex(cString), Hex(hashInput),
            empty ? SourceNativeItemScriptInitialWriteBranch.EmptyTemplateDirectZero : SourceNativeItemScriptInitialWriteBranch.NonemptyTemplateHashCall,
            empty ? 0u : HashFoldedBytes(hashInput));
    }

    internal static byte[] FoldHashBytes(ReadOnlySpan<byte> payload)
    {
        byte[] result = payload.ToArray();
        for (int i = 0; i < result.Length; i++)
            result[i] = result[i] is >= 0x41 and <= 0x5a ? (byte)(result[i] + 0x20) : result[i] == 0x2f ? (byte)0x5c : result[i];
        return result;
    }
    // 0xf5680b includes the final XOR even for empty input; the constructor skips that call for empty input.
    internal static uint HashFoldedBytes(ReadOnlySpan<byte> bytes)
    {
        uint state = 0;
        unchecked
        {
            for (int i = 0; i < bytes.Length && bytes[i] != 0; i++)
            {
                uint sum = state + (uint)((i + 1) * (sbyte)bytes[i]);
                if (sum >= 0x8000000bu) sum -= 0x8000000bu;
                state = 0u - (sum << 4) - sum;
            }
        }
        return state ^ 0x12345678u;
    }
    internal static IReadOnlyList<SourceNativeItemScriptIdentityGroup> Groups(
        IEnumerable<SourceNativeItemGenre2ScriptInitialWriteRow> rows, Func<SourceNativeItemGenre2ScriptInitialWriteRow, string> identity) =>
        Array.AsReadOnly(rows.GroupBy(identity, StringComparer.Ordinal).Where(g => g.Skip(1).Any())
            .Select(g => new SourceNativeItemScriptIdentityGroup(g.Key, Array.AsReadOnly(g.ToArray()))).ToArray());
    internal static IReadOnlyList<SourceNativeItemScriptIdentityGroup> Collisions(
        IReadOnlyList<SourceNativeItemScriptIdentityGroup> groups, Func<SourceNativeItemGenre2ScriptInitialWriteRow, string> distinctIdentity) =>
        Array.AsReadOnly(groups.Where(g => g.Rows.Select(distinctIdentity).Distinct(StringComparer.Ordinal).Skip(1).Any()).ToArray());
    private static string Hex(ReadOnlySpan<byte> bytes) => Convert.ToHexString(bytes).ToLowerInvariant();
    private static InvalidDataException Bad(string reason) => new("native_item_genre2_script_initial_write_" + reason);
}
