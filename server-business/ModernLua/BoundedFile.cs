namespace Jianxia2.BusinessScripts;

internal static class BoundedFile
{
    internal static byte[] Read(string path, int limit)
    {
        using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Read(stream, limit);
    }
    internal static byte[] Read(Stream stream, int limit)
    {
        if (limit < 0 || limit > 8 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(limit));
        // One opened handle, never a length-stat followed by a second open.
        // Read at most limit+1 even if the file grows or the path is replaced.
        byte[] buffer = new byte[limit + 1];
        int count = 0;
        while (count < buffer.Length)
        {
            int read = stream.Read(buffer.AsSpan(count));
            if (read == 0) break;
            count += read;
        }
        if (count > limit) throw new InvalidDataException("bounded_file_size_limit");
        return buffer.AsSpan(0, count).ToArray();
    }
}
