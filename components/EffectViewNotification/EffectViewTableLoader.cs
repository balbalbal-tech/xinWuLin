namespace Jianxia2.SourceComponents;
public sealed partial class EffectViewNotification
{
    // Reached 6bff6c after successful KTab load. Explicit raw/no-conversion domain.
    public static EffectViewNotification LoadReachedRawTable(ReadOnlySpan<byte> source,bool conversionRequired)
    {
        var table=new NpcTemplateRawTable(source,conversionRequired);
        ushort[] cells=new ushort[164*6];
        for(int row=0;row<164;row++)for(int col=0;col<6;col++)
        {
            // Native API indices are one based; header and first label column skipped.
            bool valid=table.TryReadCell(row+1,col+1,out var cell);
            int value=NpcDefendTemplateLookup.ReadReachedIntegerCell(valid,cell.Span,0);
            cells[row*6+col]=unchecked((ushort)value);
        }
        return new EffectViewNotification(cells);
    }
}
