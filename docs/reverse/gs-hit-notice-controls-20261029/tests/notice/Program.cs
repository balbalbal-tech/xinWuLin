using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using GsAiStaticRecovery.AttackNotice;

static class Program
{
 const ulong H=0x1000,S=0x2000,O=0x3000,T=0x4000,A=0x5000,AT=0x6000,G=0x7000,P=0x8000,C=0x9000,N=0xa000,GOT=0x1e8e4c8;
 static int cases,checks;
 static void Check(bool b){checks++;if(!b)throw new Exception("check_"+checks);}
 static void Case(Action a){a();cases++;}
 static F Fresh(){var f=new F();f.Ptrs[S]=T;f.Ptrs[T+0x10]=101;f.Ptrs[T+8]=102;f.Ptrs[H+0xa8]=A;f.Ptrs[H+0xb8]=O;f.Ptrs[A]=AT;f.Ptrs[AT+8]=103;f.Ptrs[GOT]=G;f.Ptrs[G+0x12a9e8]=P;f.Ints[S+0x178]=2;f.Ints[H+0x2c]=7;f.Predicates[101]=1;f.Predicates[102]=0;f.Actions[(O,5)]=0;f.Actions[(O,6)]=0;f.Indices[S]=1;f.Indices[O]=2;f.Indices[N]=3;f.Relations.Enqueue(8);return f;}
 static void Notify(F f)=>AttackNoticeGate.Notify58BA7E(f,H,S);
 static void Main()
 {
  Case(()=>{var f=Fresh();AttackNoticeGate.Notify58BA7E(f,H,0);Check(f.Log.Count==0);});
  Case(()=>{var f=Fresh();Notify(f);Check(f.Dispatches.Count==1);Check(f.Dispatches[0]==(103UL,A,0,S,O,H+4,H+8));Check(f.Ints[H+0x2c]==0&&f.Log.IndexOf("write")<f.Log.IndexOf("dispatch"));});
  Case(()=>{var f=Fresh();f.Predicates[101]=0;Notify(f);Check(f.Dispatches.Count==0&&!f.Log.Contains("ptr:"+(H+0xa8)));});
  Case(()=>{var f=Fresh();f.Predicates[101]=0;f.Predicates[102]=1;f.Pools[(P,2)]=N;Notify(f);Check(f.RelationCalls.Single()==(G+0x28,2,3,0));Check(f.Dispatches.Single().Item4==S);});
  Case(()=>{var f=Fresh();f.Ptrs[H+0xa8]=0;Notify(f);Check(f.Dispatches.Count==0&&f.ActionCalls.Count==0);});
  Case(()=>{var f=Fresh();f.Actions[(O,5)]=1;Notify(f);Check(f.ActionCalls.SequenceEqual(new[]{(O,5)}));Check(f.Dispatches.Count==0);});
  Case(()=>{var f=Fresh();f.Actions[(O,6)]=1;Notify(f);Check(f.ActionCalls.SequenceEqual(new[]{(O,5),(O,6)}));Check(f.Dispatches.Count==0);});
  Case(()=>{var f=Fresh();f.Relations.Clear();f.Relations.Enqueue(0x18);Notify(f);Check(f.Dispatches.Count==0&&f.Ints[H+0x2c]==7);});
  Case(()=>{var f=Fresh();f.Relations.Clear();f.Relations.Enqueue(1);f.Controllers[S]=0;Notify(f);Check(f.Dispatches.Count==0&&f.RelationCalls.Count==1);});
  Case(()=>{var f=Fresh();f.Relations.Clear();f.Relations.Enqueue(1);f.Controllers[S]=C;f.Owners[C]=0;Notify(f);Check(f.Dispatches.Count==0&&f.RelationCalls.Count==1);});
  Case(()=>{var f=Fresh();f.Relations.Clear();f.Relations.Enqueue(1);f.Relations.Enqueue(8);f.Controllers[S]=C;f.Owners[C]=N;Notify(f);Check(f.RelationCalls.SequenceEqual(new[]{(G+0x28,2,1,0),(G+0x28,2,3,0)}));Check(f.Dispatches.Single().Item4==S);});
  Case(()=>{var f=Fresh();f.Relations.Clear();f.Relations.Enqueue(1);f.Relations.Enqueue(0x18);f.Controllers[S]=C;f.Owners[C]=N;Notify(f);Check(f.Dispatches.Count==0&&f.RelationCalls.Count==2);});
  Case(()=>{var f=Fresh();f.DispatchError=true;try{Notify(f);throw new Exception("missing dispatch failure");}catch(InvalidOperationException e)when(e.Message=="required_slot8"){}Check(f.Ints[H+0x2c]==0);Check(f.Dispatches.Count==1);});
  Case(()=>{var f=Fresh();int reads=0;f.PointerHook=a=>{if(a==H+0xa8){reads++;return reads==3?0xb000UL:A;}return f.Ptrs[a];};Notify(f);Check(f.Dispatches.Single().Item1==103&&f.Dispatches.Single().Item2==0xb000);Check(reads==3);});
  Check(cases==14&&checks==22);
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,checks,scope="ORIGINAL_NOTICE_GATE_CONTROL_ONLY_REQUIRED_SLOT8_NO_HOST"}));
 }
 sealed class F:IAttackNoticeNative
 {
  public readonly Dictionary<ulong,ulong>Ptrs=new(),Controllers=new(),Owners=new();public readonly Dictionary<ulong,int>Ints=new(),Indices=new(),Predicates=new();
  public readonly Dictionary<(ulong,int),int>Actions=new();public readonly Dictionary<(ulong,int),ulong>Pools=new();public readonly Queue<int>Relations=new();
  public readonly List<string>Log=new();public readonly List<(ulong,int)>ActionCalls=new();public readonly List<(ulong,int,int,int)>RelationCalls=new();public readonly List<(ulong,ulong,int,ulong,ulong,ulong,ulong)>Dispatches=new();
  public Func<ulong,ulong>? PointerHook=null;public bool DispatchError=false;
  public ulong ReadPointer(ulong a){Log.Add("ptr:"+a);return PointerHook!=null?PointerHook(a):Ptrs[a];}
  public int ReadInt32(ulong a){Log.Add("int:"+a);return Ints[a];}
  public void WriteInt32(ulong a,int v){Log.Add("write");Ints[a]=v;}
  public int PredicateVirtual(ulong fn,ulong r){Log.Add("predicate:"+fn+":"+r);return Predicates[fn];}
  public ulong Lookup4BB42E(ulong p,int i){Log.Add("pool");return Pools[(p,i)];}
  public int ActionEquals4D4906(ulong a,int action){ActionCalls.Add((a,action));return Actions[(a,action)];}
  public int Index4D48BC(ulong a){Log.Add("index:"+a);return Indices[a];}
  public int Relation4C8F0A(ulong r,int o,int s,int z){RelationCalls.Add((r,o,s,z));return Relations.Dequeue();}
  public ulong Controller5CE6FC(ulong a){Log.Add("controller");return Controllers[a];}
  public ulong Owner4E3452(ulong c){Log.Add("owner");return Owners[c];}
  public void DispatchSlot8(ulong fn,ulong s,int e,ulong original,ulong o,ulong h4,ulong h8){Log.Add("dispatch");Dispatches.Add((fn,s,e,original,o,h4,h8));if(DispatchError)throw new InvalidOperationException("required_slot8");}
 }
}
