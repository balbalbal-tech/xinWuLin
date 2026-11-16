using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private Button? _storageSortPreviewButton;
    private PopupPanel? _storageSortPreviewPopup;
    private SourcePrefabView? _storageSortPreviewPanel;
    private OrdinaryBagSortPreview? _storageSortPreview;
    private long _storageSortPreviewEpoch,_storageSortPreviewRender;
    private void CloseStorageSortPreview()
    {
        _storageSortPreviewEpoch++;_storageSortPreview=null;
        var popup=_storageSortPreviewPopup;_storageSortPreviewPopup=null;
        if(popup is not null&&GodotObject.IsInstanceValid(popup)){popup.Hide();popup.QueueFree();}
    }
    private void ResetStorageSortPreview()
    {
        var button=_storageSortPreviewButton;_storageSortPreviewButton=null;_storageSortPreviewPanel=null;
        CloseStorageSortPreview();
        if(button is not null&&GodotObject.IsInstanceValid(button)){button.Disabled=true;button.Hide();button.QueueFree();}
    }
    private void BindStorageSortPreview(SourcePrefabView panel,Control bag)
    {
        var button=new Button{Name="OrdinaryBagSortPreview",Text="只读排序预览",Position=new(108,457),Size=new(150,58),FocusMode=FocusModeEnum.All,Disabled=true,
            TooltipText="NEW：只在已占用的合格格位内预览排序，不移动、不压紧、不增加空格。"};
        _storageSortPreviewPanel=panel;_storageSortPreviewButton=button;
        bool Bound()=>ReferenceEquals(panel,_storageSortPreviewPanel)&&ReferenceEquals(button,_storageSortPreviewButton)&&
            ReferenceEquals(panel,_storagePanel)&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion();
        button.Pressed+=()=>
        {
            if(!Bound()||button.Disabled||!StorageSelectionPanelCurrent(panel)||_storageUiBusy||!_storageUiFresh)return;
            var state=_storageUiState;long render=_storageRenderEpoch;
            var plan=OrdinaryBagSortPreview.Create(state);if(plan is null)return;
            long epoch=_storageSortPreviewEpoch+1;
            CloseStorageSortPreview();if(epoch!=_storageSortPreviewEpoch)return;
            bool Current()=>Bound()&&epoch==_storageSortPreviewEpoch&&render==_storageRenderEpoch&&
                StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh&&plan.Matches(_storageUiState);
            if(!Current())return;
            var popup=new PopupPanel{Name="OrdinaryBagSortPreviewPopup",Title="NEW仓库侧行囊排序（只读）",Size=new(620,420),Theme=Theme};
            void RetireLocal()
            {
                if(ReferenceEquals(popup,_storageSortPreviewPopup))CloseStorageSortPreview();
                else if(GodotObject.IsInstanceValid(popup)&&!popup.IsQueuedForDeletion()){popup.Hide();popup.QueueFree();}
            }
            _storageSortPreview=plan;_storageSortPreviewPopup=popup;_storageSortPreviewRender=render;panel.AddChild(popup);
            if(!Current()){RetireLocal();return;}
            var column=new VBoxContainer();popup.AddChild(column);
            if(!Current()){RetireLocal();return;}
            var text=new RichTextLabel{BbcodeEnabled=false,FitContent=false,ScrollActive=true,SelectionEnabled=true,ContextMenuEnabled=false,
                SizeFlagsVertical=SizeFlags.ExpandFill,CustomMinimumSize=new(320,280),Text=plan.Describe()};
            column.AddChild(text);if(!Current()){RetireLocal();return;}
            var close=new Button{Text="关闭预览（无操作）",FocusMode=FocusModeEnum.All,CustomMinimumSize=new(0,36)};
            close.Pressed+=()=>{if(epoch==_storageSortPreviewEpoch&&ReferenceEquals(popup,_storageSortPreviewPopup))CloseStorageSortPreview();};
            column.AddChild(close);if(!Current()){RetireLocal();return;}
            popup.PopupCenteredClamped(new Vector2I(620,420),.85f);
        };
        panel.TreeExiting+=()=>{if(ReferenceEquals(panel,_storageSortPreviewPanel))ResetStorageSortPreview();};
        bag.AddChild(button);
        if(!Bound()&&GodotObject.IsInstanceValid(button))button.QueueFree();
    }
    private void RefreshStorageSortPreview()
    {
        var button=_storageSortPreviewButton;var panel=_storageSortPreviewPanel;
        if(button is null||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
        bool current=StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh;
        if(!current||_storageSortPreview is{} plan&&(!plan.Matches(_storageUiState)||_storageSortPreviewRender!=_storageRenderEpoch))CloseStorageSortPreview();
        if(!ReferenceEquals(button,_storageSortPreviewButton)||!ReferenceEquals(panel,_storageSortPreviewPanel))return;
        current=StorageSelectionPanelCurrent(panel)&&!_storageUiBusy&&_storageUiFresh;
        button.Disabled=!current||_storageUiState is null;
    }
}
