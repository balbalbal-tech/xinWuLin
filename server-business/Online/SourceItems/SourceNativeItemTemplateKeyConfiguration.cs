using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost.SourceItems;

public enum SourceNativeItemKeyFieldStatus { PinnedUnsignedAsciiInt32, UnsupportedMissingColumn, UnsupportedIntegerDomain }
public enum SourceNativeItemDeclarationStatus { DeclaredKey, UnsupportedKeyFields }
public enum SourceNativeItemUnprovenOutcome { Unknown }
public readonly record struct SourceNativeItemStoredKey(byte Genre, byte Detail, ushort Particular)
{
    public SourceDropItemTuple AsTuple => new(Genre, Detail, Particular);
}
public sealed record SourceNativeItemKeyField(int PhysicalColumn, string? RawText,
    SourceNativeItemKeyFieldStatus Status, int? ParsedInt32);
public sealed record SourceNativeItemTemplateTablePin(string SourcePath, int SourceBytes, string SourceSha256,
    string GitBlobSha1, int InitializerOrder, int PhysicalRowsIncludingHeader, int DeclaredRows,
    int UnsupportedRows, string LineEnding, bool FinalLineEnding);
public sealed record SourceNativeItemTemplateKeyRow(SourceNativeItemTemplateTablePin Source,
    SourceItemInitializerCall InitializerCall, int PhysicalLine, string RawRowSha256,
    IReadOnlyList<SourceNativeItemKeyField> SourceFields, SourceNativeItemDeclarationStatus Status,
    SourceDropItemTuple? ParsedInt32Tuple, SourceNativeItemStoredKey? InitializerStoredKey,
    SourceNativeItemLookupProjection? DownstreamLookupProjection, SourceDropItemTuple? CanonicalSourceKey,
    JsonElement RawConfiguration)
{
    public SourceNativeItemUnprovenOutcome LoadSuccess => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome RowEligibility => SourceNativeItemUnprovenOutcome.Unknown;
    public SourceNativeItemUnprovenOutcome NativeDuplicateOutcome => SourceNativeItemUnprovenOutcome.Unknown;
    public bool RuntimeEnabled => false;
}
public sealed record SourceNativeItemTemplateKeyTable(SourceNativeItemTemplateTablePin Source,
    SourceItemInitializerCall InitializerCall, IReadOnlyList<string> SourceColumns,
    JsonElement RawHeader, IReadOnlyList<SourceNativeItemTemplateKeyRow> Rows);

/// <summary>
/// Fixed initializer common-loader key declarations, not a native map, a loading simulation or item admission.
/// Keeps canonical sourceKey untouched, including the four nonstandard-header tables.
/// </summary>
public sealed class SourceNativeItemTemplateKeyConfiguration
{
    public const string SourceRepository = "balbalbal-tech/gs";
    public const string SourceRevision = SourceDropItemInitializerReader.EvidenceRevision;
    public const string CanonicalExpandedSha256 = "a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7";
    public const string SupportedIntegerDomain = "nonempty_ascii_digits_only_with_int32_range_no_sign_whitespace_prefix_or_default";
    private static readonly Lazy<SourceNativeItemTemplateKeyConfiguration> current = new(() => Load(SourceItemConfiguration.Current));
    public static SourceNativeItemTemplateKeyConfiguration Current => current.Value;
    public IReadOnlyList<SourceNativeItemTemplateKeyTable> Tables { get; }
    public IReadOnlyList<SourceNativeItemTemplateKeyRow> Rows { get; }
    public int DeclaredRows { get; }
    public int UnsupportedRows => Rows.Count - DeclaredRows;
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "declarations_only_load_success_row_eligibility_native_duplicate_outcome_and_item_admission_unknown";
    private readonly IReadOnlyDictionary<SourceDropItemTuple, IReadOnlyList<SourceNativeItemTemplateKeyRow>> parsedKeys;
    private readonly IReadOnlyDictionary<SourceNativeItemStoredKey, IReadOnlyList<SourceNativeItemTemplateKeyRow>> storedKeys;

    private SourceNativeItemTemplateKeyConfiguration(List<SourceNativeItemTemplateKeyTable> tables)
    {
        Tables = Array.AsReadOnly(tables.ToArray());
        Rows = Array.AsReadOnly(tables.SelectMany(t => t.Rows).ToArray());
        var supported = Rows.Where(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey).ToArray();
        DeclaredRows = supported.Length;
        parsedKeys = new ReadOnlyDictionary<SourceDropItemTuple, IReadOnlyList<SourceNativeItemTemplateKeyRow>>(
            supported.GroupBy(r => r.ParsedInt32Tuple!.Value).ToDictionary(g => g.Key,
                g => (IReadOnlyList<SourceNativeItemTemplateKeyRow>)Array.AsReadOnly(g.ToArray())));
        storedKeys = new ReadOnlyDictionary<SourceNativeItemStoredKey, IReadOnlyList<SourceNativeItemTemplateKeyRow>>(
            supported.GroupBy(r => r.InitializerStoredKey!.Value).ToDictionary(g => g.Key,
                g => (IReadOnlyList<SourceNativeItemTemplateKeyRow>)Array.AsReadOnly(g.ToArray())));
    }
    // Both retain initializer-call order, then physical row order; neither selects a winner.
    public IReadOnlyList<SourceNativeItemTemplateKeyRow> FindParsedDeclarations(SourceDropItemTuple key) =>
        parsedKeys.TryGetValue(key, out var found) ? found : Array.Empty<SourceNativeItemTemplateKeyRow>();
    public IReadOnlyList<SourceNativeItemTemplateKeyRow> FindStoredDeclarations(SourceNativeItemStoredKey key) =>
        storedKeys.TryGetValue(key, out var found) ? found : Array.Empty<SourceNativeItemTemplateKeyRow>();

    internal static SourceNativeItemTemplateKeyConfiguration Load(SourceItemConfiguration canonical)
    {
        var document = canonical.Document;
        if (document.GetProperty("repository").GetString() != SourceRepository ||
            document.GetProperty("commit").GetString() != SourceRevision ||
            SourceItemConfiguration.TrustedRawSha256 != CanonicalExpandedSha256) throw Bad("corpus_identity");
        var allCalls = SourceDropItemInitializerReader.Calls;
        if (allCalls.Count != 30 || !allCalls.Select(c => c.Order).SequenceEqual(Enumerable.Range(0, 30)) ||
            allCalls.Count(c => c.LoaderAddress == SourceDropItemInitializerReader.CommonLoaderAddress) != 29 ||
            allCalls.Single(c => c.LoaderAddress != SourceDropItemInitializerReader.CommonLoaderAddress).SourcePath != "settings/item/surface.txt")
            throw Bad("initializer_shape");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("gb18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var result = new List<SourceNativeItemTemplateKeyTable>();
        foreach (var pin in Pins)
        {
            var call = allCalls[pin.InitializerOrder];
            if (call.SourcePath != pin.SourcePath || call.LoaderAddress != SourceDropItemInitializerReader.CommonLoaderAddress)
                throw Bad("initializer_pin");
            var matches = document.GetProperty("tables").EnumerateArray()
                .Where(t => t.GetProperty("sourcePath").GetString() == pin.SourcePath).ToArray();
            if (matches.Length != 1) throw Bad("table_missing_or_ambiguous");
            var table = matches[0];
            if (table.GetProperty("bytes").GetInt32() != pin.SourceBytes ||
                table.GetProperty("sha256").GetString() != pin.SourceSha256 ||
                table.GetProperty("gitBlob").GetString() != pin.GitBlobSha1 ||
                table.GetProperty("encoding").GetString() != "gb18030" ||
                table.GetProperty("format").GetString() != "tab-separated-physical-lines" ||
                table.GetProperty("status").GetString() != "raw-configuration-imported-no-capabilities" ||
                table.GetProperty("rows").GetArrayLength() != pin.PhysicalRowsIncludingHeader)
                throw Bad("table_pin");
            var columns = Array.AsReadOnly(table.GetProperty("columns").EnumerateArray().Select(c => c.GetString()!).ToArray());
            var rows = new List<SourceNativeItemTemplateKeyRow>();
            using var bytes = new MemoryStream(pin.SourceBytes);
            var newline = Encoding.ASCII.GetBytes(pin.LineEnding == "LF" ? "\n" : "\r\n");
            JsonElement header = default;
            int physicalLine = 0;
            foreach (var raw in table.GetProperty("rows").EnumerateArray())
            {
                if (raw.GetProperty("physicalLine").GetInt32() != ++physicalLine) throw Bad("physical_line");
                var cells = raw.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
                if (cells.Any(c => c is null || c.IndexOfAny(['\0', '\r', '\n', '\t']) >= 0)) throw Bad("cell_structure");
                byte[] rawBytes = encoding.GetBytes(string.Join("\t", cells));
                string rowHash = raw.GetProperty("rawRowSha256").GetString()!;
                if (Hash(rawBytes) != rowHash) throw Bad("raw_row_pin");
                if (physicalLine > 1) bytes.Write(newline);
                bytes.Write(rawBytes);
                if (bytes.Length > pin.SourceBytes) throw Bad("source_budget");
                if (physicalLine == 1)
                {
                    if (!cells.SequenceEqual(columns)) throw Bad("header_binding");
                    header = raw;
                    continue;
                }
                var fields = Array.AsReadOnly(Enumerable.Range(2, 3).Select(column => ReadField(column, cells)).ToArray());
                SourceDropItemTuple? parsed = fields.All(f => f.ParsedInt32.HasValue)
                    ? new(fields[0].ParsedInt32!.Value, fields[1].ParsedInt32!.Value, fields[2].ParsedInt32!.Value) : null;
                SourceNativeItemStoredKey? stored = parsed is { } key
                    ? new(unchecked((byte)key.Genre), unchecked((byte)key.Detail), unchecked((ushort)key.Particular)) : null;
                var canonicalKey = raw.GetProperty("sourceKey");
                SourceDropItemTuple? canonicalTuple = canonicalKey.ValueKind == JsonValueKind.Null ? null :
                    new(canonicalKey.GetProperty("genre").GetInt32(), canonicalKey.GetProperty("detail").GetInt32(), canonicalKey.GetProperty("particular").GetInt32());
                rows.Add(new(pin, call, physicalLine, rowHash, fields,
                    parsed.HasValue ? SourceNativeItemDeclarationStatus.DeclaredKey : SourceNativeItemDeclarationStatus.UnsupportedKeyFields,
                    parsed, stored, parsed?.ProjectNativeLookupKey(), canonicalTuple, raw));
            }
            if (pin.FinalLineEnding) bytes.Write(newline);
            byte[] sourceBytes = bytes.ToArray();
            if (sourceBytes.Length != pin.SourceBytes || Hash(sourceBytes) != pin.SourceSha256) throw Bad("source_bytes_pin");
            using var blob = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            blob.AppendData(Encoding.ASCII.GetBytes(FormattableString.Invariant($"blob {sourceBytes.Length}\0")));
            blob.AppendData(sourceBytes);
            if (Convert.ToHexString(blob.GetHashAndReset()).ToLowerInvariant() != pin.GitBlobSha1) throw Bad("source_blob_pin");
            if (rows.Count(r => r.Status == SourceNativeItemDeclarationStatus.DeclaredKey) != pin.DeclaredRows ||
                rows.Count(r => r.Status == SourceNativeItemDeclarationStatus.UnsupportedKeyFields) != pin.UnsupportedRows) throw Bad("table_coverage");
            result.Add(new(pin, call, columns, header, Array.AsReadOnly(rows.ToArray())));
        }
        var configuration = new SourceNativeItemTemplateKeyConfiguration(result);
        if (configuration.Tables.Count != 29 || configuration.Rows.Count != 30343 ||
            configuration.DeclaredRows != 30216 || configuration.UnsupportedRows != 127) throw Bad("coverage");
        return configuration;
    }
    private static SourceNativeItemKeyField ReadField(int column, string[] cells)
    {
        if (cells.Length < column) return new(column, null, SourceNativeItemKeyFieldStatus.UnsupportedMissingColumn, null);
        string raw = cells[column - 1];
        // This is a deliberately narrow declaration domain, not the native numeric parser.
        // A negative reader RETURN STATUS skips a row; that does not reject negative parsed values.
        return raw.Length > 0 && raw.All(c => c is >= '0' and <= '9') &&
            int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
            ? new(column, raw, SourceNativeItemKeyFieldStatus.PinnedUnsignedAsciiInt32, value)
            : new(column, raw, SourceNativeItemKeyFieldStatus.UnsupportedIntegerDomain, null);
    }
    private static string Hash(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    private static InvalidDataException Bad(string reason) => new("native_item_template_key_" + reason);

    // Exact fixed-revision source pins. No directory discovery, filename-family inference or header-name tuple parsing.
    public static IReadOnlyList<SourceNativeItemTemplateTablePin> Pins { get; } = Array.AsReadOnly(new SourceNativeItemTemplateTablePin[]
    {
        new("settings/item/book.txt", 81040, "f7208c755495b2018bebd0611b08ca8d26f7aa1adf070ea0bdeb6dc8865166bc", "e91595b73ad6776a441ef4cc75519721f9fb21bb", 0, 279, 273, 5, "CRLF", true),
        new("settings/item/cloth.txt", 824147, "250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6", "6ca6249ec88f42b7d788f3397bbf98d95263d31c", 1, 3647, 3639, 7, "CRLF", true),
        new("settings/item/cap.txt", 763350, "d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439", "1921fb4c1e72ff2c5547baa30a69057840f4518c", 2, 3452, 3444, 7, "CRLF", true),
        new("settings/item/weapon.txt", 671894, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "3b72aac497c8687abc3d743d7547ceb8c5904b3e", 3, 2773, 2738, 34, "CRLF", true),
        new("settings/item/shoe.txt", 729435, "f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea", "f790c63c0e633b1afc78c950ede0f4cb9b03bea7", 4, 3242, 3234, 7, "CRLF", true),
        new("settings/item/horse.txt", 60952, "df600ad11a587baf5ea010d653013bf8b4cae36ed4fb05e0c6cebe10ee72bcdb", "d0d0cdb65d5c1e30dc2da3dec01c778e7b9b3c59", 5, 289, 288, 0, "CRLF", true),
        new("settings/item/usable.txt", 115583, "3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7", "55597aab9f4d748a925bdc056cccb6c22c6d3dcb", 6, 481, 480, 0, "CRLF", true),
        new("settings/item/other.txt", 1917130, "06fb4e0834ff35e85a2d883ff4363c80422fc76ce2ae8533798ed862a7a31378", "9e3571b29c42198aedd71b76e5984ca1b6be45d5", 7, 7850, 7814, 35, "CRLF", true),
        new("settings/item/stone.txt", 277744, "78dc819c41594502911ac4becd0ea605730aeb81ae4a4bad4ac682a0e6cd00e3", "8a39b8a02a3eef5631dc77e183a05cc4930d90c8", 8, 1263, 1262, 0, "CRLF", true),
        new("settings/item/ring.txt", 481617, "a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448", "b6bd08d80bb7cc86d883544db5ef7707e36980d3", 9, 2121, 2108, 12, "CRLF", true),
        new("settings/item/fu.txt", 1930, "7831119ea3009ce1dd6bb14749d06f008f1670055d71481dcc335f92da96e81e", "6ec9ac3c85caafdcd5015099b956fa721a95024e", 10, 9, 8, 0, "CRLF", true),
        new("settings/item/quest.txt", 334979, "ac86bcdf2e2c5262da90306a66609b37b220cfab66901eaaf136e9c7fa8b78e5", "04ae9189bc726ac5a0d04ada3de9f90a7f1fa7db", 11, 1574, 1572, 1, "CRLF", true),
        new("settings/item/jue.txt", 68510, "2439ee75b43021c371709a7d4815b817467157269abbd3d8ebcd61ac26706a6e", "87f6976d7f2d304e986fda5c808f99b70749d80a", 12, 262, 261, 0, "CRLF", true),
        new("settings/item/gu_matrix.txt", 7726, "81b674b852df9460f90feb64b90287e433c25158b92dfcaf01d90f3382d7a18b", "6c621c4ed98b96a1bff1e3be8ff68423bfdfaeb0", 13, 45, 44, 0, "CRLF", true),
        new("settings/item/gu_insect.txt", 5595, "fd1f3da6917532a9ba1a651a23f0b6190c63c0db4271615d96bb9bd3271855e7", "67f132d657530999a840dad496de67e74e63ab18", 14, 32, 31, 0, "CRLF", true),
        new("settings/item/pet_book.txt", 18074, "4d603fecdc9b30d6ad7e596a0fe96ed49061a9bbd1994df0d1058cc0e5f059f8", "7cbfd23ce905f6278d2f0485862c1001e3fc9bbb", 15, 107, 106, 0, "CRLF", true),
        new("settings/item/cixiu.txt", 99577, "213eab1962aad48cf60447a4b8f32eea49f453eef20db7c4c1fd08c748c6020f", "aff9863aa84b8066c8d6fb9694ce0c5093c02d41", 16, 361, 352, 8, "CRLF", true),
        new("settings/item/pet.txt", 4877, "07e6924138c660ad3a92e4a59b6a8f5ea7d1e0ffaacf7d41e7f9b9589b4a7377", "c35400e1b21bcbe80bcb18572a4e380c48a22770", 17, 30, 29, 0, "CRLF", true),
        new("settings/item/cape.txt", 4683, "1b375eefe27e99e60c48bcfce6c8c3a5e7710c61dceb2cb5e15463eca125fcde", "5c2d324d7370f41901dde99c0dc0cb6010f6b6ff", 18, 19, 17, 1, "CRLF", true),
        new("settings/item/foot.txt", 3527, "0b63fd8b21d5c4a766425af248ccb80d2c1dcca4810913d74e7411b346ed630c", "e9c77670b7ce3e066848f3a3753d85ae81522361", 19, 18, 14, 3, "CRLF", true),
        new("settings/item/badge.txt", 4624, "24917bbc5f17bf7d4f4e385a66050d6a6eddd551148ef77e23026a9d070122eb", "84df87f2a2f9cc766f420c1ae92efbe85af9796f", 20, 19, 17, 1, "CRLF", true),
        new("settings/item/gem.txt", 5355, "536e7a132b5c9aa55b8d53a28fca63135b904de6432ebde3f361763df52aa40d", "6b9f47c9f0dd43ba565e254e5189d1171f10634b", 21, 29, 28, 0, "CRLF", true),
        new("settings/item/skill_app.txt", 2370, "56c4d5e0b2e5bedcf11f9855d4e47c07ff6f5df15a13698a653053f9adaf9ac6", "94bc79fce4265a49547905f0a04d8086c08f4dc8", 23, 11, 10, 0, "CRLF", true),
        new("settings/item/gang_tokens.txt", 4232, "53ee7d03105c0c579b36b184a330569fa6f67d34889069a8e33d60fdca8d7470", "5aab431902a5304bb117ad67ff5db0f3e7aa3db5", 24, 22, 20, 1, "CRLF", true),
        new("settings/item/ornament.txt", 202112, "7ec3832551d47282cc68db876f8622021fc48bce18435d109f621b819f5a0570", "8dd3305bee736c4bb8caf464c366d5798e6d12e4", 25, 1060, 1058, 1, "CRLF", true),
        new("settings/item/armory.txt", 58937, "5244f6d4b99fb97a3b73d5bf7c2dd40e2e0c714f6ab964f314f1f1a578fe86cc", "f141d65e3d94744287d87fa379bc9f34fffce81c", 26, 345, 340, 4, "CRLF", true),
        new("settings/item/plate_item.txt", 22427, "7e8f520d0a765e284415dfe9b417be8fbc5096f3e1895f3668ecc9d527f83f71", "21856d48666d06ad45b52ff7f3520e8775b0921b", 27, 115, 114, 0, "CRLF", true),
        new("settings/item/activity_item.txt", 7033, "fd479d6663b72501e7a62fdfb43dc69cec89731cab2e357bfb6d4b0695e589cd", "7e2759b0c0929c23ff5afc5a244507ae9dfe4fb2", 28, 37, 36, 0, "CRLF", true),
        new("settings/item/left_pearl.txt", 178095, "d67cd2dbce78df56327c9c2e2d208af25fcc40e424bd82af08d7c92d96b04c05", "0b581f96b93e27880a86e9ceed189597febceb51", 29, 880, 879, 0, "LF", true),
    });
}
