using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.IntrusiveLists;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort5f00.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum Recovered_Player5f00ByteKind { Unknown, Scalar, SymbolicVtable, SelfReference }
public readonly record struct Recovered_Player5f00Byte(Recovered_Player5f00ByteKind Kind,byte? RawValue,int? SourceAddress,int? TargetOffset);
public readonly record struct Recovered_Player5f00Write(int Site,int Offset,int Width,string Kind,long Value);
public readonly record struct Recovered_Player5f00Call(int Site,int Target,int? ThisOffset);
public enum New_Player5f00ReleaseMode { NotReleased, ProvedFreshSourceCleanupThenNewDrop, NewDropOnlyNativeDestructorUnproved }
public readonly record struct New_Player5f00ReleaseSummary(New_Player5f00ReleaseMode Mode,int FirstVptrStore,int SecondVptrStore,int SourceStoreCount);

public sealed class Recovered_Player5f00VectorView
{
 private readonly Recovered_Player5f00Member owner;
 private object? begin,end,capacity;
 internal Recovered_Player5f00VectorView(Recovered_Player5f00Member owner){this.owner=owner;begin=null;end=null;capacity=null;}
 public object? BeginAt00 {get{owner.EnsureLive();return begin;}}
 public object? EndAt08 {get{owner.EnsureLive();return end;}}
 public object? CapacityAt10 {get{owner.EnsureLive();return capacity;}}
 internal bool Fresh=>begin is null&&end is null&&capacity is null;
 internal bool NullAt(int slot)=>slot==0?begin is null:slot==1?end is null:capacity is null;
}
public sealed class Recovered_Player5f00ListNodeView
{
 private readonly Recovered_Player5f00Member owner;
 internal readonly Recovered_KNode Node;
 internal Recovered_Player5f00ListNodeView(Recovered_Player5f00Member owner,Recovered_KNode node){this.owner=owner;Node=node;}
 public string SourceVirtualType {get{owner.EnsureLive();return Node.SourceVirtualType;}}
}
/// <summary>Four source-qualified independent member profiles, not a full Player.
/// Existing KIndexNode and dual-sentinel factories are reused without modification.</summary>
public sealed class Recovered_Player5f00Member : IDisposable
{
 private readonly int profile;
 private bool disposed,constructed,cohortOwned,pointerKnown;
 private object? pointer;
 private Recovered_Player5f00VectorView? vector;
 private int at00,at18,resetMask,resetCount;
 private byte at08;
 private Recovered_FreshIndexNode? index;
 private int currentVptr,headVptr,tailVptr;
 private Recovered_DualSentinelList? list;
 private Recovered_Player5f00ListNodeView? head,tail;
 private New_Player5f00ReleaseSummary release;
 private Recovered_Player5f00Member(int profile){this.profile=profile;}
 public int SourceEntry=>Player5f00Facts.Entries[profile];
 public int SourcePlayerOffset=>Player5f00Facts.Offsets[profile];
 public int RepresentedExtent=>Player5f00Facts.Extents[profile];
 public bool SourceDestructorProved=>profile!=1;
 public bool NewIsDisposed=>disposed;
 public int NewExecutedFreshResetCount=>resetCount;
 public New_Player5f00ReleaseSummary CopyReleaseSummary()=>release;
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player5f00Member));}
 public Recovered_Player5f00VectorView VectorAt08 {get{EnsureLive();return vector??throw new InvalidOperationException("No source vector at this profile.");}}
 public Recovered_Player5f00ListNodeView HeadAt00 {get{EnsureLive();return head??throw new InvalidOperationException("No list.");}}
 public Recovered_Player5f00ListNodeView TailAt18 {get{EnsureLive();return tail??throw new InvalidOperationException("No list.");}}
 public Recovered_Player5f00ListNodeView? HeadNext {get{EnsureLive();return list is not null&&ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)?tail:null;}}
 public Recovered_Player5f00ListNodeView? TailPrevious {get{EnsureLive();return list is not null&&ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00)?head:null;}}
 public static Recovered_Player5f00Member Recovered_ConstructAt4ffd78()=>Construct(0,null);
 public static Recovered_Player5f00Member Recovered_ConstructAt4f247e()=>Construct(1,null);
 public static Recovered_Player5f00Member Recovered_ConstructAt4f24a4()=>Construct(2,null);
 public static Recovered_Player5f00Member Recovered_ConstructAt4b9cfa()=>Construct(3,null);
 private static Recovered_Player5f00Member Construct(int profile,New_Player5f00Faults? f)
 {
  var s=new Recovered_Player5f00Member(profile);
  try
  {
   f?.At(profile,0,s);
   if(profile==0){s.pointer=null;s.pointerKnown=true;f?.At(profile,1,s);s.vector=new(s);f?.At(profile,2,s);}
   else if(profile==1){s.pointer=null;s.pointerKnown=true;f?.At(profile,1,s);s.ResetFreshNull(f);}
   else if(profile==2)
   {s.index=Recovered_FreshIndexNode.Recovered_ConstructKIndexNodeAt4f24a4();s.currentVptr=0x1c20df0;f?.At(profile,1,s);}
   else
   {s.list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(0);s.head=new(s,s.list.HeadAt00);s.tail=new(s,s.list.TailAt18);s.headVptr=0x1c20bd0;s.tailVptr=0x1c20bd0;f?.At(profile,1,s);}
   s.constructed=true;return s;
  }
  catch{s.NewFailureCleanup(f);throw;}
 }
 private void ResetFreshNull(New_Player5f00Faults? f)
 {
  if(!pointerKnown||pointer is not null)throw new InvalidOperationException("Non-null/unknown 53a1a0 needs unproved +178 owner/global effects.");
  at08=0;resetMask|=1;f?.At(profile,2,this);
  at00=0;resetMask|=2;f?.At(profile,3,this);
  at18=0;resetMask|=4;resetCount++;f?.At(profile,4,this);
 }
 public void Recovered_FreshNullResetAt53a1a0()
 {EnsureLive();if(profile!=1)throw new InvalidOperationException("No reset at this source profile.");ResetFreshNull(null);}
 private static Recovered_Player5f00Byte Scalar(long x,int b)=>new(Recovered_Player5f00ByteKind.Scalar,unchecked((byte)((ulong)x>>(8*b))),null,null);
 private static Recovered_Player5f00Byte Vptr(int address)=>new(Recovered_Player5f00ByteKind.SymbolicVtable,null,address,null);
 public Recovered_Player5f00Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0){if(offset<8)return pointerKnown&&pointer is null?Scalar(0,0):default;return vector is not null&&vector.NullAt((offset-8)/8)?Scalar(0,0):default;}
  if(profile==1)
  {
   if(offset<4)return (resetMask&2)!=0?Scalar(at00,offset):default;
   if(offset==8)return (resetMask&1)!=0?Scalar(at08,0):default;
   if(offset>=16&&offset<24)return pointerKnown&&pointer is null?Scalar(0,0):default;
   if(offset>=24)return (resetMask&4)!=0?Scalar(at18,offset-24):default;return default;
  }
  if(profile==2)
  {
   if(index is null)return default;if(offset<8)return Vptr(currentVptr);
   if(offset<16)return index.LinkAt08 is null?Scalar(0,0):default;if(offset<24)return index.LinkAt10 is null?Scalar(0,0):default;
   return offset<28?Scalar(index.DwordAt18!.Value,offset-24):Scalar(index.DwordAt1c!.Value,offset-28);
  }
  if(list is null)return default;int node=offset<24?0:24,r=offset-node;
  if(r<8)return Vptr(node==0?headVptr:tailVptr);
  var raw=node==0?list.HeadAt00:list.TailAt18;var link=r<16?raw.LinkAt08:raw.LinkAt10;
  if(link is null)return Scalar(0,0);
  if(ReferenceEquals(link,list.HeadAt00))return new(Recovered_Player5f00ByteKind.SelfReference,null,null,0);
  if(ReferenceEquals(link,list.TailAt18))return new(Recovered_Player5f00ByteKind.SelfReference,null,null,24);
  return default;
 }
 public Recovered_Player5f00Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player5f00Write[] CopyConstructionWrites()=>constructed?(Recovered_Player5f00Write[])Player5f00Facts.Construction[profile].Clone():[];
 public Recovered_Player5f00Write[]? CopySourceCleanupWrites()=>SourceDestructorProved?(release.Mode==New_Player5f00ReleaseMode.NotReleased?[]:(Recovered_Player5f00Write[])Player5f00Facts.Cleanup[profile]!.Clone()):null;
 public Recovered_Player5f00Call[] CopyConstructionCalls()=>constructed?(Recovered_Player5f00Call[])Player5f00Facts.Calls[profile].Clone():[];
 internal void EnsureCanCleanup()
 {
  EnsureLive();if(!constructed)throw new InvalidOperationException("Incomplete member.");
  if(profile==0&&(pointer is not null||vector is null||!vector.Fresh))throw new InvalidOperationException("Nonfresh vector cleanup unimplemented.");
  if(profile==2&&(index is null||index.LinkAt08 is not null||index.LinkAt10 is not null))throw new InvalidOperationException("Nonfresh index node.");
  if(profile==3&&!ListFresh())throw new InvalidOperationException("Nonfresh list cleanup unimplemented.");
 }
 private bool ListFresh()=>list is not null&&list.ManagedCount==0&&list.HeadAt00.LinkAt10 is null&&list.TailAt18.LinkAt08 is null&&ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)&&ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00);
 public void Dispose(){if(disposed)return;if(cohortOwned)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");DisposeCore();}
 internal void NewAdopt(){EnsureLive();cohortOwned=true;}
 internal void NewDisposeOwned()=>DisposeCore();
 private void DisposeCore()
 {
  if(disposed)return;EnsureCanCleanup();int first=0,second=0,writes=0;
  if(profile==2){first=currentVptr=0x1c20df0;second=currentVptr=0x1c20bd0;writes=2;}
  if(profile==3){first=tailVptr=0x1c20bd0;second=headVptr=0x1c20bd0;writes=2;}
  release=new(profile==1?New_Player5f00ReleaseMode.NewDropOnlyNativeDestructorUnproved:New_Player5f00ReleaseMode.ProvedFreshSourceCleanupThenNewDrop,first,second,writes);
  Drop();
 }
 private void NewFailureCleanup(New_Player5f00Faults? f)
 {
  // Only complete owned child representations get proved fresh cleanup. A failed
  // existing factory publishes no child here; its CLR failures remain NEW policy.
  if(vector is not null&&!vector.Fresh)throw new InvalidOperationException("Nonfresh partial vector.");
  bool child=vector is not null||index is not null||list is not null;
  if(index is not null){currentVptr=0x1c20df0;currentVptr=0x1c20bd0;}
  if(list is not null){if(!ListFresh())throw new InvalidOperationException("Nonfresh partial list.");tailVptr=0x1c20bd0;headVptr=0x1c20bd0;}
  Drop();f?.FailureChildCleanup(child);
 }
 private void Drop(){pointer=null;vector=null;index=null;list=null;head=null;tail=null;disposed=true;}
 internal static Recovered_Player5f00Member New_TestConstruct(int profile,New_Player5f00Faults f)=>Construct(profile,f);
}
public sealed class New_OwnedPlayer5f00Cohort : IDisposable
{
 private readonly Recovered_Player5f00Member?[] members=new Recovered_Player5f00Member?[4];private readonly int[] cleanup=new int[4];private int completed,cleaned;private bool disposed;
 private New_OwnedPlayer5f00Cohort(){}
 public static New_OwnedPlayer5f00Cohort New_ConstructConsecutivePrerequisites()=>Construct(null);
 private static New_OwnedPlayer5f00Cohort Construct(New_Player5f00Faults? f)
 {
  var s=new New_OwnedPlayer5f00Cohort();
  try{for(int i=0;i<4;i++){s.members[i]=f is null?i switch{0=>Recovered_Player5f00Member.Recovered_ConstructAt4ffd78(),1=>Recovered_Player5f00Member.Recovered_ConstructAt4f247e(),2=>Recovered_Player5f00Member.Recovered_ConstructAt4f24a4(),_=>Recovered_Player5f00Member.Recovered_ConstructAt4b9cfa()}:Recovered_Player5f00Member.New_TestConstruct(i,f);s.members[i]!.NewAdopt();s.completed++;}return s;}
  catch{s.Dispose();f?.SetCleanup(s.CopyCleanupOffsets());throw;}
 }
 public Recovered_Player5f00Member GetMember(int index){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPlayer5f00Cohort));if(index<0||index>=4)throw new ArgumentOutOfRangeException(nameof(index));return members[index]!;}
 public int[] CopyCleanupOffsets()=>cleanup[..cleaned];
 public void Dispose(){if(disposed)return;for(int i=0;i<completed;i++)members[i]!.EnsureCanCleanup();for(int i=completed-1;i>=0;i--){members[i]!.NewDisposeOwned();cleanup[cleaned++]=members[i]!.SourcePlayerOffset;members[i]=null;}disposed=true;completed=0;}
 internal static New_OwnedPlayer5f00Cohort New_TestConstruct(New_Player5f00Faults f)=>Construct(f);
}
internal sealed class New_Player5f00InjectedFailure : Exception{}
internal sealed class New_Player5f00Faults
{
 internal int Profile {get;init;} internal int Stage {get;init;}
 internal Recovered_Player5f00Byte[]? Facts {get;private set;}
 internal bool CompletedChildCleaned {get;private set;}
 internal int[] CompletedMembersCleanup {get;private set;}=[];
 internal void At(int profile,int stage,Recovered_Player5f00Member m){if(profile==Profile&&stage==Stage){Facts=m.CopyByteObservations();throw new New_Player5f00InjectedFailure();}}
 internal void FailureChildCleanup(bool yes)=>CompletedChildCleaned=yes;
 internal void SetCleanup(int[] x)=>CompletedMembersCleanup=x;
}
