using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check{n}");}
var owner=new NpcRegionRegistration(10);owner.ObserveRegion(1,0);owner.ObserveRegion(2,18);
owner.ObserveDetachedNpc(1,0,1);owner.ObserveDetachedNpc(2,4,0);owner.ObserveDetachedNpc(3,13,255);
owner.RegisterReached6ceffc(1,1);C(owner.Members(1,false).SequenceEqual(new[]{1}));C(owner.MembershipCount10c(1)==1);C(owner.Activity1f80(1)==19);
owner.RegisterReached6ceffc(1,1);C(owner.Members(1,false).Length==1);C(owner.MembershipCount10c(1)==1);C(owner.Activity1f80(1)==20);
owner.RegisterReached6ceffc(1,2);C(owner.Members(1,true).SequenceEqual(new[]{2}));C(owner.Activity1f80(1)==20);
owner.RegisterReached6ceffc(1,3);C(owner.Members(1,false).SequenceEqual(new[]{1,3}));C(owner.Activity1f80(1)==21);
// Repeated call with a different region does not migrate/relink, but affects supplied region activity.
owner.RegisterReached6ceffc(2,1);C(owner.Members(2,false).Length==0);C(owner.Members(1,false).SequenceEqual(new[]{1,3}));C(owner.Activity1f80(2)==19);
owner.UpdateObservedFields(1,4,0);owner.RegisterReached6ceffc(1,1);C(owner.Members(1,true).SequenceEqual(new[]{2}));C(owner.Activity1f80(1)==21);
foreach(int bad in new[]{-1,0,10,int.MaxValue}){owner.RegisterReached6ceffc(999,bad);C(owner.Activity1f80(1)==21);}
try{owner.RegisterReached6ceffc(1,9);throw new Exception();}catch(NotSupportedException){C(true);}
foreach(int initial in new[]{int.MinValue,-1,0,18,19,int.MaxValue})
{var r=new NpcRegionRegistration(2);r.ObserveRegion(0,initial);r.ObserveDetachedNpc(1,7,2);r.RegisterReached6ceffc(0,1);C(r.Activity1f80(0)==(initial<=18?19:unchecked(initial+1)));C(r.MembershipCount10c(1)==1);}
C(owner.Members(1,false).SequenceEqual(new[]{1,3}));C(owner.Members(1,true).SequenceEqual(new[]{2}));
Console.WriteLine($"PASS {n} checks; actual recovered intrusive nodes + activity owner; no native pool/construction/Host");
