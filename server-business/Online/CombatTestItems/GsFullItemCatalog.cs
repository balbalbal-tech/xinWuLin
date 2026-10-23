using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.SourceEvidence;
internal readonly record struct GsItemTuple(int Genre,int Detail,int Particular);
internal sealed record GsItemOrigin(string Authority,string Commit,string SourcePath,string FileSha256,string GitBlob,int PhysicalLine,string RawRowSha256);
internal sealed record GsItemSourceRow(GsItemOrigin Origin,IReadOnlyList<string> Headers,IReadOnlyList<string> Cells,GsItemTuple? Tuple)
{
    internal bool CanGrant=>false;
    internal bool CanEquip=>false;
    internal bool CanUse=>false;
    internal bool CanDrop=>false;
    internal bool HasExecutableCombatStats=>false;
}
// Reimplemented after the uncommitted candidate was lost. Pure evidence only;
// the caller supplies whole files plus a deployment-trusted manifest hash.
internal sealed class GsFullItemCatalog
{
    private static readonly string[] Paths=["settings/item/cap.txt","settings/item/cloth.txt","settings/item/ring.txt","settings/item/shoe.txt","settings/item/usable.txt","settings/item/weapon.txt"];
    private readonly IReadOnlyDictionary<GsItemTuple,IReadOnlyList<GsItemSourceRow>> index;
    internal IReadOnlyList<GsItemSourceRow> Rows {get;}
    internal string ManifestSha256 {get;}
    private GsFullItemCatalog(List<GsItemSourceRow> rows,string sha)
    {
        Rows=rows.AsReadOnly();ManifestSha256=sha;
        index=new ReadOnlyDictionary<GsItemTuple,IReadOnlyList<GsItemSourceRow>>(rows.Where(r=>r.Tuple.HasValue).GroupBy(r=>r.Tuple!.Value)
            .ToDictionary(g=>g.Key,g=>(IReadOnlyList<GsItemSourceRow>)Array.AsReadOnly(g.ToArray())));
    }
    internal IReadOnlyList<GsItemSourceRow> FindAll(GsItemTuple tuple)=>index.TryGetValue(tuple,out var matches)?matches:Array.Empty<GsItemSourceRow>();
    internal GsItemSourceRow RequireUnique(GsItemTuple tuple)
    {
        var matches=FindAll(tuple);return matches.Count==1?matches[0]:throw new InvalidDataException(matches.Count==0?"gs_item_tuple_missing":"gs_item_tuple_ambiguous");
    }
    internal static GsFullItemCatalog Load(byte[] manifestBytes,string trustedSha,IReadOnlyDictionary<string,byte[]> sourceBytes)
    {
        if(manifestBytes.Length is <1 or >1048576||!Hex(trustedSha,64)||Hash(manifestBytes)!=trustedSha)throw new InvalidDataException("gs_item_manifest_hash");
        using(var doc=JsonDocument.Parse(manifestBytes))RejectDuplicates(doc.RootElement);
        var manifest=JsonSerializer.Deserialize<Manifest>(manifestBytes,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("gs_item_manifest");
        if(manifest.SchemaVersion!=1||manifest.Authority!="balbalbal-tech/gs"||!Hex(manifest.Commit,40)||manifest.Mode!="source-evidence-only-no-capabilities"||
            manifest.Tables is not{Length:6}||manifest.Tables.Any(t=>t is null)||!manifest.Tables.Select(t=>t.SourcePath).Order(StringComparer.Ordinal).SequenceEqual(Paths)||
            sourceBytes.Count!=6||!sourceBytes.Keys.Order(StringComparer.Ordinal).SequenceEqual(Paths))throw new InvalidDataException("gs_item_manifest_domain");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var rows=new List<GsItemSourceRow>();
        foreach(var t in manifest.Tables)
        {
            if(t.Bytes is <1 or >4194304||!Hex(t.Sha256,64)||!Hex(t.GitBlob,40)||!Hex(t.HeaderSha256,64)||t.Encoding!="gb18030"||
                t.Columns is not{Length:30}||t.Columns.Any(c=>c is null||c.Any(char.IsControl))||t.Columns[1]!="大类型"||t.Columns[2]!="副类型"||t.Columns[3]!="详细类别")throw new InvalidDataException("gs_item_table_schema");
            if(!sourceBytes.TryGetValue(t.SourcePath,out var bytes)||bytes is null||bytes.Length!=t.Bytes||Hash(bytes)!=t.Sha256||GitBlob(bytes)!=t.GitBlob)throw new InvalidDataException("gs_item_full_source_identity");
            var lines=Lines(bytes);if(lines.Count is <2 or >20000||Hash(lines[0])!=t.HeaderSha256)throw new InvalidDataException("gs_item_header_identity");
            string[] Decode(byte[] raw)
            {
                string s;try{s=encoding.GetString(raw);}catch(DecoderFallbackException e){throw new InvalidDataException("gs_item_encoding",e);}
                if(s.Contains('\0')||s.Contains('\r')||s.Contains('\n'))throw new InvalidDataException("gs_item_row_control");
                var cells=s.Split('\t');if(cells.Length!=30)throw new InvalidDataException("gs_item_row_columns");return cells;
            }
            var headers=Decode(lines[0]);if(!headers.SequenceEqual(t.Columns))throw new InvalidDataException("gs_item_header_columns");var immutableHeaders=Array.AsReadOnly(headers);
            for(int i=1;i<lines.Count;i++)
            {
                var cells=Decode(lines[i]);GsItemTuple? tuple=Number(cells[1],out int g)&&Number(cells[2],out int d)&&Number(cells[3],out int p)?new(g,d,p):null;
                rows.Add(new(new(manifest.Authority,manifest.Commit,t.SourcePath,t.Sha256,t.GitBlob,i+1,Hash(lines[i])),immutableHeaders,Array.AsReadOnly(cells),tuple));
            }
        }
        return new(rows,trustedSha);
    }
    private static List<byte[]> Lines(byte[] bytes)
    {
        var lines=new List<byte[]>();int start=0;
        for(int i=0;i<bytes.Length;i++)
        {
            if(bytes[i]==13&&(i+1==bytes.Length||bytes[i+1]!=10))throw new InvalidDataException("gs_item_line_endings");
            if(bytes[i]!=10)continue;if(i==start||bytes[i-1]!=13)throw new InvalidDataException("gs_item_line_endings");
            lines.Add(bytes.AsSpan(start,i-start-1).ToArray());start=i+1;
        }
        if(start<bytes.Length)lines.Add(bytes.AsSpan(start).ToArray());return lines;
    }
    private static bool Number(string s,out int n)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out n)&&n>=0;
    private static bool Hex(string? s,int length)=>s?.Length==length&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    internal static string GitBlob(byte[] b)=>Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes(FormattableString.Invariant($"blob {b.Length}\0")).Concat(b).ToArray())).ToLowerInvariant();
    private static void RejectDuplicates(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("gs_item_duplicate_property");RejectDuplicates(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())RejectDuplicates(x);
    }
    private sealed record Manifest(int SchemaVersion,string Authority,string Commit,string Mode,Table[] Tables);
    private sealed record Table(string SourcePath,long Bytes,string Sha256,string GitBlob,string HeaderSha256,string Encoding,string[] Columns);
}
