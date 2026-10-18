using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileTestSupplySelection;
    private string _mobileTestSupplySignature="";
    private void OpenMobileTestSupply(MobileNpcSelection selected)
    {
        if(!MobileStarter261OwnerCurrent(selected))return;
        // The coordinator closes the current task menu and waits for its correlated acknowledgement.
        CloseMobileStarter261(closeServer:false);
        _mobileTestSupplySelection=selected;_mobileTestSupplySignature="";
        if(!selected.Owner.TryBeginTestSupply())
        { _mobileTestSupplySelection=null;_ui.SetStatus("测试补给未启动：请等待其他操作结束，停稳后重新与野叟交谈。");return; }
        RenderMobileTestSupply(selected);
    }
    private void CloseMobileTestSupply()
    {
        _mobileTestSupplySelection?.Owner.CancelTestSupply();
        _mobileTestSupplySelection=null;_mobileTestSupplySignature="";
        _ui.CloseMobileTestSupply();
    }
    private void ProcessMobileTestSupply()
    {
        if(_mobileTestSupplySelection is not{} selected)return;
        if(_mobileExiting||_leaving||_logoutPending||!ReferenceEquals(_mobile,selected.Owner)||!_ui.MobileTestSupplyOpen)
        {CloseMobileTestSupply();return;}
        selected.Owner.AdvanceTestSupply();RenderMobileTestSupply(selected);
    }
    private void RenderMobileTestSupply(MobileNpcSelection selected)
    {
        var snapshot=selected.Owner.TestSupply;
        string signature=snapshot.Status+":"+snapshot.Step+":"+snapshot.Error+":"+string.Join(";",snapshot.Confirmed);
        if(signature==_mobileTestSupplySignature)return;_mobileTestSupplySignature=signature;
        _ui.ShowMobileTestSupply(snapshot,()=>
        {
            if(ReferenceEquals(_mobileTestSupplySelection,selected))CloseMobileTestSupply();
        });
    }
}
