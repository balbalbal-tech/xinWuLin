using System.Buffers.Text;
using System.Security.Cryptography;
using Recovered.GS.Configuration;

namespace Recovered.GS.ConfigurationSelector;

public enum Recovered_ObservationKind { OpenedVerifiedBytes, KnownOpenFailure, Unknown }

/// <summary>
/// NEW immutable projection of only Main/Switch and FilePath_X/Count/X_i.
/// It never retains/exports original INI bytes, comments or unrelated fields.
/// The caller must obtain expectedSha256 from trusted source evidence, not infer trust from a filename.
/// </summary>
public sealed class Recovered_SelectorObservation
{
    internal const int MaxPaths = 10000; // NEW bounded subset, not an original GS cap.
    private readonly byte[][] _paths;
    public Recovered_ObservationKind Recovered_Kind { get; }
    public string? Recovered_SourceSha256 { get; }
    public int Recovered_SwitchStatus { get; }
    public int Recovered_SwitchValue { get; }
    public int Recovered_DeclaredCount { get; }
    public int Recovered_KeptPathCount => _paths.Length;

    private Recovered_SelectorObservation(Recovered_ObservationKind kind, string? hash = null,
        int switchStatus = 0, int switchValue = 0, int count = 0, byte[][]? paths = null)
    {
        Recovered_Kind = kind; Recovered_SourceSha256 = hash;
        Recovered_SwitchStatus = switchStatus; Recovered_SwitchValue = switchValue; Recovered_DeclaredCount = count;
        _paths = paths?.Select(p => (byte[])p.Clone()).ToArray() ?? [];
    }

    public static Recovered_SelectorObservation Recovered_KnownOpenFailure() => new(Recovered_ObservationKind.KnownOpenFailure);
    public static Recovered_SelectorObservation Recovered_Unknown() => new(Recovered_ObservationKind.Unknown);

    public static Recovered_SelectorObservation Recovered_FromOpenedBytes(byte[] rawBytes, string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(rawBytes); ArgumentNullException.ThrowIfNull(expectedSha256);
        if (rawBytes.Length > 8 * 1024 * 1024) throw new ArgumentException("NEW input-size budget exceeded.");
        if (expectedSha256.Length != 64 || !expectedSha256.All(Uri.IsHexDigit))
            throw new ArgumentException("Expected source SHA256 must be 64 hex characters.");
        var owned = (byte[])rawBytes.Clone();
        var hash = Convert.ToHexString(SHA256.HashData(owned)).ToLowerInvariant();
        if (!string.Equals(hash, expectedSha256, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Source SHA256 mismatch; not a known-open-failure observation.");
        // The existing safe reader owns its transient parse. Never keep that reader in this projection.
        var ini = new KIniFile(owned);
        var mode = ini.Recovered_GetInteger("Main"u8, "Switch"u8, 0);
        int count = ini.Recovered_GetInteger("FilePath_X"u8, "Count"u8, 0).Value;
        if (count > MaxPaths) throw new ArgumentException("NEW selector Count budget exceeded.");
        var paths = new List<byte[]>();
        Span<byte> key = stackalloc byte[16]; key[0] = (byte)'X'; key[1] = (byte)'_';
        for (int i = 1; i <= count; i++)
        {
            if (!Utf8Formatter.TryFormat(i, key[2..], out int digits)) throw new InvalidOperationException("Index formatting failed.");
            var result = ini.Recovered_GetString("FilePath_X"u8, key[..(digits + 2)], null, 256);
            var path = result.Recovered_CopyBytes();
            if (result.Status == 1 && path.Length != 0) paths.Add(path);
        }
        return new(Recovered_ObservationKind.OpenedVerifiedBytes, hash, mode.Status, mode.Value, count, paths.ToArray());
    }

    /// <summary>Only an allowed X_i value after original 255-byte truncation; always a copy.</summary>
    public byte[] Recovered_CopyKeptPath(int index) => (byte[])_paths[index].Clone();
}
