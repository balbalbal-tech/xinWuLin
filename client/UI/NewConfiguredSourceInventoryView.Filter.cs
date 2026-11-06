using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
namespace Jianxia2.Client.UI;

public partial class NewConfiguredSourceInventoryView
{
 private LineEdit inventoryQuery=null!;
 private OptionButton inventoryOrder=null!;
 private string inventoryFilter="";
 private int inventorySort;
 private NewInventoryReadSnapshot? filterSnapshot;
 private NewInventoryReadRow[] filteredEntries=[];

 private void BuildInventoryFilter(VBoxContainer body)
 {
  // NEW display-only tools, not the original inventory arrange/split commands.
  var bar=new HBoxContainer{Name="ReadonlyInventoryFilter",MouseFilter=MouseFilterEnum.Stop};body.AddChild(bar);
  inventoryQuery=new LineEdit{Name="ReadonlyInventorySearch",PlaceholderText="搜索名称或库存键",MaxLength=128,ClearButtonEnabled=true,SizeFlagsHorizontal=SizeFlags.ExpandFill,CustomMinimumSize=new(280,32),TooltipText="NEW只读搜索；按已验证名称或原始库存键匹配，不改变库存"};bar.AddChild(inventoryQuery);
  inventoryOrder=new OptionButton{Name="ReadonlyInventoryOrder",CustomMinimumSize=new(140,32),TooltipText="仅改变显示顺序，不整理或移动服务器物品"};bar.AddChild(inventoryOrder);
  inventoryOrder.AddItem("原顺序",0);inventoryOrder.AddItem("数量↓",1);inventoryOrder.AddItem("数量↑",2);
  inventoryQuery.TextChanged+=text=>
  {
   string value=text.Trim();if(value==inventoryFilter)return;
   inventoryFilter=value;InventoryFilterChanged();
  };
  inventoryOrder.ItemSelected+=index=>
  {
   if(index is <0 or >2||inventorySort==(int)index)return;
   inventorySort=(int)index;InventoryFilterChanged();
  };
 }

 private void InventoryFilterChanged()
 {
  page=0;ClearInventoryFilterProjection();ClearDetailRows();Render();
 }
 private void ClearInventoryFilterProjection(){filterSnapshot=null;filteredEntries=[];}
 private void ResetInventoryFilter()
 {
  inventoryFilter="";inventorySort=0;inventoryQuery.Text="";inventoryOrder.Select(0);
  ClearInventoryFilterProjection();ClearDetailRows();
 }
 private NewInventoryReadRow[] InventoryDisplayEntries(NewInventoryReadSnapshot snapshot)
 {
  if(ReferenceEquals(snapshot,filterSnapshot))return filteredEntries;
  IEnumerable<NewInventoryReadRow> selected=snapshot.Entries;
  if(inventoryFilter.Length>0)
   selected=selected.Where(entry=>entry.RawKey.Contains(inventoryFilter,StringComparison.OrdinalIgnoreCase)||
    NewConfiguredInventoryItemProjection.FromConfirmedRow(entry.RawKey,entry.Quantity).DisplayName.Contains(inventoryFilter,StringComparison.OrdinalIgnoreCase));
  // LINQ ordering is stable: equal quantities keep the confirmed source order.
  if(inventorySort==1)selected=selected.OrderByDescending(entry=>entry.Quantity);
  else if(inventorySort==2)selected=selected.OrderBy(entry=>entry.Quantity);
  filteredEntries=selected.ToArray();filterSnapshot=snapshot;return filteredEntries;
 }
}
