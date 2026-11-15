using System.Diagnostics.CodeAnalysis;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

// Structural checks only. NOT authority, HP replay, prefix or commit validation.
// No root callback: activation requires every integration gate in CONTRACT.
internal static class OrdinaryRetaliationStructure
{
 internal const int IntervalMs=2000,Range=160,MaximumDamage=5,MaximumHits=16,MaximumSessions=4;
 private static void Require([DoesNotReturnIf(false)] bool yes){if(!yes)throw new InvalidDataException("ordinary_retaliation_structure");}
 private static bool Hex(string? value,int size)=>value is not null&&value.Length==size&&value.All(char.IsAsciiHexDigit);
 private static bool Nonce(string? value)=>value is {Length:>=1 and<=128}&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_');
 private static void Cut(RetaliationCut? c)
 {Require(c is not null&&c.PlayerBefore>0&&c.PlayerBefore<long.MaxValue&&c.ActorBefore>0&&c.ActorBefore<long.MaxValue&&c.UnixMs>=0&&c.UnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds());}
 private static void After(RetaliationCut next,RetaliationCut previous)
 {Cut(next);Require(next.PlayerBefore>previous.PlayerBefore&&next.ActorBefore>previous.ActorBefore&&next.UnixMs>=previous.UnixMs);}
 internal static void ValidateStructure(StoredOrdinaryRetaliation history)
 {
  Require(history is not null&&history.Version==1&&history.PolicyId=="new-ordinary-practice-retaliation-v1"&&history.Sessions is{Count:>=1 and<=MaximumSessions});
  HashSet<string> ids=new(StringComparer.Ordinal),requests=new(StringComparer.Ordinal);
  HashSet<int> rounds=[]; RetaliationCut? preceding=null;
  foreach(var s in history.Sessions)
  {
   Require(s is not null&&s.Birth is not null&&s.Hits is{Count:<=MaximumHits});var b=s.Birth;
   Require(Hex(b.SessionId,32)&&ids.Add(b.SessionId)&&Nonce(b.RequestId)&&requests.Add(b.RequestId)&&Hex(b.RequestSha256,64)&&b.Target is not null&&b.HpAtAdmission is>=1 and<=100);
   Require(b.Target.RoundGeneration>=2&&rounds.Add(b.Target.RoundGeneration));
   Cut(b.Cut);if(preceding is not null)After(b.Cut,preceding);
   var prior=b.Cut;int ordinal=0;
   foreach(var hit in s.Hits)
   {
    Require(hit is not null&&hit.Ordinal==++ordinal&&hit.TargetRevision>0&&hit.CombatRevisionBefore>0);After(hit.Cut,prior);
    Require(hit.Cut.UnixMs-prior.UnixMs>=IntervalMs&&hit.PlayerPosition.Map==100&&hit.TargetPosition.Map==100&&hit.HpBefore is>=2 and<=100&&hit.Damage==Math.Min(MaximumDamage,hit.HpBefore-1)&&hit.HpAfter==hit.HpBefore-hit.Damage);
    prior=hit.Cut;
   }
   if(s.Close is{} close)
   {Require(Nonce(close.RequestId)&&requests.Add(close.RequestId)&&Hex(close.RequestSha256,64));After(close.Cut,prior);preceding=close.Cut;}
   else {Require(ReferenceEquals(s,history.Sessions[^1]));preceding=prior;}
  }
 }
 // Open/exhausted sessions retain one close command. Pause/disconnect cannot release it.
 internal static int ReservedCommands(StoredOrdinaryRetaliation? history)
 {if(history is null)return 0;ValidateStructure(history);return history.Sessions.Where(s=>s.Close is null).Sum(s=>MaximumHits-s.Hits.Count+1);}
}
