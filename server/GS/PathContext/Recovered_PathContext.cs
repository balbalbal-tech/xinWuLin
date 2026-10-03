namespace Jianxia2.Server.GS.PathContext;

public sealed class Recovered_PathContextException(string message) : FormatException(message);

/// <summary>NEW owned observation of readable bytes, including a required C-string NUL
/// and any explicitly observed trailing bytes. This does not represent a native pointer.</summary>
public sealed class Recovered_ObservedPath
{
    public const int ManagedMaximumObservedBytes = 4096;
    private readonly byte[] bytes;
    internal ReadOnlySpan<byte> Storage => bytes;
    internal ReadOnlySpan<byte> CString => bytes.AsSpan(0, Array.IndexOf(bytes, (byte)0));
    public Recovered_ObservedPath(ReadOnlySpan<byte> explicitlyObservedStorage)
    {
        if (explicitlyObservedStorage.Length is < 1 or > ManagedMaximumObservedBytes || explicitlyObservedStorage.IndexOf((byte)0) < 0)
            throw new Recovered_PathContextException("NEW admission: provide1..4096 observed bytes including a NUL.");
        bytes = explicitlyObservedStorage.ToArray();
    }
    public byte[] CopyStorage() => (byte[])bytes.Clone();
    public byte[] CopyCStringBytes() => CString.ToArray();
}

public enum Recovered_PackagePathStatus { OriginalNoLookupForNullOrEmpty, PreparedHashInputOnly }
public sealed record Recovered_PackagePathPreparation(Recovered_PackagePathStatus Status, Recovered_ObservedPath? Buffer);

/// <summary>Instance-owned observations of original game-root0x1e9cb20 and prefix0x1e9cc40.
/// No process-global assumption, host CWD operation, file lookup, or permission is implied.</summary>
public sealed class Recovered_PathContext
{
    private readonly byte[] root;
    private byte[] prefix;
    public Recovered_PathContext(Recovered_ObservedPath explicitlyObservedGameRoot, Recovered_ObservedPath explicitlyObservedPrefixStorage)
    {
        ArgumentNullException.ThrowIfNull(explicitlyObservedGameRoot);
        ArgumentNullException.ThrowIfNull(explicitlyObservedPrefixStorage);
        root = explicitlyObservedGameRoot.CopyStorage();
        prefix = explicitlyObservedPrefixStorage.CopyStorage();
    }
    public Recovered_ObservedPath CopyRootObservation() => new(root);
    public Recovered_ObservedPath CopyPrefixObservation() => new(prefix);

    /// <summary>Completef55fa3 closure. NEW bounded admission is atomic: rejected unsafe
    /// projections do not pretend to reproduce native partial writes or overflow faults.</summary>
    public void Recovered_SetPrefixAtF55fa3(Recovered_ObservedPath input)
    {
        ArgumentNullException.ThrowIfNull(input); // Native setter dereferences null; no source success is fabricated.
        var work = (byte[])prefix.Clone();
        var text = input.CString;
        if (!text.IsEmpty && IsSeparator(text[0])) text = text[1..]; // Exactly one leading separator.
        CopyCString(work, 0, text);
        int originalLength = text.Length;
        if (originalLength > 0 && !IsSeparator(work[originalLength - 1]))
        {
            RequireRange(work, originalLength, 2);
            work[originalLength] = (byte)'/'; work[originalLength + 1] = 0;
        }
        // The source passes the ORIGINAL length+1, even when no slash was appended.
        ReduceAtF55e84(work, 0, originalLength + 1);
        int length = FindNul(work, 0);
        for (var i = 0; i < length; i++) if (work[i] == (byte)'\\') work[i] = (byte)'/';
        prefix = work;
    }

    /// <summary>Complete loose-path builderf560df only. Results are bytes, not host paths
    /// authorized for opening. Byte1 is observed before any C-string emptiness test.</summary>
    public Recovered_ObservedPath Recovered_ResolveLooseAtF560df(Recovered_ObservedPath input, ReadOnlySpan<byte> explicitlyObservedDestinationPrior)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Storage.Length < 2)
            throw new Recovered_PathContextException("NEW unsupported: f560df reads byte1, which was not observed.");
        var output = CopyDestination(explicitlyObservedDestinationPrior);
        var text = input.CString;
        byte first = input.Storage[0], second = input.Storage[1];
        if (second == (byte)':' || first == (byte)'\\' && second == (byte)'\\')
        {
            CopyCString(output, 0, text); return new(output);
        }
        CopyCString(output, 0, GetCString(root));
        if (IsSeparator(first)) AppendCString(output, 0, text);
        else
        {
            if (!IsSeparator(prefix[0])) AppendCString(output, 0, "/"u8);
            AppendCString(output, 0, GetCString(prefix));
            // Only the leading dot + one separator is stripped on this relative branch.
            if (first == (byte)'.' && IsSeparator(second)) text = text[2..];
            AppendCString(output, 0, text);
        }
        return new(output);
    }

    /// <summary>Completef56292 helper: strip one initial separator or prepend prefix,
    /// then parent/dot reductions and ASCII-only lowercase. No loose root handling.</summary>
    public Recovered_ObservedPath Recovered_ResolvePackageRelativeAtF56292(Recovered_ObservedPath input, ReadOnlySpan<byte> explicitlyObservedDestinationPrior)
    {
        ArgumentNullException.ThrowIfNull(input);
        var output = CopyDestination(explicitlyObservedDestinationPrior);
        ResolvePackageRelative(output, 0, input.CString);
        return new(output);
    }

    /// <summary>Only the path-preparation prefix off5e850. Null/empty returns before touching
    /// destination. Otherwise leading'/' +f56292 forms the bytes passed tof5680b. No hash/open.</summary>
    public Recovered_PackagePathPreparation Recovered_PreparePackageLookupAtF5e850(
        Recovered_ObservedPath? input, ReadOnlySpan<byte> explicitlyObservedDestinationPrior)
    {
        if (input is null || input.CString.IsEmpty)
            return new(Recovered_PackagePathStatus.OriginalNoLookupForNullOrEmpty, null);
        var output = CopyDestination(explicitlyObservedDestinationPrior);
        output[0] = (byte)'/';
        ResolvePackageRelative(output, 1, input.CString);
        return new(Recovered_PackagePathStatus.PreparedHashInputOnly, new(output));
    }

    private void ResolvePackageRelative(byte[] output, int start, ReadOnlySpan<byte> text)
    {
        if (!text.IsEmpty && IsSeparator(text[0])) CopyCString(output, start, text[1..]);
        else { CopyCString(output, start, GetCString(prefix)); AppendCString(output, start, text); }
        int length = FindNul(output, start) - start;
        ReduceAtF55e84(output, start, length + 1);
        // f64d1c's signed-byte comparisons still select only ASCII A..Z.
        int end = FindNul(output, start);
        for (var i = start; i < end; i++) if (output[i] is >= 65 and <= 90) output[i] += 32;
    }

    private static int ReduceAtF55e84(byte[] buffer, int start, int sourceLengthParameter)
    {
        // Iteration replaces the two source recursive self calls. Search order and memmove
        // footprints are unchanged; finite observed buffers bound work without native recursion.
        int remaining = sourceLengthParameter;
        while (true)
        {
            int found = FindPattern(buffer, start, "/../"u8);
            if (found < 0) break;
            int source = found + 3, destination = found;
            while (destination > start)
            {
                destination--;
                if (IsSeparator(buffer[destination])) break;
            }
            int count = remaining - (source - start) + 1;
            MoveObserved(buffer, destination, source, count);
            remaining -= source - destination;
        }
        while (true)
        {
            int found = FindPattern(buffer, start, "/./"u8);
            if (found < 0) break;
            int source = found + 2;
            int count = remaining - (source - start) + 1;
            MoveObserved(buffer, found, source, count);
            remaining -= 2;
        }
        return remaining;
    }
    private static void MoveObserved(byte[] buffer, int destination, int source, int count)
    {
        RequireRange(buffer, source, count); RequireRange(buffer, destination, count);
        buffer.AsSpan(source, count).CopyTo(buffer.AsSpan(destination, count)); // Overlap-safe memmove.
    }
    private static int FindPattern(byte[] buffer, int start, ReadOnlySpan<byte> pattern)
    {
        int end = FindNul(buffer, start), relative = buffer.AsSpan(start, end - start).IndexOf(pattern);
        return relative < 0 ? -1 : start + relative;
    }
    private static byte[] CopyDestination(ReadOnlySpan<byte> prior)
    {
        if (prior.Length is < 1 or > Recovered_ObservedPath.ManagedMaximumObservedBytes)
            throw new Recovered_PathContextException("NEW admission: explicit destination prior must contain1..4096 bytes.");
        return prior.ToArray();
    }
    private static void CopyCString(byte[] destination, int start, ReadOnlySpan<byte> text)
    {
        RequireRange(destination, start, text.Length + 1);
        text.CopyTo(destination.AsSpan(start)); destination[start + text.Length] = 0;
    }
    private static void AppendCString(byte[] destination, int start, ReadOnlySpan<byte> text)
        => CopyCString(destination, FindNul(destination, start), text);
    private static ReadOnlySpan<byte> GetCString(byte[] bytes) => bytes.AsSpan(0, FindNul(bytes, 0));
    private static int FindNul(byte[] bytes, int start)
    {
        if (start < 0 || start >= bytes.Length) throw new Recovered_PathContextException("NEW unsupported: unobserved string start.");
        int relative = bytes.AsSpan(start).IndexOf((byte)0);
        if (relative < 0) throw new Recovered_PathContextException("NEW unsupported: no observed NUL terminator.");
        return start + relative;
    }
    private static bool IsSeparator(byte value) => value is (byte)'/' or (byte)'\\';
    private static void RequireRange(byte[] bytes, int start, int count)
    {
        if (start < 0 || count < 0 || start > bytes.Length || count > bytes.Length - start)
            throw new Recovered_PathContextException("NEW unsupported: native read/write exceeds explicitly observed buffer.");
    }
}
