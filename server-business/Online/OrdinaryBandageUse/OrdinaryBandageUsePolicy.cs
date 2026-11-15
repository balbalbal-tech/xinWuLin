using System.Text.Json;
using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryBandageUse;
internal static class OrdinaryBandageUsePolicy
{
 internal static string Hash<T>(T x)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(x,BusinessStore.Json));
 internal static bool Shape(OrdinaryBandageUseCommand q)=>q is not null&&q.Generation>0&&q.MovementSession is{Length:32}&&q.MovementSession.All(char.IsAsciiHexDigit)&&
  q.ExpectedActorRevision>0&&q.ExpectedPlayerRevision>0&&q.PositionRevision==q.ExpectedPlayerRevision&&q.ExpectedUseRevision is>=0 and<128&&q.InstanceId>0&&q.ItemGeneration==1&&q.BagCell is>=0 and<64&&q.HpBefore is>=1 and<100&&q.MaxHp==100;
 internal static StoredAdventureItem? Consumed(StoredAdventurePlayer p,long id)=>p.BandageUses?.Receipts.SingleOrDefault(r=>r.Command.InstanceId==id)?.Consumed;
 internal static bool Owned(StoredAdventurePlayer p,StoredAdventureItem i)=>OrdinaryBandageDiscardPolicy.Owned(p,i);
 internal static bool Eligible(StoredAdventurePlayer p,long id)=>p.Inventory.Items.TryGetValue(id,out var i)&&Owned(p,i)&&p.Inventory.BagSlots.Count(x=>x==id)==1&&
  !p.Inventory.Equipment.Values.Contains(id)&&p.Inventory.StorageSlots?.Contains(id)!=true&&OrdinaryBandageDiscardPolicy.Consumed(p,id) is null&&Consumed(p,id) is null;
 internal static void Validate(OnlineState s)
 {
  foreach(var p in s.AdventurePlayers.Values)
  {
   if(p.BandageUses is not{} b)continue;
   Require(OrdinaryCombat.Ordinary36UpgradePolicy.OwnerDomain(s,p.CharacterId)&&p.OrdinarySparring is not null&&b.Version==1&&b.Policy==OrdinaryBandageUseContract.Policy&&b.Receipts is{Count:>0 and<=128},"owner");
   var a=s.Gameplay.Actors[p.CharacterId];long player=0,actor=0,time=0;HashSet<string> requests=[];HashSet<long> items=[];int sequence=0;
   foreach(var r in b.Receipts)
   {
    Require(r is not null&&r.Consumed is not null&&OrdinaryCraftingPolicy.RequestValid(r.RequestId)&&requests.Add(r.RequestId)&&Shape(r.Command),"shape");
    var q=r.Command;var i=r.Consumed;
    OrdinaryHealth.OrdinaryHealthHistory.RequireIdleCut(p,a,s.ActiveSkills.GetValueOrDefault(p.CharacterId),q.ExpectedActorRevision,q.ExpectedPlayerRevision,r.AcceptedUnixMs);
    OrdinaryPractice.OrdinaryPracticeGrantClock.RequireBandageUseDistinct(p,a,s.ActiveSkills.GetValueOrDefault(p.CharacterId),q.ExpectedPlayerRevision,q.ExpectedActorRevision);
    Require(q.Generation==p.CharacterGeneration&&q.ExpectedUseRevision==sequence++&&q.ExpectedPlayerRevision>player&&q.ExpectedActorRevision>actor&&q.ExpectedPlayerRevision<p.Revision&&q.ExpectedActorRevision<a.Revision&&
     r.AcceptedUnixMs>=time&&r.AcceptedUnixMs>=p.CreatedUtc.ToUnixTimeMilliseconds()&&r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&r.RequestSha256==Hash(q),"order");
    Require(i.InstanceId==q.InstanceId&&i.Generation==q.ItemGeneration&&items.Add(i.InstanceId)&&Owned(p,i)&&i.InstanceId<p.Inventory.NextInstanceId&&q.BagCell<p.Inventory.BagSlots.Count&&
     !p.Inventory.Items.ContainsKey(i.InstanceId)&&!p.Inventory.BagSlots.Contains(i.InstanceId)&&!p.Inventory.Equipment.Values.Contains(i.InstanceId)&&p.Inventory.StorageSlots?.Contains(i.InstanceId)!=true&&
     OrdinaryBandageDiscardPolicy.Consumed(p,i.InstanceId) is null&&p.HeadgearUse?.Consumed.InstanceId!=i.InstanceId&&!(p.NoviceHunting?.Completions.Values.Any(c=>c.Consumed.Any(x=>x.InstanceId==i.InstanceId))??false),"ownership");
    var birth=p.OrdinaryCrafting!.Receipts.Single(c=>c.Status=="completed"&&c.RecipeId==2&&c.ItemInstanceId==i.InstanceId);
    Require(r.CraftRequestId==birth.RequestId&&birth.TerminalPlayerRevision<=q.ExpectedPlayerRevision&&birth.TerminalActorRevision<=q.ExpectedActorRevision&&birth.TerminalUnixMs<=r.AcceptedUnixMs,"birth");
    Require(r.Restored==Math.Min(20,q.MaxHp-q.HpBefore)&&r.Restored>0&&r.HpAfter==q.HpBefore+r.Restored,"healing");
    bool stored=false;
    foreach(var t in p.OrdinaryStorage?.Receipts??[])
    {
     Require(t.RequestId!=r.RequestId&&t.ExpectedPlayerRevision!=q.ExpectedPlayerRevision&&t.ExpectedActorRevision!=q.ExpectedActorRevision,"storage_collision");
     if(t.InstanceId!=i.InstanceId)continue;
     Require(t.ExpectedPlayerRevision<q.ExpectedPlayerRevision&&t.ExpectedActorRevision<q.ExpectedActorRevision,"storage_after_use");stored=t.Deposit;
    }
    Require(!stored,"stored_item");
    foreach(var d in p.BandageDiscards?.Receipts??[])
     Require(d.RequestId!=r.RequestId&&d.Command.ExpectedPlayerRevision!=q.ExpectedPlayerRevision&&d.Command.ExpectedActorRevision!=q.ExpectedActorRevision,"discard_collision");
    foreach(var m in p.OrdinaryStorage?.BagMoves?.Receipts??[])
    {
     Require(m.RequestId!=r.RequestId&&m.Command.ExpectedPlayerRevision!=q.ExpectedPlayerRevision&&m.Command.ExpectedActorRevision!=q.ExpectedActorRevision,"move_collision");
     if(m.Command.SourceInstance==i.InstanceId||m.Command.TargetInstance==i.InstanceId)Require(m.Command.ExpectedPlayerRevision<q.ExpectedPlayerRevision&&m.Command.ExpectedActorRevision<q.ExpectedActorRevision,"move_after_use");
    }
    foreach(var m in p.OrdinaryStorage?.EmptyMoves?.Receipts??[])
    {
     Require(m.RequestId!=r.RequestId&&m.Command.ExpectedPlayerRevision!=q.ExpectedPlayerRevision&&m.Command.ExpectedActorRevision!=q.ExpectedActorRevision,"empty_move_collision");
     if(m.Command.SourceInstance==i.InstanceId)Require(m.Command.ExpectedPlayerRevision<q.ExpectedPlayerRevision&&m.Command.ExpectedActorRevision<q.ExpectedActorRevision,"empty_move_after_use");
    }
    if(p.Revision==q.ExpectedPlayerRevision+1)Require(p.Inventory.BagSlots[q.BagCell]==0,"current_cell");
    player=q.ExpectedPlayerRevision;actor=q.ExpectedActorRevision;time=r.AcceptedUnixMs;
   }
   OrdinaryBagMoveReplay.Validate(p);
   OrdinaryHealth.OrdinaryHealthHistory.Validate(p,a);
  }
 }
 internal static void RequireRetainedPrefix(StoredAdventurePlayer p,StoredAdventurePlayer old,long actorCut,long time)
 {
  var before=old.BandageUses;var now=p.BandageUses;
  if(before is not null)
  {
   Require(now is not null&&now.Version==before.Version&&now.Policy==before.Policy&&now.Receipts.Count>=before.Receipts.Count,"prefix");
   for(int i=0;i<before.Receipts.Count;i++)Require(Hash(now!.Receipts[i])==Hash(before.Receipts[i]),"prefix_receipt");
  }
  foreach(var r in (now?.Receipts??[]).Skip(before?.Receipts.Count??0))Require(r.Command.ExpectedPlayerRevision>=old.Revision&&r.Command.ExpectedActorRevision>=actorCut&&r.AcceptedUnixMs>=time,"prefix_cut");
 }
 private static void Require([DoesNotReturnIf(false)] bool ok,string why){if(!ok)throw new InvalidDataException("bandage_use_"+why);}
}
