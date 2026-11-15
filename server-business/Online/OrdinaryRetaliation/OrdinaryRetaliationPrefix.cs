using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

// Retained-history comparison only; does not replace independent root/target/HP validation.
internal static class OrdinaryRetaliationPrefix
{
 private static void Require(bool condition,string why)
 {if(!condition)throw new InvalidDataException("ordinary_retaliation_prefix_"+why);}
 private static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json)));
 internal static IEnumerable<RetaliationCut> Cuts(StoredOrdinaryRetaliation? history)
 {
  foreach(var session in history?.Sessions??[])
  {yield return session.Birth.Cut;foreach(var hit in session.Hits)yield return hit.Cut;if(session.Close is{} close)yield return close.Cut;}
 }
 internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer before,long actorCut,long time)
 {
  var old=before.Retaliation;var now=current.Retaliation;
  if(now is null){Require(old is null,"removed");return;}
  OrdinaryRetaliationStructure.ValidateStructure(now);
  if(old is not null)OrdinaryRetaliationStructure.ValidateStructure(old);
  Require(before.CharacterId==current.CharacterId&&before.CharacterGeneration==current.CharacterGeneration&&before.PolicySha256==current.PolicySha256,"owner");
  Require(actorCut>0&&before.Revision>0&&time>=0,"cut");
  void Appended(RetaliationCut cut)
  {Require(cut.PlayerBefore>=before.Revision&&cut.ActorBefore>=actorCut&&cut.UnixMs>=time,"appended_before_cut");}
  int count=old?.Sessions.Count??0;
  Require(now.Sessions.Count>=count,"session_count");
  if(old is not null)Require(now.Version==old.Version&&now.PolicyId==old.PolicyId,"policy");
  for(int i=0;i<count;i++)
  {
   var prior=old!.Sessions[i];var retained=now.Sessions[i];
   Require(Hash(retained.Birth)==Hash(prior.Birth)&&retained.Hits.Count>=prior.Hits.Count,"birth_or_count");
   foreach(var cut in Cuts(new(){Sessions=[prior]}))
    Require(cut.PlayerBefore<before.Revision&&cut.ActorBefore<actorCut&&cut.UnixMs<=time,"old_future");
   for(int h=0;h<prior.Hits.Count;h++)Require(Hash(retained.Hits[h])==Hash(prior.Hits[h]),"hit_changed");
   foreach(var hit in retained.Hits.Skip(prior.Hits.Count))Appended(hit.Cut);
   if(prior.Close is{} oldClose)Require(retained.Close is not null&&Hash(retained.Close)==Hash(oldClose),"close_changed");
   else if(retained.Close is{} close)Appended(close.Cut);
  }
  foreach(var session in now.Sessions.Skip(count))
  {Appended(session.Birth.Cut);foreach(var hit in session.Hits)Appended(hit.Cut);if(session.Close is{} close)Appended(close.Cut);}
 }
}
