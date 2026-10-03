using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort6838.Tests")]
namespace Jianxia2.Server.GS.Actors;
public readonly record struct Recovered_Player6838Write(int Site,int Offset,int Width,long Value);
public readonly record struct Recovered_Player6838Call(int Site,int Target,int? ThisOffset);
public readonly record struct Recovered_Player6838Range(int Offset,int Length);
public enum New_Player6838ReleaseMode { NotReleased, ExactEmptySourceCleanupThenNewDrop, ProvedFreshNullCleanupThenNewDrop, NewDropOnlyNativeDestructorUnproved }
public readonly record struct New_Player6838ReleaseSummary(New_Player6838ReleaseMode Mode,int SourceReads,int SourceWrites,int NewClearedBytes);
/// <summary>Actual owned raw-byte storage; CLR zeros are not source knownness.</summary>
public sealed class Recovered_Player6838BytesView
{
 private readonly Recovered_Player6838Member owner;
 private readonly int count;
 private byte[]? bytes;
 private bool sourceKnown;
 private int zeroOperations;
 internal Recovered_Player6838BytesView(Recovered_Player6838Member owner,int count){this.owner=owner;this.count=count;bytes=new byte[count];}
 public int RepresentedCount{get{owner.EnsureLive();return count;}}
 public bool IsSourceKnown{get{owner.EnsureLive();return sourceKnown;}}
 public int NewExecutedZeroOperations{get{owner.EnsureLive();return zeroOperations;}}
 public byte? Observe(int index){owner.EnsureLive();if(index<0||index>=count)throw new ArgumentOutOfRangeException(nameof(index));return sourceKnown?bytes![index]:null;}
 public byte[] CopyKnownBytes(int offset,int length)
 {owner.EnsureLive();if(offset<0||length<0||length>4096||offset>count-length)throw new ArgumentOutOfRangeException(nameof(length));if(!sourceKnown)throw new InvalidOperationException("Source bytes not initialized.");return bytes!.AsSpan(offset,length).ToArray();}
 internal void NewTestPoison(){Array.Fill(bytes!,(byte)0x91);}
 internal void Zero(){Array.Clear(bytes!);sourceKnown=true;zeroOperations++;}
 internal bool Known=>sourceKnown;
 internal bool NewTestKnownBytesZero()=>!sourceKnown||bytes!.All(x=>x==0);
 internal byte[] NewTestBorrowBacking()=>bytes!;
 internal int NewClearAndDrop(){if(bytes is null)return 0;Array.Clear(bytes);bytes=null;return count;}
}
public sealed class Recovered_Player6838VectorView
{
 private readonly Recovered_Player6838Member owner;
 private object? begin,end,capacity;
 private int knownMask;
 internal Recovered_Player6838VectorView(Recovered_Player6838Member owner){this.owner=owner;}
 public object? PointerAt00{get{owner.EnsureLive();if((knownMask&1)==0)throw new InvalidOperationException("Unknown begin.");return begin;}}
 public object? PointerAt08{get{owner.EnsureLive();if((knownMask&2)==0)throw new InvalidOperationException("Unknown end.");return end;}}
 public object? PointerAt10{get{owner.EnsureLive();if((knownMask&4)==0)throw new InvalidOperationException("Unknown capacity.");return capacity;}}
 internal void NewTestPoison(){begin=new object();end=new object();capacity=new object();}
 internal void WriteNull(int slot){if(slot==0)begin=null;else if(slot==1)end=null;else capacity=null;knownMask|=1<<slot;}
 internal bool Fresh=>knownMask==7&&begin is null&&end is null&&capacity is null;
 internal byte? Observe(int offset){int slot=offset/8;return (knownMask&(1<<slot))!=0&&(slot==0?begin:slot==1?end:capacity) is null?(byte)0:null;}
 internal IEnumerable<Recovered_Player6838Range> KnownRanges(){for(int slot=0;slot<3;slot++)if((knownMask&(1<<slot))!=0)yield return new(slot*8,8);}
 internal int ExecuteFreshNullCleanup()
 {
  // Source reads +8,+0, then +10,+0,+0. All nulls prove empty range and zero distance.
  object? stop=end,start=begin;if(stop is not null||start is not null)throw new InvalidOperationException("Unclosed nonfresh range.");
  object? limit=capacity,basePointer=begin,releasePointer=begin;
  if(limit is not null||basePointer is not null||releasePointer is not null)throw new InvalidOperationException("Unclosed native release.");
  return 5;
 }
}
/// <summary>Four finite source-order prerequisites. Sparse logical extent is never CLR sizeof.</summary>
public sealed class Recovered_Player6838Member : IDisposable
{
 private readonly int profile;
 private bool disposed,constructed,cohortOwned;
 private Recovered_Player6838VectorView? vector;
 private Recovered_Player6838BytesView? data,auxiliary;
 private byte flagAt40800,flagAt40801;
 private uint dword;
 private object? ownerIdentity;
 private int knownMask,flag00Writes;
 private New_Player6838ReleaseSummary release;
 private Recovered_Player6838Member(int profile){this.profile=profile;}
 public int SourceEntry=>Player6838Facts.Entries[profile];
 public int SourcePlayerOffset=>Player6838Facts.Offsets[profile];
 public int RepresentedExtent=>Player6838Facts.Extents[profile];
 public int? NativeSize=>null;
 public bool NewIsDisposed=>disposed;
 public bool SourceDestructorProved=>profile<2;
 public bool SourceConstructionExecuted=>constructed;
 public int NewExecutedFlag00Writes=>flag00Writes;
 public New_Player6838ReleaseSummary CopyReleaseSummary()=>release;
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player6838Member));}
 public Recovered_Player6838VectorView Vector{get{EnsureLive();return vector??throw new InvalidOperationException("No vector.");}}
 public Recovered_Player6838BytesView DataAt00{get{EnsureLive();return data??throw new InvalidOperationException("No data backing.");}}
 public Recovered_Player6838BytesView AuxiliaryAt40000{get{EnsureLive();return auxiliary??throw new InvalidOperationException("No auxiliary backing.");}}
 public static Recovered_Player6838Member Recovered_ConstructAtAaa044()=>Construct(0,null);
 public static Recovered_Player6838Member Recovered_ConstructAt4f41c0()=>Construct(1,null);
 public static Recovered_Player6838Member Recovered_ConstructAt7e6104()=>Construct(2,null);
 public static Recovered_Player6838Member Recovered_ConstructAt51eba8()=>Construct(3,null);
 private static Recovered_Player6838Member Construct(int profile,New_Player6838Faults? f)
 {
  var s=new Recovered_Player6838Member(profile);
  try
  {
   f?.At(profile,0,s);
   if(profile==0){/* Complete decoded aaa044 has no object effects. */f?.At(profile,1,s);}
   else if(profile==1)
   {s.vector=new(s);if(f?.PoisonBeforeDefaults==true)s.vector.NewTestPoison();f?.At(profile,1,s);for(int i=0;i<3;i++){s.vector.WriteNull(i);f?.At(profile,i+2,s);}}
   else if(profile==2)
   {
    s.data=new(s,0x40000);if(f?.PoisonBeforeDefaults==true)s.data.NewTestPoison();f?.At(profile,1,s);s.data.Zero();f?.At(profile,2,s);
    s.auxiliary=new(s,0x800);if(f?.PoisonBeforeDefaults==true)s.auxiliary.NewTestPoison();f?.At(profile,3,s);s.auxiliary.Zero();f?.At(profile,4,s);
    s.flagAt40800=0;s.knownMask|=1;s.flag00Writes++;f?.At(profile,5,s);
    s.flagAt40801=1;s.knownMask|=2;f?.At(profile,6,s);
    s.dword=0;s.knownMask|=4;f?.At(profile,7,s);
    s.ownerIdentity=null;s.knownMask|=8;f?.At(profile,8,s);
    if(f?.PoisonBeforeRepeatedFlag==true)s.flagAt40800=0xa7;
    s.flagAt40800=0;s.flag00Writes++;f?.At(profile,9,s);
   }
   else
   {s.dword=0;s.knownMask|=4;f?.At(profile,1,s);s.ownerIdentity=null;s.knownMask|=8;f?.At(profile,2,s);}
   s.constructed=true;return s;
  }
  catch{int cleared=s.Drop();f?.FailureDrop(cleared);throw;}
 }
 public byte? ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return null;
  if(profile==0)return null;
  if(profile==1)return vector?.Observe(offset);
  if(profile==2)
  {
   if(offset<0x40000)return data?.Observe(offset);
   if(offset<0x40800)return auxiliary?.Observe(offset-0x40000);
   if(offset==0x40800)return (knownMask&1)!=0?flagAt40800:null;
   if(offset==0x40801)return (knownMask&2)!=0?flagAt40801:null;
   if(offset>=0x40804&&offset<0x40808)return (knownMask&4)!=0?unchecked((byte)(dword>>(8*(offset-0x40804)))):null;
   if(offset>=0x40808)return (knownMask&8)!=0&&ownerIdentity is null?(byte)0:null;
   return null;
  }
  if(offset>=0x40008&&offset<0x4000c)return (knownMask&4)!=0?unchecked((byte)(dword>>(8*(offset-0x40008)))):null;
  if(offset>=0x40010)return (knownMask&8)!=0&&ownerIdentity is null?(byte)0:null;
  return null;
 }
 public byte?[] CopyByteObservations(int offset,int length)
 {EnsureLive();if(offset<0||length<0||length>4096||offset>int.MaxValue-length)throw new ArgumentOutOfRangeException(nameof(length));return Enumerable.Range(offset,length).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player6838Range[] CopyKnownRanges()
 {
  EnsureLive();var r=new List<Recovered_Player6838Range>(8);
  if(profile==1&&vector is not null)r.AddRange(vector.KnownRanges());
  if(profile==2){if(data?.Known==true)r.Add(new(0,0x40000));if(auxiliary?.Known==true)r.Add(new(0x40000,0x800));if((knownMask&1)!=0)r.Add(new(0x40800,1));if((knownMask&2)!=0)r.Add(new(0x40801,1));}
  if((knownMask&4)!=0)r.Add(new(profile==2?0x40804:0x40008,4));
  if((knownMask&8)!=0)r.Add(new(profile==2?0x40808:0x40010,8));return r.ToArray();
 }
 public Recovered_Player6838Write[] CopyConstructionWrites()=>constructed?(Recovered_Player6838Write[])Player6838Facts.Writes[profile].Clone():[];
 public Recovered_Player6838Call[] CopyConstructionCalls()=>constructed?(Recovered_Player6838Call[])Player6838Facts.Calls[profile].Clone():[];
 public Recovered_Player6838Write[]? CopySourceCleanupWrites()=>SourceDestructorProved?[]:null;
 internal void EnsureCanCleanup(){EnsureLive();if(!constructed)throw new InvalidOperationException("Incomplete member.");if(profile==1&&(vector is null||!vector.Fresh))throw new InvalidOperationException("Nonfresh vector release unproved.");}
 public void Dispose(){if(disposed)return;if(cohortOwned)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");DisposeCore();}
 internal void NewAdopt(){EnsureLive();cohortOwned=true;}
 internal void NewDisposeOwned()=>DisposeCore();
 private void DisposeCore()
 {
  if(disposed)return;EnsureCanCleanup();int reads=profile==1?vector!.ExecuteFreshNullCleanup():0;
  int cleared=Drop();release=new(profile==0?New_Player6838ReleaseMode.ExactEmptySourceCleanupThenNewDrop:profile==1?New_Player6838ReleaseMode.ProvedFreshNullCleanupThenNewDrop:New_Player6838ReleaseMode.NewDropOnlyNativeDestructorUnproved,reads,0,cleared);
 }
 private int Drop(){int cleared=0;if(auxiliary is not null)cleared+=auxiliary.NewClearAndDrop();if(data is not null)cleared+=data.NewClearAndDrop();data=null;auxiliary=null;vector=null;ownerIdentity=null;disposed=true;return cleared;}
 internal static Recovered_Player6838Member New_TestConstruct(int profile,New_Player6838Faults f)=>Construct(profile,f);
 internal void New_TestCapture(New_Player6838Faults f)
 {
  f.KnownRanges=CopyKnownRanges();f.KnownPayloadsZero=(data?.NewTestKnownBytesZero()??true)&&(auxiliary?.NewTestKnownBytesZero()??true);
  f.DataView=data;f.AuxiliaryView=auxiliary;f.DataBacking=data?.NewTestBorrowBacking();f.AuxiliaryBacking=auxiliary?.NewTestBorrowBacking();
  if(f.DataBacking is not null)Array.Fill(f.DataBacking,(byte)0x91);if(f.AuxiliaryBacking is not null)Array.Fill(f.AuxiliaryBacking,(byte)0x91);
 }
}
public sealed class New_OwnedPlayer6838Cohort : IDisposable
{
 private readonly Recovered_Player6838Member?[] members=new Recovered_Player6838Member?[4];private readonly int[] cleanup=new int[4];private int completed,cleaned;private bool disposed;
 private New_OwnedPlayer6838Cohort(){}
 public static New_OwnedPlayer6838Cohort New_ConstructConsecutivePrerequisites()=>Construct(null);
 private static New_OwnedPlayer6838Cohort Construct(New_Player6838Faults? f)
 {
  var s=new New_OwnedPlayer6838Cohort();
  try{for(int i=0;i<4;i++){s.members[i]=f is null?i switch{0=>Recovered_Player6838Member.Recovered_ConstructAtAaa044(),1=>Recovered_Player6838Member.Recovered_ConstructAt4f41c0(),2=>Recovered_Player6838Member.Recovered_ConstructAt7e6104(),_=>Recovered_Player6838Member.Recovered_ConstructAt51eba8()}:Recovered_Player6838Member.New_TestConstruct(i,f);s.members[i]!.NewAdopt();s.completed++;}return s;}
  catch{s.Dispose();f?.SetCleanup(s.CopyCleanupOffsets());throw;}
 }
 public Recovered_Player6838Member GetMember(int index){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPlayer6838Cohort));if(index<0||index>=4)throw new ArgumentOutOfRangeException(nameof(index));return members[index]!;}
 public int[] CopyCleanupOffsets()=>cleanup[..cleaned];
 public void Dispose(){if(disposed)return;for(int i=0;i<completed;i++)members[i]!.EnsureCanCleanup();for(int i=completed-1;i>=0;i--){members[i]!.NewDisposeOwned();cleanup[cleaned++]=members[i]!.SourcePlayerOffset;members[i]=null;}disposed=true;completed=0;}
 internal static New_OwnedPlayer6838Cohort New_TestConstruct(New_Player6838Faults f)=>Construct(f);
}
internal sealed class New_Player6838InjectedFailure : Exception{}
internal sealed class New_Player6838Faults
{
 internal int Profile{get;init;}=-1;internal int Stage{get;init;}=-1;internal bool PoisonBeforeRepeatedFlag{get;init;}internal bool PoisonBeforeDefaults{get;init;}
 internal Recovered_Player6838Range[] KnownRanges=[];
 internal bool KnownPayloadsZero;
 internal Recovered_Player6838BytesView? DataView,AuxiliaryView;
 internal byte[]? DataBacking,AuxiliaryBacking;
 internal int NewClearedBytes{get;private set;}
 internal int[] CompletedMembersCleanup{get;private set;}=[];
 internal void At(int profile,int stage,Recovered_Player6838Member m){if(profile==Profile&&stage==Stage){m.New_TestCapture(this);throw new New_Player6838InjectedFailure();}}
 internal void FailureDrop(int cleared)=>NewClearedBytes=cleared;
 internal void SetCleanup(int[] x)=>CompletedMembersCleanup=x;
}
