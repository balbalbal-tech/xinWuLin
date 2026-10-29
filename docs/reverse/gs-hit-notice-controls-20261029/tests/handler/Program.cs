using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using GsAiStaticRecovery.HitTarget;

static class Program
{
    const ulong V=0x10000,S=0x20000,W=0x30000,G=0x40000,P=0x50000,GOT=0x1e8e4c8;
    static int checks, cases;
    static void Check(bool yes) { checks++; if(!yes)throw new Exception("check_"+checks); }
    static void Case(Action test) { test(); cases++; }
    static N Fresh()
    {
        var n=new N();n.Ptr[GOT]=G;n.Ptr[G+0x12a9e8]=P;n.I32[G+0x1c]=100;
        n.I32[V+0xefc]=7;n.I32[V+0xf20]=10;n.I32[V+0xf60]=20;n.I32[V+0xf68]=0;
        n.I32[V+0xf24]=2;n.I32[V+0xf00]=77;n.I32[V+0x94]=123;
        for(int i=0;i<3;i++){n.I32[V+0x1240+0x78+(ulong)i*4]=0;n.I32[V+0x1240+0x84+(ulong)i*4]=0;n.I16[V+0x1240+0x9c+(ulong)i*2]=0;}
        n.Ids[S]=8;n.Ids[W]=9;n.Indices[S]=2;n.Indices[W]=3;return n;
    }
    static void Slot(N n,int i,int index,int score){n.I32[V+0x1240+0x78+(ulong)i*4]=index;n.I32[V+0x1240+0x84+(ulong)i*4]=score;}
    static void Fail(Action a,string message){try{a();}catch(InvalidOperationException e) when(e.Message==message){return;}throw new Exception("missing exact "+message);}
    static void Main()
    {
        Case(()=>{var n=Fresh();Check(HitTargetHandler.ApplyE09C58(n,0,0)==0);Check(n.Log.Count==0);});
        Case(()=>{var n=Fresh();HitTargetHandler.ApplyE09C58(n,S,V);Check(n.I32[V+0xefc]==8&&n.I32[V+0xf00]==2);Check(n.Writes.SequenceEqual(new ulong[]{V+0xf60,V+0xf24,V+0xefc,V+0xf00,V+0xf20}));Check(n.I32[V+0x94]==123);});
        Case(()=>{var n=Fresh();Slot(n,0,3,50);n.Pool[(P,3)]=W;HitTargetHandler.ApplyE09C58(n,S,V);Check(n.I32[V+0xefc]==9);Check(n.PoolCalls.SequenceEqual(new[]{(P,3)}));});
        Case(()=>{var n=Fresh();Slot(n,0,3,50);Slot(n,1,2,30);n.Pool[(P,3)]=0;HitTargetHandler.ApplyE09C58(n,S,V);Check(n.I32[V+0xefc]==8);Check(n.PoolCalls.SequenceEqual(new[]{(P,3)}));});
        Case(()=>{var n=Fresh();n.I32[V+0xefc]=8;n.I32[V+0xf20]=30;n.I32[V+0xf68]=int.MaxValue;HitTargetHandler.ApplyE09C58(n,S,V);Check(!n.Writes.Contains(V+0xf60));Check(n.I32[V+0xf68]==int.MinValue);Check(n.I32[V+0xf20]==100);});
        Case(()=>{var n=Fresh();n.I32[V+0xefc]=8;n.I32[V+0xf20]=20;HitTargetHandler.ApplyE09C58(n,S,V);Check(!n.Writes.Contains(V+0xf68));});
        Case(()=>{var n=Fresh();n.I32[V+0xefc]=8;n.I32[V+0xf20]=int.MinValue;n.I32[V+0xf60]=int.MaxValue;HitTargetHandler.ApplyE09C58(n,S,V);Check(!n.Writes.Contains(V+0xf68));});
        Case(()=>{var n=Fresh();int uidCalls=0;n.UidHook=a=>{uidCalls++;if(uidCalls==1){n.I32[V+0xefc]=8;return 8;}return 19;};HitTargetHandler.ApplyE09C58(n,S,V);Check(n.Writes.Contains(V+0xf60));Check(uidCalls==2&&n.I32[V+0xefc]==19);});
        Case(()=>{var n=Fresh();ulong g2=G+0x100;n.I32[g2+0x1c]=200;int reads=0;n.PtrHook=a=>{if(a!=GOT)throw new Exception("unexpected_ptr");return ++reads==1?G:g2;};HitTargetHandler.ApplyE09C58(n,S,V);Check(n.I32[V+0xf60]==100&&n.I32[V+0xf20]==200);Check(reads==2);});
        Case(()=>{var n=Fresh();Slot(n,0,3,50);Fail(()=>HitTargetHandler.ApplyE09C58(n,S,V),"required_pool");Check(n.Writes.Count==0);});
        Case(()=>{var n=Fresh();n.IndexHook=a=>throw new InvalidOperationException("required_index");Fail(()=>HitTargetHandler.ApplyE09C58(n,S,V),"required_index");Check(n.I32[V+0xefc]==8&&n.I32[V+0xf24]==0);Check(n.I32[V+0xf00]==77&&n.I32[V+0xf20]==10);});
        Case(()=>{var n=Fresh();int calls=0;n.UidHook=a=>++calls==1?8u:throw new InvalidOperationException("required_uid");Fail(()=>HitTargetHandler.ApplyE09C58(n,S,V),"required_uid");Check(n.I32[V+0xf60]==100&&n.I32[V+0xf24]==0);Check(n.I32[V+0xefc]==7&&n.I32[V+0xf00]==77);});
        Check(cases==12&&checks==23);
        Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,checks,scope="ORIGINAL_FIXED_HANDLER_CONTROL_ONLY_NO_FACING_NO_HOST"}));
    }
    sealed class N:IHitTargetNative
    {
        public readonly Dictionary<ulong,ulong> Ptr=new();public readonly Dictionary<ulong,int>I32=new();public readonly Dictionary<ulong,short>I16=new();
        public readonly Dictionary<(ulong,int),ulong>Pool=new();public readonly Dictionary<ulong,uint>Ids=new();public readonly Dictionary<ulong,int>Indices=new();
        public readonly List<string>Log=new();public readonly List<ulong>Writes=new();public readonly List<(ulong,int)>PoolCalls=new();
        public Func<ulong,ulong>? PtrHook=null;public Func<ulong,uint>?UidHook=null;public Func<ulong,int>?IndexHook=null;
        public ulong ReadPointer(ulong a){Log.Add("ptr:"+a);return PtrHook!=null?PtrHook(a):Ptr[a];}
        public int ReadInt32(ulong a){Log.Add("i32:"+a);return I32[a];}
        public short ReadInt16(ulong a){Log.Add("i16:"+a);return I16[a];}
        public void WriteInt32(ulong a,int v){Log.Add("write:"+a);Writes.Add(a);I32[a]=v;}
        public ulong Lookup4BB42E(ulong p,int i){PoolCalls.Add((p,i));return Pool.TryGetValue((p,i),out var a)?a:throw new InvalidOperationException("required_pool");}
        public uint Uid4B9ECA(ulong a){Log.Add("uid:"+a);return UidHook!=null?UidHook(a):Ids[a];}
        public int Index4D48BC(ulong a){Log.Add("index:"+a);return IndexHook!=null?IndexHook(a):Indices[a];}
    }
}
