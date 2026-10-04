using System.Reflection;using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.GS;using Recovered.GS.Configuration;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.VfsPackOpen;using Jianxia2.Server.GS.MomentumGeneral;using Jianxia2.Server.GS.MomentumSpecified;using Jianxia2.Server.GS.PlayerMomentum;using Jianxia2.Server.GS.PlayerConstructionPrefix;
using Jianxia2.Server.GS.IniFileLoad;
using Prefix=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerConstructionPrefix;using Point=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixTestPoint;using Kind=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixByteKind;
internal static class Program
{
 static int checks,faults;static long measuredBytes;
 static readonly int[] Offsets=[0,0x70,0xc0,0x1a0,0x268,0x2e0,0x350,0x35c,0x3a8,0x50f8,0x5148,0x51c8,0x52d8,0x5b20,0x5cd8,0x5cf0,0x5eb0,0x5f00,0x5f28,0x5f48,0x5f70,0x5fa0,0x5fd0,0x6028,0x6058,0x6838,0x68c8,0x68f8,0x47120,0x871a8,0x87220,0x87260,0x872b0];
 static readonly int[] Entries=[0x4f3376,0x4f3ebe,0x63016c,0x828760,0xadd244,0x4f4032,0x44af68,0x4f2ce2,0x761718,0x4f3438,0x54180c,0x80133c,0x868254,0x5100ac,0xa6396c,0x52f1e4,0xdb8ddc,0x4ffd78,0x4f247e,0x4f24a4,0x4b9cfa,0x4f3598,0x517060,0x4b9cfa,0x4f283c,0xaaa044,0x4f41c0,0x7e6104,0x51eba8,0xa8d350,0x4e8970,0x4f4248,0x4f2db6];
 static void C(bool x,string m){checks++;if(!x)throw new Exception("FAIL: "+m);}
 static T R<T>(Action a,string m)where T:Exception{try{a();}catch(Exception e){if(e is T x){checks++;return x;}throw new Exception("FAIL wrong error "+m,e);}throw new Exception("FAIL missing error "+m);}
 static byte[] Sample()=>Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
 static New_ClosedGsVfs Vfs(byte[]? b)=>New_ClosedGsVfs.New_Construct([],b is null?[]:new[]{new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(),b,"prefix-fixture")});
 static object? Field(object x,string name)=>x.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(x);
 static void Set(object x,string name,object? v)=>x.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(x,v);
 static object?[] Capture(Prefix p)=>Enumerable.Range(0,33).Select(p.HeldForTest).ToArray();
 static List<byte[]> ByteArrays(object root)
 {
  var arrays=new List<byte[]>();var seen=new HashSet<object>(ReferenceEqualityComparer.Instance);
  void Walk(object? x){if(x is null||!seen.Add(x))return;if(x is byte[] a){arrays.Add(a);return;}Type t=x.GetType();if(x is Array aa){if(!t.GetElementType()!.IsValueType)foreach(var a2 in aa)Walk(a2);return;}if(t.IsValueType||t==typeof(string)||t.Namespace is null||!(t.Namespace=="Jianxia2.Server.GS.Actors"||t.Namespace=="Jianxia2.Server.GS.Adaptations"))return;foreach(var f in t.GetFields(BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance))Walk(f.GetValue(x));}
  if(root is Recovered_KPlayerMomentum m){if(Field(m,"backing") is byte[] b)arrays.Add(b);}else Walk(root);return arrays;
 }
 static void Released(Prefix p,object?[] children,int n)
 {
  C(p.Observe().Stage==New_PlayerPrefixStage.Disposed&&p.Observe().LiveHeldObjects==0,"all actual child references dropped");var r=p.CopyExecutedReleases();C(r.Length==n,"one executed release/drop per returned call");
  for(int j=0;j<n;j++){int i=n-1-j;C(r[j].Ordinal==i&&r[j].PlayerOffset==Offsets[i],"actual reverse order");C(r[j].Kind==(children[i] is IDisposable?New_PlayerPrefixReleaseKind.ExistingComponentDispose:New_PlayerPrefixReleaseKind.NewReferenceDrop),"immutable projection reference-drop differs from existing physical resource cleanup");}
  p.Dispose();C(p.CopyExecutedReleases().Length==n,"idempotent prefix disposal");
 }
 static void Footprint(Prefix p)
 {
  var view=p.BorrowView();C(p.Observe().Stage==New_PlayerPrefixStage.PendingMemberAt4d9290&&p.Observe().ReturnedCalls==33&&p.Observe().NextCallSite==0x4d9290,"bounded original-order stop");
  var calls=p.CopyReturnedCalls();for(int i=0;i<33;i++)C(calls[i].Ordinal==i&&calls[i].PlayerOffset==Offsets[i]&&calls[i].Entry==Entries[i]&&p.HeldForTest(i) is not null,"actual distinct returned source prerequisite "+i);
  for(int i=30;i<33;i++){var actual=(Recovered_Player87220Member)p.HeldForTest(i)!;C(actual.SourceEntry==Entries[i]&&actual.SourcePlayerOffset==Offsets[i],"actual final member factory matches source placement");}
  C(view.ObserveByte(0x872b0+48).Value==0&&view.ObserveByte(0x87260+48).Kind==Kind.Unknown,"actual final tree tail distinguishes the two factories");
  C(ReferenceEquals(Field((Recovered_KPlayerMomentum)p.HeldForTest(29)!,"globals"),Field(p,"globals")),"actual member retains the one borrowed globals owner");
  C(calls[29].Site==0x4d9248&&calls[30].Site==0x4d925a&&calls[31].Site==0x4d926c&&calls[32].Site==0x4d927e,"gate then three subsequent calls");calls[0]=default;C(p.CopyReturnedCalls()[0].Site==0x4d9026,"defensive call history");
  C(view.Child268ReferencesThisOwner&&ReferenceEquals(((Recovered_PlayerChild268<Prefix>)p.HeldForTest(4)!).OwnerAt08.Value,p),"same actual self, no ready token");
  C(view.ObserveByte(0).Kind==Kind.SymbolicVtable&&view.ObserveByte(0).SymbolicAddress==0x1c20cf0&&view.ObserveByte(0).Symbol=="_ZTV7KPlayer+16","actual post-base root vptr state");
  C(view.StringByteLength==0&&((Jianxia2.Server.GS.Adaptations.New_OwnedByteString)p.HeldForTest(6)!).NewManagedCommitVersion==1,"default string constructed once, later assignment unexecuted");
  foreach(int o in new[]{8,0xc0,0x178,0x180,0x1a0+0x71,0x268+2,0x350,0x358,0x37c,0x52d8+24,0x6838,0x68f8+0x40802,0x871a8+52,0x871f8,0x8720c,0x87258,0x87260,0x8726c,0x872e4,0x872e8,0x92e8f,int.MaxValue})C(view.ObserveByte(o).Kind==Kind.Unknown,"unwritten hole/root tail/native string byte "+o.ToString("x"));
  for(int i=0;i<262144;i++)C(view.ObserveByte(0x47120+i).Kind==Kind.Unknown,"large logical hole stays unknown");
  for(int i=0;i<264192;i++)C(view.ObserveByte(0x68f8+i).Value==0,"same actual owned task backing zero "+i);
  C(view.ObserveByte(0x68f8+0x40801).Value==1&&view.ObserveByte(0x47120+0x40008).Value==0,"source actual task flags and later sparse stores");
  for(int i=0;i<52;i++)C(view.ObserveByte(0x871a8+i).Value==(i==12?10:0),"same52B child precise values");
  C(view.ObserveByte(0x52d8+8).Kind==Kind.NewBackingIdentity&&view.ObserveByte(0x52d8+16).Value==40,"actual owned40x8 backing");
  foreach(int o in new[]{0x10,0x40,0x70,0x87260,0x872b0})C(view.ObserveByte(o+24).Kind==Kind.SelfReference&&view.ObserveByte(o+24).ReferencePlayerOffset==o+8,"same header sentinel identity at correct placement");
  C(view.ObserveByte(0x87220).Kind==Kind.SymbolicFunction&&view.ObserveByte(0x87220).SymbolicAddress==0x4f2e0c,"actual held symbolic function is not executed");
  // Perturb actual owned child bytes: prefix must read the same backing, never frozen facts/copy.
  var local=(Recovered_KPlayerMomentum)p.HeldForTest(29)!;var data=(byte[])Field(local,"backing")!;data[13]=0x79;C(view.ObserveByte(0x871a8+13).Value==0x79,"observations route actual52B instance");data[13]=0;
  var child=(Recovered_Player6838Member)p.HeldForTest(27)!;var payload=(byte[])Field(child.DataAt00,"bytes")!;payload[500]=0x57;C(view.ObserveByte(0x68f8+500).Value==0x57,"observations route same task backing");payload[500]=0;
  C(view.ObserveByte(0x5148+0x70)==From5148(((Recovered_PlayerChild5148)p.HeldForTest(10)!).ObserveRelativeByte(0x70)),"full independently represented5148 extent");
 }
 static New_PlayerPrefixByte From5148(Recovered_CohortByte b)=>b.Kind==Recovered_CohortByteKind.Scalar?new(Kind.Scalar,b.RawValue,null,null,null):default;
 static void NormalAndLifetime()
 {
  using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var p=Prefix.New_ConstructPrefixAt4d9010(g);Footprint(p);var view=p.BorrowView();C(view.ReadGeneralDword(0)==11&&view.ReadRuleDword(0,24)==22&&view.TryGetWorldRuleIndex(3,out int ix)&&ix==1,"same actual shared rules");
  var children=Capture(p);var arrays=children.OfType<IDisposable>().SelectMany(x=>ByteArrays(x)).Distinct(ReferenceEqualityComparer.Instance).Cast<byte[]>().ToArray();C(arrays.Sum(x=>x.Length)>=264192+52,"actual held byte resources observed");foreach(var a in arrays)Array.Fill(a,(byte)0x97);
  p.Dispose();Released(p,children,33);foreach(var a in arrays)C(a.All(x=>x==0),"actual retained resource arrays physically cleared");R<ObjectDisposedException>(()=>view.ObserveByte(0),"retained prefix view");R<ObjectDisposedException>(()=>view.ReadRuleDword(0,0),"retained shared proxy blocked by local lifetime");R<ObjectDisposedException>(()=>_=view.StringByteLength,"retained string proxy");C(g.Observe().AttemptByte==1&&g.TryGetWorldRuleIndex(3,out int same)&&same==1,"prefix dispose preserves shared owner");
  v.Dispose();pool.Dispose();using(var second=Prefix.New_ConstructPrefixAt4d9010(g)){C(g.Observe().LoaderCalls==1&&second.BorrowView().ReadGeneralDword(0)==11,"warm prefix after real provider disposal");}
  using(var warmup=Prefix.New_ConstructPrefixAt4d9010(g)){}long before=GC.GetAllocatedBytesForCurrentThread();using(var measured=Prefix.New_ConstructPrefixAt4d9010(g)){}measuredBytes=GC.GetAllocatedBytesForCurrentThread()-before;C(measuredBytes<2_000_000,"single warm prefix compact allocation regression bound, not native sizeof/pool benchmark");
 }
 static void SharedOwnerLifetime()
 {
  using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);using var p=Prefix.New_ConstructPrefixAt4d9010(g);var view=p.BorrowView();
  g.Dispose();C(view.ObserveByte(0x871a8+12).Value==10&&p.Observe().LiveHeldObjects==33,"shared disposal preserves held local bytes and children");
  R<ObjectDisposedException>(()=>view.ReadGeneralDword(0),"shared General read requires live borrowed owner");R<ObjectDisposedException>(()=>view.ReadRuleDword(0,0),"shared rule read requires live borrowed owner");R<ObjectDisposedException>(()=>view.TryGetWorldRuleIndex(1,out _),"shared map read requires live borrowed owner");
  Prefix? failed=null;R<ObjectDisposedException>(()=>Prefix.New_TestConstruct(g,(s,_,_)=>failed=s),"disposed real owner refuses at actual momentum boundary");C(failed!.Observe().ReturnedCalls==29&&failed.Observe().LiveHeldObjects==0,"disposed globals failure cleans predecessors without later constructors");
  R<ArgumentOutOfRangeException>(()=>view.ObserveByte(-1),"negative byte offset");R<ArgumentNullException>(()=>Prefix.New_ConstructPrefixAt4d9010(null!),"no null imported owner");
 }
 static void BoundaryFailures()
 {
  var rows=new List<(Point,int)>();for(int i=0;i<33;i++){rows.Add((Point.BeforeCall,i));rows.Add((Point.AfterCall,i));}rows.Add((Point.AfterPlayerVptr,0));rows.Add((Point.BeforePublish,33));
  foreach(var (point,index) in rows)
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var error=new Exception("source-boundary");Prefix? held=null;object?[]? children=null;New_PlayerPrefixView? view=null;bool hit=false;int completed=0;
   var actual=R<Exception>(()=>Prefix.New_TestConstruct(g,(p,at,i)=>
   {if(at==Point.BeforeCall&&i==1)C(p.Observe().PlayerVptrWritten,"vptr before next call");if(at==Point.AfterCall&&i==0)C(!p.Observe().PlayerVptrWritten&&p.ObserveByte(0).Symbol=="KCoreObject","base before derived vptr");if(at==point&&i==index){hit=true;held=p;children=Capture(p);view=p.BorrowView();completed=p.Observe().ReturnedCalls;C(Enumerable.Range(completed,33-completed).All(j=>p.HeldForTest(j) is null),"no later factory executed before failure");throw error;}}),"source fault");faults++;
   C(hit&&ReferenceEquals(error,actual),"same exception, no successful partial prefix");C(completed==(point==Point.BeforeCall?index:point==Point.AfterCall?index+1:point==Point.AfterPlayerVptr?1:33),"real completed prefix count");Released(held!,children!,completed);R<ObjectDisposedException>(()=>view!.ObserveByte(0),"failed owner's retained guard");C(pool.Observe().InUse==0&&pool.Observe().LiveArenaBytes==0,"no leaked parsed resource after prefix failure");
   bool gateRan=completed>=30;C(g.Observe().AttemptByte==(gateRan?1:0)&&g.Observe().LoaderCalls==(gateRan?1:0),"source ordering of actual global side effects");
  }
 }
 static Action<string,object?>? resourceHook;
 static void ResourceHook<T>(string at,T state)=>resourceHook?.Invoke(at,state);
 static void HookPool(Recovered_KIniRecycle pool,Action<string,object?>? hook)
 {resourceHook=hook;var f=pool.GetType().GetField("Fault",BindingFlags.Instance|BindingFlags.NonPublic)!;var method=typeof(Program).GetMethod(nameof(ResourceHook),BindingFlags.NonPublic|BindingFlags.Static)!.MakeGenericMethod(f.FieldType.GenericTypeArguments[1]);f.SetValue(pool,hook is null?null:Delegate.CreateDelegate(f.FieldType,method));}
 static void ShortReadHook<T>(New_IniFileLoadStage at,Recovered_KIniLease? ini,Recovered_NormalFileLease? file,T raw)
 {if(at==New_IniFileLoadStage.Read)file!.Recovered_Read(new byte[1],1);}
 static void ResourceCompositionFailures()
 {
  using(var v=Vfs(Sample()))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))
  {
   var loader=Field(g,"loader")!;var f=loader.GetType().GetField("Fault",BindingFlags.Instance|BindingFlags.NonPublic)!;var hook=typeof(Program).GetMethod(nameof(ShortReadHook),BindingFlags.NonPublic|BindingFlags.Static)!.MakeGenericMethod(f.FieldType.GenericTypeArguments[3]);f.SetValue(loader,Delegate.CreateDelegate(f.FieldType,hook));using var prefix=Prefix.New_ConstructPrefixAt4d9010(g);f.SetValue(loader,null);
   C(prefix.Observe().ReturnedCalls==33&&g.Observe().LastFileLoadReturnedNull==true&&g.Observe().AttemptByte==1&&g.ObserveRules().Rules==0&&pool.Observe().Cached==1&&pool.Observe().InUse==0,"actual short read/null completes gate before subsequent members");
  }
  foreach(string point in new[]{"after-head-null","after-count-zero"})
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var error=new Exception("actual Release partial failure");bool armed=false,fired=false;Prefix? prefix=null;
   HookPool(pool,(at,_)=>{if(at=="after-parse")armed=true;if(armed&&!fired&&at==point){fired=true;throw error;}});
   var e=R<Exception>(()=>Prefix.New_TestConstruct(g,(p,_,_)=>prefix=p),"actual INI Release failure inside prefix");faults++;HookPool(pool,null);
   C(fired&&ReferenceEquals(e,error)&&prefix!.Observe().ReturnedCalls==29&&prefix.Observe().LiveHeldObjects==0,"actual release failure blocks local/gate return and later constructors");
   C(g.Observe().AttemptByte==0&&g.ObserveRules().Rules==2&&pool.Observe().LiveArenaBytes==0&&pool.Observe().InUse==0&&v.Observe().ActiveFiles==0,"same shared completed writes retained; actual INI/file resources drained");
   using var retry=Prefix.New_ConstructPrefixAt4d9010(g);C(g.ObserveRules().Rules==4&&g.TryGetWorldRuleIndex(1,out int id)&&id==2&&g.Observe().AttemptByte==1,"retry appends to same shared vector and overwrites real map nodes");
  }
 }
 static void MissingAndRealRefusals()
 {
  using(var v=Vfs(null))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))
  {using(var p=Prefix.New_ConstructPrefixAt4d9010(g))C(p.Observe().ReturnedCalls==33&&g.Observe().LastFileLoadReturnedNull==true&&g.Observe().AttemptByte==1&&pool.Observe().BodiesCreated==0,"Missing is normal source return then later members");C(g.BorrowDiagnosticView().CopyCompletedBytes().Length==50,"real missing diagnostic");v.Dispose();pool.Dispose();using var next=Prefix.New_ConstructPrefixAt4d9010(g);C(g.Observe().LoaderCalls==1,"Missing attempt never reopened on warm prefix");}
  using(var v=Vfs(Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=2147483648,77")))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))
  {for(int retry=0;retry<2;retry++){Prefix? owner=null;R<Exception>(()=>Prefix.New_TestConstruct(g,(p,at,i)=>{owner=p;}),"real bounded getter refusal");C(owner!.Observe().ReturnedCalls==29&&owner.Observe().LiveHeldObjects==0&&g.Observe().AttemptByte==0&&g.BorrowGeneralView().ReadDword(24)==77,"real rule failure retained in shared owner; no later members");}C(g.Observe().LoaderCalls==2&&g.Observe().FlagStores==0,"retry same global prefix");}
  using(var v=Vfs(Sample()))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool,new New_MomentumSpecifiedLimits(MaxRules:0)))
  {R<Exception>(()=>Prefix.New_ConstructPrefixAt4d9010(g),"actual rule budget refusal");C(g.Observe().AttemptByte==0&&g.BorrowGeneralView().ReadDword(0)==11&&pool.Observe().InUse==0,"budget retains partial general and real Release");}
 }
 static void CleanupFailures()
 {
  using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var p=Prefix.New_ConstructPrefixAt4d9010(g);var children=Capture(p);var first=new Exception("first cleanup after actual release");var second=new Exception("second cleanup after actual release");p.Fault=(_,at,i)=>{if(at==Point.AfterRelease&&i==32)throw first;if(at==Point.AfterRelease&&i==31)throw second;};var e=R<AggregateException>(p.Dispose,"multiple NEW cleanup errors");faults++;C(ReferenceEquals(e.InnerExceptions[0],first)&&ReferenceEquals(e.InnerExceptions[1],second),"reverse-source cleanup error order");Released(p,children,33);
  p=Prefix.New_ConstructPrefixAt4d9010(g);var view=p.BorrowView();var member=(Recovered_Player87220Member)p.HeldForTest(31)!;var tree=(Recovered_FreshTreeHeader)Field(member,"tree")!;Set(tree,"<RootAt10>k__BackingField",tree.HeaderAt08);var retained=R<New_PlayerPrefixCleanupException>(p.Dispose,"actual existing nonfresh cleanup refusal");faults++;C(p.Observe().Stage==New_PlayerPrefixStage.CleanupIncomplete&&p.Observe().LiveHeldObjects==1&&ReferenceEquals(p.HeldForTest(31),member)&&p.CopyExecutedReleases().Length==32,"failed actual resource reference retained; all other components drained");R<ObjectDisposedException>(()=>view.ObserveByte(0),"partial cleanup guard");/* Test-only restoration of the deliberately poisoned fresh precondition; no production repair. */Set(tree,"<RootAt10>k__BackingField",null);retained.New_RetryCleanup();C(p.Observe().LiveHeldObjects==0&&p.CopyExecutedReleases().Length==33&&member.NewIsDisposed,"retry really releases retained same component");
  var operation=new Exception("operation");var cleanup=new Exception("cleanup");var combined=R<AggregateException>(()=>Prefix.New_TestConstruct(g,(_,at,i)=>{if(at==Point.AfterCall&&i==32)throw operation;if(at==Point.AfterRelease&&i==32)throw cleanup;}),"operation and release");faults++;C(ReferenceEquals(combined.InnerExceptions[0],operation)&&ReferenceEquals(combined.InnerExceptions[1],cleanup),"operation then cleanup propagation");
 }
 static void Real(string settings,string golden,string output)
 {
  var bytes=File.ReadAllBytes(settings);C(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","source package hash");var pak=new Recovered_KapkArchive(bytes);using var v=New_ClosedGsVfs.New_Construct(new[]{new Recovered_PakMount(0,"settings_s.pak",pak)},[]);using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);using var p=Prefix.New_ConstructPrefixAt4d9010(g);var view=p.BorrowView();using var j=JsonDocument.Parse(File.ReadAllBytes(golden));for(int i=0;i<16;i++)for(int k=0;k<14;k++)C(view.ReadRuleDword(i,k*4)==j.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(),"same original rule value");foreach(var b in j.RootElement.GetProperty("Bindings").EnumerateArray())C(view.TryGetWorldRuleIndex(b.GetProperty("Id").GetInt32(),out int found)&&found==b.GetProperty("ActualIndex").GetInt32(),"same actual464 bindings");
  C(g.ObserveRules().Rules==16&&g.ObserveRules().MappedWorldIds==464&&pool.Observe().Cached==1&&pool.Observe().InUse==0&&pool.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"complete file/INI release before returned prefix");using(var lease=pool.Recovered_AcquireAtF59378()){C(pool.Observe().BodiesCreated==1,"same recycled INI body acquired without new creation");}v.Dispose();pool.Dispose();using var second=Prefix.New_ConstructPrefixAt4d9010(g);C(g.Observe().LoaderCalls==1&&second.BorrowView().ReadRuleDword(0,0)==view.ReadRuleDword(0,0),"two prefix owners share same globals without re-open");
  var report=new{Profile="NEW owned first33 calls; pending4d9290",Calls=33,LastCall="4d927e",PendingCall="4d9290",PendingEntry="4f42e0",PendingOffset="872e8",Attempt=g.Observe().AttemptByte,LoaderCalls=g.Observe().LoaderCalls,Rules=g.ObserveRules().Rules,Bindings=464,MemberExtent=52,PlayerMaterialized=false};Directory.CreateDirectory(Path.GetDirectoryName(output)!);File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] a){if(a.Length!=3)throw new ArgumentException("settings, specified oracle, output");NormalAndLifetime();SharedOwnerLifetime();BoundaryFailures();MissingAndRealRefusals();ResourceCompositionFailures();CleanupFailures();Real(a[0],a[1],a[2]);Console.WriteLine($"PASS: {checks} assertions; {faults} deterministic boundary/cleanup failures; first33 actual calls; warm allocation {measuredBytes} CLR bytes");}
}
