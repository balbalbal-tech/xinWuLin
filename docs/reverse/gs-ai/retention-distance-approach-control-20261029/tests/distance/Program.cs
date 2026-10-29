using System.Text.Json;
using GsAiStaticRecovery.SkillLookupPartial;
using GsAiStaticRecovery.KSkillFields;
static class Program {
 static int checks;static List<string> cases=new();static int[] initial=null!;static JsonDocument tables=null!;
 static RetentionBridge New()=>new(initial,tables.RootElement.GetProperty("tables"));
 static RetentionBridge Pos()=>new(initial,tables.RootElement.GetProperty("tables"),recoveredPosition:true);
 static RetentionBridge Ranged()=>new(initial,tables.RootElement.GetProperty("tables"),recoveredPosition:true,recoveredRange:true);
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Reject<T>(Action a)where T:Exception{try{a();}catch(T){checks++;return;}throw new Exception("required accepted");}
 static void Cleared(RetentionBridge b){Reject<ConsumerRequired>(b.Run);Eq(b.F.A.ReadU32(0xefc),0u);Eq(b.F.A.ReadI32(0xf00),0);Eq(b.F.A.ReadI32(0xf24),1);Eq(b.F.A.ReadI32(0xf5c),0);Eq(b.U32(0x1ef8),100u);Eq(b.Native.Distances,0);Eq(b.Native.Rands,0);Eq(b.Native.Searches,0);}
 static void Main(){
  initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));
  Case("unmatched UID actualRegionUID then clears",()=>{var b=New();b.F.M.I(0x1efc,999);Cleared(b);Eq(b.Dispatches,1);});
  Case("action5 rejects retained target",()=>{var b=New();b.F.M.I(0x8140,5);Cleared(b);});
  Case("action6 rejects retained target",()=>{var b=New();b.F.M.I(0x8140,6);Cleared(b);});
  Case("target80000 rejects",()=>{var b=New();b.F.M.I(0x9448,0x80000);Cleared(b);});
  Case("targetpredicate C1 bit2 rejects",()=>{var b=New();b.F.M.I(0x84c4,2);Cleared(b);});
  Case("targetpredicate C1 masked4000 rejects",()=>{var b=New();b.F.M.I(0x84c4,0x4000);Cleared(b);});
  Case("targetpredicate C2 bit1 rejects",()=>{var b=New();b.F.M.I(0x84c8,1);Cleared(b);});
  Case("valid target doesnotfakeattack hitsrequiredposition",()=>{var b=New();bool stop=false;try{b.Run();}catch(InvalidOperationException e)when(e.Message=="required original Position5FFC8A"){stop=true;}Eq(stop,true);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Consumers,0);Eq(b.U32(0x1ef8),0u);Eq(b.Native.Distances,0);});
  Case("unknown memberA0 rejects admission",()=>{var b=New();b.F.M.U(RetentionBridge.S+0xa0,0);Reject<InvalidOperationException>(b.Run);Eq(b.Dispatches,0);Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("unknown memberadjust rejects admission",()=>{var b=New();b.F.M.U(RetentionBridge.S+0xa8,8);Reject<InvalidOperationException>(b.Run);Eq(b.Dispatches,0);});
  Case("unknown resolver tableC0 rejects admission",()=>{var b=New();b.F.M.U(RetentionBridge.T+0xc0,0xdead);Reject<InvalidOperationException>(b.Run);Eq(b.Dispatches,0);});
  Case("deadstrategy lifecycle rejects",()=>{var b=New();b.F.M.RequireStrategy(RetentionBridge.S).Live=false;Reject<InvalidOperationException>(b.Run);Eq(b.Dispatches,0);});
  Case("deadtarget canonical pool rejects notnull default",()=>{var b=New();b.F.B.Live=false;Reject<InvalidOperationException>(b.Run);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Consumers,0);});
  Case("missingregion backing doesnotclear",()=>{var b=New();b.F.M.Bytes.Remove(0x90010);Reject<KeyNotFoundException>(b.Run);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.U32(0x1ef8),0u);});
  Case("sameaddress foreign actor wrapper rejected",()=>{var b=New();Reject<InvalidOperationException>(()=>b.ActorGate(new Actor(b.F.M,0x1000)));});
  Case("flags138 scheduler exclusion leaves target",()=>{var b=New();b.F.M.I(0x1138,2);Reject<ConsumerRequired>(b.Run);Eq(b.Dispatches,0);Eq(b.F.A.ReadU32(0xefc),11u);});

  Case("position composition exact fixture A/B values",()=>{var b=Pos();var a=b.Native.Position5FFC8A(b.F.A);var c=b.Native.Position5FFC8A(b.F.B);Eq(a.X,0);Eq(a.Y,0);Eq(c.X,10);Eq(c.Y,0);});
  Case("position original read ordering and two region base reads",()=>{var b=Pos();b.F.M.Trace.Clear();_=b.Native.Position5FFC8A(b.F.A);Eq(string.Join("|",b.F.M.Trace),"R4@1090=0|R4@108c=0|R4@1084=0|R4@1080=0|R4@107c=0|R8@1e8df68=80000|R8@80000=81000|R4@1074=0|R4@81028=1|R8@81018=90000|R4@90168=0|R8@81018=90000|R4@9016c=0");});
  Case("position signed fractions not distance rounding",()=>{var b=Pos();b.F.M.I(0x1080,2);b.F.M.I(0x1084,-3);b.F.M.I(0x108c,-1);b.F.M.I(0x1090,-1025);b.F.M.I(0x90168,100);b.F.M.I(0x9016c,200);var p=b.Native.Position5FFC8A(b.F.A);Eq(p.X,163);Eq(p.Y,102);});
  Case("position wrap32 coordinate arithmetic",()=>{var b=Pos();b.F.M.I(0x90168,int.MaxValue);b.F.M.I(0x1080,1);var p=b.Native.Position5FFC8A(b.F.A);Eq(p.X,unchecked(int.MaxValue+32));Eq(p.Y,0);});
  Case("negative region original zero branch skips world bound",()=>{var b=Pos();b.F.M.I(0x107c,-1);b.F.M.Bytes.Remove(0x81028);b.F.M.Trace.Clear();var p=b.Native.Position5FFC8A(b.F.A);Eq(p.X,0);Eq(p.Y,0);Eq(b.F.M.Trace.Any(x=>x.StartsWith("R4@81028=")),false);});
  Case("upper invalid region original zero branch",()=>{var b=Pos();b.F.M.I(0x107c,1);var p=b.Native.Position5FFC8A(b.F.A);Eq(p.X,0);Eq(p.Y,0);});
  Case("missing GOT does not invent zero position",()=>{var b=Pos();b.F.M.Bytes.Remove(0x1e8df68);Reject<KeyNotFoundException>(()=>b.Native.Position5FFC8A(b.F.A));Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("missing original region Y fails without target clearing",()=>{var b=Pos();b.F.M.Bytes.Remove(0x9016c);Reject<KeyNotFoundException>(()=>b.Native.Position5FFC8A(b.F.A));Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("second region pointer reread observes real backing mutation",()=>{var b=Pos();b.F.M.I(0x9216c,777);b.F.M.AfterRead=t=>{if(t=="R4@90168=0")b.F.M.U(0x81018,0x92000);};b.F.M.Trace.Clear();var p=b.Native.Position5FFC8A(b.F.A);Eq(p.X,0);Eq(p.Y,777);Eq(b.F.M.Trace.Count(x=>x.StartsWith("R8@81018=")),2);});
  Case("position canonical actor and live lifetime admission",()=>{var b=Pos();Reject<InvalidOperationException>(()=>b.Native.Position5FFC8A(new Actor(b.F.M,b.F.A.Address)));b.F.A.Live=false;Reject<InvalidOperationException>(()=>b.Native.Position5FFC8A(b.F.A));});
  Case("scheduler valid target uses positions but range remains required",()=>{var b=Pos();b.F.M.I(0x2448,0x4000);bool stop=false;try{b.Run();}catch(InvalidOperationException e)when(e.Message=="required original CurrentSkillRange56D66A"){stop=true;}Eq(stop,true);Eq(b.Dispatches,1);Eq(b.Consumers,0);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Native.Distances,0);Eq(b.Native.Rands,0);Eq(b.U32(0x1ef8),0u);Eq(b.F.M.Trace.Count(x=>x.StartsWith("R8@81018="))>=4,true);});

  Case("range shares exact retained Backing and original actor",()=>{var b=Ranged();Eq(ReferenceEquals(b.Range!.Memory.Backing,b.F.M),true);Eq(ReferenceEquals(b.Range.OriginalActor,b.F.A),true);Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("actual mode0 marked20 nested18 range source chain",()=>{var b=Ranged();Eq(b.Native.CurrentSkillRange56D66A(b.F.A),100);Eq(b.Range!.Calls28,1);Eq(b.Range.Calls20,1);Eq(b.Range.Calls18,1);});
  Case("range nested source modifier same retained bytes",()=>{var b=Ranged();b.Range!.Modifier(25,50);Eq(b.Native.CurrentSkillRange56D66A(b.F.A),175);Eq(b.F.M.Trace.Any(x=>x.StartsWith("R4@71028=")),true);});
  Case("negative native range preserved when extraattr zero",()=>{var b=Ranged();b.F.M.I(RetainedRangeBridge.S+3*352+3*4+0x98,-3);Eq(b.Native.CurrentSkillRange56D66A(b.F.A),-3);});
  Case("missing modifier storage remains required",()=>{var b=Ranged();b.F.M.Bytes.Remove(b.F.A.Address+0x1978);Reject<KeyNotFoundException>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("unknown range slot20 rejected",()=>{var b=Ranged();b.F.M.U(RetainedRangeBridge.T+0x20,0xdead);Reject<RequiredLookupBoundary>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));});
  Case("unknown range slot18 rejected",()=>{var b=Ranged();b.F.M.U(RetainedRangeBridge.T+0x18,0xdead);Reject<RequiredLookupBoundary>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));});
  Case("unmarked skill not fabricated initialized",()=>{var b=Ranged();b.F.M.I(RetainedRangeBridge.S+3*352+0x98,0);Reject<RequiredSkillInitialization>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));});
  Case("range foreign actor and foreign view rejected",()=>{var b=Ranged();Reject<RequiredLookupBoundary>(()=>new RetainedRangeBridge(b.F.M,new Actor(b.F.M,b.F.A.Address)));Reject<RequiredLookupBoundary>(()=>b.Range!.Range(new RangeActor(b.Range.Memory,b.F.A)));});
  Case("range dead retained actor rejected",()=>{var b=Ranged();b.F.A.Live=false;Reject<InvalidOperationException>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));});
  Case("range missing actual manager GOT rejected",()=>{var b=Ranged();b.F.M.Bytes.Remove(0x1e8d920);Reject<KeyNotFoundException>(()=>b.Native.CurrentSkillRange56D66A(b.F.A));});
  Case("range cloned skill view does not own capability",()=>{var b=Ranged();var r=b.Range!;var slot=r.ReadSlot20(r.Skill.ReadVTable00());Reject<RequiredLookupBoundary>(()=>slot.Invoke(new RetainedRangeBridge.SkillView(r,RetainedRangeBridge.S),3,3,r.RangeActor));});
  Case("scheduler real range far target still requires approach",()=>{var b=Ranged();b.F.M.I(0x2448,0x4000);b.F.M.I(0x808c,300*1024);bool stop=false;try{b.Run();}catch(InvalidOperationException e)when(e.Message=="required original ApproachPoint641FAA"){stop=true;}Eq(stop,true);Eq(b.Dispatches,1);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Range!.Calls28,1);Eq(b.Range.Calls20,1);Eq(b.Range.Calls18,1);Eq(b.Native.Distances,0);Eq(b.Native.Rands,0);});
  Case("scheduler near target no fake command consumer",()=>{var b=Ranged();b.F.M.I(0x2448,0x4000);Reject<ConsumerRequired>(b.Run);Eq(b.Consumers,1);Eq(b.U32(0x1ef8),100u);Eq(b.F.A.ReadU32(0xefc),11u);Eq(b.Range!.Calls20,1);});
  Case("range captured20 before fresh level on same backing",()=>{var b=Ranged();b.F.M.I(RetainedRangeBridge.S+4*352+3*4+0x98,200);b.F.M.AfterRead=t=>{if(t.StartsWith("R8@1c228d0="))b.F.M.Put(b.F.A.Address+0x1392,4,1);};Eq(b.Native.CurrentSkillRange56D66A(b.F.A),200);Eq(b.Range!.Calls28,1);Eq(b.F.M.Trace.Any(t=>t=="R1@2392=4"),true);});
  Case("range captured20 target not fresh reread default",()=>{var b=Ranged();b.F.M.AfterRead=t=>{if(t.StartsWith("R8@1c228d0="))b.F.M.U(RetainedRangeBridge.T+0x20,0xdead);};Eq(b.Native.CurrentSkillRange56D66A(b.F.A),100);Eq(b.Range!.Calls20,1);Eq(b.F.M.ReadU64(RetainedRangeBridge.T+0x20),0xdeadUL);});
  Case("range captured18 target not fresh reread default",()=>{var b=Ranged();b.F.M.AfterRead=t=>{if(t.StartsWith("R8@1c228c8="))b.F.M.U(RetainedRangeBridge.T+0x18,0xdead);};Eq(b.Native.CurrentSkillRange56D66A(b.F.A),100);Eq(b.Range!.Calls18,1);Eq(b.F.M.ReadU64(RetainedRangeBridge.T+0x18),0xdeadUL);});
  Case("range extraattr applies after source nested add",()=>{var b=Ranged();b.Range!.Modifier(25,0);b.F.M.I(b.F.A.Address+0x778,(7<<16)+50);Eq(b.Native.CurrentSkillRange56D66A(b.F.A),187);Eq(b.Range.Calls20,1);});
  Case("distance adapter uses same retained backing and required FP",()=>{var b=Ranged();var fp=new CaptureDistanceFp();var d=new RetainedDistanceBridge(b.F,b.F.A,fp);Eq(ReferenceEquals(d.Memory,b.F.M),true);Reject<RequiredDistanceFp>(()=>d.Distance(3,1));Eq(fp.Calls,1);Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("distance fractional subtraction precedes shift unlike rounded positions",()=>{var b=Ranged();b.F.M.I(0x108c,1024);b.F.M.I(0x808c,1);var fp=new CaptureDistanceFp();Reject<RequiredDistanceFp>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Squared,0);Eq(b.Native.Position5FFC8A(b.F.A).X-b.Native.Position5FFC8A(b.F.B).X,1);});
  Case("distance negative fractional arithmetic shift preserved",()=>{var b=Ranged();b.F.M.I(0x108c,1);b.F.M.I(0x808c,1024);var fp=new CaptureDistanceFp();Reject<RequiredDistanceFp>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Squared,1);});
  Case("distance squared DWORD sum wraps before signed conversion",()=>{var b=Ranged();b.F.M.I(0x1080,2048);b.F.M.I(0x808c,0);var fp=new CaptureDistanceFp();Reject<RequiredDistanceFp>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Squared,0);});
  Case("distance different worlds integer minus1 without FP",()=>{var b=Ranged();b.F.M.I(0x8074,1);var fp=new CaptureDistanceFp();Eq(new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1),-1);Eq(fp.Calls,0);Eq(b.F.A.ReadU32(0xefc),11u);});
  Case("distance missing original GOT stays required",()=>{var b=Ranged();b.F.M.Bytes.Remove(0x1e8e4c8);var fp=new CaptureDistanceFp();Reject<KeyNotFoundException>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Calls,0);});
  Case("distance missing target does not fabricate zero or minus1",()=>{var b=Ranged();var fp=new CaptureDistanceFp();Reject<KeyNotFoundException>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,-1));Eq(fp.Calls,0);});
  Case("distance dead pool actor retains canonical lifetime rejection",()=>{var b=Ranged();b.F.B.Live=false;var fp=new CaptureDistanceFp();Reject<InvalidOperationException>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Calls,0);});
  Case("distance first pool result must equal retained actor",()=>{var b=Ranged();var fp=new CaptureDistanceFp();bool exact=false;try{_=new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(1,2);}catch(InvalidOperationException e)when(e.Message=="required exact first retained distance actor"){exact=true;}Eq(exact,true);Eq(fp.Calls,0);});
  Case("distance foreign same-address actor view rejected",()=>{var b=Ranged();Reject<InvalidOperationException>(()=>new RetainedDistanceBridge(b.F,new Actor(b.F.M,b.F.A.Address),new CaptureDistanceFp()));});
  Case("distance second manager observes mutation without recapturing first",()=>{var b=Ranged();var m=b.F.M;m.I(0xc1008,4);m.U(0xc1000,0xc2000);m.U(0xc2008,b.F.C.Address);m.I(b.F.C.Address+0x74,1);m.AfterRead=t=>{if(t=="R8@b1018=1000")m.U(0x12d9e8,0xc1000);};m.Trace.Clear();var fp=new CaptureDistanceFp();Eq(new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1),-1);Eq(m.Trace.Count(t=>t.StartsWith("R8@1e8e4c8=")),2);Eq(m.Trace.Contains("R8@12d9e8=b0000")&&m.Trace.Contains("R8@12d9e8=c1000"),true);Eq(fp.Calls,0);});
  Case("distance different-region path reuses actual PositionCore",()=>{var b=Ranged();b.F.M.I(0x108c,10*1024);b.F.M.I(0x807c,-1);b.F.M.Trace.Clear();var fp=new CaptureDistanceFp();Reject<RequiredDistanceFp>(()=>new RetainedDistanceBridge(b.F,b.F.A,fp).Distance(3,1));Eq(fp.Squared,100);Eq(b.F.M.Trace.Count(t=>t.StartsWith("R8@81018=")),2);Eq(b.F.A.ReadU32(0xefc),11u);});
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_FIXED_DOMAIN_SCHEDULER_RETAINED_TARGET_INVALIDATION_ONLY",scenarios=cases.Count,checks,cases}));
 }
}
