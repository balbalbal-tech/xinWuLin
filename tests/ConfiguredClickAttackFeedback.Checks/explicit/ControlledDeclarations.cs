// Exact declaration slices in a controlled assembly, not the production Shared/UI assemblies.
namespace Jianxia2.Shared.ConfiguredWorld
{
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
public sealed record NewConfiguredPortal(string Key,uint SourceClientMapId,uint SpawnId,uint PrototypeId,string Name,
    double X,double Z,uint TargetClientMapId,uint TeleportPointId,double TargetX,double TargetZ,string Rule,
    uint SourceMapType=1,uint TargetMapType=1);
public sealed record NewConfiguredPortalStatus(NewConfiguredPortal Portal,bool Available,string Code);
public sealed record NewConfiguredWorldMoveRequest(long MapEpoch,long Revision,double TargetX,double TargetZ);
public sealed record NewConfiguredWorldTravelRequest(long MapEpoch,long Revision,string PortalKey);
public static class NewConfiguredWorldContract
{
    public const ushort JoinRequest=63000,JoinResult=63001,MoveRequest=63002,State=63003,TravelRequest=63004,Rejected=63005,Roster=63006;
}
}
namespace Jianxia2.Client.UI
{
public sealed record WorldMapPortalSelection(string Key, uint SourceMapId, uint SpawnId, long OwnerEpoch);
}
