using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort91048.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum New_Player91048Stage { Live, CleanupIncomplete, Disposed }
public enum Recovered_Player91048ByteKind { Unknown, Scalar, SelfReference }
public enum Recovered_Player91048ReadKind { Null, Self, Other }
public readonly record struct Recovered_Player91048Byte(Recovered_Player91048ByteKind Kind,byte? Value,int? ReferenceOffset);
public readonly record struct Recovered_Player91048Write(int Site,int Offset,int Width,Recovered_Player91048ByteKind Kind,long Value,int? ReferenceOffset=null);
public readonly record struct Recovered_Player91048Read(int Site,int Offset,int Width,Recovered_Player91048ReadKind Value);
public readonly record struct Recovered_Player91048EmptyBaseCall(int Site,int Entry);
public readonly record struct New_Player91048Cleanup(int SourceReads,int SourceWrites,int NewDroppedReferences,bool NewPartialFailureCleanup);
public readonly record struct New_Player91048Lifetime(New_Player91048Stage Stage,bool HoldsState,int CleanupAttempts);
public sealed class Recovered_Player91048View
{
 readonly Recovered_Player91048Member member;readonly New_OwnedPlayer91048Members? cohort;
 internal Recovered_Player91048View(Recovered_Player91048Member member,New_OwnedPlayer91048Members? cohort=null){this.member=member;this.cohort=cohort;}
 public Recovered_Player91048Byte ObserveRelativeByte(int offset){cohort?.EnsureLive();return member.ObserveRelativeByte(offset);}
}
public sealed class New_Player91048MemberCleanupException : Exception
{
 readonly Recovered_Player91048Member owner;
 internal New_Player91048MemberCleanupException(Recovered_Player91048Member owner,Exception error):base("NEW retained member cleanup",error){this.owner=owner;}
 public void New_RetryCleanup()=>owner.Dispose();
}
/// <summary>Three fixed normal fresh constructions and their actual empty-state cleanup.
/// No enclosing business class name, native size or populated allocator behavior is inferred.</summary>
public sealed class Recovered_Player91048Member : IDisposable
{
 readonly int profile;
 readonly List<Recovered_Player91048Write> writes;
 readonly List<Recovered_Player91048Read> reads;
 readonly List<Recovered_Player91048EmptyBaseCall> emptyBaseCalls;
 Recovered_FreshVectorHeader? vector;
 Recovered_FreshTreeHeader? tree;
 Recovered_FreshCircularHeader? circular;
 ulong qword00;
 uint dword38,dword3c,dword50;
 int knownScalars,attempts;
 bool constructed,constructionFailed;
 New_Player91048Stage stage;
 New_Player91048Cleanup cleanup;
 internal Action<Recovered_Player91048Member,New_Player91048Point,int>? Fault;
 private Recovered_Player91048Member(int profile)
 {this.profile=profile;writes=new(Player91048Facts.Writes[profile].Length);reads=new(Player91048Facts.Reads[profile].Length);emptyBaseCalls=new(profile==1?3:0);}
 public int SourceEntry=>Player91048Facts.Entries[profile];
 public int SourcePlayerOffset=>Player91048Facts.Offsets[profile];
 public int RepresentedExtent=>Player91048Facts.Extents[profile];
 public int SourceCleanupEntry=>Player91048Facts.CleanupEntries[profile];
 public int? NativeSize=>null;
 public string? ProvedClassName=>null;
 public bool SourceConstructionCompleted=>constructed;
 bool HasState=>knownScalars!=0||vector is not null||tree is not null||circular is not null;
 public New_Player91048Lifetime ObserveLifetime()=>new(stage,HasState,attempts);
 public New_Player91048Cleanup CopyCleanupSummary()=>stage==New_Player91048Stage.Disposed?cleanup:new(reads.Count,0,0,constructionFailed);
 public Recovered_Player91048Write[] CopyConstructionWrites()=>writes.ToArray();
 public Recovered_Player91048Read[] CopyLatestSourceCleanupReads()=>reads.ToArray();
 public Recovered_Player91048EmptyBaseCall[] CopyCompletedEmptyBaseCalls()=>emptyBaseCalls.ToArray();
 public static Recovered_Player91048Member Recovered_ConstructAt982888()=>Construct(0,null);
 public static Recovered_Player91048Member Recovered_ConstructAtAb66de()=>Construct(1,null);
 public static Recovered_Player91048Member Recovered_ConstructAt79d8e4()=>Construct(2,null);
 static Recovered_Player91048Member Construct(int profile,Action<Recovered_Player91048Member,New_Player91048Point,int>? fault)
 {
  var member=new Recovered_Player91048Member(profile){Fault=fault};
  try
  {
   member.At(New_Player91048Point.Construction,0);
   if(profile==0)
   {
    member.vector=Recovered_FreshVectorHeader.Recovered_ConstructAt988a88();member.RecordWrites(0,3);member.At(New_Player91048Point.Construction,1);
   }
   else if(profile==1)
   {
    // Each source function is a complete proved 10-byte empty leaf. These records
    // preserve their order; no unknown hook or successful callback is substituted.
    for(int i=0;i<3;i++){member.emptyBaseCalls.Add(Player91048Facts.EmptyBases[i]);member.At(New_Player91048Point.Construction,i+1);}
    member.qword00=0;member.knownScalars|=1;member.RecordWrites(0,1);member.At(New_Player91048Point.Construction,4);
    member.tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();member.RecordWrites(1,9);member.At(New_Player91048Point.Construction,5);
    member.dword38=0;member.knownScalars|=2;member.RecordWrites(10,1);member.At(New_Player91048Point.Construction,6);
    member.dword3c=0;member.knownScalars|=4;member.RecordWrites(11,1);member.At(New_Player91048Point.Construction,7);
    member.circular=Recovered_FreshCircularHeader.Recovered_ConstructAtAbf088();member.RecordWrites(12,4);member.At(New_Player91048Point.Construction,8);
    member.dword50=0;member.knownScalars|=8;member.RecordWrites(16,1);member.At(New_Player91048Point.Construction,9);
   }
   else
   {
    member.qword00=0;member.knownScalars|=1;member.RecordWrites(0,1);member.At(New_Player91048Point.Construction,1);
   }
   member.constructed=true;member.At(New_Player91048Point.BeforePublication,0);return member;
  }
  catch(Exception operation)
  {
   member.constructionFailed=true;
   try{member.Cleanup();}catch(Exception error){throw new AggregateException("NEW operation then retained member cleanup",operation,new New_Player91048MemberCleanupException(member,error));}
   ExceptionDispatchInfo.Capture(operation).Throw();throw;
  }
 }
 void RecordWrites(int start,int count){for(int i=start;i<start+count;i++)writes.Add(Player91048Facts.Writes[profile][i]);}
 void At(New_Player91048Point point,int index)=>Fault?.Invoke(this,point,index);
 internal void EnsureLive(){if(stage!=New_Player91048Stage.Live)throw new ObjectDisposedException(nameof(Recovered_Player91048Member));}
 public Recovered_Player91048View BorrowView(){EnsureLive();return new(this);}
 static Recovered_Player91048Byte Scalar(ulong value,int index)=>new(Recovered_Player91048ByteKind.Scalar,unchecked((byte)(value>>(8*index))),null);
 static Recovered_Player91048Byte Self(int offset)=>new(Recovered_Player91048ByteKind.SelfReference,null,offset);
 public Recovered_Player91048Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0)
  {
   if(vector is not {} header)return default;
   object? pointer=offset<8?header.PointerAt00:offset<16?header.PointerAt08:header.PointerAt10;
   return pointer is null?Scalar(0,0):default;
  }
  if(offset<8)return (knownScalars&1)!=0?Scalar(qword00,offset):default;
  if(profile==2)return default;
  if(offset>=8&&offset<56&&tree is {} t)
  {
   int relative=offset-8;
   if(relative>=8&&relative<12)return Scalar(unchecked((uint)t.DwordAt08),relative-8);
   if(relative>=16&&relative<24)return t.RootAt10 is null?Scalar(0,0):default;
   if(relative>=24&&relative<40)return ReferenceEquals(relative<32?t.LeftAt18:t.RightAt20,t.HeaderAt08)?Self(16):default;
   if(relative>=40)return Scalar(t.CountAt28,relative-40);return default;
  }
  if(offset>=56&&offset<60)return (knownScalars&2)!=0?Scalar(dword38,offset-56):default;
  if(offset>=60&&offset<64)return (knownScalars&4)!=0?Scalar(dword3c,offset-60):default;
  if(offset>=64&&offset<80&&circular is {} h)return ReferenceEquals(offset<72?h.LinkAt00:h.LinkAt08,h.Sentinel)?Self(64):default;
  if(offset>=80)return (knownScalars&8)!=0?Scalar(dword50,offset-80):default;
  return default;
 }
 public Recovered_Player91048Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 void SourceRead(int index,object? value,object? sentinel=null)
 {
  var fact=Player91048Facts.Reads[profile][index];var kind=value is null?Recovered_Player91048ReadKind.Null:sentinel is not null&&ReferenceEquals(value,sentinel)?Recovered_Player91048ReadKind.Self:Recovered_Player91048ReadKind.Other;
  reads.Add(new(fact.Site,fact.Offset,8,kind));At(New_Player91048Point.CleanupRead,index);
 }
 public void Dispose()=>Cleanup();
 void Cleanup()
 {
  if(stage==New_Player91048Stage.Disposed)return;stage=New_Player91048Stage.CleanupIncomplete;attempts++;reads.Clear();
  // Applying these proved completed-object fresh paths to retained partial construction
  // is explicitly NEW rollback policy, not a reconstruction of original native EH.
  if(profile==0&&vector is {} v)
  {
   var end=v.PointerAt08;SourceRead(0,end);var begin=v.PointerAt00;SourceRead(1,begin);
   if(end is not null||begin is not null)throw new InvalidOperationException("NEW fresh-null vector cleanup only; actual owner retained after source reads");
   var capacity=v.PointerAt10;SourceRead(2,capacity);var distanceBegin=v.PointerAt00;SourceRead(3,distanceBegin);var releaseBegin=v.PointerAt00;SourceRead(4,releaseBegin);
   if(capacity is not null||distanceBegin is not null||releaseBegin is not null)throw new InvalidOperationException("NEW fresh-null vector allocation cleanup only; actual owner retained after source reads");
  }
  else if(profile==1)
  {
   if(circular is {} h)
   {
    var next=h.LinkAt00;SourceRead(0,next,h.Sentinel);
    if(!ReferenceEquals(next,h.Sentinel)||!ReferenceEquals(h.LinkAt08,h.Sentinel))throw new InvalidOperationException("NEW fresh-self list cleanup only; actual owner retained after source read");
   }
   if(tree is {} t)
   {
    var root=t.RootAt10;SourceRead(1,root);
    if(root is not null||t.DwordAt08!=0||t.CountAt28!=0||!ReferenceEquals(t.LeftAt18,t.HeaderAt08)||!ReferenceEquals(t.RightAt20,t.HeaderAt08))throw new InvalidOperationException("NEW fresh-null tree cleanup only; actual owner retained after source read");
   }
   // The observed list/tree zero branches and the subsequent complete empty
   // allocator/base leaves have no object writes or native release calls.
  }
  // Complete79d8fe also has no object effects. Everything below is NEW managed
  // cleanup of our representation and must not be labelled original release.
  At(New_Player91048Point.BeforeDrop,0);int dropped=0;
  if(vector is not null){vector=null;dropped++;}if(tree is not null){tree=null;dropped++;}if(circular is not null){circular=null;dropped++;}
  qword00=0;dword38=dword3c=dword50=0;knownScalars=0;
  cleanup=new(reads.Count,0,dropped,constructionFailed);stage=New_Player91048Stage.Disposed;Fault=null;
 }
 internal static Recovered_Player91048Member New_TestConstruct(int profile,Action<Recovered_Player91048Member,New_Player91048Point,int> fault)
 {if(profile is <0 or >2)throw new ArgumentOutOfRangeException(nameof(profile));return Construct(profile,fault);}
}
internal enum New_Player91048Point { Construction, BeforePublication, CleanupRead, BeforeDrop }
