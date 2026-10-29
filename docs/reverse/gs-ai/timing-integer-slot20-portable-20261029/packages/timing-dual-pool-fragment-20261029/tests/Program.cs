using GsRecovery.TimingDualPool20261029;
using System.Text.Json;
static class Program {
 const ulong A=0x1000,L=0x2000,O=0x3000,G=0x100000,P=0x4000,Q=0x5000,Arr=0x6000,Arr2=0x7000,Got=0x1e8e4c8;
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Case(string n,Action f){f();cases.Add(n);}
 static void Missing(Action f){try{f();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing backing accepted");}
 static (Mem,DualPoolFragment) New(){var m=new Mem();return(m,new(m));}
 static void Base(Mem m){m.I(A+0x15c,7);m.I(A+0xe8,1);m.I(A+0x1348,2);m.U(Got,G);m.U(G+0x12a9e8,P);m.U(G+0x12a9f8,Q);m.I(P+8,3);m.U(P,Arr);m.U(Arr+8,L);m.I(Q+8,3);m.U(Q,Arr2);m.U(Arr2+16,O);m.I(L+8,42);m.I(A+0xec,42);m.I(O+8,84);m.I(A+0x1344,84);m.Put(O+0x62c,2,1);m.Put(O+0x62d,20,1);m.Put(O+0x62e,99,2);m.I(L+0x1c0+0x92*4,10);m.I(L+0x1c0+0xa2*4,20);m.I(O+0x78,150);}
 static void Main(){
 Case("guardkind fallback noindices orroots",()=>{var(m,f)=New();m.I(A+0x15c,0);m.I(A+0x1c0+0x92*4,5);Eq(f.Apply(A,0,1,2),new FragmentResult(6,2,FragmentPath.CurrentActorFallback));Eq(string.Join(',',m.Events),"4:115c,4:1408");});
 Case("nonpositive first index fallback shortcircuit",()=>{foreach(int i in new[]{0,-1,int.MinValue}){var(m,f)=New();m.I(A+0x15c,7);m.I(A+0xe8,i);m.I(A+0x1c0+0xa2*4,7);Eq(f.Apply(A,-1,1,2),new FragmentResult(1,9,FragmentPath.CurrentActorFallback));Eq(m.Events.Count,3);}});
 Case("nonpositive second index fallback",()=>{var(m,f)=New();m.I(A+0x15c,7);m.I(A+0xe8,1);m.I(A+0x1348,0);m.I(A+0x1c0+0x92*4,7);Eq(f.Apply(A,0,1,2).AccumulatorB4,8);Eq(m.Events.Count,4);});
 Case("success modes and signed division edges",()=>{foreach(int mode in new[]{0,1,-1,int.MinValue})foreach(int v in new[]{int.MinValue,-101,-100,-99,-10,-9,-1,0,1,9,10,99,100,int.MaxValue}){var(m,f)=New();Base(m);m.I(O+0x78,v);int div=(int)((long)v/10);Eq(f.Apply(A,mode,int.MaxValue,int.MinValue),mode==0?new FragmentResult(unchecked(int.MaxValue+10+div),int.MinValue,FragmentPath.LinkedActorAndObject):new FragmentResult(int.MaxValue,unchecked(int.MinValue+20+div),FragmentPath.LinkedActorAndObject));}});
 Case("first null still second lookup thenreject nofallback",()=>{var(m,f)=New();Base(m);m.U(Arr+8,0);Eq(f.Apply(A,0,1,2),new FragmentResult(1,2,FragmentPath.ResolvedObjectRejected));Eq(m.Events.Contains("8:7010"),true);Eq(m.Events.Any(x=>x=="4:2008"||x=="4:3008"),false);});
 Case("first null with missing secondpool mustfail",()=>{var(m,f)=New();Base(m);m.U(Arr+8,0);m.Data.Remove(G+0x12a9f8);Missing(()=>f.Apply(A,0,1,2));});
 Case("firstUID mismatch doesn'tread secondUID",()=>{var(m,f)=New();Base(m);m.I(A+0xec,41);Eq(f.Apply(A,0,1,2).Path,FragmentPath.ResolvedObjectRejected);Eq(m.Events.Contains("4:3008"),false);});
 Case("object null after first UID check",()=>{var(m,f)=New();Base(m);m.U(Arr2+16,0);Eq(f.Apply(A,0,1,2).Path,FragmentPath.ResolvedObjectRejected);Eq(m.Events.TakeLast(2).SequenceEqual(new[]{"4:2008","4:10ec"}),true);});
 Case("objectUID mismatch nofieldread",()=>{var(m,f)=New();Base(m);m.I(A+0x1344,83);Eq(f.Apply(A,0,1,2).Path,FragmentPath.ResolvedObjectRejected);Eq(m.Events.Contains("1:362c"),false);});
 Case("predicate false skipsattribute",()=>{var(m,f)=New();Base(m);m.Put(O+0x62c,0,1);Eq(f.Apply(A,0,1,2),new FragmentResult(1,2,FragmentPath.ResolvedObjectRejected));Eq(m.Events.Contains("4:2408"),false);});
 Case("freshroot betweendifferentpools",()=>{var(m,f)=New();Base(m);m.U(G+0x100+0x12a9f8,Q);int n=0;m.After=(a,w)=>{if(a==Got&&++n==1)m.U(Got,G+0x100);};Eq(f.Apply(A,0,0,0).AccumulatorB4,25);Eq(n,2);Eq(m.Events.Contains($"8:{G+0x100+0x12a9f8:x}"),true);});
 Case("firstindex reread notcapturedguard",()=>{var(m,f)=New();Base(m);int n=0;m.After=(a,w)=>{if(a==A+0xe8&&++n==1)m.I(A+0xe8,-1);};Eq(f.Apply(A,0,1,2).Path,FragmentPath.ResolvedObjectRejected);Eq(m.Events.Contains("4:4008"),false);Eq(m.Events.Contains("8:7010"),true);});
 Case("secondindex reread notcapturedguard",()=>{var(m,f)=New();Base(m);int n=0;m.After=(a,w)=>{if(a==A+0x1348&&++n==1)m.I(A+0x1348,-1);};Eq(f.Apply(A,0,1,2).Path,FragmentPath.ResolvedObjectRejected);Eq(m.Events.Contains("4:5008"),false);});
 Case("UID readsactual beforeexpected fresh",()=>{var(m,f)=New();Base(m);m.I(A+0xec,0);m.After=(a,w)=>{if(a==L+8)m.I(A+0xec,42);if(a==O+8)m.I(A+0x1344,84);};Eq(f.Apply(A,0,0,0).Path,FragmentPath.LinkedActorAndObject);});
 Case("attribute captured beforefreshobject78",()=>{var(m,f)=New();Base(m);m.After=(a,w)=>{if(a==L+0x1c0+0x92*4)m.I(O+0x78,200);};Eq(f.Apply(A,0,0,0).AccumulatorB4,30);Eq(m.Events.TakeLast(2).SequenceEqual(new[]{"4:2408","4:3078"}),true);});
 Case("missingpredicatefield remainsrequired",()=>{var(m,f)=New();Base(m);m.Data.Remove(O+0x62e);Missing(()=>f.Apply(A,0,0,0));});
 Case("fallback wrap32",()=>{var(m,f)=New();m.I(A+0x15c,0);m.I(A+0x1c0+0xa2*4,int.MaxValue);Eq(f.Apply(A,1,0,1).AccumulatorB8,int.MinValue);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PARTIAL_DUAL_POOL_INTEGER_FRAGMENT_NOT_TIMING",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Mem:IFragmentMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 ulong Read(ulong a,int n){Events.Add($"{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Read(a,4));public ulong ReadU64(ulong a)=>Read(a,8);public byte ReadU8(ulong a)=>(byte)Read(a,1);public ushort ReadU16(ulong a)=>(ushort)Read(a,2);
}
