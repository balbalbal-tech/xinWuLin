using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private void OpenOrdinary36Upgrade(StarterStoryMenu menu)
    {
        if(menu.NpcKey!="martial-teacher"||!CurrentStarterMenuMatches(menu)||!CanSendOrdinaryCombat(Ordinary36UpgradeOp.Open)||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        _ordinaryUpgrade36Lesson=true;_ordinaryUpgradeLesson=false;_ordinaryLessonMenu=menu;_ordinaryLessonSkillId=36;
        var movement=_adventureMovement!;
        Send(Ordinary36UpgradeOp.Open,new OrdinaryCombatOpenRequest{Generation=_cachedBusinessState!.Generation,
            MovementSession=movement.Session,PositionRevision=movement.PositionRevision});
    }
    private void UpgradeOrdinary36()
    {
        if(!_ordinaryUpgrade36Lesson||!CanSendOrdinaryCombat(Ordinary36UpgradeOp.Commit)||
            _ordinaryCombatState is not {Enabled:true,Saved:true,Upgrade35:{Completed:true},Upgrade36:{CurrentLevel:1,Completed:false,CanUpgrade:true} upgrade} state||
            !OrdinaryCombatEnvelope.Learned(state,36))return;
        Send(Ordinary36UpgradeOp.Commit,new Ordinary36UpgradeRequest{Generation=state.Generation,
            MovementSession=state.MovementSession,PositionRevision=state.PositionRevision,LearningToken=upgrade.LearningToken,
            ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,ExpectedCombatRevision=upgrade.CombatRevision});
    }
}
