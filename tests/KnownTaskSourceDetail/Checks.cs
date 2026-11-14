using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
static class Checks
{
 static void Main(string[] args)
 {
  byte[] bytes=File.ReadAllBytes(args[0]);using var d=JsonDocument.Parse(bytes);
  var anchor=new Contact(100013154,13154,1001,1,"e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17","少林方丈玄慈",-23.374500274658203,0,-28.06679916381836,180);
  var binding=new NewTalkFamilyBindingInput{NpcJson=bytes,Definitions=new[]{new Definition(1204,"4e36767a93789c4d8ee8530bb8699b30223c6f67e74d1a50fac28a60e0359f35",anchor,4,1,0,"不平静的江湖"),new Definition(1207,"2ea719e5a755cc1f1c5e858fd5b70cbab9cd94c6e0b11c892d9b8a522a98064c",anchor,8,1,0,"不平静的江湖")}};
  foreach(int career in new[]{1,2,3})
  {
   var first=NewFirstTaskSource.Read(binding,career)??throw new Exception("first");
   var second=NewFirstTaskSource.ReadKnownNext(binding,first)??throw new Exception("second");
   var third=NewFirstTaskSource.ReadKnownNext(binding,second)??throw new Exception("third");
   foreach(var row in new[]{first,second,third})if(!row.ObjectiveAndRewards.Contains("isExtra=false")||!row.ObjectiveAndRewards.Contains("chance=0")||!row.ObjectiveAndRewards.Contains("不是本次可领取承诺"))throw new Exception("source_details");
   if(!first.ObjectiveAndRewards.Contains("来源值 70")||!second.ObjectiveAndRewards.Contains("来源值 200")||!third.ObjectiveAndRewards.Contains("来源值 650")||!third.ObjectiveAndRewards.Contains("NEW 地点确认替代"))throw new Exception("source_reward_values");
   if(second.PreviousQuestId!=first.QuestId||third.PreviousQuestId!=second.QuestId||second.CareerMask!=(1u<<career)||third.MinimumLevel!=1||NewFirstTaskSource.ReadKnownNext(binding,third)!=null)throw new Exception("finite_chain");
   if(NewFirstTaskSource.ReadKnownNext(binding,first with{Career=4})!=null)throw new Exception("career_mismatch");
  }
  // Fixed source row modification is not accepted as a new source relation.
  var altered=System.Text.Encoding.UTF8.GetString(bytes).Replace("\"questReqMinLv\":1","\"questReqMinLv\":2");
  if(altered==System.Text.Encoding.UTF8.GetString(bytes))throw new Exception("fixture_not_changed");
  var firstOne=NewFirstTaskSource.Read(binding,1)!;binding.NpcJson=System.Text.Encoding.UTF8.GetBytes(altered);
  if(NewFirstTaskSource.ReadKnownNext(binding,firstOne)!=null)throw new Exception("modified_source");
  Console.WriteLine("Three fixed chains, chain tails, career and modified-source rejection checked; no game runtime.");
 }
}
