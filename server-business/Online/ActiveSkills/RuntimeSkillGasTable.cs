using System.Globalization;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Source-only bounded table reader. No Lua, execution, owner or amount fallback.
internal static class RuntimeSkillGasTable
{
    internal static IReadOnlyDictionary<int,int> Read(byte[] original,byte[] effective,IReadOnlyList<MobileSkillRuntimeRow> rows)
    {
        if(original.Length is <1 or >2097152||effective.Length is <1 or >2097152)throw new InvalidDataException("gas_cost_table_size");
        var before=Lines(original);var after=Lines(effective);
        if(before.Count!=after.Count||before.Count<2||before.Count>10000||!before[0].AsSpan().SequenceEqual(after[0]))throw new InvalidDataException("gas_cost_table_shape");
        var header=Encoding.ASCII.GetString(Body(before[0])).Split('\t');
        int Column(string name){var found=header.Select((v,i)=>(v,i)).Where(p=>p.v==name).ToArray();return found.Length==1?found[0].i:throw new InvalidDataException("gas_cost_table_header");}
        int idColumn=Column("ID"),scriptColumn=Column("LvlSetScript");
        var attributes=Enumerable.Range(1,4).Select(n=>Column("DefaultAttrib"+n)).ToArray();
        var values=Enumerable.Range(1,4).Select(n=>Column("DefaultValue"+n)).ToArray();
        var selected=rows.Where(r=>r.Cost.SourceKind=="server-table-default").ToArray();
        var permitted=selected.ToDictionary(r=>r.TableLine);
        var foundIds=new HashSet<int>();var result=new Dictionary<int,int>();
        for(int index=1;index<before.Count;index++)
        {
            var left=Cells(Body(before[index]));var right=Cells(Body(after[index]));
            if(!permitted.TryGetValue(index+1,out var row))
            {
                if(!before[index].AsSpan().SequenceEqual(after[index]))throw new InvalidDataException("gas_cost_table_non_cost_change");
                // Duplicate selected IDs anywhere in the full table are forbidden.
                if(left.Length>idColumn&&int.TryParse(Ascii(left[idColumn]),NumberStyles.None,CultureInfo.InvariantCulture,out int id)&&selected.Any(r=>r.SourceSkillId==id)&&!foundIds.Add(id))throw new InvalidDataException("gas_cost_table_duplicate_id");
                continue;
            }
            if(left.Length!=header.Length||right.Length!=header.Length||Ending(before[index])!=Ending(after[index]))throw new InvalidDataException("gas_cost_table_row_shape");
            if(Ascii(left[idColumn])!=row.SourceSkillId.ToString(CultureInfo.InvariantCulture)||!foundIds.Add(row.SourceSkillId))throw new InvalidDataException("gas_cost_table_id");
            var expectedPath=row.Source.UpstreamPath;
            // Exact source mapping was independently pinned by the original table and template;
            // compare actual GBK bytes, not a lossy ASCII conversion of a Chinese path.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var sourcePath=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetBytes("\\"+expectedPath.Replace('/','\\'));
            if(!left[scriptColumn].AsSpan().SequenceEqual(sourcePath))throw new InvalidDataException("gas_cost_table_script_mapping");
            int costColumn=-1,count=0;
            for(int a=0;a<attributes.Length;a++)
            {
                string attr=Ascii(left[attributes[a]]);
                if(!attr.StartsWith("cost_",StringComparison.Ordinal))continue;
                if(attr!="cost_gas_point")throw new InvalidDataException("gas_cost_table_category");
                costColumn=values[a];count++;
            }
            if(count!=1)throw new InvalidDataException("gas_cost_table_missing_or_duplicate_cost");
            for(int column=0;column<header.Length;column++)if(column!=costColumn&&!left[column].AsSpan().SequenceEqual(right[column]))throw new InvalidDataException("gas_cost_table_non_cost_change");
            string text=Ascii(right[costColumn]);
            if(text.Length is <1 or >7||text[0] is <'1' or >'9'||text.Any(c=>c is <'0' or >'9')||!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int amount)||amount!=row.Cost.Amount)throw new InvalidDataException("gas_cost_table_amount");
            result.Add(row.SourceSkillId,amount);
        }
        if(result.Count!=selected.Length||foundIds.Count!=selected.Length)throw new InvalidDataException("gas_cost_table_coverage");
        return result;
    }
    private static string Ascii(byte[] value)=>Encoding.ASCII.GetString(value);
    private static int Ending(byte[] value)=>value.Length>1&&value[^2]==13&&value[^1]==10?2:value.Length>0&&value[^1]==10?1:0;
    private static byte[] Body(byte[] value)=>value[..(value.Length-Ending(value))];
    private static List<byte[]> Lines(byte[] value)
    {
        var lines=new List<byte[]>();int start=0;
        for(int i=0;i<value.Length;i++)if(value[i]==10){lines.Add(value[start..(i+1)]);start=i+1;}
        if(start<value.Length)lines.Add(value[start..]);return lines;
    }
    private static byte[][] Cells(byte[] line)
    {
        var cells=new List<byte[]>();int start=0;
        for(int i=0;i<=line.Length;i++)if(i==line.Length||line[i]==9){cells.Add(line[start..i]);start=i+1;}
        return cells.ToArray();
    }
}
