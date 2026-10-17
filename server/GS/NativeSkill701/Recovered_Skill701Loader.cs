using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.NativeSkill701;

internal static class Recovered_Skill701Loader
{
    private static readonly Lazy<KTabFile> CanonicalTable = new(ReadCanonical);
    internal static KTabFile NewCanonicalInput => CanonicalTable.Value;
    private const int Row = 663;
    private const int Level = 2;
    private const int LevelBase = Level * 0x160;

    internal static byte[] LoadPrefix(byte[] storage)
    {
        KTabFile table = CanonicalTable.Value;
        // 6aa77e loaded=false -> 6a59b6. Integer bindings include missing-column defaults.
        foreach (var binding in Recovered_Skill701Bindings.Static)
        {
            Write(storage, binding.Offset, Integer(table, binding.Key, binding.DefaultValue));
            if (binding.Key == "Type")
            {
                int type = Read(storage, 0x18);
                if (type == -1) type = 0; // 6a5b07
                Write(storage, 0x1c, type / 100); // 6a5b2c, signed truncation
                Write(storage, 0x18, type % 100); // 6a5b5a
            }
        }
        Write(storage, 0x3c, Read(storage, 0x3c) & 0x3870); // 6a61f1
        if (Read(storage, 0x98 + LevelBase) != 0) throw new InvalidOperationException("Expected fresh level slot.");
        // 6aa7f8 -> 6a6200: real original level slot, not a Host damage projection.
        foreach (var binding in Recovered_Skill701Bindings.Level)
            Write(storage, LevelBase + binding.Offset, Integer(table, binding.Key, binding.DefaultValue));
        Write(storage, LevelBase + 0xa8, 0); // 6a66c9
        Write(storage, LevelBase + 0xac, 0); // 6a66fe
        byte[] radius = Bytes(table, "EffectRadius", 8); // 6a6748
        // Canonical 701's actual single token "1" follows strtok/atoi at 6a6758/6a677f.
        // Other token forms have not been admitted to this finite owner.
        if (!radius.AsSpan().SequenceEqual("1"u8)) throw new NotSupportedException("Unproved EffectRadius branch.");
        Write(storage, LevelBase + 0xa8, 1); // 6a67ae; no second token -> 6a6878
        foreach (int offset in new[] { 0x108, 0x10c, 0x110, 0x118 })
            Write(storage, LevelBase + offset, -1); // 6a68a6/6a68db/6a6910/6a6945
        for (int i = 1; i <= 20; i++) // 6a6958..6a6be1: cmp 0x14; absent columns use empty default
            if (Bytes(table, $"DefaultAttrib{i}", 32).Length != 0)
                throw new NotSupportedException("Nonempty original default-attribute dispatch is unsupported.");
        byte[] script = Bytes(table, "LvlSetScript", 0x104); // 6a6c61
        if (script.Length == 0) throw new InvalidDataException("Canonical 701 script must be nonempty.");
        // STOP before 6a6c8e -> 6f648c. Do not run 6aa828 loaded=1 or 6c0645 cache install.
        return script;
    }

    private static KTabFile ReadCanonical()
    {
        using Stream stream = typeof(Recovered_Skill701Loader).Assembly.GetManifestResourceStream("OriginalSkill701Table.base64")
            ?? throw new InvalidDataException("Missing original skills resource.");
        using var reader = new StreamReader(stream);
        byte[] raw = Convert.FromBase64String(reader.ReadToEnd());
        if (raw.Length != 470245 || !Convert.ToHexString(SHA256.HashData(raw)).Equals(
            "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Original skills byte identity mismatch.");
        var table = new KTabFile(raw, Recovered_TableInputForm.ConfirmedPlainBytes);
        if (table.Recovered_FindRow("701"u8) != Row || Integer(table, "ID", 0) != 701 || Integer(table, "MaxLevel", 0) != 20)
            throw new InvalidDataException("Original row 701 identity mismatch.");
        return table;
    }
    private static int Integer(KTabFile table, string key, int fallback) =>
        table.Recovered_GetInteger(Row, table.Recovered_FindColumn(Encoding.ASCII.GetBytes(key)), fallback).Value;
    private static byte[] Bytes(KTabFile table, string key, int capacity) =>
        table.Recovered_GetString(Row, table.Recovered_FindColumn(Encoding.ASCII.GetBytes(key)), capacity: capacity).Recovered_CopyBytes();
    private static int Read(byte[] storage, int offset) => BinaryPrimitives.ReadInt32LittleEndian(storage.AsSpan(offset, 4));
    private static void Write(byte[] storage, int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(storage.AsSpan(offset, 4), value);
}
