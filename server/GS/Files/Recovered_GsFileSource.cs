using Jianxia2.GS;

namespace Jianxia2.Server.GS.Files;

/// <summary>Explicit already-successful mount. Configuration keys must ascend 0..31.</summary>
public sealed record Recovered_PakMount(int ConfigurationKey, string SourceId, Recovered_KapkArchive Archive);

/// <summary>
/// Immutable, supplied in-memory observation of one loose-file open. No host
/// filesystem access occurs. Unavailable means the supplied open observation
/// failed, rather than its contents being empty or failing a later text parser.
/// </summary>
public sealed class Recovered_LooseMemoryFile
{
    private readonly byte[] _path;
    private readonly byte[] _bytes;
    public string SourceId { get; }
    public bool CanOpen { get; }
    internal ReadOnlySpan<byte> PathBytes => _path;
    internal int ByteCount => _bytes.Length;

    public Recovered_LooseMemoryFile(ReadOnlySpan<byte> virtualAbsolutePath, ReadOnlySpan<byte> bytes,
                                    string sourceId, bool canOpen = true)
    {
        Recovered_KapkArchive.ValidateAbsolutePath(virtualAbsolutePath);
        Recovered_GsFileSource.ValidateLabel(sourceId);
        if (bytes.Length > Recovered_KapkArchive.MaxEntryBytes)
            throw new Recovered_KapkException("loose memory file exceeds byte limit");
        if (!canOpen && !bytes.IsEmpty)
            throw new Recovered_KapkException("unavailable loose observation must have no supplied content");
        _path = Recovered_GsFileSource.NormalizeSeparators(virtualAbsolutePath);
        _bytes = bytes.ToArray();
        SourceId = sourceId;
        CanOpen = canOpen;
    }

    internal byte[] CopyBytes() => (byte[])_bytes.Clone();
}

public enum Recovered_FileOriginKind { LooseMemory, Package }

/// <summary>
/// SourceId is a caller-supplied identifier, not a verified disk path or digest.
/// Hex paths preserve original bytes without assigning a Unicode encoding.
/// </summary>
public sealed record Recovered_FileOrigin(
    Recovered_FileOriginKind Kind, string SourceId, string RequestedPathHex,
    string OpenedPathHex, bool UsedAsciiLowercaseRetry,
    int? MountIndex, int? ConfigurationKey, uint? PackageFileId);

/// <summary>Bytes are a fresh caller-owned output; mutating them does not alter the source.</summary>
public sealed record Recovered_FileRead(byte[] Bytes, Recovered_FileOrigin Origin);

/// <summary>
/// Bounded immutable-source adapter for ordinary open(path,0,0) after normal GS
/// startup: exact loose observation, ASCII-lowercase loose retry, then first
/// matching explicitly mounted PAK. No disk, text parsing, writes or Lua execution.
/// The original mutable XPackFile global ID cache is deliberately not emulated.
/// </summary>
public sealed class Recovered_GsFileSource
{
    public const int MaxMounts = 32;
    public const int MaxLooseFiles = 100_000;
    private readonly Recovered_PakMount[] _mounts;
    private readonly Dictionary<string, Recovered_LooseMemoryFile> _loose = new(StringComparer.Ordinal);

    public Recovered_GsFileSource(IEnumerable<Recovered_PakMount> successfulMounts,
                                  IEnumerable<Recovered_LooseMemoryFile> looseObservations)
    {
        ArgumentNullException.ThrowIfNull(successfulMounts);
        ArgumentNullException.ThrowIfNull(looseObservations);
        var mounts = new List<Recovered_PakMount>();
        int previousKey = -1;
        foreach (var mount in successfulMounts)
        {
            if (mount is null || mount.Archive is null)
                throw new Recovered_KapkException("null package mount");
            ValidateLabel(mount.SourceId);
            if (mounts.Count >= MaxMounts || mount.ConfigurationKey <= previousKey || mount.ConfigurationKey >= MaxMounts)
                throw new Recovered_KapkException("successful mount keys must ascend within 0..31");
            mounts.Add(mount);
            previousKey = mount.ConfigurationKey;
        }
        _mounts = mounts.ToArray();
        ulong total = 0;
        foreach (var file in looseObservations)
        {
            if (file is null || _loose.Count >= MaxLooseFiles)
                throw new Recovered_KapkException("null/too many loose observations");
            total += (uint)file.ByteCount;
            if (total > Recovered_KapkArchive.MaxTotalOutputBytes)
                throw new Recovered_KapkException("aggregate loose bytes exceed limit");
            if (!_loose.TryAdd(Convert.ToHexString(file.PathBytes), file))
                throw new Recovered_KapkException("duplicate normalized loose path observation");
        }
    }

    public bool TryRead(ReadOnlySpan<byte> originalAbsolutePath, out Recovered_FileRead? result)
    {
        Recovered_KapkArchive.ValidateAbsolutePath(originalAbsolutePath);
        // Explicit game-virtual absolute path. Never passed to System.IO APIs.
        byte[] normalized = NormalizeSeparators(originalAbsolutePath);
        string requestedHex = Convert.ToHexString(originalAbsolutePath);
        if (TryLoose(normalized, requestedHex, false, out result)) return true;
        byte[] lowered = (byte[])normalized.Clone();
        for (int i = 0; i < lowered.Length; i++)
            if (lowered[i] is >= 65 and <= 90) lowered[i] += 32;
        // A stable in-memory failed observation remains failed on an identical
        // retry. No mutable host fopen race is modeled by this adapter.
        if (!lowered.AsSpan().SequenceEqual(normalized) && TryLoose(lowered, requestedHex, true, out result)) return true;

        uint fileId = Recovered_KapkArchive.FilenameHash(originalAbsolutePath);
        if (fileId != 0) // Original 0xf82952 explicitly rejects ID 0.
        {
            for (int i = 0; i < _mounts.Length; i++)
            {
                var mount = _mounts[i];
                if (!mount.Archive.TryFind(fileId, out var entry)) continue;
                // First directory match determines the open. If later decode
                // fails, propagate it: do not silently try another archive.
                byte[] content = mount.Archive.Extract(entry);
                result = new Recovered_FileRead(content, new Recovered_FileOrigin(
                    Recovered_FileOriginKind.Package, mount.SourceId, requestedHex,
                    Convert.ToHexString(normalized), false, i, mount.ConfigurationKey, fileId));
                return true;
            }
        }
        result = null;
        return false;
    }

    public Recovered_FileRead Read(ReadOnlySpan<byte> originalAbsolutePath)
    {
        if (TryRead(originalAbsolutePath, out var result)) return result!;
        throw new Recovered_KapkException("no supplied loose observation or mounted package contains this path");
    }

    private bool TryLoose(byte[] path, string requestedHex, bool lowercaseRetry, out Recovered_FileRead? result)
    {
        if (_loose.TryGetValue(Convert.ToHexString(path), out var file) && file.CanOpen)
        {
            result = new Recovered_FileRead(file.CopyBytes(), new Recovered_FileOrigin(
                Recovered_FileOriginKind.LooseMemory, file.SourceId, requestedHex,
                Convert.ToHexString(path), lowercaseRetry, null, null, null));
            return true;
        }
        result = null;
        return false;
    }

    internal static byte[] NormalizeSeparators(ReadOnlySpan<byte> path)
    {
        byte[] copy = path.ToArray();
        for (int i = 0; i < copy.Length; i++) if (copy[i] == 92) copy[i] = 47;
        return copy;
    }

    internal static void ValidateLabel(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 256 || value.IndexOf('\0') >= 0)
            throw new Recovered_KapkException("source identifier must contain 1..256 non-NUL characters");
    }
}
