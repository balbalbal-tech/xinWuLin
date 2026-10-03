using Recovered.GS.Configuration;
using Recovered.GS.ConfigurationSelector;

namespace Recovered.GS.ScriptStartup;

/// <summary>
/// NEW byte-only catalogue, not an original class name, registry, Lua host, directory walker or startup executor.
/// Original table consumer addresses: script_init 0xd78bd6, optional manifest 0x6f5de2.
/// Calls sharing a selector must be sequenced by the caller; this layer neither resets it nor reloads configuration.
/// </summary>
public static class Recovered_ScriptStartupCatalog
{
    public const int MaxDataRows = 10000; // NEW safety bound; two original header rows are excluded.
    public static byte[] Recovered_CopyScriptInitPath() => "\\settings\\script_init.txt"u8.ToArray();
    public static byte[] Recovered_CopyManifestPath() => "\\data\\settings_s.pak.txt"u8.ToArray();

    private static (Recovered_CatalogStatus Status, KTabFile? Table, Recovered_LoadDecision? Decision)
        Prepare(Recovered_TableObservation source, Recovered_TableSelector selector,
            Recovered_SelectorObservation[] observations, byte[] path)
    {
        ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(selector);
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Length > 2 || observations.Any(o => o is null))
            throw new ArgumentException("Supply at most two explicit non-null selector observations.");
        if (source.Kind == Recovered_TableObservationKind.NotSupplied) return (Recovered_CatalogStatus.NotSupplied, null, null);
        if (source.Kind == Recovered_TableObservationKind.Unknown) return (Recovered_CatalogStatus.UnsupportedUnknownInput, null, null);
        var decision = selector.Recovered_EvaluateLoad(path, observations,
            tableOpened: source.Kind == Recovered_TableObservationKind.OpenedVerifiedBytes, byteCount: source.ByteCount);
        if (decision.Route == Recovered_LoadRoute.TableOpenFailed) return (Recovered_CatalogStatus.KnownOpenFailure, null, decision);
        if (decision.Route == Recovered_LoadRoute.EmptyTableSuccess) return (Recovered_CatalogStatus.EmptyTable, null, decision);
        if (decision.Route != Recovered_LoadRoute.PlainParserSelected) return (Recovered_CatalogStatus.UnsupportedSelector, null, decision);
        // The factory/stream selector path is evaluated against this exact fixed path and byte count, not a caller-made bool.
        var raw = source.CopyBytes();
        ValidateRowBudget(raw); // NEW preflight before allocating the existing dense table view.
        var table = new KTabFile(raw, Recovered_TableInputForm.ConfirmedPlainBytes);
        if (table.Recovered_RowCount > MaxDataRows + 2) throw new ArgumentException("NEW catalogue row budget exceeded.");
        return (Recovered_CatalogStatus.ParsedPlain, table, decision);
    }

    private static void ValidateRowBudget(ReadOnlySpan<byte> raw)
    {
        int offset = 0, rows = 0;
        while (offset < raw.Length)
        {
            if (++rows > MaxDataRows + 2) throw new ArgumentException("NEW catalogue row budget exceeded.");
            int newline = raw[offset..].IndexOfAny((byte)10, (byte)13);
            if (newline < 0) break;
            offset += newline;
            byte delimiter = raw[offset++];
            if (delimiter == 13 && offset < raw.Length && raw[offset] == 10) offset++;
        }
    }

    /// <summary>0xf5ae5c: named integer getter uses capacity 32, status==1 -> atoi, otherwise default 0.</summary>
    private static int AtoiDefined(ReadOnlySpan<byte> bytes)
    {
        int i = 0;
        while (i < bytes.Length && (bytes[i] == 32 || bytes[i] is >= 9 and <= 13)) i++;
        bool negative = false;
        if (i < bytes.Length && bytes[i] is 43 or 45) negative = bytes[i++] == 45;
        ulong n = 0, limit = negative ? 2147483648UL : 2147483647UL;
        while (i < bytes.Length && bytes[i] is >= 48 and <= 57)
        {
            uint digit = (uint)(bytes[i++] - 48);
            if (n > (limit - digit) / 10) throw new ArgumentException("atoi overflow is outside the supported safe subset.");
            n = n * 10 + digit;
        }
        return negative ? checked((int)-(long)n) : checked((int)n);
    }

    public static Recovered_CatalogResult<Recovered_ScriptInitRow> Recovered_ReadScriptInit(
        Recovered_TableObservation source, Recovered_TableSelector selector, Recovered_SelectorObservation[] observations)
    {
        var prepared = Prepare(source, selector, observations, Recovered_CopyScriptInitPath());
        var rows = new List<Recovered_ScriptInitRow>(); var table = prepared.Table;
        if (table is not null)
        {
            int enabled = table.Recovered_FindColumn("Enable"u8), script = table.Recovered_FindColumn("Script"u8),
                function = table.Recovered_FindColumn("FuncName"u8);
            for (int row = 3; row <= table.Recovered_RowCount; row++)
            {
                var number = table.Recovered_GetString(row, enabled, capacity: 32);
                int value = number.Status == 1 ? AtoiDefined(number.Recovered_CopyBytes()) : 0;
                // Inspection preview for disabled rows; original consumer only reads these fields on a nonzero Enable.
                rows.Add(new(row, number.Status, value,
                    table.Recovered_GetString(row, script, capacity: 128), table.Recovered_GetString(row, function, capacity: 64)));
            }
        }
        return new(prepared.Status, source, prepared.Decision, selector.Recovered_GetState(), selector.Recovered_CopySourceHashes(),
            rows.ToArray(), table?.Recovered_RowCount ?? 0, table?.Recovered_ColumnCount ?? 0, rows.Count(r => r.IsCallCandidate));
    }

    public static Recovered_CatalogResult<Recovered_ManifestRow> Recovered_ReadManifest(
        Recovered_TableObservation source, Recovered_TableSelector selector, Recovered_SelectorObservation[] observations)
    {
        var prepared = Prepare(source, selector, observations, Recovered_CopyManifestPath());
        var rows = new List<Recovered_ManifestRow>(); var table = prepared.Table;
        if (table is not null)
            for (int row = 3; row <= table.Recovered_RowCount; row++)
            {
                var value = table.Recovered_GetString(row, 4, capacity: 256);
                bool match = value.Recovered_CopyBytes().AsSpan().StartsWith("\\settings\\static_script"u8);
                rows.Add(new(row, value, match));
            }
        return new(prepared.Status, source, prepared.Decision, selector.Recovered_GetState(), selector.Recovered_CopySourceHashes(),
            rows.ToArray(), table?.Recovered_RowCount ?? 0, table?.Recovered_ColumnCount ?? 0, rows.Count(r => r.IsRegistrationCandidate));
    }
}
