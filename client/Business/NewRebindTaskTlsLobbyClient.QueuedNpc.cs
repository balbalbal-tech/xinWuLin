using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskTlsLobbyClient
{
 internal sealed partial class QueuedUnifiedHandoff
 {
  internal sealed class NpcCandidatesSnapshot
  {
   internal NpcCandidatesSnapshot(object owner,NewRebindNpcCandidates value){Owner=owner;Character=value.CharacterId;Connection=value.Connection;Map=value.Map;Epoch=value.Epoch;Identity=value.Identity;Rows=Array.AsReadOnly(value.Rows.Select(r=>r with{Entity=r.Entity with{}}).ToArray());}
   internal object Owner{get;}internal string Character{get;}internal long Connection{get;}internal uint Map{get;}internal long Epoch{get;}internal string Identity{get;}internal IReadOnlyList<NewRebindNpcCandidate> Rows{get;}
  }
  NpcCandidatesSnapshot? npcCandidates;
  internal NpcCandidatesSnapshot NpcCandidates{get{lock(stateGate){if(npcCandidates is null||!IsCurrent(npcCandidates))throw new InvalidOperationException("queued_npc_candidates_not_current");return npcCandidates;}}}
  internal bool IsCurrent(NpcCandidatesSnapshot value)
  {lock(stateGate)return ReferenceEquals(value,npcCandidates)&&ReferenceEquals(value.Owner,this)&&snapshot is not null&&IsCurrent(snapshot)&&value.Character==snapshot.CharacterId&&value.Connection==snapshot.Connection&&value.Map==snapshot.Map&&value.Epoch==snapshot.Epoch;}
  void ReceiveNpcReady(Packet packet)
  {
   if(selected.NpcIdentity is null||packet.Opcode!=NewRebindNpcCandidatesProtocol.Ready||npcCandidates is not null)throw new InvalidDataException("queued_npc_unnegotiated_or_duplicate");
   var value=NewRebindNpcCandidatesProtocol.Decode(packet.Payload);var state=movementReady!.State!;
   if(value.Identity!=selected.NpcIdentity||value.SelectionId!=selected.Reply.SelectionId||value.CharacterId!=state.CharacterId||value.Connection!=state.Connection||value.Map!=state.Map||value.Epoch!=state.Epoch||value.StoreRevision!=state.StoreRevision||value.RootSha256!=state.RootSha256||!active())throw new InvalidDataException("queued_npc_ready_scope");
   npcCandidates=new(this,value);CompleteReady(state);
  }
 }
}
