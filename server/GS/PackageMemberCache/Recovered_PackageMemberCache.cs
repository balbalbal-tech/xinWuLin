using System.Runtime.CompilerServices;
using Jianxia2.GS;
[assembly: InternalsVisibleTo("GsFoundation.PackageMemberCache.Tests")]
namespace Jianxia2.Server.GS.PackageMemberCache;

public sealed record New_PackageCacheLimits(int MaxMemberBytes=8*1024*1024,long MaxOwnedAndPendingBytes=64L*1024*1024);
public sealed class New_PackageCacheRefusal : Exception
{
 public string Boundary{get;}
 internal New_PackageCacheRefusal(string boundary,string text,Exception? inner=null):base(text,inner){Boundary=boundary;}
}
public readonly record struct Recovered_PackageMemberObservation(uint Id,short Hint,short PackageIndex,int DirectoryIndex,int Cursor,uint Length,bool Released);
public readonly record struct Recovered_PackageCacheSlotObservation(int Slot,bool DataReferencePresent,bool BackingAccessible,uint Id,uint Length,int PackageIndex,int DirectoryIndex,uint Usage,uint FragmentCount,bool FragmentTableReferencePresent);
public readonly record struct Recovered_PackageCacheObservation(int Count,int InitializeFlag,long LiveBackingBytes,long PeakBackingBytes,long DecodeAttempts,int SourceClearPasses,bool TerminalFailure,bool Disposed,string LastBoundary);

/// <summary>Actual metadata selected from this owner's archives/cache. Public callers cannot forge a handle.
/// Its disposal ends this managed handle only; source KPackFile Release is outside this component.</summary>
public sealed class Recovered_CachedPackageMember : IDisposable
{
 internal readonly New_OwnedPackageMemberCache Owner;
 internal uint Id,Length;internal short Hint,PackageIndex;internal int DirectoryIndex,Cursor;internal bool Released;
 internal Recovered_CachedPackageMember(New_OwnedPackageMemberCache owner,uint id,short hint,short package,int directory,uint length)
 {Owner=owner;Id=id;Hint=hint;PackageIndex=package;DirectoryIndex=directory;Length=length;Cursor=0;}
 public Recovered_PackageMemberObservation Observe()=>Owner.ObserveMember(this);
 public void Dispose()=>Owner.ReleaseMember(this);
}
/// <summary>Guarded borrow of a cache slot generation; never holds a backing-array reference.</summary>
public sealed class Recovered_PackageCacheView
{
 readonly New_OwnedPackageMemberCache owner;readonly int index;readonly long generation;
 internal Recovered_PackageCacheView(New_OwnedPackageMemberCache owner,int index,long generation){this.owner=owner;this.index=index;this.generation=generation;}
 public byte[] CopyBytes()=>owner.CopyView(index,generation);
}
internal sealed class PackageCacheBacking
{
 internal byte[]? Bytes;
 internal PackageCacheBacking(byte[] bytes){Bytes=bytes;}
}
internal sealed class PackageCacheSlot
{
 internal PackageCacheBacking? Data,FragmentTable;
 internal uint Id,Length,Usage,FragmentCount;
 internal int PackageIndex,DirectoryIndex;
 internal long Generation; // NEW borrowed-view lifetime; not a source field.
 // FragmentTable remains an actual typed field; the supported producer writes null.
}

/// <summary>Instance-owned ten-item specialization of the source package member cache.
/// Actual owned decoded buffers survive member-handle disposal. No VFS/open/Player readiness is implied.
/// NEW managed monitor and bounded allocation replace original globals/pthread/provider behavior.</summary>
public sealed class New_OwnedPackageMemberCache : IDisposable
{
 object? gate;Recovered_KapkArchive[]? archives;
 readonly PackageCacheSlot[] slots;
 readonly New_PackageCacheLimits limits;
 int count,initializeFlag,clearPasses;long liveBytes,peakBytes,decodeAttempts;
 bool terminal,disposed;string boundary="zero-filled backing";
 PackageCacheBacking? pending;
 internal Action<string,New_OwnedPackageMemberCache,Recovered_CachedPackageMember?>? Fault;
 private New_OwnedPackageMemberCache(Recovered_KapkArchive[] archives,New_PackageCacheLimits limits)
 {
  this.archives=archives;this.limits=limits;
  // Actual new owned state starts with the proved PT_LOAD zero-fill values, including package index0.
  slots=Enumerable.Range(0,10).Select(_=>new PackageCacheSlot()).ToArray();count=0;initializeFlag=0;
  // f81a64 initializes only the mutex and then stores1. It does not clear the slots again.
  gate=new object();initializeFlag=1;boundary="initialized NEW monitor; source flag store executed";
 }
 public static New_OwnedPackageMemberCache New_Construct(IEnumerable<Recovered_KapkArchive> archives,New_PackageCacheLimits? limits=null)
 {
  ArgumentNullException.ThrowIfNull(archives);limits??=new();
  if(limits.MaxMemberBytes is <0 or >8*1024*1024||limits.MaxOwnedAndPendingBytes is <0 or >64L*1024*1024)throw new ArgumentOutOfRangeException(nameof(limits));
  var list=new List<Recovered_KapkArchive>();foreach(var a in archives){if(a is null||list.Count>=32)throw new ArgumentException("NEW at most32 actual archives");list.Add(a);}
  return new(list.ToArray(),limits);
 }
 object Gate=>gate??throw new ObjectDisposedException(nameof(New_OwnedPackageMemberCache));
 void Live(){if(disposed)throw new ObjectDisposedException(nameof(New_OwnedPackageMemberCache));if(terminal)throw new InvalidOperationException("NEW terminal partial cache mutation; only observation/disposal remains");}
 void Member(Recovered_CachedPackageMember m){ArgumentNullException.ThrowIfNull(m);Live();if(!ReferenceEquals(m.Owner,this))throw new ArgumentException("NEW foreign cache member");if(m.Released)throw new ObjectDisposedException(nameof(Recovered_CachedPackageMember));}
 void At(string point,Recovered_CachedPackageMember? m=null){boundary=point;Fault?.Invoke(point,this,m);}
 public Recovered_PackageCacheObservation Observe()=>new(count,initializeFlag,liveBytes,peakBytes,decodeAttempts,clearPasses,terminal,disposed,boundary);
 public Recovered_PackageCacheSlotObservation ObserveSlot(int index)
 {if(index is <0 or >=10)throw new ArgumentOutOfRangeException(nameof(index));var s=slots[index];return new(index,s.Data is not null,s.Data?.Bytes is not null,s.Id,s.Length,s.PackageIndex,s.DirectoryIndex,s.Usage,s.FragmentCount,s.FragmentTable is not null);}
 internal PackageCacheSlot[] SlotsForTest=>slots;
 internal PackageCacheBacking? PendingForTest=>pending;
 internal Recovered_KapkArchive[]? ArchivesForTest=>archives;
 internal int Find(uint id,int hint)
 {
  if(hint>=0&&hint<count&&slots[hint].Id==id){slots[hint].Usage=uint.MaxValue;At("hint-hit-usage");return hint;}
  for(int i=0;i<count;i++)if(slots[i].Id==id){slots[i].Usage=uint.MaxValue;At("linear-hit-usage");return i;}
  return -1;
 }
 /// <summary>Proved per-package metadata lookup, not f55a87 whole-file source selection.
 /// Cache matching is intentionally ID-only, so a warm hit may select another actual package.</summary>
 public Recovered_CachedPackageMember? Recovered_FindMemberAtF82938(int packageIndex,uint id)
 {
  lock(Gate)
  {
   Live();if(packageIndex<0||packageIndex>=archives!.Length)throw new ArgumentOutOfRangeException(nameof(packageIndex));if(id==0)return null;
   int hint=Find(id,-1);At("metadata-lookup");
   if(hint>=0){var s=slots[hint];return new(this,id,checked((short)hint),checked((short)s.PackageIndex),s.DirectoryIndex,s.Length);}
   var archive=archives[packageIndex];if(!archive.TryFind(id,out var entry))return null;
   // Directory IDs are unique in the unchanged strict parser; IndexOf obtains the real stored ordinal.
   int directory=archive.Entries.IndexOf(entry);
   return new(this,id,-1,checked((short)packageIndex),directory,entry.DecodedSize);
  }
 }
 public Recovered_PackageMemberObservation ObserveMember(Recovered_CachedPackageMember m)
 {lock(Gate){ArgumentNullException.ThrowIfNull(m);if(disposed||m.Released)throw new ObjectDisposedException(nameof(Recovered_CachedPackageMember));if(!ReferenceEquals(m.Owner,this))throw new ArgumentException("NEW foreign cache member");return new(m.Id,m.Hint,m.PackageIndex,m.DirectoryIndex,m.Cursor,m.Length,m.Released);}}
 internal void ReleaseMember(Recovered_CachedPackageMember m)
 {
  if(!ReferenceEquals(m.Owner,this))throw new ArgumentException("NEW foreign member");
  // This handle owns no decoded backing. Cache replacement/disposal remain the actual freeing operations.
  m.Released=true;
 }
 public Recovered_PackageCacheView BorrowSlot(int index)
 {lock(Gate){Live();if(index<0||index>=count||slots[index].Data?.Bytes is null)throw new ArgumentOutOfRangeException(nameof(index));return new(this,index,slots[index].Generation);}}
 internal byte[] CopyView(int index,long generation)
 {lock(Gate){Live();var s=slots[index];if(s.Generation!=generation||s.Data?.Bytes is null)throw new ObjectDisposedException(nameof(Recovered_PackageCacheView));return (byte[])s.Data.Bytes.Clone();}}
 void Drop(PackageCacheBacking b)
 {if(b.Bytes is not null){liveBytes-=b.Bytes.Length;Array.Clear(b.Bytes);b.Bytes=null;}}
 internal void ClearSlot(int i)
 {
  clearPasses++;var s=slots[i];
  if(s.Data is not null){At("before-data-free");Drop(s.Data);At("after-data-free");s.Data=null;s.Generation++;At("after-data-null");}
  if(s.FragmentTable is not null){At("before-fragment-table-free");Drop(s.FragmentTable);At("after-fragment-table-free");s.FragmentTable=null;At("after-fragment-table-null");}
  // This branch is empty for every supported nonfragment producer, but the field is actual state.
  s.Id=0;At("clear-id");s.Length=0;At("clear-length");s.Usage=0;At("clear-usage");s.PackageIndex=-1;At("clear-package");s.FragmentCount=0;At("clear-fragment-count");
  // DirectoryIndex at+0x14 is deliberately retained by f8217e.
 }
 int Insert(Recovered_CachedPackageMember member,Recovered_KapkEntry entry)
 {
  int selected;
  if(count<10){selected=count;count++;At("count-increment",member);}
  else
  {
   selected=0;if(slots[0].Usage!=0)slots[0].Usage--;At("decay-0",member);
   for(int i=1;i<10;i++){if(slots[i].Usage!=0)slots[i].Usage--;At("decay-next",member);if(slots[i].Usage<slots[selected].Usage)selected=i;}
   At("victim-selected",member);ClearSlot(selected);
  }
  var s=slots[selected];s.Data=pending;pending=null;s.Generation++;At("publish-data",member);
  s.Id=entry.FileId;At("publish-id",member);s.Length=entry.DecodedSize;At("publish-length",member);
  s.PackageIndex=member.PackageIndex;At("publish-package",member);s.DirectoryIndex=member.DirectoryIndex;At("publish-directory",member);
  s.Usage=uint.MaxValue;At("publish-usage",member);s.FragmentCount=0;At("publish-fragment-count",member);s.FragmentTable=null;At("publish-null-fragment-table",member);
  return selected;
 }
 void DecodePending(Recovered_KapkArchive archive,Recovered_KapkEntry entry,Recovered_CachedPackageMember member)
 {
  if(entry.DecodedSize>limits.MaxMemberBytes||entry.DecodedSize>limits.MaxOwnedAndPendingBytes-liveBytes)
   throw new New_PackageCacheRefusal("NEW decode allocation budget","Pending allocation is checked while old cache backing is still held");
  At("before-decode",member);decodeAttempts++;
  byte[] bytes;
  try{bytes=archive.Extract(entry);}
  catch(Recovered_KapkException e){throw new New_PackageCacheRefusal("NEW strict decoder refusal",e.Message,e);}
  try{pending=new(bytes);}catch{Array.Clear(bytes);throw;}
  liveBytes+=bytes.Length;peakBytes=Math.Max(peakBytes,liveBytes);At("decoded-pending",member);
 }
 /// <summary>Bounded nonfragment f831b0 read. Destination capacity is a NEW precondition.
 /// Only the final copy writes it; unread tail bytes are untouched. NEW decoder refusal is an exception.</summary>
 public int Recovered_ReadAtF831b0(Recovered_CachedPackageMember member,Span<byte> destination,int requested)
 {
  lock(Gate)
  {
   Member(member);if(requested<0||requested>limits.MaxMemberBytes||destination.Length<requested)throw new ArgumentOutOfRangeException(nameof(requested));
   if(member.Length>limits.MaxMemberBytes)throw new New_PackageCacheRefusal("NEW member domain","Declared length exceeds bounded nonfragment profile");
   // Domain refusal before entering unsupported fragmented allocation/cache-table behavior.
   if(member.PackageIndex>=0&&member.PackageIndex<archives!.Length&&member.DirectoryIndex>=0&&member.DirectoryIndex<archives[member.PackageIndex].Entries.Count
      &&archives[member.PackageIndex].Entries[member.DirectoryIndex].Method==Recovered_KapkArchive.FragmentedMethod)
    throw new New_PackageCacheRefusal("NEW fragmented member unsupported","f838ca is outside this specialization");
   bool inserting=false;
   try
   {
    if(member.Id==0||member.PackageIndex<0||member.PackageIndex>=archives!.Length)return 0; // f5ed22/direct read guards.
    member.Hint=checked((short)Find(member.Id,member.Hint));At("read-hint-written",member);
    if(member.Hint<0)
    {
     var archive=archives[member.PackageIndex];
     if(member.DirectoryIndex>=0&&member.DirectoryIndex<archive.Entries.Count&&archive.Entries[member.DirectoryIndex].FileId==member.Id)
     {
      var entry=archive.Entries[member.DirectoryIndex];DecodePending(archive,entry,member);
      inserting=true;int inserted=Insert(member,entry);member.Hint=checked((short)inserted);inserting=false;At("insert-hint-written",member);
     }
    }
    if(member.Hint<0)return 0;
    var slot=slots[member.Hint];if(slot.PackageIndex!=member.PackageIndex||slot.DirectoryIndex!=member.DirectoryIndex||slot.Length!=member.Length)return 0;
    if(member.Cursor<0){member.Cursor=0;At("negative-cursor-zero",member);}
    if((uint)member.Cursor>=member.Length){member.Cursor=checked((int)member.Length);At("eof-cursor-length",member);return 0;}
    int length=Math.Min(requested,checked((int)member.Length-member.Cursor));
    if(slot.Data?.Bytes is null)throw new InvalidOperationException("NEW inaccessible owned cache backing");
    At("before-target-copy",member);slot.Data.Bytes.AsSpan(member.Cursor,length).CopyTo(destination);At("after-target-copy",member);
    member.Cursor=checked(member.Cursor+length);At("after-cursor-store",member);return length;
   }
   catch
   {
    if(pending is not null){Drop(pending);pending=null;}
    if(inserting)terminal=true; // Actual partial source publication retained; no invented rollback/success.
    throw;
   }
  }
 }
 public void Dispose()
 {
  if(disposed)return;var sync=gate!;
  lock(sync)
  {
   if(disposed)return;Exception? error=null;
   if(!terminal)
   {
    try
    {
     for(int i=0;i<count;i++)ClearSlot(i);
     count=0;At("shutdown-count-zero");initializeFlag=0;At("shutdown-flag-zero");
    }
    catch(Exception e){terminal=true;error=e;}
   }
   // NEW emergency lifetime adapter drains remaining actual backing after interrupted source cleanup.
   foreach(var s in slots){if(s.Data is not null)Drop(s.Data);s.Data=null;if(s.FragmentTable is not null)Drop(s.FragmentTable);s.FragmentTable=null;s.Generation++;}
   if(pending is not null){Drop(pending);pending=null;}
   archives=null;disposed=true;gate=null;
   if(error is not null)throw error;
  }
 }
}
