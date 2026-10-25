using System.Globalization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Independent original-source seal. Neither runtime cost variants nor the
// separately reviewed Type1 execution companion path select this legacy row.
internal static class ConfiguredDaxumiL1Parameters
{
    private static readonly Lazy<(DaxumiSourceRow Row,SourceDaxumiL1Parameters Parameters)> Value=new(()=>
    {
        var snapshot=SourceDaxumiL1Snapshot.LoadEmbedded();var identity=snapshot.Identity;
        var source=SourceSkillConfiguration.Current.Require(identity.SkillId);
        if(source.SourceLine!=identity.SourceLine||source.RawRowSha256!=identity.RowSha256||
            source.LevelScript!=identity.LevelScript||source.MaxLevel!=identity.MaxLevel)
            throw new InvalidDataException("daxumi_l1_master_identity");
        var table=CompileTable(SourceSkillConfiguration.Current.Columns,source.Cells);var value=snapshot.Parameters;
        return (new(41,1,table.BurstRaw,table.UseRange,value.Damage.X,value.Amplifier.Z,value.Damage.Value,value.Amplifier.Value),value);
    });
    // Same original-sealed, master-validated snapshot that owns the legacy row.
    // No caller/saved row or mutable runtime cost profile can replace these vectors.
    internal static SourceDaxumiL1Parameters Parameters=>Value.Value.Parameters;
    internal static DaxumiSourceRow Create(int source,int level)
    {
        if(source!=41||level!=1)throw new NotSupportedException("configured_daxumi_l1_domain");
        return Value.Value.Row;
    }
    // Two explicit nonblank cells only; no general default or unit rule.
    internal static (int BurstRaw,int UseRange) CompileTable(IReadOnlyList<string> columns,IReadOnlyList<string> cells)
    {
        ArgumentNullException.ThrowIfNull(columns);ArgumentNullException.ThrowIfNull(cells);
        if(columns.Count!=61||cells.Count!=61||columns[41]!="BurstTime"||columns[39]!="UseRange")
            throw new InvalidDataException("daxumi_table_columns");
        int Read(int index)
        {
            string text=cells[index];
            if(!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int value)||
                value.ToString(CultureInfo.InvariantCulture)!=text)throw new InvalidDataException("daxumi_table_canonical_int32");
            return value;
        }
        int burst=Read(41),range=Read(39);
        if(range<1)throw new InvalidDataException("daxumi_table_range");
        return (burst,range);
    }
}
