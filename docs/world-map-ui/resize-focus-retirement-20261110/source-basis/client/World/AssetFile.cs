using System.Buffers.Binary;
using System.Text.Json;
namespace Jianxia2.Client.World;

// Local presentation files are selected by bounded safe paths, not historical digests.
// This does not validate account, gameplay, network or save data.
internal static class AssetFile
{
    internal static int Limit(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    { ".gltf" => 8 * 1024 * 1024, ".bin" => 32 * 1024 * 1024, ".png" or ".ttf" or ".otf" => 16 * 1024 * 1024, _ => 48 * 1024 * 1024 };
    internal static byte[] Read(string root, string relative, CancellationToken stop, int? limit = null)
    {
        try
        {
            if (string.IsNullOrEmpty(relative) || relative.Contains('\\') || relative.Contains(':') || Path.IsPathRooted(relative) || relative.Split('/').Any(p => p is "" or "." or ".."))
                throw new InvalidDataException("unsafe_asset_path");
            root = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
            string path = Path.GetFullPath(Path.Combine(root, relative));
            if (!path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw new InvalidDataException("asset_path_escape");
            for (string? at = path; at is not null && at.Length >= root.Length; at = Path.GetDirectoryName(at))
                if ((File.GetAttributes(at) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("asset_symlink_refused");
            using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            int bound = limit ?? Limit(relative);
            long length = input.Length;
            if (bound <= 0 || length <= 0 || length > bound) throw new InvalidDataException("asset_size_limit");
            // Allocate exactly one bounded payload instead of a growing stream plus ToArray copy.
            stop.ThrowIfCancellationRequested();
            byte[] bytes = new byte[checked((int)length)];
            int offset = 0;
            while (offset < bytes.Length)
            {
                stop.ThrowIfCancellationRequested();
                int count = input.Read(bytes, offset, Math.Min(65536, bytes.Length - offset));
                if (count == 0) throw new InvalidDataException("asset_changed_during_read");
                offset += count;
            }
            stop.ThrowIfCancellationRequested();
            if (input.ReadByte() != -1 || input.Length != length)
                throw new InvalidDataException("asset_changed_during_read");
            if ((Path.GetExtension(relative).ToLowerInvariant() is ".json" or ".gltf") && bytes.AsSpan().StartsWith(new byte[] {239,187,191})) bytes = bytes[3..];
            Validate(relative, bytes);
            return bytes;
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException)
        { throw new InvalidDataException("asset_read_failed:" + relative + ":" + e.Message, e); }
    }
    internal static void Validate(string path, byte[] bytes)
    {
        if (bytes.Length == 0) throw new InvalidDataException("empty_asset:" + path);
        string extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension is ".json" or ".gltf")
        {
            using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 64 });
            if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new InvalidDataException("asset_json_object_required:" + path);
            CheckObject(doc.RootElement, path);
            if (extension == ".gltf" && (!doc.RootElement.TryGetProperty("asset", out var asset) || asset.ValueKind != JsonValueKind.Object || !asset.TryGetProperty("version", out var version) || version.ValueKind != JsonValueKind.String || version.GetString() != "2.0"))
                throw new InvalidDataException("asset_gltf_version:" + path);
        }
        else if (extension == ".png")
        {
            ReadOnlySpan<byte> signature = [137, 80, 78, 71, 13, 10, 26, 10];
            if (bytes.Length < 33 || !bytes.AsSpan(0, 8).SequenceEqual(signature) || !bytes.AsSpan(12, 4).SequenceEqual("IHDR"u8)) throw new InvalidDataException("asset_png_format:" + path);
            uint width = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16, 4)), height = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20, 4));
            if (width == 0 || height == 0 || width > 8192 || height > 8192 || (ulong)width * height > 16_777_216) throw new InvalidDataException("asset_png_dimensions:" + path);
        }
        else if (extension == ".gz" && (bytes.Length < 18 || bytes[0] != 31 || bytes[1] != 139 || bytes[2] != 8))
            throw new InvalidDataException("asset_gzip_format:" + path);
        else if ((extension is ".ttf" or ".otf") && (bytes.Length < 12 || !(bytes.AsSpan(0, 4).SequenceEqual(new byte[] {0, 1, 0, 0}) || bytes.AsSpan(0, 4).SequenceEqual("OTTO"u8) || bytes.AsSpan(0, 4).SequenceEqual("true"u8))))
            throw new InvalidDataException("asset_font_format:" + path);
    }
    private static void CheckObject(JsonElement value, string path)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            HashSet<string> keys = new(StringComparer.Ordinal);
            foreach (var property in value.EnumerateObject())
            {
                if (!keys.Add(property.Name)) throw new InvalidDataException("duplicate_asset_json_field:" + path + ":" + property.Name);
                CheckObject(property.Value, path);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) CheckObject(item, path);
    }
}
