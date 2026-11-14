using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
public partial class NewConfiguredSourceInventoryView
{
 private Control? detailRows;
 private Label? detailDescriptionLabel;
 private string detailDescriptionBase="";
 private string? detailReadKey;
 private SourcePrefabView? detail;
 private NewInventoryReadSnapshot? rowSnapshot,detailSnapshot;
 private NewInventoryClientOwner? rowOwner,detailOwner;
 private int rowPage=-1,detailPage=-1;
 private long rowGeneration,detailGeneration;
 private string detailResourceNotice="";
 private NewConfiguredInventorySourceIcon? detailIcon;
 private NewInventorySourceIconCache? detailIconCache;
 private Control? detailReturnFocus;
 private long detailReturnRowGeneration=-1;
 public bool DetailOpen=>detail is not null;
 private void ExitDetails()
 {
  ReleaseDetailIcon();
  detailDescriptionLabel=null;detailDescriptionBase="";detailReadKey=null;
  // Children are owned by this node; let Godot tear them down without reparenting
  // controls from inside its tree-exit traversal.
  rowGeneration=checked(rowGeneration+1);detailGeneration=checked(detailGeneration+1);
  detailReturnFocus=null;detailReturnRowGeneration=-1;
  detail=null;rowSnapshot=null;detailSnapshot=null;rowOwner=null;detailOwner=null;detailRows=null;
 }
 public void CloseTop(){if(DetailOpen)CloseDetail(restoreFocus:true);else Close();}
 private void CloseDetail(bool restoreFocus=false)
 {
  var focus=detailReturnFocus;bool returnFocus=restoreFocus&&CanRestoreDetailFocus(focus);
  detailReturnFocus=null;detailReturnRowGeneration=-1;
  ReleaseDetailIcon();
  detailDescriptionLabel=null;detailDescriptionBase="";detailReadKey=null;
  detailResourceNotice="";
  detailGeneration=checked(detailGeneration+1);detailSnapshot=null;detailOwner=null;detailPage=-1;
  if(detail is{} old){detail=null;RemoveChild(old);old.QueueFree();}
  if(source is not null&&GodotObject.IsInstanceValid(source)){source.Show();BindInventoryFilterInputs();}
  if(returnFocus&&focus is not null&&GodotObject.IsInstanceValid(focus)&&!focus.IsQueuedForDeletion()&&focus.IsVisibleInTree()&&GetViewport().GuiGetFocusOwner() is null)
  {
   focus.GrabFocus();if(ReferenceEquals(focus,inventoryQuery))inventoryQuery.Edit();
  }
 }
 // NEW explicit return only. Automatic retirement never restores old focus.
 private bool CanRestoreDetailFocus(Control? focus)
 {
  if(focus is null||!GodotObject.IsInstanceValid(focus)||focus.IsQueuedForDeletion()||!focus.IsInsideTree()||focus.FocusMode==FocusModeEnum.None||focus is BaseButton{Disabled:true}||
   !IsVisibleInTree()||IsQueuedForDeletion()||detail is null||!GodotObject.IsInstanceValid(detail)||detail.IsQueuedForDeletion()||!detail.IsVisibleInTree()||detailOwner is null||detailSnapshot is null||
   detailReturnRowGeneration!=rowGeneration||page!=detailPage||!state.IsOpen||state.Status!="Confirmed"||!source.IsAncestorOf(focus))return false;
  var actual=current();return actual is not null&&SameIconOwner(detailOwner,actual)&&ReferenceEquals(state.Display(actual),detailSnapshot);
 }
 private void ClearDetailRows()
 {
  CloseDetail();rowGeneration=checked(rowGeneration+1);rowSnapshot=null;rowOwner=null;rowPage=-1;
  if(detailRows is null)return;
  foreach(var child in detailRows.GetChildren()){detailRows.RemoveChild(child);child.QueueFree();}
 }
 private void PresentDetailRows(NewInventoryClientOwner? owner,NewInventoryReadSnapshot? snapshot)
 {
  if(detail is not null&&(owner is null||detailOwner is null||!SameIconOwner(owner,detailOwner)||!ReferenceEquals(snapshot,detailSnapshot)||page!=detailPage||state.Status!="Confirmed"))CloseDetail();
  if(owner is null||snapshot is null||state.Status!="Confirmed"){ClearDetailRows();return;}
  if(ReferenceEquals(snapshot,rowSnapshot)&&rowOwner is not null&&SameIconOwner(owner,rowOwner)&&page==rowPage)return;
  ClearDetailRows();rowSnapshot=snapshot;rowOwner=owner;rowPage=page;long lease=rowGeneration;int openedPage=page;
  detailRows??=CreateDetailRows();
  var entries=InventoryDisplayEntries(snapshot);
  for(int i=0;i<Math.Min(PageSize,entries.Length-page*PageSize);i++)
  {
   int index=page*PageSize+i;var entry=entries[index];float top=InventoryRowTop(i);float height=Mathf.Min(InventoryRowHeight(i),320-top);if(height<=0)break;
   var button=new Button{Name="ReadonlyItemDetails"+i,Position=new(0,top),Size=new(440,height),Text="",FocusMode=FocusModeEnum.All,MouseFilter=MouseFilterEnum.Stop,TooltipText=""};
   foreach(string style in new[]{"normal","hover","pressed","disabled"})button.AddThemeStyleboxOverride(style,new StyleBoxEmpty());
   button.AddThemeStyleboxOverride("focus",new StyleBoxFlat{DrawCenter=false,BorderColor=Ui.Gold,BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});detailRows.AddChild(button);
   // NEW row-owned explanation; never changes the row identity or action gate.
   var presentation=NewConfiguredInventoryItemProjection.FromConfirmedRow(entry.RawKey,entry.Quantity);
   var hint=new MobileCombatHudHint{Name="ReadonlyInventoryIdentityHint",PresentationBlocked=()=>
   {
    var actual=current();
    return !IsVisibleInTree()||IsQueuedForDeletion()||button.IsQueuedForDeletion()||lease!=rowGeneration||actual is null||
     !SameIconOwner(owner,actual)||state.Status!="Confirmed"||!ReferenceEquals(state.Display(actual),snapshot)||page!=openedPage||!state.IsOpen;
   }};button.AddChild(hint);
   string title=presentation.HasVerifiedDirectoryEntry?presentation.PlainLabel:$"未映射库存项 × {entry.Quantity}";
   hint.Present($"{title}\n库存键：{entry.RawKey}\n只读已接纳快照；Tab选择，Enter或单击查看详情，不改变物品。",false);
   button.Pressed+=()=>
   {
    var actual=current();var shown=state.Display(actual);
    if(!IsVisibleInTree()||lease!=rowGeneration||actual is null||!SameIconOwner(owner,actual)||state.Status!="Confirmed"||!ReferenceEquals(shown,snapshot)||page!=openedPage||!state.IsOpen)return;
    OpenDetail(actual,snapshot,entry.RawKey,entry.Quantity);
   };
  }
 }
 private Control CreateDetailRows()
 {
  var layer=new Control{Name="ConfirmedInventoryDetailButtons",Size=new(440,320),MouseFilter=MouseFilterEnum.Ignore};rows.GetParent().AddChild(layer);return layer;
 }
 private void OpenDetail(NewInventoryClientOwner owner,NewInventoryReadSnapshot snapshot,string key,int quantity)
 {
  CloseDetail();detailOwner=owner;detailSnapshot=snapshot;detailPage=page;long own=detailGeneration;
  var row=NewConfiguredInventoryItemProjection.FromConfirmedRow(key,quantity);
  // Read and parse this local asset before CreateFromJson allocates/attaches a
  // native view. A missing or syntactically broken JSON must not strand an
  // unassigned child. Protocol/snapshot/row validation stays outside this catch.
  string json;
  try
  {
   json=SourceUiResourceAssets.ReadJson("res://assets/ui/source/LegacyItemTips.json");
   using var parsed=System.Text.Json.JsonDocument.Parse(json);
  }
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException)
  {
   detailResourceNotice="详情资源不可用，请恢复客户端资源后重试（已确认库存不变）";
   Render();return;
  }
  detail=SourcePrefabView.CreateFromJson(this,"LegacyItemTips",json,exclusiveTextureLifetime:true);detail.ShowRoot();detail.MouseFilter=MouseFilterEnum.Stop;
  foreach(var label in SourcePrefabView.Descendants(detail).OfType<Label>())SourcePrefabView.SetSourceText(label,"");
  foreach(var (_,button) in detail.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.None;}
  foreach(string name in new[]{"$btnGrid?","$itemIcon","$miJiAttr","$LinshiEquipInfo","$LinshiAttList","$priceObj"})detail.SetVisible(name,false);
  PresentDetailIcon(row);
  detail.SetText("$itemName",row.DisplayName);detail.SetText("bagCount","已确认数量:");detail.SetText("$itemCount_Bag",row.Quantity.ToString());
  if(detail.Component<Label>("$itemName") is{} title){title.ClipText=true;title.TooltipText=row.DisplayName;}
  if(detail.Component<Label>("$itemCount_Bag") is{} count&&row.Quantity.ToString().Length>6)count.AddThemeFontSizeOverride("font_size",14);
  detail.SetText("$itemFlagInfo","只读已确认快照；不是使用/装备权限");
  if(detail.Component<Label>("$itemDes") is{} text)
  {
   var parent=(Control)text.GetParent();var at=text.Position;var content=new Control{Name="ReadonlyItemDetailText",Position=at,MouseFilter=MouseFilterEnum.Ignore};parent.AddChild(content);text.Reparent(content,false);text.Position=Vector2.Zero;text.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   string originalDescription=string.IsNullOrWhiteSpace(row.OriginalDescription)?"原版说明暂无已核验资料，不推测。":$"原版资料（不代表当前玩法效果）：\n{SourcePrefabView.PlainSourceText(row.OriginalDescription,"NpcName","PlayerName")}";
   detailDescriptionLabel=text;detailReadKey=key;
   detailDescriptionBase=$"{row.PlainLabel}\n{row.SourceDescription}\n{NewInventoryOriginalSlotProjection.Describe(key)}\n{NewInventoryOriginalRequirementsProjection.Describe(key)}\n{levelReadout(owner,key)}\n{originalDescription}\n未接入耐久/售价/装备属性，不推测。关闭返回背包。"+(detailResourceNotice.Length>0?"\n"+detailResourceNotice:"");
   SourcePrefabView.SetSourceText(text,detailDescriptionBase);
   detail.MakeScroll(parent,new Rect2(at,new Vector2(text.Size.X,220)),content,"ReadonlyItemDetailScroll");
  }
  if(NewMobileItemDirectory.TryResolve(key,out var item)&&item is{SourcePrototypeAndIconJoinVerified:true,Metadata:{} metadata})
  {detail.SetText("Class","源分类:");detail.SetText("$itemClass",$"{metadata.Class}/{metadata.SubClass}/{metadata.ThirdClass}");detail.SetText("Stack","源叠加:");detail.SetText("$itemStack",metadata.Stack.ToString());}
  // This is the original dynamic action template, not an original GS equip
  // command. Its NEW label opens only the existing fresh-read/confirmation page.
  if(trainingEnabled()&&NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,snapshot,key))
  {
   detail.SetVisible("$btnGrid?",true);detail.SetText("$name","NEW 装备页");
   var action=detail.At<Button>("$pitchPoint/$btnGrid?/template")??throw new InvalidDataException("source_item_details_action_template_missing");
   action.Name="ReadonlyItemTrainingEquipment";action.Disabled=TrainingOutcomeBlocked;action.TooltipText="读取这一件训练武器的服务端状态；不会自动装备或确认";
   action.Pressed+=()=>
   {
    var actual=current();var shown=state.Display(actual);
    if(!IsVisibleInTree()||TrainingOutcomeBlocked||!state.IsOpen||own!=detailGeneration||detail is null||!detail.IsVisibleInTree()||actual is null||detailOwner is null||!SameIconOwner(detailOwner,actual)||page!=detailPage||!ReferenceEquals(shown,detailSnapshot)||!ReferenceEquals(shown,snapshot)||!trainingEnabled()||!NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,shown,key))return;
    if(NewTrainingInventoryRootReadout.Join(state.Status,shown,trainingSnapshot(),key,TrainingOutcomeBlocked,false,false,trainingAgreement(),trainingKillExperience()) is null&&trainingReadRefresh is not null)
    {
     if(trainingReadBlock().Length!=0)return;
     // Retire this exact detail generation before the callback; old signals cannot replay it.
     CloseDetail();trainingReadRefresh();return;
    }
    trainingOpen?.Invoke();
   };
  }
  var closeButton=detail.Bind("$closeBg",()=>{if(own==detailGeneration&&detail is not null)CloseDetail(restoreFocus:true);},"ReadonlyItemDetailsBack")??throw new InvalidDataException("source_item_details_close_missing");closeButton.Disabled=false;
  // Hide only the bag presentation, not its admitted snapshot or outer modal.
  // This also prevents the NEW bag rows (Z4090) drawing through the original tip.
  var openingFocus=GetViewport().GuiGetFocusOwner();
  detailReturnFocus=ReferenceEquals(openingFocus,inventoryQuery)||openingFocus is Button&&ReferenceEquals(openingFocus.GetParent(),detailRows)?openingFocus:null;
  detailReturnRowGeneration=rowGeneration;
  source.Hide();PresentTrainingRootReadout();if(TrainingOutcomeBlocked)PresentTrainingOutcomeUnknownDetail();
 }
 // Refresh this read-only join when either snapshot changes, not only when details open.
 private void PresentTrainingRootReadout()
 {
  if(detailDescriptionLabel is not{} text||!GodotObject.IsInstanceValid(text)||text.IsQueuedForDeletion()||detailReadKey!=NewTrainingEquipmentProtocol.RawKey||detail is null)return;
  var actual=current();var bag=state.Display(actual);
  bool currentDetail=actual is not null&&detailOwner is not null&&SameIconOwner(actual,detailOwner)&&ReferenceEquals(bag,detailSnapshot)&&page==detailPage&&IsVisibleInTree()&&detail.IsVisibleInTree();
  // Main's supplier withholds snapshots while unknown/faulted/mutation-pending.
  var read=currentDetail?NewTrainingInventoryRootReadout.Join(state.Status,bag,trainingSnapshot(),detailReadKey,TrainingOutcomeBlocked,false,false,trainingAgreement(),trainingKillExperience()):null;
  string value=detailDescriptionBase+"\n"+(read?.Text??"NEW 训练登记尚未与该库存根核验；暂不显示装备及攻击输入数值。");
  if(read is null&&trainingReadRefresh is not null)
  {
   string blocked=trainingReadBlock();
   value+="\n手动返回当前背包并顺序读取背包、训练登记；跨请求不保证同一存档根，不会自动重试。"+(blocked.Length==0?"":"\n"+blocked);
   if(detail.At<Button>("$pitchPoint/$btnGrid?/template") is{} action)
   {detail.SetText("$name","重新读取背包与训练登记");action.Disabled=TrainingOutcomeBlocked||blocked.Length!=0;action.TooltipText="顺序只读，不保证跨请求原子；保留筛选，不操作物品。";}
  }
  else if(detail.At<Button>("$pitchPoint/$btnGrid?/template") is{} normal)
  {detail.SetText("$name","NEW 装备页");normal.Disabled=TrainingOutcomeBlocked;}
  if(text.Text!=value)SourcePrefabView.SetSourceText(text,value);
 }
 private void ReleaseDetailIcon()
 {
  // Clear the native drawing reference before disposing its owned texture.
  if(detailIcon is{} icon&&GodotObject.IsInstanceValid(icon)){icon.Clear();icon.Hide();}
  detailIcon=null;detailIconCache?.Dispose();detailIconCache=null;
 }
 private void PresentDetailIcon(NewInventoryItemPresentation row)
 {
  if(!row.HasVerifiedDirectoryEntry||detail is null)return;
  var host=detail.Object("$itemIcon");var sourceIcon=detail.Component<SourcePrefabImage>("$itemIcon");
  if(host is null||sourceIcon is null)return;
  try
  {
   detailIconCache=new NewInventorySourceIconCache();var loaded=detailIconCache.Resolve(row.RawKey);
   if(loaded is null)throw new InvalidDataException("verified_detail_icon_missing_directory_entry");
   // Keep the original source rectangle and depth; hide sample descendants.
   foreach(var child in host.GetChildren().OfType<CanvasItem>())child.Hide();
   detailIcon=new NewConfiguredInventorySourceIcon{Name="ReadonlyVerifiedDetailIcon",Position=sourceIcon.Position,Size=sourceIcon.Size,ZIndex=sourceIcon.ZIndex,ZAsRelative=sourceIcon.ZAsRelative};
   host.AddChild(detailIcon);detailIcon.SetSource(loaded);host.Show();
  }
  catch(Exception e)when(e is IOException or InvalidDataException)
  {
   ReleaseDetailIcon();host.Hide();
   detailResourceNotice="已确认名称和数量不变；此物品的来源图标资源不可用。";
  }
 }

}
