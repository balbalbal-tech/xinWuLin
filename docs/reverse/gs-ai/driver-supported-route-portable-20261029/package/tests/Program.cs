using System.Text.Json;
using GsRecovery.DriverRegions20261029;
using GsRecovery.SupportedRoute20261029;
static class Program {
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Reject<T>(Action a)where T:Exception{try{a();}catch(T){checks++;return;}throw new Exception("required accepted");}
 static (Bridge,SupportedRoute,Calls) New(){var b=new Bridge();b.M.I(Bridge.A+0x18e8,0);b.M.I(Bridge.A+0x15c,0);b.M.I(Bridge.A+0xc,1);b.M.I(Bridge.A+0x1448,0);b.M.I(Bridge.A+0x18b0,0);b.M.I(Bridge.A+0x1c0+2*4,1);b.M.I(Bridge.A+0x138,0);return(b,new(b.M),new(b));}
 static void Main(){
 Case("actual proved middle leads actualScheduler thenrequiredConsumer",()=>{var(b,f,n)=New();Reject<Required>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(b.M.U32(Bridge.A+0x18e8),100u);Eq(b.M.U32(Bridge.A+0x18b0),1u);Eq(b.Dispatches,1);Eq(b.M.I32(Bridge.A+0xf08),0);Eq(n.Consumers,1);});
 Case("same frame rejects beforemiddle",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x18e8,100);Eq(f.RunAdmittedPath(Bridge.A,n),RouteOutcome.ReturnTail);Eq(n.Schedules,0);Eq(b.M.Events.Contains("R4:100015c"),false);});
 Case("kind11 tail afterstamp",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x15c,11);Eq(f.RunAdmittedPath(Bridge.A,n),RouteOutcome.ReturnTail);Eq(b.M.U32(Bridge.A+0x18e8),100u);Eq(b.M.Events.Contains("R4:100000c"),false);});
 Case("kind4 remainsrequired notstitched",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x15c,4);Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,0);Eq(b.M.U32(Bridge.A+0x18b0),0u);});
 Case("kind14 remainsrequired",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x15c,14);Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,0);});
 Case("thirdkind fresh afterentry",()=>{var(b,f,n)=New();int k=0;b.M.After=(a,w)=>{if(a==Bridge.A+0x15c&&++k==2)b.M.I(Bridge.A+0x15c,14);};Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(k,3);Eq(n.Schedules,0);});
 Case("signed nonpositive index tail",()=>{foreach(int x in new[]{0,-1,int.MinValue}){var(b,f,n)=New();b.M.I(Bridge.A+0xc,x);Eq(f.RunAdmittedPath(Bridge.A,n),RouteOutcome.ReturnTail);Eq(b.M.Events.Contains("R4:1001448"),false);}});
 Case("firstflags200 tail no reread",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x1448,0x200);Eq(f.RunAdmittedPath(Bridge.A,n),RouteOutcome.ReturnTail);Eq(b.M.Events.Count(x=>x=="R4:1001448"),1);});
 Case("secondflags freshspecialbit required",()=>{var(b,f,n)=New();int k=0;b.M.After=(a,w)=>{if(a==Bridge.A+0x1448&&++k==1)b.M.I(Bridge.A+0x1448,0x10000000);};Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(k,2);Eq(b.M.U32(Bridge.A+0x18b0),0u);});
 Case("counter wraps beforepositiveattr",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x18b0,-1);Reject<Required>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(b.M.U32(Bridge.A+0x18b0),0u);Eq(n.Schedules,1);});
 Case("nonpositiveattr required retainscounterwrite",()=>{foreach(int x in new[]{0,-1,int.MinValue}){var(b,f,n)=New();b.M.I(Bridge.A+0x1c8,x);Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(b.M.U32(Bridge.A+0x18b0),1u);Eq(n.Schedules,0);}});
 Case("freshattribute aftercounterread mutation",()=>{var(b,f,n)=New();b.M.After=(a,w)=>{if(a==Bridge.A+0x18b0)b.M.I(Bridge.A+0x1c8,0);};Reject<RequiredDriverBranch>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,0);});
 Case("flags138 skips scheduler butrealroute stillconsumerrequired",()=>{var(b,f,n)=New();b.M.I(Bridge.A+0x138,2);Reject<Required>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,0);Eq(n.Consumers,1);Eq(b.M.I32(Bridge.A+0xf08),7);});
 Case("notdue still reachesconsumerrequired",()=>{var(b,f,n)=New();b.M.I(Bridge.H,90);Reject<Required>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,1);Eq(n.Consumers,1);Eq(b.Dispatches,0);});
 Case("missingflags noimplicitzero",()=>{var(b,f,n)=New();b.M.Data.Remove(Bridge.A+0x1448);Reject<KeyNotFoundException>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(n.Schedules,0);Eq(b.M.U32(Bridge.A+0x18e8),100u);});
 Case("missingattr preservescounterthenfails",()=>{var(b,f,n)=New();b.M.Data.Remove(Bridge.A+0x1c8);Reject<KeyNotFoundException>(()=>f.RunAdmittedPath(Bridge.A,n));Eq(b.M.U32(Bridge.A+0x18b0),1u);Eq(n.Schedules,0);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_BOUNDED_DRIVER_PATH_OTHER_BRANCHES_AND_CONSUMER_REQUIRED",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Calls(Bridge b):ICallSiteNative {
 public int Schedules,Consumers;
 public int Schedule58B392(ulong holder){Schedules++;return b.Scheduler.Schedule58B392(holder);}
 public void Consumer5AF3CC(ulong actor){Consumers++;throw new Required("consumer boundary not supplied");}
}
