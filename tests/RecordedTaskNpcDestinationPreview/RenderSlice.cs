using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
public partial class NewRecordedQuestJournalView:Control
{
 static string DisplayDurationText(double seconds)
 {
  if(!double.IsFinite(seconds)||seconds<0)return "";
  double amount=Math.Floor(seconds<60?seconds:seconds/60);
  return "本次显示已持续 "+amount.ToString("0",System.Globalization.CultureInfo.InvariantCulture)+(seconds<60?" 秒":" 分钟")+"；非实时状态。\n";
 }
 void RenderDetail(string status)
 {
  if(source is null)return;var item=shown?.Rows.SingleOrDefault(x=>x.QuestId==selected);
  bool changedTask=detailQuest!=item?.QuestId;detailQuest=item?.QuestId;
  // The retained row's authored selection marker starts active. Match it to
  // the same selected task that supplies the details, including after refresh.
  foreach(var entry in selectionMarkers)entry.Marker.Visible=entry.QuestId==selected;
  bool navigable=shown is not null&&item is not null&&canNavigate(shown,item);if(destination is not null)destination.Disabled=!navigable;
  string blocked=!navigable&&shown is not null&&item is not null?unavailableReason(shown,item):"";
  if(destination is not null)destination.TooltipText=blocked.Length>0?"暂不能前往："+blocked:navigationHelp;
  string destinationText=shown is not null&&item is not null?destinationDescription(shown,item):"";
  string phase=NewRecordedQuestJournalPresentation.RecordedPhase(item?.Category);
  string displayedFor=shown is not null&&shownSince is{} started?DisplayDurationText(TimeProvider.System.GetElapsedTime(started).TotalSeconds):"";
  source.SetText("$questName",item is null?"NEW · 已记录任务日志":title(item.QuestId));
  source.SetText("$questStatus",shown is null?status=="Loading"?"正在读取服务端记录":"记录未确认，请显式刷新":item is null?(filterMode!=NewRecordedQuestJournalFilterMode.All?"当前筛选无匹配记录":"当前没有已记录任务"):navigable?(item.Category=="AwaitingSubmit"?"前往交付NPC":item.Primitive=="Guide"?"前往任务地点":item.Primitive=="Kill"?"前往任务怪物":"前往任务NPC"):phase);
  string detail=shown is null?"未确认不等于空任务或尚未接取。":item is null?NewRecordedQuestJournalFilter.EmptyDetail(filterMode): $"任务 {item.QuestId} · 上次确认状态：{phase}\n已记录进度 {(item.Progress<0?"未知":$"{item.Progress}/{item.TargetCount}")}\n{item.Reason}\n";
  source.SetText("$questDesc",(destinationText.Length>0?destinationText+"\n":"")+(blocked.Length>0?$"暂不能前往：{blocked}\n":"")+displayedFor+NewRecordedQuestJournalPresentation.RecordOverview(shown?.Rows.Select(x=>x.Category),rows.Count)+$"NEW只读记录；不表示当前可接或可提交，仅显式点“前往任务NPC/前往交付NPC/前往任务地点/前往任务怪物”才导航；不会自动核验/接取/对白/提交/发奖；地点到达可能由服务器自然记录任务进度；怪物导航只靠近，不攻击或追击，可能受到反击，已发移动不能回滚。\n{detail}\n{(shown?.Scope is{} s?$"上次确认存档版本 {s.StoreRevision}；仅当前普通1204–1209，不代表原版完整任务系统。":"仅展示服务器确认的已存在记录。")}");
  if(source.Object("$questInfo") is{} info)source.ReflowSourceTable(info);
  if(detailScroll is{} scroll)
  {
   scroll.RefreshBounds();
   if(changedTask&&IsOpen&&ReferenceEquals(detailScroll,scroll))scroll.SetOffset(0);
  }
 }
}
