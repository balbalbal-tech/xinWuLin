using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileTestPreparationSelection;
    private string _mobileTestPreparationSignature="";
    private void OpenMobileTestPreparation(MobileNpcSelection selected)
    {
        if(!MobileStarter261OwnerCurrent(selected))return;
        // Keep the actual current task menu for the coordinator's correlated Close; no competing close/query writes.
        CloseMobileStarter261(closeServer:false);
        _mobileTestPreparationSelection=selected;_mobileTestPreparationSignature="";
        if(!selected.Owner.TryBeginTestPreparation())
        { _mobileTestPreparationSelection=null;_ui.SetStatus("一键准备未启动：请停稳后重新与野叟交谈。");return; }
        RenderMobileTestPreparation(selected);
    }
    private void CloseMobileTestPreparation()
    {
        _mobileTestPreparationSelection?.Owner.CancelTestPreparation();
        _mobileTestPreparationSelection=null;_mobileTestPreparationSignature="";
        _ui.CloseMobileTestPreparation();
    }
    private void ProcessMobileTestPreparation()
    {
        if(_mobileTestPreparationSelection is not{} selected)return;
        if(_mobileExiting||_leaving||_logoutPending||!ReferenceEquals(_mobile,selected.Owner)||!_ui.MobileTestPreparationOpen)
        {CloseMobileTestPreparation();return;}
        selected.Owner.AdvanceTestPreparation();RenderMobileTestPreparation(selected);
    }
    private void RenderMobileTestPreparation(MobileNpcSelection selected)
    {
        var snapshot=selected.Owner.TestPreparation;
        string signature=snapshot.Status+":"+snapshot.Step+":"+snapshot.Error+":"+string.Join(";",snapshot.Confirmed);
        if(signature==_mobileTestPreparationSignature)return;_mobileTestPreparationSignature=signature;
        _ui.ShowMobileTestPreparation(snapshot,()=>
        {
            if(ReferenceEquals(_mobileTestPreparationSelection,selected))CloseMobileTestPreparation();
        });
    }
}
