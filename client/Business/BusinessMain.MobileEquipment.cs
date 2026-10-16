using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void InitializeMobileEquipment()=>_ui.MobileEquipmentRequested+=(state,item)=>
    {
        if(_mobile is not {EnableEquipmentPreview:true} owner||!ReferenceEquals(state,owner.EquipmentState)||!_ui.MobileEquipmentOpen)return;
        if(!owner.RequestEquipment(state,item))_ui.SetMobileBootstrapNotice("装备操作未发出，请等待同步后重试");
        _ui.ObserveMobileEquipment(state,owner.Presentation.CurrentCash);
    };
    private void ProcessMobileEquipment()
    {
        if(!_ui.MobileEquipmentOpen)return;
        if(_mobile is not {EnableEquipmentPreview:true,Phase:MobileBootstrapPhase.InMap,EquipmentState:{Active:true} state} owner){_ui.ResetMobileEquipment();return;}
        _ui.ObserveMobileEquipment(state,owner.Presentation.CurrentCash);
    }
    private bool MobileEquipmentInput(InputEvent input)
    {
        if(_mobile is not {EnableEquipmentPreview:true} owner||input is not InputEventKey {Pressed:true,Echo:false} key||_ui.TextFocused)return false;
        if(key.Keycode==Key.Escape&&_ui.MobileEquipmentOpen){_ui.ResetMobileEquipment();GetViewport().SetInputAsHandled();return true;}
        if(key.Keycode is not (Key.I or Key.F4))return false;
        if(_ui.MobileEquipmentOpen)_ui.ResetMobileEquipment();
        else if(owner.Phase==MobileBootstrapPhase.InMap&&owner.EquipmentState is {Active:true} state)_ui.ShowMobileEquipment(state,owner.Presentation.CurrentCash);
        GetViewport().SetInputAsHandled();return true;
    }
}
