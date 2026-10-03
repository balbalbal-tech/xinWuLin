using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort5b20.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum Recovered_Player5b20ByteKind { Unknown, Scalar, FunctionIdentity }
public sealed record Recovered_Player5b20FunctionIdentity(int SourceAddress,int SourceGot,string OriginalSymbol);
public readonly record struct Recovered_Player5b20Byte(Recovered_Player5b20ByteKind Kind,byte? RawValue,Recovered_Player5b20FunctionIdentity? Function);
public readonly record struct Recovered_Player5b20Write(int Site,int Offset,int Width,long Value,bool FunctionIdentity);
public readonly record struct Recovered_Player5b20Call(int Site,int Target,int? ThisOffset);

/// <summary>Owned three-pointer source state at +150 in entry52f1e4. Native
/// allocation/nonempty operations are unavailable. No fake C# callback is made.</summary>
public sealed class Recovered_Player5b20VectorView
{
 private readonly Recovered_Player5b20Member owner;
 private object? begin,end,capacity;
 private int knownMask,stores;
 internal Recovered_Player5b20VectorView(Recovered_Player5b20Member owner){this.owner=owner;}
 public object? BeginAt00 {get{owner.EnsureLive();return begin;}}
 public object? EndAt08 {get{owner.EnsureLive();return end;}}
 public object? CapacityAt10 {get{owner.EnsureLive();return capacity;}}
 public int NewExecutedSourceStores {get{owner.EnsureLive();return stores;}}
 internal bool Complete=>knownMask==7;
 internal bool Fresh=>Complete&&begin is null&&end is null&&capacity is null;
 internal void WriteNull(int offset)
 {
  switch(offset){case 0:begin=null;knownMask|=1;break;case 8:end=null;knownMask|=2;break;case 16:capacity=null;knownMask|=4;break;default:throw new InvalidOperationException("Unproved vector offset.");}stores++;
 }
 internal Recovered_Player5b20Byte Observe(int offset)
 {int slot=offset/8;object? p=slot==0?begin:slot==1?end:capacity;return (knownMask&(1<<slot))!=0&&p is null?new(Recovered_Player5b20ByteKind.Scalar,0,null):default;}
}

/// <summary>One independently proved member, with compact owned scalar bytes,
/// packed knownness, typed symbolic function identities and an optional owned
/// null vector. Original enclosing class name/sizeof are not inferred.</summary>
public sealed class Recovered_Player5b20Member : IDisposable
{
 private readonly int profile;
 private byte[]? scalar;
 private ulong[]? known;
 private Recovered_Player5b20FunctionIdentity?[]? functions;
 private Recovered_Player5b20VectorView? vector;
 private bool disposed,constructed,ownedByCohort;
 private int constructionStores,cleanupStores;
 private bool vectorCleanup;
 private Recovered_Player5b20Member(int profile)
 {this.profile=profile;scalar=new byte[Player5b20Facts.Extents[profile]];known=new ulong[(scalar.Length+63)/64];if(profile==2){functions=new Recovered_Player5b20FunctionIdentity?[10];vector=new(this);}}
 public int SourceEntry=>Player5b20Facts.Entries[profile];
 public int SourcePlayerOffset=>Player5b20Facts.Offsets[profile];
 public int RepresentedExtent=>Player5b20Facts.Extents[profile];
 public bool NewIsDisposed=>disposed;
 public int NewExecutedConstructionStoreCount=>constructionStores;
 public int NewExecutedCleanupStoreCount=>cleanupStores;
 public bool NewPerformedProvedVectorCleanup=>vectorCleanup;
 public Recovered_Player5b20VectorView VectorAt150 {get{EnsureLive();return vector??throw new InvalidOperationException("This source member has no proved vector.");}}
 internal void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player5b20Member));}
 public static Recovered_Player5b20Member Recovered_ConstructAt5100ac()=>Construct(0,null);
 public static Recovered_Player5b20Member Recovered_ConstructAtA6396c()=>Construct(1,null);
 public static Recovered_Player5b20Member Recovered_ConstructAt52f1e4()=>Construct(2,null);
 public static Recovered_Player5b20Member Recovered_ConstructAtDb8ddc()=>Construct(3,null);
 private static Recovered_Player5b20Member Construct(int profile,New_Player5b20Faults? fault)
 {
  var s=new Recovered_Player5b20Member(profile);
  try
  {
   fault?.Checkpoint(profile,0,s);
   foreach(var w in Player5b20Facts.Construction[profile])
   {
    // Source53954c is a distinct executed end-pointer store after a proved null
    // range destruction chain. Its knownness/read preconditions are guarded.
    if(w.Site==0x53954c&&!s.vector!.Fresh)throw new InvalidOperationException("Nonfresh source vector reset is unimplemented.");
    s.Store(w);s.constructionStores++;fault?.Checkpoint(profile,s.constructionStores,s);
   }
   s.constructed=true;return s;
  }
  catch{s.NewFailureCleanup();fault?.RecordFailureCleanup(s.vectorCleanup);throw;}
 }
 private void Store(Recovered_Player5b20Write w)
 {
  if(w.Offset<0||w.Width<=0||w.Offset>RepresentedExtent-w.Width)throw new InvalidOperationException("Source write bounds.");
  if(profile==2&&w.Offset>=0x150&&w.Offset<0x168)
  {if(w.Width!=8||w.Value!=0||w.FunctionIdentity)throw new InvalidOperationException("Unproved vector write.");vector!.WriteNull(w.Offset-0x150);return;}
  if(w.FunctionIdentity)
  {
   if(profile!=2||w.Width!=8||w.Offset%16!=0||w.Offset>=160)throw new InvalidOperationException("Unproved function-identity slot.");
   var token=Player5b20Facts.FunctionIdentities[w.Offset/16];if(token.SourceAddress!=w.Value)throw new InvalidOperationException("Unproved source function identity.");functions![w.Offset/16]=token;
   for(int b=0;b<8;b++)SetKnown(w.Offset+b);return;
  }
  if(w.Width>8&&w.Value!=0)throw new InvalidOperationException("Only proved bounded zero-fill is supported.");
  for(int b=0;b<w.Width;b++)
  {
   int off=w.Offset+b;scalar![off]=w.Width>8?(byte)0:unchecked((byte)((ulong)w.Value>>(8*b)));SetKnown(off);
   if(profile==2&&off<160&&off%16<8)functions![off/16]=null;
  }
 }
 private void SetKnown(int offset){known![offset/64]|=1UL<<(offset%64);}
 public Recovered_Player5b20Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==2&&offset>=0x150&&offset<0x168)return vector!.Observe(offset-0x150);
  if((known![offset/64]&(1UL<<(offset%64)))==0)return default;
  if(profile==2&&offset<160&&offset%16<8&&functions![offset/16] is {} identity)return new(Recovered_Player5b20ByteKind.FunctionIdentity,null,identity);
  return new(Recovered_Player5b20ByteKind.Scalar,scalar![offset],null);
 }
 public Recovered_Player5b20FunctionIdentity? ObserveFunctionSlot(int slot)
 {EnsureLive();if(profile!=2)throw new InvalidOperationException("No function table proved.");if(slot<0||slot>=10)throw new ArgumentOutOfRangeException(nameof(slot));return functions![slot];}
 public Recovered_Player5b20Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player5b20Write[] CopyConstructionWrites()=>constructed?(Recovered_Player5b20Write[])Player5b20Facts.Construction[profile].Clone():[];
 public Recovered_Player5b20Call[] CopyConstructionCalls()=>constructed?(Recovered_Player5b20Call[])Player5b20Facts.Calls[profile].Clone():[];
 public Recovered_Player5b20Write[] CopyFreshCleanupWrites()=>disposed&&constructed?(Recovered_Player5b20Write[])Player5b20Facts.Cleanup[profile].Clone():[];
 internal void EnsureCanCleanup(){EnsureLive();if(!constructed)throw new InvalidOperationException("Incomplete source member.");if(vector is not null&&!vector.Fresh)throw new InvalidOperationException("Nonfresh vector cleanup is unimplemented.");}
 internal void Recovered_FreshCleanupOnly()
 {
  EnsureCanCleanup();
  foreach(var w in Player5b20Facts.Cleanup[profile]){Store(w);cleanupStores++;}
  if(vector is not null)vectorCleanup=true; // Complete null-only destructor has no object stores.
 }
 public void Dispose(){if(disposed)return;if(ownedByCohort)throw new InvalidOperationException("NEW lifetime: dispose the owning cohort.");DisposeCore();}
 internal void NewAdoptByCohort(){EnsureLive();ownedByCohort=true;}
 internal void NewDisposeOwned()=>DisposeCore();
 private void DisposeCore(){if(disposed)return;Recovered_FreshCleanupOnly();NewDropOwnedStorage();}
 private void NewFailureCleanup()
 {if(vector is {Complete:true}){if(!vector.Fresh)throw new InvalidOperationException("Nonfresh partial vector.");vectorCleanup=true;}NewDropOwnedStorage();}
 private void NewDropOwnedStorage()
 {
  if(scalar is not null)Array.Clear(scalar);if(known is not null)Array.Clear(known);if(functions is not null)Array.Clear(functions);
  scalar=null;known=null;functions=null;vector=null;disposed=true;
 }
 internal static Recovered_Player5b20Member New_TestConstruct(int profile,New_Player5b20Faults f)=>Construct(profile,f);
}

/// <summary>NEW convenience ownership of precisely four consecutive prerequisites.
/// This is not KPlayer storage or a pool materialization/ready token.</summary>
public sealed class New_OwnedPlayer5b20Cohort : IDisposable
{
 private readonly Recovered_Player5b20Member?[] members=new Recovered_Player5b20Member?[4];private int completed;private bool disposed;
 private readonly int[] cleanupOffsets=new int[4];private int cleanupCount;
 private New_OwnedPlayer5b20Cohort(){}
 public static New_OwnedPlayer5b20Cohort New_ConstructConsecutivePrerequisites()=>Construct(null);
 private static New_OwnedPlayer5b20Cohort Construct(New_Player5b20Faults? fault)
 {
  var s=new New_OwnedPlayer5b20Cohort();
  try{for(int i=0;i<4;i++){s.members[i]=fault is null?i switch{0=>Recovered_Player5b20Member.Recovered_ConstructAt5100ac(),1=>Recovered_Player5b20Member.Recovered_ConstructAtA6396c(),2=>Recovered_Player5b20Member.Recovered_ConstructAt52f1e4(),_=>Recovered_Player5b20Member.Recovered_ConstructAtDb8ddc()}:Recovered_Player5b20Member.New_TestConstruct(i,fault);s.members[i]!.NewAdoptByCohort();s.completed++;}return s;}
  catch{s.Dispose();fault?.SetCompletedMembersCleanup(s.CopyCleanupOffsets());throw;}
 }
 public Recovered_Player5b20Member GetMember(int index){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPlayer5b20Cohort));if(index<0||index>=4)throw new ArgumentOutOfRangeException(nameof(index));return members[index]!;}
 public int[] CopyCleanupOffsets()=>cleanupOffsets[..cleanupCount];
 public void Dispose()
 {
  if(disposed)return;
  for(int i=0;i<completed;i++)members[i]!.EnsureCanCleanup();
  for(int i=completed-1;i>=0;i--){members[i]!.NewDisposeOwned();cleanupOffsets[cleanupCount++]=members[i]!.SourcePlayerOffset;members[i]=null;}
  disposed=true;completed=0;
 }
 internal static New_OwnedPlayer5b20Cohort New_TestConstruct(New_Player5b20Faults f)=>Construct(f);
}
internal sealed class New_Player5b20InjectedFailure : Exception{}
internal sealed class New_Player5b20Faults
{
 internal int Profile {get;init;}
 internal int AfterStores {get;init;}
 internal Recovered_Player5b20Byte[]? FailureFacts {get;private set;}
 internal bool CompletedVectorCleaned {get;private set;}
 internal int[] CompletedMembersCleanup {get;private set;}=[];
 internal void Checkpoint(int profile,int stores,Recovered_Player5b20Member member)
 {if(profile!=Profile||stores!=AfterStores)return;FailureFacts=member.CopyByteObservations();throw new New_Player5b20InjectedFailure();}
 internal void RecordFailureCleanup(bool vector)=>CompletedVectorCleaned=vector;
 internal void SetCompletedMembersCleanup(int[] offsets)=>CompletedMembersCleanup=offsets;
}
