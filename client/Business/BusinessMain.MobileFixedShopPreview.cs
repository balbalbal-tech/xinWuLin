using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private MobileBootstrapClient? _shownFixedShopOwner;
    private object? _shownFixedShopIdentity;
    private MobileBootstrapClient? _fixedShopStatusOwner;
    private string _fixedShopStatus="";
    private void ProcessMobileFixedShopPreview()
    {
        var owner=_mobile;
        if(_mobileExiting||_leaving||_logoutPending||_mobileConnecting||MobileHeroActionsBlocked)
        {
            owner?.CloseFixedShopPreview();_shownFixedShopOwner?.CloseFixedShopPreview();
            _ui.CloseFixedShopPreview();_shownFixedShopOwner=null;_shownFixedShopIdentity=null;return;
        }
        if(_shownFixedShopOwner is {} shown&&(!ReferenceEquals(owner,shown)||MobileHeroActionsBlocked||
            _shownFixedShopIdentity is {} old&&!_ui.FixedShopPreviewCurrent(old)))
        {
            shown.CloseFixedShopPreview();_ui.CloseFixedShopPreview();
            _shownFixedShopOwner=null;_shownFixedShopIdentity=null;
        }
        if(owner is null||MobileHeroActionsBlocked)return;
        var state=owner.FixedShopPreview;
        if(!ReferenceEquals(owner,_fixedShopStatusOwner)){_fixedShopStatusOwner=owner;_fixedShopStatus="";}
        if(state is not null&&state.Status!=_fixedShopStatus)
        {
            _fixedShopStatus=state.Status;
            if(state.Status is "timeout" or "retired" or "target_retired" or "capability_mismatch")
                _ui.SetAdventureNotice("只读商店预览已取消或不可用；未进行任何交易。",prominent:true);
        }
        var snapshot=state?.Page;
        if(snapshot is null)
        {
            if(ReferenceEquals(owner,_shownFixedShopOwner))
            {_ui.CloseFixedShopPreview();_shownFixedShopOwner=null;_shownFixedShopIdentity=null;}
            return;
        }
        if(ReferenceEquals(snapshot.ViewIdentity,_shownFixedShopIdentity))return;
        if(_ui.ShowFixedShopPreview(snapshot,
            (index,identity)=>ReferenceEquals(_mobile,owner)&&owner.TryPageFixedShopPreview(index,identity),
            identity=>{owner.CloseFixedShopPreview(identity);_shownFixedShopOwner=null;_shownFixedShopIdentity=null;}))
        {_shownFixedShopOwner=owner;_shownFixedShopIdentity=snapshot.ViewIdentity;}
        else owner.CloseFixedShopPreview(snapshot.ViewIdentity); // another modal owns input; never reopen later
    }
}
