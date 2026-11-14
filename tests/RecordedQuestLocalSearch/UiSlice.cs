using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
public partial class NewRecordedQuestJournalView:Control
{
 void SetupSearch(Label groupLabel,long own)
 {
     groupLabel.Hide();filterButton=new(){Name="SourceQuestJournalFilter",Text="全部记录",Position=groupLabel.Position,Size=groupLabel.Size,FocusMode=FocusModeEnum.All,MouseFilter=MouseFilterEnum.Stop};
     filterButton.AddThemeFontOverride("font",groupLabel.GetThemeFont("font"));filterButton.AddThemeFontSizeOverride("font_size",groupLabel.GetThemeFontSize("font_size"));
     filterButton.TooltipText="NEW本地筛选：全部记录 → 未完成记录 → 待提交记录。仅按上次确认状态筛选；待提交记录不代表当前提交资格。不刷新服务器、不导航/接取/提交/领奖，关闭后恢复全部。日志内有键盘焦点时，Ctrl+Backspace 一步清除筛选并返回全部记录。";
     // Share the existing list heading region; no new full-window overlay.
     float headingWidth=Math.Max(1,groupLabel.Size.X),gap=Math.Min(6,headingWidth*.05f),filterWidth=(headingWidth-gap)*.45f;
     filterButton.Size=new Vector2(filterWidth,groupLabel.Size.Y);
     filterButton.ClipText=true;filterButton.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
     groupLabel.GetParent().AddChild(filterButton);
     search=new LineEdit{Name="SourceQuestJournalSearch",PlaceholderText="标题 / #ID",MaxLength=80,ClearButtonEnabled=true,
      Position=groupLabel.Position+new Vector2(filterWidth+gap,0),Size=new Vector2(headingWidth-filterWidth-gap,groupLabel.Size.Y),
      FocusMode=FocusModeEnum.All,MouseFilter=MouseFilterEnum.Stop};
     search.TooltipText="只搜索本次已确认记录；标题包含匹配，纯数字或 #ID 精确匹配。与状态筛选同时生效，不发送请求，也不表示任务资格。";
     groupLabel.GetParent().AddChild(search);
     var ownedSearch=search;
     search.TextChanged+=value=>
     {
      if(own!=generation||!IsOpen||!current()||!ReferenceEquals(search,ownedSearch))return;
      searchText=value;filterChanged=true;Present(lastStatus,shown,lastCanRead);
     };
 }
 void UpdateKeyboardFocus(bool hadFocus)
 {
  var buttons=new[]{filterButton}.OfType<Button>().Concat(rowButtons).Concat(new[]{destination,refresh,closeButton}.OfType<Button>()).Where(b=>!b.Disabled&&b.IsVisibleInTree()).Cast<Control>().Concat(search is{} input&&input.IsVisibleInTree()?new Control[]{input}:Array.Empty<Control>()).ToArray();
  for(int i=0;i<buttons.Length;i++)
  {
   // NEW keyboard-only focus outline; retained source sprites are unchanged.
   buttons[i].RemoveThemeStyleboxOverride("focus");
   buttons[i].FocusNext=buttons[i].GetPathTo(buttons[(i+1)%buttons.Length]);
   buttons[i].FocusPrevious=buttons[i].GetPathTo(buttons[(i+buttons.Length-1)%buttons.Length]);
  }
  if(hadFocus&&!buttons.Any(b=>b==GetViewport().GuiGetFocusOwner()))closeButton?.GrabFocus();
 }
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
  source.SetText("$questStatus",shown is null?status=="Loading"?"正在读取服务端记录":"记录未确认，请显式刷新":item is null?(filterMode!=NewRecordedQuestJournalFilterMode.All||!string.IsNullOrWhiteSpace(searchText)?"当前筛选无匹配记录":"当前没有已记录任务"):navigable?(item.Category=="AwaitingSubmit"?"前往交付NPC":item.Primitive=="Guide"?"前往任务地点":item.Primitive=="Kill"?"前往任务怪物":"前往任务NPC"):phase);
  string detail=shown is null?"未确认不等于空任务或尚未接取。":item is null?(!string.IsNullOrWhiteSpace(searchText)?"本次确认记录中没有同时符合本地搜索和状态筛选的任务；清除搜索或切换状态可查看其他记录。这不表示当前没有任务或没有提交资格。":NewRecordedQuestJournalFilter.EmptyDetail(filterMode)): $"任务 {item.QuestId} · 上次确认状态：{phase}\n已记录进度 {(item.Progress<0?"未知":$"{item.Progress}/{item.TargetCount}")}\n{item.Reason}\n";
  source.SetText("$questDesc",(destinationText.Length>0?destinationText+"\n":"")+(blocked.Length>0?$"暂不能前往：{blocked}\n":"")+displayedFor+NewRecordedQuestJournalPresentation.RecordOverview(shown?.Rows.Select(x=>x.Category),rows.Count)+$"NEW只读记录；不表示当前可接或可提交，仅显式点“前往任务NPC/前往交付NPC/前往任务地点/前往任务怪物”才导航；不会自动核验/接取/对白/提交/发奖；地点到达可能由服务器自然记录任务进度；怪物导航只靠近，不攻击或追击，可能受到反击，已发移动不能回滚。\n{detail}\n{(shown?.Scope is{} s?$"上次确认存档版本 {s.StoreRevision}；仅当前普通1204–1209，不代表原版完整任务系统。":"仅展示服务器确认的已存在记录。")}");
  if(source.Object("$questInfo") is{} info)source.ReflowSourceTable(info);
  if(detailScroll is{} scroll)
  {
   scroll.RefreshBounds();
   if(changedTask&&IsOpen&&ReferenceEquals(detailScroll,scroll))scroll.SetOffset(0);
  }
 }
}
