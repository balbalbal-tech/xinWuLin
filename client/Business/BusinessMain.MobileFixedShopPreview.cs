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
            // Consume every terminal status, including Host refusal reasons.
            // Never leave a loading notice or render untrusted server text as UI.
            string? notice=state.Status switch
            {
                "loading"=>"正在读取 GS 商店来源预览；交易未启用。",
                "open"=>"只读来源预览已加载；价格与货币未知，交易未启用。",
                "closed"=>"只读商店预览已关闭；未进行任何交易。",
                "ready" or "negotiating" or "disabled"=>null,
                "no_capabilities"=>"当前地图没有可用的只读商店预览；交易未启用。",
                _=>"只读商店预览已结束或被拒绝，请确认目标与距离；未进行任何交易。"
            };
            if(notice is not null)_ui.SetAdventureNotice(notice,prominent:state.Status!="open"&&state.Status!="closed");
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
