using Jianxia2.Shared;
int count=0;
void Check(bool test,string name){if(!test)throw new Exception(name);count++;}
Check(MobileDamoControlContract.Eligible(31,2,28732,40,100),"172-positive");
Check(!MobileDamoControlContract.Eligible(null,2,28732,40,100),"legacy-missing-source-rejected");
foreach(var x in new[]{(31,1,28732u,40L,100L),(31,2,28732u,0L,100L),(31,2,28732u,-1L,100L),(31,2,28732u,40L,0L),(28,2,28732u,40L,100L),(31,2,28733u,40L,100L)})
    Check(!MobileDamoControlContract.Eligible(x.Item1,x.Item2,x.Item3,x.Item4,x.Item5),"reject-outside-domain");
var w=new MobileDamoControlWindow();object a=new(),b=new();
Check(w.TryStart(a,100),"start");Check(w.IsActive(a,100),"inclusive-start");
Check(!w.IsActive(a,99),"no-clock-rewind");Check(!w.IsActive(b,100),"same-uid-new-life-not-inherited");
Check(!w.TryStart(a,119),"nonrefreshing");Check(w.IsActive(a,119),"last-paused-frame");
Check(!w.IsActive(a,120),"exclusive-expiry");
Check(w.TryStart(b,120),"new-life");w.Retire(a);Check(w.IsActive(b,120),"stale-retire-cannot-clear-replacement");
w.Retire(b);Check(!w.IsActive(b,121),"map-exit-retire");
Check(!w.TryStart(a,-1),"negative-clock-rejected");
// Synchronous existing dispatcher: paused calls do not consume or queue attacks;
// one due attack on expiry updates lastElapsed, so a repeated call cannot replay.
w.TryStart(a,200);long last=0;int attacks=0;
void Dispatch(long frame,long elapsed){if(w.IsActive(a,frame)||elapsed-last<1000)return;last=elapsed;attacks++;}
Dispatch(200,1000);Dispatch(219,2000);Check(attacks==0,"no-pause-counter");
Dispatch(220,2000);Dispatch(220,2000);Check(attacks==1,"one-resumed-counter-no-catchup");
Console.WriteLine($"PASS {count} NEW Damo control policy checks; no host/TCP evidence claimed.");
