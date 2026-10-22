using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.CombatTestMap;

// Complete original GS table. PhysicalLine is provenance, NOT a native/Unity ID.
// Raw cells are evidence, not permission to execute AI, scripts, drops or combat.
internal sealed class GsNpcTemplateRow
{
    internal int PhysicalLine { get; }
    internal string RawRowSha256 { get; }
    internal IReadOnlyList<string> Cells { get; }
    internal string TemplateKey => Cells[0];
    internal GsNpcTemplateRow(int line, string[] cells, byte[] originalRow)
    { PhysicalLine=line; Cells=Array.AsReadOnly((string[])cells.Clone()); RawRowSha256=Convert.ToHexString(SHA256.HashData(originalRow)).ToLowerInvariant(); }
}

internal sealed class GsNpcTemplateCatalog
{
    internal IReadOnlyList<string> Headers { get; }
    internal IReadOnlyList<GsNpcTemplateRow> Rows { get; }
    private readonly Dictionary<string,GsNpcTemplateRow[]> byKey;
    private static readonly Encoding Gbk=CreateEncoding();
    private static Encoding CreateEncoding()
    { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback); }
    private GsNpcTemplateCatalog(string[] headers,GsNpcTemplateRow[] rows)
    { Headers=Array.AsReadOnly(headers);Rows=Array.AsReadOnly(rows);byKey=rows.GroupBy(r=>r.TemplateKey,StringComparer.Ordinal).ToDictionary(g=>g.Key,g=>g.ToArray(),StringComparer.Ordinal); }
    // A key can be used only when explicitly referenced by the original spawn file
    // and unique in this table. Duplicate names elsewhere remain fully preserved.
    internal GsNpcTemplateRow RequireUniqueSpawnTemplate(string template)
    { if(string.IsNullOrEmpty(template)||!byKey.TryGetValue(template,out var rows)||rows.Length!=1)throw new InvalidDataException("combat_test_template_not_unique");return rows[0]; }
    internal static GsNpcTemplateCatalog Parse(byte[] bytes)
    {
        if(bytes.Length is 0 or >1_000_000)throw new InvalidDataException("gs_npc_table_budget");
        string text;
        try{text=Gbk.GetString(bytes);}catch(DecoderFallbackException e){throw new InvalidDataException("gs_npc_table_encoding",e);}
        var lines=text.Split("\r\n",StringSplitOptions.None);
        int count=lines.Length-(lines[^1].Length==0?1:0);
        if(count<2||count>10001)throw new InvalidDataException("gs_npc_table_rows");
        var rawLines=new List<byte[]>();int start=0;
        for(int pos=0;pos<bytes.Length;pos++)
        {
            if(bytes[pos]!=10)continue;
            if(pos==start||bytes[pos-1]!=13)throw new InvalidDataException("gs_npc_table_line");
            rawLines.Add(bytes.AsSpan(start,pos-start-1).ToArray());start=pos+1;
        }
        if(start<bytes.Length)rawLines.Add(bytes.AsSpan(start).ToArray());
        if(rawLines.Count!=count)throw new InvalidDataException("gs_npc_table_line_alignment");
        var headers=lines[0].Split('\t');
        if(headers.Length!=54||headers[0]!="模板名字"||headers[4]!="生命"||headers[15]!="物理攻击加成"||headers[23]!="AI类型"||headers[37]!="掉落物设定文件"||headers[47]!="BodyRadius"||headers[52]!="行为树脚本"||headers[53]!="")throw new InvalidDataException("gs_npc_table_schema");
        if(Convert.ToHexString(SHA256.HashData(rawLines[0])).ToLowerInvariant()!="f50f41c33444a4a1dd9549d0100bb61a3b48566421d4d88dbaa498cf5a5a175a")throw new InvalidDataException("gs_npc_table_header_changed");
        var rows=new GsNpcTemplateRow[count-1];
        for(int i=1;i<count;i++)
        {
            if(lines[i].Contains('\r')||lines[i].Contains('\n')||lines[i].Contains('\0'))throw new InvalidDataException("gs_npc_table_line");
            var cells=lines[i].Split('\t');
            if(cells.Length!=headers.Length)throw new InvalidDataException("gs_npc_table_row_shape");
            rows[i-1]=new(i+1,cells,rawLines[i]);
        }
        return new(headers,rows);
    }
}
