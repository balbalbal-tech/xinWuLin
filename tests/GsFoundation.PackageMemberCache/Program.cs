using System.Buffers.Binary;using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.GS;using Jianxia2.Server.GS.PackageMemberCache;
using Cache=Jianxia2.Server.GS.PackageMemberCache.New_OwnedPackageMemberCache;
using Pak=Jianxia2.GS.Recovered_KapkArchive;
internal static class Program
{
 static int checks;
 static void C(bool ok,string why){checks++;if(!ok)throw new Exception("FAIL: "+why);}
 static T R<T>(Action action,string why)where T:Exception{try{action();}catch(Exception e){if(e is T t){checks++;return t;}throw new Exception("Wrong exception: "+why+" / "+e.GetType().Name,e);}throw new Exception("Expected "+typeof(T).Name+": "+why);}
 static byte[] B(string s)=>Encoding.ASCII.GetBytes(s);
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static void U(byte[] b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),v);
 static Pak Make(params (uint id,byte[] bytes,uint? decoded,uint flags)[] rows)
 {
  rows=rows.OrderBy(x=>x.id).ToArray();int index=32+rows.Sum(x=>x.bytes.Length);var raw=new byte[index+rows.Length*16];"KAPK"u8.CopyTo(raw);U(raw,4,(uint)rows.Length);U(raw,8,(uint)index);U(raw,12,32);int cursor=32;
  for(int i=0;i<rows.Length;i++){var e=rows[i];e.bytes.CopyTo(raw,cursor);U(raw,index+i*16,e.id);U(raw,index+i*16+4,(uint)cursor);U(raw,index+i*16+8,e.decoded??(uint)e.bytes.Length);U(raw,index+i*16+12,e.flags|(uint)e.bytes.Length);cursor+=e.bytes.Length;}
  U(raw,16,Pak.Crc32(raw.AsSpan(index)));return new(raw);
 }
 static Pak Stored(int count=15)=>Make(Enumerable.Range(1,count).Select(i=>((uint)i,new byte[]{(byte)i,(byte)(i+40),(byte)(i+80)},(uint?)null,0u)).ToArray());
 static Recovered_CachedPackageMember M(Cache c,int package,uint id){try{return c.Recovered_FindMemberAtF82938(package,id)??throw new Exception("missing test member");}catch(Exception e){throw new Exception("FAIL: selected metadata must not decode content",e);}}
 static byte[] Read(Cache c,Recovered_CachedPackageMember m,int n){byte[] b=new byte[n];C(c.Recovered_ReadAtF831b0(m,b,n)==n,"complete requested copy");return b;}
 static void Basics()
 {
  using var c=Cache.New_Construct(new[]{Stored()});C(c.Observe().Count==0&&c.Observe().InitializeFlag==1&&c.Observe().LiveBackingBytes==0,"actual BSS-derived count then init flag");
  for(int i=0;i<10;i++){var s=c.ObserveSlot(i);C(!s.DataReferencePresent&&s.Id==0&&s.Length==0&&s.PackageIndex==0&&s.DirectoryIndex==0&&s.Usage==0&&s.FragmentCount==0&&!s.FragmentTableReferencePresent,"all ten actual initial slots zero");}
  C(c.Recovered_FindMemberAtF82938(0,0) is null&&c.Recovered_FindMemberAtF82938(0,100) is null&&c.Observe().DecodeAttempts==0,"zero/absent ID metadata lookup never decodes");
  using var m=M(c,0,1);var meta=m.Observe();C(meta.Hint==-1&&meta.Cursor==0&&meta.Length==3&&meta.DirectoryIndex==0&&c.Observe().DecodeAttempts==0,"cold metadata before decode");
  var target=Enumerable.Repeat((byte)0xa5,9).ToArray();C(c.Recovered_ReadAtF831b0(m,target,2)==2,"cold partial read");C(target.Take(2).SequenceEqual(new byte[]{1,41})&&target.Skip(2).All(x=>x==0xa5),"only requested prefix written");
  C(m.Observe().Cursor==2&&m.Observe().Hint==0&&c.Observe().Count==1&&c.Observe().LiveBackingBytes==3&&c.Observe().DecodeAttempts==1,"actual cache data and source descriptor updated");
  var slot=c.SlotsForTest[0];var backing=slot.Data!;byte[] held=backing.Bytes!;var view=c.BorrowSlot(0);var defensive=view.CopyBytes();defensive[0]=99;C(view.CopyBytes()[0]==1,"cache view defensive copy");
  Array.Fill(target,(byte)0x5a);C(c.Recovered_ReadAtF831b0(m,target,4)==1&&target[0]==81&&target.Skip(1).All(x=>x==0x5a),"short read writes available prefix only");C(m.Observe().Cursor==3,"short read advances cursor by actual returned/copied count before a later EOF call");
  Array.Fill(target,(byte)0x33);C(c.Recovered_ReadAtF831b0(m,target,4)==0&&target.All(x=>x==0x33)&&m.Observe().Cursor==3,"package EOF zero with no writes");
  C(c.Recovered_ReadAtF831b0(m,Span<byte>.Empty,0)==0&&c.ObserveSlot(0).Usage==uint.MaxValue,"EOF lookup still refreshes usage");
  m.Dispose();C(c.Observe().LiveBackingBytes==3&&ReferenceEquals(c.SlotsForTest[0].Data,backing)&&view.CopyBytes().Length==3,"member release leaves actual cache backing alive");R<ObjectDisposedException>(()=>m.Observe(),"released descriptor invalid");
  using var hot=M(c,0,1);C(hot.Observe().Hint==0&&hot.Observe().Cursor==0&&c.Observe().DecodeAttempts==1,"hot metadata creates independent cursor without decode");C(Read(c,hot,3).SequenceEqual(new byte[]{1,41,81})&&c.Observe().DecodeAttempts==1,"hot copy reuses same actual backing");
  c.Dispose();C(c.Observe().Count==0&&c.Observe().InitializeFlag==0&&c.Observe().LiveBackingBytes==0&&c.ArchivesForTest is null,"source shutdown count/flag and NEW archive refs dropped");C(held.All(x=>x==0)&&backing.Bytes is null,"actual backing scrub/drop on shutdown");R<ObjectDisposedException>(()=>view.CopyBytes(),"retained view invalid after disposal");R<ObjectDisposedException>(()=>hot.Observe(),"held metadata cannot revive disposed cache");hot.Dispose();c.Dispose();
 }
 static void IdHintMetadata()
 {
  using var c=Cache.New_Construct(new[]{Make((77u,B("AAA"),null,0u)),Make((77u,B("BBBBB"),null,0u))});
  using var oldOther=M(c,1,77);C(oldOther.Observe().PackageIndex==1&&oldOther.Observe().Length==5,"metadata descriptor may precede another cache fill");
  using var first=M(c,0,77);Read(c,first,3);using var warmOther=M(c,1,77);C(warmOther.Observe().PackageIndex==0&&warmOther.Observe().Length==3,"ID-only lookup returns actual cached package metadata");C(Encoding.ASCII.GetString(Read(c,warmOther,3))=="AAA","warm same-ID reads cached other archive, not archive/id key");
  byte[] outp=Enumerable.Repeat((byte)0x9a,7).ToArray();C(c.Recovered_ReadAtF831b0(oldOther,outp,5)==0&&outp.All(x=>x==0x9a)&&oldOther.Observe().Hint==0&&oldOther.Observe().Cursor==0,"hint written before package metadata mismatch returns zero");C(c.ObserveSlot(0).Usage==uint.MaxValue,"mismatch still executes hit usage store");
  foreach(string kind in new[]{"package","index","length"})
  {
   using var m=M(c,0,77);if(kind=="package")m.PackageIndex=1;else if(kind=="index")m.DirectoryIndex=1;else m.Length=2;
   m.Cursor=-3;Array.Fill(outp,(byte)0x9a);C(c.Recovered_ReadAtF831b0(m,outp,2)==0&&m.Cursor==-3&&outp.All(x=>x==0x9a),"metadata checks precede negative cursor normalization: "+kind);
  }
  using var real=M(c,0,77);real.Hint=9;real.Cursor=-8;C(c.Recovered_ReadAtF831b0(real,outp,1)==1&&real.Cursor==1&&real.Hint==0&&outp[0]==65,"stale hint falls back to ID linear lookup then negative cursor0");real.Cursor=999;C(c.Recovered_ReadAtF831b0(real,outp,2)==0&&real.Cursor==3,"past EOF normalizes to length");
  using var other=Cache.New_Construct(new[]{Stored()});R<ArgumentException>(()=>other.Recovered_ReadAtF831b0(real,outp,1),"foreign descriptor refused");
  using var fresh=M(c,0,77);int usage=c.Observe().Count;R<ArgumentOutOfRangeException>(()=>c.Recovered_ReadAtF831b0(fresh,new byte[1],2),"bounded target capacity");C(fresh.Cursor==0&&c.Observe().Count==usage,"precondition refuses before source reads");
 }
 static void Replacement()
 {
  using var c=Cache.New_Construct(new[]{Stored(15)});var held=new List<(PackageCacheBacking holder,byte[] bytes)>();
  for(uint id=1;id<=10;id++){using var m=M(c,0,id);Read(c,m,3);held.Add((c.SlotsForTest[id-1].Data!,c.SlotsForTest[id-1].Data!.Bytes!));}
  C(c.Observe().Count==10&&c.Observe().LiveBackingBytes==30&&c.Observe().PeakBackingBytes==30,"exact ten backed slots");
  var stale=c.BorrowSlot(0);var sequence=new List<string>();c.Fault=(at,_,_)=>sequence.Add(at);using var eleventh=M(c,0,11);Read(c,eleventh,3);c.Fault=null;
  C(eleventh.Hint==0&&c.Observe().Count==10&&c.ObserveSlot(0).Id==11,"equal post-decay minima choose first slot");for(int i=1;i<10;i++)C(c.ObserveSlot(i).Usage==uint.MaxValue-1,"each nonzero old usage decayed once");C(c.ObserveSlot(0).Usage==uint.MaxValue,"new item usage max");
  C(held[0].holder.Bytes is null&&held[0].bytes.All(x=>x==0)&&c.Observe().PeakBackingBytes==33,"pending allocation exists before actual victim release");R<ObjectDisposedException>(()=>stale.CopyBytes(),"view generation invalidated on eviction");
  string[] required={"decoded-pending","decay-0","victim-selected","before-data-free","after-data-free","after-data-null","clear-id","clear-length","clear-usage","clear-package","clear-fragment-count","publish-data","publish-id","publish-length","publish-package","publish-directory","publish-usage","publish-fragment-count","publish-null-fragment-table","insert-hint-written","before-target-copy","after-target-copy","after-cursor-store"};
  int previous=-1;foreach(string point in required){int at=sequence.IndexOf(point);C(at>previous,"exact release/publication/copy source order: "+point);previous=at;}
  using(var second=M(c,0,12))Read(c,second,3);C(c.ObserveSlot(1).Id==12,"next oldest tie picks slot1");
  using(var refresh=M(c,0,3))C(refresh.Hint==2,"lookup alone refreshes actual usage");C(c.ObserveSlot(2).Usage==uint.MaxValue,"metadata hit marks max");using(var third=M(c,0,13))Read(c,third,3);C(c.ObserveSlot(3).Id==13,"refreshed slot protected while earliest smaller value replaced");
  // Explicit source clear retains +0x14 directory index and leaves count alone.
  int index=c.ObserveSlot(1).DirectoryIndex;var data=c.SlotsForTest[1].Data!;var bytes=data.Bytes!;c.ClearSlot(1);var cleared=c.ObserveSlot(1);
  C(cleared.DirectoryIndex==index&&cleared.PackageIndex==-1&&cleared.Id==0&&cleared.Length==0&&cleared.Usage==0&&c.Observe().Count==10,"source clear retains directory ordinal and source count");C(bytes.All(x=>x==0)&&data.Bytes is null,"clear releases real allocation");
  using var fourth=M(c,0,14);Read(c,fourth,3);C(fourth.Hint==1,"zero-usage hole is first minimum; decrement saturates at zero");
 }
 static void ZeroAndDecode()
 {
  using var c=Cache.New_Construct(new[]{Make((1u,B("data"),null,0u),(2u,[],null,0u),(3u,new byte[]{0},4,0x20000000u),(4u,new byte[8],0,0x10000000u))});
  using var m=M(c,0,1);C(c.Recovered_ReadAtF831b0(m,Span<byte>.Empty,0)==0&&c.Observe().DecodeAttempts==1&&c.Observe().Count==1&&m.Cursor==0,"zero request before EOF still fills cache then copies zero");
  using var empty=M(c,0,2);C(c.Recovered_ReadAtF831b0(empty,Span<byte>.Empty,0)==0&&empty.Cursor==0&&c.Observe().Count==2,"zero-length entry owns a concrete NEW zero-length allocation");
  using var bad=M(c,0,3);C(bad.Length==4&&c.Observe().DecodeAttempts==2,"malformed compressed data accepted as metadata only");byte[] target=Enumerable.Repeat((byte)0xa5,8).ToArray();var error=R<New_PackageCacheRefusal>(()=>c.Recovered_ReadAtF831b0(bad,target,4),"strict decoder is not original read0");C(error.Boundary.Contains("strict decoder")&&bad.Hint==-1&&c.Observe().Count==2&&target.All(x=>x==0xa5),"rejected decode occurs before cache insertion or target writes");
  using var fragmented=M(c,0,4);long before=c.Observe().DecodeAttempts;R<New_PackageCacheRefusal>(()=>c.Recovered_ReadAtF831b0(fragmented,target,0),"fragment path explicitly unsupported");C(c.Observe().DecodeAttempts==before,"unsupported branch never runs decoder");
  using var budget=Cache.New_Construct(new[]{Stored()},new(MaxMemberBytes:8,MaxOwnedAndPendingBytes:3));using var first=M(budget,0,1);Read(budget,first,3);using var next=M(budget,0,2);R<New_PackageCacheRefusal>(()=>budget.Recovered_ReadAtF831b0(next,target,3),"NEW budget before second allocation");C(budget.Observe().Count==1&&budget.Observe().LiveBackingBytes==3&&next.Hint==-1&&target.All(x=>x==0xa5),"budget preserves cache and hint prefix without native0");
 }
 static void FullPendingBudget()
 {
  using var cache=Cache.New_Construct(new[]{Stored()},new(MaxMemberBytes:8,MaxOwnedAndPendingBytes:30));
  for(uint i=1;i<=10;i++){using var m=M(cache,0,i);Read(cache,m,3);}
  var held=cache.SlotsForTest.Select(s=>s.Data!.Bytes!).ToArray();using var next=M(cache,0,11);byte[] target=Enumerable.Repeat((byte)0x92,3).ToArray();
  R<New_PackageCacheRefusal>(()=>cache.Recovered_ReadAtF831b0(next,target,3),"pending replacement allocation precedes victim free");
  C(cache.Observe().Count==10&&cache.Observe().LiveBackingBytes==30&&cache.Observe().DecodeAttempts==10,"full budget refusal before decode, decay or eviction");
  for(int i=0;i<10;i++)C(ReferenceEquals(held[i],cache.SlotsForTest[i].Data!.Bytes)&&cache.ObserveSlot(i).Usage==uint.MaxValue,"all old backing and source usage survive refusal");
  C(next.Observe().Hint==-1&&target.All(x=>x==0x92),"failed replacement retains hint write and untouched target");
 }
 static void Faults()
 {
  foreach(string point in new[]{"before-decode","decoded-pending","count-increment","publish-data","publish-id","publish-length","publish-package","publish-directory","publish-usage","publish-fragment-count","publish-null-fragment-table","insert-hint-written","before-target-copy","after-target-copy","after-cursor-store"})
  {
   var c=Cache.New_Construct(new[]{Stored()});using var m=M(c,0,1);byte[] target=Enumerable.Repeat((byte)0x5a,6).ToArray();PackageCacheBacking? captured=null;byte[]? bytes=null;bool fired=false;
   c.Fault=(at,cache,_)=>{if(at=="decoded-pending"){captured=cache.PendingForTest;bytes=captured!.Bytes;}if(at==point&&!fired){fired=true;throw new New_PackageCacheRefusal(at,"NEW injected cache boundary failure");}};
   R<New_PackageCacheRefusal>(()=>c.Recovered_ReadAtF831b0(m,target,3),point);C(fired,"fault reached");c.Fault=null;
   bool copied=point is "after-target-copy" or "after-cursor-store";C(target.Take(3).SequenceEqual(copied?new byte[]{1,41,81}:new byte[]{0x5a,0x5a,0x5a})&&target.Skip(3).All(x=>x==0x5a),"actual target prefix after exceptional boundary");C(m.Cursor==(point=="after-cursor-store"?3:0),"cursor store follows full actual copy");
   bool partial=point.StartsWith("publish-")||point=="count-increment";C(c.Observe().TerminalFailure==partial,"only partial cache publication becomes terminal");
   if(point=="count-increment")C(c.Observe().Count==1&&!c.ObserveSlot(0).DataReferencePresent&&c.Observe().LiveBackingBytes==0,"count increment retained, unpublished pending backing freed");
   if(partial){C(m.Observe().Hint==-1,"terminal member still exposes actual failure-prefix metadata");R<InvalidOperationException>(()=>c.Recovered_FindMemberAtF82938(0,2),"partial cache cannot report further normal success");}
   c.Dispose();C(c.Observe().LiveBackingBytes==0&&c.ArchivesForTest is null,"failure disposal drains actual buffers and archive refs");if(captured is not null)C(captured.Bytes is null&&bytes!.All(x=>x==0),"retained pending/published backing scrubbed and dropped");
  }
  foreach(string point in new[]{"decay-0","decay-next","victim-selected","before-data-free","after-data-free","after-data-null","clear-id","clear-length","clear-usage","clear-package","clear-fragment-count"})
  {
   var c=Cache.New_Construct(new[]{Stored()});for(uint i=1;i<=10;i++){using var m=M(c,0,i);Read(c,m,3);}var held=c.SlotsForTest.Select(s=>(s.Data!,s.Data!.Bytes!)).ToArray();using var last=M(c,0,11);bool fired=false;PackageCacheBacking? pending=null;byte[]? pbytes=null;
   c.Fault=(at,cache,_)=>{if(at=="decoded-pending"){pending=cache.PendingForTest;pbytes=pending!.Bytes;}if(at==point&&!fired){fired=true;throw new New_PackageCacheRefusal(at,"NEW replacement boundary failure");}};
   R<New_PackageCacheRefusal>(()=>c.Recovered_ReadAtF831b0(last,new byte[3],3),point);C(fired&&c.Observe().TerminalFailure&&last.Hint==-1,"replacement partial prefix terminal and descriptor hint not prematurely updated");
   if(point=="after-data-free")C(c.ObserveSlot(0).DataReferencePresent&&!c.ObserveSlot(0).BackingAccessible,"real free occurs before slot pointer null");
   C(pending!.Bytes is null&&pbytes!.All(x=>x==0),"unpublished replacement backing actually released");c.Fault=null;c.Dispose();foreach(var (b,raw) in held)C(b.Bytes is null&&raw.All(x=>x==0),"terminal replacement drains every retained backing");
  }
  foreach(string point in new[]{"before-data-free","after-data-free","after-data-null","clear-id","clear-length","clear-usage","clear-package","clear-fragment-count","shutdown-count-zero","shutdown-flag-zero"})
  {
   var c=Cache.New_Construct(new[]{Stored()});for(uint i=1;i<=3;i++){using var m=M(c,0,i);Read(c,m,3);}var held=c.SlotsForTest.Take(3).Select(s=>(s.Data!,s.Data!.Bytes!)).ToArray();bool fired=false;c.Fault=(at,_,_)=>{if(at==point&&!fired){fired=true;throw new New_PackageCacheRefusal(at,"NEW shutdown failure");}};
   R<New_PackageCacheRefusal>(()=>c.Dispose(),point);C(fired&&c.Observe().Disposed&&c.Observe().LiveBackingBytes==0,"NEW teardown still drains later owned buffers and reports error");foreach(var (b,raw) in held)C(b.Bytes is null&&raw.All(x=>x==0),"failed shutdown actual cleanup");c.Dispose();
  }
 }
 static void Real(string path,string output)
 {
  byte[] input=File.ReadAllBytes(path);C(Sha(input)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original archive hash");var pak=new Pak(input);uint id=Pak.FilenameHash("\\settings\\player\\momentum.ini"u8);using var cache=Cache.New_Construct(new[]{pak});using var member=M(cache,0,id);var meta=member.Observe();C(meta.DirectoryIndex==842&&meta.Length==10824&&cache.Observe().DecodeAttempts==0,"original entry length before any Extract");
  byte[] target=Enumerable.Repeat((byte)0xcc,10832).ToArray();int first=cache.Recovered_ReadAtF831b0(member,target.AsSpan(0),13);int rest=cache.Recovered_ReadAtF831b0(member,target.AsSpan(first),10824-first);C(first==13&&rest==10811&&member.Cursor==10824&&target.Skip(10824).All(x=>x==0xcc),"two actual reads preserve tail");C(Sha(target[..10824])=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e","complete original bytes");C(cache.Observe().DecodeAttempts==1&&cache.Observe().LiveBackingBytes==10824,"actual real cache retains one decoded backing");
  var view=cache.BorrowSlot(member.Hint);var backing=cache.SlotsForTest[member.Hint].Data!;byte[] raw=backing.Bytes!;member.Dispose();C(cache.Observe().LiveBackingBytes==10824&&view.CopyBytes().SequenceEqual(target[..10824]),"release real descriptor preserves original cached data");
  using var again=M(cache,0,id);byte[] copy=Read(cache,again,10824);C(copy.SequenceEqual(target[..10824])&&cache.Observe().DecodeAttempts==1,"hot original read does not decode again");var before=cache.Observe();cache.Dispose();C(raw.All(x=>x==0)&&backing.Bytes is null&&cache.Observe().InitializeFlag==0,"original-data backing truly freed on shutdown");
  File.WriteAllText(output,JsonSerializer.Serialize(new{schemaVersion=1,FileId=id,DirectoryIndex=meta.DirectoryIndex,Length=meta.Length,DecodedSha256=Sha(copy),Reads=new[]{first,rest},BeforeDispose=before,AfterDispose=cache.Observe(),WholeFileOpenImplemented=false,PlayerGateImplemented=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] args){if(args.Length!=2)throw new ArgumentException("settings_s.pak and result path required");Basics();IdHintMetadata();Replacement();ZeroAndDecode();FullPendingBudget();Faults();Real(args[0],args[1]);Console.WriteLine($"PASS: {checks} assertions; actual ten-slot cache, deferred reads, source-order replacement and resource cleanup");}
}
