using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.IntrusiveLists;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort5fa0.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum Recovered_Player5fa0ByteKind { Unknown, Scalar, SymbolicVtable, SelfReference }
public readonly record struct Recovered_Player5fa0Byte(Recovered_Player5fa0ByteKind Kind,byte? RawValue,int? SourceAddress,int? TargetOffset);
public readonly record struct Recovered_Player5fa0Write(int Site,int Offset,int Width,string Kind,long Value);
public readonly record struct Recovered_Player5fa0Call(int Site,int Target,int? ThisOffset);
public enum New_Player5fa0ReleaseMode { NotReleased, ProvedSourceCleanupThenNewDrop, NewDropOnlyNativeDestructorUnproved }
public readonly record struct New_Player5fa0ReleaseSummary(New_Player5fa0ReleaseMode Mode,int SourceStoreCount,int NewBackingBytesCleared);

/// <summary>Actual bounded owned byte payload of a symbol-proved child. This is NEW CLR storage,
/// not the native object layout. Knownness changes only when a proved memset operation executes.</summary>
public sealed class Recovered_Player5fa0PayloadView
{
 private readonly Recovered_Player5fa0Member owner;
 private byte[]? bytes;
 private readonly int count;
 private bool sourceKnown;
 private int zeroOperations,currentVptr;
 internal bool Constructed;
 internal Recovered_Player5fa0PayloadView(Recovered_Player5fa0Member owner,int count,int addressPoint)
 {this.owner=owner;this.count=count;bytes=new byte[count];currentVptr=addressPoint;}
 public int SourceVtableAddressPoint{get{owner.EnsureLive();return currentVptr;}}
 public int RepresentedPayloadBytes{get{owner.EnsureLive();return count;}}
 public int NewExecutedZeroOperations{get{owner.EnsureLive();return zeroOperations;}}
 public byte[] CopyKnownPayload(){owner.EnsureLive();if(!sourceKnown)throw new InvalidOperationException("Payload not initialized by source operation.");return (byte[])bytes!.Clone();}
 internal void Zero(){Array.Clear(bytes!);sourceKnown=true;zeroOperations++;}
 internal void PoisonForTest(){Array.Fill(bytes!,(byte)0xa7);}
 internal Recovered_Player5fa0Byte Observe(int relative)=>relative<8?Recovered_Player5fa0Member.Vptr(currentVptr):sourceKnown?Recovered_Player5fa0Member.Scalar(bytes![relative-8],0):default;
 internal int RewriteVptr(int value){currentVptr=value;return currentVptr;}
 internal int NewClearBacking(){if(bytes is null)return 0;Array.Clear(bytes);bytes=null;return count;}
}
public sealed class Recovered_Player5fa0ListNodeView
{
 private readonly Recovered_Player5fa0Member owner;internal readonly Recovered_KNode Node;
 internal Recovered_Player5fa0ListNodeView(Recovered_Player5fa0Member owner,Recovered_KNode node){this.owner=owner;Node=node;}
 public string SourceVirtualType{get{owner.EnsureLive();return Node.SourceVirtualType;}}
}
/// <summary>Four independently proved source member prerequisites. No whole Player or native sizeof claim.</summary>
public sealed class Recovered_Player5fa0Member : IDisposable
{
 private readonly int profile;
 private bool disposed,constructed,cohortOwned,rootVptrKnown,ownerKnown;
 private object? ownerIdentity;
 private int currentVptr,headVptr,tailVptr;
 private Recovered_FreshIndexNode? index;
 private byte[]? scalar;
 private ulong knownLow,knownHigh;
 private Recovered_DualSentinelList? list;
 private Recovered_Player5fa0ListNodeView? head,tail;
 private Recovered_Player5fa0PayloadView? life,recipe;
 private readonly int[] cleanupVptrs=new int[3];private int cleanupCount;
 private New_Player5fa0ReleaseSummary release;
 private Recovered_Player5fa0Member(int profile){this.profile=profile;}
 public int SourceEntry=>Player5fa0Facts.Entries[profile];
 public int SourcePlayerOffset=>Player5fa0Facts.Offsets[profile];
 public int RepresentedExtent=>Player5fa0Facts.Extents[profile];
 public bool SourceDestructorProved=>profile!=1;
 public bool NewIsDisposed=>disposed;
 public int? NativeSize=>null;
 public bool NativeAllocationOrEhRecovered=>false;
 public New_Player5fa0ReleaseSummary CopyReleaseSummary()=>release;
 public int[] CopyExecutedCleanupVptrs()=>cleanupVptrs[..cleanupCount];
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player5fa0Member));}
 public Recovered_Player5fa0PayloadView LifeInfoAt08{get{EnsureLive();return life??throw new InvalidOperationException("No life-info payload.");}}
 public Recovered_Player5fa0PayloadView RecipeInfoAt390{get{EnsureLive();return recipe??throw new InvalidOperationException("No recipe payload.");}}
 public Recovered_Player5fa0ListNodeView HeadAt00{get{EnsureLive();return head??throw new InvalidOperationException("No list.");}}
 public Recovered_Player5fa0ListNodeView TailAt18{get{EnsureLive();return tail??throw new InvalidOperationException("No list.");}}
 public Recovered_Player5fa0ListNodeView? HeadNext{get{EnsureLive();return list is not null&&ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)?tail:null;}}
 public Recovered_Player5fa0ListNodeView? TailPrevious{get{EnsureLive();return list is not null&&ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00)?head:null;}}
 public static Recovered_Player5fa0Member Recovered_ConstructAt4f3598()=>Construct(0,null);
 public static Recovered_Player5fa0Member Recovered_ConstructAt517060()=>Construct(1,null);
 public static Recovered_Player5fa0Member Recovered_ConstructAt4b9cfa()=>Construct(2,null);
 public static Recovered_Player5fa0Member Recovered_ConstructAt4f283c()=>Construct(3,null);
 private static Recovered_Player5fa0Member Construct(int profile,New_Player5fa0Faults? f)
 {
  var s=new Recovered_Player5fa0Member(profile);
  try
  {
   f?.At(profile,0,s);
   if(profile==0)
   {s.index=Recovered_FreshIndexNode.Recovered_ConstructKIndexNodeAt4f24a4();s.currentVptr=0x1c20df0;f?.At(profile,1,s);s.currentVptr=0x1c20d30;f?.At(profile,2,s);}
   else if(profile==1)
   {s.scalar=new byte[76];int stage=0;foreach(var w in Player5fa0Facts.Construction[1]!){s.Store(w.Offset,w.Width,w.Value);f?.At(profile,++stage,s);}}
   else if(profile==2)
   {s.list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(0);s.head=new(s,s.list.HeadAt00);s.tail=new(s,s.list.TailAt18);s.headVptr=0x1c20bd0;s.tailVptr=0x1c20bd0;f?.At(profile,1,s);}
   else
   {
    s.currentVptr=0x1c20d90;s.rootVptrKnown=true;f?.At(profile,1,s);
    s.life=new(s,0x380,0x1c20dd0);f?.At(profile,2,s);s.life.Zero();s.life.Constructed=true;f?.At(profile,3,s);
    s.recipe=new(s,0x404,0x1c20db0);f?.At(profile,4,s);s.recipe.Zero();s.recipe.Constructed=true;f?.At(profile,5,s);
    if(f?.PoisonBeforeRepeatedReset==true){s.life.PoisonForTest();s.recipe.PoisonForTest();}
    s.ResetData(f);
    s.ownerIdentity=null;s.ownerKnown=true;f?.At(profile,8,s);
   }
   s.constructed=true;return s;
  }
  catch{s.NewFailureCleanup(f);throw;}
 }
 private void Store(int off,int width,long value)
 {for(int i=0;i<width;i++){int b=off+i;scalar![b]=unchecked((byte)((ulong)value>>(8*i)));if(b<64)knownLow|=1UL<<b;else knownHigh|=1UL<<(b-64);}}
 private void ResetData(New_Player5fa0Faults? f)
 {life!.Zero();f?.At(profile,6,this);recipe!.Zero();f?.At(profile,7,this);}
 /// <summary>Distinct data-only reset proved at 4f27e0. Does not reset owner or emulate gameplay.</summary>
 public void Recovered_ResetPayloadsAt4f27e0()
 {EnsureLive();if(profile!=3||!constructed)throw new InvalidOperationException("Requires constructed source payloads.");ResetData(null);}
 internal static Recovered_Player5fa0Byte Scalar(long x,int b)=>new(Recovered_Player5fa0ByteKind.Scalar,unchecked((byte)((ulong)x>>(8*b))),null,null);
 internal static Recovered_Player5fa0Byte Vptr(int address)=>new(Recovered_Player5fa0ByteKind.SymbolicVtable,null,address,null);
 public Recovered_Player5fa0Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0)
  {
   if(index is null)return default;if(offset<8)return Vptr(currentVptr);
   if(offset<16)return index.LinkAt08 is null?Scalar(0,0):default;if(offset<24)return index.LinkAt10 is null?Scalar(0,0):default;
   return offset<28?Scalar(index.DwordAt18!.Value,offset-24):Scalar(index.DwordAt1c!.Value,offset-28);
  }
  if(profile==1)return (offset<64?(knownLow&(1UL<<offset))!=0:(knownHigh&(1UL<<(offset-64)))!=0)?Scalar(scalar![offset],0):default;
  if(profile==3)
  {
   if(offset<8)return rootVptrKnown?Vptr(currentVptr):default;
   if(offset<0x390)return life?.Observe(offset-8)??default;
   if(offset<0x79c)return recipe?.Observe(offset-0x390)??default;
   if(offset<0x7a0)return default;
   return ownerKnown&&ownerIdentity is null?Scalar(0,0):default;
  }
  if(list is null)return default;int node=offset<24?0:24,r=offset-node;
  if(r<8)return Vptr(node==0?headVptr:tailVptr);
  var raw=node==0?list.HeadAt00:list.TailAt18;var link=r<16?raw.LinkAt08:raw.LinkAt10;
  if(link is null)return Scalar(0,0);
  if(ReferenceEquals(link,list.HeadAt00))return new(Recovered_Player5fa0ByteKind.SelfReference,null,null,0);
  if(ReferenceEquals(link,list.TailAt18))return new(Recovered_Player5fa0ByteKind.SelfReference,null,null,24);
  return default;
 }
 public Recovered_Player5fa0Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player5fa0Write[] CopyConstructionWrites()=>constructed?(Recovered_Player5fa0Write[])Player5fa0Facts.Construction[profile]!.Clone():[];
 public Recovered_Player5fa0Write[]? CopySourceCleanupWrites()=>SourceDestructorProved?(release.Mode==New_Player5fa0ReleaseMode.NotReleased?[]:(Recovered_Player5fa0Write[])Player5fa0Facts.Cleanup[profile]!.Clone()):null;
 public Recovered_Player5fa0Call[] CopyConstructionCalls()=>constructed?(Recovered_Player5fa0Call[])Player5fa0Facts.Calls[profile].Clone():[];
 internal void EnsureCanCleanup()
 {
  EnsureLive();if(!constructed)throw new InvalidOperationException("Incomplete member.");
  if(profile==0&&(index is null||index.LinkAt08 is not null||index.LinkAt10 is not null))throw new InvalidOperationException("Nonfresh index node.");
  if(profile==2&&!ListFresh())throw new InvalidOperationException("Nonfresh list cleanup unimplemented.");
  if(profile==3&&(life is null||recipe is null||!life.Constructed||!recipe.Constructed))throw new InvalidOperationException("Incomplete payload.");
 }
 private bool ListFresh()=>list is not null&&list.ManagedCount==0&&list.HeadAt00.LinkAt10 is null&&list.TailAt18.LinkAt08 is null&&ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18)&&ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00);
 private void RecordVptr(int address)=>cleanupVptrs[cleanupCount++]=address;
 public void Dispose(){if(disposed)return;if(cohortOwned)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");DisposeCore();}
 internal void NewAdopt(){EnsureLive();cohortOwned=true;}
 internal void NewDisposeOwned()=>DisposeCore();
 private void DisposeCore()
 {
  if(disposed)return;EnsureCanCleanup();
  if(profile==0){currentVptr=0x1c20d30;RecordVptr(currentVptr);currentVptr=0x1c20df0;RecordVptr(currentVptr);currentVptr=0x1c20bd0;RecordVptr(currentVptr);}
  if(profile==2){tailVptr=0x1c20bd0;RecordVptr(tailVptr);headVptr=0x1c20bd0;RecordVptr(headVptr);}
  if(profile==3){currentVptr=0x1c20d90;RecordVptr(currentVptr);RecordVptr(recipe!.RewriteVptr(0x1c20db0));RecordVptr(life!.RewriteVptr(0x1c20dd0));}
  int cleared=Drop();release=new(profile==1?New_Player5fa0ReleaseMode.NewDropOnlyNativeDestructorUnproved:New_Player5fa0ReleaseMode.ProvedSourceCleanupThenNewDrop,cleanupCount,cleared);
 }
 private void NewFailureCleanup(New_Player5fa0Faults? f)
 {
  // NEW managed failures do not claim the original C++ landing-pad routing.
  // Only fully returned native-child profiles receive the proved child cleanup.
  if(index is not null){currentVptr=0x1c20df0;RecordVptr(currentVptr);currentVptr=0x1c20bd0;RecordVptr(currentVptr);}
  if(list is not null){if(!ListFresh())throw new InvalidOperationException("Nonfresh partial list.");tailVptr=0x1c20bd0;RecordVptr(tailVptr);headVptr=0x1c20bd0;RecordVptr(headVptr);}
  if(recipe?.Constructed==true)RecordVptr(recipe.RewriteVptr(0x1c20db0));
  if(life?.Constructed==true)RecordVptr(life.RewriteVptr(0x1c20dd0));
  int cleared=Drop();f?.FailureChildCleanup(CopyExecutedCleanupVptrs(),cleared);
 }
 private int Drop()
 {
  int cleared=0;if(scalar is not null){Array.Clear(scalar);cleared+=scalar.Length;}
  if(recipe is not null)cleared+=recipe.NewClearBacking();if(life is not null)cleared+=life.NewClearBacking();
  scalar=null;index=null;list=null;head=null;tail=null;life=null;recipe=null;ownerIdentity=null;disposed=true;return cleared;
 }
 internal static Recovered_Player5fa0Member New_TestConstruct(int profile,New_Player5fa0Faults f)=>Construct(profile,f);
}
public sealed class New_OwnedPlayer5fa0Cohort : IDisposable
{
 private readonly Recovered_Player5fa0Member?[] members=new Recovered_Player5fa0Member?[4];private readonly int[] cleanup=new int[4];private int completed,cleaned;private bool disposed;
 private New_OwnedPlayer5fa0Cohort(){}
 public static New_OwnedPlayer5fa0Cohort New_ConstructConsecutivePrerequisites()=>Construct(null);
 private static New_OwnedPlayer5fa0Cohort Construct(New_Player5fa0Faults? f)
 {
  var s=new New_OwnedPlayer5fa0Cohort();
  try{for(int i=0;i<4;i++){s.members[i]=f is null?i switch{0=>Recovered_Player5fa0Member.Recovered_ConstructAt4f3598(),1=>Recovered_Player5fa0Member.Recovered_ConstructAt517060(),2=>Recovered_Player5fa0Member.Recovered_ConstructAt4b9cfa(),_=>Recovered_Player5fa0Member.Recovered_ConstructAt4f283c()}:Recovered_Player5fa0Member.New_TestConstruct(i,f);s.members[i]!.NewAdopt();s.completed++;}return s;}
  catch{s.Dispose();f?.SetCleanup(s.CopyCleanupOffsets());throw;}
 }
 public Recovered_Player5fa0Member GetMember(int index){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPlayer5fa0Cohort));if(index<0||index>=4)throw new ArgumentOutOfRangeException(nameof(index));return members[index]!;}
 public int[] CopyCleanupOffsets()=>cleanup[..cleaned];
 public void Dispose(){if(disposed)return;for(int i=0;i<completed;i++)members[i]!.EnsureCanCleanup();for(int i=completed-1;i>=0;i--){members[i]!.NewDisposeOwned();cleanup[cleaned++]=members[i]!.SourcePlayerOffset;members[i]=null;}disposed=true;completed=0;}
 internal static New_OwnedPlayer5fa0Cohort New_TestConstruct(New_Player5fa0Faults f)=>Construct(f);
}
internal sealed class New_Player5fa0InjectedFailure : Exception{}
internal sealed class New_Player5fa0Faults
{
 internal int Profile{get;init;}=-1;internal int Stage{get;init;}=-1;internal bool PoisonBeforeRepeatedReset{get;init;}
 internal Recovered_Player5fa0Byte[]? Facts{get;private set;}
 internal Recovered_Player5fa0PayloadView? RetainedLifeView{get;private set;}
 internal Recovered_Player5fa0PayloadView? RetainedRecipeView{get;private set;}
 internal int[] CompletedChildCleanup{get;private set;}=[];
 internal int NewClearedBytes{get;private set;}
 internal int[] CompletedMembersCleanup{get;private set;}=[];
 internal void At(int profile,int stage,Recovered_Player5fa0Member m){if(profile==Profile&&stage==Stage){Facts=m.CopyByteObservations();if(profile==3&&stage>=2)RetainedLifeView=m.LifeInfoAt08;if(profile==3&&stage>=4)RetainedRecipeView=m.RecipeInfoAt390;throw new New_Player5fa0InjectedFailure();}}
 internal void FailureChildCleanup(int[] x,int cleared){CompletedChildCleanup=x;NewClearedBytes=cleared;}
 internal void SetCleanup(int[] x)=>CompletedMembersCleanup=x;
}
