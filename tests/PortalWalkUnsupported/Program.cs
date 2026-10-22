using Jianxia2.Client.Networking.MobileBootstrap;
int count=0;void Check(bool ok,string reason){if(!ok)throw new Exception(reason);count++;Console.WriteLine("PASS "+reason);}
var map=new MobileMapPresentation(8);var owner=new MobileBootstrapClient{MultiCornerPathAccepted=false};var control=new MobilePortalWalkControl();
#if BASELINE
Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Ready,"baseline falsely shows Ready without negotiated capability");
Check(control.Read(owner,map).CanStart,"baseline permits click without negotiated capability");
Check(!control.TryStart(owner,map)&&owner.WalkCalls==1,"baseline dispatch reaches strict facade and is refused");
Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Rejected,"baseline reports generic rejection after misleading enabled button");
#else
Check((int)MobilePortalWalkStatus.Unavailable==6&&(int)MobilePortalWalkStatus.Unsupported==7,"existing status ordinals unchanged");
Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unsupported,"valid scope without capability explicitly Unsupported");
Check(!control.Read(owner,map).CanStart,"unsupported disables start");
Check(control.Read(owner,map).Description.EndsWith("此会话暂不支持自动步行至门户。",StringComparison.Ordinal),"honest message makes no reliability promise for alternate movement");
Check(!control.TryStart(owner,map)&&owner.WalkCalls==0,"unsupported start has no facade or packet side effect");
Check(!control.TryCancel(owner,map,new())&&owner.StopCalls==0,"unsupported cannot cancel a different operation");
Check(control.Read(null,map).Status==MobilePortalWalkStatus.Unavailable,"absent owner keeps original Unavailable priority");
Check(control.Read(owner,new(25)).Status==MobilePortalWalkStatus.Unavailable,"stale map keeps original Unavailable priority");
owner.RepeatedPath!.IsRetired=true;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"retired path precedes unsupported");owner.RepeatedPath.IsRetired=false;
owner.RepeatedPath.CanClick=false;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"not-ready path precedes unsupported");owner.RepeatedPath.CanClick=true;
owner.MovementWritesFailed=true;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"failed writer precedes unsupported");owner.MovementWritesFailed=false;
owner.Guide=null;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"missing authenticated guide precedes unsupported");owner.Guide=new(map,false,new());Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"unnegotiated crossmap precedes unsupported");owner.Guide=new(map,true,null);Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"missing portal precedes unsupported");owner.Guide=new(map,true,new());
owner.MultiCornerPathAccepted=true;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Ready,"accepted capability stays Ready");Check(control.TryStart(owner,map)&&owner.WalkCalls==1,"negotiated start still uses strict facade");var first=owner.RepeatedPath.ActiveOperation!;
Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Walking&&!control.Read(owner,map).CanStart,"active exact route remains Walking");Check(control.TryStart(owner,map)&&owner.WalkCalls==1&&ReferenceEquals(first,owner.RepeatedPath.ActiveOperation),"duplicate start remains idempotent");
Check(!control.TryCancel(owner,map,new())&&owner.StopCalls==0,"wrong operation cannot cancel");Check(control.TryCancel(owner,map,first)&&owner.StopCalls==1,"current exact operation can cancel");Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Cancelled&&control.Read(owner,map).CanStart,"cancelled route remains explicitly retryable");
Check(control.TryStart(owner,map)&&owner.WalkCalls==2,"explicit retry creates a second request");var second=owner.RepeatedPath.ActiveOperation!;Check(!ReferenceEquals(second,first),"retry has distinct operation");Check(!control.TryCancel(owner,map,first)&&owner.StopCalls==1,"old cancellation never stops retry");
owner.RepeatedPath.ActiveOperation=new();Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Interrupted,"replacement route remains Interrupted");Check(!control.TryCancel(owner,map,second)&&owner.StopCalls==1,"interrupted route cannot cancel replacement");
Check(control.TryStart(owner,map),"explicit restart accepted");var third=owner.RepeatedPath.ActiveOperation!;owner.RepeatedPath.ActiveOperation=null;owner.RepeatedPath.ReachedOperation=third;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Arrived,"natural endpoint remains Arrived, not portal confirmation");
owner.AcceptWalk=false;Check(!control.TryStart(owner,map)&&control.Read(owner,map).Status==MobilePortalWalkStatus.Rejected,"negotiated actual facade rejection still remains Rejected");
owner.MultiCornerPathAccepted=false;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unsupported,"capability loss cannot leave old Rejected or Arrived actionable");
owner.RepeatedPath=null;Check(control.Read(owner,map).Status==MobilePortalWalkStatus.Unavailable,"missing path retains unavailable priority");
#endif
Console.WriteLine("PASS "+count+" production-linked portal control checks (explicit facade test double; no live protocol/native claim)");
