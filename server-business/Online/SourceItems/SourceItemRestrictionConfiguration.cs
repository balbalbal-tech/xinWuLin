namespace Jianxia2.BusinessHost.SourceItems;

internal enum SourceItemRestrictionCompleteness
{
    // None of these values means equipment admission or full native CanEquip.
    RecoveredOrdinaryWeaponSubset,
    UnsupportedTableFamily,
    UnsupportedSourceIdentity,
    UnsupportedRowLayout,
    UnsupportedNumericDomain
}

// The descriptor retains all raw cells, including blank versus numeric zero.
internal sealed record SourceItemRestrictionView(
    ConfiguredSourceItemDescriptor Source,
    SourceItemRestrictionCompleteness Completeness,
    OrdinaryWeaponRestrictionEvidence? OrdinaryWeapon);

// Evidence query, deliberately separate from the grant/equipment policy catalog.
internal sealed class SourceItemRestrictionConfiguration
{
    private const string WeaponPath="settings/item/weapon.txt";
    private const string WeaponBlob="3b72aac497c8687abc3d743d7547ceb8c5904b3e";
    private readonly SourceItemConfiguration configuration;
    private readonly Lazy<GsWeaponSourceCatalog> weapons;

    internal SourceItemRestrictionConfiguration(SourceItemConfiguration configuration)
    {
        this.configuration=configuration;
        weapons=new(()=>GsWeaponSourceCatalog.Parse(CanonicalItemSourceBytes.ReadTable(
            configuration,WeaponPath,MobileWeaponSourceTemplates.SourceSha256,1_000_000)));
    }

    // Preserve duplicates: a source tuple alone is not a unique physical row.
    internal IReadOnlyList<SourceItemRestrictionView> FindAll(SourceItemKey key)=>
        Array.AsReadOnly(configuration.FindAll(key).Select(Read).ToArray());

    private SourceItemRestrictionView Read(ConfiguredSourceItemDescriptor source)
    {
        SourceItemRestrictionView Unsupported(SourceItemRestrictionCompleteness status)=>new(source,status,null);
        if(source.SourcePath!=WeaponPath)
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedTableFamily);
        if(source.SourceSha256!=MobileWeaponSourceTemplates.SourceSha256||source.GitBlob!=WeaponBlob)
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedSourceIdentity);
        var cells=source.RawConfiguration.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
        // Only the traced ordinary genre/detail constructor branch is supported.
        if(source.Key.Genre!=0||source.Key.Detail is <0 or >14||cells.Length!=30)
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedRowLayout);
        var rows=weapons.Value.Rows;
        int index=source.PhysicalLine-2;
        if(index<0||index>=rows.Count)throw new InvalidDataException("item_restriction_row_identity");
        var row=rows[index];
        if(row.PhysicalLine!=source.PhysicalLine||row.RawRowSha256!=source.RawRowSha256||
            !row.Cells.SequenceEqual(cells)||row.Number(1)!=source.Key.Genre||
            row.Number(2)!=source.Key.Detail||row.Number(3)!=source.Key.Particular)
            throw new InvalidDataException("item_restriction_row_identity");
        try{return new(source,SourceItemRestrictionCompleteness.RecoveredOrdinaryWeaponSubset,row.Restrictions());}
        catch(InvalidDataException e) when(e.Message=="weapon_restriction_numeric_evidence_domain")
        {return Unsupported(SourceItemRestrictionCompleteness.UnsupportedNumericDomain);}
    }
}
