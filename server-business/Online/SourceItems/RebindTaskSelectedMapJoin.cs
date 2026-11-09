using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;

// Takes ownership after the TLS lobby reader has returned. Position comes solely
// from the selected saved root. No task/equipment request loop is installed here.
internal sealed partial class RebindTaskSelectedMapJoin:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> claims=new();
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Protocol=NewRebindTaskMapJoinProtocol.Mode,Entry=RebindMapEntrySession.IdentitySha256,Position="server-stored-next-epoch-revision",Equipment=false,TaskRoute=false});
 readonly Stream stream;readonly NewRebindTaskTlsSelection selection;readonly RebindMapEntrySession map;readonly Action retire;int closed;int taskTransfer;
 RebindTaskSelectedMapJoin(Stream stream,NewRebindTaskTlsSelection selection,RebindMapEntrySession map,Action retire){this.stream=stream;this.selection=selection;this.map=map;this.retire=retire;}
 internal CombatQuestSnapshot ReadCurrent(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(Volatile.Read(ref taskTransfer)!=0)throw new InvalidOperationException("rebind_join_reader_transferred");return map.ReadCurrent();}
 internal static async Task<RebindTaskSelectedMapJoin?> AcceptAsync(Stream stream,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,CancellationToken stop)
 {
  RebindTaskSelectedMapJoin? result=null;var save=selection.Game.WorldSave;bool active=true;
  try
  {
   if(stream is not SslStream tls||!tls.IsAuthenticated||!tls.IsEncrypted||!tls.IsServer)throw new InvalidDataException("rebind_join_tls_required");
   lock(claims){if(claims.TryGetValue(stream,out _))throw new InvalidOperationException("rebind_join_stream_consumed");claims.Add(stream,new());}
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(packet is null||packet.Opcode!=NewRebindTaskMapJoinProtocol.Request)throw new InvalidDataException("rebind_join_opcode");
   var request=NewRebindTaskMapJoinProtocol.DecodeRequest(packet.Payload);NewRebindTaskMapJoinReply reply;
   try
   {
    if(request.Identity!=IdentitySha256)throw new InvalidOperationException("rebind_join_identity");
    var stored=save.Position;var pose=stored with{MapEpoch=checked(stored.MapEpoch+1),Revision=checked(stored.Revision+1)};
    var entry=RebindMapEntrySession.Enter(stream,save,selection.Authorization,request.SelectionId,RebindMapEntrySession.IdentitySha256,new object(),catalog,population,()=>pose,()=>active);
    result=new(stream,selection,entry,()=>active=false);
    var root=entry.ReadCurrent();
    reply=new(1,NewRebindTaskMapJoinProtocol.Mode,IdentitySha256,NewRebindTaskMapJoinCode.Accepted,new(root.CharacterId,root.ConnectionGeneration,(uint)root.Position.MapId,root.Position.MapEpoch,root.Position.Revision,root.StoreRevision,root.AggregateSha256,false,false));
   }
   catch(Exception e)when(e is InvalidOperationException or QuestStoreConflictException or QuestStoreFaultedException or IOException)
   {
    bool unknown=save.OwnerLease is not null||save.IsFaulted;
    reply=new(1,NewRebindTaskMapJoinProtocol.Mode,IdentitySha256,unknown?NewRebindTaskMapJoinCode.OutcomeUnknown:NewRebindTaskMapJoinCode.Rejected,null);
   }
   await FrameCodec.WriteAsync(stream,NewRebindTaskMapJoinProtocol.Reply,NewRebindTaskMapJoinProtocol.Encode(reply),deadline.Token);
   if(reply.Code!=NewRebindTaskMapJoinCode.Accepted){result?.Dispose();result=null;active=false;try{stream.Dispose();}finally{selection.Dispose();}}
   return result;
  }
  catch{active=false;if(result is not null)result.Dispose();else{try{stream.Dispose();}finally{selection.Dispose();}}throw;}
 }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)!=0)return;retire();try{map.Dispose();}finally{try{selection.Dispose();}finally{stream.Dispose();}}}
}
