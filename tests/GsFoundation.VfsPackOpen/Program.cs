using System.Buffers.Binary;using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.GS;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.PackageMemberCache;using Jianxia2.Server.GS.VfsPackOpen;
using Vfs=Jianxia2.Server.GS.VfsPackOpen.New_ClosedGsVfs;using Pak=Jianxia2.GS.Recovered_KapkArchive;
internal static class Program
{
 static int checks,faults;static void C(bool b,string m){checks++;if(!b)throw new Exception("FAIL: "+m);}
 static T R<T>(Action a,string m)where T:Exception{try{a();}catch(Exception e){if(e is T x){checks++;return x;}throw new Exception("FAIL: wrong exception "+m+": "+e.GetType().Name,e);}throw new Exception("FAIL: expected "+typeof(T).Name+" "+m);}
 static byte[] B(string s)=>Encoding.ASCII.GetBytes(s);static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static void U(byte[] b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),v);
 static Pak Make(params (string path,byte[] data,uint? length,uint flags)[] input)
 {
  var rows=input.Select(r=>(id:Pak.FilenameHash(B(r.path)),r.data,r.length,r.flags)).OrderBy(r=>r.id).ToArray();int at=32+rows.Sum(r=>r.data.Length);byte[] raw=new byte[at+rows.Length*16];"KAPK"u8.CopyTo(raw);U(raw,4,(uint)rows.Length);U(raw,8,(uint)at);U(raw,12,32);int p=32;
  for(int i=0;i<rows.Length;i++){var r=rows[i];r.data.CopyTo(raw,p);U(raw,at+16*i,r.id);U(raw,at+16*i+4,(uint)p);U(raw,at+16*i+8,r.length??(uint)r.data.Length);U(raw,at+16*i+12,r.flags|(uint)r.data.Length);p+=r.data.Length;}U(raw,16,Pak.Crc32(raw.AsSpan(at)));return new(raw);
 }
 static Recovered_PakMount Mount(Pak p,int key=2,string name="pak")=>new(key,name,p);
 static Vfs Basic()=>Vfs.New_Construct(new[]{Mount(Make(("/a",B("abcd"),null,0),("/b",B("second"),null,0)))},Array.Empty<New_LooseNamespaceFile>());
 static Recovered_NormalFileLease Open(Vfs v,string path)=>v.Recovered_OpenAtF55a87(B(path))??throw new Exception("FAIL: expected actual open "+path);
 static void Sequence(List<string> got,params string[] expected){int previous=-1;foreach(string e in expected){int at=got.FindIndex(previous+1,x=>x==e);C(at>previous,"source order "+e);previous=at;}}
 static void NormalPack()
 {
  using var v=Basic();C(v.Observe().PackageRecycleMode==1&&v.Observe().LooseRecycleMode==1,"actual source mode stores");var events=new List<string>();v.Fault=(p,_,_)=>events.Add(p);var f=Open(v,"/a");v.Fault=null;
  C(f.Origin.Kind==Recovered_FileOriginKind.Package&&f.Origin.SourceId=="pak"&&f.Origin.ConfigurationKey==2&&f.Origin.MountIndex==0,"cold origin from actual descriptor");
  var b=f.Body;var d=b.Descriptor!;C(f.Recovered_GetLength()==4&&d.Length==4&&d.Cursor==0&&!f.Observe().LocalBufferPresent&&v.ObservePackageCache().DecodeAttempts==0,"open/Length metadata no Extract and actual +20 null");
  C(f.AcquiredObservation.Id==0&&f.AcquiredObservation.Hint==0&&f.AcquiredObservation.PackageIndex==-1&&f.AcquiredObservation.DirectoryIndex==0&&f.AcquiredObservation.UnwrittenAt1c is null,"complete fresh constructor and padding unknown");
  Sequence(events,"loose-temporary-constructed","loose-exact-attempt","loose-lowercase-attempt","destructor-derived-type","destructor-base-type","body-retired","pack-temporary-constructed","pack-close-id","pack-close-package","pack-close-cursor","pack-close-length","pack-metadata-found","acquire-constructed","pack-move-q8","pack-move-q10","pack-move-d18","pack-move-q20","pack-source-id","pack-source-hint","pack-source-directory","pack-source-package","pack-source-cursor","pack-source-length","pack-source-pointer","destructor-derived-type","pack-close-id","destructor-base-type","body-retired","before-lease-publication");
  var temp=v.LastTemporaryForTest!;C(temp.Retired&&temp.TypeObservation=="IFile"&&temp.Descriptor!.Id==0&&temp.Descriptor.Hint==0&&temp.Descriptor.DirectoryIndex==0&&temp.Descriptor.PackageIndex==-1&&temp.Descriptor.Cursor==0&&temp.Descriptor.Length==0&&temp.ClosePasses==2,"actual moved-from temp clearing and destructor");
  C(!ReferenceEquals(temp.Descriptor,d)&&d.Id==Pak.FilenameHash("/a"u8),"target descriptor is a distinct source-copy destination");
  byte[] target=Enumerable.Repeat((byte)0xa5,10).ToArray();C(f.Recovered_Read(target,2)==2&&d.Cursor==2&&f.Observe().Cursor==2&&target[..2].SequenceEqual(B("ab"))&&target[2..].All(x=>x==0xa5),"same descriptor cursor and prefix only");
  Array.Fill(target,(byte)0x77);C(f.Recovered_Read(target,6)==2&&d.Cursor==4&&target[..2].SequenceEqual(B("cd"))&&target[2..].All(x=>x==0x77),"short read actual cursor immediately updated");
  Array.Fill(target,(byte)0x88);C(f.Recovered_Read(target,6)==0&&d.Cursor==4&&target.All(x=>x==0x88),"normal pack EOF0 never materialized EOF request");
  var view=f.BorrowView();var cacheView=v.CacheForTest.BorrowSlot(d.Hint);object body=f.ManagedObjectIdentity;short hint=d.Hint;int directory=d.DirectoryIndex;
  f.Dispose();C(v.Observe().ActiveFiles==0&&v.ObservePackageCache().LiveBackingBytes==4&&cacheView.CopyBytes().SequenceEqual(B("abcd")),"Release retains cache-owned decoded backing");
  C(d.Id==0&&d.PackageIndex==-1&&d.Cursor==0&&d.Length==0&&d.Hint==hint&&d.DirectoryIndex==directory&&!d.Released,"Close updates same storage, retaining hint/index for actual recycle");
  R<ObjectDisposedException>(()=>view.Observe(),"retained file view invalid after return");R<ObjectDisposedException>(()=>f.Recovered_GetLength(),"released lease invalid");R<ObjectDisposedException>(()=>f.Dispose(),"double release guarded");
  b.PaddingAt1c=0xdeadbeef; // explicit test prior: native copy/close do not touch this slot.
  var next=Open(v,"/b");C(ReferenceEquals(body,next.ManagedObjectIdentity)&&next.AcquiredFromSlot==0&&next.Generation!=f.Generation,"real same body/new lease generation");C(next.AcquiredObservation.UnwrittenAt1c==0xdeadbeef&&next.Observe().UnwrittenAt1c==0xdeadbeef,"move preserves destination padding prior");C(next.Recovered_GetLength()==6&&next.Body.Descriptor!.Cursor==0,"new source metadata, unique cursor");R<ObjectDisposedException>(()=>view.Observe(),"retained view cannot revive on same body");next.Dispose();
  v.Dispose();C(v.Observe().HeldBodies==0&&v.ObservePackageCache().LiveBackingBytes==0&&v.Observe().Disposed,"namespace disposal releases bodies then cache");R<ObjectDisposedException>(()=>cacheView.CopyBytes(),"cache lifetime ends at namespace disposal");
 }
 static void LookupAndPriority()
 {
  var first=Make(("/same",B("first"),null,0));var second=Make(("/same",B("second-long"),null,0));
  using(var v=Vfs.New_Construct(new[]{Mount(first,2,"first"),Mount(second,7,"second")},Array.Empty<New_LooseNamespaceFile>()))
  {
   var warm=v.CacheForTest.Recovered_FindMemberAtF82938(1,Pak.FilenameHash("/same"u8))!;byte[] data=new byte[11];C(v.CacheForTest.Recovered_ReadAtF831b0(warm,data,11)==11,"actual other consumer warms second package");warm.Dispose();
   var f=Open(v,"/same");C(f.Origin.SourceId=="second"&&f.Origin.MountIndex==1&&f.Origin.ConfigurationKey==7&&f.Recovered_GetLength()==11,"first loop iteration warm ID-only hit has actual other archive origin");C(f.Recovered_Read(data,11)==11&&data.SequenceEqual(B("second-long")),"hot selected backing read");f.Dispose();
  }
  using(var v=Vfs.New_Construct(new[]{Mount(first,2,"first"),Mount(second,7,"second")},Array.Empty<New_LooseNamespaceFile>()))
  {var f=Open(v,"/same");C(f.Origin.SourceId=="first"&&f.Recovered_GetLength()==5,"cold first-mounted precedence");f.Dispose();C(v.Recovered_OpenAtF55a87("/missing"u8) is null,"actual closed namespace missing");var t=v.LastTemporaryForTest!;C(t.Descriptor!.Hint==-1&&t.Descriptor.Id==0&&t.ClosePasses==3,"all directory miss writes hint-1 retained through failed close and dtor");}
  using(var v=Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),Array.Empty<New_LooseNamespaceFile>()))
  {int attempts=0;v.Fault=(p,_,_)=>{if(p.StartsWith("loose-")&&p.EndsWith("attempt"))attempts++;};C(v.Recovered_OpenAtF55a87("/already-lower"u8) is null&&attempts==2,"identical exact/lower path still executes two actual attempts");C(v.LastTemporaryForTest!.Descriptor!.Hint==0,"zero mounted packages never performs f82987 store");}
  using var c=New_OwnedPackageMemberCache.New_Construct(new[]{first,second});var d=c.New_CreateClosedDescriptor();d.Id=333;d.Hint=9;d.Cursor=12;C(!c.Recovered_FindIntoAtF82938(0,0,d)&&d.Hint==9&&d.Id==333,"id0 returns before hint store");
  C(!c.Recovered_FindIntoAtF82938(0,999,d)&&d.Hint==-1&&d.Id==333&&d.Cursor==12,"miss only overwrites hint");
  var writes=new List<string>();c.Fault=(p,_,_)=>writes.Add(p);C(c.Recovered_FindIntoAtF82938(1,Pak.FilenameHash("/same"u8),d),"same-instance cold fill");Sequence(writes,"metadata-lookup","metadata-cold-directory","metadata-cold-id","metadata-cold-package","metadata-cold-length","metadata-cold-cursor");c.Fault=null;C(d.PackageIndex==1&&d.Cursor==0&&d.Length==11,"cold fill actual fields");c.Recovered_ReadAtF831b0(d,new byte[11],11);writes.Clear();c.Fault=(p,_,_)=>writes.Add(p);C(c.Recovered_FindIntoAtF82938(0,d.Id,d),"same-instance warm fill");Sequence(writes,"metadata-lookup","metadata-hot-id","metadata-hot-package","metadata-hot-directory","metadata-hot-length","metadata-hot-cursor");C(d.PackageIndex==1&&d.Cursor==0,"hot origin/cursor actual stored values");c.Fault=null;d.Dispose();
 }
 static void Loose()
 {
  byte[] original=B("malformed ini");var files=new[]{new New_LooseNamespaceFile(B("/Case"),original,"exact"),new New_LooseNamespaceFile(B("/case"),B("lower"),"lower"),new New_LooseNamespaceFile(B("/empty"),Array.Empty<byte>(),"empty")};
  using var v=Vfs.New_Construct(new[]{Mount(Make(("/case",B("pak"),null,0),("/empty",B("pak"),null,0)))},files);original[0]=0;
  var exact=Open(v,"/Case");C(exact.Origin.SourceId=="exact"&&!exact.Origin.UsedAsciiLowercaseRetry&&exact.Recovered_GetLength()==13,"actual exact loose wins even malformed");var handle=exact.Body.Handle!;var entry=handle.Entry!;byte[] held=entry.Bytes!;
  byte[] outp=Enumerable.Repeat((byte)0x55,20).ToArray();C(exact.Recovered_Read(outp,2)==2&&handle.Position==2&&outp[..2].SequenceEqual(B("ma")),"namespace owns defensive input copy and actual stream cursor");
  var events=new List<string>();v.Fault=(p,_,_)=>events.Add(p);C(exact.Recovered_GetLength()==13&&handle.Position==2,"loose Length preserves prior cursor");v.Fault=null;Sequence(events,"loose-length-tell-saved","loose-length-seek-end","loose-length-tell-end","loose-length-restore");
  Array.Fill(outp,(byte)0x66);C(exact.Recovered_Read(outp,20)==11&&handle.Position==13&&outp[11..].All(x=>x==0x66),"loose fread normal EOF short read has untouched tail");Array.Fill(outp,(byte)0x77);C(exact.Recovered_Read(outp,20)==0&&outp.All(x=>x==0x77),"loose EOF0");C(exact.Recovered_Read(Span<byte>.Empty,0)==0,"loose zero request");
  var view=exact.BorrowView();exact.Dispose();C(handle.Entry is null&&ReferenceEquals(entry.Bytes,held)&&held[0]==(byte)'m'&&v.Observe().OpenLooseHandles==0,"close really unbinds handle while namespace retains backing");R<ObjectDisposedException>(()=>view.Observe(),"loose old view invalid");
  var lower=Open(v,"/CASE");C(lower.Origin.SourceId=="lower"&&lower.Origin.UsedAsciiLowercaseRetry,"ASCII lowercase fallback");lower.Dispose();var empty=Open(v,"/empty");C(empty.Origin.SourceId=="empty"&&empty.Recovered_GetLength()==0&&empty.Recovered_Read(Span<byte>.Empty,0)==0,"empty loose is open success, does not fall through to pak");empty.Dispose();C(v.ObservePackageCache().DecodeAttempts==0,"no package decode after loose success");
  v.Dispose();C(entry.Bytes is null&&held.All(x=>x==0)&&v.Observe().NamespaceBytes==0,"namespace actual backing scrub/drop distinct from handle close");C(original[1]==(byte)'a',"namespace cleanup never modifies input copy");
 }
 static void Pools()
 {
  foreach(bool package in new[]{true,false})
  {
   using var v=package?Basic():Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile("/a"u8.ToArray(),B("data"),"loose")});
   var leases=Enumerable.Range(0,5).Select(_=>Open(v,"/a")).ToArray();C(leases.Select(f=>f.ManagedObjectIdentity).Distinct().Count()==5,"five real simultaneous distinct bodies");
   for(int i=0;i<4;i++)leases[i].Dispose();var slots=v.CopyRecycleIdentities(package);for(int i=0;i<4;i++)C(ReferenceEquals(slots[i],leases[i].Body),"four distinct cache identities in source slot order");
   int before=leases[4].Body.ClosePasses;leases[4].Dispose();C(leases[4].Body.Retired&&leases[4].Body.TypeObservation=="IFile"&&leases[4].Body.ClosePasses==before+2,"fifth full-pool body closes twice then retires");
   var again=Enumerable.Range(0,4).Select(_=>Open(v,"/a")).ToArray();for(int i=0;i<4;i++){C(ReferenceEquals(again[i].Body,leases[i].Body)&&again[i].AcquiredFromSlot==i,"ascending actual XCHG acquisition");C(again[i].Body.Generation>leases[i].Generation,"lease generation changed");}foreach(var f in again)f.Dispose();v.Dispose();C(v.Observe().HeldBodies==0&&v.Observe().OpenLooseHandles==0,"four cached bodies drained");
  }
 }
 static void CorruptionAndGuards()
 {
  using(var v=Vfs.New_Construct(new[]{Mount(Make(("/a",new byte[]{0},4,0x20000000)),2,"bad"),Mount(Make(("/a",B("fine"),null,0)),3,"later")},Array.Empty<New_LooseNamespaceFile>()))
  {var f=Open(v,"/a");C(f.Origin.SourceId=="bad"&&f.Recovered_GetLength()==4&&v.ObservePackageCache().DecodeAttempts==0,"bad compressed bytes discovered only after metadata open and Length");byte[] target=Enumerable.Repeat((byte)0xab,8).ToArray();R<New_PackageCacheRefusal>(()=>f.Recovered_Read(target,4),"selected corruption throws rather than fallback or read0");C(target.All(x=>x==0xab)&&f.Observe().Cursor==0,"decoder failure target remains unwritten");f.Dispose();}
  using(var v=Vfs.New_Construct(new[]{Mount(Make(("/a",B("abcd"),null,0)))},Array.Empty<New_LooseNamespaceFile>(),new(MaximumActiveFiles:1)))
  {var f=Open(v,"/a");R<New_VfsRefusal>(()=>Open(v,"/a"),"active budget is not Missing");C(v.Observe().ActiveFiles==1&&!v.Observe().Terminal,"budget precondition preserves old lease");R<ArgumentOutOfRangeException>(()=>f.Recovered_Read(new byte[1],2),"target capacity guard");f.Dispose();v.PackSlotsForTest[0]!.Generation=long.MaxValue;R<New_VfsRefusal>(()=>Open(v,"/a"),"generation refused before exchange");C(v.PackSlotsForTest[0] is not null,"generation refusal retains prior cached body");}
  R<ArgumentException>(()=>Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("x"),"a"),new New_LooseNamespaceFile(B("\\a"),B("y"),"b")}),"duplicate normalized source path");
  R<New_VfsRefusal>(()=>Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("xx"),"a")},new(MaximumNamespaceBytes:1)),"namespace budget");
  using var z=Basic();R<Recovered_KapkException>(()=>z.Recovered_OpenAtF55a87("relative"u8),"relative cwd outside domain");C(z.Observe().HeldBodies==0,"path guard before source construction");
 }
 static void Failures()
 {
  string[] packPoints={"pack-temporary-constructed","pack-metadata-found","acquire-constructed","pack-move-q8","pack-move-q10","pack-move-d18","pack-move-q20","pack-source-id","pack-source-hint","pack-source-directory","pack-source-package","pack-source-cursor","pack-source-length","pack-source-pointer","before-lease-publication"};
  foreach(string point in packPoints)
  {
   var v=Basic();bool fired=false;v.Fault=(p,_,b)=>{if(p==point&&!fired){fired=true;throw new New_VfsRefusal(point,"injected");}};R<New_VfsRefusal>(()=>Open(v,"/a"),point);faults++;C(fired&&v.Observe().Terminal&&v.Observe().ActiveFiles==0&&v.Observe().HeldBodies==0,"unpublished partial pack state actually retired: "+point);C(v.ObservePackageCache().DecodeAttempts==0,"open failure does not decode");v.Fault=null;v.Dispose();
  }
  string[] loosePoints={"loose-temporary-constructed","loose-open-handle","acquire-constructed","loose-move-handle","loose-move-buffer","loose-move-length","loose-source-handle-null","before-lease-publication"};
  foreach(string point in loosePoints)
  {
   var v=Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("data"),"loose")});var entry=v.EntriesForTest.Single();byte[] bytes=entry.Bytes!;bool fired=false;v.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_VfsRefusal(point,"injected");}};
   R<New_VfsRefusal>(()=>Open(v,"/a"),point);faults++;C(fired&&v.Observe().HeldBodies==0&&v.Observe().OpenLooseHandles==0&&v.Observe().ActiveFiles==0,"partial move shared handle freed once: "+point);C(entry.Bytes is not null&&bytes.SequenceEqual(B("data")),"failed open preserves namespace data");v.Fault=null;v.Dispose();C(entry.Bytes is null&&bytes.All(x=>x==0),"failed open later namespace cleanup real");
  }
  foreach(bool warm in new[]{false,true})foreach(string part in new[]{"id","package","directory","length","cursor"})
  {
   var v=Basic();if(warm){var seed=Open(v,"/a");seed.Recovered_Read(new byte[4],4);seed.Dispose();}
   string point="metadata-"+(warm?"hot-":"cold-")+part;bool fired=false;v.CacheForTest.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_PackageCacheRefusal(point,"injected");}};
   R<New_PackageCacheRefusal>(()=>Open(v,"/a"),point);faults++;C(fired&&v.LastTemporaryForTest!.Descriptor!.Hint==(warm?0:-1),"actual hint written before exceptional metadata prefix");C(v.Observe().ActiveFiles==0&&v.Observe().OpenLooseHandles==0,"metadata failure publishes no new file");v.CacheForTest.Fault=null;v.Dispose();
  }
  foreach(bool package in new[]{true,false})foreach(string point in package?new[]{"pack-close-id","pack-close-package","pack-close-cursor","pack-close-length","release-exchange","release-complete"}:new[]{"loose-close-length","loose-handle-closed","loose-close-handle-null","release-exchange","release-complete"})
  {
   var v=package?Basic():Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("data"),"loose")});var f=Open(v,"/a");var handle=f.Body.Handle;bool fired=false;v.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_VfsRefusal(point,"injected");}};
   R<New_VfsRefusal>(()=>f.Dispose(),point);faults++;C(fired&&v.Observe().Terminal,"release partial prefix does not claim normal completion");v.Fault=null;v.Dispose();C(v.Observe().HeldBodies==0&&v.Observe().OpenLooseHandles==0&&(handle is null||handle.Entry is null),"terminal NEW drain releases all retained handles/bodies");
  }
  foreach(bool package in new[]{true,false})foreach(string point in new[]{"destructor-derived-type","destructor-base-type","body-retired","shutdown-slot-null"})
  {
   var v=package?Basic():Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("data"),"loose")});var files=Enumerable.Range(0,4).Select(_=>Open(v,"/a")).ToArray();foreach(var f in files)f.Dispose();C(v.CopyRecycleIdentities(package).Distinct().Count()==4,"teardown fixture really has four different bodies");bool fired=false;v.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_VfsRefusal(point,"injected");}};
   R<New_VfsRefusal>(()=>v.Dispose(),point);faults++;C(fired&&v.Observe().Disposed&&v.Observe().HeldBodies==0&&files.All(f=>f.Body.Retired),"first cached destruction failure still physically drains later bodies");v.Dispose();
  }
  foreach(string point in new[]{"loose-after-target-copy","loose-after-cursor-store","loose-length-seek-end","loose-length-tell-end","loose-length-restore"})
  {
   using var v=Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("data"),"loose")});var f=Open(v,"/a");f.Recovered_Read(new byte[1],1);bool fired=false;byte[] target=Enumerable.Repeat((byte)0x99,6).ToArray();v.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_VfsRefusal(point,"injected");}};
   R<New_VfsRefusal>(()=>{if(point.StartsWith("loose-length"))f.Recovered_GetLength();else f.Recovered_Read(target,2);},point);faults++;C(fired,"actual operation prefix reached");v.Fault=null;
   if(point.StartsWith("loose-after")){C(target[..2].SequenceEqual(B("at"))&&target[2..].All(x=>x==0x99),"postcopy exception retains only actual target prefix");int prior=point.EndsWith("cursor-store")?3:1;C(f.Observe().Cursor==prior,"postcopy cursor timing");byte[] resume=new byte[1];C(f.Recovered_Read(resume,1)==1&&resume[0]==B("data")[prior]&&f.Observe().Cursor==prior+1,"NEW next loose read uses actual post-exception cursor");}
   else
   {
    int prior=point.EndsWith("restore")?1:4;C(f.Observe().Cursor==prior,"failed Length retains real seek position prefix");
    C(f.Recovered_GetLength()==4&&f.Observe().Cursor==prior,"NEW post-exception Length remains usable and preserves actual prior");
    Array.Fill(target,(byte)0x99);int count=f.Recovered_Read(target,1);C(count==(prior==4?0:1)&&target[0]==(prior==4?0x99:(byte)'a'),"NEW read after Length exception follows retained position");
   }
   f.Dispose();
  }
 }
 static void PrecisePrefixes()
 {
  foreach(bool warm in new[]{false,true})
  {
   using var c=New_OwnedPackageMemberCache.New_Construct(new[]{Make(("/a",B("data"),null,0))});uint id=Pak.FilenameHash("/a"u8);
   if(warm){using var seed=c.Recovered_FindMemberAtF82938(0,id)!;c.Recovered_ReadAtF831b0(seed,new byte[4],4);}
   string[] order=warm?new[]{"id","package","directory","length","cursor"}:new[]{"directory","id","package","length","cursor"};
   for(int stop=0;stop<order.Length;stop++)
   {
    var d=c.New_CreateClosedDescriptor();d.Id=44;d.Hint=9;d.PackageIndex=-1;d.DirectoryIndex=-123;d.Length=99;d.Cursor=77;
    string point="metadata-"+(warm?"hot-":"cold-")+order[stop];bool fired=false;c.Fault=(p,_,_)=>{if(p==point){fired=true;throw new New_PackageCacheRefusal(p,"prefix");}};
    R<New_PackageCacheRefusal>(()=>c.Recovered_FindIntoAtF82938(0,id,d),point);faults++;c.Fault=null;var done=order.Take(stop+1).ToHashSet();
    C(fired&&d.Hint==(warm?0:-1),"same-instance prefix actual hint");C(d.Id==(done.Contains("id")?id:44),"exact partial id");C(d.PackageIndex==(done.Contains("package")?0:-1),"exact partial package");C(d.DirectoryIndex==(done.Contains("directory")?0:-123),"exact partial directory");C(d.Length==(done.Contains("length")?4:99),"exact partial length");C(d.Cursor==(done.Contains("cursor")?0:77),"exact partial cursor, no early reset");d.Dispose();
   }
  }
  foreach(string point in new[]{"after-target-copy","after-cursor-store"})
  {
   using var v=Basic();var f=Open(v,"/a");byte[] output=Enumerable.Repeat((byte)0x42,8).ToArray();bool fired=false;v.CacheForTest.Fault=(p,_,_)=>{if(p==point&&!fired){fired=true;throw new New_PackageCacheRefusal(p,"prefix");}};
   R<New_PackageCacheRefusal>(()=>f.Recovered_Read(output,2),point);faults++;v.CacheForTest.Fault=null;C(fired&&output[..2].SequenceEqual(B("ab"))&&output[2..].All(x=>x==0x42),"VFS forwards same destination; postcopy prefix is real");int prior=point=="after-cursor-store"?2:0;C(f.Observe().Cursor==prior,"VFS and cache have one cursor during read exception");byte[] resume=new byte[1];C(f.Recovered_Read(resume,1)==1&&resume[0]==B("abcd")[prior]&&f.Observe().Cursor==prior+1,"NEW next package read resumes actual post-exception cursor");f.Dispose();
  }
  using(var v=Basic())
  {
   var first=Open(v,"/a");first.Dispose();var cached=first.Body;v.Fault=(p,_,_)=>{if(p=="acquire-exchange")throw new New_VfsRefusal(p,"prefix");};R<New_VfsRefusal>(()=>Open(v,"/b"),"XCHG then failure");faults++;C(cached.Retired&&v.PackSlotsForTest.All(b=>b is null)&&v.Observe().HeldBodies==0,"uncommitted popped target really retired after acquire fault");v.Fault=null;
  }
  using(var one=Basic())using(var two=Basic())
  {
   var f=Open(one,"/a");R<ArgumentException>(()=>two.Length(f),"internal foreign VFS lease refused");C(f.Observe().Cursor==0&&one.Observe().ActiveFiles==1&&two.Observe().ActiveFiles==0,"foreign use preserves actual ownership");
   R<ArgumentException>(()=>two.CacheForTest.Recovered_FindIntoAtF82938(0,f.Body.Descriptor!.Id,f.Body.Descriptor!),"internal bridge rejects foreign descriptor");f.Dispose();
  }
  using(var v=Basic())
  {
   var f=Open(v,"/a");byte[] target=Enumerable.Repeat((byte)0xbb,8).ToArray();bool fired=false;v.CacheForTest.Fault=(p,_,_)=>{if(p=="publish-id"&&!fired){fired=true;throw new New_PackageCacheRefusal(p,"prefix");}};
   R<New_PackageCacheRefusal>(()=>f.Recovered_Read(target,4),"VFS sees real cache partial insertion refusal");faults++;C(fired&&v.ObservePackageCache().TerminalFailure&&target.All(x=>x==0xbb)&&f.Observe().Cursor==0,"cache terminal prefix never becomes VFS read0/copy success");
   v.CacheForTest.Fault=null;R<InvalidOperationException>(()=>f.Recovered_Read(target,1),"subsequent VFS read cannot bypass terminal cache");C(f.Recovered_GetLength()==4,"pure length observation remains available");f.Dispose();C(v.Observe().ActiveFiles==0&&v.ObservePackageCache().LiveBackingBytes==4,"Release closes file while terminal cache still owns backing");v.Dispose();C(v.ObservePackageCache().LiveBackingBytes==0,"namespace teardown really drains terminal cache backing");
  }
  var live=Vfs.New_Construct(Array.Empty<Recovered_PakMount>(),new[]{new New_LooseNamespaceFile(B("/a"),B("data"),"loose")});var fs=Enumerable.Range(0,4).Select(_=>Open(live,"/a")).ToArray();var handles=fs.Select(f=>f.Body.Handle!).ToArray();bool once=false;live.Fault=(p,_,_)=>{if(p=="loose-handle-closed"&&!once){once=true;throw new New_VfsRefusal(p,"prefix");}};
  R<New_VfsRefusal>(()=>live.Dispose(),"first active close fails after physical handle drop");faults++;C(handles.All(h=>h.Entry is null)&&live.Observe().OpenLooseHandles==0&&live.Observe().HeldBodies==0,"NEW drain covers all other active resources without duplicate unbind");
 }
 static void Real(string input,string output)
 {
  var raw=File.ReadAllBytes(input);C(Sha(raw)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original settings identity");using var v=Vfs.New_Construct(new[]{Mount(new Pak(raw),2,"settings_s.pak")},Array.Empty<New_LooseNamespaceFile>());var f=Open(v,"\\settings\\player\\momentum.ini");var before=f.Observe();uint len=f.Recovered_GetLength();C(len==10824&&before.DirectoryIndex==842&&v.ObservePackageCache().DecodeAttempts==0,"original metadata/open length before Extract");byte[] target=Enumerable.Repeat((byte)0xcc,(int)len+8).ToArray();int a=f.Recovered_Read(target,13);int b=f.Recovered_Read(target.AsSpan(a),(int)len-a);C(a==13&&b==10811&&f.Observe().Cursor==10824&&target[(int)len..].All(x=>x==0xcc),"original delayed stream exact byte effects");string sha=Sha(target[..(int)len]);C(sha=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e","original decoded digest");object identity=f.ManagedObjectIdentity;long generation=f.Generation;f.Dispose();long held=v.ObservePackageCache().LiveBackingBytes;var second=Open(v,"\\settings\\player\\momentum.ini");C(ReferenceEquals(identity,second.ManagedObjectIdentity)&&second.Generation>generation&&second.Observe().Cursor==0&&v.ObservePackageCache().DecodeAttempts==1,"same cached file body and decoded buffer reused independently");second.Dispose();
  File.WriteAllText(output,JsonSerializer.Serialize(new{schemaVersion=1,archiveSha256=Sha(raw),path="\\settings\\player\\momentum.ini",id=before.Id,directoryIndex=before.DirectoryIndex,length=len,firstRead=a,secondRead=b,decodedSha256=sha,cacheBytesAfterRelease=held,sameBodyReused=true,newGeneration=true,decodeAttempts=v.ObservePackageCache().DecodeAttempts,originalCodeExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] args){NormalPack();LookupAndPriority();Loose();Pools();CorruptionAndGuards();Failures();PrecisePrefixes();if(args.Length!=2)throw new Exception("settings_s.pak and result path required");Real(args[0],args[1]);Console.WriteLine($"PASS: {checks} assertions; {faults} deterministic exceptional prefixes; original delayed Open/Length/Read/Release and actual reuse");}
}
