namespace Jianxia2.SourceComponents;
public static class NpcBlueMovement
{
    // A reached row projection, not the original manager's row-count or selection loop.
    public static ushort ReadReachedMoveSpeed(NpcTemplateRawTable table,int row)
    {
        if(row<1||row>=table.RowCount)throw new ArgumentOutOfRangeException(nameof(row));
        int column=-1;
        for(int i=0;i<table.ColumnCount;i++)
            if(table.TryReadCell(0,i,out var header)&&header.Span.SequenceEqual("MoveSpeed"u8)){column=i;break;}
        if(column<0)throw new ArgumentException("Missing MoveSpeed source field.");
        bool found=table.TryReadCell(row,column,out var cell);
        return unchecked((ushort)NpcDefendTemplateLookup.ReadReachedIntegerCell(found,cell.Span,0));
    }
    public static void ApplyReached9062be(Func<byte> readD5,Func<ushort> readSelectedWord0a,Action<byte> writeD5,IDamageRawSource attributes)
    {
        byte previous=readD5();ushort addition=readSelectedWord0a();
        writeD5(unchecked((byte)(previous+addition)));
        attributes.Write60abe0(0x99,unchecked((sbyte)readD5()),0);
        attributes.Write60abe0(0x9a,unchecked((sbyte)readD5()),0);
    }
}
