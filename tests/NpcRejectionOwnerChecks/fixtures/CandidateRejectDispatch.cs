using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
// Exact decoded-rejection dispatch prefix; generic continuation is a boundary.
sealed class CandidateRejectDispatch:RejectDispatchHarness
{
    public CandidateRejectDispatch(NewConfiguredNpcReadClientState state,NewRecordedTaskNavigationIntent nav):base(state,nav){}
    public override void Receive(NewConfiguredWorldRejected rejected)
    {
        switch(0)
        {
            case 0:
                if(rejected.NpcRequestId is null&&taskNavigation.Active)CancelRecordedTaskNavigation();
                npcApproach.ObserveRejected(rejected);guideDestination.ObserveRejected(rejected);
                if(rejected.NpcRequestId is not null)
                {if(npcClient.Reject(rejected)){CloseNpc();status.Text="NPC操作未完成（需重新点击）："+rejected.Code;}break;}
                GenericContinuation();
                break;
        }
    }
}
