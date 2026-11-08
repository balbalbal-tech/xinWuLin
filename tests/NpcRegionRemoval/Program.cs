using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var owner=new NpcRegionRegistration(5);owner.ObserveRegion(0,0);owner.ObserveRegion(1,21);
owner.ObserveDetachedNpc(1,0,1);owner.ObserveDetachedNpc(2,4,0);owner.ObserveDetachedNpc(3,13,1);
foreach(int i in new[]{1,2,3})owner.RegisterReached6ceffc(0,i);
C(owner.Members(0,false).SequenceEqual(new[]{1,3}));C(owner.Members(0,true).SequenceEqual(new[]{2}));C(owner.Activity1f80(0)==20);
C(owner.RemoveReached6cf0d2(0,1)==NpcRegionRemovalBoundary.Completed);C(owner.MembershipCount10c(1)==0);C(owner.Activity1f80(0)==19);C(owner.Members(0,false).SequenceEqual(new[]{3}));
// Already detached still decrements activity; it is NOT an idempotent Remove.
C(owner.RemoveReached6cf0d2(0,1)==NpcRegionRemovalBoundary.Completed);C(owner.Activity1f80(0)==18);C(owner.MembershipCount10c(1)==0);
C(owner.RemoveReached6cf0d2(0,3)==NpcRegionRemovalBoundary.ActivityDiagnosticRequired);C(owner.MembershipCount10c(3)==0);C(owner.Members(0,false).Length==0);C(owner.Activity1f80(0)==18);
C(owner.RemoveReached6cf0d2(0,2)==NpcRegionRemovalBoundary.Completed);C(owner.Members(0,true).Length==0);C(owner.Activity1f80(0)==18);
// Reuse the actual same detached nodes. Current kind determines the new list, not the old list.
owner.UpdateObservedFields(1,4,1);owner.RegisterReached6ceffc(0,1);C(owner.Members(0,true).SequenceEqual(new[]{1}));C(owner.Activity1f80(0)==19);
// Unlink from its actual owner even when the provided region differs, then decrement supplied region.
C(owner.RemoveReached6cf0d2(1,1)==NpcRegionRemovalBoundary.Completed);C(owner.Members(0,true).Length==0);C(owner.Activity1f80(0)==19);C(owner.Activity1f80(1)==20);
foreach(int invalid in new[]{-1,0,5,6})C(owner.RemoveReached6cf0d2(99,invalid)==NpcRegionRemovalBoundary.Completed);
foreach(int initial in new[]{int.MinValue,-1,0,18,19,int.MaxValue})
{var r=new NpcRegionRegistration(2);r.ObserveRegion(0,initial);r.ObserveDetachedNpc(1,1,255);var b=r.RemoveReached6cf0d2(0,1);C(b==(initial<=18?NpcRegionRemovalBoundary.ActivityDiagnosticRequired:NpcRegionRemovalBoundary.Completed));C(r.Activity1f80(0)==(initial<=18?initial:initial-1));}
try{owner.RemoveReached6cf0d2(0,4);throw new Exception();}catch(NotSupportedException){C(true);}
Console.WriteLine($"PASS {n} checks; same-node append/unlink/reappend and activity; no complete NPC teardown/Host");
