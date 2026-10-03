using System.Numerics;
using System.Text.Json;
using Jianxia2.Server.GS.ClockReference;
using Ref = Jianxia2.Server.GS.ClockReference.Recovered_LegacyClockReference;
using Gate = Jianxia2.Server.GS.ClockReference.Recovered_LegacyGateDisposition;
using Stat = Jianxia2.Server.GS.ClockReference.Recovered_LegacyStatisticsDisposition;

internal static class Program
{
    private static int _checks;
    private static readonly List<string> Passed=[];
    private static readonly List<object> Vectors=[];
    private static readonly JsonSerializerOptions JsonOptions=new(){WriteIndented=true};
    private static void Check(bool good,string why){_checks++;if(!good)throw new Exception(why);}
    private static void Test(string name,Action a){a();Passed.Add(name);Console.WriteLine("PASS "+name);}
    private static int I32(BigInteger x){uint u=(uint)(x&uint.MaxValue);return unchecked((int)u);}
    private static uint U32(BigInteger x)=>(uint)(x&uint.MaxValue);
    private static long I64(BigInteger x){ulong u=(ulong)(x&ulong.MaxValue);return unchecked((long)u);}
    private static Recovered_LegacyStatisticsState State(int baseline=0,int frame=0,int elapsed=0,int fps=18)
        =>new(baseline,frame,elapsed,fps,new(123,456));
    private static void Tests()
    {
        Test("01 original timeval omission and millisecond truncation",()=>{
            Check(Ref.ReadElapsedReference(new(10,999999),new(10,900000))==900,"start microseconds not subtracted");
            Check(Ref.ReadElapsedReference(new(10,123),new(11,999))==1000,"truncate current microseconds");
            Check(Ref.ReadElapsedReference(new(10,987654),new(11,1000))==1001,"1000-microsecond boundary"); });
        Test("02 signed timeval division and wrapping widths",()=>{
            Check(Ref.ReadElapsedReference(new(10,0),new(9,-999))==-1000,"signed microseconds truncates toward zero");
            Check(Ref.ReadElapsedReference(new(10,0),new(9,-1000))==-1001,"negative quotient");
            Check(Ref.ReadElapsedReference(new(0,0),new(4294967296,0))==0,"seconds narrowed to low32");
            Check(Ref.ReadElapsedReference(new(long.MinValue,0),new(long.MaxValue,0))==-1000,"64-bit difference then narrow"); });
        Test("03 normal 18-frame path preserves prior histories and needs no CPU",()=>{
            var history=new Recovered_RejectClockHistory(1234,9876);
            foreach(var(frame,ms,allow)in new[]{(0,0,true),(1,55,false),(1,56,true),(2,111,false),(2,112,true)}){
                var d=Ref.EvaluateGate(frame,0,18,ms,history);
                Check((d.Disposition==Gate.NormalReturn1)==allow,"normal gate boundary");
                Check(d.HistoryAtProgramPoint==history&&d.ObservedCpuLow32 is null,"no synthesized/moved CPU history");}
            var ignored=Ref.EvaluateGate(0,0,18,0,history,long.MaxValue);Check(ignored.Disposition==Gate.NormalReturn1&&ignored.ObservedCpuLow32 is null,"supplied-but-not-source-read clock ignored"); });
        Test("04 rejected gate requires an explicit CPU observation",()=>{
            var h=new Recovered_RejectClockHistory(100,10);var d=Ref.EvaluateGate(1,0,18,0,h);
            Check(d.Disposition==Gate.CpuObservationRequired&&d.OriginalReturnAtProgramPoint is null&&d.NextOriginalInstruction==0x67b33d&&d.HistoryAtProgramPoint==h,"missing required sample halts at call"); });
        Test("05 zero prior clock seeds history without forced advancement",()=>{
            var d=Ref.EvaluateGate(1,0,18,0,new(0,123),9_000_000);
            Check(d.Disposition==Gate.FallbackReturn0&&d.HistoryAtProgramPoint==new Recovered_RejectClockHistory(9_000_000,0)&&d.CpuDeltaBits==9_000_000,"nonzero sentinel guard"); });
        Test("06 unsigned CPU threshold exact 999999 versus 1000000",()=>{
            var h=new Recovered_RejectClockHistory(1,0);var a=Ref.EvaluateGate(1,0,18,0,h,1_000_000);var b=Ref.EvaluateGate(1,0,18,0,h,1_000_001);
            Check(a.Disposition==Gate.FallbackReturn0&&a.CpuDeltaBits==999999,"999999 idle");
            Check(b.Disposition==Gate.DiagnosticReturnRequiredBeforeForce&&b.CpuDeltaBits==1000000,"1000000 requests source diagnostic"); });
        Test("07 forced path stops before diagnostic and history writes",()=>{
            var h=new Recovered_RejectClockHistory(100,77);var d=Ref.EvaluateGate(1,0,18,0,h,1_000_100);
            Check(d.HistoryAtProgramPoint==h&&d.OriginalReturnAtProgramPoint is null&&d.ProjectedReturnAfterDiagnostic==1,"no executed success fabricated");
            Check(d.HistoryAfterDiagnosticReturns==new Recovered_RejectClockHistory(1_000_100,0)&&d.PendingDiagnosticTarget==0xf6029c&&!d.OriginalDiagnosticExecuted,"deferred post-log projection"); });
        Test("08 CPU low32 wrap/decrease/error bits retain original unsigned behavior",()=>{
            var small=Ref.EvaluateGate(1,0,18,0,new(0xffffff00,0),0x100000010L);Check(small.CpuDeltaBits==272&&small.Disposition==Gate.FallbackReturn0,"low32 forward wrap");
            var back=Ref.EvaluateGate(1,0,18,0,new(100,0),99);Check(back.CpuDeltaBits==uint.MaxValue&&back.Disposition==Gate.DiagnosticReturnRequiredBeforeForce,"decrease is huge unsigned delta");
            Check(Ref.EvaluateGate(1,0,18,0,new(100,0),-1).ObservedCpuLow32==uint.MaxValue,"clock error return has no original special guard"); });
        Test("09 elapsed difference is diagnostic-only",()=>{
            var a=Ref.EvaluateGate(1,0,18,0,new(100,0),101);var b=Ref.EvaluateGate(1,0,18,0,new(100,0x80000000),101);
            Check(a.Disposition==b.Disposition&&b.ElapsedDeltaBits==0x80000000,"wall delta never substitutes for CPU threshold"); });
        Test("10 each rejection refreshes the interval; normal acceptance does not",()=>{
            var seed=new Recovered_RejectClockHistory(100,0);var first=Ref.EvaluateGate(1,0,18,0,seed,600100);
            var second=Ref.EvaluateGate(1,0,18,0,first.HistoryAtProgramPoint,1200100);
            Check(second.Disposition==Gate.FallbackReturn0&&second.CpuDeltaBits==600000,"not cumulative since first reject");
            var normal=Ref.EvaluateGate(0,0,18,0,first.HistoryAtProgramPoint);
            Check(normal.HistoryAtProgramPoint==first.HistoryAtProgramPoint,"normal path preserves last rejected observation"); });
        Test("11 gate subtraction itself wraps before signed test",()=>{
            var d=Ref.EvaluateGate(int.MaxValue,0,0,0,new(3,4));Check(d.WrappedGateExpression==-1000&&d.Disposition==Gate.NormalReturn1,"wrapped product");
            int e=I32(((BigInteger)int.MinValue-int.MaxValue)*1000-(BigInteger)int.MinValue*int.MaxValue);
            Check(Ref.EvaluateGate(int.MinValue,int.MaxValue,int.MinValue,int.MaxValue,new(1,1)).WrappedGateExpression==e,"full subtraction/product domain"); });
        Test("12 normal supported-domain compatibility without replacing default",()=>{
            for(int frame=0;frame<200;frame++)for(int elapsed=0;elapsed<12000;elapsed+=53){
                bool expected=(long)frame*1000<=18L*elapsed;var d=Ref.EvaluateGate(frame,0,18,elapsed,new(17,19));
                Check((d.Disposition==Gate.NormalReturn1)==expected,"published normal arithmetic stays compatible");} });
        Test("13 accepted CPU observation is separately required",()=>{
            var s=State();var d=Ref.EvaluateAcceptedStatistics(180,10000,s);
            Check(d.Disposition==Stat.AcceptedCpuObservationRequired&&d.StateAtProgramPoint==s&&d.NextOriginalInstruction==0x67b52f,"no guessed accepted CPU sample"); });
        Test("14 179/180 signed statistics threshold and prior sample writes",()=>{
            var s=State();var a=Ref.EvaluateAcceptedStatistics(179,10000,s,1000);var b=Ref.EvaluateAcceptedStatistics(180,10000,s,2000);
            Check(a.Disposition==Stat.NoStatisticsUpdate&&a.StateAtProgramPoint.AcceptedHistory==new Recovered_AcceptedClockHistory(10000,1000),"sample history written even without FPS update");
            Check(a.StateAtProgramPoint.StatisticsFrameAt18==0&&b.MeasuredQuotient==18&&b.StateAtProgramPoint.StatisticsFrameAt18==180,"180 samples FPS"); });
        Test("15 reset check remains nested under statistics sampling",()=>{
            var d=Ref.EvaluateAcceptedStatistics(64800,1000,State(frame:64799),999);
            Check(d.Disposition==Stat.NoStatisticsUpdate&&d.StateAtProgramPoint.FrameBaselineAt20==0,"large baseline delta alone does not reset"); });
        Test("16 reset strict 64799/64800 signed edge",()=>{
            var a=Ref.EvaluateAcceptedStatistics(64799,1000,State(),100);var b=Ref.EvaluateAcceptedStatistics(64800,1000,State(),100);
            Check(a.Disposition==Stat.StatisticsUpdated&&b.Disposition==Stat.ResetObservationsRequired,"strict greater than 64799");
            Check(b.StateAtProgramPoint.FrameBaselineAt20==0&&b.StateAtProgramPoint.StatisticsFrameAt18==64800&&b.StateAtProgramPoint.StatisticsElapsedAt14==1000,"statistics writes precede deferred reset"); });
        Test("17 divide zero traps before FPS/statistics/reset writes",()=>{
            var s=State(elapsed:1000,fps:23);var d=Ref.EvaluateAcceptedStatistics(64800,1000,s,999);
            Check(d.Disposition==Stat.DivideByZeroAt67B5CD&&d.NextOriginalInstruction==0x67b5cd&&d.MeasuredQuotient is null,"explicit division fault");
            Check(d.StateAtProgramPoint==s with{AcceptedHistory=new(1000,999)}&&d.FrameAfterAcceptedIncrement==64800,"earlier writes retained, later reset absent"); });
        Test("18 signed IDIV overflow traps even when reset threshold exceeded",()=>{
            var s=State(elapsed:1,fps:37);var d=Ref.EvaluateAcceptedStatistics(268435456,0,s,123);
            Check(d.DivisionNumerator==int.MinValue&&d.DivisionDenominator==-1&&d.Disposition==Stat.DivideOverflowAt67B5CD,"INT_MIN divided by -1");
            Check(d.StateAtProgramPoint.StatisticsFrameAt18==0&&d.StateAtProgramPoint.MeasuredFpsAt12EF04==37&&d.StateAtProgramPoint.FrameBaselineAt20==0,"no future writes on fault"); });
        Test("19 negative divisor and wrapping deltas retain signed rounding",()=>{
            var d=Ref.EvaluateAcceptedStatistics(180,0,State(elapsed:10001),-1);
            Check(d.MeasuredQuotient==-17&&d.StateAtProgramPoint.AcceptedHistory.CpuLow32At26AAAE4==uint.MaxValue,"signed truncation toward zero");
            var wrapped=Ref.EvaluateAcceptedStatistics(int.MinValue,1,State(frame:int.MaxValue),7);Check(wrapped.WrappedFrameDelta==1&&wrapped.Disposition==Stat.NoStatisticsUpdate,"signed frame delta wraps"); });
        Test("20 reset writes before first sample, then stop and start ordering",()=>{
            var d=Ref.EvaluateAcceptedStatistics(64800,1000,State(),100);var timer=new Recovered_LegacyTimerState(new(10,20),new(30,40));
            var zero=Ref.ProjectRequiredReset(d,timer);Check(zero.Disposition==Recovered_LegacyResetDisposition.StopObservationRequired&&zero.TimerAtProgramPoint==timer&&zero.StateAtProgramPoint.FrameBaselineAt20==64800&&zero.StateAtProgramPoint.StatisticsElapsedAt14==0,"pre-sample source writes");
            var one=Ref.ProjectRequiredReset(d,timer,new(100,900000));Check(one.Disposition==Recovered_LegacyResetDisposition.StartObservationRequired&&one.TimerAtProgramPoint.StartAt00==timer.StartAt00&&one.TimerAtProgramPoint.StopAt10==new Recovered_TimevalObservation(100,900000),"first sample only stop field");
            var two=Ref.ProjectRequiredReset(d,timer,new(100,900000),new(101,100));Check(two.Disposition==Recovered_LegacyResetDisposition.ProjectionComplete&&two.TimerAtProgramPoint.StartAt00==new Recovered_TimevalObservation(101,100)&&two.SuppliedTimevalObservationCount==2,"second distinct observed start");
            Check(two.StateAtProgramPoint.StatisticsFrameAt18==64800&&two.StateAtProgramPoint.MeasuredFpsAt12EF04==64800&&two.StateAtProgramPoint.AcceptedHistory==d.StateAtProgramPoint.AcceptedHistory,"reset preserves frame-stat/FPS/CPU history"); });
        Test("21 reset cannot skip required first observation or follow a fault",()=>{
            var timer=new Recovered_LegacyTimerState(new(0,0),new(0,0));var good=Ref.EvaluateAcceptedStatistics(64800,1,State(),1);var fault=Ref.EvaluateAcceptedStatistics(64800,0,State(),1);
            foreach(Action action in new Action[]{()=>Ref.ProjectRequiredReset(good,timer,startObservation:new(1,2)),()=>Ref.ProjectRequiredReset(fault,timer,new(1,2),new(3,4))}){
                bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,"invalid observation order/state rejected");} });
        Test("22 reset does not correct the original start-usec omission",()=>{
            var d=Ref.EvaluateAcceptedStatistics(64800,1000,State(),100);var r=Ref.ProjectRequiredReset(d,new(new(0,0),new(0,0)),new(100,940000),new(100,950000));
            Check(Ref.ReadElapsedReference(r.TimerAtProgramPoint.StartAt00,new(100,950000))==950,"same instant can read nonzero elapsed after reset"); });
        Test("23 independent BigInteger timer and signed-multiply divisor oracle",()=>{
            var rng=new Random(92893);byte[] bytes=new byte[8];
            for(int i=0;i<10000;i++){
                rng.NextBytes(bytes);long start=BitConverter.ToInt64(bytes);rng.NextBytes(bytes);long now=BitConverter.ToInt64(bytes);rng.NextBytes(bytes);long us=BitConverter.ToInt64(bytes);
                BigInteger high=((BigInteger)us*0x20c49ba5e353f7cfL)>>64;BigInteger q=(high>>7)-(us>>63);
                Check(q==(BigInteger)us/1000,"source signed reciprocal divide by1000");
                Check(Ref.ReadElapsedReference(new(start,777),new(now,us))==I32(((BigInteger)now-start)*1000+q),"independent timer equation");
                if(i<8)Vectors.Add(new{kind="timer",start,now,us,result=Ref.ReadElapsedReference(new(start,777),new(now,us))});
            }
            foreach(long us in new[]{long.MinValue,long.MaxValue,-1001L,-999L,0L,999L,1000L}){
                BigInteger hi=((BigInteger)us*0x20c49ba5e353f7cfL)>>64;Check((hi>>7)-(us>>63)==(BigInteger)us/1000,"timer division extremes");} });
        Test("24 independent full-width gate oracle",()=>{
            var rng=new Random(31373);byte[] b=new byte[4];int Next(){rng.NextBytes(b);return BitConverter.ToInt32(b);}
            for(int i=0;i<10000;i++){
                int f=Next(),baseFrame=Next(),fps=Next(),e=Next();uint previous=unchecked((uint)Next());uint pe=unchecked((uint)Next());long cpu=I64(((BigInteger)Next()<<32)|unchecked((uint)Next()));
                int equation=I32(((BigInteger)f-baseFrame)*1000-(BigInteger)fps*e);uint delta=U32((BigInteger)cpu-previous);
                var d=Ref.EvaluateGate(f,baseFrame,fps,e,new(previous,pe),cpu);
                var expected=equation<=0?Gate.NormalReturn1:(previous!=0&&delta>999999?Gate.DiagnosticReturnRequiredBeforeForce:Gate.FallbackReturn0);
                Check(d.Disposition==expected&&d.WrappedGateExpression==equation,"independent signed gate and unsigned CPU condition");
                if(i<8)Vectors.Add(new{kind="gate",frame=f,baseline=baseFrame,fps,elapsed=e,previousCpu=previous,previousElapsed=pe,cpu,disposition=(int)d.Disposition,expression=d.WrappedGateExpression});
            } });
        Test("25 independent statistics-state arithmetic oracle",()=>{
            var rng=new Random(12349);byte[] b=new byte[4];int Next(){rng.NextBytes(b);return BitConverter.ToInt32(b);}
            for(int i=0;i<10000;i++){
                int f=Next(),sf=Next(),se=Next(),baseline=Next(),e=Next();long cpu=Next();var before=State(baseline,sf,se);var d=Ref.EvaluateAcceptedStatistics(f,e,before,cpu);
                int delta=I32((BigInteger)f-sf),num=I32((BigInteger)delta*1000),den=I32((BigInteger)e-se);
                var expected=delta<=179?Stat.NoStatisticsUpdate:den==0?Stat.DivideByZeroAt67B5CD:num==int.MinValue&&den==-1?Stat.DivideOverflowAt67B5CD:I32((BigInteger)f-baseline)>64799?Stat.ResetObservationsRequired:Stat.StatisticsUpdated;
                Check(d.Disposition==expected,"independent signed nesting/fault/reset branch");
                Check(d.StateAtProgramPoint.AcceptedHistory==new Recovered_AcceptedClockHistory(unchecked((uint)e),unchecked((uint)cpu)),"sample state written first");
                if(delta>179&&den!=0&&!(num==int.MinValue&&den==-1))Check(d.MeasuredQuotient==(int)((BigInteger)num/den),"independent signed IDIV");
                if(i<8)Vectors.Add(new{kind="statistics",frame=f,baseline,statisticsFrame=sf,statisticsElapsed=se,elapsed=e,cpu,disposition=(int)d.Disposition,quotient=d.MeasuredQuotient});
            } });
        Test("26 reference component has no default scheduler or native-call dependency",()=>{
            var assembly=typeof(Ref).Assembly;
            Check(assembly.GetReferencedAssemblies().All(a=>a.Name!.StartsWith("System.",StringComparison.Ordinal)),"reference-only library has no Lifecycle scheduler reference");
            Check(assembly.GetTypes().SelectMany(t=>t.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance)).All(m=>(m.Attributes&System.Reflection.MethodAttributes.PinvokeImpl)==0),"no PInvoke/native clock entry"); });
        Test("27 observed reset samples may go backward without monotonic invention",()=>{
            var d=Ref.EvaluateAcceptedStatistics(64800,1000,State(),100);var reset=Ref.ProjectRequiredReset(d,new(new(0,0),new(0,0)),new(2000,999000),new(1999,100));
            Check(reset.TimerAtProgramPoint.StopAt10.Seconds==2000&&reset.TimerAtProgramPoint.StartAt00.Seconds==1999,"preserve independently supplied wall observations"); });
    }
    public static int Main(string[] args)
    {
        try{
            if(args.Length!=1)throw new ArgumentException("Require runtime output directory");Tests();Directory.CreateDirectory(args[0]);
            File.WriteAllText(Path.Combine(args[0],"reference-vectors.json"),JsonSerializer.Serialize(Vectors,JsonOptions)+"\n");
            var result=new{status="PASS",scenarios=Passed.Count,assertions=_checks,vectors=Vectors.Count,originalGsExecuted=false,originalClocksCalled=false,worldCallbacksExecuted=false,defaultLifecycleChanged=false,passed=Passed};
            File.WriteAllText(Path.Combine(args[0],"tests.json"),JsonSerializer.Serialize(result,JsonOptions)+"\n");Console.WriteLine($"CLOCK_REFERENCE_PASS scenarios={Passed.Count} assertions={_checks} vectors={Vectors.Count}");return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
