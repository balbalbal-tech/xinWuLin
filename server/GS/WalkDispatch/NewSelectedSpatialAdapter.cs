using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
namespace Jianxia2.Server.GS.WalkDispatch;
internal interface INewSelectedSpatialAdapter
{
 void ObservePoppedCommand(WalkState state,object visitToken,Recovered_RawNpcCommand command);
 bool TryEstablishWalk(WalkState state,object visitToken,Action<string> mark);
 void ApplyPoppedStop(WalkState state,object visitToken,Action<string> mark);
 void ApplyForcedStop(WalkState state,object visitToken,Action<string> mark);
 void CaptureEstablishedEvent(WalkState state,object visitToken,Action<string> mark,bool notificationAllowed);
 ActionStatus ApplySelectedWalk(AcceptedCoreFrame frame,WalkState state,object visitToken,Action<string> mark);
 void EndVisit(WalkState state,object visitToken);
}
