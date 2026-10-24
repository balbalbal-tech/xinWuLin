using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<int,string>? EquipmentDirectoryPageRequested;
    public event Action? EquipmentDirectoryClosed;
    private PanelContainer? _equipmentDirectoryPanel;
    private Button? _equipmentDirectoryPrevious,_equipmentDirectoryNext;
    private CombatTestEquipmentDirectoryPage? _equipmentDirectoryShown;
    public void ResetEquipmentDirectory()
    {
        if(_equipmentDirectoryPanel is{} panel&&GodotObject.IsInstanceValid(panel))panel.QueueFree();
        _equipmentDirectoryPanel=null;_equipmentDirectoryPrevious=_equipmentDirectoryNext=null;_equipmentDirectoryShown=null;
    }
    public void SetEquipmentDirectoryBusy(bool busy)
    {
        if(_equipmentDirectoryShown is not{} page)return;
        if(_equipmentDirectoryPrevious is{} previous&&GodotObject.IsInstanceValid(previous))previous.Disabled=busy||page.Page==0;
        if(_equipmentDirectoryNext is{} next&&GodotObject.IsInstanceValid(next))next.Disabled=busy||page.Page+1>=page.PageCount;
    }
    public void ShowEquipmentDirectory(CombatTestState state)
    {
        if(!CombatTestNpcOpen||state.EquipmentDirectory is not{} page||!CombatTestEquipmentDirectoryContract.ValidPage(page))return;
        ResetEquipmentDirectory();_equipmentDirectoryShown=page;
        var panel=new PanelContainer{Name="CombatTestEquipmentDirectory",Position=new(42,72),Size=new(900,600),ZIndex=240,ZAsRelative=false,MouseFilter=MouseFilterEnum.Stop};_equipmentDirectoryPanel=panel;AddChild(panel);
        var box=new VBoxContainer();panel.AddChild(box);
        box.AddChild(new Label{Text=$"配置装备目录 · {page.Page+1}/{page.PageCount} 页 · 共 {page.TotalDefinitions} 项（只读）"});
        box.AddChild(new Label{Text="目录收录不等于可领取或原版外观支持；领取仍使用原测试菜单。"});
        var scroll=new ScrollContainer{CustomMinimumSize=new(860,480),SizeFlagsVertical=SizeFlags.ExpandFill};box.AddChild(scroll);var rows=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(rows);
        foreach(var row in page.Entries)rows.AddChild(new Label{Text=CombatTestEquipmentDirectoryView.RowText(row),AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(820,54)});
        var buttons=new HBoxContainer();box.AddChild(buttons);_equipmentDirectoryPrevious=new Button{Text="上一页"};_equipmentDirectoryNext=new Button{Text="下一页"};var close=new Button{Text="关闭目录"};buttons.AddChild(_equipmentDirectoryPrevious);buttons.AddChild(_equipmentDirectoryNext);buttons.AddChild(close);
        void Request(int target){if(ReferenceEquals(_equipmentDirectoryShown,page)&&CombatTestNpcOpen)EquipmentDirectoryPageRequested?.Invoke(target,page.DirectorySha256);}
        _equipmentDirectoryPrevious.Pressed+=()=>Request(page.Page-1);_equipmentDirectoryNext.Pressed+=()=>Request(page.Page+1);close.Pressed+=()=>{ResetEquipmentDirectory();EquipmentDirectoryClosed?.Invoke();};SetEquipmentDirectoryBusy(false);
    }
}
