namespace Recovered.GS.Configuration;

/// <summary>
/// Original class identity: vtable 0x1c269a0. NEW safe read-only plaintext view.
/// The conditional original Load pre-transformation is NOT implemented.
/// Callers must supply established plaintext bytes; transformed/unknown-format input needs a separate verified loader.
/// </summary>
public sealed class KTabFile
{
    private readonly List<byte[][]> _rows = new();
    public int Recovered_RowCount => _rows.Count;
    public int Recovered_ColumnCount { get; }

    public KTabFile(byte[] rawPlainBytes, Recovered_TableInputForm inputForm)
    {
        if (inputForm != Recovered_TableInputForm.ConfirmedPlainBytes)
            throw new NotSupportedException("Original table pre-transformation/unknown input is unsupported; confirmed plaintext required.");
        var data = Recovered_ByteContract.CopyInput(rawPlainBytes);
        int offset = 0, widest = 0;
        while (offset < data.Length)
        {
            var row = new List<byte[]>();
            while (offset < data.Length)
            {
                int begin = offset;
                while (offset < data.Length && data[offset] is not (9 or 10 or 13)) offset++;
                row.Add(data.AsSpan(begin, offset - begin).ToArray());
                if (row.Count > Recovered_ByteContract.MaxCells) throw new ArgumentException("NEW column limit exceeded.");
                if (offset == data.Length) break;
                byte delimiter = data[offset++];
                if (offset == data.Length) break; // Original EOF-TAB does not add a new cell.
                if (delimiter is 10 or 13)
                {
                    if (delimiter == 13 && data[offset] == 10) offset++;
                    break;
                }
            }
            widest = Math.Max(widest, row.Count);
            if (((long)_rows.Count + 1) * widest > Recovered_ByteContract.MaxCells)
                throw new ArgumentException("NEW dense cell-count limit exceeded.");
            _rows.Add(row.ToArray());
        }
        Recovered_ColumnCount = widest;
    }

    /// <summary>Vtable +0x38, 0xf5add4. One-based indices; nonempty=1, empty=-1, out-of-range=0.</summary>
    public Recovered_ByteResult Recovered_GetString(int row, int column, byte[]? defaultValue = null, int capacity = 4096)
    {
        defaultValue ??= [];
        Recovered_ByteContract.ValidateRaw(defaultValue);
        Recovered_ByteContract.ValidateCapacity(capacity);
        if (row < 1 || row > Recovered_RowCount || column < 1 || column > Recovered_ColumnCount)
            return new(0, Recovered_ByteContract.StringBytes(defaultValue, capacity));
        var cells = _rows[row - 1];
        var value = column <= cells.Length ? cells[column - 1] : [];
        if (value.Length == 0) return new(-1, Recovered_ByteContract.StringBytes(defaultValue, capacity));
        return new(1, Recovered_ByteContract.StringBytes(value, capacity));
    }

    /// <summary>Vtable +0x50, f5afd8: one-based indices, raw cell status
    /// 1/-1/0, fixed 32-byte native buffer (31 logical data bytes). Only status 1
    /// invokes the defined ASCII signed-decimal conversion. Empty/missing use
    /// the explicit caller default. NEW non-ASCII/overflow refusal preserves
    /// SourceCellStatus=1 in its exception; it is not a source cell-read failure.</summary>
    public Recovered_IntegerResult Recovered_GetInteger(int row, int column, int defaultValue)
    {
        var observation = Recovered_GetString(row, column, capacity: 32);
        if (observation.Status != 1) return new(observation.Status, defaultValue);
        byte[] bytes = observation.Recovered_CopyBytes();
        foreach (byte value in bytes)
            if (value >= 128) throw new Recovered_TabIntegerDomainException("NonAsciiBuffer");
        try { return new(1, Recovered_ByteContract.AtoiDefined(bytes)); }
        catch (ArgumentException error)
        { throw new Recovered_TabIntegerDomainException("SignedDecimalOverflow", error); }
    }

    /// <summary>Vtable +0x10, 0xf5b876. First matching first-column value, 127-byte candidate limit.</summary>
    public int Recovered_FindRow(ReadOnlySpan<byte> name)
    {
        Recovered_ByteContract.ValidateRaw(name);
        for (int row = 1; row <= Recovered_RowCount; row++)
        {
            var result = Recovered_GetString(row, 1, capacity: 128);
            if (result.Status == 1 && result.Recovered_CopyBytes().AsSpan().SequenceEqual(name)) return row;
        }
        return -1;
    }

    /// <summary>Vtable +0x18, 0xf5b918. First matching first-row value, 127-byte candidate limit.</summary>
    public int Recovered_FindColumn(ReadOnlySpan<byte> name)
    {
        Recovered_ByteContract.ValidateRaw(name);
        for (int column = 1; column <= Recovered_ColumnCount; column++)
        {
            var result = Recovered_GetString(1, column, capacity: 128);
            if (result.Status == 1 && result.Recovered_CopyBytes().AsSpan().SequenceEqual(name)) return column;
        }
        return -1;
    }
}

/// <summary>NEW managed supported-domain refusal after a successful original
/// cell observation. This is not a native return code, errno or output value.</summary>
public sealed class Recovered_TabIntegerDomainException : ArgumentException
{
    public int SourceCellStatus => 1;
    public string NewReason { get; }
    internal Recovered_TabIntegerDomainException(string reason, Exception? inner = null)
        : base("NEW Tab integer domain refusal: " + reason, inner) { NewReason = reason; }
}
