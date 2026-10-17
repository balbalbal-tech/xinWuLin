using System.Buffers.Binary;
using System.Text;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.NativeSkill701;

public readonly record struct NewSkill701ManagerInputObservation(int PhysicalRow, int OriginalIndex,
    int TableRows, int AcceptedRows, int Type, int MaxLevel, int MaxExpandLevel, int MaxExpandCellStatus);

/// <summary>Recovered input slice only: original ID/index map and known metadata words.
/// NEW managed representation, not a complete SkillManager or its unrelated maps/scripts.</summary>
internal sealed class Recovered_Skill701ManagerInputs
{
    private byte[]? records;
    private readonly Dictionary<int, int> indexById = [];
    internal int TableRows { get; }
    internal int AcceptedRows { get; }
    internal int OriginalIndex701 { get; }
    private readonly int expandCellStatus701;

    internal Recovered_Skill701ManagerInputs()
    {
        KTabFile table = Recovered_Skill701Loader.NewCanonicalInput;
        TableRows = table.Recovered_RowCount;
        records = new byte[checked(TableRows * 0x4c)]; // 6beeac: (3b8+1)*0x4c, 3b8=rows-1
        for (int index = 0; index < TableRows; index++)
        {
            // 6ca4b6 constructor-known words; unwritten name padding/+28 is never exposed.
            foreach (int offset in new[] { 0, 0x24, 0x2c, 0x30, 0x34, 0x38, 0x3c, 0x40, 0x44, 0x48 })
                Write(index, offset, -1);
            records[index * 0x4c + 4] = 0;
        }
        int idColumn = table.Recovered_FindColumn("ID"u8);
        int typeColumn = table.Recovered_FindColumn("Type"u8);
        int maxColumn = table.Recovered_FindColumn("MaxLevel"u8);
        int expandColumn = table.Recovered_FindColumn("MaxExpandLevel"u8);
        int accepted = 0;
        for (int row = 2; row <= TableRows; row++) // 6bef53 / 6bfb50: physical rows, including final row
        {
            int id = table.Recovered_GetInteger(row, idColumn, -1).Value; // 6befa7
            int type = table.Recovered_GetInteger(row, typeColumn, -2).Value % 100; // 6bf000 signed remainder
            if (id <= 0 || id > 0xffff || type < -1 || type > 50) continue; // 6bf01f..6bf04a
            int index = accepted + 1; // 6bf0e0..6bf0fc
            Write(index, 0, row); // 6bf10f
            Write(index, 0x24, type); // 6bf11b
            int max = table.Recovered_GetInteger(row, maxColumn, 20).Value; // 6bf259 -> +2c
            Write(index, 0x2c, max);
            var expand = table.Recovered_GetInteger(row, expandColumn, max); // 6bf2a8 -> +30
            Write(index, 0x30, expand.Value);
            if (type == -1) Write(index, 0x24, 0); // 6bf3a8, unrelated category maps omitted
            accepted++; // 6bf9f5
            indexById[id] = accepted; // 6bfa16 operator[] / 6bfa28: later duplicate replaces mapping
            if (id == 701) expandCellStatus701 = expand.Status;
        }
        AcceptedRows = accepted;
        OriginalIndex701 = Find(701); // 5d7476: map +108 find; missing=-1
        if (OriginalIndex701 <= 0 || OriginalIndex701 >= TableRows - 1 || Read(OriginalIndex701, 0) != 663)
            throw new InvalidDataException("Canonical 701 index is outside the proven cache/release domain.");
    }
    internal int Find(int id) => records is not null && indexById.TryGetValue(id, out int index) ? index : -1;
    internal int ReadOriginalType(int id)
    {
        if(records is null)throw new ObjectDisposedException(nameof(Recovered_Skill701ManagerInputs));
        int index=Find(id); //5d726b ->5d7476, actual owned ID/index map
        return index<0?-1:Read(index,0x24); //5d7279 /5d72a9
    }
    internal int MaxExpand701(int id)
    {
        int index = Find(id);
        if (id != 701 || index != OriginalIndex701) return -1; // NEW finite capability
        return Read(index, 0x30); // 5d71b8(...,true), not +2c
    }
    internal NewSkill701ManagerInputObservation Observe()
    {
        if (records is null) throw new ObjectDisposedException(nameof(Recovered_Skill701ManagerInputs));
        int i = OriginalIndex701;
        return new(Read(i, 0), i, TableRows, AcceptedRows, Read(i, 0x24), Read(i, 0x2c), Read(i, 0x30), expandCellStatus701);
    }
    internal void ReleaseRecords() { records = null; } // 6be65b delete[] / 6be664 null
    internal void ReleaseIndex() => indexById.Clear(); // NEW managed representation of later map destruction
    private int Read(int index, int offset) => BinaryPrimitives.ReadInt32LittleEndian(records!.AsSpan(index * 0x4c + offset, 4));
    private void Write(int index, int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(records!.AsSpan(index * 0x4c + offset, 4), value);
}
