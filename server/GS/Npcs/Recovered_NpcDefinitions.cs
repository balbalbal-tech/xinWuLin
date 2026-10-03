using System.Collections.ObjectModel;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.Npcs;

/// <summary>NEW read-only contract. This is not a KNpc instance or a full KNpcTemplate implementation.</summary>
public sealed class Recovered_NpcTemplateRow
{
    private readonly byte[] _name, _resource, _weapon, _defaultScript, _initScript;
    public int SourceRow { get; } // Original loader also stores the row, but its lookup key is the hash.
    public uint NameHash { get; }
    internal Recovered_NpcTemplateRow(int row, byte[] name, KTabFile table)
    {
        SourceRow = row; _name = name.ToArray(); NameHash = Recovered_NpcDefinitions.TemplateNameHash(name);
        _resource = Cell(table, row, 11); _weapon = Cell(table, row, 12);
        _defaultScript = Cell(table, row, 48); _initScript = Cell(table, row, 53);
    }
    private static byte[] Cell(KTabFile t, int r, int c) => t.Recovered_GetString(r, c, capacity: 8 * 1024 * 1024).Recovered_CopyBytes();
    public byte[] CopyName() => _name.ToArray();
    public byte[] CopyNpcResTypeCell() => _resource.ToArray();
    public byte[] CopyWeaponResourceCell() => _weapon.ToArray();
    public byte[] CopyColumn48ScriptCell() => _defaultScript.ToArray();
    public byte[] CopyInitScriptCell() => _initScript.ToArray();
}

public sealed class Recovered_NpcResourceRow
{
    private readonly byte[][] _cells;
    public int SourceRow { get; }
    internal Recovered_NpcResourceRow(int row, KTabFile table)
    {
        SourceRow = row;
        _cells = Enumerable.Range(1, 10).Select(c => table.Recovered_GetString(row, c, capacity: 8 * 1024 * 1024).Recovered_CopyBytes()).ToArray();
    }
    public byte[] CopyCell(int oneBasedColumn)
    {
        if (oneBasedColumn is < 1 or > 10) throw new ArgumentOutOfRangeException(nameof(oneBasedColumn));
        return _cells[oneBasedColumn - 1].ToArray();
    }
}

public sealed class Recovered_ReplacedNpcNames
{
    private readonly byte[] _display, _template;
    public int? ReplacementSourceRow { get; }
    internal Recovered_ReplacedNpcNames(byte[] display, byte[] template, int? row)
    { _display = display.ToArray(); _template = template.ToArray(); ReplacementSourceRow = row; }
    public byte[] CopyDisplayName() => _display.ToArray();
    public byte[] CopyTemplateName() => _template.ToArray();
}

/// <summary>Original paired-name replacement at 0x4cde90 / 0x4ce256, safe byte-only subset.</summary>
public sealed class Recovered_NpcNameReplacement
{
    private readonly List<(byte[] Display, byte[] Template, byte[] NewDisplay, byte[] NewTemplate, int Row)> _rows = new();
    public int PairCount => _rows.Count;
    public Recovered_NpcNameReplacement(byte[] oldPlainBytes, byte[] newPlainBytes, Recovered_TableInputForm form)
    {
        var oldTable = new KTabFile(oldPlainBytes, form); var newTable = new KTabFile(newPlainBytes, form);
        int last = Math.Min(oldTable.Recovered_RowCount, newTable.Recovered_RowCount);
        if (last > 3001) throw new ArgumentException("NEW maximum 3000 replacement pairs; original post-write limit is not emulated.");
        for (int row = 2; row <= last; row++)
        {
            byte[] Cell(KTabFile t, int c) => t.Recovered_GetString(row, c, capacity: 32).Recovered_CopyBytes();
            _rows.Add((Cell(oldTable, 1), Cell(oldTable, 2), Cell(newTable, 1), Cell(newTable, 2), row));
        }
    }
    public Recovered_ReplacedNpcNames Resolve(ReadOnlySpan<byte> display, ReadOnlySpan<byte> template)
    {
        Recovered_NpcDefinitions.ValidateName(display, 31); Recovered_NpcDefinitions.ValidateName(template, 31);
        uint dh = Recovered_NpcDefinitions.HashBytes(display, true), th = Recovered_NpcDefinitions.HashBytes(template, true);
        foreach (var row in _rows)
        {
            // The original stored hash is f5676f; query uses f5680b, then two exact strcmp calls.
            if (Recovered_NpcDefinitions.HashBytes(row.Display, false) == dh &&
                Recovered_NpcDefinitions.HashBytes(row.Template, false) == th &&
                display.SequenceEqual(row.Display) && template.SequenceEqual(row.Template))
                return new(row.NewDisplay, row.NewTemplate, row.Row);
        }
        return new(display.ToArray(), template.ToArray(), null);
    }
}

public sealed class Recovered_NpcDefinitions
{
    private readonly Dictionary<uint, ReadOnlyCollection<Recovered_NpcTemplateRow>> _byHash;
    private readonly KTabFile _resources;
    public ReadOnlyCollection<Recovered_NpcTemplateRow> Templates { get; }
    public int SkippedEmptyRows { get; }
    public int SkippedOverlongRows { get; }
    public int AmbiguousHashCount => _byHash.Values.Count(v => v.Count > 1);
    public Recovered_NpcDefinitions(byte[] npcPlainBytes, byte[] resourcePlainBytes, Recovered_TableInputForm form)
    {
        var table = new KTabFile(npcPlainBytes, form); _resources = new KTabFile(resourcePlainBytes, form);
        if (table.Recovered_RowCount > 100_000 || _resources.Recovered_RowCount > 100_000)
            throw new ArgumentException("NEW row limit exceeded.");
        var rows = new List<Recovered_NpcTemplateRow>(); int empty = 0, overlong = 0;
        for (int r = 2; r <= table.Recovered_RowCount; r++)
        {
            byte[] name = table.Recovered_GetString(r, 1, capacity: 128).Recovered_CopyBytes();
            if (name.Length == 0) { empty++; continue; }
            if (name.Length > 63) { overlong++; continue; } // 0x5f7040..0x5f7082
            rows.Add(new(r, name, table));
        }
        Templates = rows.AsReadOnly(); SkippedEmptyRows = empty; SkippedOverlongRows = overlong;
        _byHash = rows.GroupBy(r => r.NameHash).ToDictionary(g => g.Key, g => g.ToList().AsReadOnly());
    }
    /// <summary>Expose all candidates rather than guessing the original duplicate/hash-collision winner.</summary>
    public IReadOnlyList<Recovered_NpcTemplateRow> FindTemplateCandidates(ReadOnlySpan<byte> originalNameBytes)
    {
        ValidateName(originalNameBytes, 63);
        return _byHash.TryGetValue(TemplateNameHash(originalNameBytes), out var value) ? value : Array.Empty<Recovered_NpcTemplateRow>();
    }
    /// <summary>Data-reference equality join only; no proof this dedicated server loads client model files.</summary>
    public Recovered_NpcResourceRow? FindResourceReference(ReadOnlySpan<byte> originalResourceKey)
    {
        ValidateName(originalResourceKey, 127);
        if (originalResourceKey.IsEmpty) return null;
        int row = _resources.Recovered_FindRow(originalResourceKey);
        return row < 2 ? null : new(row, _resources);
    }
    /// <summary>0x4b306a with mode 0: ASCII lowercase, signed high bytes, NO slash normalization. Empty returns 0.</summary>
    public static uint TemplateNameHash(ReadOnlySpan<byte> originalNameBytes)
    {
        ValidateName(originalNameBytes, 63);
        return originalNameBytes.IsEmpty ? 0 : HashBytes(originalNameBytes, false);
    }
    internal static void ValidateName(ReadOnlySpan<byte> bytes, int maximum)
    {
        if (bytes.Length > maximum || bytes.IndexOf((byte)0) >= 0)
            throw new ArgumentException("Raw name exceeds supported capacity or contains embedded NUL.");
    }
    internal static uint HashBytes(ReadOnlySpan<byte> bytes, bool slash)
    {
        uint h = 0;
        unchecked
        {
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i]; if (b is >= 65 and <= 90) b += 32; else if (slash && b == 47) b = 92;
                h += (uint)((i + 1) * (sbyte)b);
                if (h >= 0x8000000b) h -= 0x8000000b;
                h = 0u - 17u * h;
            }
        }
        return h ^ 0x12345678;
    }
}
