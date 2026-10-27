namespace Jianxia2.Shared.ConfiguredWorld;
// Explicitly negotiated schema5 NEW sidecar. These are not recovered GS opcodes.
public static class NewNpcQuestStatusProtocol
{
 public const ushort Request=63037,Reply=63038;
 public const string Profile="NEW-source-npc-status-schema5-v1",Option="--configured-world-npc-status";
 public const int MaximumRows=128;
 public static bool Shape(NewNpcQuestStatusRequest? r)=>r is not null&&r.Version==1&&r.Profile==Profile&&r.RequestId>0&&r.ViewGeneration>0&&r.Map>0&&r.Epoch>0&&r.WorldRevision>0&&r.StoreRevision>=0&&r.Entity>0&&r.Spawn>0&&r.Prototype>0&&r.Generation>0;
 public static bool Hex(string? s)=>s is {Length:64}&&s.All(char.IsAsciiHexDigit);
 public static bool ValidRow(NewNpcQuestStatusRow? r)=>r is not null&&!r.ExecutionEnabled&&r.Reason is {Length:>0 and <=512}&&
  (r.QuestId>0&&r.Role is "publisher" or "verifier"&&r.Category is "NotAccepted" or "Accepted" or "AwaitingSubmit" or "Completed" or "ConditionsNotMet" or "UnsupportedOrUnknown" ||
   r.QuestId==0&&r.Role=="service"&&r.Category=="ServiceReadOnly" ||r.QuestId==0&&r.Role=="none"&&r.Category=="StaticEmptyDynamicUnknown");
}
public sealed record NewNpcQuestStatusRequest(int Version,string Profile,long RequestId,long ViewGeneration,uint Map,long Epoch,long WorldRevision,long StoreRevision,uint Entity,uint Spawn,uint Prototype,long Generation);
public sealed record NewNpcQuestStatusRow(uint QuestId,string Role,string Category,string Reason,bool ExecutionEnabled=false);
public sealed record NewNpcQuestStatusReply(int Version,string Profile,long RequestId,long ViewGeneration,bool Accepted,string Code,long Connection,uint Map,long Epoch,long WorldRevision,long StoreRevision,string AggregateSha,uint Entity,uint Spawn,uint Prototype,long Generation,string SourceSha,string RowSha,NewNpcQuestStatusRow[] DerivedRows,bool ExecutionEnabled=false);
