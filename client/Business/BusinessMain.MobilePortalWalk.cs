using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly MobilePortalWalkControl _mobilePortalWalk = new();

    private void InitializeMobilePortalWalk()
    {
        _ui.MobilePortalWalkRequested += WalkToMobilePortal;
        _ui.MobilePortalWalkCancelRequested += CancelMobilePortalWalk;
        _ui.MobilePortalWalkStateProvider = ReadMobilePortalWalk;
    }

    private bool MobilePortalWalkContextCurrent(MobileMapPresentation expectedMap) =>
        _mobile is { } owner && !_mobileExiting && !_leaving && !_logoutPending &&
        !MobileHeroActionsBlocked && _mobileRepeatedEnabled && _adventure.HeroReady &&
        _ui.Page == "adventure" && owner.Presentation.Map == expectedMap;

    private MobilePortalWalkView ReadMobilePortalWalk(MobileMapPresentation expectedMap) =>
        MobilePortalWalkContextCurrent(expectedMap)
            ? _mobilePortalWalk.Read(_mobile, expectedMap) : new(MobilePortalWalkStatus.Unavailable);

    private bool WalkToMobilePortal(MobileMapPresentation expectedMap)
    {
        if (!MobilePortalWalkContextCurrent(expectedMap) || !_ui.MobileMapTravelGuideOpen || _mobile is not { } owner)
            return false;
        if (!_mobilePortalWalk.TryStart(owner, expectedMap))
        {
            _ui.SetMobileBootstrapNotice("未开始门户步行：当前状态不允许，或实际可通行路线不可用；不会用直线或瞬移代替。可关闭说明后自行移动。");
            return false;
        }
        CancelMobileNpcApproach();
        // The existing MobilePathOperation is the only command owner. A new
        // ground/NPC path replaces it; death/owner retirement cannot restart it.
        _ui.SetMobileBootstrapNotice("已开始步行至本图门户。地图说明中可查看状态或取消本次步行；关闭说明后点击地面可改向，空格停止。转图由服务器校验，进入下一张图后不会自动继续。");
        return true;
    }

    private bool CancelMobilePortalWalk(MobileMapPresentation expectedMap, MobilePathOperation expectedOperation)
    {
        if (!MobilePortalWalkContextCurrent(expectedMap) || !_ui.MobileMapTravelGuideOpen || _mobile is not { } owner ||
            !_mobilePortalWalk.TryCancel(owner, expectedMap, expectedOperation)) return false;
        // Never clear NPC approach here: a newer NPC route is not ours to cancel.
        _ui.SetMobileBootstrapNotice("本次门户步行已取消。需要继续时可在地图说明中重新点击步行；不会自动恢复。");
        return true;
    }
}
