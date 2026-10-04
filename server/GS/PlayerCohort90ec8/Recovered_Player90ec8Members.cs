using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerCohort90ec8.Tests")]
namespace Jianxia2.Server.GS.Actors;
public enum New_Player90ec8Stage { Live, CleanupIncomplete, Disposed }
public enum Recovered_Player90ec8ByteKind { Unknown, Scalar, SymbolicVtable }
public readonly record struct Recovered_Player90ec8Byte(Recovered_Player90ec8ByteKind Kind, byte? Value, int? Address, string? Symbol);
public readonly record struct Recovered_Player90ec8Write(int Site, int Offset, int Width, Recovered_Player90ec8ByteKind Kind, long Value);
public readonly record struct Recovered_Player90ec8Read(int Site, int Offset, int Width, int Value);
public readonly record struct New_Player90ec8Cleanup(int SourceReads, int SourceWrites, int NewClearedBytes, int NewDroppedReferences, bool NewPartialFailureCleanup);
public readonly record struct New_Player90ec8Lifetime(New_Player90ec8Stage Stage, bool HoldsState, int CleanupAttempts);
public sealed class Recovered_Player90ec8View
{
 readonly Recovered_Player90ec8Member member; readonly New_OwnedPlayer90ec8Members? cohort;
 internal Recovered_Player90ec8View(Recovered_Player90ec8Member member,New_OwnedPlayer90ec8Members? cohort=null){this.member=member;this.cohort=cohort;}
 public Recovered_Player90ec8Byte ObserveRelativeByte(int offset){cohort?.EnsureLive();return member.ObserveRelativeByte(offset);}
}
public sealed class New_Player90ec8MemberCleanupException : Exception
{
 readonly Recovered_Player90ec8Member owner;
 internal New_Player90ec8MemberCleanupException(Recovered_Player90ec8Member owner,Exception error):base("NEW retained member cleanup",error){this.owner=owner;}
 public void New_RetryCleanup()=>owner.Dispose();
}
/// <summary>Three fixed proved initializers/normal fresh cleanup paths. KAntiBotMan names only
/// the vtable-proved construction/cleanup identity. No unknown detection/check method is implemented.</summary>
public sealed class Recovered_Player90ec8Member : IDisposable
{
 readonly int profile;
 readonly List<Recovered_Player90ec8Write> constructionWrites,cleanupWrites;
 readonly List<Recovered_Player90ec8Read> cleanupReads;
 New_Player90ec8Stage stage;
 int attempts,knownSegments,countAtF0;
 bool countKnown,word08Known,word28Known,word30Known,constructed,constructionFailed;
 byte[]? raw;
 int? vptr;
 ulong word08,word28,word30;
 New_Player90ec8Cleanup cleanup;
 internal Action<Recovered_Player90ec8Member,New_Player90ec8Point,int>? Fault;
 private Recovered_Player90ec8Member(int profile)
 {this.profile=profile;constructionWrites=new(Player90ec8Facts.Writes[profile].Length);cleanupWrites=new(Player90ec8Facts.CleanupWrites[profile].Length);cleanupReads=new(profile==0?1:0);}
 public int SourceEntry=>Player90ec8Facts.Entries[profile];
 public int SourcePlayerOffset=>Player90ec8Facts.Offsets[profile];
 public int RepresentedExtent=>Player90ec8Facts.Extents[profile];
 public int SourceCleanupEntry=>Player90ec8Facts.CleanupEntries[profile];
 public int? NativeSize=>null;
 public string? ProvedClassName=>profile==1?"KAntiBotMan":null;
 public bool SourceConstructionCompleted=>constructed;
 public New_Player90ec8Lifetime ObserveLifetime()=>new(stage,raw is not null||vptr.HasValue||word28Known||word30Known,attempts);
 public New_Player90ec8Cleanup CopyCleanupSummary()=>stage==New_Player90ec8Stage.Disposed?cleanup:new(cleanupReads.Count,cleanupWrites.Count,0,0,constructionFailed);
 public Recovered_Player90ec8Write[] CopyConstructionWrites()=>constructionWrites.ToArray();
 public Recovered_Player90ec8Write[] CopyLatestSourceCleanupWrites()=>cleanupWrites.ToArray();
 public Recovered_Player90ec8Read[] CopyLatestSourceCleanupReads()=>cleanupReads.ToArray();
 public static Recovered_Player90ec8Member Recovered_ConstructAt92dba8()=>Construct(0,null);
 public static Recovered_Player90ec8Member Recovered_ConstructAt4f2b8a()=>Construct(1,null);
 public static Recovered_Player90ec8Member Recovered_ConstructAt93c30c()=>Construct(2,null);
 static Recovered_Player90ec8Member Construct(int profile,Action<Recovered_Player90ec8Member,New_Player90ec8Point,int>? fault)
 {
  var member=new Recovered_Player90ec8Member(profile){Fault=fault};
  try
  {
   member.At(New_Player90ec8Point.Construction,0);
   if(profile==0)
   {
    member.raw=new byte[240];member.At(New_Player90ec8Point.Allocation,0);
    Array.Clear(member.raw,0,160);member.knownSegments|=1;member.Wrote(0);
    Array.Clear(member.raw,160,80);member.knownSegments|=2;member.Wrote(1);
    member.countAtF0=0;member.countKnown=true;member.Wrote(2);
   }
   else if(profile==1){member.vptr=0x1c20d50;member.Wrote(0);}
   else{member.word28=0;member.word28Known=true;member.Wrote(0);member.word30=0;member.word30Known=true;member.Wrote(1);}
   member.constructed=true;member.At(New_Player90ec8Point.BeforePublication,0);return member;
  }
  catch(Exception operation)
  {
   member.constructionFailed=true;
   try{member.Cleanup();}catch(Exception error){throw new AggregateException("NEW operation then retained member cleanup",operation,new New_Player90ec8MemberCleanupException(member,error));}
   ExceptionDispatchInfo.Capture(operation).Throw();throw;
  }
 }
 void Wrote(int index){constructionWrites.Add(Player90ec8Facts.Writes[profile][index]);At(New_Player90ec8Point.Construction,index+1);}
 void At(New_Player90ec8Point point,int index)=>Fault?.Invoke(this,point,index);
 internal void EnsureLive(){if(stage!=New_Player90ec8Stage.Live)throw new ObjectDisposedException(nameof(Recovered_Player90ec8Member));}
 public Recovered_Player90ec8View BorrowView(){EnsureLive();return new(this);}
 static Recovered_Player90ec8Byte Scalar(ulong value,int index)=>new(Recovered_Player90ec8ByteKind.Scalar,unchecked((byte)(value>>(8*index))),null,null);
 public Recovered_Player90ec8Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));if(offset>=RepresentedExtent)return default;
  if(profile==0)
  {
   if(offset<240)return (knownSegments&(offset<160?1:2))!=0?Scalar(raw![offset],0):default;
   return countKnown?Scalar(unchecked((uint)countAtF0),offset-240):default;
  }
  if(profile==1)
  {
   if(offset<8)return vptr is { } address?new(Recovered_Player90ec8ByteKind.SymbolicVtable,null,address,"_ZTV11KAntiBotMan+16"):default;
   return word08Known?Scalar(word08,offset-8):default;
  }
  if(offset<40)return default;
  return offset<48?(word28Known?Scalar(word28,offset-40):default):(word30Known?Scalar(word30,offset-48):default);
 }
 public Recovered_Player90ec8Byte[] CopyByteObservations(){EnsureLive();return Enumerable.Range(0,RepresentedExtent).Select(ObserveRelativeByte).ToArray();}
 void CleanupWrote(int index){cleanupWrites.Add(Player90ec8Facts.CleanupWrites[profile][index]);At(New_Player90ec8Point.CleanupWrite,index);}
 public void Dispose()=>Cleanup();
 void Cleanup()
 {
  if(stage==New_Player90ec8Stage.Disposed)return;
  stage=New_Player90ec8Stage.CleanupIncomplete;attempts++;cleanupReads.Clear();cleanupWrites.Clear();
  if(profile==0&&countKnown&&raw is not null)
  {
   Array.Clear(raw,0,160);knownSegments|=1;CleanupWrote(0);
   int count=countAtF0;cleanupReads.Add(new(0x92dca1,240,4,count));At(New_Player90ec8Point.CleanupRead,0);
   // Source signed count>0 enters an unclosed pointer/free loop. The additional NEW fresh
   // scope also rejects negative counts (which the native signed comparison would skip).
   // The already executed original160-byte clear is retained on either refusal.
   if(count!=0)throw new InvalidOperationException("NEW fresh-zero-count cleanup only; actual owner retained after source clear");
   countAtF0=0;countKnown=true;CleanupWrote(1);
  }
  else if(profile==1&&vptr.HasValue)
  {
   vptr=0x1c20d50;CleanupWrote(0);word08=0;word08Known=true;CleanupWrote(1);
   // The original literal-zero branch skips delete[]. No check/detection method is supplied.
  }
  // Complete93c32e has no object effects. Incomplete source construction before count
  // becomes known gets NEW-only disposal, never a guessed read of CLR's default count.
  At(New_Player90ec8Point.BeforeDrop,0);int cleared=0,dropped=0;
  if(raw is not null){Array.Clear(raw);cleared=raw.Length;raw=null;dropped++;}
  vptr=null;word08=word28=word30=0;knownSegments=0;countKnown=word08Known=word28Known=word30Known=false;
  cleanup=new(cleanupReads.Count,cleanupWrites.Count,cleared,dropped,constructionFailed);
  stage=New_Player90ec8Stage.Disposed;Fault=null;
 }
 internal static Recovered_Player90ec8Member New_TestConstruct(int profile,Action<Recovered_Player90ec8Member,New_Player90ec8Point,int> fault)
 {if(profile<0||profile>2)throw new ArgumentOutOfRangeException(nameof(profile));return Construct(profile,fault);}
}
internal enum New_Player90ec8Point { Construction, Allocation, BeforePublication, CleanupRead, CleanupWrite, BeforeDrop }
