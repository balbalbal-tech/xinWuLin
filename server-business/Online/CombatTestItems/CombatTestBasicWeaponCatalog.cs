using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Independent NEW level60 acquisition profile. Existing catalog identities stay unchanged.
// Original career semantics are unresolved; exact source cells are never erased.
internal sealed class CombatTestBasicWeaponCatalog
{
    internal const int MinimumLevel = 60;
    internal const string PolicyId = "new-basic-source-weapons-level60-v1";
    internal const string Action = "grant-basic-source-weapons";
    internal const string ManifestFile = "basic-source-weapons.catalog.json";
    internal const string CatalogSha256 = "a7b4100b15be1521c10a87175e8aa57a6cc94be7c91b2bd92ad973051d507c82";
    private const string WeaponSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal static readonly IReadOnlyList<CombatTestItemDefinition> Pins = CombatTestItemCatalog.ReadPinnedDefinitions(
        "CombatTestItems.BasicWeaponSelection",CatalogSha256,3,1,false);
    internal IReadOnlyList<CombatTestItemDefinition> Items { get; }
    internal CombatTestBasicWeaponCatalog(string root)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        using var manifest = ResourceAssetBytes.ParseJson(ReadVerified(Path.Combine(root, ManifestFile), CatalogSha256, 128 * 1024));
        var m = manifest.RootElement;
        if (m.GetProperty("version").GetInt32() != 1 || m.GetProperty("policyId").GetString() != PolicyId ||
            m.GetProperty("action").GetString() != Action || m.GetProperty("originalExecuted").GetBoolean() ||
            m.GetProperty("sourceCommit").GetString() != "5988037fa7f800370581c30c23d3b12a37655a9c" ||
            m.GetProperty("files").GetArrayLength() != 1 || m.GetProperty("items").GetArrayLength() != Pins.Count)
            throw new InvalidDataException("combat_test_basic_weapon_source_manifest");
        var file = m.GetProperty("files")[0];
        const string relative = "original/settings/item/weapon.txt";
        if (file.GetProperty("path").GetString() != relative)
            throw new InvalidDataException("combat_test_basic_weapon_source_path");
        byte[] raw = CanonicalItemSourceBytes.ReadTable(SourceItemConfiguration.Current,"settings/item/weapon.txt",WeaponSha256,1024 * 1024);
        var lines = gbk.GetString(raw).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        List<CombatTestItemDefinition> parsed = [];
        foreach (var pin in Pins)
        {
            var contract = m.GetProperty("items").EnumerateArray().Single(x =>
                x.GetProperty("genre").GetInt32() == pin.Genre && x.GetProperty("detail").GetInt32() == pin.Detail &&
                x.GetProperty("particular").GetInt32() == pin.Particular);
            if (contract.GetProperty("file").GetString() != pin.File || contract.GetProperty("line").GetInt32() != pin.Line ||
                pin.Line > lines.Length)
                throw new InvalidDataException("combat_test_basic_weapon_source_identity");
            var c = lines[pin.Line - 1].Split('\t');
            if (c.Length != 30 || !c.SequenceEqual(contract.GetProperty("sourceCells").EnumerateArray().Select(x => x.GetString()!)))
                throw new InvalidDataException("combat_test_basic_weapon_source_row");
            if(c[17]!="新手禁用"||new[]{13,15,16,23,27}.Any(index=>c[index].Length!=0)||c[6] is not("" or "0"))throw new InvalidDataException("combat_test_basic_weapon_profile");
            int N(int column) => int.Parse(c[column], NumberStyles.Integer, CultureInfo.InvariantCulture);
            var physical = Pair(c[9]); var magic = Pair(c[10]);
            var item = new CombatTestItemDefinition(pin.File, pin.Line, N(1), N(2), N(3), c[0], N(4), N(14), 1, 2,
                WeaponSha256, physical.Min, physical.Max, magic.Min, magic.Max, 0, 0, 0, 0, 0, 0, c[15], c[16], c[17], c[27]);
            if (item != pin || contract.GetProperty("name").GetString() != item.Name ||
                contract.GetProperty("weight").GetInt32() != item.Weight || contract.GetProperty("requiredLevel").GetInt32() != item.RequiredLevel ||
                contract.GetProperty("maxStack").GetInt32() != item.MaximumStack || contract.GetProperty("equipmentSlot").GetInt32() != item.EquipmentSlot ||
                CombatTestItemPins.Items.Any(d => d.Key == item.Key)||CombatTestAppearanceWeaponCatalog.Pins.Any(d=>d.Key==item.Key)||ConfiguredEquipmentDirectory.Current.Definitions.Any(d=>d.Key==item.Key))
                throw new InvalidDataException("combat_test_basic_weapon_source_pin");
            parsed.Add(item);
        }
        Items = parsed.AsReadOnly();
    }
    private static (int Min, int Max) Pair(string value)
    {
        if (value.Length == 0) return (0, 0);
        var p = value.Split(';');
        if (p.Length != 2) throw new InvalidDataException("combat_test_basic_weapon_source_pair");
        return (int.Parse(p[0], CultureInfo.InvariantCulture), int.Parse(p[1], CultureInfo.InvariantCulture));
    }
    private static byte[] ReadVerified(string path, string expected, int maximum)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length is < 1 || stream.Length > maximum) throw new InvalidDataException("combat_test_basic_weapon_source_budget");
        var bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes);
        if (stream.ReadByte()!=-1 || !Convert.ToHexString(SHA256.HashData(bytes)).Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("combat_test_basic_weapon_source_hash");
        return bytes;
    }
}
