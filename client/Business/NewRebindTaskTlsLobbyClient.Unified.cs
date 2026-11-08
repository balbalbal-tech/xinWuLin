using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskTlsLobbyClient
{
 // Alternative one-way handoff after the same exact issued listing/row fence.
 // This path negotiates only the existing task/movement route, not equipment.
 internal async Task<NewRebindUnifiedSelectedClient> JoinUnifiedAsync(Listing expected,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop)
 {
  await serial.WaitAsync(stop);NewRebindUnifiedSelectedClient? client=null;
  try
  {
   Require(expected);
   if(!listing.Rows.Any(row=>ReferenceEquals(row,character)))throw new StaleListingException();
   using var deadline=Deadline(stop);
   var selected=await Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.Select,SessionId:session,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,SlotId:character.SlotId),deadline.Token);
   if(!selected.Accepted||selected.Selection is not{} selection||selection.DirectoryId!=listing.DirectoryId||selection.DirectoryRevision!=listing.Revision||selection.Character!=character)throw new InvalidDataException("task_lobby_unified_selection_mismatch");
   client=await NewRebindUnifiedSelectedClient.OpenAsync(stream,unifiedIdentity,taskIdentity,movementIdentity,selection.SelectionId,active,deadline.Token);
   Ready();if(client.SelectedCharacterId!=character.CharacterId)throw new InvalidDataException("task_lobby_unified_character_mismatch");
   if(Interlocked.CompareExchange(ref state,2,0)!=0)throw new ObjectDisposedException(nameof(NewRebindTaskTlsLobbyClient));
   return client;
  }
  catch(StaleListingException){throw;}
  catch{client?.Dispose();Dispose();throw;}
  finally{serial.Release();}
 }
}
