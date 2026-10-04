using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort875a8.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum New_Player875a8Stage { Live, CleanupIncomplete, Disposed }
public enum Recovered_Player875a8ByteKind { Unknown, Scalar, SelfReference, SymbolicFunction }
public enum Recovered_Player875a8CleanupBasis { NormalFreshParentEmitsNoMemberCall, ProvedFreshMemberCalls }
public readonly record struct Recovered_Player875a8Byte(Recovered_Player875a8ByteKind Kind, byte? Value, int? Address, int? ReferenceOffset, string? Symbol);
public sealed record Recovered_Player875a8FunctionIdentity(string SourceSymbol, int SourceAddress) { public bool NativeCallable => false; }
public readonly record struct Recovered_Player875a8Write(int Site, int Offset, int Width, Recovered_Player875a8ByteKind Kind, long Value);
public readonly record struct Recovered_Player875a8Read(int Site, int Offset);
public readonly record struct New_Player875a8Cleanup(int SourceReads, int SourceWrites, int NewClearedBytes, int NewDroppedReferences, bool NewPartialFailureCleanup);
public readonly record struct New_Player875a8Lifetime(New_Player875a8Stage Stage, bool HoldsState, int CleanupAttempts);
public sealed class Recovered_Player875a8View
{
 readonly Recovered_Player875a8Member member; readonly New_OwnedPlayer875a8Members? cohort;
 internal Recovered_Player875a8View(Recovered_Player875a8Member member, New_OwnedPlayer875a8Members? cohort=null){this.member=member;this.cohort=cohort;}
 public Recovered_Player875a8Byte ObserveRelativeByte(int offset){cohort?.EnsureLive();return member.ObserveRelativeByte(offset);}
}
public sealed class New_Player875a8MemberCleanupException : Exception
{
 readonly Recovered_Player875a8Member owner;
 internal New_Player875a8MemberCleanupException(Recovered_Player875a8Member owner,Exception error):base("NEW retained member cleanup",error){this.owner=owner;}
 public void New_RetryCleanup()=>owner.Dispose();
}
/// <summary>Three fixed original initializers. Only actual initialized storage and returned headers
/// are held. No whole Player, native sizeof, callback invocation or nonfresh native cleanup is supplied.</summary>
public sealed class Recovered_Player875a8Member : IDisposable
{
 readonly int profile;
 readonly List<Recovered_Player875a8Write> writes;
 readonly List<Recovered_Player875a8Read> reads;
 New_Player875a8Stage stage;
 bool constructed,constructionFailed;
 int attempts,knownRawSegments;
 byte[]? raw,tail;
 bool prefixKnown,word160Known,tailKnown,scalar30Known,pointer38Known;
 uint scalar30; object? pointer38;
 Recovered_FreshTreeHeader? tree;
 Recovered_FreshVectorHeader? vector0,vector1;
 Recovered_FreshCircularHeader? circular;
 Recovered_Player875a8FunctionIdentity?[]? functions;
 uint functionsKnown;
 New_Player875a8Cleanup cleanup;
 internal Action<Recovered_Player875a8Member,New_Player875a8Point,int>? Fault;
 private Recovered_Player875a8Member(int profile){this.profile=profile;writes=new(Player875a8Facts.Writes[profile].Length);reads=new(Player875a8Facts.Reads[profile].Length);}
 public int SourceEntry=>Player875a8Facts.Entries[profile];
 public int SourcePlayerOffset=>Player875a8Facts.Offsets[profile];
 public int RepresentedExtent=>Player875a8Facts.Extents[profile];
 public int? NativeSize=>null;
 public bool SourceConstructionCompleted=>constructed;
 public string? ProvedClassName=>null;
 public string? ProvedTreeChildClassName=>profile==1?"KAffairData":null;
 public int? SourceCleanupEntry=>profile switch{1=>0x4f36c0,2=>0x4f2e88,_=>null};
 public Recovered_Player875a8CleanupBasis CleanupBasis=>profile==0?Recovered_Player875a8CleanupBasis.NormalFreshParentEmitsNoMemberCall:Recovered_Player875a8CleanupBasis.ProvedFreshMemberCalls;
 public int? TreeSourceEntry=>profile==1?0x9ba724:null;
 public int? TreeReusedRepresentationEntry=>profile==1?0x4f3ebe:null;
 public New_Player875a8Lifetime ObserveLifetime()=>new(stage,HasState,attempts);
 bool HasState=>raw is not null||tail is not null||tree is not null||vector0 is not null||vector1 is not null||circular is not null||functions is not null;
 public New_Player875a8Cleanup CopyCleanupSummary()=>stage==New_Player875a8Stage.Disposed?cleanup:new(reads.Count,0,0,0,constructionFailed);
 public Recovered_Player875a8Read[] CopyLatestSourceCleanupReads()=>reads.ToArray();
 public Recovered_Player875a8Write[] CopyConstructionWrites()=>writes.ToArray();
 public static Recovered_Player875a8Member Recovered_ConstructAt4f367a()=>Construct(0,null);
 public static Recovered_Player875a8Member Recovered_ConstructAtA83328()=>Construct(1,null);
 public static Recovered_Player875a8Member Recovered_ConstructAt4f2e1e()=>Construct(2,null);
 static Recovered_Player875a8Member Construct(int profile,Action<Recovered_Player875a8Member,New_Player875a8Point,int>? fault)
 {
  var s=new Recovered_Player875a8Member(profile){Fault=fault};
  try
  {
   s.At(New_Player875a8Point.Construction,0);
   if(profile==0)
   {
    s.raw=new byte[0x9624];s.At(New_Player875a8Point.Allocation,0);
    for(int i=0;i<4;i++){Array.Clear(s.raw,i*0x2588,0x2588);s.knownRawSegments|=1<<i;s.Record(i,1);s.At(New_Player875a8Point.Construction,i+1);}
    System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(s.raw.AsSpan(0x9620,4),0);s.knownRawSegments|=16;s.Record(4,1);s.At(New_Player875a8Point.Construction,5);
   }
   else if(profile==1)
   {
    s.raw=new byte[0x168];s.At(New_Player875a8Point.Allocation,0);
    s.tail=new byte[0x3c];s.At(New_Player875a8Point.Allocation,1);
    s.functions=new Recovered_Player875a8FunctionIdentity?[22];s.At(New_Player875a8Point.Allocation,2);
    Array.Clear(s.raw,0x160,8);s.word160Known=true;s.Record(0,1);s.At(New_Player875a8Point.Construction,1);
    // Code reuse after proving the same nine writes, not an original call to4f3ebe.
    s.tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();s.Record(1,9);s.At(New_Player875a8Point.Construction,2);
    s.vector0=Recovered_FreshVectorHeader.Recovered_ConstructAtA8c3d4();s.Record(10,3);s.At(New_Player875a8Point.Construction,3);
    s.circular=Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee();s.Record(13,4);s.At(New_Player875a8Point.Construction,4);
    Array.Clear(s.tail);s.tailKnown=true;s.Record(17,1);s.At(New_Player875a8Point.Construction,5);
    Array.Clear(s.raw,0,0x160);s.prefixKnown=true;s.Record(18,1);s.At(New_Player875a8Point.Construction,6);
    for(int i=0;i<22;i++)
    {
     s.functions[i]=Player875a8Facts.Functions[i];s.functionsKnown|=1u<<i;s.Record(19+2*i,1);s.At(New_Player875a8Point.Construction,7+2*i);
     Array.Clear(s.raw,16*i+8,8);s.Record(20+2*i,1);s.At(New_Player875a8Point.Construction,8+2*i);
    }
   }
   else
   {
    s.vector0=Recovered_FreshVectorHeader.Recovered_ConstructAt4f3b66();s.Record(0,3);s.At(New_Player875a8Point.Construction,1);
    s.vector1=Recovered_FreshVectorHeader.Recovered_ConstructAt4f3bee();s.Record(3,3);s.At(New_Player875a8Point.Construction,2);
    s.scalar30=0;s.scalar30Known=true;s.Record(6,1);s.At(New_Player875a8Point.Construction,3);
    s.pointer38=null;s.pointer38Known=true;s.Record(7,1);s.At(New_Player875a8Point.Construction,4);
   }
   s.constructed=true;s.At(New_Player875a8Point.BeforePublication,0);return s;
  }
  catch(Exception operation)
  {
   s.constructionFailed=true;
   try{s.Cleanup();}catch(Exception error){throw new AggregateException("NEW operation then retained member cleanup",operation,new New_Player875a8MemberCleanupException(s,error));}
   ExceptionDispatchInfo.Capture(operation).Throw();throw;
  }
 }
 void Record(int start,int count){for(int i=0;i<count;i++)writes.Add(Player875a8Facts.Writes[profile][start+i]);}
 void At(New_Player875a8Point point,int index)=>Fault?.Invoke(this,point,index);
 internal void EnsureLive(){if(stage!=New_Player875a8Stage.Live)throw new ObjectDisposedException(nameof(Recovered_Player875a8Member));}
 public Recovered_Player875a8View BorrowView(){EnsureLive();return new(this);}
 static Recovered_Player875a8Byte Scalar(byte value)=>new(Recovered_Player875a8ByteKind.Scalar,value,null,null,null);
 static Recovered_Player875a8Byte Self(int offset)=>new(Recovered_Player875a8ByteKind.SelfReference,null,null,offset,null);
 public Recovered_Player875a8Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0){int segment=offset<0x9620?offset/0x2588:4;return (knownRawSegments&(1<<segment))!=0?Scalar(raw![offset]):default;}
  if(profile==2)
  {
   if(offset<0x18)return ObserveVector(vector0,offset);
   if(offset<0x30)return ObserveVector(vector1,offset-0x18);
   if(offset<0x34)return scalar30Known?Scalar(unchecked((byte)(scalar30>>(8*(offset-0x30))))):default;
   if(offset>=0x38)return pointer38Known&&pointer38 is null?Scalar(0):default;return default;
  }
  if(offset<0x160)
  {
   int i=offset/16;
   if(offset%16<8&&(functionsKnown&(1u<<i))!=0)
   {if(functions![i] is { } f)return new(Recovered_Player875a8ByteKind.SymbolicFunction,null,f.SourceAddress,null,f.SourceSymbol);return default;}
   return prefixKnown?Scalar(raw![offset]):default;
  }
  if(offset<0x168)return word160Known?Scalar(raw![offset]):default;
  if(offset>=0x1b8&&offset<0x1e8&&tree is { } t)
  {
   int n=offset-0x1b8;
   if(n>=8&&n<12)return Scalar(unchecked((byte)((uint)t.DwordAt08>>(8*(n-8)))));
   if(n>=16&&n<24)return t.RootAt10 is null?Scalar(0):default;
   if(n>=24&&n<40)return ReferenceEquals(n<32?t.LeftAt18:t.RightAt20,t.HeaderAt08)?Self(0x1c0):default;
   if(n>=40)return Scalar(unchecked((byte)(t.CountAt28>>(8*(n-40)))));return default;
  }
  if(offset>=0x238&&offset<0x250)return ObserveVector(vector0,offset-0x238);
  if(offset>=0x250&&offset<0x260&&circular is { } h)return ReferenceEquals(offset<0x258?h.LinkAt00:h.LinkAt08,h.Sentinel)?Self(0x250):default;
  if(offset>=0x260)return tailKnown?Scalar(tail![offset-0x260]):default;return default;
 }
 static Recovered_Player875a8Byte ObserveVector(Recovered_FreshVectorHeader? h,int offset)
 {if(h is null)return default;object? p=offset<8?h.PointerAt00:offset<16?h.PointerAt08:h.PointerAt10;return p is null?Scalar(0):default;}
 public Recovered_Player875a8Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 public Recovered_Player875a8FunctionIdentity GetFunctionIdentity(int index)
 {EnsureLive();if(profile!=1||index<0||index>=22)throw new ArgumentOutOfRangeException(nameof(index));return functions![index]??throw new InvalidOperationException("Original function identity write has not executed");}
 void SourceRead(int index){reads.Add(Player875a8Facts.Reads[profile][index]);At(New_Player875a8Point.CleanupRead,index);}
 void CleanupVector(Recovered_FreshVectorHeader header,int index)
 {
  var end=header.PointerAt08;SourceRead(index);var begin=header.PointerAt00;SourceRead(index+1);
  if(end is not null||begin is not null)throw new InvalidOperationException("Nonfresh vector range unclosed; actual owner retained");
  var capacity=header.PointerAt10;SourceRead(index+2);var distanceBegin=header.PointerAt00;SourceRead(index+3);var releaseBegin=header.PointerAt00;SourceRead(index+4);
  if(capacity is not null||distanceBegin is not null||releaseBegin is not null)throw new InvalidOperationException("Nonfresh vector allocation unclosed; actual owner retained");
 }
 public void Dispose()=>Cleanup();
 void Cleanup()
 {
  if(stage==New_Player875a8Stage.Disposed)return;stage=New_Player875a8Stage.CleanupIncomplete;attempts++;reads.Clear();
  if(profile==1)
  {
   if(circular is { } h)
   {
    var next=h.LinkAt00;SourceRead(0);
    if(!ReferenceEquals(next,h.Sentinel)||!ReferenceEquals(h.LinkAt08,h.Sentinel))throw new InvalidOperationException("Nonfresh list cleanup unclosed; actual owner retained");
   }
   if(vector0 is { } v)CleanupVector(v,1);
   if(tree is { } t)
   {
    var left=t.LeftAt18;SourceRead(6);
    if(!ReferenceEquals(left,t.HeaderAt08))throw new InvalidOperationException("Nonfresh KAffairData loop unclosed; actual owner retained");
    var root=t.RootAt10;SourceRead(7);
    // Count/color/right-link checks are NEW fresh-state guards, not additional source read claims.
    if(root is not null||t.DwordAt08!=0||t.CountAt28!=0||!ReferenceEquals(t.RightAt20,t.HeaderAt08))throw new InvalidOperationException("Nonfresh tree cleanup unclosed; actual owner retained");
   }
  }
  else if(profile==2)
  {if(vector1 is { } second)CleanupVector(second,0);if(vector0 is { } first)CleanupVector(first,5);}
  // profile0: the complete returning parent cleanup emits no call/read/write/free for+875a8.
  // This is only a normal fresh-path result, not a standalone or all-state native destructor.
  At(New_Player875a8Point.BeforeDrop,0);int cleared=0,dropped=0;
  if(raw is not null){Array.Clear(raw);cleared+=raw.Length;raw=null;dropped++;}
  if(tail is not null){Array.Clear(tail);cleared+=tail.Length;tail=null;dropped++;}
  if(functions is not null){Array.Clear(functions);functions=null;dropped++;}
  if(tree is not null){tree=null;dropped++;}if(vector0 is not null){vector0=null;dropped++;}if(vector1 is not null){vector1=null;dropped++;}if(circular is not null){circular=null;dropped++;}
  knownRawSegments=0;prefixKnown=word160Known=tailKnown=scalar30Known=pointer38Known=false;functionsKnown=0;pointer38=null;
  cleanup=new(reads.Count,0,cleared,dropped,constructionFailed);stage=New_Player875a8Stage.Disposed;Fault=null;
 }
 internal static Recovered_Player875a8Member New_TestConstruct(int profile,Action<Recovered_Player875a8Member,New_Player875a8Point,int> fault)
 {if(profile<0||profile>2)throw new ArgumentOutOfRangeException(nameof(profile));return Construct(profile,fault);}
}
internal enum New_Player875a8Point { Construction, Allocation, BeforePublication, CleanupRead, BeforeDrop }
