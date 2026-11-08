using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.StarterStory;

// Internal trusted composition only. Caller must separately authenticate ownership
// before exposing a root; this service is NOT a connection or authorization token.
// No network route exists. Source facts can never enable acceptance or finishing.
internal sealed class GsFreshPrerequisiteReadService
{
 readonly FreshCombatQuestStore store;readonly string character,rootHash;
 internal string Identity{get;}
 internal GsFreshPrerequisiteReadService(FreshCombatQuestStore store,byte[] main,byte[] conditions)
 {
  if(!store.IsGsFreshBootstrapProfile||store.StorageSchemaVersion!=17)throw Bad("profile");
  ValidateSources(main,conditions);
  this.store=store;var s=store.Read();character=s.CharacterId;rootHash=s.AggregateSha256;RequireFresh(s);
  Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,NewGsPrerequisiteReadProtocol.Mode,Profile=FreshCombatQuestStore.GsFreshBootstrapManifestSha256,Main=StarterPendantRewardContract.MainSha256,Conditions=StarterPendantRewardContract.ConditionSha256,Authority="none-read-only-source-facts",Scope="261-265-explicit-Sex-and-TaskID-only"}))).ToLowerInvariant();
 }
 internal static void ValidateSources(byte[] main,byte[] conditions)
 {
  RequireHash(main,StarterPendantRewardContract.MainSha256);RequireHash(conditions,StarterPendantRewardContract.ConditionSha256);
  var mainRows=Table(main);var conditionRows=Table(conditions);
  foreach(var (task,refs) in new[]{(261,"296&303&822"),(262,"1"),(263,"1"),(264,"297&804&805"),(265,"297&804&806")})
   if(Row(mainRows,1,task)[5]!=refs)throw Bad("main_references");
  if(!Row(conditionRows,0,805).Skip(1).Take(2).SequenceEqual(new[]{"Sex","1"})||!Row(conditionRows,0,806).Skip(1).Take(2).SequenceEqual(new[]{"Sex","2"})||!Row(conditionRows,0,297).Skip(1).Take(3).SequenceEqual(new[]{"TaskID","263","1"})||!Row(conditionRows,0,804).Skip(1).Take(3).SequenceEqual(new[]{"TaskID","263","1"}))throw Bad("predicates");
 }
 internal byte[] Query(ReadOnlySpan<byte> bytes)
 {
  var r=NewGsPrerequisiteReadProtocol.DecodeRequest(bytes);var s=store.Read();RequireFresh(s);
  if(r.Identity!=Identity||r.CharacterId!=character||s.CharacterId!=character||r.RootSha256!=rootHash||s.AggregateSha256!=rootHash||r.RootRevision!=s.StoreRevision)throw Bad("root_binding");
  var p=s.GsStarter!;int requiredSex=r.TaskId==264?1:r.TaskId==265?2:0,requiredTask=r.TaskId is 264 or 265?263:0;
  if(requiredTask!=0)
  {
   var observed=GsTaskCompletionBitmap.Observe(requiredTask,p.Variables.ToDictionary(x=>int.Parse(x.Key,System.Globalization.CultureInfo.InvariantCulture),x=>(long)x.Value));
   if(observed.Kind!=GsTaskCompletionObservationKind.KnownIncomplete)throw Bad("not_fresh_known_incomplete");
  }
  return NewGsPrerequisiteReadProtocol.Encode(new NewGsPrerequisiteReadReply(1,NewGsPrerequisiteReadProtocol.Mode,Identity,r.RequestId,character,s.StoreRevision,rootHash,r.TaskId,"disabled",false,false,false,p.Identity.SourceSex,requiredSex,requiredSex==0||p.Identity.SourceSex==requiredSex,requiredTask,requiredTask==0?"not-evaluated":"known-incomplete"));
 }
 static void RequireFresh(CombatQuestSnapshot s)
 {if(s.StoreRevision!=0||s.GsStarter is not{Revision:0,EarnedExperience:0,ExecutionEnabled:false} p||p.Identity.CharacterId!=s.CharacterId||p.Identity.SourceSex is not(1 or 2)||p.Variables.Count!=82||p.Variables.Values.Any(v=>v!=0))throw Bad("fresh_scope");}
 static string[][] Table(byte[] b){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(b).Split('\n').Select(x=>x.TrimEnd('\r').Split('\t')).ToArray();}
 static string[] Row(string[][] rows,int key,int id){var matches=rows.Where(x=>x.Length>key&&x[key]==id.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();if(matches.Length!=1)throw Bad("row");return matches[0];}
 static void RequireHash(byte[] b,string hash){if(b is null||b.Length>1024*1024||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=hash)throw Bad("source_hash");}
 static InvalidDataException Bad(string reason)=>new("gs_fresh_prerequisite_"+reason);
}
