namespace Jianxia2.SourceComponents;
// Finite raw-buffer path after conversion was proven unnecessary. Not file/cache startup.
public sealed class NpcTemplateRawTable
{
    private readonly byte[] bytes;
    private readonly (int Start,int Length)[][] rows;
    public int RowCount=>rows.Length;
    public int ColumnCount {get;}
    public NpcTemplateRawTable(ReadOnlySpan<byte> source,bool conversionRequired)
    {
        if(conversionRequired)throw new NotSupportedException("Original conversion callee is not implemented; raw fallback is forbidden.");
        // NEW bounded resource domain, not an original file-size gate.
        if(source.Length>16*1024*1024)throw new ArgumentOutOfRangeException(nameof(source));
        bytes=source.ToArray();var all=new List<(int,int)[]>();int p=0,max=0;
        while(p<bytes.Length){
            var line=new List<(int,int)>();
            while(p<bytes.Length){
                int begin=p;while(p<bytes.Length&&bytes[p]!=9&&bytes[p]!=10&&bytes[p]!=13)p++;
                line.Add((begin,p-begin));
                if(p==bytes.Length)break;
                byte delimiter=bytes[p++];
                if(p==bytes.Length)break;
                if(delimiter==13||delimiter==10){if(delimiter==13&&bytes[p]==10)p++;break;}
            }
            max=Math.Max(max,line.Count);all.Add(line.ToArray());
        }
        rows=all.ToArray();ColumnCount=max;
    }
    public bool TryReadCell(int row,int column,out ReadOnlyMemory<byte> cell)
    {
        cell=ReadOnlyMemory<byte>.Empty;
        if(row<0||row>=RowCount||column<0||column>=ColumnCount)return false;
        if(column>=rows[row].Length)return true; // original zero-initialized rectangular entry
        var item=rows[row][column];cell=bytes.AsMemory(item.Start,item.Length);return true;
    }
    public NpcDefendTemplateLookup LoadDefenseProjection()
    {
        var result=new NpcDefendTemplateLookup([],0); // reached loader clears fallback record
        for(int row=1;row<RowCount;row++){
            if(!TryReadCell(row,0,out var cell))continue;
            ReadOnlySpan<byte> name=cell.Span;int nul=name.IndexOf((byte)0);if(nul>=0)name=name[..nul];
            if(name.IsEmpty||name.Length>63)continue;
            bool valid=TryReadCell(row,2,out var defense);
            result.InsertReachedTemplateCell(name,valid,defense.Span);
        }
        return result;
    }
}
