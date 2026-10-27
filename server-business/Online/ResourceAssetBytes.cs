using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost;

// Local resource/config decoding only. Never use for network frames, authentication,
// save snapshots/commit chains, request fingerprints, owner leases or CAS identities.
internal static class ResourceAssetBytes
{
    internal static byte[] Read(Stream stream, int maximumBytes)
    {
        if (maximumBytes < 1) throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        using var output = new MemoryStream();
        var buffer = new byte[Math.Min(maximumBytes, 65536)];
        int n;
        while ((n = stream.Read(buffer)) != 0)
        {
            if (output.Length + n > maximumBytes) throw new InvalidDataException("resource_asset_budget");
            output.Write(buffer, 0, n);
        }
        if (output.Length == 0) throw new InvalidDataException("resource_asset_empty");
        return output.ToArray();
    }
    internal static byte[] ReadFile(string path, int maximumBytes)
    { using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read); return Read(stream, maximumBytes); }
    internal static byte[] ReadLegacyTable(string path,int maximumBytes)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        return encoding.GetBytes(Text(ReadFile(path,maximumBytes),encoding));
    }
    internal static byte[] ReadSystemTimeTable(string path,int maximumBytes)
    {
        var bytes=ReadLegacyTable(path,maximumBytes);
        var rows=Encoding.Latin1.GetString(bytes).Split('\n').Where(x=>x.Length>0).Select(x=>x.Split('\t')).ToArray();
        if(rows.Length<2)throw new InvalidDataException("system_time_table_schema");
        var header=rows[0];
        var columns=new[]{"HOUR","MIN","SCRIPT"}.Select(name=>Array.FindIndex(header,x=>x==name)).ToArray();
        if(columns.Any(x=>x<0)||new[]{"HOUR","MIN","SCRIPT"}.Any(name=>header.Count(x=>x==name)!=1))throw new InvalidDataException("system_time_table_schema");
        foreach(var row in rows.Skip(1))
            if(row.Length<=columns.Max()||!int.TryParse(row[columns[0]],System.Globalization.NumberStyles.Integer,System.Globalization.CultureInfo.InvariantCulture,out _)||
                !int.TryParse(row[columns[1]],System.Globalization.NumberStyles.Integer,System.Globalization.CultureInfo.InvariantCulture,out _)||
                row[columns[2]].Length is <1 or >259||row[columns[2]].Contains('\0'))throw new InvalidDataException("system_time_table_row");
        return bytes;
    }
    internal static byte[] Json(byte[] bytes) => bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? bytes[3..] : bytes;
    internal static JsonDocument ParseJson(byte[] bytes, JsonDocumentOptions options = default)
    {
        var doc=JsonDocument.Parse(Json(bytes),options);
        try { Unique(doc.RootElement); return doc; } catch { doc.Dispose(); throw; }
    }
    private static void Unique(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var property in value.EnumerateObject())
            { if(!names.Add(property.Name))throw new InvalidDataException("resource_asset_duplicate_json_key"); Unique(property.Value); }
        }
        else if(value.ValueKind==JsonValueKind.Array)foreach(var child in value.EnumerateArray())Unique(child);
    }
    internal static string Text(byte[] bytes, Encoding fallback)
    {
        var text = bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf })
            ? new UTF8Encoding(false, true).GetString(bytes, 3, bytes.Length - 3) : fallback.GetString(bytes);
        return text.Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}
