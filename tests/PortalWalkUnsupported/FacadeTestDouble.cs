// Control-layer tests only. No live client, transport, navmesh, or server claim.
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed record MobileMapPresentation(int Id);
public sealed record MobileMapTravelGuideSnapshot(MobileMapPresentation Map,bool CrossMapNegotiated,object? Portal);
public sealed class MobilePathOperation;
public sealed class MobileRepeatedPathState
{
 public bool IsRetired{get;set;}public bool CanClick{get;set;}=true;
 public MobilePathOperation? ActiveOperation{get;set;}public MobilePathOperation? ReachedOperation{get;set;}
}
public sealed class MobileBootstrapClient
{
 public bool MovementWritesFailed{get;set;}public bool MultiCornerPathAccepted{get;set;}=true;
 public MobileRepeatedPathState? RepeatedPath{get;set;}=new();
 public MobileMapTravelGuideSnapshot? Guide{get;set;}=new(new(8),true,new());
 public int WalkCalls{get;private set;}public int StopCalls{get;private set;}public bool AcceptWalk{get;set;}=true;
 public MobileMapTravelGuideSnapshot? ReadMapTravelGuide()=>Guide;
 public bool RequestWalkToCurrentPortal(MobileMapPresentation map){WalkCalls++;if(!MultiCornerPathAccepted||!AcceptWalk||Guide?.Map!=map)return false;RepeatedPath!.ActiveOperation=new();RepeatedPath.ReachedOperation=null;return true;}
 public bool RequestRepeatedStop(){StopCalls++;if(RepeatedPath?.ActiveOperation is null)return false;RepeatedPath.ActiveOperation=null;return true;}
}
