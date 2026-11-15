using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private string _rabbitRecoveryMovementId="";
    private ulong _rabbitRecoveryMovementSentAt;
    private void RefreshNoviceMovementAfterUnknown()
    {
        // Read the independent movement authority first; never infer its revision from an unknown Begin result.
        if(_pendingAdventureMovement is{} outstanding)
        {
            // Do not replace or resend somebody else's movement request. Bound the wait on its existing terminal.
            _rabbitRecoveryMovementId=outstanding.Id;_rabbitRecoveryMovementSentAt=Time.GetTicksMsec();return;
        }
        RequestAdventureMovementState();
        if(_pendingAdventureMovement is{Opcode:AdventureMovementOp.StateRequest} request)
        {_rabbitRecoveryMovementId=request.Id;_rabbitRecoveryMovementSentAt=Time.GetTicksMsec();}
    }
    private bool ProcessNoviceMovementRecovery()
    {
        if(_rabbitRecoveryMovementId.Length==0)return true;
        if(_pendingAdventureMovement?.Id!=_rabbitRecoveryMovementId){_rabbitRecoveryMovementId="";return true;}
        ulong now=Time.GetTicksMsec();
        if(now>=_rabbitRecoveryMovementSentAt&&now-_rabbitRecoveryMovementSentAt>=30000)
        {ConnectionLost("无法确认练功请求后的保存状态，已停止本连接；重新登录后读取同一轮，不会自动重发开始或攻击。");return false;}
        return true;
    }
    private void BeginOrdinaryPractice(NoviceHuntingState shown)=>BeginOrdinaryPractice(shown,false);
    private void BeginOrdinaryPracticeV2(NoviceHuntingState shown)=>BeginOrdinaryPractice(shown,true);
    private void BeginOrdinaryPractice(NoviceHuntingState shown,bool skills)
    {
        if(!ReferenceEquals(shown,_rabbitTrainingState)||shown.Practice is not{} practice||(skills?!practice.CanBeginSkills:!practice.CanBegin)||
            shown.CharacterId!=_selected||shown.CharacterGeneration!=_cachedBusinessState?.Generation||!CanSendNoviceHunting(OrdinaryPracticeOp.Begin))
        {_ui.ObserveOrdinaryPractice(_rabbitTrainingState,_pendingNoviceHunting is not null,"状态已变化，请等待同步后重新点击");return;}
        // Explicit UI action only. A state refresh never resends this intent.
        Send(OrdinaryPracticeOp.Begin,new NoviceHuntingAttackRequest{Version=skills?2:1,Session=shown.Session,ExpectedRevision=shown.Revision,TargetId=0,TargetGeneration=checked(practice.Generation+1)});
        _ui.ObserveOrdinaryPractice(_rabbitTrainingState,_pendingNoviceHunting is not null,"开始请求尚待服务器确认");
    }
}
