using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
namespace Jianxia2.Client.UI;

// Read-only source-form adapter. Directory projection is only applied after
// State.Display returns a verified same-owner snapshot. Loading/rejected/timeout
// retain explicit last-confirmed status; Confirmed means server-confirmed, not live.
// It cannot grant an item, action permission, or reinterpret an unknown key.
public partial class NewConfiguredSourceInventoryView : Control
{
 private SourcePrefabView source=null!;
 private Label status=null!,rows=null!;
 private Button refresh=null!,first=null!,previous=null!,next=null!,last=null!,training=null!;
 private Func<bool> trainingEnabled=()=>false;
 private Func<NewTrainingEquipmentSnapshot?> trainingSnapshot=()=>null;
 // Independent already-admitted owner context, never inferred from reply contents.
 private Func<NewDefault1267Agreement?> trainingAgreement=()=>null;
 private Func<NewKillExperienceAgreement?> trainingKillExperience=()=>null;
 private Action? trainingOpen;
 private Func<string> trainingAcquisitionGuide=()=>"";
 public void ConfigureTrainingAcquisitionGuide(Func<string> guide)=>trainingAcquisitionGuide=guide;
 private Func<string> trainingReadBlock=()=>"读取入口未就绪";
 private Action? trainingReadRefresh;
 public void ConfigureTrainingReadRefresh(Func<string> block,Action refresh){trainingReadBlock=block;trainingReadRefresh=refresh;}
 private Func<NewInventoryClientOwner,string,string> levelReadout=(_,_)=>"";
 public void ConfigureLevelReadout(Func<NewInventoryClientOwner,string,string> readout)=>levelReadout=readout??throw new ArgumentNullException(nameof(readout));
 private bool trainingEntryNotice;
 private Func<bool> trainingOutcomeUnknown=()=>false;
 private bool TrainingOutcomeBlocked=>trainingEntryNotice||trainingOutcomeUnknown();
 private const string TrainingEntryUnknownNotice="训练装备结果未知，请重新连接后核对，勿重复操作。";
 public void ShowTrainingOutcomeUnknown()
 {
  trainingEntryNotice=true;Render();PresentTrainingOutcomeUnknownDetail();
 }
 private void PresentTrainingOutcomeUnknownDetail()
 {
  if(detail is{} tip&&tip.At<Button>("$pitchPoint/$btnGrid?/template") is{} action&&action.Name=="ReadonlyItemTrainingEquipment")
  {
   action.Disabled=true;
   if(tip.Component<Label>("$itemFlagInfo") is{} label)
   {
    // This notice owns only the source flag's 319x24 rectangle. The source
    // overflow=3 label otherwise grows vertically and ignores hover entirely.
    label.RemoveMeta("unity_resize_height");label.SetMeta("unity_fixed_layout",true);
    label.AutowrapMode=TextServer.AutowrapMode.Off;label.ClipText=true;
    label.Text="结果未知，请重连核对。";label.VerticalAlignment=VerticalAlignment.Center;
    var font=label.GetThemeFont("font");int size=24;
    while(size>1){var measured=font.GetStringSize(label.Text,HorizontalAlignment.Left,-1,size);if(measured.X<=315&&measured.Y<=20)break;size--;}
    label.AddThemeFontSizeOverride("font_size",size);label.Position=new(0,-12);label.Size=new(319,24);
    label.Theme??=Ui.MakeTheme();label.MouseFilter=MouseFilterEnum.Pass;
    label.TooltipText=TrainingEntryUnknownNotice;
   }
  }
 }
 public void ConfigureTraining(Func<bool> enabled,Func<NewTrainingEquipmentSnapshot?> snapshot,Action open,Func<bool>? outcomeUnknown=null,Func<NewDefault1267Agreement?>? agreement=null,Func<NewKillExperienceAgreement?>? killExperience=null){trainingEnabled=enabled;trainingSnapshot=snapshot;trainingOpen=open;trainingOutcomeUnknown=outcomeUnknown??(()=>false);trainingAgreement=agreement??(()=>null);trainingKillExperience=killExperience??(()=>null);}
 private static bool EquipmentMatches(NewInventoryReadSnapshot bag,NewTrainingEquipmentSnapshot equipment)=>bag.Scope.CharacterId==equipment.Owner.CharacterId&&bag.Scope.ConnectionGeneration==equipment.Owner.Connection&&bag.Scope.MapId==equipment.Owner.Map&&bag.Scope.MapEpoch==equipment.Owner.Epoch&&bag.Scope.WorldRevision==equipment.Owner.WorldRevision&&bag.Scope.StoreRevision==equipment.StoreRevision&&bag.Scope.AggregateSha256==equipment.AggregateSha256&&bag.Scope.InventorySha256==equipment.InventorySha256;

 private readonly List<NewConfiguredInventorySourceIcon> rowIcons=[];
 private readonly HashSet<string> unavailableIconAtlases=new(StringComparer.Ordinal);
 private NewInventorySourceIconCache? iconCache;
 private NewInventoryClientOwner? iconOwner;
 private int page;
 private const int PageSize=12;
 private NewConfiguredInventoryReadClientState state=null!;
 private Func<NewInventoryClientOwner?> current=null!;
 private Action request=null!,close=null!;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Stop;VisibilityChanged+=()=>{if(!Visible){ClearInventoryFilterProjection();ReleaseIcons();ClearDetailRows();}};Hide();}
 public void Configure(NewConfiguredInventoryReadClientState state,Func<NewInventoryClientOwner?> current,Action request,Action close)
 {
  this.state=state;this.current=current;this.request=request;this.close=close;
  source=SourcePrefabView.Create(this,"LegacyRoleBagForm",exclusiveTextureLifetime:true);
  source.RetainOnlySubtree("$MainBagForm?");
  var bag=source.Object("$MainBagForm?")??throw new InvalidDataException("source_main_bag_missing");
  foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Stop;button.TooltipText="当前仅只读库存，未接入此操作";}
  // Do not expose prefab's sample slots, currencies or shop affordances.
  foreach(string child in new[]{"panel","right"})foreach(var c in bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==child))c.Hide();
  foreach(var label in SourcePrefabView.Descendants(bag).OfType<Label>())label.Text="";
  var title=SourcePrefabView.ChildComponent<Label>(bag,"lisu_title");if(title is not null)SourcePrefabView.SetSourceText(title,"背包 · 只读");
  var closeButton=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")??throw new InvalidDataException("source_bag_close_missing");
  closeButton.Disabled=false;closeButton.Pressed+=Close;
  // NEW plain-text projection occupies the original main bag item area. Only
  // explicit verified directory keys get names; no original bag-cell identity.
  var body=new VBoxContainer{Name="ReadonlyInventoryProjection",Position=new Vector2(-220,-220),Size=new Vector2(440,500),ZIndex=4090,ZAsRelative=false,MouseFilter=MouseFilterEnum.Stop};bag.AddChild(body);
  status=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(440,65),Text="库存未同步"};body.AddChild(status);
  status.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));status.AddThemeFontSizeOverride("font_size",22);
  BuildInventoryFilter(body);
  var rowArea=new Control{Name="ConfirmedInventoryRows",CustomMinimumSize=new Vector2(440,320),MouseFilter=MouseFilterEnum.Ignore,ClipContents=true};body.AddChild(rowArea);
  rows=new Label{MouseFilter=MouseFilterEnum.Ignore,Position=new Vector2(32,0),Size=new Vector2(408,320),ClipText=true,AutowrapMode=TextServer.AutowrapMode.Off};rowArea.AddChild(rows);
  for(int i=0;i<PageSize;i++){var icon=new NewConfiguredInventorySourceIcon{Name="SourceIcon"+i,Size=new Vector2(24,24),MouseFilter=MouseFilterEnum.Ignore};rowArea.AddChild(icon);icon.Hide();rowIcons.Add(icon);}
  rows.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));rows.AddThemeFontSizeOverride("font_size",20);
  var buttons=new HBoxContainer();body.AddChild(buttons);
  first=new Button{Name="ReadonlyInventoryFirstPage",Text="首页",TooltipText="NEW只读首页；不移动库存"};previous=new Button{Text="上一页"};next=new Button{Text="下一页"};last=new Button{Name="ReadonlyInventoryLastPage",Text="末页",TooltipText="NEW只读末页；不移动库存"};refresh=new Button{Text="刷新（只读）"};
  foreach(var b in new[]{first,previous,next,last,refresh}){b.MouseFilter=MouseFilterEnum.Stop;buttons.AddChild(b);}
  training=new Button{Name="ReadonlyInventoryTrainingEquipment",Text="NEW · 这一件训练武器的装备登记",MouseFilter=MouseFilterEnum.Stop,Visible=false};body.AddChild(training);training.Pressed+=()=>{var bag=state.Display(current());if(IsVisibleInTree()&&!TrainingOutcomeBlocked&&trainingEnabled()&&NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,bag))trainingOpen?.Invoke();};
  first.Pressed+=()=>{if(!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(current()) is null)return;page=0;Render();};
  last.Pressed+=()=>{if(!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(current()) is not{} snapshot)return;page=Math.Max(0,(InventoryDisplayEntries(snapshot).Length-1)/PageSize);Render();};
  // Retired/hidden bag callbacks cannot reopen the view or move its page.
  previous.Pressed+=()=>{if(!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(current()) is null)return;if(page>0)page--;Render();};
  next.Pressed+=()=>{if(!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(current()) is null)return;page++;Render();};
  refresh.Pressed+=()=>{if(!IsVisibleInTree()||!source.IsVisibleInTree())return;try{if(!state.Observe(current())||state.Loading)return;request();}finally{Render();}};
 }
 public void Open(){trainingEntryNotice=false;ResetInventoryFilter();page=0;Render();}
 public void Close(){ClearDetailRows();state.Retire();Hide();ReleaseIcons();close();}
 public override void _ExitTree(){ClearInventoryFilterProjection();ExitDetails();ReleaseIcons();}
 public override void _Process(double delta){if(source is not null&&Visible){try{state.Tick(current());}finally{Render();}}}
 public void Render()
 {
  var owner=current();var snapshot=state.Display(owner);
  Visible=state.IsOpen;if(!Visible){ClearInventoryFilterProjection();ReleaseIcons();ClearDetailRows();return;}
  refresh.Disabled=state.Loading;
  if(trainingOutcomeUnknown())trainingEntryNotice=true;
  var equipped=trainingSnapshot();training.Visible=trainingEnabled();training.Disabled=TrainingOutcomeBlocked||!NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,snapshot);training.TooltipText=TrainingOutcomeBlocked?TrainingEntryUnknownNotice:"读取这一件训练武器的状态；不自动领取或装备";
  string progress=state.Status switch{"Loading"=>state.ExpectedPages is{} expected?$"同步中（已收到 {state.ReceivedPages}/{expected} 个分片；完整分页验证前不确认库存）":"同步中（等待分片；完整分页验证前不确认库存）","Rejected"=>"同步被拒绝","TimedOut"=>"同步超时","AwaitingWorld"=>"等待当前世界状态确认",_=>""};
  // Rejected codes are the finite protocol enum; timeout is the local read_timeout literal.
  // Recompute from this render only: no stale diagnostic on refresh, success or reopen.
  if(state.Status is "Rejected" or "TimedOut")progress+="（诊断："+state.Code+"）";
  if(snapshot is null){ClearInventoryFilterProjection();PresentDetailRows(owner,null);ReleaseIcons();status.Text=progress.Length>0?progress:"库存未同步";if(TrainingOutcomeBlocked)status.Text+="\n"+TrainingEntryUnknownNotice;rows.Text="";rows.TooltipText="";first.Disabled=true;previous.Disabled=true;next.Disabled=true;last.Disabled=true;return;}
  var entries=InventoryDisplayEntries(snapshot);int count=entries.Length;int pages=Math.Max(1,(count+PageSize-1)/PageSize);page=Math.Clamp(page,0,pages-1);
  var visibleRows=entries.Skip(page*PageSize).Take(PageSize).Select(e=>NewConfiguredInventoryItemProjection.FromConfirmedRow(e.RawKey,e.Quantity)).ToArray();
  int mapped=visibleRows.Count(e=>e.HasVerifiedDirectoryEntry);
  status.Text=(progress.Length>0?progress+"\n上次服务端确认：":"服务端已确认：")+(snapshot.Entries.Length==0?"背包为空":count==0?$"未找到匹配项（共 {snapshot.Entries.Length} 条）":$"{count}/{snapshot.Entries.Length} 条库存；本页源名称映射 {mapped}/{visibleRows.Length}")+$"\n第 {page+1}/{pages} 页";
  // Label.Text is deliberately not RichTextLabel/BBCode; raw keys are literal.
  rows.Text=string.Join("\n",visibleRows.Select(e=>e.PlainLabel+(e.RawKey==NewTrainingEquipmentProtocol.RawKey&&equipped is not null&&EquipmentMatches(snapshot,equipped)?equipped.Equipped?" · 已装备（同一件）":" · 未装备":"")));
  rows.TooltipText=string.Join("\n",visibleRows.Select(e=>$"{e.PlainLabel}\n{e.SourceDescription}"));
  PresentIcons(owner!,visibleRows);
  PresentDetailRows(owner,snapshot);
  PresentTrainingRootReadout();
  string acquisition=trainingAcquisitionGuide();if(acquisition.Length>0)status.Text+="\n"+acquisition;
  if(detailResourceNotice.Length>0)status.Text+="\n"+detailResourceNotice;
  if(TrainingOutcomeBlocked){status.Text+="\n"+TrainingEntryUnknownNotice;PresentTrainingOutcomeUnknownDetail();}
  first.Disabled=page==0;previous.Disabled=page==0;next.Disabled=page+1>=pages;last.Disabled=page+1>=pages;
 }
 private static bool SameIconOwner(NewInventoryClientOwner a,NewInventoryClientOwner b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.Source.CharacterId==b.Source.CharacterId&&a.Source.ConnectionGeneration==b.Source.ConnectionGeneration&&a.Source.MapId==b.Source.MapId&&a.Source.MapEpoch==b.Source.MapEpoch;
 private void ReleaseIcons()
 {
  // Clear every native Control before retiring the textures it might draw.
  foreach(var icon in rowIcons)if(GodotObject.IsInstanceValid(icon)){icon.Clear();icon.Hide();}
  iconCache?.Dispose();iconCache=null;iconOwner=null;unavailableIconAtlases.Clear();
 }
 // Match the native multiline Label: line heights and inter-line spacing are
 // separate metrics. Details and optional icons must follow that same layout.
 private float InventoryRowHeight(int index)=>Mathf.Max(1,rows.GetLineHeight(index));
 private float InventoryRowTop(int index)
 {
  float top=0;int spacing=rows.GetThemeConstant("line_spacing");
  for(int line=0;line<index;line++)top+=InventoryRowHeight(line)+spacing;
  return top;
 }
 private void PresentIcons(NewInventoryClientOwner owner,NewInventoryItemPresentation[] visibleRows)
 {
  if(iconOwner is not null&&!SameIconOwner(iconOwner,owner))ReleaseIcons();
  iconOwner=owner;int unavailable=0;
  for(int i=0;i<rowIcons.Count;i++)
  {
   var icon=rowIcons[i];
   if(i<visibleRows.Length)
   {float lineHeight=InventoryRowHeight(i),side=Mathf.Min(24,lineHeight);icon.Position=new Vector2(0,InventoryRowTop(i)+(lineHeight-side)*.5f);icon.Size=new Vector2(side,side);}
   if(i>=visibleRows.Length||!visibleRows[i].HasVerifiedDirectoryEntry){icon.Clear();icon.Hide();continue;}
   var row=visibleRows[i];string atlas=row.Icon!.Texture;
   if(unavailableIconAtlases.Contains(atlas)){icon.Clear();icon.Hide();unavailable++;continue;}
   try
   {
    iconCache??=new NewInventorySourceIconCache();var value=iconCache.Resolve(row.RawKey);
    if(value is null)throw new InvalidDataException("verified_inventory_icon_missing_directory_entry");
    icon.SetSource(value);icon.Show();
   }
   catch(Exception e)when(e is IOException or InvalidDataException)
   {
    // Art failure is not an empty inventory or an action permission. Keep
    // confirmed text/quantity, mark missing art, and do not retry every frame.
    unavailableIconAtlases.Add(atlas);icon.Clear();icon.Hide();unavailable++;
   }
  }
  if(unavailable>0)status.Text+=$"\n本页 {unavailable} 个来源图标资源不可用（名称与数量仍为已确认快照）";
 }

}
