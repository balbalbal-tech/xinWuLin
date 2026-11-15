using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private string _rabbitRecoveryMovementId="";
    private ulong _rabbitRecoveryMovementSentAt;
    private AdventureMovementPending? _rabbitRecoveryMovement;
    private void RefreshNoviceMovementAfterUnknown()
    {
        // Read the independent movement authority first; never infer its revision from an unknown Begin result.
        if(_pendingAdventureMovement is{} outstanding)
        {
            // Do not replace or resend somebody else's movement request. Bound the wait on its existing terminal.
            _rabbitRecoveryMovement=outstanding;_rabbitRecoveryMovementId=outstanding.Id;_rabbitRecoveryMovementSentAt=Time.GetTicksMsec();return;
        }
        RequestAdventureMovementState();
        if(_pendingAdventureMovement is{Opcode:AdventureMovementOp.StateRequest} request)
        {_rabbitRecoveryMovement=request;_rabbitRecoveryMovementId=request.Id;_rabbitRecoveryMovementSentAt=Time.GetTicksMsec();}
    }
    private bool ProcessNoviceMovementRecovery()
    {
        if(_rabbitRecoveryMovementId.Length==0){_rabbitRecoveryMovement=null;return true;}
        var original=_rabbitRecoveryMovement;
        if(original is null||original.Id!=_rabbitRecoveryMovementId||original.Epoch!=_adventureEpoch||
            original.Character!=_selected||original.Generation!=_cachedBusinessState?.Generation||
            !ReferenceEquals(original.Transport,_connection)||original.Connection!=_connectionGeneration||original.Authentication!=_authenticationGeneration)
        {_rabbitRecoveryMovementId="";_rabbitRecoveryMovement=null;return false;}
        void RetireUnknown()=>RetireUnknownLegacyMove(original.Transport!,original.Connection,original.Authentication,
            message:"练功操作后的权威位置读取未确认，已停止本连接。请手动重新登录只读核对；不会自动重领补助或重发训练操作。");
        if(ReferenceEquals(_expiredAdventureRead,original))
        {RetireUnknown();return false;}
        if(!ReferenceEquals(_pendingAdventureMovement,original))
        {
            // A replaced request is never ours to retire. Only an absent pending
            // with no matching expired marker can be an ordinary terminal response.
            _rabbitRecoveryMovementId="";_rabbitRecoveryMovement=null;
            return _pendingAdventureMovement is null;
        }
        ulong now=Time.GetTicksMsec();
        if(now>=_rabbitRecoveryMovementSentAt&&now-_rabbitRecoveryMovementSentAt>=30000)
        {RetireUnknown();return false;}
        return true;
    }
    private void ClaimOrdinaryPracticeGrant(NoviceHuntingState shown)
    {
        if(!ReferenceEquals(shown,_rabbitTrainingState)||shown.Practice is not{Grant:{Claimed:false,CanClaim:true}} practice||
            shown.CharacterId!=_selected||shown.CharacterGeneration!=_cachedBusinessState?.Generation||!CanSendNoviceHunting(OrdinaryPracticeOp.ClaimGrant))
        {_ui.ObserveOrdinaryPractice(_rabbitTrainingState,_pendingNoviceHunting is not null,"领取状态已变化，请等待服务器确认；不会自动重领");return;}
        Send(OrdinaryPracticeOp.ClaimGrant,new NoviceHuntingAttackRequest{Version=1,Session=shown.Session,ExpectedRevision=shown.Revision,TargetId=0,TargetGeneration=practice.Generation});
        _ui.ObserveOrdinaryPractice(_rabbitTrainingState,_pendingNoviceHunting is not null,"一次性补助领取待确认；未知时仅读取状态，不自动重领");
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
