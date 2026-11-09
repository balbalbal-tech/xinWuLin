namespace Jianxia2.SourceComponents;
public readonly record struct NpcMovementTemplate(byte Kind44,byte Speed4e);
public static class NpcTemplateMovement
{
    // Reached row after original name/loader admission; zero-based columns 1 and 5.
    public static NpcMovementTemplate ReadReachedRow(NpcTemplateRawTable table,int row)
    {
        if(row<1||row>=table.RowCount)throw new ArgumentOutOfRangeException(nameof(row));
        bool k=table.TryReadCell(row,1,out var kind),s=table.TryReadCell(row,5,out var speed);
        return new(unchecked((byte)NpcDefendTemplateLookup.ReadReachedIntegerCell(k,kind.Span,0)),
            unchecked((byte)NpcDefendTemplateLookup.ReadReachedIntegerCell(s,speed.Span,0)));
    }
    public static void BindReached5ad5fb(NpcMovementTemplate template,Action<byte> writeD5,Func<byte> readD5,IDamageRawSource attributes)
    {
        if(template.Kind44==5)throw new NotSupportedException("Kind5 bypasses this reached template-byte branch; use its separate original path.");
        writeD5(template.Speed4e);
        attributes.Write60abe0(0x99,unchecked((sbyte)readD5()),0);
        attributes.Write60abe0(0x9a,unchecked((sbyte)readD5()),0);
    }
}
