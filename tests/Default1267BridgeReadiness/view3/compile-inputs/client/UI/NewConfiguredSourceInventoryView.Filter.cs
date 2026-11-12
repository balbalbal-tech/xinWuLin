using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
namespace Jianxia2.Client.UI;

public partial class NewConfiguredSourceInventoryView
{
 private LineEdit inventoryQuery=null!;
 private OptionButton inventoryOrder=null!,inventoryCategory=null!;
 private uint[] inventorySourceClasses=[];
 private int inventoryCategoryIndex;
 private string inventoryFilter="";
 private int inventorySort;
 private NewInventoryReadSnapshot? filterSnapshot;
 private NewInventoryReadRow[] filteredEntries=[];
 private LineEdit.TextSubmittedEventHandler? inventorySubmit;
 private long inventorySubmitGeneration;
 private long inventoryInputGeneration;
 private NewInventoryClientOwner? inventoryInputOwner;
 private LineEdit.TextChangedEventHandler? inventoryChanged;
 private OptionButton.ItemSelectedEventHandler? inventoryCategoryChanged,inventoryOrderChanged;

 public override void _UnhandledKeyInput(InputEvent input)
 {
  // NEW local search shortcut. Hidden details/retired owners cannot take focus.
  if(input is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.F,CtrlPressed:true,AltPressed:false,MetaPressed:false,ShiftPressed:false}||
   !IsVisibleInTree()||inventoryQuery is null||!inventoryQuery.IsVisibleInTree()||state.Display(current()) is null)return;
  inventoryQuery.GrabFocus();inventoryQuery.Edit();inventoryQuery.SelectAll();GetViewport().SetInputAsHandled();
 }

 private void BuildInventoryFilter(VBoxContainer body)
 {
  // NEW display-only tools, not the original inventory arrange/split commands.
  var bar=new HBoxContainer{Name="ReadonlyInventoryFilter",MouseFilter=MouseFilterEnum.Stop};body.AddChild(bar);
  inventoryQuery=new LineEdit{Name="ReadonlyInventorySearch",PlaceholderText="名称/库存键；#编号精确",MaxLength=128,ClearButtonEnabled=true,KeepEditingOnTextSubmit=true,SizeFlagsHorizontal=SizeFlags.ExpandFill,CustomMinimumSize=new(120,32),TooltipText="NEW只读搜索（Ctrl+F，Enter查看唯一结果）；名称/裸数字按原规则；#1009、物品:1009、物品：1009、id:1009 精确匹配已验证原型，非法编号无匹配；不改变库存"};bar.AddChild(inventoryQuery);
  inventoryCategory=new OptionButton{Name="ReadonlyInventoryCategory",CustomMinimumSize=new(136,32),TooltipText="NEW只读来源分类；数字直接来自已验证目录，未映射键单独保留，不推测用途或操作权限"};bar.AddChild(inventoryCategory);
  inventoryCategory.AddItem("全部分类");inventoryCategory.AddItem("未映射");
  inventorySourceClasses=NewMobileItemDirectory.Entries.Values.Where(entry=>entry is{SourcePrototypeAndIconJoinVerified:true,Metadata:not null}).Select(entry=>entry.Metadata!.Class).Distinct().Order().ToArray();
  foreach(uint sourceClass in inventorySourceClasses)inventoryCategory.AddItem($"源分类 {sourceClass}");
  inventoryOrder=new OptionButton{Name="ReadonlyInventoryOrder",CustomMinimumSize=new(112,32),TooltipText="仅改变显示顺序，不整理或移动服务器物品"};bar.AddChild(inventoryOrder);
  inventoryOrder.AddItem("原顺序",0);inventoryOrder.AddItem("数量↓",1);inventoryOrder.AddItem("数量↑",2);
  // NEW local display reset. Never refreshes or mutates the admitted inventory.
  var reset=new Button{Name="ReadonlyInventoryResetFilter",Text="重置",CustomMinimumSize=new(56,32),TooltipText="清除只读搜索、分类和排序，返回首页；不发送请求"};bar.AddChild(reset);
  reset.Pressed+=()=>
  {
   if(!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(current()) is null)return;
   page=0;ResetInventoryFilter();Render();
  };
 }

 private void RetireInventoryFilterInputs()
 {
  inventoryInputGeneration=checked(inventoryInputGeneration+1);inventoryInputOwner=null;
  if(inventoryChanged is{} text&&inventoryQuery is not null&&GodotObject.IsInstanceValid(inventoryQuery))inventoryQuery.TextChanged-=text;
  if(inventoryCategoryChanged is{} category&&inventoryCategory is not null&&GodotObject.IsInstanceValid(inventoryCategory))inventoryCategory.ItemSelected-=category;
  if(inventoryOrderChanged is{} order&&inventoryOrder is not null&&GodotObject.IsInstanceValid(inventoryOrder))inventoryOrder.ItemSelected-=order;
  inventoryChanged=null;inventoryCategoryChanged=null;inventoryOrderChanged=null;
 }
 private void BindInventoryFilterInputs()
 {
  var owner=current();if(owner is null||!IsVisibleInTree()||!source.IsVisibleInTree()||state.Display(owner) is null){RetireInventoryFilterInputs();return;}
  if(inventoryInputOwner is{} previous&&SameIconOwner(previous,owner))return;
  RetireInventoryFilterInputs();inventoryInputOwner=owner;long own=inventoryInputGeneration;
  bool Active(Control control)
  {
   if(own!=inventoryInputGeneration||!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsVisibleInTree()||!GodotObject.IsInstanceValid(source)||!source.IsVisibleInTree()||!GodotObject.IsInstanceValid(control)||control.IsQueuedForDeletion()||!control.IsVisibleInTree())return false;
   var actual=current();return actual is not null&&SameIconOwner(owner,actual)&&state.Display(actual) is not null;
  }
  inventoryChanged=text=>
  {
   if(!Active(inventoryQuery)||inventoryQuery.Text!=text)return;
   string value=text.Trim();if(value==inventoryFilter)return;
   inventoryFilter=value;InventoryFilterChanged();
  };
  inventoryCategoryChanged=index=>
  {
   if(!Active(inventoryCategory)||index<0||index>=inventoryCategory.ItemCount||inventoryCategory.Selected!=index||inventoryCategoryIndex==(int)index)return;
   inventoryCategoryIndex=(int)index;InventoryFilterChanged();
  };
  inventoryOrderChanged=index=>
  {
   if(!Active(inventoryOrder)||index is <0 or >2||inventoryOrder.Selected!=index||inventorySort==(int)index)return;
   inventorySort=(int)index;InventoryFilterChanged();
  };
  inventoryQuery.TextChanged+=inventoryChanged;inventoryCategory.ItemSelected+=inventoryCategoryChanged;inventoryOrder.ItemSelected+=inventoryOrderChanged;
 }

 private void InventoryFilterChanged()
 {
  page=0;ClearInventoryFilterProjection();ClearDetailRows();Render();
 }
 private void ClearInventoryFilterProjection(){RetireInventoryFilterInputs();RetireInventorySubmit();filterSnapshot=null;filteredEntries=[];}
 private void ResetInventoryFilter()
 {
  inventoryFilter="";inventorySort=0;inventoryQuery.Text="";inventoryOrder.Select(0);inventoryCategoryIndex=0;inventoryCategory.Select(0);
  ClearInventoryFilterProjection();ClearDetailRows();
 }
 private NewInventoryReadRow[] InventoryDisplayEntries(NewInventoryReadSnapshot snapshot)
 {
  BindInventoryFilterInputs();
  if(ReferenceEquals(snapshot,filterSnapshot))return filteredEntries;
  IEnumerable<NewInventoryReadRow> selected=snapshot.Entries;
  if(inventoryCategoryIndex>0)selected=selected.Where(entry=>InventoryCategoryMatches(entry.RawKey));
  if(inventoryFilter.Length>0)
   selected=selected.Where(entry=>NewInventoryLocalQuery.Matches(entry.RawKey,entry.Quantity,inventoryFilter));
  // LINQ ordering is stable: equal quantities keep the confirmed source order.
  if(inventorySort==1)selected=selected.OrderByDescending(entry=>entry.Quantity);
  else if(inventorySort==2)selected=selected.OrderBy(entry=>entry.Quantity);
  filteredEntries=selected.ToArray();filterSnapshot=snapshot;BindInventorySubmit(snapshot);return filteredEntries;
 }
 // NEW local navigation only. Every projection owns its own submit callback.
 private void RetireInventorySubmit()
 {
  inventorySubmitGeneration=checked(inventorySubmitGeneration+1);
  if(inventorySubmit is{} old&&inventoryQuery is not null&&GodotObject.IsInstanceValid(inventoryQuery))inventoryQuery.TextSubmitted-=old;
  inventorySubmit=null;
 }
 private void BindInventorySubmit(NewInventoryReadSnapshot snapshot)
 {
  RetireInventorySubmit();
  if(inventoryFilter.Length==0||filteredEntries.Length!=1||current() is not{} owner)return;
  long own=inventorySubmitGeneration;string expected=inventoryFilter;var row=filteredEntries[0];
  inventorySubmit=submitted=>
  {
   if(own!=inventorySubmitGeneration||!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsVisibleInTree()||
    inventoryQuery is null||!GodotObject.IsInstanceValid(inventoryQuery)||inventoryQuery.IsQueuedForDeletion()||!inventoryQuery.IsVisibleInTree()||!inventoryQuery.HasFocus()||
    submitted.Trim()!=expected||inventoryQuery.Text.Trim()!=expected||inventoryFilter!=expected||!state.IsOpen||state.Status!="Confirmed")return;
   var actual=current();
   if(actual is null||!SameIconOwner(owner,actual)||!ReferenceEquals(state.Display(actual),snapshot))return;
   OpenDetail(actual,snapshot,row.RawKey,row.Quantity);
  };
  inventoryQuery.TextSubmitted+=inventorySubmit;
 }
 private bool InventoryCategoryMatches(string rawKey)
 {
  uint? sourceClass=NewMobileItemDirectory.TryResolve(rawKey,out var entry)&&entry is{SourcePrototypeAndIconJoinVerified:true,Metadata:{} metadata}?metadata.Class:null;
  return inventoryCategoryIndex==1?sourceClass is null:sourceClass==inventorySourceClasses[inventoryCategoryIndex-2];
 }

}
