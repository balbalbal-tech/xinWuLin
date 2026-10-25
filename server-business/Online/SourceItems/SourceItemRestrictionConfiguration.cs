namespace Jianxia2.BusinessHost.SourceItems;

internal enum SourceItemRestrictionCompleteness
{
    // None of these values means equipment admission or full native CanEquip.
    RecoveredOrdinaryWeaponSubset,
    RecoveredClothSubset,
    UnsupportedTableFamily,
    UnsupportedSourceIdentity,
    UnsupportedRowLayout,
    UnsupportedNumericDomain
}

// The descriptor retains all raw cells, including blank versus numeric zero.
internal sealed record SourceItemRestrictionView(
    ConfiguredSourceItemDescriptor Source,
    SourceItemRestrictionCompleteness Completeness,
    SourceEquipmentRestrictionEvidence? Equipment)
{
    internal OrdinaryWeaponRestrictionEvidence? OrdinaryWeapon => Equipment as OrdinaryWeaponRestrictionEvidence;
}

// Evidence query, deliberately separate from the grant/equipment policy catalog.
internal sealed class SourceItemRestrictionConfiguration
{
    private const string WeaponPath="settings/item/weapon.txt";
    private const string WeaponBlob="3b72aac497c8687abc3d743d7547ceb8c5904b3e";
    private const string ClothPath="settings/item/cloth.txt";
    private const string ClothSha="250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6";
    private const string ClothBlob="6ca6249ec88f42b7d788f3397bbf98d95263d31c";
    private readonly Lazy<byte[]> clothBytes;
    private readonly SourceItemConfiguration configuration;
    private readonly Lazy<GsWeaponSourceCatalog> weapons;

    internal SourceItemRestrictionConfiguration(SourceItemConfiguration configuration)
    {
        this.configuration=configuration;
        clothBytes=new(()=>CanonicalItemSourceBytes.ReadTable(configuration,ClothPath,ClothSha,2_000_000));
        weapons=new(()=>GsWeaponSourceCatalog.Parse(CanonicalItemSourceBytes.ReadTable(
            configuration,WeaponPath,MobileWeaponSourceTemplates.SourceSha256,1_000_000)));
    }

    // Preserve duplicates: a source tuple alone is not a unique physical row.
    internal IReadOnlyList<SourceItemRestrictionView> FindAll(SourceItemKey key)=>
        Array.AsReadOnly(configuration.FindAll(key).Select(Read).ToArray());

    private SourceItemRestrictionView Read(ConfiguredSourceItemDescriptor source)
    {
        SourceItemRestrictionView Unsupported(SourceItemRestrictionCompleteness status)=>new(source,status,null);
        bool cloth=source.SourcePath==ClothPath;
        if(source.SourcePath!=WeaponPath&&!cloth)
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedTableFamily);
        if(source.SourceSha256!=(cloth?ClothSha:MobileWeaponSourceTemplates.SourceSha256)||source.GitBlob!=(cloth?ClothBlob:WeaponBlob))
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedSourceIdentity);
        var cells=source.RawConfiguration.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
        // Only the traced ordinary genre/detail constructor branch is supported.
        if(source.Key.Genre!=0||cells.Length!=30||
            (cloth?source.Key.Detail is not (100 or 109):source.Key.Detail is <0 or >14))
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedRowLayout);
        if(cloth)
        {
            // Whole-table reconstruction checks every physical line/hash and the
            // pinned source bytes. Descriptor comes only from the owning reader.
            _=clothBytes.Value;
            var origin=configuration.RequireOrigin(source.SourcePath,source.PhysicalLine);
            if(origin.GetProperty("rawRowSha256").GetString()!=source.RawRowSha256||
                origin.GetRawText()!=source.RawConfiguration.GetRawText())
                throw new InvalidDataException("item_restriction_row_identity");
            try{return new(source,SourceItemRestrictionCompleteness.RecoveredClothSubset,
                OrdinaryWeaponRestrictionEvidenceView.ReadAuthenticated(source.PhysicalLine,source.RawRowSha256,
                    source.Key.Detail,cells.Select(c=>c!).ToArray()));}
            catch(InvalidDataException e) when(e.Message=="weapon_restriction_numeric_evidence_domain")
            {return Unsupported(SourceItemRestrictionCompleteness.UnsupportedNumericDomain);}
        }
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
