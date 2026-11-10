using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Inactive, wire-number-free Main seam. Neither source selection nor local ACK observation grants a quest capability.
internal sealed record NewKillTaskAdmissionOwner(object Transport,int LocalGeneration,int ReceiveGeneration,uint MapId,long MapEpoch);
internal sealed record NewKillTaskHealthAdmission(int LocalGeneration,uint MapId,long MapEpoch,bool Published,bool Ready);
internal sealed record NewKillTaskSourceChoice(uint QuestId,string Role,NewConfiguredEntityState Source);
internal sealed class NewKillTaskClientAdmission
{
 private NewKillTaskAdmissionOwner? acknowledged;
 internal void Clear()=>acknowledged=null;
 internal void ObserveFinalRosterWrite(NewKillTaskAdmissionOwner issued,NewKillTaskAdmissionOwner current,bool socketWriteCompleted,bool connected,bool completeRoster)
 {
  if(socketWriteCompleted&&connected&&completeRoster&&Valid(issued)&&Same(issued,current))acknowledged=issued;
 }
 internal bool AllowsWorld(NewKillTaskAdmissionOwner current,NewKillTaskHealthAdmission? health,bool connected,bool ready,bool canDrain)
 =>connected&&ready&&canDrain&&Valid(current)&&acknowledged is{} ack&&Same(ack,current)&&health is{Published:true,Ready:true}&&health.LocalGeneration==current.LocalGeneration&&health.MapId==current.MapId&&health.MapEpoch==current.MapEpoch;
 internal static NewKillTaskSourceChoice? SelectSource(NewKillTaskClientBinding? binding,string key,NewConfiguredEntityState selected,uint currentMap)
 {
  if(binding is null||currentMap==0||selected.Entity.ClientMapId!=currentMap||selected.Generation<=0||!selected.Alive||!selected.Entity.IsNpc)return null;
  foreach(var d in binding.Definitions)
  {
   bool publisher=key==$"quest:{d.QuestId}:publisher",verifier=key==$"quest:{d.QuestId}:verifier";
   if(!publisher&&!verifier)continue;
   if(Matches(publisher?d.Publisher:d.Verifier,selected))return new(d.QuestId,publisher?"publisher":"verifier",selected);
   return null;
  }
  return null;
 }
 internal static double ContactLimit(bool enabled,NewKillTaskClientBinding? binding,NewConfiguredEntityState selected,double ordinaryLimit)
 {
  if(!double.IsFinite(ordinaryLimit)||ordinaryLimit<=0)throw new ArgumentOutOfRangeException(nameof(ordinaryLimit));
  if(enabled&&binding is not null&&selected.Generation>0&&selected.Alive&&selected.Entity.IsNpc&&binding.Definitions.Any(d=>Matches(d.Publisher,selected)||Matches(d.Verifier,selected)))return 1.5;
  return ordinaryLimit;
 }
 private static bool Matches(NewTalkFamilyDisplayNpc n,NewConfiguredEntityState a)
 {var e=a.Entity;return e.EntityId==n.EntityId&&e.SourceId==n.SpawnId&&e.PrototypeId==n.PrototypeId&&e.ClientMapId==n.MapId&&e.SourceRecordSha256==n.SourceSha256&&e.Name==n.Name&&e.X==n.X&&e.Y==n.Y&&e.Z==n.Z&&e.Heading==n.Heading;}
 private static bool Valid(NewKillTaskAdmissionOwner o)=>o.Transport is not null&&o.LocalGeneration>0&&o.ReceiveGeneration>0&&o.MapId>0&&o.MapEpoch>0;
 private static bool Same(NewKillTaskAdmissionOwner a,NewKillTaskAdmissionOwner b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.MapId==b.MapId&&a.MapEpoch==b.MapEpoch;
}

// Capture at Main's actual receive dispatch, never from packet fields. Opened owner
// is captured when Inspect opens; current owner is read from the live transport.
internal sealed record NewKillTaskInboundLease(object Transport,int LocalGeneration,int ReceiveGeneration);
internal static class NewKillTaskClientInbound
{
 internal static bool Deliver(NewKillTaskInboundLease captured,NewKillTaskAdmissionOwner current,NewKillTaskAdmissionOwner? opened,bool connected,bool canDrain,ReadOnlyMemory<byte> payload,Func<NewKillTaskReply,bool> receive)
 {
  if(!connected||!canDrain||opened is null||captured.Transport is null||captured.LocalGeneration<=0||captured.ReceiveGeneration<=0||current.MapId==0||current.MapEpoch<=0)return false;
  if(!ReferenceEquals(captured.Transport,current.Transport)||captured.LocalGeneration!=current.LocalGeneration||captured.ReceiveGeneration!=current.ReceiveGeneration)return false;
  if(!ReferenceEquals(opened.Transport,current.Transport)||opened.LocalGeneration!=current.LocalGeneration||opened.ReceiveGeneration!=current.ReceiveGeneration||opened.MapId!=current.MapId||opened.MapEpoch!=current.MapEpoch)return false;
  // Unknown current DTOs fail closed through Main's normal recoverable-error path.
  // Stale payloads are dropped BEFORE decoding; payload identity grants no authority.
  return receive(NewConfiguredKillTask.DecodeReply(payload));
 }
}
