using System.Text.Json;
namespace Jianxia2.BusinessHost.StarterStory;

// This is a lossless source configuration reader, not an executable-task allowlist.
// Source equality precedes publication; existing whole-task admission remains authoritative.
internal static class SourceTaskConfiguration
{
    internal static Dictionary<string,IReadOnlyList<GsTaskSourceRow>> Load(byte[] bytes,
        IReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>> pinned)
    {
        if(bytes.Length is <2 or >16_777_216)throw new InvalidDataException("task_source_configuration_budget");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});
        var root=doc.RootElement;
        Properties(root,"schemaVersion","classification","sourceRevisionSha1","tables");
        if(root.GetProperty("schemaVersion").GetInt32()!=1 || root.GetProperty("classification").GetString()!="pinned-GS-task-source-configuration" ||
           root.GetProperty("sourceRevisionSha1").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")
            throw new InvalidDataException("task_source_configuration_identity");
        var tables=root.GetProperty("tables");Properties(tables,"main","condition","prize","dialog");
        var result=new Dictionary<string,IReadOnlyList<GsTaskSourceRow>>(StringComparer.Ordinal);
        foreach(var name in new[]{"main","condition","prize","dialog"})
        {
            var array=tables.GetProperty(name);var expected=pinned[name];
            if(array.ValueKind!=JsonValueKind.Array||array.GetArrayLength()!=expected.Count)
                throw new InvalidDataException("task_source_configuration_rows");
            var rows=new List<GsTaskSourceRow>();int i=0;
            foreach(var row in array.EnumerateArray())
            {
                Properties(row,"line","id","cells");var source=expected[i++];
                int line=row.GetProperty("line").GetInt32(),id=row.GetProperty("id").GetInt32();
                var cells=row.GetProperty("cells");
                if(line!=source.Line||id!=source.Id||cells.ValueKind!=JsonValueKind.Array||cells.GetArrayLength()!=source.Cells.Count)
                    throw new InvalidDataException("task_source_configuration_provenance");
                var values=new List<string>();int c=0;
                foreach(var cell in cells.EnumerateArray())
                {
                    if(cell.ValueKind!=JsonValueKind.String||cell.GetString()!=source.Cells[c++])
                        throw new InvalidDataException("task_source_configuration_cell");
                    values.Add(cell.GetString()!);
                }
                rows.Add(new(name,line,id,values.AsReadOnly(),source.Origin));
            }
            result.Add(name,rows.AsReadOnly());
        }
        return result;
    }
    internal static Dictionary<string,IReadOnlyList<GsTaskSourceRow>> LoadFile(string path,
        IReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>> pinned)
    {
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length is <2 or >4_194_304)throw new InvalidDataException("task_source_configuration_compressed_budget");
        using var gzip=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress);
        using var decoded=new MemoryStream();byte[] buffer=new byte[32768];int count;
        while((count=gzip.Read(buffer))!=0) {
            if(decoded.Length+count>16_777_216)throw new InvalidDataException("task_source_configuration_budget");
            decoded.Write(buffer,0,count);
        }
        return Load(decoded.ToArray(),pinned);
    }
    private static void Properties(JsonElement value,params string[] names)
    {
        if(value.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("task_source_configuration_object");
        var remaining=new HashSet<string>(names,StringComparer.Ordinal);
        foreach(var property in value.EnumerateObject())
            if(!remaining.Remove(property.Name))throw new InvalidDataException("task_source_configuration_property");
        if(remaining.Count!=0)throw new InvalidDataException("task_source_configuration_missing_property");
    }
}
