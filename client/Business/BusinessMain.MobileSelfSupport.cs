namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void CastMobileSelfSupport()
    {
        if(!MobileCombatWindowFocused||!MobileTumoOwnerCurrent(_mobile)||MobileHeroActionsBlocked||!_ui.MobileTumoDemoOpen||_ui.TextFocused||_mobile is not{} owner)return;
        if(!owner.TryCastSelfSupport())_ui.SetAdventureNotice("金钟罩暂不可用：请停步、装备单刀并等待冷却。",prominent:true);
        else _ui.SetAdventureNotice("金钟罩请求已发出，等待服务器确认。NEW试用：1MP，10秒内减伤20%，冷却60秒。",prominent:true);
        ObserveMobileRootHotbar(owner);
    }
}
