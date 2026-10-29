using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Cold component only. Host must bind the exact current manual-level Store/map owner adapter
// after explicit Join negotiation. No bare Store, lease, inventory writer or NPC capability escapes.
internal sealed class NewConfiguredInventoryReadSession:IDisposable
{
 private readonly object gate;private readonly NewConfiguredInventoryReadAdapter adapter;private readonly bool negotiated;
 private long lastRequest;private bool reading,disposed;
 internal NewConfiguredInventoryReadSession(object exactHostGate,NewConfiguredInventoryReadAdapter actualAdapter,bool inventoryReadNegotiated)
 {gate=exactHostGate??throw new ArgumentNullException(nameof(exactHostGate));adapter=actualAdapter??throw new ArgumentNullException(nameof(actualAdapter));negotiated=inventoryReadNegotiated;}
 internal ImmutableArray<ReadOnlyMemory<byte>> Read(object expectedHostGate,NewInventoryReadRequest request)
 {
  lock(gate)
  {
   if(!ReferenceEquals(gate,expectedHostGate)||reading)throw new InvalidOperationException("configured_inventory_session_gate_reentry");
   if(!NewConfiguredInventoryRead.RequestShape(request))throw new InvalidDataException("configured_inventory_session_request_shape");
   ImmutableArray<ReadOnlyMemory<byte>> Reject(string code)=>ImmutableArray.Create<ReadOnlyMemory<byte>>(NewConfiguredInventoryRead.EncodeReply(new(NewConfiguredInventoryRead.Version,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Rejected",code)));
   if(!negotiated)return Reject("not_negotiated");if(disposed)return Reject("not_ready");reading=true;
   try
   {
    // One snapshot read, no NPC contact, Reconcile, capability cancellation, path clear or write.
    NewConfiguredInventoryObservation observed;
    try{observed=adapter.Read(gate);}catch(InvalidOperationException){return Reject("not_ready");}
    if(disposed)return Reject("not_ready");var owner=request.Owner;
    if(owner.CharacterId!=observed.CharacterId||owner.ConnectionGeneration!=observed.ConnectionGeneration||owner.MapId!=observed.MapId||owner.MapEpoch!=observed.MapEpoch||owner.WorldRevision>observed.WorldRevision)return Reject("request_scope");
    // Wrong-scope high request IDs cannot poison the active owner's sequence watermark.
    if(request.RequestId<=lastRequest)return Reject("stale_request");lastRequest=request.RequestId;
    var rows=observed.Entries.Select(x=>new NewInventoryReadRow(x.RawKey,x.Quantity)).ToImmutableArray();
    if(NewConfiguredInventoryRead.InventorySha256(rows)!=observed.InventorySha256)throw new InvalidDataException("configured_inventory_session_store_hash_mismatch");
    var scope=new NewInventoryReadScope(observed.CharacterId,observed.ConnectionGeneration,observed.MapId,observed.MapEpoch,observed.WorldRevision,observed.StoreRevision,observed.AggregateSha256,observed.InventorySha256);
    int count=NewConfiguredInventoryRead.PageCount(rows.Length);var encoded=ImmutableArray.CreateBuilder<ReadOnlyMemory<byte>>(count);long bytes=0;
    for(int index=0;index<count;index++)
    {
     var part=rows.Skip(index*NewConfiguredInventoryRead.EntriesPerPage).Take(NewConfiguredInventoryRead.EntriesPerPage).ToImmutableArray();
     var reply=new NewInventoryReadReply(NewConfiguredInventoryRead.Version,NewConfiguredInventoryRead.Mode,request.RequestId,owner,"Page","ok",scope,new(rows.Length,index,count,part));
     var body=NewConfiguredInventoryRead.EncodeReply(reply);bytes+=body.Length;if(bytes>NewConfiguredInventoryRead.MaximumSnapshotBytes)throw new InvalidDataException("configured_inventory_session_snapshot_budget");encoded.Add(body);
    }
    // Immutable captured rows/root; sending these frames must not reread the live Store per page.
    return encoded.ToImmutable();
   }
   finally{reading=false;}
  }
 }
 // Retires only this read session. Never dispose the shared Store or cancel another task's capability.
 public void Dispose(){lock(gate)disposed=true;}
}
