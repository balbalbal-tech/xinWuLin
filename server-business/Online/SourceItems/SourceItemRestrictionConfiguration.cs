namespace Jianxia2.BusinessHost.SourceItems;

internal enum SourceItemRestrictionCompleteness
{
    // None of these values means equipment admission or full native CanEquip.
    RecoveredOrdinaryWeaponSubset,
    RecoveredClothSubset,
    UnsupportedTableFamily,
    UnsupportedSourceIdentity,
    UnsupportedRowLayout,
    UnsupportedNumericDomain,
    RecoveredCapSubset,
    RecoveredShoeSubset,
    RecoveredRingSubset,
    RecoveredHorseSubset,
    RecoveredOrnamentSubset,
    RecoveredArmorySubset,
    RecoveredBookSubset,
    RecoveredLeftPearlSubset,
    RecoveredGangTokenSubset
}

// The descriptor retains all raw cells, including blank versus numeric zero.
internal sealed record SourceItemRestrictionView(
    ConfiguredSourceItemDescriptor Source,
    SourceItemRestrictionCompleteness Completeness,
    SourceEquipmentRestrictionEvidence? Equipment)
{
    internal OrdinaryWeaponRestrictionEvidence? OrdinaryWeapon => Equipment as OrdinaryWeaponRestrictionEvidence;
    // Books have constructor constants, not three authored restriction cells.
    // Null suppression preserves the serialized shape of every pre-book view.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SourceBookRestrictionEvidence? Book { get; init; }
}

// Evidence query, deliberately separate from the grant/equipment policy catalog.
internal sealed class SourceItemRestrictionConfiguration
{
    private const string WeaponPath="settings/item/weapon.txt";
    private const string WeaponBlob="3b72aac497c8687abc3d743d7547ceb8c5904b3e";
    private sealed record Family(string Path,string Sha,string Blob,int[] Details,SourceItemRestrictionCompleteness Status,CanonicalItemSourceLineEnding LineEnding=CanonicalItemSourceLineEnding.CarriageReturnLineFeed);
    // Exact table identity AND traced native key branch, never header-label inference.
    private static readonly Family[] families=
    [
        new("settings/item/cloth.txt","250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6","6ca6249ec88f42b7d788f3397bbf98d95263d31c",[100,109],SourceItemRestrictionCompleteness.RecoveredClothSubset),
        new("settings/item/cap.txt","d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439","1921fb4c1e72ff2c5547baa30a69057840f4518c",[103,108],SourceItemRestrictionCompleteness.RecoveredCapSubset),
        new("settings/item/shoe.txt","f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea","f790c63c0e633b1afc78c950ede0f4cb9b03bea7",[101,110],SourceItemRestrictionCompleteness.RecoveredShoeSubset),
        new("settings/item/ring.txt","a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448","b6bd08d80bb7cc86d883544db5ef7707e36980d3",[102],SourceItemRestrictionCompleteness.RecoveredRingSubset),
        new("settings/item/horse.txt","df600ad11a587baf5ea010d653013bf8b4cae36ed4fb05e0c6cebe10ee72bcdb","d0d0cdb65d5c1e30dc2da3dec01c778e7b9b3c59",[105],SourceItemRestrictionCompleteness.RecoveredHorseSubset),
        new("settings/item/ornament.txt","7ec3832551d47282cc68db876f8622021fc48bce18435d109f621b819f5a0570","8dd3305bee736c4bb8caf464c366d5798e6d12e4",[119,120,121],SourceItemRestrictionCompleteness.RecoveredOrnamentSubset),
        new("settings/item/armory.txt","5244f6d4b99fb97a3b73d5bf7c2dd40e2e0c714f6ab964f314f1f1a578fe86cc","f141d65e3d94744287d87fa379bc9f34fffce81c",[113,114,115,116,117],SourceItemRestrictionCompleteness.RecoveredArmorySubset),
        new("settings/item/book.txt","f7208c755495b2018bebd0611b08ca8d26f7aa1adf070ea0bdeb6dc8865166bc","e91595b73ad6776a441ef4cc75519721f9fb21bb",[107,112],SourceItemRestrictionCompleteness.RecoveredBookSubset),
        new("settings/item/left_pearl.txt","d67cd2dbce78df56327c9c2e2d208af25fcc40e424bd82af08d7c92d96b04c05","0b581f96b93e27880a86e9ceed189597febceb51",[122],SourceItemRestrictionCompleteness.RecoveredLeftPearlSubset,CanonicalItemSourceLineEnding.LineFeed),
        new("settings/item/gang_tokens.txt","53ee7d03105c0c579b36b184a330569fa6f67d34889069a8e33d60fdca8d7470","5aab431902a5304bb117ad67ff5db0f3e7aa3db5",[155],SourceItemRestrictionCompleteness.RecoveredGangTokenSubset)
    ];
    private readonly IReadOnlyDictionary<string,Lazy<byte[]>> familyBytes;
    private readonly SourceItemConfiguration configuration;
    private readonly Lazy<GsWeaponSourceCatalog> weapons;

    internal SourceItemRestrictionConfiguration(SourceItemConfiguration configuration)
    {
        this.configuration=configuration;
        familyBytes=families.ToDictionary(f=>f.Path,
            f=>new Lazy<byte[]>(()=>CanonicalItemSourceBytes.ReadTable(configuration,f.Path,f.Sha,2_000_000,f.LineEnding)),StringComparer.Ordinal);
        weapons=new(()=>GsWeaponSourceCatalog.Parse(CanonicalItemSourceBytes.ReadTable(
            configuration,WeaponPath,MobileWeaponSourceTemplates.SourceSha256,1_000_000)));
    }

    // Preserve duplicates: a source tuple alone is not a unique physical row.
    internal IReadOnlyList<SourceItemRestrictionView> FindAll(SourceItemKey key)=>
        Array.AsReadOnly(configuration.FindAll(key).Select(Read).ToArray());

    private SourceItemRestrictionView Read(ConfiguredSourceItemDescriptor source)
    {
        SourceItemRestrictionView Unsupported(SourceItemRestrictionCompleteness status)=>new(source,status,null);
        var family=families.SingleOrDefault(f=>f.Path==source.SourcePath);
        if(source.SourcePath!=WeaponPath&&family is null)
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedTableFamily);
        if(source.SourceSha256!=(family?.Sha??MobileWeaponSourceTemplates.SourceSha256)||source.GitBlob!=(family?.Blob??WeaponBlob))
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedSourceIdentity);
        var cells=source.RawConfiguration.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
        // Only the traced ordinary genre/detail constructor branch is supported.
        if(source.Key.Genre!=0||cells.Length!=30||
            (family is not null?!family.Details.Contains(source.Key.Detail):source.Key.Detail is <0 or >14))
            return Unsupported(SourceItemRestrictionCompleteness.UnsupportedRowLayout);
        if(family is not null)
        {
            // Whole-table reconstruction checks every physical line/hash and the
            // pinned source bytes. Descriptor comes only from the owning reader.
            _=familyBytes[family.Path].Value;
            var origin=configuration.RequireOrigin(source.SourcePath,source.PhysicalLine);
            if(origin.GetProperty("rawRowSha256").GetString()!=source.RawRowSha256||
                origin.GetRawText()!=source.RawConfiguration.GetRawText())
                throw new InvalidDataException("item_restriction_row_identity");
            try
            {
                if(family.Status==SourceItemRestrictionCompleteness.RecoveredBookSubset)
                    return new(source,family.Status,null) { Book=SourceBookRestrictionEvidenceView.ReadAuthenticated(
                        source.PhysicalLine,source.RawRowSha256,source.Key.Detail,cells.Select(c=>c!).ToArray()) };
                return new(source,family.Status,
                    OrdinaryWeaponRestrictionEvidenceView.ReadAuthenticated(source.PhysicalLine,source.RawRowSha256,
                        source.Key.Detail,cells.Select(c=>c!).ToArray()));
            }
            catch(InvalidDataException e) when(e.Message is "weapon_restriction_numeric_evidence_domain" or "book_restriction_numeric_evidence_domain")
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
