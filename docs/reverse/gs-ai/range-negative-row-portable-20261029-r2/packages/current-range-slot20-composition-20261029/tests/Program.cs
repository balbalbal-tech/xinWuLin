using GsAiStaticRecovery.SkillLookupPartial;
using GsAiStaticRecovery.KSkillFields;
using System.Text.Json;
static class Program {
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Fails<T>(Action a)where T:Exception{try{a();}catch(T){checks++;return;}throw new Exception("required failure missing");}
 static void Main(){
 Case("actualcache marked28 actual20 actual18 emptyrealmodifier",()=>{var b=new Bridge();Eq(b.Range(),100);Eq(b.Calls28,1);Eq(b.Calls20,1);Eq(b.Calls18,1);Eq(b.Memory.Events.Contains("8:1001978"),true);});
 Case("actualnonzeroactor nestedmodifier changesrange",()=>{var b=new Bridge();b.Modifier();Eq(b.Range(),125);Eq(b.Memory.Events.Contains("4:71028"),true);});
 Case("zeroextraattr preservesnegative",()=>{var b=new Bridge();b.Modifier(add:-500);Eq(b.Range(),-400);});
 Case("nonzeroextraattr originalhighID percent",()=>{var b=new Bridge();b.Modifier();b.Memory.I(Bridge.A+0x778,(7<<16)+50);Eq(b.Range(),187);});
 Case("nonzeroextraattr negativeclamp",()=>{var b=new Bridge();b.Modifier(add:-500);b.Memory.I(Bridge.A+0x778,1);Eq(b.Range(),0);});
 Case("targetguard after actualLookup",()=>{var b=new Bridge();b.Memory.I(Bridge.A+0xf00,0);Eq(b.Range(),0);Eq(b.Calls28,1);Eq(b.Calls20,0);});
 Case("negativelevel zero afterrealmap no28",()=>{var b=new Bridge();b.Memory.Put(Bridge.A+0x1392,255,1);Eq(b.Range(),0);Eq(b.Calls28,0);Eq(b.Calls20,0);});
 Case("unmarked stillrequiredinit",()=>{var b=new Bridge();b.Memory.I(Bridge.S+3*352+0x98,0);Fails<RequiredSkillInitialization>(()=>b.Range());Eq(b.Calls20,0);});
 Case("cachemiss stillrequiredallocator",()=>{var b=new Bridge();b.Memory.U(Bridge.Cache+8,0);Fails<RequiredLookupBoundary>(()=>b.Range());Eq(b.Calls20,0);});
 Case("sameaddress clonedactor notcanonical",()=>{var b=new Bridge();Fails<RequiredLookupBoundary>(()=>b.Range(new Actor(b.Memory,Bridge.A)));});
 Case("unknown20 target required",()=>{var b=new Bridge();b.Memory.U(Bridge.T+0x20,0xdead);Fails<RequiredLookupBoundary>(()=>b.Range());Eq(b.Calls18,0);});
 Case("unknown18 target required",()=>{var b=new Bridge();b.Memory.U(Bridge.T+0x18,0xdead);Fails<RequiredLookupBoundary>(()=>b.Range());});
 Case("captured20 before freshchangedlevel",()=>{var b=new Bridge();b.Modifier();b.Memory.I(Bridge.S+4*352+3*4+0x98,200);b.Memory.After=(a,n)=>{if(a==Bridge.T+0x20){b.Memory.U(Bridge.T+0x20,0xdead);b.Memory.Put(Bridge.A+0x1392,4,1);}};Eq(b.Range(),225);});
 Case("freshmanagerroot canonicalrequired",()=>{var b=new Bridge();Eq(b.Range(),100);b.Memory.U(0x1e8d920,0xbeef);Fails<RequiredLookupBoundary>(()=>b.Range());});
 Case("missingmodifier storage notempty",()=>{var b=new Bridge();b.Memory.Data.Remove(Bridge.A+0x1978);Fails<KeyNotFoundException>(()=>b.Range());Eq(b.Calls18,1);});
 Case("deadskill lifecycle required",()=>{var b=new Bridge();b.Skill.Live=false;Fails<RequiredLookupBoundary>(()=>b.Range());Eq(b.Calls20,0);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_CURRENT_RANGE_MODE0_SLOT20_SAME_BACKING_PARTIAL",scenarios=cases.Count,checks,cases}));
 }
}
