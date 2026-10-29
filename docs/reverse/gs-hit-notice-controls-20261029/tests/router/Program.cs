using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using GsAiStaticRecovery.EventRouter;

static class Program
{
 const ulong A=0x1000,S=0x2000,O=0x3000,ST=0x4000,OT=0x5000,G=0x6000,P=0x7000,AT=0x8000,NS=0x9000,NO=0xa000,GOT=0x1e8e4c8;
 static int checks,cases;
 static void Check(bool x){checks++;if(!x)throw new Exception("check_"+checks);}
 static void Case(Action a){a();cases++;}
 static F Fresh(){var f=new F();f.Ptrs[S]=ST;f.Ptrs[O]=OT;f.Ptrs[ST+8]=101;f.Ptrs[ST+16]=102;f.Ptrs[OT+8]=201;f.Ptrs[OT+16]=202;f.Predicates[101]=0;f.Predicates[102]=1;f.Predicates[201]=0;f.Predicates[202]=1;f.Ptrs[GOT]=G;f.Ptrs[G+0x12a9e8]=P;f.Ints[G+0x1c]=99;f.Ints[O+0xf20]=7;f.Ints[NO+0xf20]=8;f.Ints[S+0x178]=1;f.Ints[O+0x178]=2;for(int i=0;i<3;i++){f.Ptrs[A+0x20+(ulong)i*16]=(ulong)(400+i*2);f.Ptrs[A+0x28+(ulong)i*16]=0;}f.Ptrs[A]=AT;f.Ptrs[AT+0x48]=500;return f;}
 static int Run(F f,int e=0)=>AiEventRouter.RouteE08D96(f,A,e,S,O);
 static void Main()
 {
  Case(()=>{var f=Fresh();f.Predicates[102]=0;Check(Run(f)==0&&f.Calls.Count==0);Check(f.PCalls.SequenceEqual(new ulong[]{101,102,201,202})&&f.Writes.Count==0);});
  for(int i=0;i<3;i++){int e=i;Case(()=>{var f=Fresh();Check(Run(f,e)==23);Check(f.Calls.Single()==((ulong)(400+e*2),A,S,O)&&f.Ints[O+0xf20]==99);});}
  Case(()=>{var f=Fresh();f.Ptrs[A+0x20]=0;Check(Run(f)==0&&f.Calls.Count==0);Check(f.Ints[O+0xf20]==99);});
  Case(()=>{var f=Fresh();Check(Run(f,99)==0&&f.Calls.Count==0);Check(f.Ints[O+0xf20]==99&&!f.Reads.Contains(A+0x20));});
  Case(()=>{var f=Fresh();f.Predicates[101]=1;f.Predicates[201]=1;f.Pools[(P,1)]=NS;f.Pools[(P,2)]=NO;Run(f);Check(f.Calls.Single()==(400UL,A,NS,NO));Check(f.Ints[NO+0xf20]==99&&f.Ints[O+0xf20]==7);});
  Case(()=>{var f=Fresh();f.Ptrs[A+0x20]=0x49;Run(f);Check(f.Calls.Single().Item1==500);Check(f.Reads.Count(a=>a==A+0x20)==3&&f.Reads.Count(a=>a==A+0x28)==2);});
  Case(()=>{var f=Fresh();int reads=0;f.PointerHook=a=>a==A+0x20?(++reads==3?600UL:400UL):f.Ptrs[a];Run(f);Check(reads==3&&f.Calls.Single().Item1==600);});
  Case(()=>{var f=Fresh();f.Ptrs[A+0x20]=0x49;int reads=0;f.PointerHook=a=>a==A+0x28?(++reads==1?0UL:0x20UL):f.Ptrs[a];Run(f);Check(f.Calls.Single().Item1==500&&f.Calls.Single().Item2==A+0x20);Check(reads==2);});
  Case(()=>{var f=Fresh();f.ThrowDispatch=true;try{Run(f);throw new Exception("missing failure");}catch(InvalidOperationException x)when(x.Message=="required_member"){}Check(f.Ints[O+0xf20]==99);Check(f.Calls.Count==1);});
  Case(()=>{var f=Fresh();bool saw=false;f.PointerHook=a=>{if(a==A+0x20){saw=f.Ints[O+0xf20]==99;throw new InvalidOperationException("required_member_read");}return f.Ptrs[a];};try{Run(f);throw new Exception("missing failure");}catch(InvalidOperationException x)when(x.Message=="required_member_read"){}Check(saw);Check(f.Writes.SequenceEqual(new[]{O+0xf20})&&f.Calls.Count==0);});
  Case(()=>{var f=Fresh();f.Predicates[101]=1;f.Pools[(P,1)]=NS;Run(f);Check(f.PCalls.SequenceEqual(new ulong[]{101,201,202}));Check(f.Calls.Single().Item3==NS);});
  Check(cases==13&&checks==25);
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,checks,scope="ORIGINAL_SLOT8_ROUTER_CONTROL_REQUIRED_MEMBER_NO_HOST"}));
 }
 sealed class F:IAiEventRouterNative
 {
  public readonly Dictionary<ulong,ulong>Ptrs=new();public readonly Dictionary<ulong,int>Ints=new(),Predicates=new();public readonly Dictionary<(ulong,int),ulong>Pools=new();
  public readonly List<ulong>Reads=new(),Writes=new(),PCalls=new();public readonly List<(ulong,ulong,ulong,ulong)>Calls=new();public Func<ulong,ulong>?PointerHook=null;public bool ThrowDispatch=false;
  public ulong ReadPointer(ulong a){Reads.Add(a);return PointerHook!=null?PointerHook(a):Ptrs[a];}
  public int ReadInt32(ulong a)=>Ints[a];
  public void WriteInt32(ulong a,int v){Writes.Add(a);Ints[a]=v;}
  public int PredicateVirtual(ulong f,ulong r){PCalls.Add(f);return Predicates[f];}
  public ulong Lookup4BB42E(ulong p,int i)=>Pools[(p,i)];
  public int DispatchMember(ulong f,ulong r,ulong s,ulong o){Calls.Add((f,r,s,o));if(ThrowDispatch)throw new InvalidOperationException("required_member");return 23;}
 }
}
