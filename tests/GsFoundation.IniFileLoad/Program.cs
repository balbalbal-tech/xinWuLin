using System.Buffers.Binary;using System.Text;using System.Text.Json;using System.Security.Cryptography;using System.Reflection;
using Recovered.GS.Configuration;using Jianxia2.GS;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.PackageMemberCache;using Jianxia2.Server.GS.VfsPackOpen;using Jianxia2.Server.GS.IniFileLoad;
using Jianxia2.Server.GS.MomentumGeneral;using Jianxia2.Server.GS.MomentumSpecified;
using Vfs=Jianxia2.Server.GS.VfsPackOpen.New_ClosedGsVfs;using Pak=Jianxia2.GS.Recovered_KapkArchive;using Stage=Jianxia2.Server.GS.IniFileLoad.New_IniFileLoadStage;
internal static class Program
{
 static int checks,faults;
 static byte[] B(string s)=>Encoding.ASCII.GetBytes(s);
 static void C(bool b,string m){checks++;if(!b)throw new Exception("FAIL: "+m);}
 static T R<T>(Action a,string m)where T:Exception{try{a();}catch(Exception e){if(e is T x){checks++;return x;}throw new Exception("FAIL wrong exception "+m+": "+e.GetType().Name,e);}throw new Exception("FAIL expected "+typeof(T).Name+" "+m);}
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static void U(byte[] b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),v);
 static Pak Make(byte[] data,uint? length=null,uint flags=0)
 {int at=32+data.Length;var raw=new byte[at+16];"KAPK"u8.CopyTo(raw);U(raw,4,1);U(raw,8,(uint)at);U(raw,12,32);data.CopyTo(raw,32);U(raw,at,Pak.FilenameHash("/a"u8));U(raw,at+4,32);U(raw,at+8,length??(uint)data.Length);U(raw,at+12,flags|(uint)data.Length);U(raw,16,Pak.Crc32(raw.AsSpan(at)));return new(raw);}
 static Vfs Source(byte[] input,bool package=false)=>package?Vfs.New_Construct(new[]{new Recovered_PakMount(0,"test-pak",Make(input))},[]):Vfs.New_Construct([],new[]{new New_LooseNamespaceFile("/a"u8.ToArray(),input,"test-loose")});
 static Recovered_NormalFileLease Open(Vfs v)=>v.Recovered_OpenAtF55a87("/a"u8)??throw new Exception("missing fixture");
 static bool Known(IniResourceSlice s,int offset){int i=32+s.Offset+offset;return(s.Block.Known![i>>3]&(1<<(i&7)))!=0;}
 static void CacheFault(Vfs v,Action<string,New_OwnedPackageMemberCache,Recovered_CachedPackageMember?>? f)=>typeof(New_OwnedPackageMemberCache).GetField("Fault",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(v.CacheForTest,f);
 static void NormalAndSameSlice()
 {
  foreach(bool package in new[]{false,true})foreach(string text in new[]{"[S]\nK=V\n","[S]\nK=V"})
  {
   byte[] input=B(text);using var v=Source(input,package);using var p=new Recovered_KIniRecycle();var loader=new New_IniFileLoader(v,p);
   var order=new List<string>();IniResourceSlice raw=default;Recovered_KIniLease? seen=null;Recovered_NormalFileLease? seenFile=null;
   p.Fault=(at,_)=>order.Add("ini:"+at);v.Fault=(at,_,_)=>order.Add("file:"+at);
   loader.Fault=(at,i,f,r)=>
   {
    order.Add(at.ToString());if(i is not null)seen=i;if(f is not null)seenFile=f;
    if(at==Stage.AcquireIni)C(v.Observe().ActiveFiles==1&&p.Observe().BodiesCreated==0&&v.ObservePackageCache().DecodeAttempts==0,"Open precedes actual acquire, no eager decode");
    if(at==Stage.Read){raw=r!.Value;C(i!.Observe().ClearCalls==1&&i.Observe().Used==input.Length+4&&i.Observe().Keys==0&&i.Observe().Cursor==0,"single Clear and raw allocation before Read");C(raw.Length==input.Length+4&&Enumerable.Range(0,raw.Length).All(n=>!Known(raw,n)),"fresh raw allocation including4 extra bytes remains unknown");}
    if(at==Stage.Parse){C(ReferenceEquals(raw.Block,r!.Value.Block)&&raw.Offset==r.Value.Offset,"same exact held arena slice reaches Parse");C(raw.Span[..input.Length].SequenceEqual(input)&&Enumerable.Range(0,input.Length).All(n=>Known(raw,n)),"actual Read writes same backing, returned count marks all input bytes");C(Enumerable.Range(input.Length,4).All(n=>!Known(raw,n)),"extra4 bytes remain unknown before parser");C(i!.Observe().Cursor==0,"parser reset not prematurely performed");}
   };
   var lease=loader.Recovered_OpenAtF56b28("/a"u8)!;p.Fault=null;v.Fault=null;loader.Fault=null;
   C(ReferenceEquals(lease,seen)&&lease.Observe().Sections==1&&lease.Observe().Keys==1&&lease.Recovered_GetString("S"u8,"K"u8).Recovered_CopyBytes().SequenceEqual("V"u8.ToArray()),"actual returned lease owns parsed nodes");
   C(lease.Observe().ClearCalls==1&&lease.Observe().ArenaClearCalls==1,"no LoadPlain double clear");C(loader.Observe().ReadCount==input.Length&&loader.Observe().ParseCompleted&&loader.Observe().WrapperReturned&&loader.Observe().LoadResult==true,"actual full read and parse observed");
   C(raw.Span[3]==0&&raw.Span[5]==0,"parser edits delimiters in actual original read backing");
   for(int i=0;i<4;i++)C(Known(raw,input.Length+i)==(!text.EndsWith('\n')&&i==0),"only actual end delimiter writes make extra tail known");
   C(order.IndexOf("Open")<order.IndexOf("AcquireIni")&&order.IndexOf("Clear")<order.IndexOf("Length")&&order.IndexOf("Length")<order.IndexOf("Allocate")&&order.IndexOf("Allocate")<order.IndexOf("Read")&&order.IndexOf("Read")<order.IndexOf("Parse")&&order.IndexOf("Parse")<order.IndexOf("FileRelease"),"exact normal phase order");
   C(v.Observe().ActiveFiles==0&&p.Observe().InUse==1,"file released before live parsed INI publication");R<ObjectDisposedException>(()=>seenFile!.Observe(),"returned file lease invalidated");
   var state=lease.BodyForTest.ResourceState;var backing=raw.Block.Bytes!;lease.Dispose();C(raw.Block.Bytes is null&&raw.Block.Known is null&&backing.All(x=>x==0)&&p.Observe().LiveArenaBytes==0,"retained raw block and bytes scrubbed/drop on Release");
   using var again=p.Recovered_AcquireAtF59378();C(ReferenceEquals(state,again.BodyForTest.ResourceState)&&again.Observe().Generation==2,"same actual body/new generation");R<ObjectDisposedException>(()=>lease.Observe(),"retained old lease stays invalid");
  }
 }
 static void MissingEmptyAndShort()
 {
  using(var v=Vfs.New_Construct([],[]))using(var p=new Recovered_KIniRecycle(new(MaxInUseInstances:1)))
  {using var occupied=p.Recovered_AcquireAtF59378();var l=new New_IniFileLoader(v,p);C(l.Recovered_OpenAtF56b28("/missing"u8) is null&&p.Observe().BodiesCreated==1&&p.Observe().InUse==1,"actual Missing never acquires INI even if in-use cap full");C(l.Observe().Length is null&&l.Observe().CountObservation==New_IniReadCountObservation.NotCalled&&l.Observe().LoadResult is null&&l.Observe().WrapperReturned,"Missing is not empty or a short read");}
  foreach(bool package in new[]{false,true})
  {
   using var v=Source([],package);using var p=new Recovered_KIniRecycle();var warm=p.Recovered_AcquireAtF59378();warm.Recovered_LoadPlainAtF56db8(B("[S]\nA=9"));int prior=warm.Observe().Cursor;warm.Dispose();var l=new New_IniFileLoader(v,p);IniResourceSlice raw=default;
   l.Fault=(at,i,_,r)=>{if(at==Stage.Read){raw=r!.Value;C(i!.Observe().Cursor==prior,"Clear retained old cursor until parser entry");}};
   using var got=l.Recovered_OpenAtF56b28("/a"u8)!;C(got.Observe().Cursor==0&&got.Observe().Sections==0&&got.Observe().Used==4&&l.Observe().ReadCount==0&&l.Observe().ParseCompleted,"empty is real4B allocation, Read0 and actual empty Parse");for(int j=0;j<4;j++)C(!Known(raw,j),"empty parser writes none of extra4 bytes");
  }
  foreach(bool package in new[]{false,true})foreach(bool eof in new[]{false,true})
  {
   byte[] input=B("[S]\nK=V\n");using var v=Source(input,package);using var p=new Recovered_KIniRecycle();using var ini=p.Recovered_AcquireAtF59378();ini.Recovered_LoadPlainAtF56db8(B("[OLD]\nX=previous"));int prior=ini.Observe().Cursor;int clears=ini.Observe().ClearCalls;
   var file=Open(v);int advanced=eof?input.Length:3;file.Recovered_Read(new byte[advanced],advanced);var l=new New_IniFileLoader(v,p);IniResourceSlice raw=default;l.Fault=(at,_,_,r)=>{if(at==Stage.Read)raw=r!.Value;};
   C(!l.Recovered_LoadIntoAtF56db8(ini,file)&&l.Observe().LoadResult==false&&!l.Observe().ParseEntered,"actual advanced cursor causes short/EOF and no parse");int n=input.Length-advanced;
   C(ini.Observe().Cursor==prior&&ini.Observe().ClearCalls==clears+1&&ini.Observe().Sections==0&&ini.Observe().Used==input.Length+4,"short read Clear retained cursor and held raw allocation");C(raw.Span[..n].SequenceEqual(input.AsSpan(advanced))&&file.Observe().Cursor==input.Length,"short read actual prefix/cursor");
   for(int j=0;j<raw.Length;j++)C(Known(raw,j)==(j<n),"only actual short prefix known, no zero-fill tail claim");C(p.Observe().InUse==1&&v.Observe().ActiveFiles==1,"direct entry retains caller ownership");file.Dispose();
  }
  // A real file cursor is advanced at the internal test boundary; no returned read count is forged.
  using(var v=Source(B("[S]\nK=V")))using(var p=new Recovered_KIniRecycle())
  {var l=new New_IniFileLoader(v,p);var sequence=new List<string>();l.Fault=(at,_,f,_)=>{sequence.Add(at.ToString());if(at==Stage.Read)f!.Recovered_Read(new byte[1],1);};C(l.Recovered_OpenAtF56b28("/a"u8) is null,"wrapper returns null on actual short read");C(sequence.IndexOf("IniRelease")<sequence.IndexOf("FileRelease")&&p.Observe().Cached==1&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"normal short read releases actual INI before file");}
 }
 static void DirectExceptionsAndDomains()
 {
  foreach(bool package in new[]{false,true})foreach(string point in new[]{"loose-before-target-copy","loose-after-target-copy","loose-after-cursor-store"})
  {
   byte[] input=B("[S]\nK=V");using var v=Source(input,package);using var p=new Recovered_KIniRecycle();using var ini=p.Recovered_AcquireAtF59378();ini.Recovered_LoadPlainAtF56db8(B("[P]\nPrior=old"));int prior=ini.Observe().Cursor;var f=Open(v);var l=new New_IniFileLoader(v,p);IniResourceSlice raw=default;l.Fault=(at,_,_,r)=>{if(at==Stage.Read)raw=r!.Value;};var error=new Exception(point);if(package)CacheFault(v,(at,_,_)=>{if(at==point[6..])throw error;});else v.Fault=(at,_,_)=>{if(at==point)throw error;};
   C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_LoadIntoAtF56db8(ini,f),point)),"single direct error identity preserved");faults++;v.Fault=null;CacheFault(v,null);
   bool copied=point!="loose-before-target-copy";C(raw.Span[..input.Length].SequenceEqual(copied?input:new byte[input.Length]),"exception preserves actual physical target bytes");C(Enumerable.Range(0,raw.Length).All(i=>!Known(raw,i))&&l.Observe().CountObservation==New_IniReadCountObservation.Unobserved&&l.Observe().ReadCount is null,"exception write count explicitly Unobserved, zero known bits are not untouched claim");C(!l.Observe().ParseEntered&&ini.Observe().Cursor==prior&&f.Observe().Cursor==(point=="loose-after-cursor-store"?input.Length:0),"no Parse or early cursor reset after throwing read");
   bool retry=l.Recovered_LoadIntoAtF56db8(ini,f);C(retry==(point!="loose-after-cursor-store"),"later direct call uses actual retained file cursor");f.Dispose();
  }
  using(var v=Source(new byte[]{0,65}))using(var p=new Recovered_KIniRecycle())
  {using var ini=p.Recovered_AcquireAtF59378();var f=Open(v);var l=new New_IniFileLoader(v,p);IniResourceSlice raw=default;l.Fault=(at,_,_,r)=>{if(at==Stage.Read)raw=r!.Value;};R<ArgumentException>(()=>l.Recovered_LoadIntoAtF56db8(ini,f),"NUL NEW domain after real read");C(l.Observe().ReadCount==2&&!l.Observe().ParseEntered&&Known(raw,0)&&Known(raw,1),"zero-valued physical byte is proven written by count, not byte diff");f.Dispose();}
  using(var v=Source(B("[S]\nA=1\nMalformed")))using(var p=new Recovered_KIniRecycle())
  {using var ini=p.Recovered_AcquireAtF59378();var f=Open(v);var l=new New_IniFileLoader(v,p);R<New_IniResourceRefusal>(()=>l.Recovered_LoadIntoAtF56db8(ini,f),"parser actual partial prefix");C(l.Observe().ParseEntered&&!l.Observe().ParseCompleted&&ini.Observe().Keys==1&&ini.Observe().Cursor==18,"valid parsed prefix and actual failing cursor retained");f.Dispose();}
  using(var v=Vfs.New_Construct(new[]{new Recovered_PakMount(0,"large",Make([0],8388609,0x20000000))},[]))using(var p=new Recovered_KIniRecycle())
  {using var ini=p.Recovered_AcquireAtF59378();ini.Recovered_LoadPlainAtF56db8(B("[P]\nA=1"));int prior=ini.Observe().Cursor;var f=Open(v);var l=new New_IniFileLoader(v,p);R<New_IniFileLoadRefusal>(()=>l.Recovered_LoadIntoAtF56db8(ini,f),"length bound after actual metadata Length");C(ini.Observe().Sections==0&&ini.Observe().ArenaBlocks==0&&ini.Observe().Cursor==prior&&ini.Observe().BlockSize==65536&&v.ObservePackageCache().DecodeAttempts==0&&l.Observe().Length==8388609,"bound after Clear/Length, before growth/read/decode");f.Dispose();}
  using(var v=Source(new byte[70000]))using(var p=new Recovered_KIniRecycle(new(MaxAggregateArenaBytes:65568)))
  {using var ini=p.Recovered_AcquireAtF59378();var f=Open(v);var l=new New_IniFileLoader(v,p);R<New_IniResourceRefusal>(()=>l.Recovered_LoadIntoAtF56db8(ini,f),"allocation refusal is NEW exception");C(ini.Observe().BlockSize==70004&&ini.Observe().ArenaBlocks==0&&ini.Observe().Used==0&&l.Observe().CountObservation==New_IniReadCountObservation.NotCalled,"block size update survives later allocation refusal");f.Dispose();}
 }
 static void ForeignDirectOwners()
 {
  using var boundFiles=Vfs.New_Construct([],[]);using var boundPool=new Recovered_KIniRecycle();using var actualFiles=Source(B("[Actual]\nA=5"),true);using var actualPool=new Recovered_KIniRecycle();
  var l=new New_IniFileLoader(boundFiles,boundPool);using var ini=actualPool.Recovered_AcquireAtF59378();var file=Open(actualFiles);
  C(l.Recovered_LoadIntoAtF56db8(ini,file)&&ini.Recovered_GetInteger("Actual"u8,"A"u8).Value==5,"direct API intentionally operates on actual passed owners");C(boundPool.Observe().BodiesCreated==0&&boundFiles.Observe().HeldBodies==0&&actualPool.Observe().InUse==1&&actualFiles.Observe().ActiveFiles==1,"direct method neither consumes bound owners nor releases passed leases");file.Dispose();
 }
 static void CleanupBridges()
 {
  using(var p=new Recovered_KIniRecycle())using(var other=new Recovered_KIniRecycle())
  {
   var a=p.Recovered_AcquireAtF59378();a.Recovered_LoadPlainAtF56db8(B("[S]\nK=V"));var body=a.BodyForTest;var block=body.ResourceState.Arena.Blocks[0]!;var raw=block.Bytes!;
   R<InvalidOperationException>(()=>a.New_DrainUnpublishedLease(other),"foreign INI cleanup owner");C(a.Observe().Keys==1&&!body.ResourceState.Destroyed,"foreign drain has no effects");a.Dispose();a.New_DrainUnpublishedLease(p);C(body.ResourceState.Destroyed&&p.Observe().Cached==0&&block.Bytes is null&&raw.All(x=>x==0),"current returned generation can be drained");a.New_DrainUnpublishedLease(p);
   var old=p.Recovered_AcquireAtF59378();old.Dispose();using var next=p.Recovered_AcquireAtF59378();next.Recovered_LoadPlainAtF56db8(B("[N]\nA=2"));R<ObjectDisposedException>(()=>old.New_DrainUnpublishedLease(p),"stale INI cleanup generation");C(next.Observe().Keys==1&&p.Observe().InUse==1,"later generation never drained");
  }
  using(var p=new Recovered_KIniRecycle())
  {
   var a=p.Recovered_AcquireAtF59378();var displaced=p.Recovered_AcquireAtF59378();a.Recovered_LoadPlainAtF56db8(B("[S]\nA=1"));displaced.Recovered_LoadPlainAtF56db8(B("[D]\nA=2"));
   p.ExchangeSeam=(at,n)=>{if(at!="return-before-xchg")return;if(n==0)p.SlotsForTest[0]=displaced.BodyForTest;else throw new Exception("after-current-body-slot-publication");};R<Exception>(()=>a.Dispose(),"current body already in slot before later exchange error");faults++;C(ReferenceEquals(p.SlotsForTest[0],a.BodyForTest),"actual xchg published current body");p.ExchangeSeam=null;a.New_DrainUnpublishedLease(p);C(p.Observe().Cached==0&&a.BodyForTest.ResourceState.Destroyed&&displaced.Observe().Keys==1,"target drain removes published slot and preserves displaced live body");displaced.Dispose();
  }
  foreach(bool package in new[]{false,true})using(var v=Source(B("[S]\nA=1"),package))using(var other=Source(B("x")))
  {
   var a=Open(v);R<InvalidOperationException>(()=>other.New_DrainUnpublishedLease(a),"foreign file cleanup owner");C(a.Observe().Open,"foreign drain unchanged");a.Dispose();v.New_DrainUnpublishedLease(a);C(a.Body.Retired&&!v.CopyRecycleIdentities(package).Any(x=>ReferenceEquals(x,a.Body)),"released current file removed from actual slot");
   var old=Open(v);old.Dispose();var next=Open(v);R<ObjectDisposedException>(()=>v.New_DrainUnpublishedLease(old),"stale file generation drain");C(next.Recovered_GetLength()==7&&v.Observe().ActiveFiles==1,"later actual file generation remains usable");next.Dispose();
  }
 }
 static void WrapperFailures()
 {
  foreach(var point in Enum.GetValues<Stage>().Where(x=>x!=Stage.None&&x!=Stage.IniRelease))
  {
   using var v=Source(B("[S]\nA=1\n"));using var p=new Recovered_KIniRecycle();var l=new New_IniFileLoader(v,p);var error=new Exception("stage "+point);bool fired=false;IniResourceBlock? block=null;byte[]? held=null;
   l.Fault=(at,_,_,r)=>{if(r is not null){block=r.Value.Block;held=block.Bytes;}if(at==point&&!fired){fired=true;throw error;}};
   C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"wrapper stage "+point)),"single wrapper error remains exact original object");faults++;C(fired&&!l.Observe().WrapperReturned&&p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0&&v.Observe().OpenLooseHandles==0,"all wrapper exceptional prefixes leave no unpublished resource");if(block is not null)C(block.Bytes is null&&block.Known is null&&held!.All(x=>x==0),"exception cleanup scrubs actual retained arena");l.Fault=null;
  }
  foreach(string point in new[]{"nominal-free","after-head-null","before-block-free","after-block-free","after-slot-null","after-used-zero","after-capacity-zero","after-count-zero"})
  {
   using var v=Source(B("[S]\nA=1\n"));using var p=new Recovered_KIniRecycle();var l=new New_IniFileLoader(v,p);var error=new Exception(point);bool armed=false,fired=false;Recovered_KIniLease? ini=null;IniResourceBlock? block=null;byte[]? bytes=null;
   l.Fault=(at,i,_,r)=>{if(i is not null)ini=i;if(r is not null){block=r.Value.Block;bytes=block.Bytes;}if(at==Stage.FileRelease){armed=true;throw new Exception("primary before FileRelease");}};
   p.Fault=(at,_)=>{if(armed&&at==point&&!fired){fired=true;throw error;}};
   var e=R<AggregateException>(()=>l.Recovered_OpenAtF56b28("/a"u8),"INI cleanup failure "+point);faults++;C(fired&&e.InnerExceptions.Count==2&&ReferenceEquals(e.InnerExceptions[1],error),"ordered operation then INI cleanup errors");C(ini!.BodyForTest.ResourceState.Destroyed&&p.Observe().InUse==0&&p.Observe().Cached==0&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"NEW targeted emergency drain after actual partial Clear");C(block!.Bytes is null&&bytes!.All(x=>x==0),"actual partial clear backing freed");p.Fault=null;l.Fault=null;
  }
  foreach(bool package in new[]{false,true})foreach(string point in package?new[]{"pack-close-id","pack-close-package","pack-close-cursor","pack-close-length","release-exchange","release-complete","body-retired"}:new[]{"loose-close-length","loose-handle-closed","loose-close-handle-null","release-exchange","release-complete","body-retired"})
  {
   using var v=Source(B("[S]\nA=1\n"),package);using var p=new Recovered_KIniRecycle();var l=new New_IniFileLoader(v,p);var error=new Exception(point);bool armed=false,fired=false;Recovered_NormalFileLease? file=null;Recovered_KIniLease? ini=null;
   var others=point=="body-retired"?Enumerable.Range(0,4).Select(_=>Open(v)).ToArray():[];
   l.Fault=(at,i,f,_)=>{if(at==Stage.FileRelease){file=f;ini=i;foreach(var other in others)other.Dispose();armed=true;}};
   v.Fault=(at,_,body)=>{if(armed&&ReferenceEquals(body,file!.Body)&&at==point&&!fired){fired=true;throw error;}};
   C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"FileRelease failure "+point)),"single failed file Release preserved");faults++;C(fired&&v.Observe().Terminal&&v.Observe().ActiveFiles==0&&v.Observe().OpenLooseHandles==0&&file!.Released&&file.Body.Retired,"targeted cleanup handles active/slot/released/retired prefixes");C(!v.CopyRecycleIdentities(package).Any(x=>ReferenceEquals(x,file!.Body)),"failed current file removed from actual recycle cell");C(p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&!l.Observe().WrapperReturned&&l.Observe().ParseCompleted,"parsed but unpublished INI really released");R<ObjectDisposedException>(()=>ini!.Observe(),"unpublished INI lease invalid after failed FileRelease");v.Fault=null;l.Fault=null;
  }
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle())
  {
   var l=new New_IniFileLoader(v,p);Exception primary=new("operation"),iniError=new("ini"),fileError=new("file");bool armed=false;
   l.Fault=(at,_,_,_)=>{if(at==Stage.Parse){armed=true;throw primary;}};p.Fault=(at,_)=>{if(armed&&at=="after-head-null")throw iniError;};v.Fault=(at,_,_)=>{if(armed&&at=="loose-close-length")throw fileError;};
   var e=R<AggregateException>(()=>l.Recovered_OpenAtF56b28("/a"u8),"all three errors");faults++;C(e.InnerExceptions.SequenceEqual(new[]{primary,iniError,fileError}),"explicit operation/INI/file ordering");C(p.Observe().LiveArenaBytes==0&&p.Observe().InUse==0&&v.Observe().ActiveFiles==0&&v.Observe().OpenLooseHandles==0,"both emergency drains actually executed");p.Fault=null;v.Fault=null;l.Fault=null;
  }
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle())
  {
   var l=new New_IniFileLoader(v,p);bool armed=false;var error=new Exception("normal short-read Release error");l.Fault=(at,_,f,_)=>{if(at==Stage.Read)f!.Recovered_Read(new byte[1],1);if(at==Stage.IniRelease)armed=true;};p.Fault=(at,_)=>{if(armed&&at=="after-head-null")throw error;};C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"normal false Release fails")),"normal false cannot swallow Release exception into null");faults++;C(p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0&&!l.Observe().WrapperReturned,"INI Release failure still releases file");p.Fault=null;l.Fault=null;
  }
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle(new(MaxInUseInstances:1)))
  {using var existing=p.Recovered_AcquireAtF59378();existing.Recovered_LoadPlainAtF56db8(B("[Keep]\nA=9"));var l=new New_IniFileLoader(v,p);R<New_IniResourceRefusal>(()=>l.Recovered_OpenAtF56b28("/a"u8),"actual INI acquire cap after file open");C(v.Observe().ActiveFiles==0&&p.Observe().InUse==1&&existing.Observe().Keys==1,"acquire failure closes file and preserves unrelated lease");}
  using(var v=Vfs.New_Construct(new[]{new Recovered_PakMount(0,"bad",Make([0],4,0x20000000))},[]))using(var p=new Recovered_KIniRecycle())
  {var l=new New_IniFileLoader(v,p);R<New_PackageCacheRefusal>(()=>l.Recovered_OpenAtF56b28("/a"u8),"strict delayed decode NEW exception");C(l.Observe().Length==4&&l.Observe().CountObservation==New_IniReadCountObservation.Unobserved&&!l.Observe().ParseEntered&&v.ObservePackageCache().DecodeAttempts==1&&v.Observe().ActiveFiles==0&&p.Observe().LiveArenaBytes==0,"strict decode happens at Read, never becomes normal false/Missing");}
  foreach(string point in new[]{"count-increment","after-target-copy","after-cursor-store"})
  {
   using var v=Source(B("[S]\nA=1"),true);using var p=new Recovered_KIniRecycle();var l=new New_IniFileLoader(v,p);var error=new Exception(point);bool fired=false;CacheFault(v,(at,_,_)=>{if(at==point&&!fired){fired=true;throw error;}});
   C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"actual lower cache fault")),"cache error preserved through composition");faults++;CacheFault(v,null);C(fired&&p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0&&l.Observe().CountObservation==New_IniReadCountObservation.Unobserved,"composed cache exception cleans actual INI/file");C(v.ObservePackageCache().TerminalFailure==(point=="count-increment"),"cache retains its exact own terminal policy");
  }
 }
 static void RemainingResourcePrefixes()
 {
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle())
  {
   using var ini=p.Recovered_AcquireAtF59378();ini.Recovered_LoadPlainAtF56db8(B("[P]\nPrior=long"));int cursor=ini.Observe().Cursor;var file=Open(v);var l=new New_IniFileLoader(v,p);var e=new Exception("seek-end");
   v.Fault=(at,_,_)=>{if(at=="loose-length-seek-end")throw e;};C(ReferenceEquals(e,R<Exception>(()=>l.Recovered_LoadIntoAtF56db8(ini,file),"Length partial seek")),"Length exception identity");faults++;v.Fault=null;
   C(file.Observe().Cursor==7&&ini.Observe().Cursor==cursor&&ini.Observe().ArenaBlocks==0&&ini.Observe().Sections==0&&l.Observe().Length is null,"Clear precedes Length exception; seek-end position survives");C(!l.Recovered_LoadIntoAtF56db8(ini,file)&&!l.Observe().ParseEntered,"later call sees actual EOF from failed restore");file.Dispose();
  }
  foreach(string point in new[]{"after-block-size","before-block-allocation","after-block-publish","after-reserve","after-section-link","after-key-link"})
  {
   using var v=Source(B("[S]\nA=1"));using var p=new Recovered_KIniRecycle();var l=new New_IniFileLoader(v,p);bool fired=false;var error=new Exception(point);IniResourceBlock? block=null;byte[]? bytes=null;
   p.Fault=(at,s)=>{if(at==point&&!fired){fired=true;block=s!.Arena.Blocks[0];bytes=block?.Bytes;throw error;}};
   C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"actual resource prefix")),"resource error exact identity");faults++;p.Fault=null;C(fired&&p.Observe().LiveArenaBytes==0&&p.Observe().InUse==0&&v.Observe().ActiveFiles==0,"allocation/parser prefix actual cleanup");if(block is not null)C(block.Bytes is null&&block.Known is null&&bytes!.All(x=>x==0),"held actual resource scrubbed");
  }
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle())
  {
   var other=Open(v);var otherHandle=other.Body.Handle!;var l=new New_IniFileLoader(v,p);Recovered_NormalFileLease? target=null;bool armed=false;var error=new Exception("only target close");
   l.Fault=(at,_,f,_)=>{if(at==Stage.FileRelease){target=f;armed=true;}};v.Fault=(at,_,b)=>{if(armed&&ReferenceEquals(b,target!.Body)&&at=="loose-close-length")throw error;};C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"targeted failed Release")),"target error propagates");faults++;
   C(v.Observe().ActiveFiles==1&&v.Observe().OpenLooseHandles==1&&otherHandle.Entry is not null&&!other.Body.Retired&&!other.Released,"NEW drain preserves unrelated active handle and namespace backing");v.Fault=null;l.Fault=null;v.Dispose();C(otherHandle.Entry is null&&other.Body.Retired,"later namespace disposal really releases preserved resource");
  }
  using(var v=Source(B("[S]\nA=1")))using(var p=new Recovered_KIniRecycle())
  {
   var prior=Enumerable.Range(0,4).Select(_=>p.Recovered_AcquireAtF59378()).ToArray();var l=new New_IniFileLoader(v,p);bool armed=false;Recovered_KIniLease? target=null;var error=new Exception("full pool deletion");
   l.Fault=(at,i,f,_)=>{if(at==Stage.Read)f!.Recovered_Read(new byte[1],1);if(at==Stage.IniRelease){target=i;foreach(var old in prior)old.Dispose();armed=true;}};p.Fault=(at,_)=>{if(armed&&at=="after-deleting-vptr")throw error;};C(ReferenceEquals(error,R<Exception>(()=>l.Recovered_OpenAtF56b28("/a"u8),"full cache deleting failure")),"full delete exception remains source-prefix failure");faults++;p.Fault=null;l.Fault=null;C(target!.BodyForTest.ResourceState.Destroyed&&p.Observe().Cached==4&&p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"already-destroyed current generation cleanup preserves four other cached bodies");
  }
 }
 static void Real(string settings,string goldenPath,string output)
 {
  byte[] archive=File.ReadAllBytes(settings);C(Sha(archive)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package identity");var pak=new Pak(archive);
  using var v=Vfs.New_Construct(new[]{new Recovered_PakMount(0,"original-settings_s.pak",pak)},[]);using var p=new Recovered_KIniRecycle();var loader=new New_IniFileLoader(v,p);IniResourceSlice raw=default;byte[]? held=null;string? inputHash=null;var stages=new List<string>();
  loader.Fault=(at,ini,file,r)=>{stages.Add(at.ToString());if(at==Stage.Read){raw=r!.Value;held=raw.Block.Bytes;C(v.ObservePackageCache().DecodeAttempts==0&&ini!.Observe().Used==10828&&file!.Recovered_GetLength()==10824,"real metadata, one length+4 arena allocation before first decode");}if(at==Stage.Parse){inputHash=Sha(r!.Value.Span[..10824].ToArray());C(ReferenceEquals(raw.Block,r.Value.Block),"original same arena read-to-parse identity");}};
  var lease=loader.Recovered_OpenAtF56b28(New_OwnedMomentumGeneralRule.OriginalPath)!;loader.Fault=null;var before=lease.Observe();var body=lease.BodyForTest;
  C(inputHash=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e"&&before.Sections==17&&before.Keys==152&&before.ClearCalls==1&&before.ArenaBlocks==1,"original package decoded once into real17/152 resource-owned parser");C(v.Observe().ActiveFiles==0&&v.ObservePackageCache().LiveBackingBytes==10824&&v.ObservePackageCache().DecodeAttempts==1,"file Release retains cache backing");
  using var owner=New_OwnedMomentumSpecified.New_LoadParsedOwnedReaderAndRelease(lease);C(owner.Observe().Stage==New_MomentumSpecifiedStage.LoopEnded&&owner.Observe().Rules==16&&owner.Observe().MappedWorldIds==464&&owner.Observe().MapWritesCompleted==464,"same actual parsed reader drives complete16/464 loop");C(p.Observe().Cached==1&&p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&raw.Block.Bytes is null&&raw.Block.Known is null&&held!.All(x=>x==0),"actual INI Release clears and returns original same body");
  using var golden=JsonDocument.Parse(File.ReadAllBytes(goldenPath));for(int i=0;i<16;i++)for(int j=0;j<14;j++)C(owner.ReadRuleDword(i,j*4)==golden.RootElement.GetProperty("RuleDwords")[i][j].GetInt32(),"all original rule bytes equal frozen oracle");
  var bindings=new List<object>();foreach(var entry in golden.RootElement.GetProperty("Bindings").EnumerateArray()){int id=entry.GetProperty("Id").GetInt32(),expected=entry.GetProperty("ActualIndex").GetInt32();C(owner.TryGetWorldRuleIndex(id,out int actual)&&actual==expected,"every original binding agrees");bindings.Add(new{Id=id,ActualIndex=actual});}
  var view=owner.BorrowRule(0);using var again=p.Recovered_AcquireAtF59378();C(ReferenceEquals(body,again.BodyForTest)&&again.Observe().Generation==before.Generation+1,"same body actual new generation");again.Recovered_LoadPlainAtF56db8(B("[New]\nA=1"));C(view.ReadDword(0)==owner.ReadRuleDword(0,0)&&owner.Observe().Rules==16,"independent result survives input reuse");R<ObjectDisposedException>(()=>lease.Observe(),"original generation cannot revive");
  File.WriteAllText(output,JsonSerializer.Serialize(new{schemaVersion=1,InputSha256=inputHash,Sections=before.Sections,Keys=before.Keys,RawAllocationBytes=raw.Length,ParseClearCalls=before.ClearCalls,Stages=stages,RuleDwords=Enumerable.Range(0,16).Select(owner.CopyRule).ToArray(),Bindings=bindings,ReturnedSameBody=ReferenceEquals(body,again.BodyForTest),GenerationDelta=again.Observe().Generation-before.Generation,FileCacheBytes=v.ObservePackageCache().LiveBackingBytes,WholeNativeLoaderCompleted=owner.Observe().WholeNativeLoaderCompleted,PlayerGateImplemented=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] args)
 {if(args.Length!=3)throw new ArgumentException("settings_s.pak, frozen specified JSON, output");NormalAndSameSlice();MissingEmptyAndShort();DirectExceptionsAndDomains();ForeignDirectOwners();CleanupBridges();WrapperFailures();RemainingResourcePrefixes();Real(args[0],args[1],args[2]);Console.WriteLine($"PASS: {checks} assertions; {faults} deterministic exceptional prefixes; same-arena file load and original17/152 ->16/464 ->Release/reuse");}
}
