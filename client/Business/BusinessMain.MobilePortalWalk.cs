using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private void InitializeMobilePortalWalk() => _ui.MobilePortalWalkRequested += WalkToMobilePortal;

    private bool WalkToMobilePortal(MobileMapPresentation expectedMap)
    {
        if (_mobile is not { } owner || _mobileExiting || _leaving || _logoutPending ||
            MobileHeroActionsBlocked || !_mobileRepeatedEnabled || !_adventure.HeroReady ||
            _ui.Page != "adventure" || !_ui.MobileMapTravelGuideOpen || owner.Presentation.Map != expectedMap)
            return false;
        if (!owner.RequestWalkToCurrentPortal(expectedMap))
        {
            _ui.SetMobileBootstrapNotice("未开始门户步行：当前状态不允许，或实际可通行路线不可用；不会用直线或瞬移代替。可关闭说明后自行移动。");
            return false;
        }
        CancelMobileNpcApproach();
        // The existing MobilePathOperation is the only command owner. A new
        // ground/NPC path replaces it; death/owner retirement cannot restart it.
        _ui.SetMobileBootstrapNotice("已开始步行至本图门户。点击地面可改向，空格停止；转图由服务器校验，进入下一张图后不会自动继续。");
        return true;
    }
}
