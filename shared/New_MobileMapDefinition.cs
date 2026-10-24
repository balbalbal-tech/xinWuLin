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
    public bool AllowsPortalTravel { get; private init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsSingleMapDomain { get; private init; }
    public double SpawnX { get; }
    public double SpawnZ { get; }
    public double BusinessAnchorX { get; }
    public double BusinessAnchorZ { get; }
    public int BusinessAnchorGsX { get; }
    public int BusinessAnchorGsY { get; }
    private MobileMapDefinition(uint id, int gs, uint resource, string name,
        string worldPolicy, bool ordinary, double x, double z, int gsX, int gsY, bool existingSpawnOffsets=true)
    {
        MobileMapId=id; SourceGsMapId=gs; ResourceMapId=resource;
        SceneIdentity=$"Assets/AssetUse/Scene/{resource}_{name}.unity";
        ResourceDirectory=$"res://assets/maps/{resource}_{name}";
        NavigationRelativePath=$"client/assets/maps/{resource}_{name}/navigation.json.gz";
        WorldPolicy=worldPolicy; AllowsOrdinaryCreature=ordinary;
        BusinessAnchorX=x; BusinessAnchorZ=z;
        SpawnX=existingSpawnOffsets&&id==25 ? (float)(x+.32*(1450-1607)) : x;
        SpawnZ=existingSpawnOffsets&&id==25 ? (float)(z-.16*(2805-2970)) : z;
        BusinessAnchorGsX=gsX; BusinessAnchorGsY=gsY;
    }
    // Only the shared strict domain compiler calls this; no global map registry/default admission changes.
    internal static MobileMapDefinition CreateSingleMapDomain(uint id,int gs,uint resource,string resourceName,
        string worldPolicy,double entryX,double entryZ,int gsX,int gsY)
        => new(id,gs,resource,resourceName,worldPolicy,false,entryX,entryZ,gsX,gsY,existingSpawnOffsets:false){IsSingleMapDomain=true};
    public static MobileMapDefinition Default { get; } = new(25,100,10025,"quanzhou",
        "new-mobile-owned-navmesh10025-no-gameplay-triggers-v1",true,
        125.55599975585938,52.40060043334961,1607,2970);
    private static MobileMapDefinition West { get; } = new(8,105,10008,"quanzhoufuxi",
        "new-mobile-owned-navmesh10008-no-gameplay-triggers-v1",false,
        43.047934,50.666993,1000,1000);
    // Diagnostic-only manual cross-version pairing, not a historical foreign key.
    // Resolve remains unchanged: neither default startup nor portal travel accepts map9.
    private static MobileMapDefinition NorthCandidate { get; } = new(9,108,10009,"quanzhoufubei",
        "NEW-gs108-map9-portal119-offline-candidate-v1",false,
        16.059999465942383,10.289999961853027,1396,3202);
    public static MobileMapDefinition ResolveOfflineCandidate(uint mobileMapId) => mobileMapId==9
        ? NorthCandidate : throw new System.ArgumentOutOfRangeException(nameof(mobileMapId),"Unsupported offline candidate.");
    private static MobileMapDefinition Portal(MobileMapDefinition map) => new(map.MobileMapId,map.SourceGsMapId,map.ResourceMapId,map.MobileMapId==25?"quanzhou":"quanzhoufuxi",map.WorldPolicy.Replace("no-gameplay-triggers","portal25-8-radius2",System.StringComparison.Ordinal),true,map.BusinessAnchorX,map.BusinessAnchorZ,map.BusinessAnchorGsX,map.BusinessAnchorGsY){AllowsPortalTravel=true};
    private static MobileMapDefinition PortalEast { get; }=Portal(Default);
    private static MobileMapDefinition PortalWest { get; }=Portal(West);
    public static MobileMapDefinition Resolve(uint mobileMapId,bool portalTravel=false) => portalTravel ? mobileMapId switch {25=>PortalEast,8=>PortalWest,_=>throw new System.ArgumentOutOfRangeException(nameof(mobileMapId))} : mobileMapId switch
    {
        25 => Default,
        8 => West,
        _ => throw new System.ArgumentOutOfRangeException(nameof(mobileMapId),"Unsupported mobile map bundle.")
    };
}

// Original worlddb identities and coordinates. Automatic arrival activation at
// radius 2 is an explicitly NEW opt-in gameplay rule, not recovered Script16.
public sealed record MobileWalkPortal(uint SourceMapId,uint SpawnId,uint PrototypeId,string Name,double X,double Z,uint TargetMapId,uint TeleportPointId,double TargetX,double TargetZ)
{
    public const double ActivationRadius=2;
    public static MobileWalkPortal ForMap(uint mapId)=>mapId switch
    {
        25=>East,
        8=>West,
        _=>throw new System.ArgumentOutOfRangeException(nameof(mapId))
    };
    private static readonly MobileWalkPortal East=new(25,283,1165,"泉州-泉州府西",30.767099380493164,79.61900329589844,8,115,67.41000366210938,7.599999904632568);
    private static readonly MobileWalkPortal West=new(8,234,1117,"泉州府西-泉州",71.30400085449219,4.706500053405762,25,163,32.959999084472656,75.0199966430664);
}
