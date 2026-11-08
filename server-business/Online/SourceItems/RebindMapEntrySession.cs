using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;

// Owns an actual map session after a genuine lobby selection. No equipment or
// quest packet capability is inferred from this map-lifecycle capability.
internal sealed class RebindMapEntrySession:IDisposable
{
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Mode="NEW-rebind-task-map-entry-v1",Root=RebindExecutionSessionIdentity.IdentitySha256,Entry="stored-spawn-next-epoch-next-revision",Lifetime="same-connection-map-epoch-life",Capabilities="map-lifecycle-only"});
 readonly Stream transport;readonly object gate;readonly NewConfiguredManualLevelWorldSave save;readonly NewConfiguredManualLevelCombatSession combat;
 readonly Func<NewConfiguredWorldPosition> position;readonly Func<bool> active;readonly string character;readonly long connection,epoch,life;readonly uint map;bool closed;
 RebindMapEntrySession(Stream transport,object gate,NewConfiguredManualLevelWorldSave save,NewConfiguredManualLevelCombatSession combat,Func<NewConfiguredWorldPosition> position,Func<bool> active)
 {this.transport=transport;this.gate=gate;this.save=save;this.combat=combat;this.position=position;this.active=active;var root=save.Aggregate.Read();character=root.CharacterId;connection=root.ConnectionGeneration;epoch=root.Position.MapEpoch;map=checked((uint)root.Position.MapId);life=root.PlayerLife!.LifeSequence;}
 internal static RebindMapEntrySession Enter(Stream transport,NewConfiguredManualLevelWorldSave save,NewOrdinaryCharacterSelectionAuthorization authorization,string selectionId,string expectedIdentity,object gate,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,Func<bool> active)
 {
  ArgumentNullException.ThrowIfNull(transport);ArgumentNullException.ThrowIfNull(save);ArgumentNullException.ThrowIfNull(authorization);ArgumentNullException.ThrowIfNull(gate);ArgumentNullException.ThrowIfNull(catalog);ArgumentNullException.ThrowIfNull(population);ArgumentNullException.ThrowIfNull(position);ArgumentNullException.ThrowIfNull(active);
  lock(gate)
  {
   if(expectedIdentity!=IdentitySha256||!save.Aggregate.IsCombinedGuideRebindProfile||!active())throw new InvalidOperationException("rebind_map_negotiation");
   var before=save.Aggregate.Read();var stored=save.Position;
   var entry=stored with{MapEpoch=checked(stored.MapEpoch+1),Revision=checked(stored.Revision+1)};
   if(before.PlayerLife is not{Hp:>0}||position()!=entry)throw new InvalidOperationException("rebind_map_trusted_entry_pose");
   if(!save.AuthorizeDirectorySelection(authorization,transport,selectionId,""))throw new InvalidOperationException("rebind_map_selection_authorization");
   // From here failures can follow a durable entry. Caller must report Unknown
   // and cold reopen, never retry Join or fabricate rollback on this stream.
   var combat=new NewConfiguredManualLevelCombatSession(gate,save,catalog,population,position,entry);
   try{var session=new RebindMapEntrySession(transport,gate,save,combat,position,active);_=session.ReadCurrent();return session;}
   catch{combat.Dispose();throw;}
  }
 }
 internal CombatQuestSnapshot ReadCurrent()
 {
  lock(gate)
  {
   try
   {
    if(closed||!active()||combat.IsFaulted)throw new InvalidOperationException("rebind_map_retired");
    var root=save.Aggregate.Read();var journal=combat.TalkFamilyOwnedJournal;
    if(save.OwnerLease is null||root.PlayerLife is not{Hp:>0}||root.PlayerLife.LifeSequence!=life||position()!=save.Position||!save.Aggregate.IsCurrentMapOwner(save.OwnerLease,journal,character,connection,map,epoch))throw new InvalidOperationException("rebind_map_owner_changed");
    return root;
   }
   catch{Dispose();throw;}
  }
 }
 internal void RequireTransport(Stream actual){lock(gate){_=ReadCurrent();if(!ReferenceEquals(actual,transport))throw new InvalidOperationException("rebind_map_transport");}}
 internal object Gate=>gate;
 internal bool IsFaulted=>save.IsFaulted;
 internal T WithCurrent<T>(Func<FreshCombatQuestStore,AggregateLease,MapJournal,CombatQuestSnapshot,T> action)
 {lock(gate){var root=ReadCurrent();return action(save.Aggregate,save.OwnerLease!,combat.TalkFamilyOwnedJournal,root);}}
 public void Dispose(){lock(gate){if(closed)return;closed=true;combat.Dispose();}}
}
