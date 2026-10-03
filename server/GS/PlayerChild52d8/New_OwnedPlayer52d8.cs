using System.Buffers.Binary;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerChild52d8.Tests")]
namespace Jianxia2.Server.GS.Adaptations;

/// <summary>NEW owned 320-byte resource. Physical CLR initialization and source
/// knownness differ: only the monotonically written DWORD prefix is source-known.</summary>
public sealed class New_Player52d8Backing
{
 private byte[]? bytes;
 private int writtenDwords;
 private bool cleared,dropped;
 internal New_Player52d8Backing(){bytes=new byte[New_Player52d8Profile.SourceRequestedByteCount];}
 public bool NewIsReleased=>dropped;
 public int NewPhysicalByteLength {get{EnsureLive();return bytes!.Length;}}
 public int SourceKnownByteCount {get{EnsureLive();return writtenDwords*4;}}
 private void EnsureLive(){if(dropped)throw new ObjectDisposedException(nameof(New_Player52d8Backing));}
 internal void WriteNextDword(int offset,int value)
 {
  EnsureLive();if(offset!=writtenDwords*4||offset<0||offset>316)throw new InvalidOperationException("NEW source-order and bounds guard.");
  BinaryPrimitives.WriteInt32LittleEndian(bytes!.AsSpan(offset,4),value);writtenDwords++;
 }
 public byte? ObserveSourceByte(int offset)
 {EnsureLive();if(offset<0||offset>=320)throw new ArgumentOutOfRangeException(nameof(offset));return offset<writtenDwords*4?bytes![offset]:null;}
 public byte[] CopyBytes()
 {EnsureLive();if(writtenDwords!=80)throw new InvalidOperationException("Backing has not completed source initialization.");return (byte[])bytes!.Clone();}
 public (int First,int Second) GetRecord(int index)
 {EnsureLive();if(index<0||index>=40)throw new ArgumentOutOfRangeException(nameof(index));if(writtenDwords<(index+1)*2)throw new InvalidOperationException("Record is source-unknown.");return (BinaryPrimitives.ReadInt32LittleEndian(bytes!.AsSpan(index*8,4)),BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(index*8+4,4)));}
 internal bool Complete=>!dropped&&!cleared&&bytes?.Length==320&&writtenDwords==80;
 internal void ClearOwnedBytes(){EnsureLive();Array.Clear(bytes!);cleared=true;}
 internal void DropOwnedBytes(){EnsureLive();if(!cleared)throw new InvalidOperationException("NEW clear-before-drop guard.");bytes=null;dropped=true;}
 internal byte[] New_TestPhysicalAlias()=>bytes!;
}

/// <summary>Explicit NEW managed backing adapter for source 868254's successful
/// allocation branch. It never calls native malloc/free or returns an empty object
/// after a CLR allocation failure. Source malloc-null remains a separate static profile.</summary>
public sealed class New_OwnedPlayer52d8 : IDisposable
{
 private New_Player52d8Backing? backing,pendingBacking;
 private object? at00;
 private int capacity,count;
 private New_Player52d8Origin rootOrigin,pointerOrigin,capacityOrigin,countOrigin;
 private bool disposed,constructed;
 private int releaseOrder;
 private New_Player52d8ReleaseSummary release;
 private New_OwnedPlayer52d8(){}
 public bool NewIsDisposed=>disposed;
 private void EnsureLive(){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPlayer52d8));}
 public New_Player52d8Backing BackingAt08 {get{EnsureLive();return backing!;}}
 public int CapacityAt10 {get{EnsureLive();return capacity;}}
 public int CountAt14 {get{EnsureLive();return count;}}
 /// <summary>Immutable current header facts, also available after NEW disposal.
 /// No unknown field is converted to CLR zero. A released snapshot has no resource handle.</summary>
 public New_Player52d8Header CopyCurrentHeader()=>new(rootOrigin!=New_Player52d8Origin.Unwritten,at00,rootOrigin,pointerOrigin!=New_Player52d8Origin.Unwritten,backing,pointerOrigin,capacityOrigin==New_Player52d8Origin.Unwritten?null:capacity,capacityOrigin,countOrigin==New_Player52d8Origin.Unwritten?null:count,countOrigin,disposed);
 public New_Player52d8ReleaseSummary CopyNewReleaseSummary()=>release;
 public static New_OwnedPlayer52d8 New_ConstructWithManagedBacking()=>Construct(null);
 private static New_OwnedPlayer52d8 Construct(New_Player52d8Faults? faults)
 {
  var s=new New_OwnedPlayer52d8();
  try
  {
   faults?.Capture(0,s);
   // 4a27ac at root+8, explicit source stores in original order.
   s.backing=null;s.pointerOrigin=New_Player52d8Origin.HeaderPointer4a27b8;faults?.Record(0x4a27b8);
   s.capacity=0;s.capacityOrigin=New_Player52d8Origin.HeaderCapacity4a27c3;faults?.Record(0x4a27c3);
   s.count=0;s.countOrigin=New_Player52d8Origin.HeaderCount4a27ce;faults?.Record(0x4a27ce);
   faults?.Capture(1,s);
   // Source f60f78 first sees the constructor-proved null pointer and has no stores.
   // Source then calls native malloc(320). This line is an explicit NEW replacement.
   s.pendingBacking=new New_Player52d8Backing();faults?.Record(-1);faults?.ObservePhysical(s.pendingBacking);faults?.Capture(2,s);
   s.backing=s.pendingBacking;s.pendingBacking=null;s.pointerOrigin=New_Player52d8Origin.BackingPointerF61012WithNewAllocation;faults?.Record(0xf61012);faults?.Capture(3,s);
   s.capacity=40;s.capacityOrigin=New_Player52d8Origin.CapacityF61028;faults?.Record(0xf61028);faults?.Capture(4,s);
   for(int i=0;i<40;i++)
   {
    s.backing.WriteNextDword(i*8,i);faults?.Record(0xf6104c);faults?.Capture(5+i*2,s);
    s.backing.WriteNextDword(i*8+4,i);faults?.Record(0xf61066);faults?.Capture(6+i*2,s);
   }
   faults?.Capture(85,s);
   // The root null write occurs only after the helper completes, even though CLR
   // happened to physically initialize this reference to null when allocating s.
   s.at00=null;s.rootOrigin=New_Player52d8Origin.RootPointer868274;faults?.Record(0x868274);faults?.Capture(86,s);
   s.constructed=true;return s;
  }
  catch {s.NewFailureCleanup(faults);throw;}
 }
 public New_Player52d8Byte ObserveRelativeByte(int offset)
 {
  EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
  if(offset<8)return rootOrigin==New_Player52d8Origin.Unwritten?default:new(New_Player52d8ByteKind.Scalar,0,null);
  if(offset<16)return pointerOrigin==New_Player52d8Origin.Unwritten?default:backing is null?new(New_Player52d8ByteKind.Scalar,0,null):new(New_Player52d8ByteKind.NewManagedBackingIdentity,null,backing);
  if(offset<20)return capacityOrigin==New_Player52d8Origin.Unwritten?default:new(New_Player52d8ByteKind.Scalar,unchecked((byte)((uint)capacity>>((offset-16)*8))),null);
  if(offset<24)return countOrigin==New_Player52d8Origin.Unwritten?default:new(New_Player52d8ByteKind.Scalar,unchecked((byte)((uint)count>>((offset-20)*8))),null);
  return default;
 }
 public New_Player52d8Byte[] CopyObjectObservations(){EnsureLive();return Enumerable.Range(0,24).Select(ObserveRelativeByte).ToArray();}
 public New_Player52d8SourceWrite[] CopySourceConstructionWrites()=>constructed?Player52d8SourceFacts.ConstructionWrites():[];
 public New_Player52d8SourceCall[] CopySourceConstructionCalls()=>constructed?Player52d8SourceFacts.ConstructionCalls():[];
 public New_Player52d8SourceWrite[] CopySourceCleanupWrites()=>constructed&&disposed?Player52d8SourceFacts.CleanupWrites():[];
 public void Dispose()
 {
  if(disposed)return;
  if(!constructed||pendingBacking is not null||backing is null||!backing.Complete||capacity!=40||count!=0||rootOrigin!=New_Player52d8Origin.RootPointer868274||pointerOrigin!=New_Player52d8Origin.BackingPointerF61012WithNewAllocation)
   throw new InvalidOperationException("NEW complete-owned-profile guard before release.");
  // Native f60f9a free is NOT executed. NEW clear/drop occurs before the local
  // source field clearing sequence and is recorded separately.
  backing.ClearOwnedBytes();release=release with{NewBackingCleared=true,ClearOrder=++releaseOrder};
  backing.DropOwnedBytes();release=release with{NewBackingDropped=true,DropOrder=++releaseOrder};
  backing=null;pointerOrigin=New_Player52d8Origin.ReleasePointerF60fa3AfterNewDrop;release=release with{SourcePointerCleared=true,PointerOrder=++releaseOrder};
  capacity=0;capacityOrigin=New_Player52d8Origin.ReleaseCapacityF60fae;release=release with{SourceCapacityCleared=true,CapacityOrder=++releaseOrder};
  count=0;countOrigin=New_Player52d8Origin.ReleaseCountF60fb9;release=release with{SourceCountCleared=true,CountOrder=++releaseOrder};
  disposed=true;
 }
 private void NewFailureCleanup(New_Player52d8Faults? faults)
 {
  // NEW exceptional ownership policy, not native malloc-null or recovered EH.
  var resource=backing??pendingBacking;
  if(resource is not null)
  {
   resource.ClearOwnedBytes();release=release with{NewBackingCleared=true,ClearOrder=++releaseOrder};faults?.Record(-2);
   resource.DropOwnedBytes();release=release with{NewBackingDropped=true,DropOrder=++releaseOrder};faults?.Record(-3);
  }
  backing=null;pendingBacking=null;disposed=true;
  // No native source-origin field clearing is claimed on this NEW failure route.
  faults?.FailureFinished(release);
 }
 internal static New_OwnedPlayer52d8 New_TestConstruct(New_Player52d8Faults f)=>Construct(f);
 internal New_Player52d8Backing? New_TestCurrentResource=>backing??pendingBacking;
}
internal sealed class New_Player52d8InjectedFailure : Exception{}
/// <summary>Sealed deterministic test recorder only; no arbitrary callback or allocator injection.</summary>
internal sealed class New_Player52d8Faults
{
 internal int Point {get;init;}=-1;
 internal bool SimulateClrAllocationException {get;init;}
 private readonly int[] events=new int[96];private int eventCount;
 internal New_Player52d8Header HeaderAtFailure {get;private set;}
 internal int KnownBackingBytesAtFailure {get;private set;}
 internal byte?[]? SourceBytesAtFailure {get;private set;}
 internal byte[]? PhysicalAlias {get;private set;}
 internal New_Player52d8ReleaseSummary Release {get;private set;}
 internal void Record(int site){events[eventCount++]=site;}
 internal void ObservePhysical(New_Player52d8Backing resource){PhysicalAlias=resource.New_TestPhysicalAlias();}
 internal void Capture(int point,New_OwnedPlayer52d8 owner)
 {
  if(point!=Point)return;
  HeaderAtFailure=owner.CopyCurrentHeader();var resource=owner.New_TestCurrentResource;
  KnownBackingBytesAtFailure=resource?.SourceKnownByteCount??0;
  if(resource is not null)SourceBytesAtFailure=Enumerable.Range(0,320).Select(resource.ObserveSourceByte).ToArray();
  if(SimulateClrAllocationException)throw new OutOfMemoryException("Deterministic NEW test exception; not native malloc-null.");
  throw new New_Player52d8InjectedFailure();
 }
 internal void FailureFinished(New_Player52d8ReleaseSummary value){Release=value;}
 internal int[] CopyEvents()=>events[..eventCount];
}
