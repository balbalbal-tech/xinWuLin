using GsAiStaticRecovery.Approach;
using System.Text.Json;
sealed class RequiredFp:Exception { }
sealed class Required:IApproachFloat32 {
 public Fp32Bits Cvtsi2ss(int x)=>throw new RequiredFp();public bool UcomissAbove(Fp32Bits a,Fp32Bits b)=>throw new RequiredFp();public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>throw new RequiredFp();public Fp32Bits Addss(Fp32Bits a,Fp32Bits b)=>throw new RequiredFp();public int Cvttss2si(Fp32Bits x)=>throw new RequiredFp();
}
// Tokens are deliberately NOT float values. This checks control/argument order only.
sealed class Scripted(bool above,int throwAt=0):IApproachFloat32 {
 public readonly List<string> Calls=new();uint token;int trunc;
 void Log(string s){Calls.Add(s);if(throwAt==Calls.Count)throw new RequiredFp();}
 public Fp32Bits Cvtsi2ss(int x){Log("C:"+x);return new(++token);}
 public bool UcomissAbove(Fp32Bits a,Fp32Bits b){Log($"A:{a.Bits},{b.Bits}");return above;}
 public Fp32Bits Divss(Fp32Bits a,Fp32Bits b){Log($"D:{a.Bits},{b.Bits}");return new(++token);}
 public Fp32Bits Addss(Fp32Bits a,Fp32Bits b){Log($"+:{a.Bits},{b.Bits}");return new(++token);}
 public int Cvttss2si(Fp32Bits x){Log("T:"+x.Bits);return ++trunc==1?111:222;}
}
sealed class Output(string name,List<string> writes):IApproachI32Output {public void WriteI32(int x)=>writes.Add(name+":"+x);}
static class Program {
 static int checks;static readonly List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string name,Action run){run();cases.Add(name);}
 static void Reject(Action run){try{run();}catch(RequiredFp){checks++;return;}throw new Exception("required FP accepted");}
 static void Main(){
  Case("missing FP dependency never default numeric",()=>{var w=new List<string>();Reject(()=>new ApproachPointCore(new Required()).Approach641FAA(0,0,300,0,new Output("x",w),new Output("y",w),66));Eq(w.Count,0);});
  Case("zero standOff source default40 and strict above branch",()=>{var f=new Scripted(true);var w=new List<string>();Eq(new ApproachPointCore(f).Approach641FAA(5,7,8,11,new Output("x",w),new Output("y",w),0),1);Eq(string.Join("|",f.Calls),"C:7|C:40|A:2,1");Eq(string.Join("|",w),"x:5|y:7");});
  Case("nonzero negative standOff is not clamped",()=>{var f=new Scripted(true);var w=new List<string>();_=new ApproachPointCore(f).Approach641FAA(5,7,8,11,new Output("x",w),new Output("y",w),-5);Eq(f.Calls[1],"C:-5");Eq(w.Count,2);});
  Case("intMin abs remains wrapped for source conversion",()=>{var f=new Scripted(true);var w=new List<string>();_=new ApproachPointCore(f).Approach641FAA(int.MinValue,0,0,0,new Output("x",w),new Output("y",w),1);Eq(f.Calls[0],"C:-2147483648");Eq(w[0],"x:-2147483648");});
  Case("Manhattan sum wraps before conversion",()=>{var f=new Scripted(true);var w=new List<string>();_=new ApproachPointCore(f).Approach641FAA(int.MaxValue,int.MaxValue,0,0,new Output("x",w),new Output("y",w),1);Eq(f.Calls[0],"C:-2");Eq(w.Count,2);});
  Case("false branch exact SSE dependency order not numeric proof",()=>{var f=new Scripted(false);var w=new List<string>();Eq(new ApproachPointCore(f).Approach641FAA(10,20,110,220,new Output("x",w),new Output("y",w),66),1);Eq(string.Join("|",f.Calls),"C:300|C:66|A:2,1|C:-100|C:66|D:1,4|D:3,5|C:110|+:7,6|T:8|C:-200|C:66|D:1,10|D:9,11|C:220|+:13,12|T:14");Eq(string.Join("|",w),"x:111|y:222");});
  Case("FP failure before X store produces no fabricated point",()=>{var f=new Scripted(false,10);var w=new List<string>();Reject(()=>new ApproachPointCore(f).Approach641FAA(10,20,110,220,new Output("x",w),new Output("y",w),66));Eq(w.Count,0);});
  Case("FP failure after X store does not rollback source write",()=>{var f=new Scripted(false,11);var w=new List<string>();Reject(()=>new ApproachPointCore(f).Approach641FAA(10,20,110,220,new Output("x",w),new Output("y",w),66));Eq(string.Join("|",w),"x:111");});
  Case("aliased native output projection retains X then Y order",()=>{var f=new Scripted(false);var w=new List<string>();var o=new Output("same",w);_=new ApproachPointCore(f).Approach641FAA(10,20,110,220,o,o,66);Eq(string.Join("|",w),"same:111|same:222");Eq(f.Calls.Count,17);});
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_CONTROL_ORDER_ONLY_SCRIPTED_FP_NOT_NUMERIC_APPROACH",scenarios=cases.Count,checks,cases}));
 }
}
