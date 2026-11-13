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
    public const string Profile="new-configured-world-v1";
    public const int Version=1,RuntimeMapOffset=1_000_000,MaximumMaps=4096;
    public const ushort JoinRequest=63000,JoinResult=63001,MoveRequest=63002,State=63003,TravelRequest=63004,Rejected=63005,Roster=63006;
    public const double PortalContactRadius=2,MaximumPathLength=256,Speed=6;
    public const int MaximumPathPoints=256;
    public const string NavigationReady="NativeNavigationAvailable";
    public static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web)
    {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=16};
    public static int RuntimeMapId(uint clientMapId)=>clientMapId is >0 and <=65535?checked(RuntimeMapOffset+(int)clientMapId):throw new InvalidDataException("configured_world_client_map_id");
    public static bool Finite(double value)=>double.IsFinite(value)&&Math.Abs(value)<=100000;
    public static bool ResourceNameValid(string value)=>value is{Length:>0 and <=128}&&value.Trim()==value&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or ' ');
    public static void Validate(NewConfiguredWorldPosition value)
    {
        if(value.RuntimeMapId!=RuntimeMapId(value.ClientMapId)||value.MapEpoch<1||value.Revision<1||!Finite(value.X)||!Finite(value.Z))
            throw new InvalidDataException("configured_world_position");
    }
}
}
namespace Jianxia2.Client.UI
{
public sealed record WorldMapPortalSelection(string Key, uint SourceMapId, uint SpawnId, long OwnerEpoch);
}
