using System.Runtime.CompilerServices;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;

// Optional schema16 Join and movement route. The lobby reader has returned before
// this adapter takes the stream. No arbitrary item/reward opcode and no default registration.
internal sealed class CombinedSelectedFrameRoute:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> joined=new();
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Protocol=NewCombinedEquipmentProtocol.Mode,MapEntry=CombinedMapEntrySession.IdentitySha256,EquipmentPolicy=FreshCombatQuestStore.CombinedEquipmentOperationsPolicySha256,Claim="fixed-source-once-per-character-two-step-root-ticket-v2"});
 readonly Stream stream;readonly CombinedMapEntrySession map;readonly CombinedEquipmentService service;int reading;volatile bool closed;
 CombinedSelectedFrameRoute(Stream stream,CombinedMapEntrySession map){this.stream=stream;this.map=map;service=new(map);}
 internal static async Task<CombinedSelectedFrameRoute?> AcceptSelectedAsync(Stream stream,NewConfiguredManualLevelWorldSave save,NewOrdinaryCharacterSelectionAuthorization authorization,object gate,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,Func<bool> active,CancellationToken stop)
 {
  lock(joined){if(joined.TryGetValue(stream,out _))throw new InvalidOperationException("combined_join_reader_already_claimed");joined.Add(stream,new object());}
  using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
  var packet=await FrameCodec.ReadAsync(stream,deadline.Token);if(packet is null)return null;
  if(packet.Opcode!=NewCombinedEquipmentTransport.Join)throw new InvalidDataException("combined_join_opcode");
  var request=NewCombinedEquipmentProtocol.DecodeJoin(packet.Payload);CombinedSelectedFrameRoute? route=null;NewCombinedSelectionJoinReply reply;
  bool authorized=false;
  try
  {
   lock(gate)
   {
    if(request.SessionIdentity!=IdentitySha256)throw new InvalidOperationException("combined_join_identity");
    // A consumed selection may already have published map data if entry fails.
    var map=CombinedMapEntrySession.Enter(stream,save,authorization,request.SelectionId,CombinedMapEntrySession.IdentitySha256,gate,catalog,population,position,active);
    authorized=true;
    try{route=new(stream,map);}catch{map.Dispose();throw;}
    var root=map.ReadCurrent();var p=root.MultiEquipment!;NewCombinedEquipmentView? item=null;
    if(p.Instance is{} i){var receipt=p.Moves is{} moves&&!moves.IsDefaultOrEmpty?moves[^1]:p.Claim!;item=new(root.StoreRevision,root.AggregateSha256,i.InstanceId,i.Generation,p.Locations[0],receipt.ReceiptSha256);}
    reply=new(1,NewCombinedEquipmentProtocol.Mode,NewCombinedJoinCode.Accepted,IdentitySha256,new(root.CharacterId,root.ConnectionGeneration,(uint)root.Position.MapId,root.Position.MapEpoch,root.Position.Revision,root.StoreRevision,root.AggregateSha256,item));
   }
  }
  catch(Exception e)when(e is InvalidOperationException or QuestStoreConflictException or QuestStoreFaultedException or IOException)
  {
   route?.Dispose();route=null;
   bool unknown=authorized||save.OwnerLease is not null||save.IsFaulted;
   reply=new(1,NewCombinedEquipmentProtocol.Mode,unknown?NewCombinedJoinCode.OutcomeUnknown:NewCombinedJoinCode.Rejected,IdentitySha256,null);
  }
  try{await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.JoinReply,NewCombinedEquipmentProtocol.EncodeJoinReply(reply),stop);return route;}catch{route?.Dispose();throw;}
 }
 internal async Task<bool> ProcessNextAsync(CancellationToken stop)
 {
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("combined_route_concurrent_reader");
  try
  {
   if(closed)throw new ObjectDisposedException(nameof(CombinedSelectedFrameRoute));
   var packet=await FrameCodec.ReadAsync(stream,stop);if(packet is null){Dispose();return false;}
   if(packet.Opcode!=NewCombinedEquipmentTransport.Request)throw new InvalidDataException("combined_route_opcode");
   var reply=service.HandleFrame(packet.Payload);await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.Reply,reply,stop);
   if(NewCombinedEquipmentProtocol.DecodeReply(reply).Code==NewCombinedReplyCode.OutcomeUnknown){Dispose();return false;}return true;
  }
  catch{Dispose();throw;}finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose(){lock(map.Gate){if(closed)return;closed=true;service.Dispose();map.Dispose();}}
}
