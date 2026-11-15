using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
internal static partial class OrdinaryLoafDiscardPolicy
{
 private static void Require([DoesNotReturnIf(false)]bool ok,string reason)
 {if(!ok)throw new InvalidDataException("loaf_discard_"+reason);}
 private static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
 internal static string CompletionHash(NoviceCompletion completion)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(completion,BusinessStore.Json))).ToLowerInvariant();
 internal static bool IntentShape(OrdinaryLoafDiscardIntent? i)=>i is not null&&Hex(i.AdmissionToken,64)&&Hex(i.MovementSession,32)&&
  i.GsMap is 100 or 204&&i.Command is{} q&&q.Generation>0&&q.ExpectedPlayerRevision is >0 and <AdventureInitialPolicy.MaximumRevision&&
  q.ExpectedActorRevision is >0 and <long.MaxValue&&i.PositionRevision==q.ExpectedPlayerRevision&&q.ExpectedDiscardRevision is >=0 and <OrdinaryLoafDiscardPlan.MaximumReceipts&&
  q.InstanceId>0&&q.ItemGeneration==1&&q.BagCell is >=0 and <OrdinaryLoafDiscardPlan.MaximumBagCells;
 internal static void ValidateShape(StoredLoafDiscards? h)
 {
  if(h is null)return;
  Require(h.Version==1&&h.PolicyId==OrdinaryLoafDiscardPlan.Policy&&h.Receipts is{Count:>0 and <=OrdinaryLoafDiscardPlan.MaximumReceipts},"schema");
  HashSet<string> ids=[];HashSet<long> items=[];long player=0,actor=0,time=0;int sequence=0;
  foreach(var r in h.Receipts)
  {
   Require(r is not null&&Hex(r.RequestId,32)&&ids.Add(r.RequestId)&&IntentShape(r.Intent)&&r.Consumed is not null&&
    OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(r.CraftRequestId)&&Hex(r.Completion282Sha256,64)&&r.AcceptedUnixMs>=0&&r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"receipt_shape");
   var q=r.Command;
   Require(q.ExpectedDiscardRevision==sequence++&&q.ExpectedPlayerRevision>player&&q.ExpectedActorRevision>actor&&r.AcceptedUnixMs>=time&&
    r.Completion282PlayerRevision>0&&r.Completion282PlayerRevision<=q.ExpectedPlayerRevision&&
    r.Consumed.InstanceId==q.InstanceId&&r.Consumed.Generation==q.ItemGeneration&&items.Add(q.InstanceId),"receipt_cut");
   player=q.ExpectedPlayerRevision;actor=q.ExpectedActorRevision;time=r.AcceptedUnixMs;
  }
 }
 internal static StoredAdventureItem? Consumed(StoredAdventurePlayer p,long id)=>p.LoafDiscards?.Receipts.SingleOrDefault(r=>r.Command.InstanceId==id)?.Consumed;
 // No root validation or location replay here: the caller certifies both roots.
 internal static void RequireRetainedPrefix(StoredAdventurePlayer p,StoredAdventurePlayer old,long actorCut,long playerCut,long timeCut)
 {
  Require(p.CharacterId==old.CharacterId&&p.CharacterGeneration==old.CharacterGeneration&&p.PolicySha256==old.PolicySha256,"prefix_owner");
  var before=old.LoafDiscards;var now=p.LoafDiscards;ValidateShape(before);ValidateShape(now);
  Require(before is null||now is not null&&now.Receipts.Count>=before.Receipts.Count,"prefix_removed");
  int count=before?.Receipts.Count??0;
  for(int n=0;n<count;n++)
  {
   var r=before!.Receipts[n];
   Require(JsonSerializer.Serialize(r,BusinessStore.Json)==JsonSerializer.Serialize(now!.Receipts[n],BusinessStore.Json),"prefix_receipt");
   Require(r.Command.ExpectedPlayerRevision<playerCut&&r.Command.ExpectedActorRevision<actorCut&&r.AcceptedUnixMs<=timeCut,"prefix_old_cut");
  }
  foreach(var r in (now?.Receipts??[]).Skip(count))
   Require(r.Command.ExpectedPlayerRevision>=playerCut&&r.Command.ExpectedActorRevision>=actorCut&&r.AcceptedUnixMs>=timeCut,"prefix_new_cut");
 }
}
