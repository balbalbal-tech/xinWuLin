using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewNpcQuestStatusClientState npcStatusClient=new();
 private long npcStatusViewGeneration;
 private void CloseNpcStatus(){npcStatusClient.Close();npcStatusViewGeneration++;}
 private void RequestNpcStatus(NewConfiguredNpcReadResult menu)
 {
  var request=npcStatusClient.Begin(++npcStatusViewGeneration,menu);
  if(request is not null)_=connection.SendAsync(NewNpcQuestStatusProtocol.Request,request);
 }
 private void AcceptNpcStatus(NewNpcQuestStatusReply reply)
 {
  if(position is null||npcSource is null||!npcView.IsOpen||npcClient.Pending is not null||
     !roster.Any(a=>a.Alive&&a.Generation==reply.Generation&&a.Entity.EntityId==reply.Entity&&a.Entity.SourceId==reply.Spawn&&a.Entity.PrototypeId==reply.Prototype&&a.Entity.ClientMapId==reply.Map&&a.Entity.SourceRecordSha256==reply.RowSha)||
     !npcStatusClient.Accept(reply,npcStatusViewGeneration,guideServerGeneration,position,npcClient.Menu,npcSource))return;
  string Label(NewNpcQuestStatusRow row)=>row.QuestId==0?row.Role=="service"?"服务资料":"静态绑定":$"任务 {row.QuestId}（{(row.Role=="publisher"?"源发布者":"源核验者")}）";
  var reasons=$"服务器只读观察 · 存档版本 {reply.StoreRevision}；此处不表示当前可接/可交付。\n"+string.Join("\n",reply.DerivedRows.Select(row=>Label(row)+"："+row.Reason));
  ShowNpcStatus(npcClient.Menu!,reasons);
 }
 private bool ShowNpcStatus(NewConfiguredNpcReadResult menu,string? reasons)
 {
  try{npcView.Show(menu,ReadNpc,position?.ClientMapId==1&&options?.QuestPolicy is not null,position?.ClientMapId==1&&AnyCombat,position?.ClientMapId==1&&options?.GuideEnabled==true,reasons,position?.ClientMapId==1&&options?.GenericTalkEnabled==true,DefaultGenericInspectionIds,CreateNpcTestEntries(menu));return true;}
  catch(Jianxia2.Client.UI.NewConfiguredNpcReadAssetException error)
  {
   // All three redraw paths retain the published local-art-failure boundary, never disconnect the world.
   CloseReadOnlyNpc();status.Text="NPC界面资源未就绪（世界连接保留；修复资源后可重试）："+error.Message;return false;
  }
 }
}
