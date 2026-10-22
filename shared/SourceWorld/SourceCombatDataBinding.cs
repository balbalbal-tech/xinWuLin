using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared.SourceWorld;

/// <summary>Immutable, source-evidenced scalar metadata. AttributeId is evidence, not a write request.</summary>
public sealed class SourceCombatScalarBinding
{
    public int Column { get; }
    public string Header { get; }
    public string RawValue { get; }
    public int Value { get; }
    public int Minimum { get; }
    public int Maximum { get; }
    public string Conversion { get; }
    public int TemplateOffset { get; }
    public int AttributeId { get; }
    public string LoaderEvidence { get; }
    public string InitializationEvidence { get; }
    public string Meaning { get; }
    public SourceFieldKnowledge Knowledge => SourceFieldKnowledge.BoundSource;
    public bool UsedSourceDefault => false;

    internal SourceCombatScalarBinding(int column, string header, string raw, int bits, int offset, int attribute,
        string loader, string initializer, string meaning)
    {
        Column = column; Header = header; RawValue = raw;
        Minimum = bits == 8 ? sbyte.MinValue : short.MinValue;
        Maximum = bits == 8 ? sbyte.MaxValue : short.MaxValue;
        Conversion = FormattableString.Invariant($"NEW strict ASCII [+-]?[0-9]+; signed int{bits} representable domain [{Minimum},{Maximum}]; reject empty, whitespace and overflow; no native truncation or default");
        Value = ParseStrict(raw, Minimum, Maximum, column);
        TemplateOffset = offset; AttributeId = attribute;
        LoaderEvidence = loader; InitializationEvidence = initializer; Meaning = meaning;
    }

    // Internal so the isolated test assembly can exercise the exact parser independently of the immutable table pin.
    internal static int ParseStrict(string raw, int min, int max, int column)
    {
        if (string.IsNullOrEmpty(raw)) throw Bad("empty_column_" + column);
        int start = raw[0] is '+' or '-' ? 1 : 0;
        if (start == raw.Length || raw.AsSpan(start).ContainsAnyExceptInRange('0', '9') ||
            !int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
            throw Bad("integer_column_" + column);
        if (value < min || value > max) throw Bad("range_column_" + column);
        return value;
    }
    private static SourceSpawnDescriptorException Bad(string code) => new("source_combat_" + code);
}

/// <summary>
/// A0 NEW read-only sidecar for eight proven original GS scalar consumers. This is not combat, an attribute
/// owner, an actor, a formula, a world target or a wire contract. No runtime services or native memory are accepted.
/// The original display/template identity remains untouched. No name/prototype-specific mapping is used.
/// </summary>
public sealed class SourceCombatDataBinding
{
    public const string ContractVersion = "source-combat-data-a0-v1";
    public const string PinnedSourceRevisionSha1 = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string PinnedTableSha256 = "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
    public const string PinnedTableGitBlob = "5e5d855977571fe3d577b615a24ab88ab1d15c57";
    public const string PinnedTablePath = "\\settings\\npcs.txt";
    public const int PinnedTableByteCount = 699994;
    public const string RowHashPolicy = "SHA256 of exact original GBK row bytes excluding CRLF, retaining the empty final column";
    private const string HeaderSha256 = "f50f41c33444a4a1dd9549d0100bb61a3b48566421d4d88dbaa498cf5a5a175a";

    public int SchemaVersion => 1;
    public string BindingContract => ContractVersion;
    public string SourceRepository => "https://github.com/balbalbal-tech/gs";
    public string SourceRevisionSha1 { get; }
    public string TablePath { get; }
    public string TableSha256 { get; }
    public string TableGitBlob => PinnedTableGitBlob;
    public int TableByteCount => PinnedTableByteCount;
    public int PhysicalLine { get; }
    public string RowSha256 { get; }
    public string SourceTemplateKey { get; }
    public uint SourceTemplateLookupHash { get; }
    public string SourceMapIdentitySha256 { get; }
    public string SourceIdentitySha256 { get; }
    public string ExistingTemplateIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public IReadOnlyList<SourceRawTemplateField> Raw54 { get; }
    public IReadOnlyList<SourceCombatScalarBinding> Fields { get; }
    public sbyte DefenseElement => checked((sbyte)Fields[0].Value);
    public sbyte AttackElement => checked((sbyte)Fields[1].Value);
    public short HitInput => checked((short)Fields[2].Value);
    public short DodgeInput => checked((short)Fields[3].Value);
    public short PhysicalDefense => checked((short)Fields[4].Value);
    public short PhysicalDefensePercentInput => checked((short)Fields[5].Value);
    public short InternalDefense => checked((short)Fields[6].Value);
    public short InternalDefensePercentInput => checked((short)Fields[7].Value);
    public bool Activatable => false;
    public bool NativeAttributeWrites => false;
    public bool BasicDamage => false;
    public bool SkillDamage => false;
    public bool AI => false;
    public bool Drops => false;
    public bool Respawn => false;

    private SourceCombatDataBinding(SourceBoundTemplate source, SourceRawTemplateField[] raw)
    {
        SourceRevisionSha1 = source.Map.RevisionSha1; TablePath = source.TemplateTable.VirtualPath;
        TableSha256 = source.TemplateTable.Sha256; PhysicalLine = source.TemplatePhysicalLine;
        RowSha256 = source.TemplateRowSha256; SourceTemplateKey = source.SourceTemplateKey;
        SourceTemplateLookupHash = source.SourceTemplateLookupHash;
        SourceMapIdentitySha256 = source.Map.IdentitySha256;
        SourceIdentitySha256 = source.SourceIdentitySha256; ExistingTemplateIdentitySha256 = source.IdentitySha256;
        Raw54 = Array.AsReadOnly(raw);
        SourceCombatScalarBinding Bind(int col, int bits, int offset, int attribute, string loader, string init, string meaning)
            => new(col, raw[col - 1].Header, raw[col - 1].RawValue, bits, offset, attribute, loader, init, meaning);
        Fields = Array.AsReadOnly(new[] {
            Bind(3, 8, 0x4c, 0x9b, "template-load.asm:133-147; 5f714d/5f715d", "npc-init.asm:192-201; 5ad6eb..5ad70c", "Defense element; not camp"),
            Bind(4, 8, 0x4d, 0x9c, "template-load.asm:148-162; 5f718e/5f719e", "npc-init.asm:182-191; 5ad6c1..5ad6e2", "Attack element; not NPC kind"),
            Bind(13, 16, 0x60, 0x2a, "template-load.asm:251-265; 5f7345/5f7355", "npc-init.asm:371-380; 5ad9dc..5ad9fb", "Hit scalar input; not a proven probability"),
            Bind(15, 16, 0x64, 0x30, "template-load.asm:281-295; 5f73c9/5f73d9", "npc-init.asm:381-390; 5ada04..5ada23", "Dodge scalar input"),
            Bind(19, 16, 0x72, 0x1b, "template-load.asm:351-365; 5f7505/5f7515", "npc-init.asm:246-255,266-269; 5ad7cf..5ad7ee/5ad827", "Physical defense scalar; cache +1820 observed"),
            Bind(20, 16, 0x74, 0x9e, "template-load.asm:366-380; 5f7547/5f7557", "npc-init.asm:256-265,295-304; 5ad7f7..5ad816", "Physical defense percent-named source input; formula UNKNOWN; packed cache +1822 observed"),
            Bind(21, 16, 0x76, 0x1a, "template-load.asm:381-395; 5f7589/5f7599", "npc-init.asm:270-279,290-294; 5ad832..5ad851/5ad88d", "Internal defense scalar; cache +181c observed"),
            Bind(22, 16, 0x78, 0x9d, "template-load.asm:396-410; 5f75cb/5f75db", "npc-init.asm:280-289,295-304; 5ad85a..5ad879", "Internal defense percent-named source input; formula UNKNOWN; packed cache +1822 observed")
        });
        IdentitySha256 = Digest(w => {
            w.Write(ContractVersion); w.Write(SchemaVersion); w.Write(SourceRepository); w.Write(SourceRevisionSha1);
            w.Write(TablePath); w.Write(TableSha256); w.Write(TableGitBlob); w.Write(TableByteCount);
            w.Write(PhysicalLine); w.Write(RowSha256); w.Write(RowHashPolicy); w.Write(SourceTemplateKey); w.Write(SourceTemplateLookupHash);
            w.Write(SourceMapIdentitySha256); w.Write(SourceIdentitySha256); w.Write(ExistingTemplateIdentitySha256);
            w.Write(Fields.Count);
            foreach (var f in Fields) {
                w.Write(f.Column); w.Write(f.Header); w.Write(f.RawValue); w.Write(f.Value); w.Write(f.Minimum); w.Write(f.Maximum);
                w.Write(f.Conversion); w.Write(f.TemplateOffset); w.Write(f.AttributeId); w.Write(f.LoaderEvidence);
                w.Write(f.InitializationEvidence); w.Write(f.Meaning);
            }
        });
    }

    /// <summary>
    /// Requires a SourceBoundTemplate AND the exact pinned original table bytes. A caller-supplied row hash alone
    /// is not evidence of table membership. The witness is copied before hashing and is never retained or exposed.
    /// This pins original table content, not repository provenance beyond the audited content/revision association.
    /// </summary>
    public static SourceCombatDataBinding Create(SourceBoundTemplate source, ReadOnlySpan<byte> originalTableBytes)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Map.RevisionSha1 != PinnedSourceRevisionSha1 || source.TemplateTable.VirtualPath != PinnedTablePath ||
            source.TemplateTable.Sha256 != PinnedTableSha256 || source.TemplateTable.ByteCount != PinnedTableByteCount)
            throw Bad("source_pin");
        if (originalTableBytes.Length != PinnedTableByteCount) throw Bad("table_byte_count");
        byte[] table = originalTableBytes.ToArray();
        if (Sha(table) != PinnedTableSha256) throw Bad("table_sha256");
        var raw = source.RawFields.Select(f => new SourceRawTemplateField(f.Column, f.Header, f.RawValue, f.Knowledge)).ToArray();
        if (raw.Length != 54 || raw.Where((f, i) => f.Column != i + 1).Any()) throw Bad("raw_54_columns");
        byte[]? header = null, row = null; int start = 0, physical = 1;
        for (int i = 0; i < table.Length; i++) {
            if (table[i] != 10) continue;
            if (i == start || table[i - 1] != 13) throw Bad("table_crlf");
            if (physical == 1) header = table.AsSpan(start, i - start - 1).ToArray();
            if (physical == source.TemplatePhysicalLine) row = table.AsSpan(start, i - start - 1).ToArray();
            start = i + 1; physical++;
        }
        if (start < table.Length && physical == source.TemplatePhysicalLine) row = table.AsSpan(start).ToArray();
        if (header is null || Sha(header) != HeaderSha256) throw Bad("header_sha256");
        if (source.TemplatePhysicalLine < 2 || row is null) throw Bad("physical_line");
        if (Sha(row) != source.TemplateRowSha256) throw Bad("row_sha256_or_line");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[] headers = gbk.GetString(header).Split('\t'), cells = gbk.GetString(row).Split('\t');
        if (headers.Length != 54 || cells.Length != 54 || !gbk.GetBytes(string.Join('\t', cells)).AsSpan().SequenceEqual(row))
            throw Bad("row_encoding_or_shape");
        for (int i = 0; i < 54; i++)
            if (raw[i].Header != headers[i] || raw[i].RawValue != cells[i]) throw Bad("raw_header_or_cell_" + (i + 1));
        if (source.SourceTemplateKey != cells[0] || source.SourceTemplateLookupHash != NativeTemplateHash(gbk.GetBytes(cells[0])))
            throw Bad("source_key_hash");
        return new(source, raw);
    }

    // Same source-evidenced 0x4b306a algorithm as New_GsSpawnCatalogReader.NativeTemplateHash.
    // Deliberately no Shared -> server assembly dependency, ASCII lowercase only and signed GBK bytes.
    private static uint NativeTemplateHash(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty) return 0;
        uint value = 0;
        for (int i = 0; i < bytes.Length; i++) {
            byte c = bytes[i]; if (c is >= 65 and <= 90) c += 32;
            int signed = c < 128 ? c : c - 256;
            value = unchecked(value + (uint)((i + 1) * signed));
            if (value >= 0x8000000b) value -= 0x8000000b;
            value = unchecked(0U - 17U * value);
        }
        return value ^ 0x12345678;
    }
    private static string Sha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Digest(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true)) write(writer);
        return Sha(stream.ToArray());
    }
    private static SourceSpawnDescriptorException Bad(string code) => new("source_combat_" + code);
}
