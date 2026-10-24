using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private MobileBootstrapClient? _shownFixedTextOwner;
    private object? _shownFixedTextIdentity;
    private MobileBootstrapClient? _fixedTextStatusOwner;
    private string _fixedTextStatus="";
    private void ProcessMobileFixedTextPreview()
    {
        var owner=_mobile;
        if(_mobileExiting||_leaving||_logoutPending||_mobileConnecting||MobileHeroActionsBlocked)
        {
            owner?.CloseFixedTextPreview();_shownFixedTextOwner?.CloseFixedTextPreview();
            _ui.CloseFixedTextPreview();_shownFixedTextOwner=null;_shownFixedTextIdentity=null;return;
        }
        if(_shownFixedTextOwner is {} shown&&(!ReferenceEquals(owner,shown)||MobileHeroActionsBlocked||
            _shownFixedTextIdentity is {} old&&!_ui.FixedTextPreviewCurrent(old)))
        {
            shown.CloseFixedTextPreview();_ui.CloseFixedTextPreview();
            _shownFixedTextOwner=null;_shownFixedTextIdentity=null;
        }
        if(owner is null||MobileHeroActionsBlocked)return;
        var state=owner.FixedTextPreview;
        if(!ReferenceEquals(owner,_fixedTextStatusOwner)){_fixedTextStatusOwner=owner;_fixedTextStatus="";}
        if(state is not null&&state.Status!=_fixedTextStatus)
        {
            _fixedTextStatus=state.Status;
            // Consume every terminal status, including Host refusal reasons.
            // Never leave a loading notice or render untrusted server text as UI.
            string? notice=state.Status switch
            {
                "loading"=>"正在读取 GS 原文只读预览；交易未启用。",
                "open"=>"只读原文预览已加载；非原 Talk 状态机；任务、回调与交易未启用。",
                "closed"=>"只读文本预览已关闭；未进行任何交易。",
                "ready" or "negotiating" or "disabled"=>null,
                "no_capabilities"=>"当前地图没有可用的只读文本预览；交易未启用。",
                _=>"只读文本预览已结束或被拒绝，请确认目标与距离；未进行任何交易。"
            };
            if(notice is not null)_ui.SetAdventureNotice(notice,prominent:state.Status!="open"&&state.Status!="closed");
        }
        var snapshot=state?.Page;
        if(snapshot is null)
        {
            if(ReferenceEquals(owner,_shownFixedTextOwner))
            {_ui.CloseFixedTextPreview();_shownFixedTextOwner=null;_shownFixedTextIdentity=null;}
            return;
        }
        if(ReferenceEquals(snapshot.ViewIdentity,_shownFixedTextIdentity))return;
        if(_ui.ShowFixedTextPreview(snapshot,
            identity=>{owner.CloseFixedTextPreview(identity);_shownFixedTextOwner=null;_shownFixedTextIdentity=null;}))
        {_shownFixedTextOwner=owner;_shownFixedTextIdentity=snapshot.ViewIdentity;}
        else owner.CloseFixedTextPreview(snapshot.ViewIdentity); // another modal owns input; never reopen later
    }
}
