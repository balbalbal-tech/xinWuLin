namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Source identities and NEW placement authority stay distinct from the rendered mesh.</summary>
public sealed record NewConfiguredEntity(uint EntityId,uint SourceId,uint ClientMapId,uint PrototypeId,uint ModelId,
    string Name,string Role,double X,double Y,double Z,double Heading,string Provenance,bool Respawn,
    uint? DestinationMapId,uint? ArrivalPointId,double? ArrivalX,double? ArrivalZ,
    string SourceTable="",string SourceRecordSha256="",uint SourceElite=0,uint SourceRace=0,
    string ModelSfx="",string PlacementPolicy="NEW-retained-client-row-placement-v1",uint SourceMapType=1,uint? DestinationMapType=null)
{
    public bool IsMonster=>Role=="Monster";
    public bool IsNpc=>Role=="Npc";
    public bool IsPortal=>Role=="Portal";
}

public sealed record NewConfiguredEntityState(NewConfiguredEntity Entity,long Generation,bool Alive);
public sealed record NewConfiguredPopulationSnapshot(uint ClientMapId,long MapEpoch,long Revision,NewConfiguredEntityState[] Entities);
public sealed record NewConfiguredPopulationCoverage(uint ClientMapId,int ConfiguredNpcCount,int ConfiguredMonsterCount,
    int ConfiguredPortalCount,string EvidenceStatus,int? OriginalNpcCount,int? OriginalMonsterCount,string[] Limitations);
public sealed record NewConfiguredPopulationConfiguration(int Version,string Profile,string DataAuthority,
    string InputSha256,string SourceSchemaRevision,NewConfiguredPopulationCoverage[] Coverage,NewConfiguredEntity[] Entities);

public static class NewConfiguredPopulationContract
{
    public const string Profile="NEW-configured-per-map-population-v1";
    public const string RetainedInputSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    public const string SourceSchemaRevision="28a9d045635b830e32b03ef55364de13c1c4f6d8";
    public const int MaximumEntitiesPerMap=32768,MaximumEntities=500000,MaximumFileBytes=128*1024*1024;
    public const int RespawnSeconds=30;
    public const string RespawnPolicy="NEW-source-respawn-flag-fixed-30-seconds-v1";
}
