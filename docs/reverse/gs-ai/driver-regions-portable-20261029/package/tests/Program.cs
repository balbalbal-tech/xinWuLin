using System.Text.Json;
using GsRecovery.DriverRegions20261029;
static class Program {
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Reject(Action a){try{a();}catch(Required){checks++;return;}throw new Exception("required accepted");}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing accepted");}
 static (Bridge,DriverRegions) New(){var b=new Bridge();b.M.I(Bridge.A+0x18e8,0);b.M.I(Bridge.A+0x15c,0);b.M.I(Bridge.A+0x138,0);return(b,new(b.M));}
 static void Main(){
 Case("sameframe returns withoutkind orstamp",()=>{var(b,f)=New();b.M.I(Bridge.A+0x18e8,100);Eq(f.Entry5AA0A4(Bridge.A),EntryExit.SameFrameReturnTail);Eq(string.Join(',',b.M.Events),"R4:10018e8,R8:1e8e4c8,R4:1001c");});
 Case("fresh secondglobal written beforekind",()=>{var(b,f)=New();int n=0;b.M.After=(a,w)=>{if(a==Bridge.G+0x1c&&++n==1)b.M.I(Bridge.G+0x1c,200);};Eq(f.Entry5AA0A4(Bridge.A),EntryExit.OtherKindMiddleRequired);Eq(b.M.U32(Bridge.A+0x18e8),200u);Eq(b.Dispatches,0);});
 Case("freshglobalroot aftercomparison",()=>{var(b,f)=New();b.M.I(Bridge.G+0x100+0x1c,300);b.M.After=(a,w)=>{if(a==Bridge.G+0x1c)b.M.U(0x1e8e4c8,Bridge.G+0x100);};Eq(f.Entry5AA0A4(Bridge.A),EntryExit.OtherKindMiddleRequired);Eq(b.M.U32(Bridge.A+0x18e8),300u);});
 Case("kind11 exits onlyafterstamp",()=>{var(b,f)=New();b.M.I(Bridge.A+0x15c,11);Eq(f.Entry5AA0A4(Bridge.A),EntryExit.Kind11ReturnTail);Eq(b.M.U32(Bridge.A+0x18e8),100u);Eq(b.M.Events.Count(x=>x=="R4:100015c"),1);});
 Case("kind4 goesrequiredmiddle neverScheduler",()=>{var(b,f)=New();b.M.I(Bridge.A+0x15c,4);Eq(f.Entry5AA0A4(Bridge.A),EntryExit.Kind4MiddleRequired);Eq(b.Dispatches,0);Eq(b.M.Events.Count(x=>x=="R4:100015c"),2);});
 Case("secondkind fresh afterfirstguard",()=>{var(b,f)=New();int n=0;b.M.After=(a,w)=>{if(a==Bridge.A+0x15c&&++n==1)b.M.I(Bridge.A+0x15c,4);};Eq(f.Entry5AA0A4(Bridge.A),EntryExit.Kind4MiddleRequired);});
 Case("rawflag maskedreturn notbool",()=>{var(b,f)=New();foreach(int x in new[]{int.MinValue,-1,0,1,2,3,int.MaxValue})foreach(int mask in new[]{int.MinValue,-1,0,1,2,3,int.MaxValue}){b.M.I(Bridge.A+0x138,x);Eq(f.Flags5D6EBE(Bridge.A,mask),x&mask);}});
 Case("flags2 skip scheduler butconsumer remainsrequired",()=>{var(b,f)=New();b.M.I(Bridge.A+0x138,2);var n=new Calls(b);Reject(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Schedules,0);Eq(n.Consumers,1);Eq(b.M.I32(Bridge.A+0xf08),7);});
 Case("flagsclear actualSchedulerTick beforeconsumerrequired",()=>{var(b,f)=New();var n=new Calls(b);Reject(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Schedules,1);Eq(n.Consumers,1);Eq(b.Dispatches,1);Eq(b.M.I32(Bridge.A+0xf08),0);Eq(b.M.U32(Bridge.H),100u);});
 Case("notdue scheduler stillthenconsumer",()=>{var(b,f)=New();b.M.I(Bridge.H,90);var n=new Calls(b);Reject(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Schedules,1);Eq(n.Consumers,1);Eq(b.Dispatches,0);});
 Case("schedulerfailure stops beforeconsumer",()=>{var(b,f)=New();b.M.U(Bridge.T+0x10,0xdead);var n=new Calls(b);Reject(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Consumers,0);});
 Case("bitmask fresh notcachedentry",()=>{var(b,f)=New();Eq(f.Entry5AA0A4(Bridge.A),EntryExit.OtherKindMiddleRequired);b.M.I(Bridge.A+0x138,-1);var n=new Calls(b);Reject(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Schedules,0);});
 Case("missingkind afterstamp remainsrequired",()=>{var(b,f)=New();b.M.Data.Remove(Bridge.A+0x15c);Missing(()=>f.Entry5AA0A4(Bridge.A));Eq(b.M.U32(Bridge.A+0x18e8),100u);});
 Case("missingflags no nativecalls",()=>{var(b,f)=New();b.M.Data.Remove(Bridge.A+0x138);var n=new Calls(b);Missing(()=>f.CallSiteAfterRequiredMiddle(Bridge.A,n));Eq(n.Schedules,0);Eq(n.Consumers,0);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_DISJOINT_DRIVER_REGIONS_MIDDLE_AND_CONSUMER_REQUIRED",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Calls(Bridge b):ICallSiteNative {
 public int Schedules,Consumers;
 public int Schedule58B392(ulong holder){Schedules++;return b.Scheduler.Schedule58B392(holder);}
 public void Consumer5AF3CC(ulong actor){Consumers++;throw new Required("actual consumer bridge not supplied");}
}
