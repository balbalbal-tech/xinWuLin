using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Default1267CandidateChecks;
// Static-prepared harness API. Inputs must be source-compiled by the future bounded
// runner. This method neither invents level3 nor writes completion into a snapshot.
public static class CoreChecks
{
 static void Check(bool ok,string code){if(!ok)throw new InvalidOperationException(code);}
 static void Reject(Action action){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException or System.Text.Json.JsonException){return;}throw new Exception("expected_reject");}
 public static void FreshAndForeign(string absentDirectory,PinnedPolicy policy,All31Registry registry,G.Deployment normal,G.Deployment reviewed,QuestWorldPosition sourceStart)
 {
  var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("同根任务核验",1);
  byte[] saved;
  using(var s=FreshCombatQuestStore.CreateDefault1267Fresh(absentDirectory,policy,sourceStart,registry,normal,reviewed,creation))
  {
   var r=s.Read();Check(s.IsDefault1267Profile&&s.IsTrainingDamageProfile,"fresh_profile");
   Check(r.DerivedLevel==1&&r.TotalExperience==0&&r.Equipment is not null&&r.MultiEquipment is null&&r.ReviewedGuides1267 is{Version:1,Revision:0},"real_level1_empty_partition");
   saved=s.ReadCommittedBytes();
  }
  Reject(()=>{using var x=FreshCombatQuestStore.CreateDefault1267Fresh(absentDirectory,policy,sourceStart,registry,normal,reviewed,creation);});
  Reject(()=>{using var x=FreshCombatQuestStore.OpenTrainingDamageGeneric(absentDirectory,policy,registry,normal,creation);});
  Reject(()=>{using var x=FreshCombatQuestStore.OpenCombinedGuideRebinding(absentDirectory,policy,registry,normal,reviewed,creation);});
  using var cold=FreshCombatQuestStore.OpenDefault1267Fresh(absentDirectory,policy,registry,normal,reviewed,creation);cold.VerifyHistoryBytes();Check(cold.ReadCommittedBytes().SequenceEqual(saved),"cold_exact_root_no_migration");
 }
 public static void ProtocolChecks()
 {
  string h=new('a',64);var n=new NewDefault1267Negotiation(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,h,h,"server-character",1,1);
  var r=new NewDefault1267Request(1,NewDefault1267Protocol.Mode,1267,h,h,"server-character",1,1,1,0,h,"Inspect",100013548,"",-1);
  Check(NewDefault1267Protocol.RequestShape(r,n),"wire_valid_scope");
  foreach(var bad in new[]{r with{QuestId=1268},r with{Mode="NEW-rebind18"},r with{CharacterId="other"},r with{ConnectionGeneration=2},r with{MapEpoch=2},r with{RootSha256=""},r with{Operation="Visit"}})Check(!NewDefault1267Protocol.RequestShape(bad,n),"wire_foreign_rejected");
  Check(!NewDefault1267Protocol.RequestShape(r,n with{Schema=18}),"18_negotiation_rejected");
  var json=System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(r,new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));Check(NewDefault1267Protocol.Decode(json,n)==r,"wire_decode");
  string text=System.Text.Encoding.UTF8.GetString(json);Reject(()=>NewDefault1267Protocol.Decode(System.Text.Encoding.UTF8.GetBytes(text[..^1]+",\"credential\":\"foreign18\"}"),n));
 }
 // Called only after real source acceptance/arrival and a current server contact.
 // Tests the actual durable Store's atomic submit; no standalone fake reward model.
 public static void SubmitOnce(FreshCombatQuestStore store,AggregateLease owner,G.ContactEvidence actualVerifierCapability)
 {
  var before=store.Read();Check(store.IsDefault1267Profile&&before.ReviewedGuides1267 is{Revision:3},"real_ready_root_required");
  var expectedQuest=before.ReviewedGuides1267!.Transactions.Last().Transaction.After.Quests.Single();Check(expectedQuest.QuestId==1267&&expectedQuest.Phase==G.QuestPhase.Ready,"ready1267");
  var result=store.ConfirmReviewedGuide1267(owner,before,actualVerifierCapability);Check(result.Status=="Applied","submit_durable_applied");
  var after=store.Read();Check(after.StoreRevision==before.StoreRevision+1&&after.TotalExperience==checked(before.TotalExperience+650),"one_root_one_reward");
  var receipt=store.ReadReviewedGuide1267Submit(owner,after,expectedQuest.InstanceId);Check(receipt is not null,"durable_receipt");
  Reject(()=>store.ConfirmReviewedGuide1267(owner,before,actualVerifierCapability));Check(store.Read().AggregateSha256==after.AggregateSha256,"stale_submit_no_second_reward");
  Reject(()=>store.PrepareReviewedGuide1268(owner,after));Check(store.Read().AggregateSha256==after.AggregateSha256,"1268_closed");
 }
}
