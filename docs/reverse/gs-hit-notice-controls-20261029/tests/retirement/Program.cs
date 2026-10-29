using System;
using System.Collections.Generic;
using System.Linq;
using GsAiStaticRecovery.WeightedTarget;

static class Program
{
    static int checks;
    static readonly List<string> cases = new();
    static void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;}
    static Memory New(){var m=new Memory();m.I[0x1078]=m.I[0x107C]=m.I[0x1080]=0;m.I[0x1084]=9;m.I[0x1090]=100;m.I[0x109C]=77;m.P[WeightedTargetRetirement.GlobalGotSlot]=0x2000;m.P[0x12C9E8]=0x3000;m.P[0x10A8]=0x4000;m.I[0x4074]=m.I[0x5074]=2;m.I[0x201C]=100;return m;}
    static void Go(Memory m)=>WeightedTargetRetirement.ClearInvalid5E1DB8(m,0x1000);
    static void Run(string name,Action test){test();cases.Add(name);}
    static void Main()
    {
        Run("empty-no-global-access",()=>{var m=New();m.P.Clear();Go(m);Check(m.Trace.SequenceEqual(new[]{"I:1078","I:107C","I:1080"}),"only-three-slot-reads");});
        Run("negative-index-no-clear",()=>{var m=New();m.I[0x1078]=-1;Go(m);Check(m.I[0x1084]==9&&m.Trace.All(x=>!x.StartsWith("W:")),"nonpositive-not-clear");});
        Run("missing-pool-entry-clear-order",()=>{var m=New();m.I[0x1078]=7;m.Lookup=0;Go(m);Check(m.I[0x1078]==0&&m.I[0x1084]==0,"missing-cleared");Check(m.Trace.Where(x=>x.StartsWith("W:")).SequenceEqual(new[]{"W:1078:0","W:1084:0"}),"index-before-score");Check(m.I[0x1090]==100&&m.I[0x109C]==77,"stamp-and-modifier-untouched");});
        Run("world-short-circuit",()=>{var m=New();m.I[0x1078]=7;m.I[0x5074]=3;Go(m);Check(m.I[0x1078]==0&&!m.Trace.Any(x=>x.StartsWith("A:")),"world-before-action");});
        Run("action5-short-circuit",()=>{var m=New();m.I[0x1078]=7;m.A5=true;Go(m);Check(m.I[0x1078]==0&&!m.Trace.Contains("A:5000:6")&&!m.Trace.Contains("I:201C"),"action5-before6-and-frame");});
        Run("action6-short-circuit",()=>{var m=New();m.I[0x1078]=7;m.A6=true;Go(m);Check(m.I[0x1078]==0&&m.Trace.Contains("A:5000:5")&&m.Trace.Contains("A:5000:6")&&!m.Trace.Contains("I:201C"),"action6-before-frame");});
        Run("inclusive270-and800",()=>{var m=New();m.I[0x1078]=7;m.I[0x201C]=370;m.Distance=800;Go(m);Check(m.I[0x1078]==7&&m.I[0x1084]==9,"both-boundaries-retained");Check(m.Trace.Contains("D:2028:7:11"),"required-distance-args");});
        Run("age271-skips-distance",()=>{var m=New();m.I[0x1078]=7;m.I[0x201C]=371;m.Distance=null;Go(m);Check(m.I[0x1078]==0&&!m.Trace.Any(x=>x.StartsWith("D:")),"strict-age-clear");});
        Run("signed-frame-wrap",()=>{var m=New();m.I[0x1078]=7;m.I[0x201C]=int.MinValue;m.I[0x1090]=int.MaxValue;m.Distance=0;Go(m);Check(m.I[0x1078]==7,"wrap-delta-one");});
        Run("distance801-clears",()=>{var m=New();m.I[0x1078]=7;m.Distance=801;Go(m);Check(m.I[0x1078]==0,"over-distance");});
        Run("distance-negative-clears",()=>{var m=New();m.I[0x1078]=7;m.Distance=-1;Go(m);Check(m.I[0x1078]==0,"negative-distance");});
        Run("distance-required-no-default",()=>{var m=New();m.I[0x1078]=7;m.Distance=null;try{Go(m);throw new Exception("did-not-throw");}catch(InvalidOperationException e)when(e.Message=="required-distance"){}Check(m.I[0x1078]==7&&m.I[0x1084]==9,"exception-before-clear");});
        Run("score-write-exception-no-rollback",()=>{var m=New();m.I[0x1078]=7;m.Lookup=0;m.FailScore=true;try{Go(m);throw new Exception("did-not-throw");}catch(InvalidOperationException e)when(e.Message=="score-write"){}Check(m.I[0x1078]==0&&m.I[0x1084]==9,"index-clear-persists");});
        Run("fresh-owner-and-index-before-distance",()=>{var m=New();m.I[0x1078]=7;m.Distance=12;m.OnIndex=()=>{m.I[0x1078]=8;m.P[WeightedTargetRetirement.GlobalGotSlot]=0x6000;};Go(m);Check(m.Trace.Contains("D:6028:8:11"),"fresh-global-and-slot-not-captured");Check(m.Trace.Count(x=>x=="P:10A8")==2,"owner-pointer-reread");});
        Run("first-index-admission-does-not-capture-second",()=>{var m=New();m.I[0x1078]=7;m.Lookup=0;m.AfterI=(a,n)=>{if(a==0x1078&&n==1)m.I[a]=8;};Go(m);Check(m.Trace.Contains("L:3000:8"),"lookup-second-read");});
        Check(cases.Count==15&&checks==19,"fixed-15-cases-20-checks");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{status="PASS_CONTROL_ORDER_ONLY",caseCount=cases.Count,checks,cases}));
    }
    sealed class Memory:IWeightedTargetRetirementMemory
    {
        internal readonly Dictionary<ulong,int> I=new();internal readonly Dictionary<ulong,ulong>P=new();internal readonly List<string> Trace=new();
        internal ulong Lookup=0x5000;internal bool A5=false,A6=false,FailScore=false;internal int? Distance=null;internal Action? OnIndex=null;internal Action<ulong,int>? AfterI=null;readonly Dictionary<ulong,int> counts=new();
        public ulong ReadPointer(ulong a){Trace.Add($"P:{a:X}");return P.TryGetValue(a,out var v)?v:throw new InvalidOperationException("required-pointer");}
        public int ReadInt32(ulong a){Trace.Add($"I:{a:X}");int v=I.TryGetValue(a,out var x)?x:throw new InvalidOperationException("required-i32");counts.TryGetValue(a,out int n);counts[a]=++n;AfterI?.Invoke(a,n);return v;}
        public void WriteInt32(ulong a,int v){Trace.Add($"W:{a:X}:{v}");if(a==0x1084&&FailScore)throw new InvalidOperationException("score-write");I[a]=v;}
        public ulong Lookup4BB42E(ulong pool,int index){Trace.Add($"L:{pool:X}:{index}");return Lookup;}
        public bool HasAction4D4906(ulong actor,int action){Trace.Add($"A:{actor:X}:{action}");return action==5?A5:action==6?A6:throw new InvalidOperationException("unexpected-action");}
        public int Index4D48BC(ulong actor){Trace.Add($"N:{actor:X}");OnIndex?.Invoke();return 11;}
        public int Distance4CA0A4(ulong root,int target,int owner){Trace.Add($"D:{root:X}:{target}:{owner}");return Distance??throw new InvalidOperationException("required-distance");}
    }
}
