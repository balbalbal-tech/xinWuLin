namespace Jianxia2.SourceEvidence;
// This adapter validates an existing finite capability's source evidence only.
// It returns the same inert raw row; it creates no item, slot, stat or permission.
internal sealed record GsPinnedItemSource(GsItemTuple Tuple,string SourcePath,string FileSha256,int PhysicalLine,IReadOnlyList<string> Cells);
internal static class GsPinnedItemSourceVerifier
{
    internal static GsItemSourceRow Verify(GsFullItemCatalog catalog,GsPinnedItemSource pin)
    {
        var row=catalog.RequireUnique(pin.Tuple);
        if(row.Origin.SourcePath!=pin.SourcePath||row.Origin.FileSha256!=pin.FileSha256||row.Origin.PhysicalLine!=pin.PhysicalLine)
            throw new InvalidDataException("gs_item_pin_identity");
        if(pin.Cells is not{Count:30}||!row.Cells.SequenceEqual(pin.Cells))throw new InvalidDataException("gs_item_pin_cells");
        return row;
    }
}
