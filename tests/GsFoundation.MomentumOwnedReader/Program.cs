using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Recovered.GS.Configuration;using Jianxia2.GS;using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.MomentumGeneral;using Jianxia2.Server.GS.MomentumSpecified;
using Owner=Jianxia2.Server.GS.MomentumSpecified.New_OwnedMomentumSpecified;
using Stage=Jianxia2.Server.GS.MomentumSpecified.New_MomentumSpecifiedStage;
internal static class Program
{
 static int checks;static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
 static void C(bool ok,string why){checks++;if(!ok)throw new Exception("FAIL: "+why);}
 static T R<T>(Action f,string why)where T:Exception{try{f();}catch(Exception e){if(e is T t){checks++;return t;}throw new Exception("Wrong exception for "+why+": "+e.GetType().Name,e);}throw new Exception("Expected "+typeof(T).Name+": "+why);}
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static byte[] Sample()=>A("[General]\nChangeWhenKillPlayerTimes=11,22\nIncreaseOnlineCycSec=33\n[Specified_0]\nChangeWhenKillPlayerTimes=9\nWorldID=1,2-4\n[Specified_1]\nChangeWhenKillPlayerTimes=5,6\nWorldID=3,7\n");
 static Recovered_GsFileSource Source(byte[] raw)=>new([],new[]{new Recovered_LooseMemoryFile(New_OwnedMomentumGeneralRule.OriginalPath,raw,"owned-reader-test")});
 static void IsReleased(Recovered_KIniRecycle p,Recovered_KIniLease lease,IniResourceBlock[] blocks,byte[][] held)
 {
  C(p.Observe().LiveArenaBytes==0&&p.Observe().InUse==0,"actual Release clears arena and transfers body out of leased set");
  for(int i=0;i<blocks.Length;i++)C(blocks[i].Bytes is null&&blocks[i].Known is null&&held[i].All(b=>b==0),"retained arena references are scrubbed and dropped");
  R<ObjectDisposedException>(()=>lease.Recovered_SectionExists("General"u8),"returned lease cannot read");
 }
 static void General()
 {
  using var p=new Recovered_KIniRecycle();using var l=p.Recovered_AcquireAtF59378();using var g=New_OwnedMomentumGeneralRule.Recovered_ConstructAtA940d0();Recovered_IIniRead reader=l;
  l.Recovered_LoadPlainAtF56db8(A("[General]\nChangeWhenKillPlayerTimes=11,22\nIncreaseOnlineCycSec=33"));
  C(g.Recovered_ApplyGeneralAtA8d446(reader).Outcome==New_MomentumGeneralOutcome.GeneralStageCompleted,"existing owned reader drives all General queries");
  l.Recovered_LoadPlainAtF56db8(A("[General]\nChangeWhenKillNpcTimes=7"));g.Recovered_ApplyGeneralAtA8d446(reader);
  C(g.Recovered_ReadDword(0)==11&&g.Recovered_ReadDword(24)==22&&g.Recovered_ReadDword(4)==7&&g.Recovered_ReadDword(28)==0,"repeated Apply retains actual missing/no-comma priors");
  l.Recovered_LoadPlainAtF56db8(A("[General]\nChangeWhenKillPlayerTimes=2147483648,77"));var result=g.Recovered_ApplyGeneralAtA8d446(reader);
  C(result.Outcome==New_MomentumGeneralOutcome.NewGetterDomainRejected&&result.CompletedQueries==0&&g.Recovered_ReadDword(0)==11&&g.Recovered_ReadDword(24)==77,"second write survives first-conversion refusal on same owner");
  C(p.Observe().InUse==1,"General borrow alone never transfers resource ownership");
  var view=g.Recovered_BorrowView();l.Dispose();C(view.ReadDword(24)==77,"General real rule outlives input release");
  g.Dispose();R<ObjectDisposedException>(()=>view.CopyDwords(),"General retained view after own disposal");
 }
 static void SuccessfulComposition()
 {
  using var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();byte[] input=Sample();var copy=(byte[])input.Clone();l.Recovered_LoadPlainAtF56db8(input);var before=l.Observe();var body=l.BodyForTest;
  var blocks=body.ResourceState.Arena.Blocks.OfType<IniResourceBlock>().ToArray();var held=blocks.Select(b=>b.Bytes!).ToArray();var copied=l.Recovered_GetString("Specified_1"u8,"WorldID"u8).Recovered_CopyBytes();
  var events=new List<string>();p.Fault=(at,_)=>events.Add(at);
  using var actual=Owner.New_LoadParsedOwnedReaderAndRelease(l);p.Fault=null;using var old=Owner.New_Load(Source(input));
  C(actual.Observe().Stage==Stage.LoopEnded&&actual.Observe().Rules==2&&actual.Observe().MappedWorldIds==5,"real shared loop completes two rows and duplicate map overwrite");
  for(int n=0;n<2;n++)C(actual.CopyRule(n).SequenceEqual(old.CopyRule(n)),"old and owned input rules equal");
  foreach(int id in new[]{1,2,3,4,7})C(actual.TryGetWorldRuleIndex(id,out int ai)&&old.TryGetWorldRuleIndex(id,out int oi)&&ai==oi,"same bindings as old public entry");
  C(actual.TryGetWorldRuleIndex(3,out int duplicate)&&duplicate==1,"later original-order duplicate overwrite");
  C(events.Contains("after-head-null")&&events.Contains("after-count-zero"),"real cleanup operations executed");IsReleased(p,l,blocks,held);
  C(p.Observe().Cached==1&&body.ResourceState.ClearCalls==before.ClearCalls+1&&body.ResourceState.Arena.ClearCalls==before.ArenaClearCalls+1,"single real Release before publication");
  C(input.SequenceEqual(copy)&&copied.SequenceEqual("3,7"u8.ToArray()),"caller input and defensive query copy preserved");
  C(actual.Observe().Origin is null&&actual.Observe().InputSha256 is null&&!actual.Observe().NativeGlobalPublished&&!actual.Observe().WholeNativeLoaderCompleted,"owned reader entry makes no file/gate provenance claim");
  var gv=actual.BorrowGeneralView();var rv=actual.BorrowRule(0);var backing=actual.VectorBackingForTest!;
  using var next=p.Recovered_AcquireAtF59378();C(ReferenceEquals(body,next.BodyForTest)&&next.Observe().Identity==before.Identity&&next.Observe().Generation==before.Generation+1,"same actual body reused with new generation");
  C(next.Observe().Cursor==before.Cursor&&next.Observe().Sections==0&&next.Observe().ArenaBlocks==0,"recycle retains cursor but clears parsed content");
  next.Recovered_LoadPlainAtF56db8(A("[General]\nChangeWhenKillPlayerTimes=91,92\n[Specified_0]\nWorldID=44"));
  C(rv.ReadDword(0)==11&&gv.ReadDword(24)==22&&!actual.TryGetWorldRuleIndex(44,out _),"retained independent owner is unchanged by same-body reuse");
  R<ObjectDisposedException>(()=>l.Observe(),"old lease cannot revive across generation");
  actual.Dispose();C(backing.All(x=>x==0)&&actual.VectorBackingForTest is null,"owner lifetime actually clears vector");R<ObjectDisposedException>(()=>rv.CopyDwords(),"retained rule view invalidated");R<ObjectDisposedException>(()=>gv.CopyDwords(),"retained General view invalidated");
 }
 static void PartialAndBudgets()
 {
  foreach(var row in new[]{(Sample(),new New_MomentumSpecifiedLimits(MaxRules:1),1,4),(Sample(),new New_MomentumSpecifiedLimits(MaxUniqueWorldIds:2),1,2),(Sample(),new New_MomentumSpecifiedLimits(MaxMapWriteAttempts:1),1,1),(A("[General]\nChangeWhenKillPlayerTimes=2147483648,77"),new New_MomentumSpecifiedLimits(),0,0),(A("[Specified_0]\nChangeWhenKillPlayerTimes=2147483648,99\nWorldID=1"),new New_MomentumSpecifiedLimits(),0,0),(A("[Specified_0]\nWorldID=2147483648"),new New_MomentumSpecifiedLimits(),1,0)})
  {
   using var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(row.Item1);var blocks=l.BodyForTest.ResourceState.Arena.Blocks.OfType<IniResourceBlock>().ToArray();var held=blocks.Select(b=>b.Bytes!).ToArray();
   using var o=Owner.New_LoadParsedOwnedReaderAndRelease(l,row.Item2);C(o.Observe().Stage==Stage.Stopped&&o.Observe().Rules==row.Item3&&o.Observe().MappedWorldIds==row.Item4,"known refusal retains actual completed prefix");IsReleased(p,l,blocks,held);C(p.Observe().Cached==1,"stopped rule loop still releases body");
   if(o.Observe().LastBoundaryStage==Stage.ApplyGeneral)C(o.BorrowGeneralView().ReadDword(24)==77,"General partial second survives release");
   if(o.Observe().LastBoundaryStage==Stage.PairQuery)C(o.ObservePendingDword(24)==99&&o.ObservePendingDword(0)==0,"Specified partial second survives release");
  }
  using var missing=Owner.New_Load(new Recovered_GsFileSource([],[]));C(missing.Observe().Stage==Stage.Stopped&&missing.Observe().NewFailure!.Contains("Unobserved"),"missing input remains Unobserved in old entry");
  using var p2=new Recovered_KIniRecycle();var lease=p2.Recovered_AcquireAtF59378();lease.Recovered_LoadPlainAtF56db8([]);using var empty=Owner.New_LoadParsedOwnedReaderAndRelease(lease);C(empty.Observe().Stage==Stage.LoopEnded&&empty.Observe().Rules==0,"explicit parsed empty bytes are a distinct real input");
  var live=p2.Recovered_AcquireAtF59378();live.Recovered_LoadPlainAtF56db8(Sample());R<ArgumentOutOfRangeException>(()=>Owner.New_LoadParsedOwnedReaderAndRelease(live,new(MaxRules:257)),"invalid limits before transfer");C(live.Observe().Sections==3&&p2.Observe().InUse==1,"failed precondition leaves caller ownership");live.Dispose();
  R<ObjectDisposedException>(()=>Owner.New_LoadParsedOwnedReaderAndRelease(live),"stale input before transfer");C(p2.Observe().Cached==1,"invalid lease does not consume cache");R<ArgumentNullException>(()=>Owner.New_LoadParsedOwnedReaderAndRelease(null!),"null lease");
 }
 static void LoopFailures()
 {
  foreach(var stage in new[]{Stage.ApplyGeneral,Stage.CheckSection,Stage.ClearTemporary,Stage.PairQuery,Stage.FallbackFirst,Stage.FallbackSecond,Stage.ScalarQuery,Stage.AppendRule,Stage.ReadWorldId,Stage.ConvertWorldId,Stage.LookupWorldIndex,Stage.MapBindingReturned,Stage.StoreWorldIndex,Stage.NextSection})
  {
   using var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(Sample());var raw=l.BodyForTest.ResourceState.Arena.Blocks[0]!.Bytes!;var f=new MomentumSpecifiedFaults{StopStage=stage};
   using var o=Owner.LoadParsedOwnedReaderAndRelease(l,new(),f);C(o.Observe().Stage==Stage.Stopped&&o.Observe().LastBoundaryStage==stage,"injected loop boundary reached "+stage);C(o.Observe().SectionIndex==0,"first section index advances only after WorldID and NextSection boundary");C(p.Observe().Cached==1&&p.Observe().LiveArenaBytes==0&&raw.All(x=>x==0),"every loop prefix executes real Release");
   if(stage==Stage.MapBindingReturned)C(o.Observe().Rules==1&&o.Observe().MapWritesCompleted==0&&o.TryGetWorldRuleIndex(1,out int zero)&&zero==0,"default-zero insertion gap remains actual");
   if(stage==Stage.ClearTemporary)C(o.ObservePendingDword(0)==0&&o.ObservePendingDword(24) is null,"source partial knownness preserved");
   if(stage==Stage.FallbackFirst)C(o.ObservePendingDword(0)==11&&o.ObservePendingDword(24)==0,"first fallback actually precedes second");
  }
  using var pool=new Recovered_KIniRecycle();var lease=pool.Recovered_AcquireAtF59378();lease.Recovered_LoadPlainAtF56db8(Sample());var faults=new MomentumSpecifiedFaults{StopStage=Stage.StoreWorldIndex,ThrowUnexpectedAtStop=true};
  var error=R<InvalidOperationException>(()=>Owner.LoadParsedOwnedReaderAndRelease(lease,new(),faults),"unexpected loop exception propagates after cleanup");C(error.Message.Contains("unexpected loop")&&faults.Owner!.Observe().Stage==Stage.Disposed&&faults.PendingBacking!.All(x=>x==0),"unpublished owner actually destroyed on unexpected error");C(pool.Observe().Cached==1&&pool.Observe().LiveArenaBytes==0,"unexpected error still releases reader");
 }
 static void ReleaseFailures()
 {
  foreach(string point in new[]{"nominal-free","after-head-null","before-block-free","after-block-free","after-slot-null","after-used-zero","after-capacity-zero","after-count-zero"})
  {
   using var p=new Recovered_KIniRecycle();var l=p.Recovered_AcquireAtF59378();l.Recovered_LoadPlainAtF56db8(Sample());var raw=l.BodyForTest.ResourceState.Arena.Blocks[0]!.Bytes!;var f=new MomentumSpecifiedFaults();bool failed=false;
   p.Fault=(at,_)=>{if(at==point&&!failed){failed=true;throw new New_IniResourceRefusal(at,"NEW release test fault");}};
   var e=R<New_IniResourceRefusal>(()=>Owner.LoadParsedOwnedReaderAndRelease(l,new(),f),"Release failure prevents publication");C(e.Boundary==point&&failed&&f.Owner!.Observe().Stage==Stage.Disposed,"release exception is propagated and owner destroyed");C(f.Owner!.VectorBackingForTest is null&&f.PendingBacking!.All(x=>x==0)&&f.Owner.MapForTest is null,"unpublished vector/map references really dropped");
   C(p.Observe().Cached==0&&p.Observe().InUse==1&&l.BodyForTest.ResourceState.TerminalClearFailure,"partial Clear never returns successful cache lease");p.Fault=null;l.Dispose();C(p.Observe().InUse==0&&p.Observe().LiveArenaBytes==0&&raw.All(x=>x==0),"retained lease permits real terminal emergency destruction");
  }
  using var both=new Recovered_KIniRecycle();var lease=both.Recovered_AcquireAtF59378();lease.Recovered_LoadPlainAtF56db8(Sample());var faults=new MomentumSpecifiedFaults{StopStage=Stage.StoreWorldIndex,ThrowUnexpectedAtStop=true};
  both.Fault=(at,_)=>{if(at=="after-head-null")throw new New_IniResourceRefusal(at,"Release wins over loop exception");};
  var final=R<New_IniResourceRefusal>(()=>Owner.LoadParsedOwnedReaderAndRelease(lease,new(),faults),"CLR finally exception precedence");C(final.Message.Contains("wins")&&faults.Owner!.Observe().Stage==Stage.Disposed,"both-failure policy is explicit");both.Fault=null;lease.Dispose();
  using var full=new Recovered_KIniRecycle();var ls=Enumerable.Range(0,5).Select(_=>full.Recovered_AcquireAtF59378()).ToArray();for(int i=0;i<4;i++)ls[i].Dispose();ls[4].Recovered_LoadPlainAtF56db8(Sample());var state=ls[4].BodyForTest.ResourceState;
  using var good=Owner.New_LoadParsedOwnedReaderAndRelease(ls[4]);C(full.Observe().Cached==4&&full.Observe().BodiesDestroyed==1&&state.Destroyed&&state.ClearCalls==3&&state.Arena.ClearCalls==4,"full cache invokes actual repeated Clear and destruction");C(good.Observe().Stage==Stage.LoopEnded,"independent result outlives source body destruction");
 }
 static void Real(string pakPath,string goldenPath,string output)
 {
  byte[] pakBytes=File.ReadAllBytes(pakPath);C(Sha(pakBytes)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package identity");var pak=new Recovered_KapkArchive(pakBytes);byte[] raw=pak.Read(New_OwnedMomentumGeneralRule.OriginalPath);C(Sha(raw)=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e","original INI identity");
  using var p=new Recovered_KIniRecycle();var lease=p.Recovered_AcquireAtF59378();var body=lease.BodyForTest;lease.Recovered_LoadPlainAtF56db8(raw);var before=lease.Observe();C(before.Sections==17&&before.Keys==152,"real parsed linked state");var retained=body.ResourceState.Arena.Blocks[0]!.Bytes!;
  using var owner=Owner.New_LoadParsedOwnedReaderAndRelease(lease);var s=owner.Observe();C(s.Stage==Stage.LoopEnded&&s.Rules==16&&s.MappedWorldIds==464&&s.MapWritesCompleted==464,"original sixteen rules and464 bindings completed through owned reader");C(p.Observe().Cached==1&&p.Observe().LiveArenaBytes==0&&retained.All(x=>x==0),"original arena physically released before method returns");
  using var old=Owner.New_Load(new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"original-settings_s.pak",pak)},[]));using var golden=JsonDocument.Parse(File.ReadAllBytes(goldenPath));
  for(int i=0;i<16;i++){var expected=golden.RootElement.GetProperty("RuleDwords")[i].EnumerateArray().Select(x=>x.GetInt32()).ToArray();for(int j=0;j<14;j++)C(owner.ReadRuleDword(i,j*4)==expected[j]&&owner.ReadRuleDword(i,j*4)==old.ReadRuleDword(i,j*4),"full original rule bytes agree with frozen oracle and old entry");}
  var bindings=new List<object>();foreach(var entry in golden.RootElement.GetProperty("Bindings").EnumerateArray()){int id=entry.GetProperty("Id").GetInt32(),index=entry.GetProperty("ActualIndex").GetInt32();C(owner.TryGetWorldRuleIndex(id,out int actual)&&actual==index&&old.TryGetWorldRuleIndex(id,out int oldIndex)&&oldIndex==actual,"every real binding matches frozen oracle and old entry");bindings.Add(new{Id=id,ActualIndex=actual});}
  C(!owner.TryGetWorldRuleIndex(700,out _),"missing map key stays absent");using var again=p.Recovered_AcquireAtF59378();C(ReferenceEquals(body,again.BodyForTest)&&again.Observe().Generation==before.Generation+1,"original body reused not replaced");again.Recovered_LoadPlainAtF56db8(A("[General]\nChangeWhenKillPlayerTimes=123,456\n[Specified_0]\nWorldID=9999"));using var second=Owner.New_LoadParsedOwnedReaderAndRelease(again);C(second.Observe().Rules==1&&second.TryGetWorldRuleIndex(9999,out _)&&owner.Observe().Rules==16&&!owner.TryGetWorldRuleIndex(9999,out _),"actual second load cannot alter first independent owner");
  R<ObjectDisposedException>(()=>lease.Observe(),"retained original generation stays invalid");
  File.WriteAllText(output,JsonSerializer.Serialize(new{schemaVersion=1,InputSha256=Sha(raw),RuleDwords=Enumerable.Range(0,16).Select(owner.CopyRule).ToArray(),Bindings=bindings,ReturnedCacheBodies=p.Observe().Cached,LiveArenaBytes=p.Observe().LiveArenaBytes,ReusedSameBody=ReferenceEquals(body,again.BodyForTest),GenerationDelta=again.BodyForTest.ResourceState.Generation-before.Generation,WholeNativeLoaderCompleted=owner.Observe().WholeNativeLoaderCompleted},new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] args){if(args.Length!=3)throw new ArgumentException("settings_s.pak, frozen Specified result, output required");General();SuccessfulComposition();PartialAndBudgets();LoopFailures();ReleaseFailures();Real(args[0],args[1],args[2]);Console.WriteLine($"PASS: {checks} assertions; same owned INI reader General/Specified; real Release and same-body reuse");}
}
