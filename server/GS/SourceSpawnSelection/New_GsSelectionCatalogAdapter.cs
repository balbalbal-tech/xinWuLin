using System.Text;
using Jianxia2.Server.GS.SourceSpawnCatalog;

namespace Jianxia2.Server.GS.SourceSpawnSelection;

/// <summary>Consumes the frozen read-only catalog without changing it. Raw names prevent lossy GBK
/// re-encoding from masquerading as original strcmp bytes. This is still not activation.</summary>
public static class New_GsSelectionCatalogAdapter
{
    public static New_GsSelectionData FromCatalogWithRawNames(New_GsSpawnCatalog catalog,
        IReadOnlyList<byte[]> rawIniNameValues, IReadOnlyList<byte[]> rawDatDisplayFields)
    {
        if (rawIniNameValues.Count != catalog.Sorts.Count || rawDatDisplayFields.Count != catalog.DynamicRecords.Count)
            throw new ArgumentException("raw_name_count_mismatch");
        if (catalog.DynamicRecords.Any(x => x.Template.Resolution == New_GsTemplateResolution.NameReplacementUnknown))
            throw new ArgumentException("native_name_replacement_unknown");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string Decode(byte[] raw)
        {
            int nul = Array.IndexOf(raw, (byte)0);
            return gbk.GetString(raw, 0, nul < 0 ? raw.Length : nul);
        }
        var ini = new List<New_GsSelectionIni>(); var dat = new List<New_GsSelectionDat>();
        for (int i = 0; i < catalog.Sorts.Count; i++)
        {
            var sort = catalog.Sorts[i];
            if (sort.IniIndex != i || Decode(rawIniNameValues[i]) != sort.Name)
                throw new ArgumentException("raw_ini_name_or_index_mismatch");
            ini.Add(new(rawIniNameValues[i], sort.InitialCreationAttempts));
        }
        for (int d = 0; d < catalog.DynamicRecords.Count; d++)
        {
            var record = catalog.DynamicRecords[d];
            if (record.Index != d || rawDatDisplayFields[d].Length != 32 ||
                Array.IndexOf(rawDatDisplayFields[d], (byte)0) < 0 || Decode(rawDatDisplayFields[d]) != record.DisplayName)
                throw new ArgumentException("raw_dat_name_or_index_mismatch");
            dat.Add(new(rawDatDisplayFields[d], checked((short)record.CandidateAnchors.Count),
                record.CandidateAnchors.Select(p => new New_GsSelectionPoint(p.X, p.Y))));
        }
        var data = new New_GsSelectionData(ini, dat);
        for (int i = 0; i < ini.Count; i++)
        {
            int d = data.FindLastDat(ini[i].NameBytes, false);
            if ((d < 0 ? (int?)null : d) != catalog.Sorts[i].NativeJoinedDatIndex)
                throw new ArgumentException("raw_byte_join_differs_from_catalog_join");
            int? operand = d < 0 || d >= ini.Count ? null : ini[d].Number;
            if (operand != catalog.Sorts[i].NativeAnchorNumberOperand)
                throw new ArgumentException("raw_dat_index_operand_differs_from_catalog");
        }
        return data;
    }
}
