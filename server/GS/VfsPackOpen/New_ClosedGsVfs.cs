using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.PackageMemberCache;
[assembly: InternalsVisibleTo("GsFoundation.VfsPackOpen.Tests")]
[assembly: InternalsVisibleTo("Recovered.GsIniFileLoad")]
[assembly: InternalsVisibleTo("GsFoundation.IniFileLoad.Tests")]
namespace Jianxia2.Server.GS.VfsPackOpen;

public sealed record New_VfsLimits(int MaximumLooseFiles=1024,int MaximumLooseBytes=8*1024*1024,long MaximumNamespaceBytes=64L*1024*1024,int MaximumActiveFiles=1024);
/// <summary>Actual supplied content for a NEW closed namespace. There is no CanOpen/Missing token.</summary>
public sealed record New_LooseNamespaceFile(ReadOnlyMemory<byte> Path,ReadOnlyMemory<byte> Content,string SourceId);
public sealed class New_VfsRefusal : Exception
{
 public string Boundary {get;}
 internal New_VfsRefusal(string boundary,string message):base(message){Boundary=boundary;}
}
public readonly record struct Recovered_StreamFileObservation(bool IsPackage,long Generation,bool Open,bool Retired,string TypeObservation,uint? Id,short? Hint,short? PackageIndex,int? DirectoryIndex,int Cursor,uint Length,uint? UnwrittenAt1c,bool LocalBufferPresent,bool LooseHandlePresent,int ClosePasses);
public readonly record struct New_VfsObservation(int ActiveFiles,int HeldBodies,int OpenLooseHandles,long NamespaceBytes,int PackageRecycleMode,int LooseRecycleMode,bool Terminal,bool Disposed,string LastBoundary);
internal sealed class VfsOwnedEntry
{
 internal byte[]? Bytes;internal readonly string SourceId;
 internal VfsOwnedEntry(byte[] bytes,string sourceId){Bytes=bytes;SourceId=sourceId;}
}
internal sealed class VfsLooseHandle
{
 internal VfsOwnedEntry? Entry;internal int Position;
 internal VfsLooseHandle(VfsOwnedEntry entry){Entry=entry;}
 internal void Drop(){Entry=null;}
}
internal sealed class VfsStreamBody
{
 internal readonly bool Package;
 internal readonly Recovered_CachedPackageMember? Descriptor;
 internal byte[]? LocalBuffer; // actual +20 package / +10 loose field, null throughout this profile
 internal VfsLooseHandle? Handle;
 internal uint LooseLength;internal uint? PaddingAt1c; // neither constructor writes +1c
 internal long Generation;internal bool Open,Retired;internal int ClosePasses;
 internal string TypeObservation="IFile";
 internal VfsStreamBody(bool package,New_OwnedPackageMemberCache cache)
 {
  Package=package;
  if(package){Descriptor=cache.New_CreateClosedDescriptor();TypeObservation="KPackFile";LocalBuffer=null;}
  else{TypeObservation="KAloneFile";Handle=null;LocalBuffer=null;LooseLength=0;}
 }
 internal Recovered_StreamFileObservation Observe()
 {
  var d=Descriptor;
  return new(Package,Generation,Open,Retired,TypeObservation,d?.Id,d?.Hint,d?.PackageIndex,d?.DirectoryIndex,d?.Cursor??Handle?.Position??0,d?.Length??LooseLength,PaddingAt1c,LocalBuffer is not null,Handle is not null,ClosePasses);
 }
}
/// <summary>Generation-guarded view. Holds a body identity, never an array or loose handle.</summary>
public sealed class New_StreamFileView
{
 readonly New_ClosedGsVfs owner;readonly VfsStreamBody body;readonly long generation;
 internal New_StreamFileView(New_ClosedGsVfs owner,VfsStreamBody body,long generation){this.owner=owner;this.body=body;this.generation=generation;}
 public Recovered_StreamFileObservation Observe()=>owner.ObserveLive(body,generation);
}
/// <summary>Normal stream profile. Only successful source selection/move creates a public lease.</summary>
public sealed class Recovered_NormalFileLease : IDisposable
{
 internal readonly New_ClosedGsVfs Owner;internal readonly VfsStreamBody Body;internal readonly long Generation;
 internal bool Released;
 public Recovered_FileOrigin Origin {get;}
 public object ManagedObjectIdentity=>Body;
 public int? AcquiredFromSlot {get;}
 public Recovered_StreamFileObservation AcquiredObservation {get;}
 internal Recovered_NormalFileLease(New_ClosedGsVfs owner,VfsStreamBody body,Recovered_FileOrigin origin,int? slot,Recovered_StreamFileObservation acquired)
 {Owner=owner;Body=body;Generation=body.Generation;Origin=origin;AcquiredFromSlot=slot;AcquiredObservation=acquired;}
 public uint Recovered_GetLength()=>Owner.Length(this);
 public int Recovered_Read(Span<byte> destination,int requested)=>Owner.Read(this,destination,requested);
 public Recovered_StreamFileObservation Observe()=>Owner.ObserveLease(this);
 public New_StreamFileView BorrowView()=>Owner.Borrow(this);
 public void Dispose()=>Owner.Release(this);
}

/// <summary>NEW closed game-virtual namespace plus source-shaped normal KPackFile/KAloneFile bodies.
/// Instance-owned mode1 recyclers and ten-slot cache replace original process globals.
/// Native FILE/pthread/allocator/error/unwind behavior is not executed or imported.</summary>
public sealed class New_ClosedGsVfs : IDisposable
{
 readonly object sync=new();readonly New_VfsLimits limits;
 Recovered_PakMount[]? mounts;readonly Dictionary<string,VfsOwnedEntry> loose=new(StringComparer.Ordinal);
 readonly VfsStreamBody?[] packSlots=new VfsStreamBody?[4],looseSlots=new VfsStreamBody?[4];
 readonly HashSet<VfsStreamBody> held=new();readonly Dictionary<VfsStreamBody,Recovered_NormalFileLease> active=new();
 readonly New_OwnedPackageMemberCache cache;
 long namespaceBytes;int handles,packageRecycleMode,looseRecycleMode;bool terminal,disposed;string boundary="constructed";
 internal Action<string,New_ClosedGsVfs,VfsStreamBody?>? Fault;
 internal VfsStreamBody? LastTemporaryForTest,LastDestinationForTest;
 internal New_OwnedPackageMemberCache CacheForTest=>cache;
 internal VfsStreamBody?[] PackSlotsForTest=>packSlots;
 internal VfsStreamBody?[] LooseSlotsForTest=>looseSlots;
 internal IReadOnlyCollection<VfsOwnedEntry> EntriesForTest=>loose.Values;
 void At(string point,VfsStreamBody? body=null){boundary=point;Fault?.Invoke(point,this,body);}
 void Live(){if(disposed)throw new ObjectDisposedException(nameof(New_ClosedGsVfs));if(terminal)throw new InvalidOperationException("NEW terminal partial VFS operation; only diagnostic observation/disposal remains");}
 static void Label(string value){if(string.IsNullOrWhiteSpace(value)||value.Length>256||value.IndexOf('\0')>=0)throw new ArgumentException("NEW bounded source label required");}
 static byte[] Normalize(ReadOnlySpan<byte> path){Recovered_KapkArchive.ValidateAbsolutePath(path);var b=path.ToArray();for(int i=0;i<b.Length;i++)if(b[i]==92)b[i]=47;return b;}
 private New_ClosedGsVfs(Recovered_PakMount[] mounts,New_VfsLimits limits,New_PackageCacheLimits? cacheLimits)
 {
  this.mounts=mounts;this.limits=limits;cache=New_OwnedPackageMemberCache.New_Construct(mounts.Select(m=>m.Archive),cacheLimits);
  // Source f59dc2/f81752: mode1 and four actual null cells each. No warm pool import.
  packageRecycleMode=1;for(int i=0;i<4;i++)packSlots[i]=null;
  looseRecycleMode=1;for(int i=0;i<4;i++)looseSlots[i]=null;
 }
 public static New_ClosedGsVfs New_Construct(IEnumerable<Recovered_PakMount> successfulMounts,IEnumerable<New_LooseNamespaceFile> files,New_VfsLimits? limits=null,New_PackageCacheLimits? cacheLimits=null)
 {
  ArgumentNullException.ThrowIfNull(successfulMounts);ArgumentNullException.ThrowIfNull(files);limits??=new();
  if(limits.MaximumLooseFiles is <0 or >1024||limits.MaximumLooseBytes is <0 or >8*1024*1024||limits.MaximumNamespaceBytes is <0 or >64L*1024*1024||limits.MaximumActiveFiles is <1 or >1024)throw new ArgumentOutOfRangeException(nameof(limits));
  var list=new List<Recovered_PakMount>();int previous=-1;
  foreach(var m in successfulMounts){if(m is null||m.Archive is null||list.Count>=32||m.ConfigurationKey<=previous||m.ConfigurationKey>=32)throw new ArgumentException("Ascending successful mount keys0..31 required");Label(m.SourceId);list.Add(m);previous=m.ConfigurationKey;}
  var v=new New_ClosedGsVfs(list.ToArray(),limits,cacheLimits);
  try
  {
   foreach(var file in files)
   {
    if(file is null||v.loose.Count>=limits.MaximumLooseFiles)throw new ArgumentException("NEW loose file count bound");Label(file.SourceId);
    string key=Convert.ToHexString(Normalize(file.Path.Span));if(v.loose.ContainsKey(key))throw new ArgumentException("Duplicate normalized namespace path");
    if(file.Content.Length>limits.MaximumLooseBytes||file.Content.Length>limits.MaximumNamespaceBytes-v.namespaceBytes)throw new New_VfsRefusal("namespace allocation","NEW owned namespace byte budget");
    byte[] copy=file.Content.ToArray();VfsOwnedEntry? e=null;
    try{e=new(copy,file.SourceId);v.loose.Add(key,e);v.namespaceBytes+=copy.Length;}catch{Array.Clear(copy);if(e is not null)e.Bytes=null;throw;}
   }
   return v;
  }
  catch{v.EmergencyDispose();throw;}
 }
 public New_VfsObservation Observe(){lock(sync)return new(active.Count,held.Count,handles,namespaceBytes,packageRecycleMode,looseRecycleMode,terminal,disposed,boundary);}
 public Recovered_PackageCacheObservation ObservePackageCache()=>cache.Observe();
 public IReadOnlyList<object?> CopyRecycleIdentities(bool package){lock(sync)return Array.AsReadOnly((package?packSlots:looseSlots).Select(b=>(object?)b).ToArray());}
 VfsStreamBody Construct(bool package)
 {
  var b=new VfsStreamBody(package,cache);held.Add(b);return b;
 }
 void DropHandle(VfsStreamBody b)
 {if(b.Handle is not null){b.Handle.Drop();handles--;b.Handle=null;}}
 void Close(VfsStreamBody b)
 {
  b.ClosePasses++;
  if(b.Package)
  {
   // +20 remains null under the supported normal stream producer.
   if(b.LocalBuffer is not null)throw new InvalidOperationException("Unsupported materialized package body");
   var d=b.Descriptor!;d.Id=0;At("pack-close-id",b);d.PackageIndex=-1;At("pack-close-package",b);d.Cursor=0;At("pack-close-cursor",b);d.Length=0;At("pack-close-length",b);
  }
  else
  {
   b.LooseLength=0;At("loose-close-length",b);
   if(b.LocalBuffer is not null)throw new InvalidOperationException("Unsupported materialized loose body");
   if(b.Handle is not null){b.Handle.Drop();handles--;At("loose-handle-closed",b);b.Handle=null;At("loose-close-handle-null",b);}
  }
  b.Open=false;
 }
 void Destroy(VfsStreamBody b)
 {
  if(b.Retired)return;b.TypeObservation=b.Package?"KPackFile":"KAloneFile";At("destructor-derived-type",b);
  Close(b);b.TypeObservation="IFile";At("destructor-base-type",b);
  b.Retired=true;b.Descriptor?.Dispose();held.Remove(b);At("body-retired",b);
 }
 void EmergencyRetire(VfsStreamBody? b)
 {
  if(b is null||b.Retired)return;
  // NEW physical lifetime cleanup, not invented remaining source stores/type transitions.
  if(b.Handle is not null){if(b.Handle.Entry is not null){b.Handle.Drop();handles--;}b.Handle=null;}
  if(b.LocalBuffer is not null){Array.Clear(b.LocalBuffer);b.LocalBuffer=null;}
  b.Descriptor?.Dispose();b.Retired=true;b.Open=false;held.Remove(b);
  for(int i=0;i<4;i++){if(ReferenceEquals(packSlots[i],b))packSlots[i]=null;if(ReferenceEquals(looseSlots[i],b))looseSlots[i]=null;}
  if(active.Remove(b,out var lease))lease.Released=true;
 }
 // NEW cleanup of a loader-owned unpublished lease after a failed normal Release.
 // Released/retired/current-cache states are accepted; later generations and foreign owners are not.
 internal void New_DrainUnpublishedLease(Recovered_NormalFileLease lease)
 {
  ArgumentNullException.ThrowIfNull(lease);
  lock(sync)
  {
   if(!ReferenceEquals(lease.Owner,this))throw new InvalidOperationException("NEW foreign file cleanup owner");
   var b=lease.Body;
   if(b.Generation!=lease.Generation)throw new ObjectDisposedException("NEW stale file cleanup generation");
   if(active.TryGetValue(b,out var current)&&!ReferenceEquals(current,lease))throw new InvalidOperationException("NEW different active file lease");
   EmergencyRetire(b);
   // Destroy may have marked retired before its diagnostic boundary threw.
   for(int i=0;i<4;i++){if(ReferenceEquals(packSlots[i],b))packSlots[i]=null;if(ReferenceEquals(looseSlots[i],b))looseSlots[i]=null;}
   active.Remove(b);lease.Released=true;
  }
 }
 (VfsStreamBody body,int? slot,Recovered_StreamFileObservation before) Acquire(bool package)
 {
  if((package?packageRecycleMode:looseRecycleMode)!=1)throw new New_VfsRefusal("recycle mode","Only actual mode1 is supported");
  var slots=package?packSlots:looseSlots;VfsStreamBody? b=null;int? at=null;
  for(int i=0;i<4;i++)
  {
   if(slots[i] is null)continue;
   if(slots[i]!.Generation==long.MaxValue)throw new New_VfsRefusal("generation","NEW generation budget before exchange");
   b=Interlocked.Exchange(ref slots[i],null);if(b is not null){at=i;LastDestinationForTest=b;At("acquire-exchange",b);break;}
  }
  if(b is null){b=Construct(package);LastDestinationForTest=b;At("acquire-constructed",b);}
  var before=b.Observe();b.Generation=checked(b.Generation+1);return(b,at,before);
 }
 void MovePack(VfsStreamBody dst,VfsStreamBody src)
 {
  var d=dst.Descriptor!;var s=src.Descriptor!;
  // Four actual source store groups; exclusive managed domain has no observers within a QWORD group.
  d.Id=s.Id;d.Hint=s.Hint;d.PackageIndex=s.PackageIndex;At("pack-move-q8",dst);
  d.DirectoryIndex=s.DirectoryIndex;d.Cursor=s.Cursor;At("pack-move-q10",dst);
  d.Length=s.Length;At("pack-move-d18",dst);dst.LocalBuffer=src.LocalBuffer;At("pack-move-q20",dst);
  s.Id=0;At("pack-source-id",src);s.Hint=0;At("pack-source-hint",src);s.DirectoryIndex=0;At("pack-source-directory",src);s.PackageIndex=-1;At("pack-source-package",src);s.Cursor=0;At("pack-source-cursor",src);s.Length=0;At("pack-source-length",src);src.LocalBuffer=null;At("pack-source-pointer",src);
 }
 void MoveLoose(VfsStreamBody dst,VfsStreamBody src)
 {
  dst.Handle=src.Handle;At("loose-move-handle",dst);dst.LocalBuffer=src.LocalBuffer;At("loose-move-buffer",dst);dst.LooseLength=src.LooseLength;At("loose-move-length",dst);
  src.Handle=null;At("loose-source-handle-null",src);
 }
 /// <summary>Only ordinary path,0,0 after normal zero-priority startup. Missing is a conclusion
 /// about this concrete owned namespace, not an observation of the original host.</summary>
 public Recovered_NormalFileLease? Recovered_OpenAtF55a87(ReadOnlySpan<byte> originalPath)
 {
  byte[] normalized=Normalize(originalPath);string requestedHex=Convert.ToHexString(originalPath);byte[] lower=(byte[])normalized.Clone();for(int i=0;i<lower.Length;i++)if(lower[i] is >=65 and <=90)lower[i]+=32;
  lock(sync)
  {
   Live();if(active.Count>=limits.MaximumActiveFiles)throw new New_VfsRefusal("active file budget","NEW file cap before temporary construction");
   VfsStreamBody? temp=null,destination=null;LastDestinationForTest=null;
   try
   {
    temp=Construct(false);LastTemporaryForTest=temp;At("loose-temporary-constructed",temp);Close(temp);
    string openedHex=Convert.ToHexString(normalized);bool retry=false;
    At("loose-exact-attempt",temp);bool found=loose.TryGetValue(openedHex,out var entry);
    if(!found){openedHex=Convert.ToHexString(lower);retry=true;At("loose-lowercase-attempt",temp);found=loose.TryGetValue(openedHex,out entry);}
    if(found)
    {
     temp.Handle=new(entry!);handles++;At("loose-open-handle",temp);
     var acquired=Acquire(false);destination=acquired.body;MoveLoose(destination,temp);Destroy(temp);temp=null;
     var origin=new Recovered_FileOrigin(Recovered_FileOriginKind.LooseMemory,entry!.SourceId,requestedHex,openedHex,retry,null,null,null);
     return Publish(destination,origin,acquired.slot,acquired.before);
    }
    Destroy(temp);temp=null;
    temp=Construct(true);LastTemporaryForTest=temp;At("pack-temporary-constructed",temp);Close(temp);
    uint id=Recovered_KapkArchive.FilenameHash(originalPath);bool matched=false;
    for(int i=0;i<mounts!.Length;i++)
    {At("pack-metadata-attempt",temp);if(cache.Recovered_FindIntoAtF82938(i,id,temp.Descriptor!)){matched=true;break;}}
    if(!matched){Close(temp);Destroy(temp);At("closed-namespace-missing",temp);return null;}
    At("pack-metadata-found",temp);
    var selected=temp.Descriptor!;var chosen=mounts[selected.PackageIndex];
    var packAcquired=Acquire(true);destination=packAcquired.body;MovePack(destination,temp);Destroy(temp);temp=null;
    var packOrigin=new Recovered_FileOrigin(Recovered_FileOriginKind.Package,chosen.SourceId,requestedHex,Convert.ToHexString(normalized),false,destination.Descriptor!.PackageIndex,chosen.ConfigurationKey,id);
    return Publish(destination,packOrigin,packAcquired.slot,packAcquired.before);
   }
   catch
   {
    terminal=true;
    // NEW uncommitted acquisition cleanup covers a fault immediately after XCHG/construct.
    EmergencyRetire(destination??LastDestinationForTest);EmergencyRetire(temp);throw;
   }
  }
 }
 Recovered_NormalFileLease Publish(VfsStreamBody b,Recovered_FileOrigin origin,int? slot,Recovered_StreamFileObservation before)
 {
  b.Open=true;At("before-lease-publication",b);
  var lease=new Recovered_NormalFileLease(this,b,origin,slot,before);active.Add(b,lease);return lease;
 }
 void Validate(VfsStreamBody b,long generation)
 {Live();if(b.Retired||!b.Open||b.Generation!=generation||!active.ContainsKey(b))throw new ObjectDisposedException(nameof(Recovered_NormalFileLease));}
 void Validate(Recovered_NormalFileLease lease)
 {if(!ReferenceEquals(lease.Owner,this))throw new ArgumentException("Foreign file lease");if(lease.Released)throw new ObjectDisposedException(nameof(Recovered_NormalFileLease));Validate(lease.Body,lease.Generation);}
 internal Recovered_StreamFileObservation ObserveLive(VfsStreamBody b,long generation){lock(sync){Validate(b,generation);return b.Observe();}}
 internal Recovered_StreamFileObservation ObserveLease(Recovered_NormalFileLease lease){lock(sync){Validate(lease);return lease.Body.Observe();}}
 internal New_StreamFileView Borrow(Recovered_NormalFileLease lease){lock(sync){Validate(lease);return new(this,lease.Body,lease.Generation);}}
 internal uint Length(Recovered_NormalFileLease lease)
 {
  lock(sync)
  {
   Validate(lease);var b=lease.Body;if(b.Package)return b.Descriptor!.Length;
   var h=b.Handle!;int saved=h.Position;At("loose-length-tell-saved",b);h.Position=h.Entry!.Bytes!.Length;At("loose-length-seek-end",b);uint length=(uint)h.Position;At("loose-length-tell-end",b);h.Position=saved;At("loose-length-restore",b);return length;
  }
 }
 internal int Read(Recovered_NormalFileLease lease,Span<byte> destination,int requested)
 {
  lock(sync)
  {
   Validate(lease);if(requested<0||requested>8*1024*1024||destination.Length<requested)throw new ArgumentOutOfRangeException(nameof(requested));var b=lease.Body;
   if(b.Package)return cache.Recovered_ReadAtF831b0(b.Descriptor!,destination,requested);
   var h=b.Handle!;byte[] bytes=h.Entry!.Bytes!;int n=Math.Min(requested,Math.Max(0,bytes.Length-h.Position));
   At("loose-before-target-copy",b);bytes.AsSpan(h.Position,n).CopyTo(destination);At("loose-after-target-copy",b);h.Position=checked(h.Position+n);At("loose-after-cursor-store",b);return n;
  }
 }
 internal void Release(Recovered_NormalFileLease lease)
 {
  lock(sync)
  {
   Validate(lease);
   try{ReleaseCore(lease);}
   catch{terminal=true;throw;}
  }
 }
 void ReleaseCore(Recovered_NormalFileLease lease)
 {
  var b=lease.Body;Close(b);var slots=b.Package?packSlots:looseSlots;VfsStreamBody? candidate=b;
  for(int i=0;i<4;i++)
  {
   if(slots[i] is not null)continue;candidate=Interlocked.Exchange(ref slots[i],candidate);At("release-exchange",b);if(candidate is null)break;
  }
  if(candidate is not null){if((b.Package?packageRecycleMode:looseRecycleMode)!=1)throw new New_VfsRefusal("recycle mode","Only mode1 full-cache destruction is supported");Destroy(candidate);}
  active.Remove(b);lease.Released=true;At("release-complete",b);
 }
 void EmergencyDispose()
 {
  foreach(var b in held.ToArray())EmergencyRetire(b);
  active.Clear();for(int i=0;i<4;i++){packSlots[i]=null;looseSlots[i]=null;}
  foreach(var e in loose.Values){if(e.Bytes is not null){Array.Clear(e.Bytes);e.Bytes=null;}}
  loose.Clear();namespaceBytes=0;mounts=null;handles=0;disposed=true;
  cache.Dispose();
 }
 public void Dispose()
 {
  lock(sync)
  {
   if(disposed)return;Exception? error=null;
   // Execute the normal source sequence until its first exception. The distinct NEW drain
   // then releases all remaining resources without inventing completion of skipped source stores.
   if(!terminal)
   {
    try
    {
     foreach(var lease in active.Values.ToArray())if(!lease.Released)ReleaseCore(lease);
     foreach(var slots in new[]{packSlots,looseSlots})for(int i=0;i<4;i++)
     {if(slots[i] is null)continue;Destroy(slots[i]!);slots[i]=null;At("shutdown-slot-null");}
    }
    catch(Exception e){error=e;terminal=true;}
   }
   try{EmergencyDispose();}catch(Exception e){error??=e;terminal=true;}
   if(error is not null)ExceptionDispatchInfo.Capture(error).Throw();
  }
 }
}
