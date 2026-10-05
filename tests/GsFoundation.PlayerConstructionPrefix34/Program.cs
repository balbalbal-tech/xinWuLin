using System.Reflection;using System.Text;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.Server.GS.Files;using Jianxia2.GS;using Recovered.GS.Configuration;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.VfsPackOpen;using Jianxia2.Server.GS.MomentumGeneral;using Jianxia2.Server.GS.PlayerMomentum;using Jianxia2.Server.GS.PlayerConstructionPrefix;
using P=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerConstructionPrefix;using Point=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixTestPoint;using Kind=Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixByteKind;
static class Program
{
 static int checks,faults;static long allocation33,allocation34;
 static void C(bool x,string m){checks++;if(!x)throw new Exception("FAIL: "+m);}
 static T R<T>(Action a,string m)where T:Exception{try{a();}catch(Exception e){if(e is T x){checks++;return x;}throw new Exception("FAIL wrong error: "+m,e);}throw new Exception("FAIL missing error: "+m);}
 static byte[] Sample()=>Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
 static New_ClosedGsVfs Vfs(byte[]? b)=>New_ClosedGsVfs.New_Construct([],b is null?[]:new[]{new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(),b,"34-prefix-fixture")});
 static object? Field(object x,string name)=>x.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(x);
 static void Set(object x,string name,object? v)=>x.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(x,v);
 static Recovered_FreshTreeHeader Header(Recovered_PlayerChild872e8 x)=>(Recovered_FreshTreeHeader)Field(x,"tree")!;
 static void Self(P p)=>C(ReferenceEquals(((Recovered_PlayerChild268<P>)p.HeldForTest(4)!).OwnerAt08.Value,p)&&p.BorrowView().Child268ReferencesThisOwner,"same actual prefix root is +268 owner");
 static void Released(P p,int n)
 {
  C(p.Observe().Stage==New_PlayerPrefixStage.Disposed&&p.Observe().LiveHeldObjects==0,"actual owned references drained");var rows=p.CopyExecutedReleases();C(rows.Length==n,"one actual cleanup/drop per returned child");for(int j=0;j<n;j++)C(rows[j].Ordinal==n-1-j&&rows[j].PlayerOffset==PlayerPrefixSourceFacts.Calls[n-1-j].PlayerOffset,"actual reverse cleanup order");p.Dispose();C(p.CopyExecutedReleases().Length==n,"idempotent prefix disposal");
 }
 static void BothEntries()
 {
  var api=typeof(P).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);var names=new[]{nameof(P.New_ConstructPrefixAt4d9010),nameof(P.New_Construct34CallPrefixAt4d9010),nameof(P.New_Construct37CallPrefixAt4d9010),nameof(P.New_Construct40CallPrefixAt4d9010),nameof(P.New_Construct43CallPrefixAt4d9010),nameof(P.New_Construct46CallPrefixAt4d9010),nameof(P.New_Construct49CallManagedCleanupPrefixAt4d9010)};C(api.Select(x=>x.Name).Order().SequenceEqual(names.Order())&&api.All(x=>x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(New_PlayerMomentumGlobals)),"seven explicitly named fixed public factories, no count/Ready/import flag");
  C((int)New_PlayerPrefixStage.Constructing==0&&(int)New_PlayerPrefixStage.PendingMemberAt4d9290==1&&(int)New_PlayerPrefixStage.Disposed==2&&(int)New_PlayerPrefixStage.CleanupIncomplete==3&&(int)New_PlayerPrefixStage.PendingMemberAt4d92a2==4,"existing stage values preserved; new value appended");
  R<ArgumentNullException>(()=>P.New_Construct34CallPrefixAt4d9010(null!),"new fixed factory requires actual globals");
  foreach(bool newFirst in new[]{false,true})
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);
   using var first=newFirst?P.New_Construct34CallPrefixAt4d9010(g):P.New_ConstructPrefixAt4d9010(g);using var second=newFirst?P.New_ConstructPrefixAt4d9010(g):P.New_Construct34CallPrefixAt4d9010(g);var old=newFirst?second:first;var added=newFirst?first:second;Self(old);Self(added);
   C(old.Observe()==new New_PlayerPrefixObservation(New_PlayerPrefixStage.PendingMemberAt4d9290,33,0x4d927e,0x4d9290,33,true),"old fixed entry observation unchanged");
   C(added.Observe()==new New_PlayerPrefixObservation(New_PlayerPrefixStage.PendingMemberAt4d92a2,34,0x4d9290,0x4d92a2,34,true),"new fixed entry holds actual34 and stops at next source call");
   C(((object?[])Field(old,"held")!).Length==33&&((object?[])Field(added,"held")!).Length==34,"only fixed33/34 reference slots allocated");
   C(old.CopyReturnedCalls().SequenceEqual(added.CopyReturnedCalls().Take(33))&&added.CopyReturnedCalls()[33]==new New_PlayerPrefixCall(33,0x4d9290,0x4f42e0,0x872e8,48),"existing history unchanged and exactly one source call appended");
   var a=old.BorrowView();var b=added.BorrowView();if(!newFirst)for(int o=0;o<0x872e8;o++)C(a.ObserveByte(o)==b.ObserveByte(o),"existing complete bounded observation surface equal");
   var child=(Recovered_PlayerChild872e8)added.HeldForTest(33)!;var header=Header(child);
   for(int i=0;i<64;i++)
   {
    var expected=child.ObserveRelativeByte(i);var actual=b.ObserveByte(0x872e8+i);C(a.ObserveByte(0x872e8+i).Kind==Kind.Unknown,"old33 does not claim new member or gap");
    C(expected.Kind==Recovered_Player872e8ByteKind.SelfReference?actual.Kind==Kind.SelfReference&&actual.ReferencePlayerOffset==0x872f0:actual.Value==expected.Value&&actual.Kind==(expected.Kind==Recovered_Player872e8ByteKind.Scalar?Kind.Scalar:Kind.Unknown),"new view routes held child and retains all unknown bytes/gap");
   }
   Set(header,"<DwordAt08>k__BackingField",0x42);C(b.ObserveByte(0x872f0).Value==0x42,"actual held new header, not copied facts");Set(header,"<DwordAt08>k__BackingField",0); // test-only restoration
   C(g.Observe().LoaderCalls==1&&a.ReadGeneralDword(0)==11&&b.ReadRuleDword(0,24)==22&&b.TryGetWorldRuleIndex(3,out int index)&&index==1,"both fixed paths share real rules and one cold load");
   old.Dispose();Released(old,33);R<ObjectDisposedException>(()=>a.ObserveByte(0),"old retained local view");C(b.ReadGeneralDword(0)==11&&g.Observe().AttemptByte==1,"old disposal preserves new view/shared owner");
   v.Dispose();pool.Dispose();using(var warm=P.New_Construct34CallPrefixAt4d9010(g)){Self(warm);C(g.Observe().LoaderCalls==1,"warm34 after provider disposal does not reopen");}
   added.Dispose();Released(added,34);C(child.CopyCleanupSummary()==new New_Player872e8Cleanup(true,1,0,true,false),"new held member really fresh-cleans then NEW drops");R<ObjectDisposedException>(()=>b.ObserveByte(0x872f0),"new retained view invalidated");C(g.TryGetWorldRuleIndex(1,out _),"both local owners preserve borrowed rules");
   using(var warm33=P.New_ConstructPrefixAt4d9010(g)){}using(var warm34=P.New_Construct34CallPrefixAt4d9010(g)){}
   long before=GC.GetAllocatedBytesForCurrentThread();using(var measured=P.New_ConstructPrefixAt4d9010(g)){}allocation33=GC.GetAllocatedBytesForCurrentThread()-before;
   before=GC.GetAllocatedBytesForCurrentThread();using(var measured=P.New_Construct34CallPrefixAt4d9010(g)){}allocation34=GC.GetAllocatedBytesForCurrentThread()-before;C(allocation33<2_000_000&&allocation34<2_000_000,"bounded allocation regression only, not pool/sizeof");
  }
 }
 static void Boundaries()
 {
  var points=new List<(Point,int)>();for(int i=0;i<34;i++){points.Add((Point.BeforeCall,i));points.Add((Point.AfterCall,i));}points.Add((Point.AfterPlayerVptr,0));points.Add((Point.BeforePublish,34));
  foreach(var (point,index) in points)
  {
   using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);var error=new Exception("34-boundary");P? captured=null;New_PlayerPrefixView? view=null;Recovered_PlayerChild872e8? child=null;int completed=-1;
   var actual=R<Exception>(()=>P.New_TestConstruct34(g,(p,at,i)=>
   {if(at==Point.BeforeCall&&i==1)C(p.Observe().PlayerVptrWritten,"vptr before second source call");if(at==Point.AfterCall&&i==0)C(!p.Observe().PlayerVptrWritten,"vptr after actual base return");if(at==point&&i==index){captured=p;view=p.BorrowView();completed=p.Observe().ReturnedCalls;if(completed>=5)Self(p);child=p.HeldForTest(33) as Recovered_PlayerChild872e8;C(Enumerable.Range(completed,34-completed).All(n=>p.HeldForTest(n) is null),"no later constructors preexecuted");throw error;}}),"34 construction boundary");faults++;
   C(ReferenceEquals(error,actual)&&completed==(point==Point.BeforeCall?index:point==Point.AfterCall?index+1:point==Point.AfterPlayerVptr?1:34),"same operation error and exact real returned prefix");Released(captured!,completed);R<ObjectDisposedException>(()=>view!.ObserveByte(0),"failed34 retained view");
   C(g.Observe().AttemptByte==(completed>=30?1:0)&&g.Observe().LoaderCalls==(completed>=30?1:0)&&pool.Observe().InUse==0&&v.Observe().ActiveFiles==0,"actual shared gate ordering and resources");
   if(child is not null)C(child.ObserveLifetime().Stage==New_Player872e8Stage.Disposed&&child.CopyCleanupSummary().NewReferenceDropped,"returned new member actually cleaned on failure");
  }
 }
 static Action<string>? poolHook;
 static void PoolHook<T>(string at,T unused)=>poolHook?.Invoke(at);
 static void Hook(Recovered_KIniRecycle pool,Action<string>? hook)
 {poolHook=hook;var f=pool.GetType().GetField("Fault",BindingFlags.Instance|BindingFlags.NonPublic)!;var m=typeof(Program).GetMethod(nameof(PoolHook),BindingFlags.Static|BindingFlags.NonPublic)!.MakeGenericMethod(f.FieldType.GenericTypeArguments[1]);f.SetValue(pool,hook is null?null:Delegate.CreateDelegate(f.FieldType,m));}
 static void RealSharedFailureAndLifetime()
 {
  using(var v=Vfs(null))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))using(var p=P.New_Construct34CallPrefixAt4d9010(g))
  {C(p.Observe().ReturnedCalls==34&&g.Observe().AttemptByte==1&&g.Observe().LastFileLoadReturnedNull==true,"normal Missing proceeds to actual34");}
  using(var v=Vfs(Sample()))using(var pool=new Recovered_KIniRecycle())using(var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool))
  {
   var error=new Exception("actual INI Release failure");bool armed=false,fired=false;P? owner=null;
   Hook(pool,at=>{if(at=="after-parse")armed=true;if(armed&&!fired&&at=="after-count-zero"){fired=true;throw error;}});
   var actual=R<Exception>(()=>P.New_TestConstruct34(g,(p,_,_)=>owner=p),"real INI Release failure prevents later constructors");faults++;Hook(pool,null);
   C(ReferenceEquals(error,actual)&&owner!.Observe().ReturnedCalls==29&&owner.Observe().LiveHeldObjects==0&&g.Observe().AttemptByte==0&&g.ObserveRules().Rules==2,"shared partial writes survive while no local momentum/later member returns");
   C(pool.Observe().InUse==0&&pool.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"actual failed INI/file resources drained");
   using var retry=P.New_Construct34CallPrefixAt4d9010(g);C(retry.Observe().ReturnedCalls==34&&g.ObserveRules().Rules==4&&g.TryGetWorldRuleIndex(1,out int id)&&id==2,"actual same globals retry appends/overwrites then constructs new member");var view=retry.BorrowView();g.Dispose();C(view.ObserveByte(0x871b4).Value==10&&view.ObserveByte(0x872f0).Value==0,"shared disposal preserves real local bytes");R<ObjectDisposedException>(()=>view.ReadGeneralDword(0),"shared lifetime remains guarded");
  }
 }
 static void RetainedCleanup()
 {
  using var v=Vfs(Sample());using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);
  var p=P.New_Construct34CallPrefixAt4d9010(g);var view=p.BorrowView();var child=(Recovered_PlayerChild872e8)p.HeldForTest(33)!;var header=Header(child);Set(header,"<RootAt10>k__BackingField",header.HeaderAt08);
  var keeper=R<New_PlayerPrefixCleanupException>(p.Dispose,"actual new child refuses cleanup");faults++;
  C(p.Observe().Stage==New_PlayerPrefixStage.CleanupIncomplete&&p.Observe().LiveHeldObjects==1&&ReferenceEquals(p.HeldForTest(33),child)&&p.CopyExecutedReleases().Select(x=>x.Ordinal).SequenceEqual(Enumerable.Range(0,33).Reverse()),"same last child retained while all33 predecessors drain");R<ObjectDisposedException>(()=>view.ObserveByte(0x872f0),"failed prefix view closed");C(g.TryGetWorldRuleIndex(1,out _),"failed local cleanup does not dispose shared owner");
  // Only the deliberately poisoned test precondition is restored. Neither retry repairs state.
  Set(header,"<RootAt10>k__BackingField",null);keeper.New_RetryCleanup();C(p.Observe().LiveHeldObjects==0&&p.CopyExecutedReleases().Last().Ordinal==33&&child.ObserveLifetime().NewReferenceDrops==1,"retry cleans retained actual child then records release");
  var operation=new Exception("operation after34");P? failed=null;Recovered_FreshTreeHeader? retained=null;
  var aggregate=R<AggregateException>(()=>P.New_TestConstruct34(g,(s,at,i)=>{if(at==Point.AfterCall&&i==33){failed=s;retained=Header((Recovered_PlayerChild872e8)s.HeldForTest(33)!);Set(retained,"<RootAt10>k__BackingField",retained.HeaderAt08);throw operation;}}),"operation plus actual retained cleanup");faults++;
  C(ReferenceEquals(aggregate.InnerExceptions[0],operation)&&aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException&&failed!.Observe().LiveHeldObjects==1,"operation first; cleanup exception owns the failed same prefix");Set(retained!,"<RootAt10>k__BackingField",null);((New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1]).New_RetryCleanup();C(failed!.Observe().LiveHeldObjects==0,"nested exception retry really drains last resource");
 }
 static void Real(string settings,string oracle,string output)
 {
  var bytes=File.ReadAllBytes(settings);C(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original settings identity");var pak=new Recovered_KapkArchive(bytes);using var v=New_ClosedGsVfs.New_Construct(new[]{new Recovered_PakMount(0,"settings_s.pak",pak)},[]);using var pool=new Recovered_KIniRecycle();using var g=New_PlayerMomentumGlobals.New_ConstructFresh(v,pool);using var p=P.New_Construct34CallPrefixAt4d9010(g);Self(p);var view=p.BorrowView();using var expected=JsonDocument.Parse(File.ReadAllBytes(oracle));for(int i=0;i<16;i++)for(int k=0;k<14;k++)C(view.ReadRuleDword(i,k*4)==expected.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(),"real16 rule payload");foreach(var b in expected.RootElement.GetProperty("Bindings").EnumerateArray())C(view.TryGetWorldRuleIndex(b.GetProperty("Id").GetInt32(),out int found)&&found==b.GetProperty("ActualIndex").GetInt32(),"real464 bindings");
  C(p.Observe().ReturnedCalls==34&&g.ObserveRules().Rules==16&&g.ObserveRules().MappedWorldIds==464&&pool.Observe().InUse==0&&pool.Observe().LiveArenaBytes==0&&v.Observe().ActiveFiles==0,"real provider cleanup before publication");
  var report=new{Profile="NEW same owner fixed first34 calls",Calls=34,LastCall="4d9290",PendingCall="4d92a2",PendingEntry="4f2a98",PendingOffset="87328",Attempt=g.Observe().AttemptByte,LoaderCalls=g.Observe().LoaderCalls,Rules=g.ObserveRules().Rules,Bindings=464,UnresolvedIndependentMembers=27,PlayerMaterialized=false};Directory.CreateDirectory(Path.GetDirectoryName(output)!);File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
 }
 static void Main(string[] a){if(a.Length!=3)throw new ArgumentException("settings, rule oracle, output");BothEntries();Boundaries();RealSharedFailureAndLifetime();RetainedCleanup();Real(a[0],a[1],a[2]);Console.WriteLine($"PASS: {checks} assertions; {faults} managed boundary/cleanup failures; fixed33/fixed34 same owner; warm CLR allocation33={allocation33}, allocation34={allocation34}");}
}
