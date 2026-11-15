using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed class StoredEmptyMoveLedger
{
 [JsonRequired]public int Version {get;set;}=2;
 [JsonRequired]public List<EmptyMoveReceipt> Receipts {get;set;}=[];
}
internal sealed record EmptyMoveReceipt([property:JsonRequired]string RequestId,[property:JsonRequired]OrdinaryBagEmptyMoveCommand Command);
internal static class OrdinaryBagEmptyMovePolicy
{
 // A just-vacated cell is proved by an actual preceding mutation, never sparse absence.
 internal static bool VacancyAt(StoredAdventurePlayer p,long playerCut,long actorCut,int cell)=>
  VacancyAt(p,playerCut,actorCut,cell,OrdinaryBagMoveReplay.ConsumptionVacancies(p));
 // Replay calls only this overload with its already-processed prefix, never itself.
 internal static bool VacancyAt(StoredAdventurePlayer p,long playerCut,long actorCut,int cell,IReadOnlyList<OrdinaryBagMoveReplay.ConsumptionVacancy> consumptionVacancies)
 {
  int witnesses=(p.OrdinaryStorage?.Receipts??[]).Count(r=>r.Deposit&&r.BagSlot==cell&&r.ExpectedPlayerRevision==playerCut-1&&r.ExpectedActorRevision==actorCut-1);
  witnesses+=(p.BandageDiscards?.Receipts??[]).Count(r=>r.Command.BagCell==cell&&r.Command.ExpectedPlayerRevision==playerCut-1&&r.Command.ExpectedActorRevision==actorCut-1);
  witnesses+=(p.OrdinaryStorage?.EmptyMoves?.Receipts??[]).Count(r=>r.Command.SourceCell==cell&&r.Command.ExpectedPlayerRevision==playerCut-1&&r.Command.ExpectedActorRevision==actorCut-1);
  witnesses+=consumptionVacancies.Count(w=>w.Cell==cell&&w.PlayerAfter==playerCut&&w.ActorAfter==actorCut);
  return witnesses==1;
 }
 internal static int[] Vacancies(StoredAdventurePlayer p,long actorRevision)
 {
  var uses=OrdinaryBagMoveReplay.ConsumptionVacancies(p);
  return Enumerable.Range(0,p.Inventory.BagSlots.Count)
   .Where(c=>p.Inventory.BagSlots[c]==0&&VacancyAt(p,p.Revision,actorRevision,c,uses)).ToArray();
 }
 internal static void Validate(OnlineState s,StoredAdventurePlayer p,StoredOrdinaryStorage storage)
 {
  if(storage.EmptyMoves is not{} ledger)return;
  if(!OrdinaryBagMovePolicy.OrdinaryOwner(s,p)||ledger.Version!=2||ledger.Receipts is not {Count:>0 and <=OrdinaryBagEmptyMoveRules.MaximumReceipts})throw Bad("schema");
  var uses=OrdinaryBagMoveReplay.ConsumptionVacancies(p);
  long previousPlayer=0,previousActor=0;int n=0;HashSet<string> ids=[];
  foreach(var r in ledger.Receipts)
  {
   if(r is null||!OrdinaryCraftingPolicy.RequestValid(r.RequestId)||!ids.Add(r.RequestId)||!OrdinaryBagEmptyMoveRules.Shape(r.Command))throw Bad("shape");
   var q=r.Command;
   if(q.Generation!=p.CharacterGeneration||q.ExpectedMoveRevision!=n++||q.ExpectedPlayerRevision<=previousPlayer||q.ExpectedActorRevision<=previousActor||
     q.ExpectedPlayerRevision>=p.Revision||q.ExpectedActorRevision>=s.Gameplay.Actors[p.CharacterId].Revision||q.SourceCell>=p.Inventory.BagSlots.Count||q.TargetCell>=p.Inventory.BagSlots.Count||
     !VacancyAt(p,q.ExpectedPlayerRevision,q.ExpectedActorRevision,q.TargetCell,uses))throw Bad("vacancy_cut");
   bool Collision(string id,long pr,long ar)=>id==r.RequestId||pr==q.ExpectedPlayerRevision||ar==q.ExpectedActorRevision;
   if(storage.Receipts.Any(x=>Collision(x.RequestId,x.ExpectedPlayerRevision,x.ExpectedActorRevision))||
      (storage.BagMoves?.Receipts??[]).Any(x=>Collision(x.RequestId,x.Command.ExpectedPlayerRevision,x.Command.ExpectedActorRevision))||
      (p.BandageDiscards?.Receipts??[]).Any(x=>Collision(x.RequestId,x.Command.ExpectedPlayerRevision,x.Command.ExpectedActorRevision)))throw Bad("collision");
   OrdinaryStoragePolicy.ValidateItemTimeline(p,new("",q.Generation,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.SourceInstance,q.SourceGeneration,false,q.SourceCell,0));
   if(p.Revision==q.ExpectedPlayerRevision+1&&(p.Inventory.BagSlots[q.SourceCell]!=0||p.Inventory.BagSlots[q.TargetCell]!=q.SourceInstance))throw Bad("current_cells");
   previousPlayer=q.ExpectedPlayerRevision;previousActor=q.ExpectedActorRevision;
  }
  OrdinaryBagMoveReplay.Validate(p);
 }
 internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer before,long actorCut,long playerCut)
 {
  var old=before.OrdinaryStorage?.EmptyMoves;var now=current.OrdinaryStorage?.EmptyMoves;
  if(old is not null&&(now is null||old.Version!=now.Version||now.Receipts.Count<old.Receipts.Count))throw Bad("prefix");
  for(int i=0;i<(old?.Receipts.Count??0);i++)if(now!.Receipts[i]!=old!.Receipts[i])throw Bad("prefix_receipt");
  foreach(var r in (now?.Receipts??[]).Skip(old?.Receipts.Count??0))
   if(r.Command.ExpectedActorRevision<=actorCut||r.Command.ExpectedPlayerRevision<=playerCut)throw Bad("prefix_cut");
 }
 private static InvalidDataException Bad(string code)=>new("bag_empty_move_"+code);
}
