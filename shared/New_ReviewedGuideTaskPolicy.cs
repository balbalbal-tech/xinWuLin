using System.Collections.Immutable;
namespace Jianxia2.Shared.ConfiguredWorld;
// Reviewed six-task fresh-world contract. Historical Guide1206 type names now carry
// exactly 1206 and 1209, never arbitrary guide IDs or compatibility with old saves.
public sealed record NewReviewedGuideTask(uint QuestId,string SourceSha256,int CareerMask,uint PrerequisiteId,uint PublisherSpawnId,uint PublisherPrototypeId,uint BeforeGroupId);
public static class NewReviewedGuideTaskPolicy
{
 public const string Version="NEW-generic-TalkKillGuides1206-1209-fresh-v2-20261102";
 public static bool IsGuide(uint id)=>id is 1206 or 1209;
 public static NewReviewedGuideTask Require(uint id)=>id switch
 {
  1206=>new(1206,"7188589c3923643a31c4b1eedae0aca9ee1d7b95a29c613fda63dd17b8568df2",4,1205,13421,1003,1206100),
  1209=>new(1209,"d52ceef62f08534ed9461e85b65efb075a338b2b6ff79bdc10fe48a9bda3fced",8,1208,13422,1004,1209100),
  _=>throw new InvalidDataException("reviewed_guide_task_required")
 };
 public static bool PageIdentity(uint questId,uint groupId,uint dialogueId,int index,int count=7)
 {if(!IsGuide(questId)||count!=7||index is <0 or >6)return false;var task=Require(questId);return groupId==task.BeforeGroupId&&dialogueId==groupId+(uint)index;}
 public static ImmutableArray<uint> QuestIds=>[1204,1205,1206,1207,1208,1209];
 public static ImmutableArray<uint> GuideIds=>[1206,1209];
 // Text equality never makes a page transferable: the expected ID is taskGroup+index.
 public static string RequirePageTextSha256(uint questId,int index)
 {
  _=Require(questId);return index switch
  {
   0=>"4016757058dd689fa5ab461d1f10d783f211641af5646859a83c38da7cfb5d78",
   1=>"d9ae0912268894780c12549ef27aa377eb8e9371b654ba753ba65fb033c8a996",
   2=>"5d8a2d7ae9e7160fcc740797b433df36932df5fb4a597b3a7d6f6321755cedc1",
   3=>"05ed3c1ea6e5c96e4241c51520259f99277a587572c82961a5694af6a412c0ae",
   4=>"ec622a416c731621d1e0aa2e997888ab1dde355c41630828d3706bfee7527791",
   5=>"aaafce37b4f61c9eff5f9a1dff094e62b5b632a20db83c51e771daf2a2d91292",
   6=>"3ad6c192d78c4c450d67b6b37139a7db5d2fc265d362a4815a8c5c326e3ccc08",
   _=>throw new InvalidDataException("reviewed_guide_page_index")
  };
 }
}
