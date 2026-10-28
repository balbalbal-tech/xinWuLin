using System.Text.Json;
using GsAiStaticRecovery.HolderC0;
using GsAiStaticRecovery.C0Transition;
class Memory
{
 public Dictionary<ulong,ulong> Words=new(); public List<string> Log=new();
 public Dictionary<ulong,Queue<ulong>> ScriptedReads=new();
 public Image At(ulong address)=>new(this,address);
}
class Image(Memory m,ulong address):IC0Image
{
 public IC0Image AddressAt(long offset){ulong target=unchecked(address+(ulong)offset);m.Log.Add($"LEA({address:x},{offset:x})={target:x}");return m.At(target);}
 public ulong ReadU64(int offset){ulong key=unchecked(address+(ulong)offset);ulong value=m.ScriptedReads.TryGetValue(key,out var q)&&q.Count>0?q.Dequeue():m.Words[key];m.Log.Add($"R({key:x})={value:x}");return value;}
 public void WriteU64(int offset,ulong value){ulong key=unchecked(address+(ulong)offset);m.Log.Add($"W({key:x},{value:x})");m.Words[key]=value;}
}
class Native(Memory m):ITransitionNative
{
 public Action<ulong>? Delete; public bool Stop;
 public IC0Image Resolve(ulong pointer){m.Log.Add($"Resolve({pointer:x})");return m.At(pointer);}
 public void DeleteArray13543C0(ulong pointer){m.Log.Add($"Delete({pointer:x})");Delete?.Invoke(pointer);if(Stop)throw new InjectedStop();}
}
class InjectedStop:Exception {}
class Adapter(ITransitionNative native):IC0Native
{
 public void Unknown59278C(IC0Image container)=>BoundaryTransition.Auxiliary59278C(container,native);
}
class Program
{
 static int checks;static List<object> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Trace(Memory m,params string[] expected){Eq(string.Join("|",m.Log),string.Join("|",expected));}
 static void Record(string name,Memory m)=>cases.Add(new{name,operations=m.Log.Count,trace=m.Log.ToArray()});
 static void Main()
 {
  ulong[] values=[0,1,503,504,ulong.MaxValue,ulong.MaxValue-503,0x8000000000000000,0x7fffffffffffffff];
  foreach(ulong value in values)
  {
   var m=new Memory();m.Words[0x2000]=value;var n=new Native(m);
   BoundaryTransition.Rebind5933C8(m.At(0x1000),0x2000,n);
   ulong end=unchecked(value+504);Eq(m.Words[0x1018],0x2000UL);Eq(m.Words[0x1008],value);Eq(m.Words[0x1010],end);
   Trace(m,"W(1018,2000)","Resolve(2000)",$"R(2000)={value:x}",$"W(1008,{value:x})",$"R(1008)={value:x}",$"W(1010,{end:x})");Record($"rebind-wrap-{value:x}",m);
  }
  // Write precedes dereference even when pointer aliases the very first destination.
  {
   var m=new Memory();m.Words[0x1018]=99;BoundaryTransition.Rebind5933C8(m.At(0x1000),0x1018,new Native(m));
   Eq(m.Words[0x1008],0x1018UL);Eq(m.Words[0x1010],0x1210UL);
   Trace(m,"W(1018,1018)","Resolve(1018)","R(1018)=1018","W(1008,1018)","R(1008)=1018","W(1010,1210)");Record("rebind-alias-write-before-dereference",m);
  }
  foreach(ulong fresh in values)
  {
   var m=new Memory();m.Words[0x2000]=73;m.ScriptedReads[0x1008]=new Queue<ulong>([fresh]);
   BoundaryTransition.Rebind5933C8(m.At(0x1000),0x2000,new Native(m));ulong end=unchecked(fresh+504);
   Eq(m.Words[0x1008],73UL);Eq(m.Words[0x1010],end);
   Trace(m,"W(1018,2000)","Resolve(2000)","R(2000)=49","W(1008,49)",$"R(1008)={fresh:x}",$"W(1010,{end:x})");Record($"rebind-fresh-read-{fresh:x}",m);
  }
  foreach(ulong pointer in values)
  {
   var m=new Memory();BoundaryTransition.Release593396(m.At(0x100),pointer,new Native(m));Trace(m,$"Delete({pointer:x})");Record($"release-including-zero-{pointer:x}",m);
  }
  foreach(bool mutate in new[]{false,true})foreach(bool wrap in new[]{false,true})
  {
   var m=new Memory();m.Words[0x110]=0x123;m.Words[0x118]=0x4000;m.Words[0x128]=0x2000;
   ulong cursor=wrap?ulong.MaxValue-7:0x3000;ulong next=unchecked(cursor+8);ulong active=mutate?next:0x2008;
   m.Words[active]=0x8000;var n=new Native(m);
   if(mutate)n.Delete=p=>{Eq(p,0x4000UL);m.Words[0x128]=cursor;m.Words[0x118]=0xdead;};
   BoundaryTransition.Auxiliary59278C(m.At(0x100),n);
   Eq(m.Words[0x110],0x8000UL);Eq(m.Words[0x118],0x8000UL);Eq(m.Words[0x120],0x81f8UL);Eq(m.Words[0x128],active);
   Trace(m,"R(110)=123","R(118)=4000","Delete(4000)",$"R(128)={(mutate?cursor:0x2000):x}","LEA(100,10)=110",$"W(128,{active:x})",$"Resolve({active:x})",$"R({active:x})=8000","W(118,8000)","R(118)=8000","W(120,81f8)","R(118)=8000","W(110,8000)");Record($"aux-mutate{mutate}-wrap{wrap}",m);
  }
  {
   var m=new Memory();m.Words[0x110]=1;m.Words[0x118]=0;var n=new Native(m){Stop=true};bool stopped=false;
   try{BoundaryTransition.Auxiliary59278C(m.At(0x100),n);}catch(InjectedStop){stopped=true;}
   Eq(stopped,true);Eq(m.Words[0x110],1UL);Trace(m,"R(110)=1","R(118)=0","Delete(0)");Record("aux-required-stop-no-later-read-or-write",m);
  }
  // Direct 593BBA ignores receiver/count but forwards exact pointer including zero.
  foreach(ulong count in values)
  {
   var m=new Memory();BoundaryTransition.Release593BBA(m.At(0x100),0,count,new Native(m));Trace(m,"Delete(0)");Record($"release-direct-unused-count-{count:x}",m);
  }
  foreach(bool equal in new[]{false,true})
  {
   var m=new Memory();m.Words[0x110]=0x123;m.Words[0x120]=equal?0x12fUL:0x130UL;m.Words[0x118]=0x4000;m.Words[0x128]=0x2000;m.Words[0x2008]=0x8000;
   HolderC0Core.Step591F0E(m.At(0x100),new Adapter(new Native(m)));
   if(equal){Eq(m.Words[0x110],0x8000UL);Eq(m.Words[0x120],0x81f8UL);Eq(m.Log.Count(x=>x.StartsWith("Delete(")),1);Eq(m.Log.Last(),"W(110,8000)");}
   else{Eq(m.Words[0x110],0x12fUL);Eq(m.Words[0x120],0x130UL);Trace(m,"R(110)=123","R(120)=130","R(110)=123","R(110)=123","W(110,12f)");}
   Record($"frozen-step-composed-equal{equal}",m);
  }
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",source="new-managed-injected-tests-not-original-execution",scenarios=cases.Count,checks,operations=cases.Cast<dynamic>().Sum(x=>(int)x.operations),cases,originalExecuted=false,originalEmulated=false,allocatorRecovered=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
 }
}
