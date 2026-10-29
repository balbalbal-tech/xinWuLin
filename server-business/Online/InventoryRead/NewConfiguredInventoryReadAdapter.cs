using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Server-only observations, not wire DTOs. No caller-supplied inventory/root/item authority.
internal sealed record NewConfiguredInventoryOwner(string CharacterId,long ConnectionGeneration,bool Current,NewConfiguredWorldPosition Position);
internal sealed record NewConfiguredInventoryEntry(string RawKey,int Quantity);
internal sealed record NewConfiguredInventoryObservation(string CharacterId,long ConnectionGeneration,uint MapId,long MapEpoch,long WorldRevision,long StoreRevision,string AggregateSha256,string InventorySha256,ImmutableArray<NewConfiguredInventoryEntry> Entries);

// This is the existing ConfiguredWorld inventory partition only. RawKey is opaque:
// never infer NativeItemId, source tuple, equipment slot or money from its spelling.
// Read-only bag access does not require the player to be alive or near an NPC.
internal sealed class NewConfiguredInventoryReadAdapter:IDisposable
{
 private readonly object gate;private readonly FreshCombatQuestStore store;private readonly AggregateLease lease;private readonly MapJournal journal;
 private readonly Func<NewConfiguredInventoryOwner> currentOwner;
 private readonly string character;private readonly long connection,epoch;private readonly uint map;
 private bool reading,disposed;
 internal NewConfiguredInventoryReadAdapter(object hostGate,FreshCombatQuestStore actualStore,AggregateLease actualLease,MapJournal actualJournal,Func<NewConfiguredInventoryOwner> trustedCurrentOwner)
 {
  gate=hostGate??throw new ArgumentNullException(nameof(hostGate));store=actualStore??throw new ArgumentNullException(nameof(actualStore));lease=actualLease??throw new ArgumentNullException(nameof(actualLease));journal=actualJournal??throw new ArgumentNullException(nameof(actualJournal));currentOwner=trustedCurrentOwner??throw new ArgumentNullException(nameof(trustedCurrentOwner));
  lock(gate)
  {
   var root=store.Read();character=root.CharacterId;connection=root.ConnectionGeneration;map=checked((uint)root.Position.MapId);epoch=root.Position.MapEpoch;
   if(connection<=0||map==0||epoch<=0||!Owns())throw Bad("actual_map_owner_required");
  }
 }
 private bool Owns()=>!disposed&&store.IsCurrentMapOwner(lease,journal,character,connection,map,epoch);
 private void RequireOwner(NewConfiguredInventoryOwner? frame,CombatQuestSnapshot root)
 {
  if(frame is null||!frame.Current||frame.CharacterId!=character||frame.ConnectionGeneration!=connection||root.CharacterId!=character||root.ConnectionGeneration!=connection||root.Position.MapId!=map||root.Position.MapEpoch!=epoch||frame.Position is not{} p||p.ClientMapId!=map||p.MapEpoch!=epoch||p.RuntimeMapId!=NewConfiguredWorldContract.RuntimeMapId(map)||p.Revision<root.Position.Revision||!double.IsFinite(p.X)||!double.IsFinite(p.Z)||!Owns())throw Bad("live_owner_scope");
 }
 private static bool ValidKey(string key)
 {
  if(string.IsNullOrWhiteSpace(key)||key.Length>128)return false;
  for(int i=0;i<key.Length;i++){if(char.IsControl(key[i]))return false;if(char.IsHighSurrogate(key[i])){if(++i>=key.Length||!char.IsLowSurrogate(key[i]))return false;}else if(char.IsLowSurrogate(key[i]))return false;}return true;
 }
 internal NewConfiguredInventoryObservation Read(object expectedHostGate)
 {
  lock(gate)
  {
   if(!ReferenceEquals(gate,expectedHostGate)||disposed||reading)throw Bad("retired_reentrant_or_foreign_gate");reading=true;
   try
   {
    if(!Owns())throw Bad("actual_map_owner_retired");var before=store.Read();var live=currentOwner();RequireOwner(live,before);
    if(before.Inventory.Count>4096||before.Inventory.KeyComparer!=StringComparer.Ordinal||before.Inventory.Any(x=>!ValidKey(x.Key)||x.Value<=0)||QuestModel.InventorySha256(before.Inventory)!=before.InventorySha256)throw Bad("inventory_partition");
    var entries=before.Inventory.Select(x=>new NewConfiguredInventoryEntry(x.Key,x.Value)).ToImmutableArray();
    var result=new NewConfiguredInventoryObservation(character,connection,map,epoch,live.Position.Revision,before.StoreRevision,before.AggregateSha256,before.InventorySha256,entries);
    var after=store.Read();var end=currentOwner();RequireOwner(end,after);
    // The final trusted callback may reenter another legal Store write without changing live pose.
    var finalRoot=store.Read();
    if(disposed||!ReferenceEquals(before,after)||!ReferenceEquals(before,finalRoot)||end!=live||!Owns())throw Bad("changed_during_read");
    return result;
   }
   finally{reading=false;}
  }
 }
 // Retirement never calls Store.Dispose, cancels another subsystem, or writes a root.
 public void Dispose(){lock(gate)disposed=true;}
 private static InvalidOperationException Bad(string code)=>new("configured_inventory_read_"+code);
}
