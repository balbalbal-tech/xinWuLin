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
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
