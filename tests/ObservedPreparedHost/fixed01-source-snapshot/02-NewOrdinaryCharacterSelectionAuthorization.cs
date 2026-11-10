using System.Diagnostics;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One-use server reference, never reconstructed from client JSON. The public ID is
// only a same-stream challenge; neither it nor a management credential is a root token.
internal sealed class NewOrdinaryCharacterSelectionAuthorization
{
 readonly object gate=new();readonly NewOrdinaryCharacterDirectory directory;readonly NewCharacterManagementLease owner;
 readonly INewCharacterRootSession game;readonly Stream transport;readonly NewConfiguredManualLevelWorldSave save;
 readonly NewCharacterDirectoryListing listing;readonly NewCharacterDirectoryRow character;readonly string rootHash;
 readonly long issued=Stopwatch.GetTimestamp();bool consumed;
 internal NewCharacterLobbySelectionResult Result{get;}
 internal NewOrdinaryCharacterSelectionAuthorization(NewOrdinaryCharacterDirectory directory,NewCharacterManagementLease owner,INewCharacterRootSession game,Stream transport,NewCharacterDirectoryListing listing,NewCharacterDirectoryRow character)
 {
  this.directory=directory;this.owner=owner;this.game=game;this.transport=transport;this.listing=listing;this.character=character;save=game.WorldSave;
  if(!directory.IsCurrentGameplay(owner,game,listing.DirectoryId,listing.Revision,character))throw new InvalidDataException("lobby_handoff_scope");
  var state=save.Aggregate.Read();if(state.CharacterId!=character.CharacterId||state.Name!=character.Name||state.Quest.Genesis.CareerEnum!=character.Career)throw new InvalidDataException("lobby_handoff_actual_root");rootHash=state.AggregateSha256;
  Result=new(Guid.NewGuid().ToString("N"),listing.DirectoryId,listing.Revision,character);
 }
 internal bool Consume(NewConfiguredManualLevelWorldSave actual,Stream actualTransport,string? selectionId,string accessToken)
 {
  lock(gate)
  {
   if(consumed||!ReferenceEquals(actual,save)||!ReferenceEquals(actualTransport,transport)||selectionId!=Result.SelectionId||accessToken!=""||Stopwatch.GetElapsedTime(issued)>TimeSpan.FromSeconds(15))return false;
   if(!directory.IsCurrentGameplay(owner,game,listing.DirectoryId,listing.Revision,character)||!ReferenceEquals(game.WorldSave,save))return false;
   var state=save.Aggregate.Read();if(state.CharacterId!=character.CharacterId||state.AggregateSha256!=rootHash)return false;
   consumed=true;return true;
  }
 }
}
