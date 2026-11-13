using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Exact Position, Rejected and Travel records; not the complete WorldContract.
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
public sealed record NewConfiguredWorldRejected(string Code,long MapEpoch,long Revision,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] long? NpcRequestId=null);
public sealed record NewConfiguredWorldTravelRequest(long MapEpoch,long Revision,string PortalKey);
