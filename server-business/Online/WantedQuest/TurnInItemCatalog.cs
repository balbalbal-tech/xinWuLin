using System.Collections.ObjectModel;
using Jianxia2.BusinessHost.SourceItems;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedQuest;

public sealed record TurnInItemTemplate(
    int Genre, int Detail, int Particular, string Name, int Weight, int Price, int MaximumStack,
    string SourcePath, int SourceLine, string SourceRowSha256, IReadOnlyList<string> RawFields,
    int RewardLuaArity);

/// <summary>
/// Six exact original row slices. This is deliberately not a general/native item loader.
/// Full raw columns remain available; only the proved first seven columns are interpreted.
/// </summary>
public sealed class TurnInItemCatalog
{
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private readonly ReadOnlyDictionary<(int, int, int), TurnInItemTemplate> templates;
    private TurnInItemCatalog(Dictionary<(int, int, int), TurnInItemTemplate> items) => templates = new(items);
    public IReadOnlyCollection<TurnInItemTemplate> Templates => templates.Values;

    private sealed record Pin(string File, string Path, int Line, int Length, string Sha256,
        int Genre, int Detail, int Particular, string Name, int Weight, int Price, int Stack, int Arity);
    private static readonly Pin[] Pins =
    [
        new("reward-2-2-8.row", "settings/item/other.txt", 2432, 243,
            "e9ad99ddc85b2a7b63c0dd756fe665935f12bf84c6dab04d51ca861ac465d833", 2, 2, 8, "陨铁", 0, 0, 9999, 13),
        new("reward-2-2-7.row", "settings/item/other.txt", 2431, 247,
            "a6f8e8230e264b258c0adbcbacae249f28b252a6c77333e69dbe9c70a20cdb59", 2, 2, 7, "陨铁碎片", 0, 0, 9999, 13),
        new("reward-1-0-32.row", "settings/item/usable.txt", 84, 345,
            "719110c548ca37f12b0aae2afe8d64a4213935772b9a1f56c8632688b1f8d145", 1, 0, 32, "九转回魂丹", 0, 100, 9999, 13),
        new("reward-2-1-1009.row", "settings/item/other.txt", 656, 213,
            "b3579427747cf75f3be3382b45c8fa19cc552f37795b2f2d010a9ce0f5004673", 2, 1, 1009, "陨铁精石", 0, 0, 9999, 4),
        new("reward-2-1-195.row", "settings/item/other.txt", 203, 182,
            "15febfe1b6c5f24f611dd33612def3e7a8473a696ea68c850c76fc4844e443a5", 2, 1, 195, "杀手令", 0, 1, 9999, 4),
        new("warrant-2-0-338.row", "settings/item/quest.txt", 321, 186,
            "c883c9d43cab06a1c75c35b7a784a62eb2c99a853f1c3e08a238421be3f33b98", 2, 0, 338, "通缉令", 1, 0, 1, 0)
    ];

    public static TurnInItemCatalog LoadVerified(string sourceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDirectory);
        return LoadCore(pin =>
        {
            // Independent raw-source API retained for bounded source verification.
            using var stream = new FileStream(Path.Combine(sourceDirectory, pin.File), FileMode.Open, FileAccess.Read, FileShare.Read);
            byte[] buffer = new byte[pin.Length + 1];
            int count = 0;
            while (count < buffer.Length)
            {
                int read = stream.Read(buffer.AsSpan(count));
                if (read == 0) break;
                count += read;
            }
            return buffer.AsSpan(0,count).ToArray();
        });
    }

    // Shipping selection stays the same six row pins, not every configured item.
    internal static TurnInItemCatalog LoadCanonical() => LoadCore(pin =>
        CanonicalItemSourceRowBytes.ReadCrLfSlice(SourceItemConfiguration.Current,pin.Path,pin.Line,pin.Length,pin.Sha256));

    private static TurnInItemCatalog LoadCore(Func<Pin,byte[]> read)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding encoding = Encoding.GetEncoding("GB18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var items = new Dictionary<(int, int, int), TurnInItemTemplate>();
        foreach (Pin pin in Pins)
        {
            byte[] buffer=read(pin);int count=buffer.Length;
            if (count != pin.Length || !Convert.ToHexString(SHA256.HashData(buffer.AsSpan(0, count))).Equals(pin.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("wanted_item_source_identity:" + pin.File);
            string row = encoding.GetString(buffer, 0, count);
            if (!row.EndsWith("\r\n", StringComparison.Ordinal)) throw new InvalidDataException("wanted_item_source_row_ending");
            string[] fields = row[..^2].Split('\t');
            int Read(int column) => int.Parse(fields[column - 1], NumberStyles.None, CultureInfo.InvariantCulture);
            if (fields.Length < 7 || fields[0] != pin.Name || Read(2) != pin.Genre || Read(3) != pin.Detail ||
                Read(4) != pin.Particular || Read(5) != pin.Weight || Read(6) != pin.Price || Read(7) != pin.Stack)
                throw new InvalidDataException("wanted_item_source_columns:" + pin.File);
            items.Add((pin.Genre, pin.Detail, pin.Particular), new TurnInItemTemplate(pin.Genre, pin.Detail, pin.Particular,
                fields[0], Read(5), Read(6), Read(7), pin.Path, pin.Line, pin.Sha256, Array.AsReadOnly(fields), pin.Arity));
        }
        return new(items);
    }

    public TurnInItemTemplate Get(int genre, int detail, int particular) =>
        templates.TryGetValue((genre, detail, particular), out TurnInItemTemplate? item) ? item :
            throw new InvalidDataException("wanted_inventory_template_unsupported:" + genre + "," + detail + "," + particular);

    // Structural persistence validation only; cannot construct a catalog or bypass source loading.
    internal static int ExpectedStackLimit(int genre, int detail, int particular)
    {
        Pin? pin = Array.Find(Pins, value => value.Genre == genre && value.Detail == detail && value.Particular == particular);
        return pin?.Stack ?? throw new InvalidDataException("wanted_inventory_template_unsupported:" + genre + "," + detail + "," + particular);
    }
}
