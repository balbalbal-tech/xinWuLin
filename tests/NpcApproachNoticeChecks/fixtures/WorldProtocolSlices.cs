// Exact complete WorldContract static class plus Position/Move/Rejected records. Other WorldContract DTOs are excluded.
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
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

public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);

public sealed record NewConfiguredWorldMoveRequest(long MapEpoch,long Revision,double TargetX,double TargetZ);

public sealed record NewConfiguredWorldRejected(string Code,long MapEpoch,long Revision,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] long? NpcRequestId=null);
