using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
// Retained QuestListForm widgets. NEW recorded-fact read adapter, no task execution.
public partial class NewRecordedQuestJournalView:Control
{
 SourcePrefabView? source;Control? grid,template;Button? refresh,closeButton,filterButton;
 LineEdit? search;string searchText="";
 NewRecordedQuestJournalFilterMode filterMode;bool filterChanged;string lastStatus="Unknown";bool lastCanRead;long rowRevision;
 readonly List<Control> rows=[];
 readonly List<Button> rowButtons=[];
 SourceScrollRegion? listScroll,detailScroll;uint? detailQuest;
 readonly List<(uint QuestId,Control Marker)> selectionMarkers=[];
 NewRecordedQuestLogReply? shown;long generation;long? shownSince;
 readonly NewRecordedQuestJournalSelection selection=new();
 uint? selected=>selection.Selected;
 Func<bool> current=()=>false;Func<uint,string> title=_=>"";Action read=()=>{},dismiss=()=>{};
 Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,bool> canNavigate=(_,_)=>false;
 Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,bool> canPreviewMap=(_,_)=>false;
 Action<NewRecordedQuestLogReply,NewRecordedQuestLogRow> previewMap=(_,_)=>{};Button? mapPreview;
 NewRecordedQuestLogReply? mapProof;NewRecordedQuestLogRow? mapRow;
 Action<NewRecordedQuestLogReply,NewRecordedQuestLogRow> navigate=(_,_)=>{};Button? destination;
 Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string> unavailableReason=(_,_)=>"";string navigationHelp="";
 Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string> rewardDescription=(_,_)=>"";
 Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string> destinationDescription=(_,_)=>"";
 public bool IsOpen=>source is not null&&Visible;
 public override void _Ready(){SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);MouseFilter=MouseFilterEnum.Stop;Hide();}
 public void Open(Func<bool> valid,Func<uint,string> name,Action reload,Action close,Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,bool>? allowed=null,Action<NewRecordedQuestLogReply,NewRecordedQuestLogRow>? go=null,Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string>? blockedReason=null,Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string>? describeDestination=null,Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string>? describeReward=null,Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,bool>? mapAllowed=null,Action<NewRecordedQuestLogReply,NewRecordedQuestLogRow>? showMap=null)
 {
  Retire();current=valid;title=name;read=reload;dismiss=close;canNavigate=allowed??((_,_)=>false);navigate=go??((_,_)=>{});unavailableReason=blockedReason??((_,_)=>"");destinationDescription=describeDestination??((_,_)=>"");rewardDescription=describeReward??((_,_)=>"");canPreviewMap=mapAllowed??((_,_)=>false);previewMap=showMap??((_,_)=>{});long own=generation;
  try
  {
   source=SourcePrefabView.Create(this,"LegacyQuestListForm",exclusiveTextureLifetime:true);source.ShowRoot();source.SetLegacyLayerOffset(1500);
   foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Ignore;button.FocusMode=FocusModeEnum.None;}
   foreach(string n in new[]{"$recommendQuest","questReward","$rewardTable","$questRewardGrid?"})source.SetVisible(n,false);
   source.SetVisible("$questInfo",true);
   destination=source.Bind("$questStatus",()=>{var proof=shown;var row=proof?.Rows.SingleOrDefault(x=>x.QuestId==selected);if(own==generation&&IsOpen&&current()&&proof is not null&&row is not null&&canNavigate(proof,row))navigate(proof,row);},"SourceQuestJournalNavigate");
   if(destination is null)throw new InvalidDataException("journal_source_destination");destination.Disabled=true;destination.FocusMode=FocusModeEnum.All;destination.TooltipText="NEW：显式前往1204/1207已接取任务或1204–1209待提交任务的来源NPC；1206/1209已接取任务前往来源地点，到达可能由服务器自然记录进度，仅到达后停止，不自动核验或执行任务。新点击取消后续导航，已启动的行走/原传送流程仍继续，不回滚。";
   navigationHelp=destination.TooltipText;
   if(source.Object("$questListTable?") is{} table&&source.GridTemplate(table) is{} group)
   {
    if(SourcePrefabView.ChildComponent<Label>(group,"$name") is{} groupLabel)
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
     search.TooltipText="只搜索本次已确认记录；标题包含匹配，纯数字或 #ID 精确匹配。与状态筛选同时生效；Enter仅将焦点移到首条结果，不选中或执行。无匹配时保留搜索焦点。不发送请求，也不表示任务资格。";
     groupLabel.GetParent().AddChild(search);
     var ownedSearch=search;
     search.TextChanged+=value=>
     {
      if(own!=generation||!IsOpen||!current()||!ReferenceEquals(search,ownedSearch))return;
      searchText=value;filterChanged=true;Present(lastStatus,shown,lastCanRead);
     };
     // NEW local focus transfer only; Enter does not activate a result or navigate.
     search.TextSubmitted+=_=>
     {
      if(own!=generation||!IsOpen||!current()||!ReferenceEquals(search,ownedSearch)||
       !GodotObject.IsInstanceValid(ownedSearch)||ownedSearch.IsQueuedForDeletion()||
       GetViewport().GuiGetFocusOwner()!=ownedSearch)return;
      FocusFirstSearchResult();
     };
     filterButton.Pressed+=()=>{if(own!=generation||!IsOpen||!current()||shown is null||filterButton.Disabled)return;filterMode=NewRecordedQuestJournalFilter.Next(filterMode);filterChanged=true;Present(lastStatus,shown,lastCanRead);};
    }
    SourcePrefabView.ChildNamed(group,"$showBtn")?.Hide();SourcePrefabView.ChildNamed(group,"$hideBtn")?.Hide();
   }
   grid=source.Object("$Grid?")??throw new InvalidDataException("journal_source_grid");template=source.GridTemplate(grid)??throw new InvalidDataException("journal_source_template");template.Hide();
   source.SetText("$giveUpBtn","刷新记录");refresh=source.Bind("$giveUpBtn",()=>{if(own==generation&&IsOpen&&current())read();},"SourceQuestJournalRefresh")??throw new InvalidDataException("journal_source_refresh");refresh.MouseFilter=MouseFilterEnum.Stop;refresh.FocusMode=FocusModeEnum.All;refresh.TooltipText="NEW只读刷新；不是原放弃任务，不接取/提交/发奖。日志持有键盘焦点时，PageUp/PageDown滚动详情，Home/End到详情首尾；不导航或执行任务。";
   // Share the retained refresh footer region, without creating another task action.
   var footerOwner=(Control)(source.Object("$giveUpBtn")?.GetParent()??refresh.GetParent());
   var footerBounds=SourcePrefabView.BoundsIn(refresh,footerOwner);
   source.Object("$giveUpBtn")?.Hide();refresh.Hide();
   var footer=new HBoxContainer{Name="SourceQuestJournalReadFooter",Position=footerBounds.Position,Size=footerBounds.Size};footerOwner.AddChild(footer);
   refresh=new Button{Text="刷新记录",FocusMode=FocusModeEnum.All,SizeFlagsHorizontal=SizeFlags.ExpandFill,ClipText=true,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};footer.AddChild(refresh);
   refresh.TooltipText="显式只读刷新，不放弃、接取或提交任务。\n日志按钮持有焦点时按 Ctrl+Shift+C 请求复制当前选中记录摘要；不复制输入框内容或发送任务操作。";
   refresh.Pressed+=()=>{if(own==generation&&IsOpen&&current()&&!refresh.Disabled)read();};
   mapPreview=new Button{Name="SourceQuestJournalMapPreview",Text="地图查看",FocusMode=FocusModeEnum.All,SizeFlagsHorizontal=SizeFlags.ExpandFill,ClipText=true,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,Disabled=true};footer.AddChild(mapPreview);
   mapPreview.TooltipText="仅查看当前记录对应的来源NPC配置点，不走路、传送、接取或提交。已接取的击杀/地点目标暂不支持此入口。";

   closeButton=source.Bind("$closeBtn",()=>{if(own==generation&&IsOpen)dismiss();},"SourceQuestJournalClose")??throw new InvalidDataException("journal_source_close");closeButton.Disabled=false;closeButton.FocusMode=FocusModeEnum.All;
   if(source.Object("Scroll View") is{} left)listScroll=source.MakePanelScroll(left,"SourceQuestJournalListScroll",true);
   if(source.Object("$rightScrollView") is{} right)detailScroll=source.MakePanelScroll(right,"SourceQuestJournalDetailScroll",true);
   Show();Present("Loading",null,false);closeButton.GrabFocus();
  }
  catch{Retire();throw;}
 }
 void ClearRows(){rowRevision++;rowButtons.Clear();selectionMarkers.Clear();foreach(var row in rows){row.GetParent()?.RemoveChild(row);row.QueueFree();}rows.Clear();}
 public void Present(string status,NewRecordedQuestLogReply? snapshot,bool canRead)
 {
  if(!IsOpen||source is null)return;if(!current()){Retire();return;}
  lastStatus=status;lastCanRead=canRead;
  // Local presentation duration only; filtering the same snapshot must not reset it.
  if(!ReferenceEquals(shown,snapshot))shownSince=snapshot is null?null:TimeProvider.System.GetTimestamp();
  if(filterButton is not null){filterButton.Disabled=snapshot is null;filterButton.Text=NewRecordedQuestJournalFilter.Label(filterMode);}
  var priorFocus=GetViewport().GuiGetFocusOwner();
  bool hadFocus=priorFocus is not null&&IsAncestorOf(priorFocus);
  if(refresh is not null)refresh.Disabled=!canRead;
  if(filterChanged||!ReferenceEquals(shown,snapshot))
  {
   filterChanged=false;
   var displayRows=snapshot?.Rows.Where(x=>NewRecordedQuestJournalFilter.Includes(filterMode,x.Category)&&NewRecordedQuestJournalSearch.Matches(x.QuestId,title(x.QuestId),searchText)).OrderBy(x=>NewRecordedQuestJournalPresentation.CategoryRank(x.Category)).ThenBy(x=>x.QuestId).ToArray();
   ClearRows();shown=snapshot;selection.Present(displayRows?.Select(x=>x.QuestId));
   if(snapshot is not null)
   {
    long own=generation,ownRows=rowRevision;
    foreach(var item in displayRows!)
    {
     var row=source.CloneSubtree(template!,grid!);row.Position=template!.Position+new Vector2(0,rows.Count*52);row.Show();rows.Add(row);
     if(SourcePrefabView.ChildNamed(row,"$SelectOnObj") is{} marker)selectionMarkers.Add((item.QuestId,marker));
     var text=SourcePrefabView.ChildComponent<Label>(row,"$name")??throw new InvalidDataException("journal_source_row_label");text.SetMeta("unity_fixed_layout",true);
     string state=NewRecordedQuestJournalPresentation.CategoryLabel(item.Category),progress=item.Progress<0?"未知":$"{item.Progress}/{item.TargetCount}";
     string rowState=item.Category is "Accepted" or "AwaitingSubmit"?$"{state} {progress}":state;
     SourcePrefabView.SetSourceText(text,$"[{rowState}] {title(item.QuestId)}");text.TooltipText=$"记录状态：{state} · {title(item.QuestId)}\n上次确认进度：{progress}\n仅上次确认的记录，不表示当前可提交或已获执行权限。";
     var buttons=SourcePrefabView.Descendants(row).OfType<Button>().ToArray();foreach(var b in buttons){b.Disabled=true;b.MouseFilter=MouseFilterEnum.Ignore;}
     var button=buttons.FirstOrDefault()??throw new InvalidDataException("journal_source_row_button");button.Name="SourceQuestJournalRow"+item.QuestId;button.Disabled=false;button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.All;rowButtons.Add(button);
     var labelParent=(Control)text.GetParent();
     var buttonBounds=(labelParent.GetGlobalTransform().AffineInverse()*button.GetGlobalTransform())*new Rect2(Vector2.Zero,button.Size);
     text.AutowrapMode=TextServer.AutowrapMode.Off;text.ClipText=true;text.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
     text.HorizontalAlignment=HorizontalAlignment.Left;text.Position=new Vector2(buttonBounds.Position.X+12,text.Position.Y);
     text.Size=new Vector2(Math.Max(1,buttonBounds.Size.X-24),text.Size.Y);
     button.TooltipText=text.TooltipText;
     button.FocusEntered+=()=>
     {
      if(own!=generation||ownRows!=rowRevision||!IsOpen||!current()||!ReferenceEquals(shown,snapshot))return;
      RevealListControl(button);
     };
     button.Pressed+=()=>{if(own!=generation||ownRows!=rowRevision||!IsOpen||!current()||!ReferenceEquals(shown,snapshot))return;selection.Select(item.QuestId,displayRows!.Select(x=>x.QuestId));RenderDetail(status);UpdateKeyboardFocus(true);};
    }
   }
   // Rebuilt search results must not inherit an offset beyond their new bounds.
   if(listScroll is{} scroll&&GodotObject.IsInstanceValid(scroll)&&!scroll.IsQueuedForDeletion())scroll.RefreshBounds();
  }
  RenderDetail(status);
  UpdateKeyboardFocus(hadFocus);
 }
 public override void _UnhandledKeyInput(InputEvent input)
 {
  if(input is InputEventKey{Pressed:true,Echo:false,CtrlPressed:true,ShiftPressed:true,AltPressed:false,MetaPressed:false,Keycode:Key.C})
  {CopySelectedRecordedQuest();return;}
  // NEW local shortcut; the ordinary three-state click cycle remains unchanged.
  if(input is InputEventKey{Pressed:true,Echo:false,CtrlPressed:true,AltPressed:false,MetaPressed:false,ShiftPressed:false,Keycode:Key.Backspace})
  {
   if(!IsOpen||!current()||shown is null||filterButton is not{} filter||
    !GodotObject.IsInstanceValid(filter)||filter.IsQueuedForDeletion()||filter.Disabled||!filter.IsVisibleInTree()||
    GetViewport().GuiGetFocusOwner() is not{} focus||!IsAncestorOf(focus)||
    !GodotObject.IsInstanceValid(focus)||focus.IsQueuedForDeletion()||!focus.IsVisibleInTree())return;
   GetViewport().SetInputAsHandled();
   if(filterMode!=NewRecordedQuestJournalFilterMode.All)
   {filterMode=NewRecordedQuestJournalFilterMode.All;filterChanged=true;Present(lastStatus,shown,lastCanRead);}
   return;
  }
  if(!IsOpen||!current()||input is not InputEventKey{Pressed:true} key||
   key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||
   key.Keycode is not(Key.Pageup or Key.Pagedown or Key.Home or Key.End)||
   GetViewport().GuiGetFocusOwner() is not{} focused||!IsAncestorOf(focused)||
   focused is LineEdit||detailScroll is not{} scroll||!GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion()||!scroll.IsInsideTree()||!IsAncestorOf(scroll))return;
  GetViewport().SetInputAsHandled();scroll.RefreshBounds();
  if(!IsOpen||!current()||!ReferenceEquals(detailScroll,scroll)||!GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion())return;
  float page=Math.Max(1,scroll.Size.Y*.8f);
  scroll.SetOffset(key.Keycode switch{Key.Home=>0,Key.End=>scroll.Maximum,Key.Pageup=>scroll.Offset-page,_=>scroll.Offset+page});
 }
 // NEW explicit local export of the selected confirmed fact, never a task capability.
 void CopySelectedRecordedQuest()
 {
  var proof=shown;var row=proof?.Rows.SingleOrDefault(x=>x.QuestId==selected);
  var panel=source;var button=refresh;var focus=GetViewport().GuiGetFocusOwner();
  long own=generation,revision=rowRevision;
  bool Current()=>own==generation&&revision==rowRevision&&IsOpen&&lastStatus=="Confirmed"&&
   ReferenceEquals(source,panel)&&ReferenceEquals(shown,proof)&&proof is{Accepted:true,ExecutionEnabled:false,Scope:not null}&&
   row is not null&&selected==row.QuestId&&ReferenceEquals(proof.Rows.SingleOrDefault(x=>x.QuestId==selected),row)&&
   panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsVisibleInTree()&&
   button is not null&&ReferenceEquals(refresh,button)&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
   focus is Button{Disabled:false}&&GodotObject.IsInstanceValid(focus)&&!focus.IsQueuedForDeletion()&&focus.IsVisibleInTree()&&IsAncestorOf(focus)&&
   GetViewport().GuiGetFocusOwner()==focus&&
   !(search is{} edit&&GodotObject.IsInstanceValid(edit)&&!edit.IsQueuedForDeletion()&&edit.HasImeText());
  // current() can retire this view; recheck all captured presentation references after it.
  if(!Current()||!current()||!Current())return;
  string text=FormattableString.Invariant($"NEW 上次确认任务记录 {row!.QuestId} · {title(row.QuestId)}\n上次确认状态：{NewRecordedQuestJournalPresentation.RecordedPhase(row.Category)}\n上次确认进度：{(row.Progress<0?"未知":row.Progress.ToString(System.Globalization.CultureInfo.InvariantCulture))}/{row.TargetCount}\n上次确认存档版本：{proof!.Scope!.StoreRevision}\n只读记录，不表示当前可接取或提交，不执行任务或领取奖励。");
  GetViewport().SetInputAsHandled();
  if(!Current()||!current()||!Current())return;
  if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
  {button!.TooltipText="当前环境不支持剪贴板；未复制。\nCtrl+Shift+C 只请求复制当前确认记录，不执行任务。";return;}
  DisplayServer.ClipboardSet(text);
  if(!Current()||!current()||!Current())return;
  button!.TooltipText="已请求复制当前选中记录摘要。\n显式只读刷新不执行任务；Ctrl+Shift+C 可再次复制确认记录。";
 }
 void FocusFirstSearchResult()
 {
  var first=rowButtons.FirstOrDefault(button=>GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
   !button.Disabled&&button.IsVisibleInTree()&&IsAncestorOf(button));
  first?.GrabFocus();
 }
 // Only reveals the focused row; it does not select, navigate or issue a request.
 void RevealListControl(Control row)
 {
  if(!IsOpen||!current()||!GodotObject.IsInstanceValid(row)||row.IsQueuedForDeletion()||!row.IsVisibleInTree()||
   GetViewport().GuiGetFocusOwner()!=row||listScroll is not{} scroll||!GodotObject.IsInstanceValid(scroll)||
   scroll.IsQueuedForDeletion()||!scroll.IsInsideTree()||!scroll.IsAncestorOf(row))return;
  scroll.RefreshBounds();
  if(!IsOpen||!current()||!ReferenceEquals(listScroll,scroll)||!GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion()||!GodotObject.IsInstanceValid(row)||row.IsQueuedForDeletion())return;
  var bounds=(scroll.GetGlobalTransform().AffineInverse()*row.GetGlobalTransform())*new Rect2(Vector2.Zero,row.Size);
  scroll.SetOffset(RevealOffset(scroll.Offset,scroll.Maximum,scroll.Size.Y,bounds.Position.Y,bounds.Size.Y));
 }
 internal static float RevealOffset(float offset,float maximum,float viewport,float top,float height)
 {
  if(!float.IsFinite(offset)||!float.IsFinite(maximum)||!float.IsFinite(viewport)||!float.IsFinite(top)||!float.IsFinite(height)||maximum<0||viewport<=0||height<=0)return offset;
  float delta=top<0||height>viewport?top:top+height>viewport?top+height-viewport:0;
  return Math.Clamp(offset+delta,0,maximum);
 }
 void UpdateKeyboardFocus(bool hadFocus)
 {
  var buttons=new[]{filterButton}.OfType<Button>().Concat(rowButtons).Concat(new[]{destination,mapPreview,refresh,closeButton}.OfType<Button>()).Where(b=>!b.Disabled&&b.IsVisibleInTree()).Cast<Control>().Concat(search is{} input&&input.IsVisibleInTree()?new Control[]{input}:Array.Empty<Control>()).ToArray();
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
 void BindMapPreview(NewRecordedQuestLogReply? proof,NewRecordedQuestLogRow? row)
 {
  if(mapPreview is null||ReferenceEquals(mapProof,proof)&&ReferenceEquals(mapRow,row))return;
  mapProof=proof;mapRow=row;
  var button=mapPreview;long own=generation;
  foreach(var link in button.GetSignalConnectionList(Button.SignalName.Pressed))button.Disconnect(Button.SignalName.Pressed,(Callable)link["callable"]);
  if(proof is null||row is null)return;
  button.Pressed+=()=>
  {
   if(own!=generation||!IsOpen||!ReferenceEquals(mapPreview,button)||button.Disabled||!current()||
    !ReferenceEquals(shown,proof)||!ReferenceEquals(mapProof,proof)||!ReferenceEquals(mapRow,row)||selected!=row.QuestId||!canPreviewMap(proof,row))return;
   previewMap(proof,row);
  };
 }
 void RenderDetail(string status)
 {
  if(source is null)return;var item=shown?.Rows.SingleOrDefault(x=>x.QuestId==selected);
  bool changedTask=detailQuest!=item?.QuestId;detailQuest=item?.QuestId;
  // The retained row's authored selection marker starts active. Match it to
  // the same selected task that supplies the details, including after refresh.
  foreach(var entry in selectionMarkers)entry.Marker.Visible=entry.QuestId==selected;
  BindMapPreview(shown,item);
  if(mapPreview is not null)mapPreview.Disabled=shown is null||item is null||!canPreviewMap(shown,item);
  bool navigable=shown is not null&&item is not null&&canNavigate(shown,item);if(destination is not null)destination.Disabled=!navigable;
  string blocked=!navigable&&shown is not null&&item is not null?unavailableReason(shown,item):"";
  if(destination is not null)destination.TooltipText=blocked.Length>0?"暂不能前往："+blocked:navigationHelp;
  string destinationText=shown is not null&&item is not null?destinationDescription(shown,item):"";
  string rewardText=shown is not null&&item is not null?rewardDescription(shown,item):"";
  string phase=NewRecordedQuestJournalPresentation.RecordedPhase(item?.Category);
  string displayedFor=shown is not null&&shownSince is{} started?DisplayDurationText(TimeProvider.System.GetElapsedTime(started).TotalSeconds):"";
  source.SetText("$questName",item is null?"NEW · 已记录任务日志":title(item.QuestId));
  source.SetText("$questStatus",shown is null?status=="Loading"?"正在读取服务端记录":"记录未确认，请显式刷新":item is null?(filterMode!=NewRecordedQuestJournalFilterMode.All||!string.IsNullOrWhiteSpace(searchText)?"当前筛选无匹配记录":"当前没有已记录任务"):navigable?(item.Category=="AwaitingSubmit"?"前往交付NPC":item.Primitive=="Guide"?"前往任务地点":item.Primitive=="Kill"?"前往任务怪物":"前往任务NPC"):phase);
  string objectiveType=item?.Primitive switch{"Talk"=>"对白","Kill"=>"击杀","Guide"=>"地点",_=>"未知"};
  string detail=shown is null?"未确认不等于空任务或尚未接取。":item is null?(!string.IsNullOrWhiteSpace(searchText)?"本次确认记录中没有同时符合本地搜索和状态筛选的任务；清除搜索或切换状态可查看其他记录。这不表示当前没有任务或没有提交资格。":NewRecordedQuestJournalFilter.EmptyDetail(filterMode)): $"任务 {item.QuestId} · 上次确认状态：{phase}\n已确认目标类型：{objectiveType}\n上次已记录进度：{(item.Progress<0?"未知":item.Progress.ToString(System.Globalization.CultureInfo.InvariantCulture))}\n服务端记录目标数：{item.TargetCount}\n此为当前 NEW 已绑定任务的计数口径，不是原版任务的通用条件，也不表示实时进度或当前提交资格。\n{item.Reason}\n";
  source.SetText("$questDesc",(rewardText.Length>0?rewardText+"\n":"")+(destinationText.Length>0?destinationText+"\n":"")+(blocked.Length>0?$"暂不能前往：{blocked}\n":"")+displayedFor+NewRecordedQuestJournalPresentation.RecordOverview(shown?.Rows.Select(x=>x.Category),rows.Count)+$"NEW只读记录；不表示当前可接或可提交，仅显式点“前往任务NPC/前往交付NPC/前往任务地点/前往任务怪物”才导航；不会自动核验/接取/对白/提交/发奖；地点到达可能由服务器自然记录任务进度；怪物导航只靠近，不攻击或追击，可能受到反击，已发移动不能回滚。\n{detail}\n{(shown?.Scope is{} s?$"上次确认存档版本 {s.StoreRevision}；仅当前普通1204–1209，不代表原版完整任务系统。":"仅展示服务器确认的已存在记录。")}");
  if(source.Object("$questInfo") is{} info)source.ReflowSourceTable(info);
  if(detailScroll is{} scroll)
  {
   scroll.RefreshBounds();
   if(changedTask&&IsOpen&&ReferenceEquals(detailScroll,scroll))scroll.SetOffset(0);
  }
 }
 public void Retire(){generation++;shown=null;shownSince=null;selection.Clear();ClearRows();listScroll=null;detailScroll=null;detailQuest=null;grid=null;template=null;refresh=null;closeButton=null;filterButton=null;search=null;searchText="";filterMode=NewRecordedQuestJournalFilterMode.All;filterChanged=false;lastStatus="Unknown";lastCanRead=false;destination=null;mapPreview=null;mapProof=null;mapRow=null;canPreviewMap=(_,_)=>false;previewMap=(_,_)=>{};canNavigate=(_,_)=>false;navigate=(_,_)=>{};current=()=>false;read=()=>{};dismiss=()=>{};unavailableReason=(_,_)=>"";destinationDescription=(_,_)=>"";rewardDescription=(_,_)=>"";navigationHelp="";if(source is{} old){source=null;old.Hide();RemoveChild(old);old.QueueFree();}Hide();}
 public override void _ExitTree(){search=null;searchText="";generation++;shownSince=null;selection.Clear();source=null;listScroll=null;detailScroll=null;detailQuest=null;grid=null;template=null;refresh=null;closeButton=null;mapPreview=null;mapProof=null;mapRow=null;canPreviewMap=(_,_)=>false;previewMap=(_,_)=>{};shown=null;rows.Clear();rowButtons.Clear();selectionMarkers.Clear();current=()=>false;read=()=>{};dismiss=()=>{};unavailableReason=(_,_)=>"";destinationDescription=(_,_)=>"";rewardDescription=(_,_)=>"";navigationHelp="";}
}
