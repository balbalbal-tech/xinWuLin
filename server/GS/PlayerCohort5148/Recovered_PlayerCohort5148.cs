using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.IntrusiveLists;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort5148.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum Recovered_CohortByteKind { Unknown, Scalar, SelfReference, SymbolicVtable }
public readonly record struct Recovered_CohortByte(Recovered_CohortByteKind Kind,byte? RawValue,int? SymbolicValue);
public readonly record struct Recovered_CohortCall(int SourceSite,int TargetEntry,int ThisOffset);
public readonly record struct Recovered_CohortWrite(int SourceSite,int Offset,int Width,Recovered_CohortByteKind Kind,long Value);
internal static class Observation
{
 internal static Recovered_CohortByte Scalar(long x,int b)=>new(Recovered_CohortByteKind.Scalar,unchecked((byte)((ulong)x>>(b*8))),null);
 internal static Recovered_CohortByte Reference(int offset)=>new(Recovered_CohortByteKind.SelfReference,null,offset);
 internal static void RequireFreshTree(Recovered_FreshTreeHeader t)
 { if(t.RootAt10 is not null||t.CountAt28!=0||!ReferenceEquals(t.LeftAt18,t.HeaderAt08)||!ReferenceEquals(t.RightAt20,t.HeaderAt08))throw new InvalidOperationException("Nonfresh tree cleanup is unimplemented."); }
}
/// <summary>Exact 743c20 fields and the proved null-only 743df2/743d86 paths.
/// Owned by the +5148 prerequisite. Roles of these fields remain unproved.</summary>
public sealed class Recovered_Player5148SmallChild
{
 private readonly Recovered_PlayerChild5148 owner;
 private object? pointer;
 private int at08,at0c,at10,at14;
 internal int NewResetOperations {get;private set;}
 internal Recovered_Player5148SmallChild(Recovered_PlayerChild5148 owner)
 {this.owner=owner;pointer=null;at0c=0;at10=0;at08=0;at14=0;}
 public object? PointerAt00 {get{owner.EnsureLive();return pointer;}}
 public int DwordAt08 {get{owner.EnsureLive();return at08;}}
 public int DwordAt0c {get{owner.EnsureLive();return at0c;}}
 public int DwordAt10 {get{owner.EnsureLive();return at10;}}
 public int DwordAt14 {get{owner.EnsureLive();return at14;}}
 internal bool Fresh=>pointer is null&&at08==0&&at0c==0&&at10==0&&at14==0;
 internal void ResetAt743df2()
 {if(pointer is not null)throw new InvalidOperationException("Non-null 743df2 memset path is unimplemented.");at08=0;NewResetOperations++;}
 internal void CleanupAt743d86()
 {if(!Fresh)throw new InvalidOperationException("Nonfresh 743d86 cleanup is unimplemented.");pointer=null;at0c=0;at10=0;at08=0;at14=0;}
 internal Recovered_CohortByte Observe(int o)
 {
  if(o<0||o>=24)return default;
  if(o<8)return pointer is null?Observation.Scalar(0,0):default;
  int value=o<12?at08:o<16?at0c:o<20?at10:at14;
  return Observation.Scalar(value,o%4);
 }
}
/// <summary>Fresh source 54180c and 4f3474 cleanup. NEW managed ownership/failure
/// policy, no owner initialization, no native sizeof or whole Player readiness.</summary>
public sealed class Recovered_PlayerChild5148 : IDisposable
{
 public const int SourceEntry=0x54180c,SourcePlayerOffset=0x5148,RepresentedExtent=0x78;
 private Recovered_Player5148SmallChild? small;
 private Recovered_FreshTreeHeader? tree;
 private int at08,at0c,at10,at30,at40;
 private bool disposed,cleaned;
 private Recovered_PlayerChild5148(){}
 public bool IsDisposed=>disposed;
 public int NewExecutedFreshResetCount {get{EnsureLive();return small!.NewResetOperations;}}
 public Recovered_Player5148SmallChild SmallAt18 {get{EnsureLive();return small!;}}
 public Recovered_FreshTreeHeader TreeAt48 {get{EnsureLive();return tree!;}}
 public int DwordAt08 {get{EnsureLive();return at08;}}
 public int DwordAt0c {get{EnsureLive();return at0c;}}
 public int DwordAt10 {get{EnsureLive();return at10;}}
 public int DwordAt30 {get{EnsureLive();return at30;}}
 public int DwordAt40 {get{EnsureLive();return at40;}}
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_PlayerChild5148));}
 public static Recovered_PlayerChild5148 Recovered_ConstructAt54180c()=>Construct(null);
 private static Recovered_PlayerChild5148 Construct(New_CohortFaults? fault)
 {
  var s=new Recovered_PlayerChild5148();
  try
  {
   fault?.At(0);s.small=new(s);fault?.At(1);
   s.tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();fault?.At(2);
   s.at08=-1;s.small.ResetAt743df2();fault?.At(3);
   s.at0c=0;s.at10=0;s.at40=1;s.at30=-1;fault?.At(4);return s;
  }
  catch{ s.Cleanup(fault);throw; }
 }
 public Recovered_CohortByte ObserveRelativeByte(int o)
 {
  EnsureLive();if(o<0)throw new ArgumentOutOfRangeException(nameof(o));
  if(o>=8&&o<12)return Observation.Scalar(at08,o-8);
  if(o>=12&&o<16)return Observation.Scalar(at0c,o-12);
  if(o>=16&&o<20)return Observation.Scalar(at10,o-16);
  if(o>=24&&o<48)return small!.Observe(o-24);
  if(o>=48&&o<52)return Observation.Scalar(at30,o-48);
  if(o>=64&&o<68)return Observation.Scalar(at40,o-64);
  var t=tree!;int r=o-0x48;
  if(r>=8&&r<12)return Observation.Scalar(t.DwordAt08,r-8);
  if(r>=16&&r<24)return t.RootAt10 is null?Observation.Scalar(0,0):default;
  if(r>=24&&r<32)return ReferenceEquals(t.LeftAt18,t.HeaderAt08)?Observation.Reference(0x50):default;
  if(r>=32&&r<40)return ReferenceEquals(t.RightAt20,t.HeaderAt08)?Observation.Reference(0x50):default;
  if(r>=40&&r<48)return Observation.Scalar(unchecked((long)t.CountAt28),r-40);
  return default;
 }
 public Recovered_CohortByte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_CohortCall[] CopyConstructionCalls()=>SourceFacts.Calls5148();
 public Recovered_CohortWrite[] CopyConstructionWrites()=>SourceFacts.Writes5148();
 public Recovered_CohortCall[] CopyFreshCleanupCalls()=>cleaned?SourceFacts.CleanupCalls5148():[];
 public Recovered_CohortWrite[] CopyFreshCleanupWrites()=>cleaned?SourceFacts.CleanupWrites5148():[];
 public void Dispose(){if(!disposed){Cleanup(null);cleaned=true;}}
 private void Cleanup(New_CohortFaults? fault)
 {
  // Complete preflight before any NEW release; no silent nonfresh success.
  if(tree is not null)Observation.RequireFreshTree(tree);
  if(small is not null&&!small.Fresh)throw new InvalidOperationException("Nonfresh small child cleanup is unimplemented.");
  if(tree is not null){tree=null;fault?.Cleaned(0x48);}
  if(small is not null){small.CleanupAt743d86();small=null;fault?.Cleaned(0x18);}
  disposed=true;
 }
 internal static Recovered_PlayerChild5148 New_TestConstruct(New_CohortFaults f)=>Construct(f);
}

/// <summary>Guarded view owns a symbolic vptr fact and refers to an actual private KNode.
/// Native symbol address is metadata, never a CLR/native pointer.</summary>
public sealed class Recovered_Player51c8NodeView
{
 private readonly Recovered_PlayerChild51c8 owner;
 internal readonly Recovered_KNode Node;
 private int vtableAddressPoint=0x1c20bd0;
 internal Recovered_Player51c8NodeView(Recovered_PlayerChild51c8 owner,Recovered_KNode node){this.owner=owner;Node=node;}
 public string SourceVirtualType {get{owner.EnsureLive();return Node.SourceVirtualType;}}
 public int SymbolicVtableAddressPoint {get{owner.EnsureLive();return vtableAddressPoint;}}
 internal void DestructAt4b9c6a(){vtableAddressPoint=0x1c20bd0;}
}
public sealed class Recovered_Player51c8ListView
{
 private readonly Recovered_PlayerChild51c8 owner;
 private readonly Recovered_DualSentinelList list;
 private readonly Recovered_Player51c8NodeView head,tail;
 internal Recovered_Player51c8ListView(Recovered_PlayerChild51c8 owner)
 {
  this.owner=owner;list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(0);
  head=new(owner,list.HeadAt00);tail=new(owner,list.TailAt18);
 }
 public Recovered_Player51c8NodeView HeadAt00 {get{owner.EnsureLive();return head;}}
 public Recovered_Player51c8NodeView TailAt18 {get{owner.EnsureLive();return tail;}}
 public Recovered_Player51c8NodeView? HeadNext {get{owner.EnsureLive();return ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)?tail:null;}}
 public Recovered_Player51c8NodeView? TailPrevious {get{owner.EnsureLive();return ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00)?head:null;}}
 internal bool Fresh=>list.ManagedCount==0&&list.HeadAt00.LinkAt10 is null&&list.TailAt18.LinkAt08 is null&&ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)&&ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00);
 internal void Cleanup(){tail.DestructAt4b9c6a();head.DestructAt4b9c6a();}
 internal Recovered_CohortByte Observe(int o,int baseOffset)
 {
  int n=o<24?0:24,r=o-n;var node=n==0?head:tail;
  if(r<8)return new(Recovered_CohortByteKind.SymbolicVtable,null,node.SymbolicVtableAddressPoint);
  if(r<16)
  {var x=node.Node.LinkAt08;return x is null?Observation.Scalar(0,0):ReferenceEquals(x,list.TailAt18)?Observation.Reference(baseOffset+24):default;}
  var y=node.Node.LinkAt10;return y is null?Observation.Scalar(0,0):ReferenceEquals(y,list.HeadAt00)?Observation.Reference(baseOffset):default;
 }
}
/// <summary>Five owned dual-sentinel lists and two null identities, source 80133c.
/// Fresh cleanup 4f34d2 visits lists 4..0 and each tail then head. Source native
/// destructor has no release on that proved path; NEW ownership drops managed refs.</summary>
public sealed class Recovered_PlayerChild51c8 : IDisposable
{
 public const int SourceEntry=0x80133c,SourcePlayerOffset=0x51c8,RepresentedExtent=0x100,ListCount=5;
 private readonly Recovered_Player51c8ListView?[] lists=new Recovered_Player51c8ListView?[5];
 private object? atf0,atf8;
 private int completed,destructorVptrWrites;
 private bool disposed,cleaned;
 private Recovered_PlayerChild51c8(){}
 public bool IsDisposed=>disposed;
 public int NewExecutedDestructorVptrWrites=>destructorVptrWrites;
 public object? PointerAtF0 {get{EnsureLive();return atf0;}}
 public object? PointerAtF8 {get{EnsureLive();return atf8;}}
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_PlayerChild51c8));}
 public Recovered_Player51c8ListView GetList(int i){EnsureLive();if(i<0||i>=5)throw new ArgumentOutOfRangeException(nameof(i));return lists[i]!;}
 public static Recovered_PlayerChild51c8 Recovered_ConstructAt80133c()=>Construct(null);
 private static Recovered_PlayerChild51c8 Construct(New_CohortFaults? fault)
 {
  var s=new Recovered_PlayerChild51c8();
  try{for(int i=0;i<5;i++){fault?.At(i);s.lists[i]=new(s);s.completed++;}fault?.At(5);s.atf0=null;s.atf8=null;fault?.At(6);return s;}
  catch{s.Cleanup(fault);throw;}
 }
 public Recovered_CohortByte ObserveRelativeByte(int o)
 {
  EnsureLive();if(o<0)throw new ArgumentOutOfRangeException(nameof(o));
  if(o<240)return lists[o/48]!.Observe(o%48,(o/48)*48);
  if(o<248)return atf0 is null?Observation.Scalar(0,0):default;
  if(o<256)return atf8 is null?Observation.Scalar(0,0):default;
  return default;
 }
 public Recovered_CohortByte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_CohortCall[] CopyConstructionCalls()=>SourceFacts.Calls51c8();
 public Recovered_CohortWrite[] CopyConstructionWrites()=>SourceFacts.Writes51c8();
 public Recovered_CohortCall[] CopyFreshCleanupCalls()=>cleaned?SourceFacts.CleanupCalls51c8():[];
 public Recovered_CohortWrite[] CopyFreshCleanupWrites()=>cleaned?SourceFacts.CleanupWrites51c8():[];
 public void Dispose(){if(!disposed){Cleanup(null);cleaned=true;}}
 private void Cleanup(New_CohortFaults? fault)
 {
  for(int i=0;i<completed;i++)if(!lists[i]!.Fresh)throw new InvalidOperationException("Nonfresh list cleanup is unimplemented.");
  for(int i=completed-1;i>=0;i--){lists[i]!.Cleanup();destructorVptrWrites+=2;lists[i]=null;fault?.Cleaned(i*48);}
  completed=0;disposed=true;
 }
 internal static Recovered_PlayerChild51c8 New_TestConstruct(New_CohortFaults f)=>Construct(f);
}
internal sealed class New_CohortInjectedFailure : Exception{}
internal sealed class New_CohortFaults
{
 internal int Point {get;init;}
 private readonly int[] cleaned=new int[5];private int count;
 internal void At(int point){if(point==Point)throw new New_CohortInjectedFailure();}
 internal void Cleaned(int offset){cleaned[count++]=offset;}
 internal int[] CopyCleanup()=>cleaned[..count];
}
