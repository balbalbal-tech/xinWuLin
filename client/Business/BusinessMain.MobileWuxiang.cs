namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void CastMobileWuxiang()
    {
        if(!MobileCombatWindowFocused||!MobileTumoOwnerCurrent(_mobile)||MobileHeroActionsBlocked||!_ui.MobileTumoDemoOpen||_ui.TextFocused||_mobile is not{} owner)return;
        if(!owner.TryCastWuxiang())_ui.SetAdventureNotice("无相神功暂不可用：请停步、装备锡杖并等待冷却。",prominent:true);
        else _ui.SetAdventureNotice("无相神功请求已发出，等待服务器确认。NEW试用：100MP，有限吸收池1030，30秒，冷却120秒。",prominent:true);
        ObserveMobileRootHotbar(owner);
    }
}
