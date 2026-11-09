using Jianxia2.BusinessHost;
namespace Jianxia2.SourceComponents;
public readonly record struct NpcAttackTemplate(int Physical68,int Magic6c);
public static class NpcAttackTemplateSource
{
    // Reached loader row, not whole template admission or live NPC construction.
    public static NpcAttackTemplate ReadReachedRow(NpcTemplateRawTable table,int row)
    {
        if(row<1||row>=table.RowCount)throw new ArgumentOutOfRangeException(nameof(row));
        return new(Read(15),Read(16));
        int Read(int column)
        {
            bool exists=table.TryReadCell(row,column,out var cell);
            var bytes=exists?cell.Span: "0"u8;
            int nul=bytes.IndexOf((byte)0);if(nul>=0)bytes=bytes[..nul];
            // NEW bounded parser domain; no lossy ASCII replacement or unsafe strcpy.
            if(bytes.Length>63)throw new NotSupportedException("Native text parser copy domain exceeds finite safety bound.");
            Span<char> chars=stackalloc char[bytes.Length];
            for(int i=0;i<bytes.Length;i++){if(bytes[i]>127)throw new NotSupportedException("Non-ASCII attack expression.");chars[i]=(char)bytes[i];}
            if(!SourceMonsterDropCountText.TryParse(chars,out int value))throw new NotSupportedException("Unsupported native atoi overflow domain.");
            return value;
        }
    }
}
