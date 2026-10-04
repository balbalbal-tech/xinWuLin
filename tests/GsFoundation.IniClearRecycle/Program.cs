using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Recovered.GS.Configuration;using Jianxia2.GS;using Jianxia2.Server.GS.Files;
internal static class Program
{
 static int checks;static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
 static void C(bool b,string s){checks++;if(!b)throw new Exception("FAIL: "+s);}
 static void R<T>(Action f,string s)where T:Exception{try{f();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name+": "+s);}
 static string Read(Recovered_IIniRead x,string s,string k)=>Encoding.ASCII.GetString(x.Recovered_GetString(A(s),A(k)).Recovered_CopyBytes());
 static void Core()
 {
  using var p=new Recovered_KIniRecycle();var a=p.Recovered_AcquireAtF59378();var body=a.BodyForTest;var state=body.ResourceState;
  C(a.Observe().Cursor==0&&a.Observe().BlockSize==65536&&a.Observe().ArenaBlocks==0,"fresh constructor state");
  byte[] raw=A("[s]\r\nx=11,22\r\nx=33,44\ny=7\n[empty]\n");IniResourceSlice? retainedOldValue=null;p.Fault=(at,o)=>{if(at=="after-key-link"&&retainedOldValue is null)retainedOldValue=o!.Head!.Head!.Value;};a.Recovered_LoadPlainAtF56db8(raw);p.Fault=null;
  C(Read(a,"s","x")=="33,44"&&Read(a,"s","y")=="7","actual duplicate last assignment");C(a.Recovered_SectionExists("empty"u8)==0,"empty heading never creates node");
  var s=state.Head!;var k=s.Head!;C(k.Next is not null&&k.Next.Next is null,"actual linked key nodes");
  C(retainedOldValue.HasValue&&retainedOldValue.Value.Span.SequenceEqual("11,22\0"u8),"specific overwritten value allocation physically retained until bulk clear");
  C(s.Node.Length==56&&k.Node.Length==32&&s.Node.Offset<k.Node.Offset,"actual node allocation bounds");
  C(k.Node.Span[0]!=0||k.Node.Span[1]!=0||k.Node.Span[2]!=0||k.Node.Span[3]!=0,"actual hash bytes written");
  for(int i=4;i<8;i++){int n=32+k.Node.Offset+i;C((k.Node.Block.Known![n>>3]&(1<<(n&7)))==0,"node padding stays unknown");}
  int first=88,second=99;C(a.Recovered_GetIntegerPair("s"u8,"x"u8,ref first,ref second)==1&&first==33&&second==44,"unchanged getter executes on owned backing");
  var copy=a.Recovered_GetString("s"u8,"x"u8);var block=state.Arena.Blocks[0]!;var retained=block.Bytes!;int cursor=state.Cursor;
  var sequence=new List<string>();p.Fault=(point,_)=>sequence.Add(point);a.Recovered_ClearAtF572d0();p.Fault=null;
  C(sequence.Take(8).All(x=>x=="nominal-free"),"2 key triples then section pair traversed");
  C(sequence[8]=="after-head-null"&&sequence[9]=="before-block-free"&&sequence[10]=="after-block-free"&&sequence[11]=="after-slot-null","actual clear source order");
  C(sequence[^3]=="after-used-zero"&&sequence[^2]=="after-capacity-zero"&&sequence[^1]=="after-count-zero","counter reset order");
  C(retained.All(x=>x==0)&&block.Bytes is null&&block.Known is null,"actual NEW scrub and drop");C(state.Cursor==cursor&&state.Arena.BlockSize==65536,"Clear retains cursor/blockSize");
  C(a.Recovered_SectionExists("s"u8)==0&&Encoding.ASCII.GetString(copy.Recovered_CopyBytes())=="33,44","borrowed body cleared while defensive copied result survives");
  a.Dispose();R<ObjectDisposedException>(()=>Read(a,"s","x"),"returned lease invalid");var b=p.Recovered_AcquireAtF59378();C(ReferenceEquals(body,b.BodyForTest),"same real KIniFile instance reused");C(b.Observe().Cursor==cursor,"acquire does not reconstruct/reset");
  b.Recovered_LoadPlainAtF56db8(A("z=5"));C(Read(b,"MAIN","z")=="5"&&b.Observe().Cursor==4,"unterminated final line and cursor+1");R<ObjectDisposedException>(()=>a.Observe(),"stale generation never revives");b.Dispose();a.Dispose();
 }
 static void Arena()
 {
  using var p=new Recovered_KIniRecycle();using var lease=p.Recovered_AcquireAtF59378();var s=lease.BodyForTest.ResourceState;
  var a=s.Arena.Allocate(3);a.CopyCString("ab"u8);var b=s.Arena.Allocate(1);C(b.Offset==3,"no native alignment inserted");
  var old=s.Arena.Blocks[0]!.Bytes!;s.Arena.Allocate(70000);C(s.Arena.Count==2&&s.Arena.BlockSize==70000&&s.Arena.Capacity==70000&&s.Arena.Used==70000,"larger request grows retained blockSize");
  s.Clear();C(old.All(x=>x==0)&&s.Arena.BlockSize==70000,"bulk clear preserves larger future block size");s.Arena.Allocate(1);C(s.Arena.Capacity==70000,"reuse actually allocates retained preferred size");s.Clear();
  for(int i=0;i<10;i++)s.Arena.Allocate(70000);C(s.Arena.Count==10,"source max10 backing blocks");
  R<New_IniResourceRefusal>(()=>s.Arena.Allocate(80000),"source10-block boundary");C(s.Arena.BlockSize==80000&&s.Arena.Count==10&&s.Arena.Used==70000,"blockSize write retained before later growth refusal");
  using var small=new Recovered_KIniRecycle(new(65568,2));using var l=small.Recovered_AcquireAtF59378();var st=l.BodyForTest.ResourceState;st.Arena.Allocate(65536);
  R<New_IniResourceRefusal>(()=>st.Arena.Allocate(90000),"NEW aggregate budget");C(st.Arena.BlockSize==90000&&st.Arena.Count==1&&small.Observe().LiveArenaBytes==65568,"budget keeps pre-refusal effects");
 }
 static void Pool()
 {
  using var p=new Recovered_KIniRecycle();var leases=Enumerable.Range(0,5).Select(_=>p.Recovered_AcquireAtF59378()).ToArray();
  for(int i=0;i<5;i++)leases[i].Recovered_LoadPlainAtF56db8(A("[s]\nk="+i));var bodies=leases.Select(x=>x.BodyForTest).ToArray();
  for(int i=0;i<5;i++)leases[i].Dispose();C(p.Observe().Cached==4&&p.Observe().BodiesDestroyed==1&&p.Observe().LiveArenaBytes==0,"four cache slots, fifth really destroyed");
  var s=bodies[4].ResourceState;C(s.Destroyed&&s.SymbolicVptr=="IIniFile"&&s.ClearCalls==3&&s.Arena.ClearCalls==4,"full-cache repeated Clear/destructor order");
  var again=Enumerable.Range(0,4).Select(_=>p.Recovered_AcquireAtF59378()).ToArray();for(int i=0;i<4;i++)C(ReferenceEquals(again[i].BodyForTest,bodies[i]),"source slot scan order reuse");
  foreach(var l in again)l.Dispose();p.Dispose();C(p.Observe().Cached==0&&p.Observe().BodiesDestroyed==5,"pool destructor drains all slots");R<ObjectDisposedException>(()=>p.Recovered_AcquireAtF59378(),"disposed pool");
  using var cap=new Recovered_KIniRecycle(new(MaxInUseInstances:1));using var only=cap.Recovered_AcquireAtF59378();R<New_IniResourceRefusal>(()=>cap.Recovered_AcquireAtF59378(),"NEW in-use cap");
  using var race=new Recovered_KIniRecycle();var a=race.Recovered_AcquireAtF59378();var b=race.Recovered_AcquireAtF59378();var ab=a.BodyForTest;var bb=b.BodyForTest;a.Dispose();
  race.SlotsForTest[1]=race.SlotsForTest[0];race.SlotsForTest[0]=null;bool moved=false;
  race.ExchangeSeam=(phase,i)=>{if(phase=="return-before-xchg"&&i==0&&!moved){moved=true;race.SlotsForTest[0]=race.SlotsForTest[1];race.SlotsForTest[1]=null;}};
  b.Dispose();race.ExchangeSeam=null;C(ReferenceEquals(race.SlotsForTest[0],bb)&&ReferenceEquals(race.SlotsForTest[1],ab),"xchg carries displaced same instance to next slot");
  moved=false;race.ExchangeSeam=(phase,i)=>{if(phase=="acquire-before-xchg"&&i==0&&!moved){moved=true;race.SlotsForTest[2]=race.SlotsForTest[0];race.SlotsForTest[0]=null;}};
  using var c=race.Recovered_AcquireAtF59378();race.ExchangeSeam=null;C(ReferenceEquals(c.BodyForTest,ab)&&ReferenceEquals(race.SlotsForTest[2],bb),"acquire xchg null continues next slot");
 }
 static void Getters()
 {
  var inputs=new[]{"", "[none]\n", "a=1\rb=2\n", "[s]\nk=1,2\nk=999\n", "[s]\nk=2147483648,777", "[s]\nk=abc, def", "[s]\nk="+new string(' ',62)+",9", "["+new string('x',80)+"]\nk=3"};
  foreach(string text in inputs)
  {
   using var p=new Recovered_KIniRecycle();using var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(A(text));var old=new KIniFile(A(text));
   foreach(var sn in new[]{"MAIN","s","none",new string('x',61)})foreach(var key in new[]{"a","b","k","missing"})
   {
    C(l.Recovered_SectionExists(A(sn))==old.Recovered_SectionExists(A(sn)),"owned/old section contract");
    foreach(int cap in new[]{1,2,32,64,4096,4097}){var actual=l.Recovered_GetString(A(sn),A(key),"default"u8.ToArray(),cap);var expect=old.Recovered_GetString(A(sn),A(key),"default"u8.ToArray(),cap);C(actual.Status==expect.Status&&actual.Recovered_CopyBytes().SequenceEqual(expect.Recovered_CopyBytes()),"owned/old byte getter parity");}
    int f=33,t=44,ef=33,et=44;Exception? e1=null,e2=null;int r1=-1,r2=-1;try{r1=l.Recovered_GetIntegerPair(A(sn),A(key),ref f,ref t);}catch(ArgumentException e){e1=e;}try{r2=old.Recovered_GetIntegerPair(A(sn),A(key),ref ef,ref et);}catch(ArgumentException e){e2=e;}
    C(f==ef&&t==et&&r1==r2&&(e1 is null)==(e2 is null),"pair partial writes preserved through resource reader");
   }
  }
  using var pool=new Recovered_KIniRecycle();using var lease=pool.Recovered_AcquireAtF59378();lease.Recovered_LoadPlainAtF56db8(A("[s]\nk=1,2"));int alias=3;C(lease.Recovered_GetIntegerPair("s"u8,"k"u8,ref alias,ref alias)==1&&alias==1,"aliased pair source order");
  R<New_IniResourceRefusal>(()=>lease.Recovered_LoadPlainAtF56db8(A("[s]\nk=ok\nBroken")),"unsafe parse domain retains prefix");C(Read(lease,"s","k")=="ok","prefix survives unsupported later line");lease.Recovered_ClearAtF572d0();C(pool.Observe().LiveArenaBytes==0,"explicit cleanup after parse refusal");
 }
 static void Failures()
 {
  foreach(string point in new[]{"after-block-size","before-block-allocation","after-block-publish","after-reserve","after-input-copy","after-section-link","after-key-link","after-value-replace","after-parse"})
  {
   var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();bool fired=false;p.Fault=(at,s)=>{if(at==point&&!fired){fired=true;throw new New_IniResourceRefusal(at,"injected NEW failure");}};
   R<New_IniResourceRefusal>(()=>l.Recovered_LoadPlainAtF56db8(A("[s]\nk=one\nk=two")),point);C(fired,"fault reached");p.Fault=null;
   var blocks=l.BodyForTest.ResourceState.Arena.Blocks.Where(b=>b is not null).Select(b=>(b!,b!.Bytes!)).ToArray();l.Dispose();
   foreach(var (b,raw) in blocks)C(b.Bytes is null&&raw.All(x=>x==0),"failure release actual backing");C(p.Observe().LiveArenaBytes==0&&p.Observe().Cached==1,"failed parse still clears before caching same body");p.Dispose();
  }
  foreach(string point in new[]{"nominal-free","after-head-null","before-block-free","after-block-free","after-slot-null","after-used-zero","after-capacity-zero","after-count-zero"})
  {
   var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(A("[s]\nk=1"));var state=l.BodyForTest.ResourceState;var raw=state.Arena.Blocks[0]!.Bytes!;bool fired=false;
   p.Fault=(at,s)=>{if(at==point&&!fired){fired=true;throw new New_IniResourceRefusal(at,"injected NEW cleanup failure");}};
   R<New_IniResourceRefusal>(()=>l.Recovered_ClearAtF572d0(),point);C(fired&&state.TerminalClearFailure,"partial clear terminal, never cached as success");
   if(point=="nominal-free")C(state.Head is not null&&state.Arena.Count==1&&raw.Any(x=>x!=0),"nominal Free does not release bytes");
   if(point=="after-block-free")C(state.Arena.Blocks[0] is not null&&state.Arena.Blocks[0]!.Bytes is null&&state.Arena.Count==1,"free precedes slot and counters reset");
   p.Fault=null;l.Dispose();C(raw.All(x=>x==0)&&p.Observe().LiveArenaBytes==0&&p.Observe().Cached==0,"explicit NEW emergency cleanup of terminal partial Clear");p.Dispose();
  }
  var owner=new Recovered_KIniRecycle();var borrow=owner.Recovered_AcquireAtF59378();borrow.Recovered_LoadPlainAtF56db8(A("x=4"));var held=borrow.BodyForTest.ResourceState.Arena.Blocks[0]!.Bytes!;owner.Dispose();C(held.All(x=>x==0),"pool lifetime force cleanup of active lease");R<ObjectDisposedException>(()=>Read(borrow,"MAIN","x"),"retained active reader invalidated by pool disposal");borrow.Dispose();
 }
 static void MoreFailures()
 {
  for(int ordinal=1;ordinal<=7;ordinal++)
  {
   var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();int seen=0;
   p.Fault=(point,s)=>{if(point=="after-reserve"&&++seen==ordinal)throw new New_IniResourceRefusal(point,"ordinal reserve failure");};
   R<New_IniResourceRefusal>(()=>l.Recovered_LoadPlainAtF56db8(A("[s]\nk=one\nk=two")),"each actual allocation return boundary");
   p.Fault=null;var s=l.BodyForTest.ResourceState;
   int rawLength=A("[s]\nk=one\nk=two").Length+4;int[] additions={0,56,60,92,94,98,102};
   C(s.Arena.Used==rawLength+additions[ordinal-1],"actual cumulative source allocation sizes");
   C((s.Head is not null)==(ordinal>=4),"section publication follows name allocation/copy");
   C((s.Head?.Head is not null)==(ordinal>=7),"key publication follows value allocation/copy");
   l.Dispose();C(p.Observe().LiveArenaBytes==0,"all unlinked provisional slices freed with arena");p.Dispose();
  }
  var full=new Recovered_KIniRecycle();var leases=Enumerable.Range(0,5).Select(_=>full.Recovered_AcquireAtF59378()).ToArray();for(int i=0;i<4;i++)leases[i].Dispose();
  int heads=0;full.Fault=(at,s)=>{if(at=="after-head-null"&&++heads==2)throw new New_IniResourceRefusal(at,"full-cache destructor failure");};
  R<New_IniResourceRefusal>(()=>leases[4].Dispose(),"failed full-cache deletion has explicit NEW cleanup");full.Fault=null;C(leases[4].BodyForTest.ResourceState.Destroyed&&full.Observe().BodiesDestroyed==1,"uncached carry never leaked after failed destructor");leases[4].Dispose();full.Dispose();
  var dp=new Recovered_KIniRecycle();var teardownLeases=Enumerable.Range(0,4).Select(_=>dp.Recovered_AcquireAtF59378()).ToArray();
  var teardownBodies=teardownLeases.Select(l=>l.BodyForTest).ToArray();
  C(teardownBodies.Distinct().Count()==4,"teardown fixture has four different actual KIniFile bodies");
  for(int i=0;i<4;i++){teardownLeases[i].Recovered_LoadPlainAtF56db8(A("x="+i));teardownLeases[i].Dispose();}
  C(dp.Observe().Cached==4&&dp.SlotsForTest.Select(b=>b!.ResourceState.Identity).Distinct().Count()==4,"teardown begins with four cached identities");
  for(int i=0;i<4;i++)C(ReferenceEquals(dp.SlotsForTest[i],teardownBodies[i]),"teardown cache preserves each original body in source slot order");
  var deletionVisits=new List<long>();bool deletionFault=false;long firstIdentity=teardownBodies[0].ResourceState.Identity;
  dp.Fault=(at,s)=>
  {
   if(at=="after-deleting-vptr")deletionVisits.Add(s!.Identity);
   if(at=="after-head-null"&&s!.Identity==firstIdentity&&!deletionFault){deletionFault=true;throw new New_IniResourceRefusal(at,"first cached deletion fault");}
  };
  R<New_IniResourceRefusal>(()=>dp.Dispose(),"pool reports first deletion failure after draining later cached bodies");
  C(deletionFault&&deletionVisits.SequenceEqual(teardownBodies.Select(b=>b.ResourceState.Identity)),"all four deletion paths execute in order despite first failure");
  C(teardownBodies.All(b=>b.ResourceState.Destroyed)&&dp.Observe().BodiesDestroyed==4,"all four actual cached bodies are destroyed");
  C(teardownBodies[0].ResourceState.SymbolicVptr=="KIniFile","first incomplete source deletion remains distinct from NEW emergency cleanup");
  for(int i=1;i<4;i++)C(teardownBodies[i].ResourceState.SymbolicVptr=="IIniFile"&&teardownBodies[i].ResourceState.ClearCalls==3&&teardownBodies[i].ResourceState.Arena.ClearCalls==4,"later cached body completes full repeated Clear and base deletion path");
  C(dp.Disposed&&dp.Observe().Cached==0&&dp.Observe().LiveArenaBytes==0,"pool teardown completes NEW owner cleanup");dp.Dispose();
  using var corrupt=new Recovered_KIniRecycle();var ck=corrupt.Recovered_AcquireAtF59378();ck.Recovered_LoadPlainAtF56db8(A("x=4"));var raw=ck.BodyForTest.ResourceState.Arena.Blocks[0]!.Bytes!;raw[28]=0;
  R<New_IniResourceRefusal>(()=>ck.Recovered_ClearAtF572d0(),"native bad-cookie logging boundary refused");C(raw.Any(x=>x!=0),"bad cookie does not silently call native-success free");ck.Dispose();C(raw.All(x=>x==0),"NEW emergency release remains real");
 }
 static void PoisonedBacking()
 {
  foreach(byte poison in new byte[]{0,0x55,0xaa,0xff,0x13,0xfe})
  {
   using var p=new Recovered_KIniRecycle();using var l=p.Recovered_AcquireAtF59378();
   p.Fault=(phase,s)=>{if(phase=="after-block-publish"){var b=s!.Arena.Blocks[s.Arena.Count-1]!;Array.Fill(b.Bytes!,poison,32,b.Size);}};
   l.Recovered_LoadPlainAtF56db8(A("[s]\na=1,2\na=3,4"));p.Fault=null;C(Read(l,"s","a")=="3,4","actual writes independent of incoming backing poison");
   var st=l.BodyForTest.ResourceState;var node=st.Head!.Head!.Node;for(int i=4;i<8;i++)C(node.Span[i]==poison,"node unwritten padding physically untouched");
   var raw=st.Arena.Blocks[0]!.Bytes!;C(raw[^1]==poison,"unused capacity physically untouched");l.Recovered_ClearAtF572d0();C(raw.All(b=>b==0),"NEW clear really clears all backing patterns");
  }
 }
 static void Original(string path,string output)
 {
  var bytes=File.ReadAllBytes(path);C(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","approved original package");
  var archive=new Recovered_KapkArchive(bytes);var source=new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"approved-settings",archive)},[]);var input=source.Read("\\settings\\player\\momentum.ini"u8);C(input.Bytes.Length==10824,"actual original bytes");
  using var p=new Recovered_KIniRecycle();using var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(input.Bytes);var old=new KIniFile(input.Bytes);var records=new List<object>();
  string[] keys={"ChangeWhenKillPlayerTimes","ChangeWhenKillNpcTimes","ChangeWhenKillBossTimes","ChangeWhenKilledByPlayerTimes","ChangeWhenKilledByNpcTimes","ChangeWhenKilledByBossTimes","IncreaseOnlineCycSec","DecreaseOfflineCycSec","WorldID"};
  foreach(string section in new[]{"General"}.Concat(Enumerable.Range(0,17).Select(i=>"Specified_"+i)))
  {C(l.Recovered_SectionExists(A(section))==old.Recovered_SectionExists(A(section)),"original actual section");foreach(string key in keys){var a=l.Recovered_GetString(A(section),A(key),[],512);var b=old.Recovered_GetString(A(section),A(key),[],512);C(a.Status==b.Status&&a.Recovered_CopyBytes().SequenceEqual(b.Recovered_CopyBytes()),"all actual original queries");records.Add(new{section,key,status=a.Status,hex=Convert.ToHexString(a.Recovered_CopyBytes())});}}
  int expectedUsed=input.Bytes.Length+4;var sections=new Dictionary<string,HashSet<string>>(StringComparer.Ordinal);string current="[MAIN]";
  foreach(string line in Encoding.Latin1.GetString(input.Bytes).Split(new[]{'\r','\n'}))
  {
   if(line.Length==0)continue;if(line[0]=='['){current=line[..Math.Min(63,line.Length)];continue;}
   char first=line[0];if(!(char.IsAsciiLetterOrDigit(first)||"$._-".Contains(first)))continue;
   int equals=line.IndexOf('=');C(equals>=0,"independent raw original accepted key");string key=line[..equals];int valueLength=line.Length-equals-1;
   if(!sections.TryGetValue(current,out var keysInSection)){sections.Add(current,keysInSection=new(StringComparer.Ordinal));expectedUsed+=56+current.Length+1;}
   if(keysInSection.Add(key))expectedUsed+=32+key.Length+1;expectedUsed+=valueLength+1;
  }
  var o=l.Observe();C(o.Sections==17&&o.Keys==152&&o.ArenaBlocks==1&&o.Used==expectedUsed&&expectedUsed==21124,"independent raw-byte allocation ledger");File.WriteAllText(output,JsonSerializer.Serialize(new{observation=o,queries=records},new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine($"Original: {o.Sections} sections, {o.Keys} keys, {o.ArenaBlocks} block, {o.Used} used, {o.LiveArenaBytes} backing bytes");Array.Clear(input.Bytes);
 }
 static void Main(string[] args){Core();Arena();Pool();Getters();Failures();MoreFailures();PoisonedBacking();Original(args[0],args[1]);Console.WriteLine($"PASS: {checks} assertions; original arena and same-instance mode1 lifecycle");}
}
