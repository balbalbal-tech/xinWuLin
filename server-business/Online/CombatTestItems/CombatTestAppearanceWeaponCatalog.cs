using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

// A separately pinned, additive source subset. Never edit the legacy 22-item
// catalog/hash: persisted grants and original equipment continue to use it.
internal sealed class CombatTestAppearanceWeaponCatalog
{
    internal const string PolicyId = "new-source-appearance-weapons-isolated-combat-test-v1";
    internal const string Action = "grant-appearance-weapons";
    internal const string ManifestFile = "appearance-weapons.catalog.json";
    internal const string CatalogSha256 = "ba2a1b598b4fd183f1a9d3d4fb88b0588b1026d2b40284bbac4278d15a07e678";
    private const string WeaponSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal static readonly IReadOnlyList<CombatTestItemDefinition> Pins = Array.AsReadOnly(new CombatTestItemDefinition[]
    {
        new("weapon.txt", 98, 0, 3, 53, "戒刀", 30, 1, 1, 2, WeaponSha256, 20, 40, 0, 0, 0, 0, 0, 0, 0, 0, "", "", "新手禁用", ""),
        new("weapon.txt", 140, 0, 8, 86, "锡杖", 30, 1, 1, 2, WeaponSha256, 13, 27, 22, 44, 0, 0, 0, 0, 0, 0, "", "", "少林禅宗弟子配用", ""),
    });
    internal IReadOnlyList<CombatTestItemDefinition> Items { get; }
    internal CombatTestAppearanceWeaponCatalog(string root)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        using var manifest = JsonDocument.Parse(ReadVerified(Path.Combine(root, ManifestFile), CatalogSha256, 128 * 1024));
        var m = manifest.RootElement;
        if (m.GetProperty("version").GetInt32() != 1 || m.GetProperty("policyId").GetString() != PolicyId ||
            m.GetProperty("action").GetString() != Action || m.GetProperty("originalExecuted").GetBoolean() ||
            m.GetProperty("sourceCommit").GetString() != "5988037fa7f800370581c30c23d3b12a37655a9c" ||
            m.GetProperty("legacyCatalogSha256").GetString() != CombatTestItemPins.CatalogSha256 ||
            m.GetProperty("files").GetArrayLength() != 1 || m.GetProperty("items").GetArrayLength() != Pins.Count)
            throw new InvalidDataException("combat_test_appearance_source_manifest");
        var file = m.GetProperty("files")[0];
        const string relative = "original/settings/item/weapon.txt";
        if (file.GetProperty("path").GetString() != relative || file.GetProperty("sha256").GetString() != WeaponSha256)
            throw new InvalidDataException("combat_test_appearance_source_path");
        byte[] raw = ReadVerified(Path.Combine(root, relative), WeaponSha256, 1024 * 1024);
        if (raw.Length != file.GetProperty("bytes").GetInt32()) throw new InvalidDataException("combat_test_appearance_source_length");
        using var sha1 = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        sha1.AppendData(Encoding.ASCII.GetBytes($"blob {raw.Length.ToString(CultureInfo.InvariantCulture)}\0")); sha1.AppendData(raw);
        if (Convert.ToHexString(sha1.GetHashAndReset()).ToLowerInvariant() != file.GetProperty("gitBlob").GetString())
            throw new InvalidDataException("combat_test_appearance_source_blob");
        var lines = gbk.GetString(raw).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        List<CombatTestItemDefinition> parsed = [];
        foreach (var pin in Pins)
        {
            var contract = m.GetProperty("items").EnumerateArray().Single(x =>
                x.GetProperty("genre").GetInt32() == pin.Genre && x.GetProperty("detail").GetInt32() == pin.Detail &&
                x.GetProperty("particular").GetInt32() == pin.Particular);
            if (contract.GetProperty("file").GetString() != pin.File || contract.GetProperty("line").GetInt32() != pin.Line ||
                contract.GetProperty("sourceSha256").GetString() != WeaponSha256 || pin.Line > lines.Length)
                throw new InvalidDataException("combat_test_appearance_source_identity");
            var c = lines[pin.Line - 1].Split('\t');
            if (c.Length != 30 || !c.SequenceEqual(contract.GetProperty("sourceCells").EnumerateArray().Select(x => x.GetString()!)))
                throw new InvalidDataException("combat_test_appearance_source_row");
            int N(int column) => int.Parse(c[column], NumberStyles.Integer, CultureInfo.InvariantCulture);
            var physical = Pair(c[9]); var magic = Pair(c[10]);
            var item = new CombatTestItemDefinition(pin.File, pin.Line, N(1), N(2), N(3), c[0], N(4), N(14), 1, 2,
                WeaponSha256, physical.Min, physical.Max, magic.Min, magic.Max, 0, 0, 0, 0, 0, 0, c[15], c[16], c[17], c[27]);
            if (item != pin || contract.GetProperty("name").GetString() != item.Name ||
                contract.GetProperty("weight").GetInt32() != item.Weight || contract.GetProperty("requiredLevel").GetInt32() != item.RequiredLevel ||
                contract.GetProperty("maxStack").GetInt32() != item.MaximumStack || contract.GetProperty("equipmentSlot").GetInt32() != item.EquipmentSlot ||
                CombatTestItemPins.Items.Any(d => d.Key == item.Key))
                throw new InvalidDataException("combat_test_appearance_source_pin");
            parsed.Add(item);
        }
        Items = parsed.AsReadOnly();
    }
    private static (int Min, int Max) Pair(string value)
    {
        if (value.Length == 0) return (0, 0);
        var p = value.Split(';');
        if (p.Length != 2) throw new InvalidDataException("combat_test_appearance_source_pair");
        return (int.Parse(p[0], CultureInfo.InvariantCulture), int.Parse(p[1], CultureInfo.InvariantCulture));
    }
    private static byte[] ReadVerified(string path, string expected, int maximum)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length is < 1 || stream.Length > maximum) throw new InvalidDataException("combat_test_appearance_source_budget");
        var bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != expected)
            throw new InvalidDataException("combat_test_appearance_source_hash");
        return bytes;
    }
}
