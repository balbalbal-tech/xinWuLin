using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void RequestMobileChanyuanLearning()
    {
        if(!MobileCombatWindowFocused||!MobileTumoOwnerCurrent(_mobile)||MobileHeroActionsBlocked||!_ui.MobileTumoDemoOpen||_ui.TextFocused||
            _mobile is not{} owner||!owner.CanUseChanyuanRecovery||!owner.CanRequestChanyuanLearning)return;
        bool accepted=owner.ChanyuanLearning.Value is{CanLearn:true}?owner.TryLearnChanyuan():owner.TryOpenChanyuan(MobileChanyuanContract.TeacherSourceUid);
        if(!accepted)_ui.SetAdventureNotice("请装备锡杖、停步并靠近野叟（游戏指引）后学习。",prominent:true);
        ObserveMobileRootHotbar(owner);
    }
}
