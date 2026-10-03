namespace Jianxia2.Server.GS.Adaptations;

public static class New_Player52d8Profile
{
 public const string Id="NEW_MANAGED_PLAYER_52D8_40_RECORDS_V1";
 public const int SourcePlayerOffset=0x52d8,SourcePlayerCall=0x4d9116,SourceConstructor=0x868254,SourceCleanup=0x86827e;
 public const int SourceAllocateCall=0xf61006,SourceAllocateTarget=0x1354b00,SourceReleaseCall=0xf60f9a,SourceReleaseTarget=0x13543c0;
 public const int SourceRequestedRecordCount=40,SourceRequestedByteCount=320,RepresentedObjectExtent=24;
 public const bool NativeAllocatorBodyRecovered=false,NativeAllocatorHooksRecovered=false,NativeExceptionRoutingRecovered=false,NativeLayoutEquivalent=false;
 public const bool OriginalMallocNullContinuesConstruction=true,OriginalHelperBooleanIgnored=true;
 public static int? NativeObjectSize=>null;
 public static int? NativeAllocatorUsableByteCount=>null;
 public const string NewFailurePolicy="Throw, clear/drop any owned NEW backing, publish no root; not the source malloc-null result.";
}
public enum New_Player52d8ByteKind { Unknown, Scalar, NewManagedBackingIdentity }
public readonly record struct New_Player52d8Byte(New_Player52d8ByteKind Kind,byte? RawValue,New_Player52d8Backing? Backing);
public enum New_Player52d8Origin { Unwritten, HeaderPointer4a27b8, HeaderCapacity4a27c3, HeaderCount4a27ce, BackingPointerF61012WithNewAllocation, CapacityF61028, RootPointer868274, ReleasePointerF60fa3AfterNewDrop, ReleaseCapacityF60fae, ReleaseCountF60fb9 }
public readonly record struct New_Player52d8Header(bool RootPointerKnown,object? RootPointer,New_Player52d8Origin RootOrigin,bool BackingPointerKnown,New_Player52d8Backing? Backing,New_Player52d8Origin BackingOrigin,int? Capacity,New_Player52d8Origin CapacityOrigin,int? Count,New_Player52d8Origin CountOrigin,bool NewDisposed);
public readonly record struct New_Player52d8SourceWrite(int Site,string Domain,int Offset,int Width,string Kind,long Value);
public readonly record struct New_Player52d8SourceCall(int Site,int Target,int ThisOffset);
public readonly record struct New_Player52d8ReleaseSummary(bool NewBackingCleared,bool NewBackingDropped,bool SourcePointerCleared,bool SourceCapacityCleared,bool SourceCountCleared,int ClearOrder,int DropOrder,int PointerOrder,int CapacityOrder,int CountOrder);
