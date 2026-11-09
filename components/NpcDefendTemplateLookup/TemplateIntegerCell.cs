namespace Jianxia2.SourceComponents;
public sealed partial class NpcDefendTemplateLookup
{
    // Already indexed KTabFile cell, not an arbitrary TSV parser. Bounds failures
    // and zero-length entries use the supplied default; success uses 31 bytes.
    // NEW: reject atoi overflow rather than inventing native undefined behavior.
    public static int ReadReachedIntegerCell(bool cellInBounds,ReadOnlySpan<byte> cell,int fallback)
    {
        if(!cellInBounds||cell.IsEmpty)return fallback;
        cell=cell[..Math.Min(cell.Length,31)];
        int i=0;while(i<cell.Length&& (cell[i]==32||(cell[i]>=9&&cell[i]<=13)))i++;
        bool negative=false;
        if(i<cell.Length&&(cell[i]==43||cell[i]==45)){negative=cell[i]==45;i++;}
        long value=0,limit=negative?2147483648L:2147483647L;
        while(i<cell.Length&&cell[i]>=48&&cell[i]<=57){value=value*10+cell[i++]-48;if(value>limit)throw new ArgumentOutOfRangeException(nameof(cell),"NEW bounded atoi domain excludes overflow.");}
        return (int)(negative?-value:value);
    }
    public bool InsertReachedTemplateCell(ReadOnlySpan<byte> name,bool cellInBounds,ReadOnlySpan<byte> defenseCell)
        =>InsertReachedParsedTemplate(name,ReadReachedIntegerCell(cellInBounds,defenseCell,0));
}
