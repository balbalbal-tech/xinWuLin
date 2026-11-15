using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterTraining;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinarySparring;

internal static class OrdinarySparringPolicy
{
 internal const int HitReserveBytes=8192;
 internal static int RemainingCommands(StoredAdventurePlayer p)=>p.Sect==0&&p.Route==0&&p.OrdinarySparring is{} h?5-h.Hits.Count:0;
 internal static long ReserveBytes(OnlineState state)=>state.AdventurePlayers.Values.Sum(p=>(long)RemainingCommands(p)*HitReserveBytes);
 internal static long ActorReserveBytes(OnlineState state)=>state.AdventurePlayers.Values.Sum(p=>(long)RemainingCommands(p));
 internal static string Hash<T>(T value)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(value,BusinessStore.Json));
 private static void Require([DoesNotReturnIf(false)] bool ok,string code){if(!ok)throw new InvalidDataException("ordinary_sparring_"+code);}
 internal static string IntentHash(ushort op,OrdinarySparringRequest q)=>Hash(new{Op=op,Intent=q with{RequestId=""}});
 internal static bool Id(string? id)=>id is{Length:32}&&id.All(char.IsAsciiHexDigit);
 internal static bool RequestValid(OrdinarySparringRequest q)=>q is not null&&q.Version==1&&Id(q.RequestId)&&q.Generation>0&&Id(q.MovementSession)&&q.ExpectedActorRevision>0&&q.ExpectedPlayerRevision>0&&q.PositionRevision==q.ExpectedPlayerRevision&&q.ExpectedHitCount is>=0 and<=5;
 internal static AdventurePosition TargetPosition=>StarterTrainingPolicy.Position(3);
 internal static IEnumerable<(long Player,long Actor,long Time)> Changes(StoredAdventurePlayer p)
 {
  if(p.OrdinarySparring is not{} h)yield break;
  var e=h.Enrollment;yield return(checked(e.PlayerRevisionBefore+1),checked(e.ActorRevisionBefore+1),e.AcceptedUnixMs);
  foreach(var x in h.Hits)yield return(checked(x.PlayerRevisionBefore+1),checked(x.ActorRevisionBefore+1),x.AcceptedUnixMs);
 }
 internal static IEnumerable<long> Times(StoredAdventurePlayer p)=>Changes(p).Select(x=>x.Time);
 // Sole new health producer. Birth, not arbitrary current HP, is the replay anchor.
 internal static int HpAt(StoredAdventurePlayer p,long playerCut)
 {
  Require(playerCut>=1&&playerCut<=p.Revision,"health_cut_range");
  int hp=AdventureInitialPolicy.InitialHp;
  foreach(var h in p.OrdinarySparring?.Hits??[])
   if(h.PlayerRevisionBefore<playerCut){Require(h.PlayerHpBefore==hp,"health_chain");hp=h.PlayerHpAfter;}
  return hp;
 }
 internal static void Validate(OnlineState state)
 {
  foreach(var(id,p)in state.AdventurePlayers)
  {
   if(p.OrdinarySparring is null)continue;
   Require(state.Gameplay.Actors.TryGetValue(id,out var a)&&Ordinary36UpgradePolicy.OwnerDomain(state,id)&&
    state.CombatTestWorld?.Players.ContainsKey(id)!=true&&AdventureInitialPolicy.ProfileValid(p),"owner");
   var births=state.AdventureCreations.Values.Where(x=>x.CharacterId==id).ToArray();
   Require(births.Length==1&&births[0].Account==state.Characters[id].Account&&births[0].CharacterGeneration==p.CharacterGeneration&&births[0].CreatedUtc==p.CreatedUtc&&
    p.OrdinarySparring.Enrollment.CreationSha256==Hash(births[0]),"creation_receipt");
   ValidateHistory(p,a!,state.ActiveSkills.GetValueOrDefault(id));
  }
 }
 internal static void ValidateHistory(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? owner)
 {
  var h=p.OrdinarySparring; if(h is null)return;
  Require(h.Version==1&&h.PolicyId==OrdinarySparringContract.Policy&&h.Enrollment is not null&&h.Hits is{Count:<=5},"schema");
  var e=h.Enrollment;var q=e.Intent;
  Require(e.CharacterId==p.CharacterId&&e.Generation==p.CharacterGeneration&&a.Generation==e.Generation&&AdventureInitialPolicy.HashValid(e.CreationSha256)&&Id(e.EncounterId)&&
   e.Sect==0&&e.Route==0&&e.Hp==AdventureInitialPolicy.InitialHp&&e.MaxHp==AdventureInitialPolicy.InitialHp&&p.MaxHp==e.MaxHp&&
   p.StarterTraining?.Completion is{} completion&&e.TrainingCompletionRevision==completion.PlayerRevision&&e.TrainingCompletionRevision<=e.PlayerRevisionBefore&&
   p.StarterTraining.TriggerCompleted&&p.StarterTraining.KillCount==3&&p.StarterTraining.Hits.All(x=>x.UnixMs<=e.AcceptedUnixMs),"birth_and_273");
  Require(q is not null&&q.RequestId==""&&RequestValid(q with{RequestId=e.RequestId})&&q.Generation==e.Generation&&q.EncounterId==""&&q.ExpectedHitCount==0&&
   e.RequestSha256==IntentHash(OrdinarySparringOp.Begin,q)&&q.ExpectedActorRevision==e.ActorRevisionBefore&&q.ExpectedPlayerRevision==e.PlayerRevisionBefore,"begin_intent");
  Require(AdventureInitialPolicy.PositionDomain(e.Position)&&AdventureNavigation.Distance(AdventureNavigation.Project(e.Position),CityTour.CityTourContacts.Npcs.Single(n=>n.Key=="martial-teacher").Position)<=AdventureNavigation.InteractionRadius,"begin_contact");
  Cut(p,a,owner,e.ActorRevisionBefore,e.PlayerRevisionBefore,e.AcceptedUnixMs);
  var ids=new HashSet<string>(StringComparer.Ordinal){e.RequestId};long ac=e.ActorRevisionBefore,pc=e.PlayerRevisionBefore,time=e.AcceptedUnixMs;int target=50,hp=100;
  for(int i=0;i<h.Hits.Count;i++)
  {
   var x=h.Hits[i];q=x.Intent;
   Require(x.Sequence==i+1&&x.EncounterId==e.EncounterId&&Id(x.RequestId)&&ids.Add(x.RequestId)&&q is not null&&q.RequestId==""&&RequestValid(q with{RequestId=x.RequestId})&&
    q.Generation==e.Generation&&q.EncounterId==e.EncounterId&&q.ExpectedHitCount==i&&x.RequestSha256==IntentHash(OrdinarySparringOp.Attack,q)&&q.ExpectedActorRevision==x.ActorRevisionBefore&&q.ExpectedPlayerRevision==x.PlayerRevisionBefore,"hit_intent");
   Require(x.ActorRevisionBefore>ac&&x.PlayerRevisionBefore>pc&&x.AcceptedUnixMs>=time&&(i==0||x.AcceptedUnixMs-time>=OrdinarySparringContract.CooldownMs)&&
    AdventureInitialPolicy.PositionDomain(x.Position)&&x.Position.Map==TargetPosition.Map&&AdventureNavigation.Distance(AdventureNavigation.Project(x.Position),AdventureNavigation.Project(TargetPosition))<=OrdinarySparringContract.AttackRange,"hit_order_range");
   int after=target-Math.Min(10,target);int counter=after>0?Math.Min(5,hp-1):0;
   Require(target>0&&x.TargetHpBefore==target&&x.TargetHpAfter==after&&x.PlayerHpBefore==hp&&x.CounterDamage==counter&&x.PlayerHpAfter==hp-counter&&x.PlayerHpAfter>=1,"hit_reaction");
   Cut(p,a,owner,x.ActorRevisionBefore,x.PlayerRevisionBefore,x.AcceptedUnixMs);
   target=after;hp=x.PlayerHpAfter;ac=x.ActorRevisionBefore;pc=x.PlayerRevisionBefore;time=x.AcceptedUnixMs;
  }
  Require(p.Hp==hp&&p.Hp==HpAt(p,p.Revision),"current_health");
  int remaining=RemainingCommands(p);Require(p.Revision<=AdventureInitialPolicy.MaximumRevision-remaining&&a.Revision<=long.MaxValue-remaining,"reserved_revisions");
  foreach(var lesson in new[]{owner?.OrdinaryTraining,owner?.SecondLesson?.Receipt}.OfType<StoredOrdinaryCombatLesson>())
   Require(lesson.HpAtLearning==HpAt(p,lesson.ExpectedPlayerRevision),"lesson_health_cut");
 }
 private static void Cut(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? owner,long actorCut,long playerCut,long time)
 {
  OrdinaryPractice.OrdinaryPracticeGrantClock.RequireSparringDistinct(p,a,owner,playerCut,actorCut);
  Require(actorCut>0&&actorCut<a.Revision&&playerCut>0&&playerCut<p.Revision&&time>=p.CreatedUtc.ToUnixTimeMilliseconds()&&time<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"operation_cut");
  // Historical enrollment/action domain, never a permanent current-Sect restriction.
  if(p.OrdinaryProgression is{} faction)Require(playerCut<faction.ExpectedPlayerRevision&&actorCut<faction.ExpectedActorRevision&&time<=faction.AcceptedUnixMs,"before_faction");
  if(owner?.Whole is{} w)
   foreach(var c in w.Casts)
    if(c.Intent.PositionRevision<=playerCut)Require(c.Status=="completed"&&c.CompletedMs<=time&&c.Events.All(x=>x.ServerTimeMs<=time),"prior_cast_terminal");
    else Require(c.AcceptedMs>=time,"later_cast_time");
  void Order(long otherActor,long otherPlayer,long otherTime)
  {Require(otherPlayer<playerCut?otherActor<actorCut&&otherTime<=time:otherPlayer>playerCut&&otherActor>actorCut&&otherTime>=time,"activity_cut_order");}
  foreach(var g in p.OrdinaryGrowth?.Receipts??[])
  {Order(g.ExpectedActorRevision,g.ExpectedPlayerRevision,g.AcceptedUnixMs);if(g.Timer.Completed)Order(g.Timer.CompletedActorRevision-1,g.Timer.CompletedPlayerRevision-1,g.Timer.CompletedUnixMs);}
  foreach(var c in p.OrdinaryCrafting?.Receipts??[])
  {Order(c.ExpectedActorRevision,c.ExpectedPlayerRevision,c.StartedUnixMs);if(c.Status!="pending")Order(c.TerminalActorRevision-1,c.TerminalPlayerRevision-1,c.TerminalUnixMs);}
  foreach(var r in p.OrdinaryCrafting?.RestReceipts??[])
  {Order(r.Start.ActorRevision,r.Start.PlayerRevision,r.StartedUtcMs);if(r.Status!="pending")Order(r.TerminalActorRevision-1,r.TerminalPlayerRevision-1,r.TerminalUtcMs);}
  foreach(var lesson in new[]{owner?.OrdinaryTraining,owner?.SecondLesson?.Receipt}.OfType<StoredOrdinaryCombatLesson>())
   Order(lesson.ExpectedActorRevision,lesson.ExpectedPlayerRevision,lesson.LearnedUnixMs);
  foreach(var g in p.OrdinaryGrowth?.Receipts??[])
   if(g.ExpectedPlayerRevision<playerCut)Require(g.Timer.Completed&&g.Timer.CompletedPlayerRevision<=playerCut&&g.Timer.CompletedActorRevision<=actorCut&&g.Timer.CompletedUnixMs<=time,"growth_idle_cut");
  foreach(var c in p.OrdinaryCrafting?.Receipts??[])
   if(c.ExpectedPlayerRevision<playerCut)Require(c.Status!="pending"&&c.TerminalPlayerRevision<=playerCut&&c.TerminalActorRevision<=actorCut&&c.TerminalUnixMs<=time,"craft_idle_cut");
  foreach(var r in p.OrdinaryCrafting?.RestReceipts??[])
   if(r.Start.PlayerRevision<playerCut)Require(r.Status!="pending"&&r.TerminalPlayerRevision<=playerCut&&r.TerminalActorRevision<=actorCut&&r.TerminalUtcMs<=time,"rest_idle_cut");
 }
 internal static void RequireRetainedPrefix(StoredAdventurePlayer p,StoredAdventurePlayer before,long actorCut,long time)
 {
  var old=before.OrdinarySparring;var current=p.OrdinarySparring;
  if(current is null){Require(old is null&&p.Hp==before.Hp&&p.MaxHp==before.MaxHp,"prefix_without_health_events");return;}
  Require(before.Hp==HpAt(p,before.Revision)&&before.MaxHp==p.MaxHp,"prefix_health");
  int count=0;
  if(old is not null)
  {
   Require(current.Version==old.Version&&current.PolicyId==old.PolicyId&&Hash(current.Enrollment)==Hash(old.Enrollment)&&current.Hits.Count>=old.Hits.Count,"prefix_identity");
   for(int i=0;i<old.Hits.Count;i++)Require(Hash(current.Hits[i])==Hash(old.Hits[i]),"prefix_hit");
   count=old.Hits.Count;
  }
  else Require(current.Enrollment.PlayerRevisionBefore>=before.Revision&&current.Enrollment.ActorRevisionBefore>=actorCut&&current.Enrollment.AcceptedUnixMs>=time,"enrollment_after_prefix");
  foreach(var x in current.Hits.Skip(count))Require(x.PlayerRevisionBefore>=before.Revision&&x.ActorRevisionBefore>=actorCut&&x.AcceptedUnixMs>=time,"hit_after_prefix");
 }
}
