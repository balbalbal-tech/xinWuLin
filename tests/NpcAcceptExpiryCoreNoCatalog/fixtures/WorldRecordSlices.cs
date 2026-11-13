using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Exact source-bound record declarations only; not the whole WorldContract implementation.
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
public sealed record NewConfiguredWorldRejected(string Code,long MapEpoch,long Revision,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] long? NpcRequestId=null);
