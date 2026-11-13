using System;
using Jianxia2.BusinessHost.ConfiguredWorld;
static class Program
{
    private sealed class MicroClock:TimeProvider
    {
        internal long Now=1_000_000;
        internal int Reads;
        public override long TimestampFrequency=>1_000_000;
        public override long GetTimestamp(){Reads++;return Now;}
    }
    private static int checks;
    private static void Check(bool condition,string label)
    {
        if(!condition)throw new Exception("FAIL "+label);
        checks++;Console.WriteLine("PASS "+label);
    }
    private static NewFieldAiStrike Observation(long consumed)=>new(
        "fixture-policy","fixture-instance",3,7,11,"fixture-char",0,0,0,
        1,1183,1,1,1,0,0,0,new()){ConsumedAtMilliseconds=consumed};
    private static void ExactBoundary()
    {
        var time=new MicroClock();var probe=new NewMapScopedFieldAiController(time);
        var cue=Observation(0);
        Check(probe.TryGetCueAgeMilliseconds(cue,out int age)&&age==1,"exact age 0 reports conservative 1");
        time.Now=1_249_000;
        Check(probe.TryGetCueAgeMilliseconds(cue,out age)&&age==250,"exact elapsed 249 accepted as age 250");
        time.Now=1_250_000;
        Check(!probe.TryGetCueAgeMilliseconds(cue,out age)&&age==0&&!probe.RetiredForCheck,"exact elapsed 250 rejected without retiring");
    }
    private static void FractionalBoundary()
    {
        var time=new MicroClock();var probe=new NewMapScopedFieldAiController(time);
        time.Now=1_249_999;
        Check(probe.TryGetCueAgeMilliseconds(Observation(0),out int age)&&age==250,"fraction 249.999 accepted conservatively as 250");
        time.Now=1_250_001;
        Check(!probe.TryGetCueAgeMilliseconds(Observation(0),out age)&&age==0,"fraction 250.001 rejected");
        time.Now=1_286_999;
        Check(probe.TryGetCueAgeMilliseconds(Observation(37),out age)&&age==250,"nonzero consumed 37 with 286.999 gives 250");
        time.Now=1_287_000;
        Check(!probe.TryGetCueAgeMilliseconds(Observation(37),out age)&&age==0,"nonzero consumed 37 with 287.000 rejected");
    }
    private static void BackwardClock()
    {
        var time=new MicroClock();var probe=new NewMapScopedFieldAiController(time);
        time.Now=1_100_000;
        Check(probe.TryGetCueAgeMilliseconds(Observation(0),out int age)&&age==101,"cue read before rollback accepted");
        time.Now=1_099_999;
        Check(!probe.TryGetCueAgeMilliseconds(Observation(0),out age)&&age==0&&probe.RetiredForCheck&&
            probe.RetireCalls==1&&!probe.BusyForCheck&&probe.LastTimestampForCheck==1_100_000,
            "backward submillisecond tick rejects and retires through double");
        int reads=time.Reads;time.Now=1_101_000;
        Check(!probe.TryGetCueAgeMilliseconds(Observation(0),out age)&&age==0&&
            time.Reads==reads&&probe.RetireCalls==1&&!probe.BusyForCheck,
            "retired cue read refuses without reading provider");
    }
    static void Main()
    {
        ExactBoundary();FractionalBoundary();BackwardClock();
        if(checks!=10)throw new Exception("count");
        Console.WriteLine("RESULT groups=3 assertions=10 production_changes=0");
    }
}
