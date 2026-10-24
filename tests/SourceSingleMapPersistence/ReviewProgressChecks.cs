using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
internal static class ReviewProgressChecks
{
internal static void Run(MobileRepeatedPathState live,NavigationMesh nav,MobileSpeedSettings speed,SourceOwnerMotionScope scope,Vector3f target,Action<bool,string> Check,Action<Action,string> Reject)
{
var hero=live.HeroGuid;var origin=live.Motion.Position;
double dx=target.X-origin.X,dz=target.Z-origin.Z,len=Math.Sqrt(dx*dx+dz*dz);dx/=len;dz/=len;
var facing=new SourceOwnerPoint(dx,dz);
var goal=new Vector3f((float)(origin.X+.1*dx),0,(float)(origin.Z+.1*dz));
MobileRepeatedPathState New(){var s=new MobileRepeatedPathState(hero,origin,new((float)dx,0,(float)dz));s.SetNavigation(nav);s.InstallSourceOwnerMotion(scope,2,true);s.Install(speed);s.DrainActions();s.AcknowledgmentQueued();if(s.TryWalk(goal)==null)throw new Exception("actual nav target rejected");s.DrainActions();return s;}
var s=New();var p=new SourceOwnerMotionProgress(scope,1,1,1,56,new(goal.X,goal.Z),facing,1,1);
Check(s.ApplySourceOwnerProgress(p),"first sample accepted");Check(s.ApplySourceOwnerTerminal(new(scope,1,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,p.Position,1,1)),"terminal accepted");s.AdvanceConfirmed(.125);var before=s.Motion;
Check(!s.ApplySourceOwnerProgress(p with{Operation=2,Sequence=2,Frame=2,RuntimeRevision=2,DurableRevision=2}),"review unaccepted next operation cannot gain authority");var accepted=s.ApplySourceOwnerProgress(p with{Sequence=2,Frame=2,ServerElapsedMilliseconds=112,Position=new(origin.X,origin.Z),RuntimeRevision=2,DurableRevision=2});Check(!s.ApplySourceOwnerTerminal(new(scope,1,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,p.Position,1,1)),"review duplicate terminal does not reopen operation");var whileQueued=s.Motion;s.AdvanceConfirmed(.125);var after=s.Motion;
Console.WriteLine("LATE_PROGRESS_OBSERVATION "+JsonSerializer.Serialize(new{accepted,before,whileQueued,after,goalSettled=s.SourceOwnerGoalSettled}));
bool lateClosed=!accepted&&before==s.Motion;
var corner=New();var p1=p with{Position=new(origin.X+.05*dx,origin.Z+.05*dz)};double side=1;if(!nav.ContainsSegment(new((float)p1.Position.X,0,(float)p1.Position.Z),new((float)(p1.Position.X-.05*dz),0,(float)(p1.Position.Z+.05*dx))))side=-1;var p2=p with{Sequence=2,Frame=2,ServerElapsedMilliseconds=112,Position=new(p1.Position.X-side*.05*dz,p1.Position.Z+side*.05*dx),RuntimeRevision=2,DurableRevision=2};
Check(corner.ApplySourceOwnerProgress(p1)&&corner.ApplySourceOwnerProgress(p2),"two noncollinear committed samples queued");
Check(corner.ApplySourceOwnerTerminal(new(scope,1,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,p2.Position,2,2)),"terminal accepted with two buffered edges");
Check(corner.Motion.Position==origin&&corner.Motion.Moving&&corner.ConfirmedSampleCount==2,"terminal preserves both unrendered edges");
var nextGoal=new Vector3f((float)(p2.Position.X+.05*dx),0,(float)(p2.Position.Z+.05*dz));
Check(corner.TryWalk(nextGoal)!=null,"new goal begins while terminal remainder buffered");corner.DrainActions();
Check(!corner.ApplySourceOwnerProgress(p2 with{Sequence=3,Frame=3,RuntimeRevision=3,DurableRevision=3}),"late old op ignored once next op active");
var p3=p2 with{Operation=2,Sequence=3,Frame=3,ServerElapsedMilliseconds=168,Position=new(nextGoal.X,nextGoal.Z),RuntimeRevision=3,DurableRevision=3};
Check(!corner.ApplySourceOwnerProgress(p3 with{Sequence=1}),"review same scope new op cannot reset global sequence");
Check(corner.ApplySourceOwnerProgress(p3),"new operation accepts exact next global sequence");
Check(corner.ApplySourceOwnerTerminal(new(scope,2,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,p3.Position,3,3)),"new terminal leaves all three buffered edges");
var path=new List<MobileRepeatedMotion>{corner.Motion};
corner.AdvanceConfirmed(1d/18);path.Add(corner.Motion);
Check(Math.Abs(corner.Motion.Position.X-p1.Position.X)<.00001&&Math.Abs(corner.Motion.Position.Z-p1.Position.Z)<.00001,"render reaches first corner despite newer goal and terminal");
corner.AdvanceConfirmed(.056);path.Add(corner.Motion);
Check(Math.Abs(corner.Motion.Position.X-p2.Position.X)<.00001&&Math.Abs(corner.Motion.Position.Z-p2.Position.Z)<.00001,"render reaches second corner without chord");
corner.AdvanceConfirmed(.056);path.Add(corner.Motion);
Check(corner.Motion.Position==nextGoal&&!corner.Motion.Moving&&corner.ConfirmedSampleCount==0,"render only becomes idle at final confirmed endpoint");
Console.WriteLine("CROSS_OPERATION_CORNER_OBSERVATION "+JsonSerializer.Serialize(new{path}));
var pendingTerminal=New();pendingTerminal.ApplySourceOwnerProgress(p);pendingTerminal.ApplySourceOwnerTerminal(new(scope,1,SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown,p.Position,1,1));
bool pendingAccepted=pendingTerminal.ApplySourceOwnerProgress(p with{Sequence=2,Frame=2,ServerElapsedMilliseconds=112,Position=new(origin.X,origin.Z),RuntimeRevision=2,DurableRevision=2});
var stopped=New();stopped.ApplySourceOwnerProgress(p);Check(stopped.RequestStop(),"explicit stop requested");stopped.ApplySourceOwnerTerminal(new(scope,1,SourceOwnerTerminalReason.ExplicitStopCommandConsumed,p.Position,1,1));
bool stopAccepted=stopped.ApplySourceOwnerProgress(p with{Sequence=2,Frame=2,ServerElapsedMilliseconds=112,Position=new(origin.X,origin.Z),RuntimeRevision=2,DurableRevision=2});
Console.WriteLine("TERMINAL_WINDOW_OBSERVATION "+JsonSerializer.Serialize(new{lateClosed,pendingAccepted,stopAccepted,pendingCount=pendingTerminal.ConfirmedSampleCount,stopCount=stopped.ConfirmedSampleCount}));
var epoch=New();foreach(var other in new[]{scope with{Hero=scope.Hero+1},scope with{Instance=scope.Instance+1},scope with{Selection=scope.Selection+1},scope with{SpeedEpoch=scope.SpeedEpoch+1}})Check(!epoch.ApplySourceOwnerProgress(p with{Scope=other})&&epoch.ConfirmedSampleCount==0,"scope field change grants no presentation authority");
var lowTick=New();lowTick.ApplySourceOwnerProgress(p1);lowTick.AdvanceConfirmed(1d/18);lowTick.ApplySourceOwnerProgress(p2 with{ServerElapsedMilliseconds=100000});lowTick.AdvanceConfirmed(.125);
Check(lowTick.SourceOwnerPresentationSettled&&Math.Abs(lowTick.Motion.Position.Z-p2.Position.Z)<.00001,"100 second confirmation interval consumes one capped edge within125ms");
var freshScope=scope with{Lease=Guid.NewGuid(),Selection=scope.Selection+1};
var fresh=new MobileRepeatedPathState(hero,origin,new((float)dx,0,(float)dz));fresh.SetNavigation(nav);fresh.InstallSourceOwnerMotion(freshScope,2,true);fresh.Install(speed);fresh.DrainActions();fresh.AcknowledgmentQueued();Check(fresh.TryWalk(goal)!=null,"review new scope first operation admitted");fresh.DrainActions();
Check(!fresh.ApplySourceOwnerProgress(p),"review retired scope cannot grant fresh authority");
Check(fresh.ApplySourceOwnerProgress(p with{Scope=freshScope}),"review fresh scope accepts operation1 sequence1 frame1 revision1");
Reject(()=>s.InstallSourceOwnerMotion(freshScope,2,true),"review existing state cannot silently rebind and inherit closed high water");
s.Retire();Check(!s.ApplySourceOwnerProgress(p with{Scope=freshScope}),"review retired path cannot resume under new scope");
var exhausted=new SourceOwnerMotionClient(scope,new(origin.X,origin.Z));typeof(SourceOwnerMotionClient).GetField("_highWater",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(exhausted,ulong.MaxValue);
bool overflow=false;try{exhausted.Click(new(goal.X,goal.Z));}catch(OverflowException){overflow=true;}Check(overflow,"review operation max value does not wrap to fresh authority");
Check(lateClosed&&!pendingAccepted&&!stopAccepted,"all terminal windows close progress authority without dropping buffered corners");

}
}
