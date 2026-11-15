using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;

// Schema/prefix/health-merge layer; root caller supplies independent authority validation.
// The caller must separately certify owner, Enrollment, target/range, all foreign
// clocks, capacity and each before-HP against the merged ordinary health history.
internal static class OrdinaryLethalTrainingHistory
{
 internal enum HealthKind { Damage, Revive }
 internal sealed record HealthChange(LethalTrainingCut Cut,HealthKind Kind,int Before,int After,int Amount,string DeathId,int LifeBefore,int LifeAfter);
 private static void Require([DoesNotReturnIf(false)] bool value,string code)
 {if(!value)throw new InvalidDataException("ordinary_lethal_training_"+code);}
 private static bool Id(string? s)=>s is{Length:32}&&s.All(char.IsAsciiHexDigit);
 private static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
 private static string Digest<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
 internal static string BirthHash(LethalTrainingBirth birth)=>Digest(birth with{RequestSha256=""});
 internal static string EndHash(string encounter,LethalTrainingEnd end)=>Digest(new{Kind="lethal-end-v1",Encounter=encounter,Receipt=end with{RequestSha256=""}});
 internal static string ReviveHash(string encounter,LethalTrainingRevive revive)=>Digest(new{Kind="lethal-revive-v1",Encounter=encounter,Receipt=revive with{RequestSha256=""}});
 private static bool CutShape(LethalTrainingCut? c)=>c is{PlayerBefore:>0 and <long.MaxValue,ActorBefore:>0 and <long.MaxValue,UnixMs:>=0};
 internal static IEnumerable<LethalTrainingCut> CutsOrEmpty(StoredLethalTraining? h)=>h is null?Array.Empty<LethalTrainingCut>():Cuts(h);
 internal static IEnumerable<LethalTrainingCut> Cuts(StoredLethalTraining h)
 {
  yield return h.Birth.Cut;
  foreach(var hit in h.Hits)yield return hit.Cut;
  if(h.End is{} end)yield return end.Cut;
  if(h.Revive is{} revive)yield return revive.Cut;
 }
 internal static void ValidateStructure(StoredLethalTraining h)
 {
  Require(h is not null&&h.Version==1&&h.Policy=="new-ordinary-lethal-training-v1"&&h.Birth is not null&&h.Hits is{Count:<=20},"shape");
  var b=h.Birth;
  Require(Id(b.EncounterId)&&Id(b.RequestId)&&Hash(b.EnrollmentSha256)&&b.Target is not null&&b.LifeBefore==1&&b.HpBefore is>=1 and<=100&&CutShape(b.Cut),"birth");
  Require(Hash(b.RequestSha256)&&b.RequestSha256==BirthHash(b),"birth_hash");
  long player=b.Cut.PlayerBefore,actor=b.Cut.ActorBefore,time=b.Cut.UnixMs;string death="";
  for(int i=0;i<h.Hits.Count;i++)
  {
   var hit=h.Hits[i];
   Require(hit is not null&&death==""&&hit.Ordinal==i+1&&hit.LifeSequence==1&&CutShape(hit.Cut)&&
    hit.Cut.PlayerBefore>player&&hit.Cut.ActorBefore>actor&&hit.Cut.UnixMs>=time&&hit.Cut.UnixMs-time>=2000&&
    hit.CombatRevisionBefore>0&&hit.TargetRevision>0&&hit.PlayerPosition.Map==100&&hit.TargetPosition.Map==100,"hit_cut");
   Require(OrdinaryLethalTrainingPlan.TryHit(hit.HpBefore,1,i,false,out var plan)&&hit.HpAfter==plan.HpAfter&&hit.Damage==plan.Damage&&
    (plan.CreatesDeath?Id(hit.DeathId):hit.DeathId==""),"hit_hp");
   death=hit.DeathId;player=hit.Cut.PlayerBefore;actor=hit.Cut.ActorBefore;time=hit.Cut.UnixMs;
  }
  Require(h.End is null||h.Revive is null,"one_terminal");
  if(h.End is{} e)
  {
   Require(death==""&&Id(e.RequestId)&&e.RequestId!=b.RequestId&&e.LifeSequence==1&&e.HpAtEnd is>=1 and<=100&&CutShape(e.Cut)&&
    e.Cut.PlayerBefore>player&&e.Cut.ActorBefore>actor&&e.Cut.UnixMs>=time&&e.RequestSha256==EndHash(b.EncounterId,e),"end");
  }
  if(h.Revive is{} r)
  {
   Require(Id(r.RequestId)&&r.RequestId!=b.RequestId&&CutShape(r.Cut)&&r.Cut.PlayerBefore>player&&r.Cut.ActorBefore>actor&&r.Cut.UnixMs>=time&&
    OrdinaryLethalTrainingPlan.TryRevive(r.HpBefore,r.LifeBefore,death!="",false,death,r.DeathId,out var plan)&&
    r.LifeAfter==plan.LifeAfter&&r.HpAfter==plan.HpAfter&&r.RequestSha256==ReviveHash(b.EncounterId,r),"revive");
  }
 }
 // Events feed the single merged replay. Do not call full History validation from
 // HpAt: that would recurse. Structure has no HpAt/foreign-family dependencies.
 internal static IEnumerable<HealthChange> HealthChanges(StoredLethalTraining h)
 {
  ValidateStructure(h);
  foreach(var hit in h.Hits)yield return new(hit.Cut,HealthKind.Damage,hit.HpBefore,hit.HpAfter,hit.Damage,hit.DeathId,1,1);
  if(h.Revive is{} r)yield return new(r.Cut,HealthKind.Revive,0,1,1,r.DeathId,1,2);
 }
 internal static int ApplyHealthChange(HealthChange change,int authenticatedBefore)
 {
  Require(change.Before==authenticatedBefore,"health_preimage");
  if(change.Kind==HealthKind.Damage)
   Require(authenticatedBefore is>=1 and<=100&&change.Amount==Math.Min(5,authenticatedBefore)&&change.After==authenticatedBefore-change.Amount&&
    change.LifeBefore==1&&change.LifeAfter==1&&(change.After==0?Id(change.DeathId):change.DeathId==""),"damage");
  else Require(change.Kind==HealthKind.Revive&&authenticatedBefore==0&&change.After==1&&change.Amount==1&&change.LifeBefore==1&&change.LifeAfter==2&&Id(change.DeathId),"resurrection");
  return change.After;
 }
 // Called only AFTER the complete health stream has been merged. The callback
 // must include this family's changes; it must not re-enter this validation.
 internal static void RequireHealthCuts(StoredLethalTraining h,Func<long,int> mergedHpAt,long playerRevision,long actorRevision)
 {
  ValidateStructure(h);
  foreach(var c in Cuts(h))Require(c.PlayerBefore<playerRevision&&c.ActorBefore<actorRevision,"root_cut");
  Require(mergedHpAt(h.Birth.Cut.PlayerBefore)==h.Birth.HpBefore,"admission_hp");
  foreach(var hit in h.Hits)
   Require(mergedHpAt(hit.Cut.PlayerBefore)==hit.HpBefore&&mergedHpAt(checked(hit.Cut.PlayerBefore+1))==hit.HpAfter,"hit_hp_cut");
  if(h.End is{} end)Require(mergedHpAt(end.Cut.PlayerBefore)==end.HpAtEnd,"end_hp_cut");
  if(h.Revive is{} revive)Require(mergedHpAt(revive.Cut.PlayerBefore)==0&&mergedHpAt(checked(revive.Cut.PlayerBefore+1))==1,"revive_hp_cut");
 }
 internal static void RequireRetained(StoredLethalTraining current,StoredLethalTraining? prefix,long playerCut,long actorCut,long unixMs)
 {
  ValidateStructure(current);
  if(prefix is not null)
  {
   ValidateStructure(prefix);
   Require(current.Birth==prefix.Birth&&current.Hits.Count>=prefix.Hits.Count&&current.Hits.Take(prefix.Hits.Count).SequenceEqual(prefix.Hits)&&
    (prefix.End is null||current.End==prefix.End)&&(prefix.Revive is null||current.Revive==prefix.Revive),"retained");
   foreach(var c in Cuts(prefix))Require(c.PlayerBefore<playerCut&&c.ActorBefore<actorCut&&c.UnixMs<=unixMs,"prefix_cut");
  }
  LethalTrainingCut[] old=prefix is null?[]:Cuts(prefix).ToArray();
  foreach(var c in Cuts(current).Where(c=>!old.Contains(c)))Require(c.PlayerBefore>=playerCut&&c.ActorBefore>=actorCut&&c.UnixMs>=unixMs,"appended_cut");
 }
}
