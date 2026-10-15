namespace Jianxia2.Shared;

// Explicit supported fresh-session bundles. Map/scene/resource identities come
// from the original mobile tables; business coordinate bridges are NEW policy.
public sealed class MobileMapDefinition
{
    public uint MobileMapId { get; }
    public byte InstanceType => 1;
    public int SourceGsMapId { get; }
    public uint ResourceMapId { get; }
    public string SceneIdentity { get; }
    public string ResourceDirectory { get; }
    public string NavigationRelativePath { get; }
    public string WorldPolicy { get; }
    public bool AllowsOrdinaryCreature { get; }
    public double SpawnX { get; }
    public double SpawnZ { get; }
    public double BusinessAnchorX { get; }
    public double BusinessAnchorZ { get; }
    public int BusinessAnchorGsX { get; }
    public int BusinessAnchorGsY { get; }
    private MobileMapDefinition(uint id, int gs, uint resource, string name,
        string worldPolicy, bool ordinary, double x, double z, int gsX, int gsY)
    {
        MobileMapId=id; SourceGsMapId=gs; ResourceMapId=resource;
        SceneIdentity=$"Assets/AssetUse/Scene/{resource}_{name}.unity";
        ResourceDirectory=$"res://assets/maps/{resource}_{name}";
        NavigationRelativePath=$"client/assets/maps/{resource}_{name}/navigation.json.gz";
        WorldPolicy=worldPolicy; AllowsOrdinaryCreature=ordinary;
        BusinessAnchorX=x; BusinessAnchorZ=z;
        SpawnX=id==25 ? (float)(x+.32*(1450-1607)) : x;
        SpawnZ=id==25 ? (float)(z-.16*(2805-2970)) : z;
        BusinessAnchorGsX=gsX; BusinessAnchorGsY=gsY;
    }
    public static MobileMapDefinition Default { get; } = new(25,100,10025,"quanzhou",
        "new-mobile-owned-navmesh10025-no-gameplay-triggers-v1",true,
        125.55599975585938,52.40060043334961,1607,2970);
    private static MobileMapDefinition West { get; } = new(8,105,10008,"quanzhoufuxi",
        "new-mobile-owned-navmesh10008-no-gameplay-triggers-v1",false,
        43.047934,50.666993,1000,1000);
    public static MobileMapDefinition Resolve(uint mobileMapId) => mobileMapId switch
    {
        25 => Default,
        8 => West,
        _ => throw new System.ArgumentOutOfRangeException(nameof(mobileMapId),"Unsupported mobile map bundle.")
    };
}
