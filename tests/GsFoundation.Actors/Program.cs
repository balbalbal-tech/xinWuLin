using System.Numerics;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static int checks, categories;
    static void Check(bool condition, string name) { checks++; if(!condition) throw new Exception(name); }
    static void Case(Action action) { action(); categories++; }
    static Recovered_NpcEntryDecision N(int stamp,int kind,int frame) => Recovered_ActorHeartbeatEntry.EvaluateNpcEntry(stamp,kind,frame);
    static Recovered_PlayerPulseDecision P(long seconds,byte latch=1,int connection=0,uint counter=0) => Recovered_ActorHeartbeatEntry.EvaluatePlayerPulse(seconds,latch,connection,counter);
    static void Main(string[] args)
    {
        Case(()=> {var d=N(7,0,7);Check(d.Disposition==Recovered_NpcEntryDisposition.SameFrameEarlyReturn && !d.WritesFrameStamp && d.FrameStampAfterAt18E8==7 && d.NextOriginalInstruction==0x5aae9f,"duplicate frame");});
        Case(()=> {var d=N(7,11,7);Check(d.Disposition==Recovered_NpcEntryDisposition.SameFrameEarlyReturn && !d.WritesFrameStamp,"frame gate precedes kind");});
        Case(()=> {var d=N(7,11,8);Check(d.Disposition==Recovered_NpcEntryDisposition.Kind11EarlyReturn && d.WritesFrameStamp && d.FrameStampAfterAt18E8==8 && d.NextOriginalInstruction==0x5aaea2,"kind11 store before early return");});
        Case(()=> {var d=N(7,4,8);Check(d.Disposition==Recovered_NpcEntryDisposition.UnrestoredNpcBodyRequired && d.NextOriginalInstruction==0x5aa0e7,"kind4 body remains explicit");});
        Case(()=> {foreach(int kind in new[]{int.MinValue,-1,0,1,7,10,12,14,int.MaxValue})Check(N(1,kind,2).Disposition==Recovered_NpcEntryDisposition.UnrestoredNpcBodyRequired,"no invented kind rejection");});
        Case(()=> {Check(N(0,0,0).Disposition==Recovered_NpcEntryDisposition.SameFrameEarlyReturn,"raw zero initial state is not overridden");Check(N(-1,11,0).FrameStampAfterAt18E8==0,"explicit alternate initial stamp");});
        Case(()=> {foreach(int f in new[]{int.MinValue,-1,0,1,int.MaxValue})Check(!N(f,11,f).WritesFrameStamp,"all frame bit patterns equality");});
        Case(()=> {var d=N(int.MaxValue,0,int.MinValue);Check(d.WritesFrameStamp && d.FrameStampAfterAt18E8==int.MinValue,"frame wrap is equality not ordering");});
        Case(()=> {var d=N(100,0,90);Check(d.WritesFrameStamp && d.FrameStampAfterAt18E8==90,"frame rewind not rejected");});
        Case(()=> {var a=N(0,0,1);var b=N(a.FrameStampAfterAt18E8,0,1);Check(a.WritesFrameStamp && !b.WritesFrameStamp,"two lists same frame");});
        Case(()=> {var a=N(0,11,1);var b=N(a.FrameStampAfterAt18E8,0,1);Check(b.Disposition==Recovered_NpcEntryDisposition.SameFrameEarlyReturn,"kind changes after stamp do not reopen same frame");});
        Case(()=> {var a=P(46800);Check(a.ExactSecondCondition && a.UnexecutedCall.HasValue && !a.WritesLatchImmediately && a.LatchBeforeAnyDeferredCallAtBC==1,"exact second deferred");});
        Case(()=> {foreach(long t in new[]{46799L,46801L,133199L,133201L}){var a=P(t,0);Check(!a.ExactSecondCondition && a.WritesLatchImmediately && a.LatchBeforeAnyDeferredCallAtBC==1 && a.UnexecutedCall is null,"adjacent seconds rearm");}});
        Case(()=> {foreach(byte latch in new byte[]{1,2,255})Check(P(46800,latch).UnexecutedCall.HasValue,"nonzero latch not just1");Check(P(46800,0).UnexecutedCall is null,"zero latch");});
        Case(()=> {foreach(int c in new[]{int.MinValue,-7,-1}){var p=P(46800,2,c);Check(p.UnexecutedCall is null && p.LatchBeforeAnyDeferredCallAtBC==2,"negative field2fc preserves latch");}Check(P(46800,1,int.MaxValue).UnexecutedCall.HasValue,"nonnegative field");});
        Case(()=> {var p=P(46800,1,12,99);var call=p.UnexecutedCall!.Value;Check(call.OriginalTarget==0x64f77a && call.ArgumentAtEsi==12 && call.ArgumentAtEdx==34 && call.ArgumentAtEcx==0,"original call registers");Check(p.CounterBeforeAnyDeferredCallAt172CE0==99 && call.CounterIncrementAfterObservedReturn==1 && call.LatchAfterObservedReturnAtBC==0,"writes deferred until external return");});
        Case(()=> {var p=P(46800,1,0,uint.MaxValue);Check(p.CounterBeforeAnyDeferredCallAt172CE0==uint.MaxValue && p.UnexecutedCall!.Value.CounterIncrementAfterObservedReturn==1 && Recovered_ActorHeartbeatEntry.ProjectPlayerWritesAfterObservedReturn(uint.MaxValue).CounterAt172CE0==0,"source counter32 wrap");});
        Case(()=> {var p=P(46800,0);Check(p.NextOriginalInstruction==0x4dc192,"no fake skip past tasks/NPC lookup");Check(P(46800).NextOriginalInstruction==0x4dc158,"suspend at unresolved call");});
        Case(()=> {Check(P(-39600).ExactSecondCondition,"negative exact second");Check(!P(-39601).ExactSecondCondition && !P(-39599).ExactSecondCondition,"negative remainder neighbors");});
        Case(()=> {var armed=P(46799,0);var missed=P(46801,armed.LatchBeforeAnyDeferredCallAtBC);Check(missed.UnexecutedCall is null,"missed exact second does not catch up");});
        Case(()=> {var p=P(46800);var pendingAgain=P(46800,p.LatchBeforeAnyDeferredCallAtBC);Check(pendingAgain.UnexecutedCall.HasValue,"no pretend boundary completion");var afterActual=P(46800,p.UnexecutedCall!.Value.LatchAfterObservedReturnAtBC);Check(afterActual.UnexecutedCall is null,"observed-return projection suppresses repeat");});
        Case(()=> {foreach(long t in new[]{long.MinValue,long.MinValue+1,long.MinValue+46799,long.MinValue+46800,-86400L,-1,0,1,46800,long.MaxValue})Check(P(t).ExactSecondCondition==InstructionExactSecond(t),"64-bit extreme instruction projection");});
        Case(()=> {ulong bits=0x123456789abcdef0;for(int i=0;i<10000;i++){unchecked {bits=bits*6364136223846793005UL+1442695040888963407UL;}long t=unchecked((long)bits);Check(P(t).ExactSecondCondition==InstructionExactSecond(t),"signed magic division equivalence");}});
        Case(()=> {var r=new Random(1234);for(int i=0;i<10000;i++){int f=r.Next(int.MinValue,int.MaxValue),s=r.Next(int.MinValue,int.MaxValue),k=r.Next(-30,31);var d=N(s,k,f);Check(d.WritesFrameStamp==(s!=f),"frame gate fuzz");Check(d.FrameStampAfterAt18E8==f,"frame bit projection");}});
        Case(()=> {var p=P(46800,1,0,99);Check(p.UnexecutedCall!.Value.CounterIncrementAfterObservedReturn==1,"pending records operation not pre-call prediction");var after=Recovered_ActorHeartbeatEntry.ProjectPlayerWritesAfterObservedReturn(500);Check(after.CounterAt172CE0==501 && after.LatchAtBC==0,"opaque callee may alter counter; read after observed return");});
        Case(()=> {for(long day=-1000;day<=1000;day++)Check(P(day*86400+46800).ExactSecondCondition,"positive and negative exact-second progression");});
        var result=new {categories,assertions=checks,npcBodyExecuted=false,playerDeferredCallsExecuted=0,originalGsExecuted=false};
        Console.WriteLine(JsonSerializer.Serialize(result));
        if(args.Length==1) {Directory.CreateDirectory(args[0]);File.WriteAllText(Path.Combine(args[0],"tests.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");}
    }
    // Independent arithmetic reconstruction of LEA, signed IMUL high64, SAR and remainder,
    // not executable emulation. Original input ELF is never loaded into executable memory.
    static bool InstructionExactSecond(long seconds)
    {
        BigInteger bits=(new BigInteger(seconds)-46800) & ((BigInteger.One<<64)-1);
        BigInteger signed=bits>long.MaxValue ? bits-(BigInteger.One<<64):bits;
        BigInteger high=(signed * BigInteger.Parse("1749024623285053783")) >> 64; // 0x1845c8a0ce512957
        BigInteger quotient=(high>>13)-(signed>>63);
        Check(quotient==signed/86400,"multiply-high quotient equals signed truncation");
        Check(signed-quotient*86400==signed%86400,"multiply-high remainder equals signed remainder");
        return signed-quotient*86400==0;
    }
}
