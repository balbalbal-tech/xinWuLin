using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=7||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("envelope maps source-nav fresh-output host-map8-nav projection business-data");
if(Directory.Exists(args[3]))throw new IOException("output exists");Directory.CreateDirectory(args[3]);
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is ArgumentException or InvalidOperationException or InvalidDataException or AggregateException){checks++;return;}throw new Exception("accepted:"+name);}
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
var envelope=JsonNode.Parse(File.ReadAllBytes(args[0]))!;
var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[0]),json)!;
var oldOut=Path.Combine(args[3],"old");SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],oldOut,true);
var old=SourceWorldStartup.Load(Path.Combine(oldOut,"launch.json"),args[1],args[2]);
Check(old.FixedPopulation!.MembershipProfile is null,"old profile null");
Check(!File.ReadAllText(Path.Combine(oldOut,"launch.json")).Contains("membershipProfile"),"null omitted from complete launch");
envelope["inputs"]!["fixedPopulation"]!["membershipProfile"]=SourceFixedPopulationPlan.SharedStationaryMembershipProfile;
var newEnvelope=Path.Combine(args[3],"shared-envelope.json");File.WriteAllText(newEnvelope,envelope.ToJsonString(json));
var newOut=Path.Combine(args[3],"shared");SourceWorldContractPreparation.PrepareBundle(newEnvelope,args[1],args[2],newOut,true);
var startup=SourceWorldStartup.Load(Path.Combine(newOut,"launch.json"),args[1],args[2]);
Check(startup.Revalidate(args[1],args[2]).Identity==startup.Identity,"real revalidation");
Check(startup.FixedPopulation!.IdentitySha256!=old.FixedPopulation.IdentitySha256&&startup.Identity!=old.Identity,"profile changes full plan identity");
Check(startup.FixedPopulation.Entries.Select(e=>e.Plan!.OriginIdentitySha256).SequenceEqual(old.FixedPopulation.Entries.Select(e=>e.Plan!.OriginIdentitySha256)),"source origins unchanged");
var wrong=JsonNode.Parse(File.ReadAllBytes(Path.Combine(newOut,"launch.json")))!;
wrong["fixedPopulation"]!["expectedPlanSha256"]=old.FixedPopulation.IdentitySha256;
var wrongPath=Path.Combine(args[3],"wrong-pin.json");File.WriteAllText(wrongPath,wrong.ToJsonString(json));
Reject(()=>SourceWorldStartup.Load(wrongPath,args[1],args[2]),"old plan pin rejects shared mode");
foreach(var profile in new[]{"","unknown"}){var invalid=envelope.DeepClone();invalid["inputs"]!["fixedPopulation"]!["membershipProfile"]=profile;var p=Path.Combine(args[3],"bad-profile.json");File.WriteAllText(p,invalid.ToJsonString(json));Reject(()=>SourceWorldContractPreparation.PrepareBundle(p,args[1],args[2],Path.Combine(args[3],"invalid-output")),"unknown profile");}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(File.ReadAllBytes(args[1])))],original.Inputs.LooseFiles.Select(x=>new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),File.ReadAllBytes(x.Path),x.Sha256)).ToArray());
Check(source.TryRead(gbk.GetBytes("\\maps\\"+startup.Plan.Map.MapStem+".wor"),out var wor),"real WOR");
var mapList=File.ReadAllBytes(original.Inputs.LooseFiles.Single(x=>x.VirtualPath=="\\maps\\map_list.ini").Path);
var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);
using(var worlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(nav,wor!.Bytes)]))
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))
using(var registry=pool.CreateRegistry(nav))
{
 var world=worlds.FindBySourceMapId(100)!;
 try
 {
 SourceWorldPopulation? retained=null;
 var population=SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],x=>retained=x);
 Check(ReferenceEquals(retained,population),"retained actual Population before initialization");
 Check(population.Entries.Count==38,"actual Population creates 38 fixed roots");
 using(var entries=new MobileOrdinaryMapEntries(population.Entries,sourcePlan:startup.Plan,sourceBinding:startup.RuntimeMapBinding,fixedPlan:startup.FixedPopulation))
 {
  population.CommitMembership();Check(population.FixedReceipts.Count==38,"actual sampler membership commit");
  foreach(var e in population.Entries)
  {
   var root=e.Creature.InspectFixedRuntime();var p=e.Creature.SourceFixed!.Plan.Native;var loc=world.LocateNativePoint(p.X,p.Y)!;
   Check(root.PrivateShimLocation.Map==world.WorldIndex&&root.PrivateShimLocation.Region==loc.RegionArrayIndex,"actual world slot and region");
   Check(root.PrivateShimLocation.BaseX+(root.PrivateShimLocation.OffsetX>>10)==p.X&&root.PrivateShimLocation.BaseY+(root.PrivateShimLocation.OffsetY>>10)==p.Y,"original native coordinates");
   Check(population.FindFixed(e) is not null&&ReferenceEquals(population.FindFixed(e)!.Creation,e.CreationIdentity),"real receipt exact creation");
  }
  var firstEntry=population.Entries[0];var exactSession=Session(population);
  firstEntry.Creature.RequireFixedSharedMembership(exactSession,world,population.WorldEpoch);Check(true,"exact session membership accepted");
  Reject(()=>firstEntry.Creature.RequireFixedSharedMembership(exactSession,world,"old-epoch"),"old epoch membership rejected");
  using(var alternateWorlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(nav,wor!.Bytes)]))
  {Reject(()=>firstEntry.Creature.RequireFixedSharedMembership(exactSession,alternateWorlds.FindBySourceMapId(100)!,population.WorldEpoch),"same slot different actual world rejected");}
  Reject(()=>population.CloseSharedFixed(),"cannot close live population");
 }
 population.RetrySharedFixedCleanup();population.RetrySharedFixedCleanup();Check(population.SharedFixedClosed,"all entries retire then close");

 SourceFixedSharedRegionSession Session(SourceWorldPopulation p)=>(SourceFixedSharedRegionSession)typeof(SourceWorldPopulation).GetField("fixedSession",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p)!;
 foreach(var failureAt in new[]{0,1,17,37})
 {
  SourceWorldPopulation? failed=null;
  Reject(()=>SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],p=>
  {failed=p;p.SharedProfileFaultForTest=stage=>{if(stage=="before-fixed:"+failureAt)throw new InvalidOperationException("test_nth_fixed_failure");};}),"nth fixed allocation failure");
  Check(failed is not null&&failed.SharedFixedClosed&&failed.Entries.Count==failureAt,"partial Population cleanup retained and closed");
  failed!.RetrySharedFixedCleanup();
 }
 SourceWorldPopulation? badCommit=null;
 var commitPopulation=SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],p=>badCommit=p);
 using(var commitEntries=new MobileOrdinaryMapEntries(commitPopulation.Entries,sourcePlan:startup.Plan,sourceBinding:startup.RuntimeMapBinding,fixedPlan:startup.FixedPopulation))
 {
  commitPopulation.SharedProfileFaultForTest=stage=>{if(stage=="before-fixed-commit")throw new InvalidOperationException("test_commit_failure");};
  Reject(()=>commitPopulation.CommitMembership(),"actual Commit failure");
  Check(ReferenceEquals(badCommit,commitPopulation)&&commitPopulation.FixedReceipts.Count==0,"failed fixed Commit publishes no receipts");
 }
 commitPopulation.RetrySharedFixedCleanup();Check(commitPopulation.SharedFixedClosed,"Commit failure cleanup");
 SourceWorldPopulation? orphanPopulation=null;int orphanRetires=0;Exception? orphanError=null;
 try{SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],p=>
 {
  orphanPopulation=p;p.SharedProfileFaultForTest=stage=>
  {
   if(stage!="before-fixed:1")return;
   var session=Session(p);var survivor=p.Entries[0];var before=survivor.Creature.InspectFixedRuntime();
   session.BeforeEntryConstructionForTest=()=>
   {
    var after=survivor.Creature.InspectFixedRuntime();
    Check(ReferenceEquals(before.RootLifetime,after.RootLifetime)&&ReferenceEquals(before.FifoLifetime,after.FifoLifetime)&&after.PoolResolvesSame,"orphan construction does not replace survivor");
    throw new InvalidOperationException("test_entry_after_register");
   };
   session.BeforeRetireForTest=uid=>{if(uid==920001&&++orphanRetires<=2)throw new InvalidOperationException("test_orphan_retire");};
  };
 });}catch(Exception ex){orphanError=ex;}
 Check(orphanError is AggregateException&&orphanError.ToString().Contains("test_entry_after_register")&&orphanError.ToString().Contains("test_orphan_retire"),"orphan init and cleanup errors retained");
 Check(orphanPopulation is not null&&!orphanPopulation.SharedFixedClosed&&orphanPopulation.Entries.Count==1,"unpublished entry owner retained after cleanup failure");
 orphanPopulation!.RetrySharedFixedCleanup();orphanPopulation.RetrySharedFixedCleanup();
 Check(orphanPopulation.SharedFixedClosed&&orphanRetires==3,"registered orphan canonical retried and closed exactly once");
 var replacement=SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],_=>{});
 Check(replacement.Entries.Count==38,"same registry capacity reusable after all failure stages");
 using(var replacementEntries=new MobileOrdinaryMapEntries(replacement.Entries,sourcePlan:startup.Plan,sourceBinding:startup.RuntimeMapBinding,fixedPlan:startup.FixedPopulation))
 {
 try{worlds.Dispose();Reject(()=>replacement.CommitMembership(),"retired world cannot publish membership");
 replacement.RetrySharedFixedCleanup();Check(replacement.SharedFixedClosed,"retired world still allows exact cleanup");}catch(Exception ex){Console.Error.WriteLine("RETIRED_WORLD_FAILURE:"+ex);throw;}
 }

 }catch(Exception ex){Console.Error.WriteLine("POPULATION_TEST_FAILURE:"+ex);throw;}
}
var nav8=args[4];var projection=args[5];
string[] launchArgs=["--mobile-bootstrap-profile",Jianxia2.Shared.SourceWorld.SourceWorldWire.Profile,"--mobile-bootstrap-projection",projection,"--mobile-source-world-config",Path.Combine(newOut,"launch.json"),"--business-data",args[6],"--maps",args[1],"--data-dir",Path.Combine(args[3],"host-save"),"--adventure-navigation",args[2],"--mobile-navigation",nav8,"--mobile-map","25"];
var mobile=MobileBootstrapLaunch.Parse(launchArgs)!;Check(mobile.SourceWorld!.Identity==startup.Identity,"real GS100 launch selects source map25 nav");
var wrongArgs=(string[])launchArgs.Clone();wrongArgs[Array.IndexOf(wrongArgs,"--adventure-navigation")+1]=nav8;Reject(()=>MobileBootstrapLaunch.Parse(wrongArgs),"cross map navigation rejected");
Reject(()=>MobileBootstrapLaunch.Parse(launchArgs.Where((_,i)=>i!=Array.IndexOf(launchArgs,"--adventure-navigation")&&i!=Array.IndexOf(launchArgs,"--adventure-navigation")+1).ToArray()),"missing adventure navigation");
BusinessServerOptions Options(string name)=>new(args[6],Path.Combine(args[3],name),args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:mobile);
Reject(()=>new BusinessServer(Options("old-constructor")),"new profile cannot escape scope via public constructor");
var actual=BusinessEntry.CreateServer(Options("entry-success"));
Check(actual.Port==0,"actual Entry initializes without listener");
var popField=typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.Instance|BindingFlags.NonPublic)!;
Check(((SourceWorldPopulation)popField.GetValue(actual)!).FixedReceipts.Count==38,"Entry owns real committed 38 Population");
await actual.DisposeAsync();await actual.DisposeAsync();
Check(((SourceWorldPopulation)popField.GetValue(actual)!).SharedFixedClosed,"real Host closes shared owner");

BusinessServer ScopeServer(BusinessServer.StartupScope scope)=>(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(scope)!;
using(var scope=BusinessServer.CreateUninitialized(Options("scope-before-init")))
{
 var hidden=ScopeServer(scope);
 Reject(()=>hidden.StartAsync().GetAwaiter().GetResult(),"uninitialized Start rejected before listener");
 scope.RetryCleanup();scope.RetryCleanup();Reject(()=>scope.Initialize(),"cleaned scope cannot initialize");
}
using(var scope=BusinessServer.CreateUninitialized(Options("scope-transfer")))
{
 var transferred=scope.Initialize();var transferredPopulation=(SourceWorldPopulation)popField.GetValue(transferred)!;
 scope.Dispose();scope.RetryCleanup();Check(!transferredPopulation.SharedFixedClosed,"scope cannot dispose transferred host");
 Reject(()=>scope.Initialize(),"double initialize cannot transfer twice");await transferred.DisposeAsync();
 Check(transferredPopulation.SharedFixedClosed,"transferred host retains cleanup ownership");
}
foreach(var failCount in new[]{0,1,2})
{
 BusinessServer? failedHost=null;int cleanupCalls=0;
 Exception? observed=null;
 try{BusinessEntry.CreateServer(Options("entry-failure-"+failCount),scope=>
 {
  failedHost=ScopeServer(scope);failedHost.SharedProfileFaultForTest=stage=>
  {
   if(stage=="after-bootstrap")throw new InvalidOperationException("test_initialization_failure");
   if(stage=="cleanup:entries"&&++cleanupCalls<=failCount)throw new InvalidOperationException("test_cleanup_failure_"+cleanupCalls);
  };
 });}catch(Exception ex){observed=ex;}
 Check(observed is not null,"Entry never returns failed server");
 var failedPopulation=(SourceWorldPopulation)popField.GetValue(failedHost!)!;
 if(failCount==0)
 {Check(observed is InvalidOperationException&&observed.Message=="test_initialization_failure","initial exception preserved");Check(failedPopulation.SharedFixedClosed,"initial failure resources cleaned");}
 else if(failCount==1)
 {var aggregate=observed as AggregateException;Check(aggregate?.InnerExceptions.Count==2&&aggregate.InnerExceptions[0].Message=="test_initialization_failure"&&aggregate.InnerExceptions[1].Message=="test_cleanup_failure_1","recovered cleanup still reports both failures");Check(failedPopulation.SharedFixedClosed,"second cleanup actually succeeds");}
 else
 {
  var pending=observed as BusinessServer.StartupCleanupFailure;Check(pending is not null&&pending.InnerExceptions.Count==3,"two failures retain typed scope and all errors");
  Check(!failedPopulation.SharedFixedClosed,"failed cleanup retains live owner");
  Reject(()=>pending!.Scope.Initialize(),"failed scope cannot initialize or transfer");
  pending!.RetryCleanup();pending.RetryCleanup();pending.Scope.Dispose();
  Check(failedPopulation.SharedFixedClosed&&cleanupCalls==3,"external retry cleans once and repeats no-op");
 }
}
var concurrent=BusinessEntry.CreateServer(Options("concurrent-dispose"));
var concurrentPopulation=(SourceWorldPopulation)popField.GetValue(concurrent)!;
var joinGate=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
typeof(BusinessServer).GetField("_accept",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(concurrent,joinGate.Task);
var firstDispose=concurrent.DisposeAsync().AsTask();var secondDispose=concurrent.DisposeAsync().AsTask();
Check(!firstDispose.IsCompleted&&!secondDispose.IsCompleted&&!concurrentPopulation.SharedFixedClosed,"both Dispose wait for real shutdown join before resources");
joinGate.SetResult();await Task.WhenAll(firstDispose,secondDispose);
Check(concurrentPopulation.SharedFixedClosed,"serialized Dispose closes after join");

Console.WriteLine("ACTUAL_ENTRY_SUCCESS");
Console.WriteLine("PASS fixed Population shared "+checks);
