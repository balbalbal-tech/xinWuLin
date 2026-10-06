using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.WantedQuest;

// Finite business adapter: loaded original AccessCode rows, not a replacement
// for the original complete task/mission engine. Other task IDs remain unsupported.
internal sealed class WantedTaskAccess
{
    internal const string FileName = "taskid_status.txt";
    internal const string SourceBlob = "c9d93bd498498e5870c5fec3647bc56a99939987";
    internal const string SourceSha256 = "703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd";
    internal static readonly IReadOnlySet<int> SupportedIds = new HashSet<int> { 0, 1100, 1108, 1110, 1115 };
    // Separate scope keeps the accepted turn-in profile's five-row contract intact.
    internal static readonly IReadOnlySet<int> LifecycleIds = Enumerable.Range(1100, 16).Append(0).ToHashSet();
    internal static readonly IReadOnlySet<int> CombatIds = Enumerable.Range(2320, 6).ToHashSet();
    private readonly HashSet<int> _loaded;
    private WantedTaskAccess(HashSet<int> loaded) => _loaded = loaded;
    internal bool Allows(int id) => _loaded.Contains(id);

    internal static WantedTaskAccess LoadVerified(string sourceDirectory) => Load(sourceDirectory, SupportedIds);
    internal static WantedTaskAccess LoadLifecycleVerified(string sourceDirectory) => Load(sourceDirectory, LifecycleIds);
    internal static WantedTaskAccess LoadCombatVerified(string sourceDirectory) => Load(sourceDirectory, CombatIds);
    private static WantedTaskAccess Load(string sourceDirectory, IReadOnlySet<int> supported)
    {
        using var stream = new FileStream(Path.Combine(sourceDirectory, FileName), FileMode.Open, FileAccess.Read, FileShare.Read);
        const int limit = 256 * 1024;
        byte[] buffer = new byte[limit + 1]; int length = 0;
        while (length < buffer.Length)
        {
            int read = stream.Read(buffer.AsSpan(length));
            if (read == 0) break;
            length += read;
        }
        if (length > limit) throw new InvalidDataException("wanted_task_access_source_budget");
        ReadOnlySpan<byte> bytes = buffer.AsSpan(0, length);
        if (length != 139423 || !Convert.ToHexString(SHA256.HashData(bytes)).Equals(SourceSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_task_access_source_identity");
        using var blob = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        blob.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0"));
        blob.AppendData(bytes);
        if (!Convert.ToHexString(blob.GetHashAndReset()).Equals(SourceBlob, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_task_access_blob_identity");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        string text = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(bytes);
        string[] lines = text.Split("\r\n", StringSplitOptions.None);
        if (lines.Length < 3 || !lines[0].StartsWith("TaskId\tRecycleVersion\tAccessCode\t", StringComparison.Ordinal))
            throw new InvalidDataException("wanted_task_access_header");
        HashSet<int> loaded = [];
        for (int i = 2; i < lines.Length; i++)
        {
            string[] cells = lines[i].Split('\t');
            if (cells.Length < 3 || !int.TryParse(cells[0], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || !supported.Contains(id)) continue;
            if (cells[2] != "0" || !loaded.Add(id)) throw new InvalidDataException("wanted_task_access_row");
        }
        if (!loaded.SetEquals(supported)) throw new InvalidDataException("wanted_task_access_missing");
        return new(loaded);
    }

    // Representable finite domain proven by cvttsd2si. Out-of-domain inputs fail
    // before any effect as a NEW host boundary; no native overflow result is inferred.
    internal static int ToInt32(WantedValue value, bool nilAllowed = false)
    {
        if (value.Kind == 0 && nilAllowed) return 0;
        if (value.Kind == 1)
        {
            if (value.Integer is < int.MinValue or > int.MaxValue) throw new InvalidDataException("wanted_task_int32_domain");
            return checked((int)value.Integer);
        }
        if (value.Kind != 2 || !double.IsFinite(value.Number)) throw new InvalidDataException("wanted_task_finite_number");
        double truncated = Math.Truncate(value.Number);
        if (truncated < int.MinValue || truncated > int.MaxValue) throw new InvalidDataException("wanted_task_int32_domain");
        return checked((int)truncated);
    }
}
