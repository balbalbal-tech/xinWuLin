using System.Text.Json;
static class Program {
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Reject(Action a){try{a();}catch(Required){checks++;return;}throw new Exception("required boundary accepted");}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing storage accepted");}
 static int Run(Bridge b)=>b.Scheduler.Schedule58B392(Bridge.H);
 static void Main(){
 Case("actual known scheduler to Tick F08 clears on samebacking",()=>{var b=new Bridge();Eq(Run(b),1);Eq(b.Dispatches,1);Eq(b.ActorCalls,1);Eq(b.LastTickResult,1);Eq(b.M.I32(Bridge.A+0xf08),0);Eq(b.M.I32(Bridge.A+0xf04),0);Eq(b.M.U32(Bridge.H),100u);});
 Case("exact interval notdue no strategy reads",()=>{var b=new Bridge();b.M.I(Bridge.H,90);Eq(Run(b),0);Eq(b.Dispatches,0);Eq(b.M.Events.Contains($"R8:{Bridge.H+0xa8:x}"),false);Eq(b.M.Events.Count(x=>x=="R8:1e8df68"),1);});
 Case("uint32 wrap due",()=>{var b=new Bridge();b.M.I(Bridge.H,-10);b.M.I(Bridge.G+0x1c,5);Eq(Run(b),1);Eq(b.M.U32(Bridge.H),5u);});
 Case("null current skipsowner yet stamps",()=>{var b=new Bridge();b.M.U(Bridge.H+0xa8,0);Eq(Run(b),1);Eq(b.Dispatches,0);Eq(b.M.Events.Contains($"R8:{Bridge.H+0xb8:x}"),false);Eq(b.M.U32(Bridge.H),100u);});
 Case("null owner skipsvtable yet stamps",()=>{var b=new Bridge();b.M.U(Bridge.H+0xb8,0);Eq(Run(b),1);Eq(b.M.Events.Contains($"R8:{Bridge.S:x}"),false);Eq(b.M.U32(Bridge.H),100u);});
 Case("capturedfn beforefreshownerandcurrent",()=>{var b=new Bridge();b.M.After=(a,n)=>{if(a==Bridge.T+0x10){b.M.U(Bridge.T+0x10,0xdead);b.M.U(Bridge.H+0xb8,Bridge.A2);b.M.U(Bridge.H+0xa8,Bridge.S2);}};Eq(Run(b),1);Eq(b.LastReceiver,Bridge.S2);Eq(b.LastActor,Bridge.A2);Eq(b.M.I32(Bridge.A+0xf08),7);Eq(b.M.I32(Bridge.A2+0xf08),0);});
 Case("freshsecondclock after Tick",()=>{var b=new Bridge();b.M.After=(a,n)=>{if(a==Bridge.A+0xf08)b.M.I(Bridge.G+0x1c,123);};Eq(Run(b),1);Eq(b.M.U32(Bridge.H),123u);Eq(b.M.Events.Count(x=>x=="R8:1e8df68"),2);});
 Case("freshglobalroot forsecondFrame",()=>{var b=new Bridge();b.M.I(Bridge.G+0x100+0x1c,456);b.M.After=(a,n)=>{if(a==Bridge.A+0xf08)b.M.U(0x1e8e4c8,Bridge.G+0x100);};Eq(Run(b),1);Eq(b.M.U32(Bridge.H),456u);});
 Case("unknown AI table required",()=>{var b=new Bridge();b.M.U(Bridge.S,0x80000);b.M.U(0x80010,0xe09052);Reject(()=>Run(b));Eq(b.M.U32(Bridge.H),0u);});
 Case("unknown AI function required",()=>{var b=new Bridge();b.M.U(Bridge.T+0x10,0xdead);Reject(()=>Run(b));Eq(b.ActorCalls,0);});
 Case("unknown KNpc subclass table rejected even matchingtarget",()=>{var b=new Bridge();b.M.U(Bridge.A,0x80000);b.M.U(0x80010,0x5d74e8);Reject(()=>Run(b));Eq(b.M.I32(Bridge.A+0xf08),7);});
 Case("unknown actor virtual target required",()=>{var b=new Bridge();b.M.U(Bridge.N+0x10,0xdead);Reject(()=>Run(b));Eq(b.M.U32(Bridge.H),0u);});
 Case("captured actor leaf survives slotmutation",()=>{var b=new Bridge();b.M.After=(a,n)=>{if(a==Bridge.N+0x10)b.M.U(Bridge.N+0x10,0xdead);};Eq(Run(b),1);Eq(b.ActorCalls,1);});
 Case("sameaddress copiedactor wrapper rejected",()=>{var b=new Bridge();Reject(()=>b.ActorVirtual(new Actor(b.M,Bridge.A)));Eq(b.ActorCalls,0);});
 Case("deadactor lifetime required",()=>{var b=new Bridge();b.Actor.Live=false;Reject(()=>Run(b));Eq(b.Dispatches,0);});
 Case("deadstrategy lifetime required",()=>{var b=new Bridge();b.First.Live=false;Reject(()=>Run(b));Eq(b.Dispatches,0);});
 Case("current null mutation afterguard fails native reread notdefault",()=>{var b=new Bridge();int n=0;b.M.After=(a,w)=>{if(a==Bridge.H+0xa8&&++n==1)b.M.U(Bridge.H+0xa8,0);};Missing(()=>Run(b));Eq(b.M.U32(Bridge.H),0u);});
 Case("unclosed search required no schedulerstamp",()=>{var b=new Bridge();b.M.I(Bridge.A+0xf08,0);b.M.I(Bridge.A+0xf10,100);Reject(()=>Run(b));Eq(b.M.U32(Bridge.H),0u);});
 Case("timeout restore stillrequired notfake",()=>{var b=new Bridge();b.M.I(Bridge.A+0xf64,1);b.M.I(Bridge.G+0x126f94,0);Reject(()=>Run(b));Eq(b.M.I32(Bridge.A+0xf64),1);Eq(b.M.U32(Bridge.H),0u);});
 Case("missing clock root required",()=>{var b=new Bridge();b.M.Data.Remove(0x1e8e4c8);Missing(()=>Run(b));Eq(b.Dispatches,0);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SCHEDULER_KNOWN_CANONICAL_TICK_ONLY_NOT_GAME_AI",scenarios=cases.Count,checks,cases}));
 }
}
