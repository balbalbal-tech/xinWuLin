using GsAiStaticRecovery.Compiled;
using GsAiStaticRecovery.RelatedObject;
using GsAiStaticRecovery.Template;
using GsAiStaticRecovery.ContextReadMap;
using GsAiStaticRecovery.Search;
using GsAiStaticRecovery.Relations;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;
using GsAiStaticRecovery.RegionUid;
sealed class Backing:ITemplateMemory,IRelatedMemory {
 public readonly Dictionary<ulong,byte> Bytes=new();public readonly Dictionary<ulong,Actor> Actors=new();public readonly Dictionary<ulong,Strategy> Strategies=new();public readonly Dictionary<ulong,Context> Contexts=new();public readonly List<string> Trace=new();public Action<string>? AfterRead;public Action<string>? AfterWrite;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Bytes[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));AfterWrite?.Invoke($"W{n}@{a:x}={v:x}");}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 public ulong Get(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Bytes[unchecked(a+(ulong)i)]<<(8*i);string t=$"R{n}@{a:x}={v:x}";Trace.Add(t);AfterRead?.Invoke(t);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Get(a,4));public ulong ReadU64(ulong a)=>Get(a,8);
 public Actor Add(ulong a){var actor=new Actor(this,a);Actors.Add(a,actor);return actor;}
 public Context AddContext(ulong a){var c=new Context(this,a);Contexts.Add(a,c);return c;}
 public Context RequireContext(ulong a){if(!Contexts.TryGetValue(a,out var c)||!c.Live)throw new InvalidOperationException("required live canonical context");return c;}
 public Strategy AddStrategy(ulong a){var s=new Strategy(this,a);Strategies.Add(a,s);return s;}
 public Strategy RequireStrategy(ulong a){if(!Strategies.TryGetValue(a,out var s)||!s.Live)throw new InvalidOperationException("required live strategy identity");return s;}
 public IPredicateActorImage RequireLiveActor(ulong a){if(!Actors.TryGetValue(a,out var actor)||!actor.Live)throw new InvalidOperationException("required live canonical actor");return actor;}
}
sealed class Actor(Backing m,ulong address):ISearchActorImage,IRelationActorImage,IGateActorImage,IPredicateActorImage,IPositionActorImage,IActorImage {
 public readonly ulong Address=address;public bool Live=true;public Backing Memory=>m;
 public short ReadI16(int o)=>unchecked((short)m.Get(Address+(ulong)o,2));public uint ReadU32(int o)=>unchecked((uint)m.Get(Address+(ulong)o,4));public void WriteI32(int o,int v)=>m.I(Address+(ulong)o,v);public void WriteU32(int o,uint v)=>m.Put(Address+(ulong)o,v,4);public void WriteU8(int o,byte v)=>m.Put(Address+(ulong)o,v,1);
 public int ReadI32(int o)=>m.ReadI32(unchecked(Address+(ulong)o));public int ReadI32(long o)=>m.ReadI32(unchecked(Address+(ulong)o));
 public IRelationContextImage? ReadContextD8(){ulong p=m.ReadU64(Address+0xd8);return p==0?null:m.RequireContext(p);}
 public IGateStrategyImage? ReadCurrentStrategyFA0(){ulong p=m.ReadU64(Address+0xfa0);return p==0?null:m.RequireStrategy(p);}
}
sealed class Fixture:IActiveSearchNative,IOrdinaryRelationNative,IPositionRoots {
 public readonly Backing M=new();public readonly Actor A,B,C;public readonly UidStorage Uid;public readonly ActiveSearchCore Search;public readonly OrdinaryRelationCore Relation;public readonly PositionCore Position;public readonly ContextReadMap Cache;
 public Fixture(int[] initial){Cache=new(M);Uid=new(M);Search=new(this);Relation=new(this);Position=new(this);A=M.Add(0x1000);B=M.Add(0x8000);C=M.Add(0xa000);
  foreach(var a in new[]{A,B,C}){foreach(int o in new[]{8,12,0x74,0x7c,0x80,0x84,0x8c,0x90,0x140,0x1448,0x4c8,0x15c,0xe8,0xf10})M.I(a.Address+(ulong)o,0);M.U(a.Address+0xd8,0);M.U(a.Address+0xfa0,0);}
  M.I(0x115c,5);M.I(0x1f10,50);M.I(0x8008,11);M.I(0xa008,12);M.I(0x800c,1);M.I(0xa00c,2);M.I(0x808c,10*1024);M.I(0xa08c,20*1024);
  M.U(0x1e8df68,0x80000);M.U(0x80000,0x81000);M.U(0x81018,0x90000);M.I(0x81028,1);M.I(0x90168,0);M.I(0x9016c,0);for(int i=0;i<8;i++)M.I(0x90128+(ulong)i*4,-1);
  M.U(0x90010,0xa1000);M.U(0xa1008,0xa1100);M.I(0xa1018,1);M.U(0xa1108,0xa2000);M.I(0xa1118,2);M.U(0xa2008,0);
  M.U(0x1e8e4c8,0x3000);M.U(0x12d9e8,0xb0000);M.I(0xb0008,3);M.U(0xb0000,0xb1000);M.U(0xb1008,0x8000);M.U(0xb1010,0xa000);
  M.U(0x1e89fb0,0x1e94e60);for(int i=0;i<256;i++)M.I(0x1e94e60+(ulong)i*4,initial[i]);M.Trace.Clear();
 }
 Actor Require(ISearchActorImage a){if(a is not Actor x||!ReferenceEquals(x.Memory,M)||!ReferenceEquals(M.RequireLiveActor(x.Address),x))throw new InvalidOperationException("required canonical identity");return x;}
 public ISearchWorldTable ReadWorldTable641AD3()=>(ISearchWorldTable)Uid.ReadWorldTable641436();
 public IPositionWorldTable ReadWorldTable5FFCCF()=>Uid.PositionWorlds();
 public SearchPoint32 Position5FFC8A(ISearchActorImage a){var p=Position.PositionValue5FFC8A(Require(a));return new(p.X,p.Y);}
 public ISearchNodeImage? First4F23A8(ISearchListImage list)=>(ISearchNodeImage?)RegionUidCore.First4F23A8((IUidNodeImage)list);
 public ISearchNodeImage? Next4F230C(ISearchNodeImage node)=>(ISearchNodeImage?)RegionUidCore.Next4F230C((IUidNodeImage)node);
 public ISearchActorImage? PoolLookup4BB42E(int i)=>(ISearchActorImage?)RecursivePredicateCore.PoolLookup4BB42E(Uid.ReadActorPool641938(),i);
 IRelationActorImage? IOrdinaryRelationNative.PoolLookup4BB42E(int i)=>(IRelationActorImage?)PoolLookup4BB42E(i);
 public uint Uid4B9ECA(ISearchActorImage a)=>unchecked((uint)RecursivePredicateCore.Dword08_4B9ECA(Require(a)));
 public int Index4D48BC(ISearchActorImage a)=>GsAiStaticRecovery.SearchIndex.SearchIndexLeaf.Index4D48BC(Require(a));
 public int Relation4C8DC8(ISearchActorImage a,ISearchActorImage b)=>Relation.Relation4C8DC8(Require(a),Require(b));
 public int Relation4C8F0A(int a,int b,int z)=>throw new InvalidOperationException("required kind13 relation wrapper");
 public int CandidateGate5D0B00(ISearchActorImage a)=>CandidateGateCore.Gate5D0B00(Require(a));
 public int ActionEquals4D4906(ISearchActorImage a,int action)=>RecursivePredicateCore.ActionEquals4D4906(Require(a),action);
 public int Attribute4D483A(ISearchActorImage a,int i)=>RecursivePredicateCore.Attribute4D483A(Require(a),i);
 public int Flags1448And4D48E2(ISearchActorImage a,int mask)=>CandidateGateCore.Flags4D48E2(Require(a),mask);
 public IRelationTableImage ReadDefaultTable4C8EE8()=>new Table(M,M.ReadU64(0x1e89fb0));
 sealed class Table(Backing m,ulong a):IRelationTableImage {public int ReadI32(long i)=>m.ReadI32(unchecked(a+(ulong)(i*4)));}
 public IRelationManagerImage ReadManager4C8EB3()=>new ContextManager(M,unchecked(M.ReadU64(0x1e8e4c8)+0x1a2fb0));public int ContextIndex4B9EDC(IRelationContextImage c)=>Cache.ContextIndex4B9EDC(RequireContext(c).Address);
 Context RequireContext(IRelationContextImage c){if(c is not Context x||!ReferenceEquals(x.Memory,M)||!ReferenceEquals(M.RequireContext(x.Address),x))throw new InvalidOperationException("required canonical context");return x;}
 ContextManager RequireManager(IRelationManagerImage m){if(m is not ContextManager x||!ReferenceEquals(x.Memory,M))throw new InvalidOperationException("required manager backing");return x;}
 public object Find9704E8(IRelationManagerImage m,ref int k)=>Cache.Find9704E8(unchecked(RequireManager(m).Address+8),ref k);
 public object End97050E(IRelationManagerImage m)=>ContextReadMap.End97050E(unchecked(RequireManager(m).Address+8));
 public byte IteratorEquals970528(ref object? a,ref object? b){ulong x=(ulong)a!,y=(ulong)b!;return ContextReadMap.Equal970528(ref x,ref y);}
 public IRelationEntryImage Dereference97054A(ref object? a){ulong x=(ulong)a!;return new ContextEntry(M,ContextReadMap.Dereference97054A(ref x));}
 public void Erase970560(IRelationManagerImage m,object? a){M.Trace.Add("EraseRequired");throw new InvalidOperationException("required original erase effects");}
 public int Fallback95D242(IRelationContextImage a)=>Cache.Fallback95D242(RequireContext(a).Address);

}

// Test-only raw pointer adapter. Dispatch is by the actual loaded target token, not registry/type label.
sealed class Strategy(Backing m,ulong address):IGateStrategyImage {
 public bool Live=true;public readonly ulong Address=address;public Backing Memory=>m;
 public int ReadI32(int o)=>m.ReadI32(unchecked(Address+(ulong)o));
 public IGateVTableImage ReadVTable00()=>new StrategyTable(m,m.ReadU64(Address));
}
sealed class StrategyTable(Backing m,ulong address):IGateVTableImage {
 public IGateVirtual20 ReadSlot20()=>new StrategyTarget(m,m.ReadU64(unchecked(address+0x20)));
}
sealed class StrategyTarget(Backing m,ulong target):IGateVirtual20 {
 public int Invoke(IGateStrategyImage r,int selector){if(r is not Strategy s||!ReferenceEquals(s.Memory,m)||!ReferenceEquals(m.RequireStrategy(s.Address),s))throw new InvalidOperationException("required canonical strategy receiver");return target switch{
  0xe0b96c=>CandidateGateCore.SelectorE0B96C(r,selector),
  0x560c70=>CandidateGateCore.Selector560C70(r,selector),
  0x8d5b24=>CandidateGateCore.Selector8D5B24(r,selector),
  0x59b2e6=>CandidateGateCore.Selector59B2E6(r,selector),
  _=>throw new InvalidOperationException("required unknown actual virtual target")};}
}

sealed class Context(Backing m,ulong address):IRelationContextImage {public bool Live=true;public readonly ulong Address=address;public Backing Memory=>m;}
sealed class ContextManager(Backing m,ulong address):IRelationManagerImage {public readonly ulong Address=address;public Backing Memory=>m;public long ReadI64(int o)=>unchecked((long)m.ReadU64(unchecked(Address+(ulong)o)));}

sealed class ContextEntry(Backing m,ulong address):IRelationEntryImage {public long ReadI64(int o)=>unchecked((long)m.ReadU64(unchecked(address+(ulong)o)));public int ReadI32(int o)=>m.ReadI32(unchecked(address+(ulong)o));}
