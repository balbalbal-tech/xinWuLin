using System.Reflection;using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.GS;using Recovered.GS.Configuration;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.VfsPackOpen;using Jianxia2.Server.GS.MomentumGeneral;using Jianxia2.Server.GS.PlayerMomentum;using Jianxia2.Server.GS.PlayerConstructionPrefix;
using P=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerConstructionPrefix;using Point=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixTestPoint;using Kind=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixByteKind;using M=Jianxia2.Server.GS.Actors.Recovered_Player87328Member;
static class Program
{
 static int checks,faults;static long bytes33,bytes34,bytes37;static readonly int[] Offsets=[0x87328,0x874f8,0x87558];static readonly int[] Entries=[0x4f2a98,0xa2491c,0xa3cfa4];
 static void C(bool x,string s){checks++;if(!x)throw new Exception("FAIL: "+s);}
 static T R<T>(Action a,string s)where T:Exception{try{a();}catch(Exception e){if(e is T t){checks++;return t;}throw new Exception("FAIL wrong error: "+s,e);}throw new Exception("FAIL missing error: "+s);}
 static object? Field(object x,string s)=>x.GetType().GetField(s,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(x);
 static void Set(object x,string s,object? v)=>x.GetType().GetField(s,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(x,v);
 static byte[] Sample()=>Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
 static New_ClosedGsVfs Vfs(byte[]? b)=>New_ClosedGsVfs.New_Construct([],b is null?[]:new[]{new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(),b,"37-prefix-fixture")});
 static void Self(P p)=>C(ReferenceEquals(((Recovered_PlayerChild268<P>)p.HeldForTest(4)!).OwnerAt08.Value,p)&&p.BorrowView().Child268ReferencesThisOwner,"same actual root owns +268; no wrapped older root");
 static void Released(P p,int n)
 {
  C(p.Observe().Stage==New_PlayerPrefixStage.Disposed&&p.Observe().LiveHeldObjects==0,"all actual returned references drained");var releases=p.CopyExecutedReleases();C(releases.Length==n,"one recorded actual cleanup/drop per return");for(int i=0;i<n;i++)C(releases[i].Ordinal==n-1-i&&releases[i].PlayerOffset==PlayerPrefixSourceFacts.Calls[n-1-i].PlayerOffset,"actual reverse source release order");p.Dispose();C(p.CopyExecutedReleases().Length==n,"idempotent prefix release");
 }
 static New_PlayerPrefixByte Convert(Recovered_Player87328Byte b,int origin)=>b.Kind switch
 {Recovered_Player87328ByteKind.SymbolicVtable=>new(Kind.SymbolicVtable,null,b.Address,null,b.Symbol),Recovered_Player87328ByteKind.SymbolicFunction=>new(Kind.SymbolicFunction,null,b.Address,null,b.Symbol),Recovered_Player87328ByteKind.SelfReference=>new(Kind.SelfReference,null,null,origin+b.ReferenceOffset,null),Recovered_Player87328ByteKind.Scalar=>new(Kind.Scalar,b.Value,null,null,null),_=>default};
 static void FixedEntries()
 {
  var names=new[]{nameof(P.New_ConstructPrefixAt4d9010),nameof(P.New_Construct34CallPrefixAt4d9010),nameof(P.New_Construct37CallPrefixAt4d9010),nameof(P.New_Construct40CallPrefixAt4d9010),nameof(P.New_Construct43CallPrefixAt4d9010),nameof(P.New_Construct46CallPrefixAt4d9010),nameof(P.New_Construct49CallManagedCleanupPrefixAt4d9010)};var methods=typeof(P).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);C(methods.Select(x=>x.Name).Order().SequenceEqual(names.Order())&&methods.All(x=>x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(New_PlayerMomentumGlobals)),"exact seven fixed factories with actual globals only");
  C((int)New_PlayerPrefixStage.Constructing==0&&(int)New_PlayerPrefixStage.PendingMemberAt4d9290==1&&(int)New_PlayerPrefixStage.Disposed==2&&(int)New_PlayerPrefixStage.CleanupIncomplete==3&&(int)New_PlayerPrefixStage.PendingMemberAt4d92a2==4&&(int)New_PlayerPrefixStage.PendingMemberAt4d92d8==5,"old stage0-4 preserved; new stage5 appended");R<ArgumentNullException>(()=>P.New_Construct37CallPrefixAt4d9010(null!),"actual globals required");
  foreach(bool newestFirst in new[]{false,true})
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);P? newest=null;if(newestFirst)newest=P.New_Construct37CallPrefixAt4d9010(g);using var old33=P.New_ConstructPrefixAt4d9010(g);using var old34=P.New_Construct34CallPrefixAt4d9010(g);newest??=P.New_Construct37CallPrefixAt4d9010(g);using var p=newest;Self(old33);Self(old34);Self(p);
   C(old33.Observe()==new New_PlayerPrefixObservation(New_PlayerPrefixStage.PendingMemberAt4d9290,33,0x4d927e,0x4d9290,33,true),"original33 stop unchanged");C(old34.Observe()==new New_PlayerPrefixObservation(New_PlayerPrefixStage.PendingMemberAt4d92a2,34,0x4d9290,0x4d92a2,34,true),"original34 stop unchanged");C(p.Observe()==new New_PlayerPrefixObservation(New_PlayerPrefixStage.PendingMemberAt4d92d8,37,0x4d92c6,0x4d92d8,37,true),"37 returns actual three members and stops before unaccepted +875a8");
   C(((object?[])Field(old33,"held")!).Length==33&&((object?[])Field(old34,"held")!).Length==34&&((object?[])Field(p,"held")!).Length==37,"exact fixed reference capacities");C(old33.CopyReturnedCalls().SequenceEqual(p.CopyReturnedCalls().Take(33))&&old34.CopyReturnedCalls().SequenceEqual(p.CopyReturnedCalls().Take(34)),"unchanged old source call histories");
   var a=old33.BorrowView();var b=old34.BorrowView();var view=p.BorrowView();if(!newestFirst)for(int offset=0;offset<0x87328;offset++)C(b.ObserveByte(offset)==view.ObserveByte(offset),"complete prior bounded observation surface unchanged");
   var children=Enumerable.Range(34,3).Select(i=>(M)p.HeldForTest(i)!).ToArray();int[] widths=[0x1d0,96,80];
   for(int i=0;i<3;i++)
   {
    var child=children[i];C(child.SourceEntry==Entries[i]&&child.SourcePlayerOffset==Offsets[i]&&child.ObserveLifetime().Stage==New_Player87328Stage.Live,"actual correct independent factory held per slot");
    for(int o=0;o<widths[i];o++)C(view.ObserveByte(Offsets[i]+o)==Convert(child.ObserveRelativeByte(o),Offsets[i])&&a.ObserveByte(Offsets[i]+o).Kind==Kind.Unknown&&b.ObserveByte(Offsets[i]+o).Kind==Kind.Unknown,"same actual new member observation and preserved old unknowns/gaps");
   }
   C(view.ObserveByte(0x875a8).Kind==Kind.Unknown&&p.CopyReturnedCalls().All(x=>x.Entry!=0x4f367a),"unaccepted fourth constructor not executed or marked known");
   var data=(byte[])Field(children[1],"bytes")!;data[5]=0x6d;C(view.ObserveByte(0x874fd).Value==0x6d,"reads actual held72B backing");data[5]=0;
   var header=(Recovered_FreshCircularHeader)Field(children[1],"header")!;C(header.SourceConstructorEntry==0xa2c1ca&&view.ObserveByte(0x87540).ReferencePlayerOffset==0x87540,"same reused circular header self reference relocated correctly");
   for(int i=0;i<4;i++)C(!children[2].GetFunctionIdentity(i).NativeCallable&&view.ObserveByte(0x87558+i*8).AddressMatches(children[2].GetFunctionIdentity(i).SourceAddress),"actual noncallable creator identities retained");
   C(g.Observe().LoaderCalls==1&&view.ReadGeneralDword(0)==11&&view.ReadRuleDword(0,24)==22&&view.TryGetWorldRuleIndex(3,out int id)&&id==1,"three fixed paths share real rule owner and one cold load");
   old33.Dispose();Released(old33,33);old34.Dispose();Released(old34,34);R<ObjectDisposedException>(()=>b.ObserveByte(0),"disposed old view");C(view.ReadGeneralDword(0)==11,"old owners do not dispose surviving local/shared state");v.Dispose();pool.Dispose();using(var warm=P.New_Construct37CallPrefixAt4d9010(g)){Self(warm);C(g.Observe().LoaderCalls==1,"warm37 after provider disposal never reopens");}
   Array.Fill(data,(byte)0x95);p.Dispose();Released(p,37);C(data.All(x=>x==0)&&children.All(x=>x.ObserveLifetime().Stage==New_Player87328Stage.Disposed),"actual added children disposed and backing physically cleared");C(children[0].CopyCleanupSummary().SourceWrites==2&&children[1].CopyCleanupSummary().SourceReads==1&&children[2].CopyCleanupSummary().SourceReads==4,"real per-member source cleanup paths executed");R<ObjectDisposedException>(()=>view.ObserveByte(0x87558),"retained37 view blocked");C(g.TryGetWorldRuleIndex(1,out _),"borrowed rules survive all local disposal");
   using(var w=P.New_ConstructPrefixAt4d9010(g)){}using(var w=P.New_Construct34CallPrefixAt4d9010(g)){}using(var w=P.New_Construct37CallPrefixAt4d9010(g)){}
   long start=GC.GetAllocatedBytesForCurrentThread();using(var m=P.New_ConstructPrefixAt4d9010(g)){}bytes33=GC.GetAllocatedBytesForCurrentThread()-start;start=GC.GetAllocatedBytesForCurrentThread();using(var m=P.New_Construct34CallPrefixAt4d9010(g)){}bytes34=GC.GetAllocatedBytesForCurrentThread()-start;start=GC.GetAllocatedBytesForCurrentThread();using(var m=P.New_Construct37CallPrefixAt4d9010(g)){}bytes37=GC.GetAllocatedBytesForCurrentThread()-start;C(bytes33<2_000_000&&bytes34<2_000_000&&bytes37<2_000_000,"local allocation regression bound only");
  }
 }
 static void Boundaries()
 {
  var points=new List<(Point,int)>();for(int i=0;i<37;i++){points.Add((Point.BeforeCall,i));points.Add((Point.AfterCall,i));}points.Add((Point.AfterPlayerVptr,0));points.Add((Point.BeforePublish,37));
  foreach(var (point,index) in points)
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var error=new Exception("37-boundary");P? captured=null;New_PlayerPrefixView? view=null;M[] children=[];int completed=-1;
   var actual=R<Exception>(()=>P.New_TestConstruct37(g,(p,at,i)=>{if(at==Point.BeforeCall&&i==1)C(p.Observe().PlayerVptrWritten,"derived vptr before second call");if(at==Point.AfterCall&&i==0)C(!p.Observe().PlayerVptrWritten,"base returns before derived vptr");if(at==point&&i==index){captured=p;view=p.BorrowView();completed=p.Observe().ReturnedCalls;if(completed>=5)Self(p);children=Enumerable.Range(34,3).Select(j=>p.HeldForTest(j)).OfType<M>().ToArray();C(Enumerable.Range(completed,37-completed).All(j=>p.HeldForTest(j) is null),"later actual factories have not executed");throw error;}}),"fixed37 boundary failure");faults++;
   C(ReferenceEquals(actual,error)&&completed==(point==Point.BeforeCall?index:point==Point.AfterCall?index+1:point==Point.AfterPlayerVptr?1:37),"exact actual returned prefix and same exception");Released(captured!,completed);R<ObjectDisposedException>(()=>view!.ObserveByte(0),"failed prefix guard");C(children.All(x=>x.ObserveLifetime().Stage==New_Player87328Stage.Disposed),"actual returned suffix children drained");C(g.Observe().AttemptByte==(completed>=30?1:0)&&g.Observe().LoaderCalls==(completed>=30?1:0)&&pool.Observe().InUse==0&&v.Observe().ActiveFiles==0,"source shared gate ordering preserved");
  }
 }
 sealed class Uncalled:IDisposable{public int Calls;public void Dispose(){Calls++;}}
 static void CleanupRetention()
 {
  using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);
  foreach(bool both in new[]{false,true})
  {
   var p=P.New_Construct37CallPrefixAt4d9010(g);var view=p.BorrowView();var circle=(M)p.HeldForTest(35)!;var creators=(M)p.HeldForTest(36)!;var header=(Recovered_FreshCircularHeader)Field(circle,"header")!;var instances=(object?[])Field(creators,"instances")!;var poison=new Uncalled();instances[2]=poison;if(both)Set(header,"linkAt00",Recovered_FreshCircularHeader.Recovered_ConstructAtA2c1ca().Sentinel);
   var keeper=R<New_PlayerPrefixCleanupException>(p.Dispose,"actual37 suffix cleanup refusal");faults++;var failed=both?new[]{35,36}:new[]{36};C(p.Observe().LiveHeldObjects==failed.Length&&failed.All(i=>p.HeldForTest(i) is M)&&p.CopyExecutedReleases().Select(x=>x.Ordinal).SequenceEqual(Enumerable.Range(0,37).Reverse().Except(failed))&&poison.Calls==0,"real failed owners retained while every other member drains; no invented callback");R<ObjectDisposedException>(()=>view.ObserveByte(0x87558),"failed local view guard");C(g.TryGetWorldRuleIndex(1,out _),"shared rules survive failed local cleanup");if(both)C(keeper.InnerException is AggregateException errors&&errors.InnerExceptions.Count==2,"two actual cleanup refusals retained in reverse operation order");
   // Only restore deliberately poisoned test preconditions; production retry never repairs state.
   instances[2]=null;if(both)Set(header,"linkAt00",header.Sentinel);keeper.New_RetryCleanup();C(p.Observe().LiveHeldObjects==0&&failed.All(i=>p.CopyExecutedReleases().Any(x=>x.Ordinal==i))&&creators.CopyCleanupSummary().SourceReads==4,"same retained resources really release on explicit retry");
  }
  var operation=new Exception("operation after37");P? failedOwner=null;object?[]? slots=null;
  var aggregate=R<AggregateException>(()=>P.New_TestConstruct37(g,(p,at,i)=>{if(at==Point.AfterCall&&i==36){failedOwner=p;slots=(object?[])Field((M)p.HeldForTest(36)!,"instances")!;slots[0]=new Uncalled();throw operation;}}),"operation and actual retained cleanup");faults++;
  C(ReferenceEquals(aggregate.InnerExceptions[0],operation)&&aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException&&failedOwner!.Observe().LiveHeldObjects==1,"operation first and same owner retained");slots![0]=null;((New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1]).New_RetryCleanup();C(failedOwner!.Observe().LiveHeldObjects==0,"nested actual retry");
 }
 static Action<string>? poolHook;
 static void PoolHook<T>(string at,T unused)=>poolHook?.Invoke(at);
 static void Hook(Recovered_KIniRecycle pool,Action<string>? hook){poolHook=hook;var f=pool.GetType().GetField("Fault",BindingFlags.Instance|BindingFlags.NonPublic)!;var m=typeof(Program).GetMethod(nameof(PoolHook),BindingFlags.Static|BindingFlags.NonPublic)!.MakeGenericMethod(f.FieldType.GenericTypeArguments[1]);f.SetValue(pool,hook is null?null:Delegate.CreateDelegate(f.FieldType,m));}
 static void SharedState()
 {
  using(var v=Vfs(null))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))using(var p=P.New_Construct37CallPrefixAt4d9010(g))C(p.Observe().ReturnedCalls==37&&g.Observe().AttemptByte==1&&g.Observe().LastFileLoadReturnedNull==true,"Missing normal return still executes actual suffix");
  using(var v=Vfs(Sample()))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))
  {
   bool armed=false,fired=false;var error=new Exception("actual INI Release");P? owner=null;Hook(pool,at=>{if(at=="after-parse")armed=true;if(armed&&!fired&&at=="after-count-zero"){fired=true;throw error;}});var actual=R<Exception>(()=>P.New_TestConstruct37(g,(p,_,_)=>owner=p),"actual shared Release failure");faults++;Hook(pool,null);
   C(ReferenceEquals(error,actual)&&owner!.Observe().ReturnedCalls==29&&owner.Observe().LiveHeldObjects==0&&g.Observe().AttemptByte==0&&g.ObserveRules().Rules==2&&pool.Observe().InUse==0&&v.Observe().ActiveFiles==0,"no later members, real partial shared rules and actual resources drained");using var retry=P.New_Construct37CallPrefixAt4d9010(g);C(g.ObserveRules().Rules==4&&g.TryGetWorldRuleIndex(1,out int index)&&index==2&&retry.Observe().ReturnedCalls==37,"real same globals retry precedes full suffix");var view=retry.BorrowView();g.Dispose();C(view.ObserveByte(0x871b4).Value==10&&view.ObserveByte(0x874f8).Value==0,"shared disposal preserves local actual state");R<ObjectDisposedException>(()=>view.ReadGeneralDword(0),"borrowed shared lifetime guard");
  }
 }
 static void Real(string settings,string oracle,string output)
 {
  var bytes=File.ReadAllBytes(settings);C(System.Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original input identity");var pak=new Recovered_KapkArchive(bytes);using var v=New_ClosedGsVfs.New_Construct(new[]{new Recovered_PakMount(0,"settings_s.pak",pak)},[]);using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);using var p=P.New_Construct37CallPrefixAt4d9010(g);Self(p);var view=p.BorrowView();using var j=JsonDocument.Parse(File.ReadAllBytes(oracle));for(int i=0;i<16;i++)for(int k=0;k<14;k++)C(view.ReadRuleDword(i,k*4)==j.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(),"real16 rules");foreach(var b in j.RootElement.GetProperty("Bindings").EnumerateArray())C(view.TryGetWorldRuleIndex(b.GetProperty("Id").GetInt32(),out int found)&&found==b.GetProperty("ActualIndex").GetInt32(),"real464 bindings");
  C(p.Observe().ReturnedCalls==37&&g.ObserveRules().Rules==16&&g.ObserveRules().MappedWorldIds==464&&pool.Observe().InUse==0&&pool.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"real provider cleanup before37 publication");var report=new{Profile="NEW same owner fixed first37 calls",Calls=37,LastCall="4d92c6",PendingCall="4d92d8",PendingEntry="4f367a",PendingOffset="875a8",Attempt=g.Observe().AttemptByte,LoaderCalls=g.Observe().LoaderCalls,Rules=g.ObserveRules().Rules,Bindings=464,UnresolvedIndependentMembers=24,InventoryReductionFromComposition=0,PlayerMaterialized=false};Directory.CreateDirectory(Path.GetDirectoryName(output)!);File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static bool AddressMatches(this New_PlayerPrefixByte b,int address)=>b.Kind==Kind.SymbolicFunction&&b.SymbolicAddress==address;
 static void Main(string[] a){if(a.Length!=3)throw new ArgumentException("settings, oracle, output");FixedEntries();Boundaries();CleanupRetention();SharedState();Real(a[0],a[1],a[2]);Console.WriteLine($"PASS: {checks} assertions; {faults} managed failures; fixed33/34/37 same owner; warm CLR allocation33={bytes33}, allocation34={bytes34}, allocation37={bytes37}");}
}
