using Jianxia2.Server.GS.Actors;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceVisuals;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=7||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("GS100 source-default/shared envelope with attached shop spec, maps, navigation, fresh output, host-map8-nav, projection, business-data: absolute paths required");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
int checks=0;void Check(bool b,string s){if(!b)throw new InvalidDataException(s);checks++;}
void Reject(Action a,string s){try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException or FormatException){checks++;return;}throw new Exception("accepted:"+s);}
if(Directory.Exists(args[3]))throw new IOException("output_exists");Directory.CreateDirectory(args[3]);
var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[0]),json)!;
var envelope=JsonNode.Parse(File.ReadAllBytes(args[0]))!;
var output=Path.Combine(args[3],"prepared");SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],output,true);
var startup=SourceWorldStartup.Load(Path.Combine(output,"launch.json"),args[1],args[2]);var part=startup.FixedPopulation!;
Check(startup.Revalidate(args[1],args[2]).Identity==startup.Identity,"production revalidate");
Check(part.ReadyCount==38&&part.SourceRecordCount==38,"real source defaults shared records");
var contract=startup.FixedPublicContract!;SourceFixedWire.ValidatePublicContract(contract);
var config=envelope["inputs"]!["fixedPopulation"]!;
var visuals=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(config["visualCatalogPath"]!.GetValue<string>()),File.ReadAllBytes(config["visualEvidencePath"]!.GetValue<string>()),config["visualEvidenceSha256"]!.GetValue<string>());
var clientConfiguration=new SourceFixedClientConfiguration(contract,visuals);
const string merchantOrigin="b0f0fb23c322c4b51a51ee2180e205f7040cf74e27fb728b9d0fe1e4b45a8c92";
var shop=startup.ShopPreview??throw new Exception("shop preview not prepared");
Check(shop.PublicContract.Capabilities.Length==1&&shop.Blocked.Count==0,"one independently proved capability");
var capability=shop.Capability(merchantOrigin)!;Check(capability.SaleArgument==30,"source literal Sale30");
var offers=shop.Offers(merchantOrigin);
Check(offers.Length==24&&offers.Select(o=>o.SourceSlot).SequenceEqual(Enumerable.Range(0,24)),"source stock24 original slot order");
Check(offers.All(o=>o.FinalPrice is null&&o.Currency is null),"unknown price currency stay null");
foreach(var e in part.Entries)Check((shop.Capability(e.Plan!.OriginIdentitySha256)is not null)==(e.Plan.OriginIdentitySha256==merchantOrigin),"other37 no capability");
var previewBytes=File.ReadAllBytes(Path.Combine(output,"public-contract.json.shop-preview.json"));
var previewConfiguration=new Jianxia2.Client.Networking.MobileBootstrap.MobileFixedShopPreviewConfiguration(previewBytes,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(previewBytes)).ToLowerInvariant(),contract.Identity);
Check(previewConfiguration.Capabilities.Count==1,"real client pinned public capability");
// Source preparation negative cases use the actual configuration and pinned source files.
var shopConfig=original.Inputs.ShopPreview!;
var emptyShop=SourceFixedShopPreviewCatalog.Compile(shopConfig with {Bindings=[]},part,contract);
Check(emptyShop.PublicContract.Capabilities.Length==0,"placeholder alone grants no capability");
Reject(()=>SourceFixedShopPreviewCatalog.Compile(shopConfig with {Bindings=[shopConfig.Bindings[0] with {SaleArgument=31}]},part,contract),"wrong Sale rejects");
Reject(()=>SourceFixedShopPreviewCatalog.Compile(shopConfig with {Bindings=[shopConfig.Bindings[0] with {ScriptVirtualPath="\\script\\wrong.lua"}]},part,contract),"wrong script path rejects");
Reject(()=>SourceFixedShopPreviewCatalog.Compile(shopConfig with {Bindings=[shopConfig.Bindings[0] with {OriginIdentitySha256=new string('0',64)}]},part,contract),"wrong origin rejects");
Reject(()=>SourceFixedShopPreviewCatalog.Compile(shopConfig with {Bindings=[shopConfig.Bindings[0] with {Script=shopConfig.Bindings[0].Script with {Sha256=new string('0',64)}}]},part,contract),"script pin changed rejects");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var files=original.Inputs.LooseFiles.Select(x=>new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),File.ReadAllBytes(x.Path),x.Sha256)).ToArray();
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(File.ReadAllBytes(args[1])))],files);
Check(source.TryRead(gbk.GetBytes("\\maps\\"+startup.Plan.Map.MapStem+".wor"),out var wor),"original WOR");
Check(source.TryRead(gbk.GetBytes("\\maps\\map_list.ini"),out var mapList),"original map list");
var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);var chains=new List<object>();int dynamicRoots=0;
using(var worlds=New_MobileWorldRegionSet.Load(mapList!.Bytes,"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(nav,wor!.Bytes)]))
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))
using(var registry=pool.CreateRegistry(nav)){
 var world=worlds.FindBySourceMapId(100)!;SourceWorldPopulation? retained=null;
 var population=SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],p=>retained=p);
 Check(ReferenceEquals(retained,population)&&population.UsesSharedFixed,"actual retained shared Population");
 using(var entries=new MobileOrdinaryMapEntries(population.Entries,sourcePlan:startup.Plan,sourceBinding:startup.RuntimeMapBinding,fixedPlan:part)){
  population.CommitMembership();Check(population.FixedReceipts.Count==38,"38 committed actual fixed roots");dynamicRoots=population.Receipts.Count;
  var wireRows=population.FixedRoster(25);var instance=population.FixedReceipts[0].Instance;
  var clientRoster=new SourceFixedRoster(clientConfiguration,instance,()=>true,(epoch,sequence)=>epoch==population.WorldEpoch&&sequence==1);
  string digest=SourceFixedWire.Digest(contract.Identity,population.WorldEpoch,1,instance.Raw,contract.Templates,wireRows);
  int chunks=(wireRows.Length+SourceFixedWire.InstancesPerChunk-1)/SourceFixedWire.InstancesPerChunk;
  var begin=new SourceFixedRosterBegin(1,contract.Identity,population.WorldEpoch,1,instance.Raw,wireRows.Length,chunks,digest,contract.Templates);
  Check(!clientRoster.Receive(new(SourceFixedWire.RosterBegin,SourceFixedWire.Encode(begin))),"client atomic begin");
  for(int chunk=0;chunk<chunks;chunk++)Check(!clientRoster.Receive(new(SourceFixedWire.RosterChunk,SourceFixedWire.Encode(new SourceFixedRosterChunk(1,population.WorldEpoch,1,instance.Raw,chunk,wireRows.Skip(chunk*SourceFixedWire.InstancesPerChunk).Take(SourceFixedWire.InstancesPerChunk).ToArray())))),"client atomic chunk");
  Check(clientRoster.Receive(new(SourceFixedWire.RosterCommit,SourceFixedWire.Encode(new SourceFixedRosterCommit(1,population.WorldEpoch,1,instance.Raw,wireRows.Length,chunks,digest))))&&clientRoster.Count==38,"actual client roster commits 38 actual server instances");
  var merchant=population.FixedReceipts.Single(r=>r.Admission.Plan.OriginIdentitySha256==merchantOrigin);
  var merchantState=merchant.Entry.Creature.Capture();var merchantShown=clientRoster.Find(merchantState.Guid)!;
  Check(merchantShown.Visual is null&&merchant.Admission.Plan.Template.Visual is null,"merchant model mapping stays null");
  var target=new SourceFixedShopPreviewTarget(merchantState.Guid.Uid,merchant.Generation,merchantOrigin);
  var previewScope=new SourceFixedShopPreviewScope(population.WorldEpoch,1,instance.Raw);
  bool OwnerCurrent()=>!population.SharedFixedClosed&&ReferenceEquals(population.FindFixed(merchant.Entry),merchant)&&clientRoster.IsCommitted;
  bool TargetCurrent(SourceFixedShopPreviewTarget t,object creation)=>OwnerCurrent()&&t==target&&ReferenceEquals(creation,merchant.Entry.CreationIdentity)&&merchantShown.Current&&merchant.Entry.Creature.Capture().Live;
  var state=new Jianxia2.Client.Networking.MobileBootstrap.MobileFixedShopPreviewState(previewConfiguration,previewScope,OwnerCurrent,TargetCurrent);
  Check(state.Open(target,merchant.Entry.CreationIdentity)is null,"visual and real root alone cannot open unnegotiated capability");
  var hello=state.BeginCapabilities()!;
  // Protocol state test only: this result comes from the production pinned Catalog, not a Host request execution.
  var caps=new SourceFixedShopPreviewCapabilitiesResult(shop.Identity,previewScope,hello.Sequence,true,"",shop.PublicContract.Capabilities);
  Check(!state.ReceiveCapabilities(caps with {Scope=previewScope with {SelectionEpoch=2}}),"client ignores wrong epoch response");
  Check(state.ReceiveCapabilities(caps)&&state.Accepted,"client accepts independently pinned capability");
  foreach(var receipt in population.FixedReceipts.Where(r=>r!=merchant))
   Check(state.Open(new(receipt.Entry.Creature.Capture().Guid.Uid,receipt.Generation,receipt.Admission.Plan.OriginIdentitySha256),receipt.Entry.CreationIdentity)is null,"37 other real roots have no shop permission");
  Check(state.Open(target with {Generation=target.Generation+1},merchant.Entry.CreationIdentity)is null,"wrong target generation rejected");
  var open=state.Open(target,merchant.Entry.CreationIdentity);
  Check(open is not null&&open.Target==target&&open.MenuToken=="","real merchant can form open request without fabricated menu");
  state.Retire();Check(state.Open(target,merchant.Entry.CreationIdentity)is null,"retired state cannot reopen");
  foreach(var receipt in population.FixedReceipts){var entry=receipt.Entry;var s=entry.Creature.Capture();var root=entry.Creature.InspectFixedRuntime();
   var shown=clientRoster.Find(s.Guid)!;
   Check(shown.Current&&shown.Template.Initialization.InternalHp==1&&shown.Template.Initialization.InternalLevel==0&&shown.Visual is null,"client source values and placeholder");
   Check(root.Hp==1&&root.MaxHp==1&&root.BaseHp==1&&root.NativeTemplateInitialLevel==0&&root.Kind==0&&root.HpRecoveryGate==0,"actual native readback");
   Check(s.ResourceState.Hp==1&&s.ResourceState.MaxHp==1&&s.Configuration.SourceTemplateLevel==0,"canonical scalar chain");
   Check(entry.SourceDisplayOnly&&entry.Role==MobileConfiguredSpawnRole.NonCombatNpc&&entry.SourceScript is null,"no behavior expansion");
   Check(entry.Creature.TryBuildFixedCreate(entry.RegionOwner,entry.Instance,out var body,out _),"fixed create82 body");
   Check(body!.Values64[3]==1&&body.Values64[4]==1&&body.Values32[4]==0,"wire HP1 maxHP1 level0");
   Check(!entry.Creature.TryBuildCreate(entry.RegionOwner,entry.Instance,out _,out _),"no generic create");
   Reject(()=>entry.Creature.SetHealth(s.CreationIdentity,s.Revision,0,1),"no combat permission");Check(entry.Creature.CapturePracticeRespawnDue() is null,"no respawn");
   Check(receipt.Admission.Plan.Template.Visual is null&&receipt.Admission.Plan.Template.PresentationDescriptor is not null,"placeholder remains separate");
   chains.Add(new{sourceOrigin=receipt.Admission.Plan.OriginIdentitySha256,sourceHp=receipt.Admission.Plan.Template.SourceHp,sourceLevel=receipt.Admission.Plan.Template.SourceLevel,rootHp=root.Hp,rootMaxHp=root.MaxHp,canonicalHp=s.ResourceState.Hp,create82Hp=body.Values64[3],create82MaxHp=body.Values64[4],create82Level=body.Values32[4],kind=root.Kind});
  }
 }
 population.RetrySharedFixedCleanup();Check(population.SharedFixedClosed,"shared session retired");
 foreach(var receipt in population.FixedReceipts)Check(registry.InspectActualNpcPoolRoot(receipt.PoolIndex) is null,"actual root retired");
}
// Real offline Host initialization, not a fake Peer or network request.
string[] launchArgs=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",args[5],"--mobile-source-world-config",Path.Combine(output,"launch.json"),"--business-data",args[6],"--maps",args[1],"--data-dir",Path.Combine(args[3],"host-save"),"--adventure-navigation",args[2],"--mobile-navigation",args[4],"--mobile-map","25"];
var mobile=MobileBootstrapLaunch.Parse(launchArgs)!;
var actual=BusinessEntry.CreateServer(new BusinessServerOptions(args[6],Path.Combine(args[3],"host-data"),args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:mobile));
var popField=typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.Instance|BindingFlags.NonPublic)!;
var actualPopulation=(SourceWorldPopulation)popField.GetValue(actual)!;
Check(actual.Port==0&&actualPopulation.FixedReceipts.Count==38&&actualPopulation.UsesSharedFixed,"real Host initializes 38 roots without StartAsync");
Check(actualPopulation.Startup.ShopPreview!.Identity==shop.Identity,"real Host consumes independently compiled shop catalog");
var actualMerchant=actualPopulation.FixedReceipts.Single(r=>r.Admission.Plan.OriginIdentitySha256==merchantOrigin);
Check(actualMerchant.Admission.Plan.Template.Visual is null&&actualMerchant.Entry.Creature.InspectFixedRuntime().Hp==1,"real Host merchant uses placeholder and source-default HP");
await actual.DisposeAsync();Check(actualPopulation.SharedFixedClosed,"real Host retirement closes roots");
var result=new{passed=true,checks,sourceMap=100,fixedCreated=chains.Count,dynamicRoots,sourceHp=(int?)null,sourceLevel=(int?)null,effectiveHp=1,effectiveLevel=0,engineKind=0,engineRecovery=0,originalInitializationReplayed=false,originalDistributionRestored=false,gameRun=false,listenerOpened=false,combatEnabled=false,fixedIdentity=part.IdentitySha256,shopIdentity=shop.Identity,offers=offers.Length,canTransact=false,hostInitialized=true,hostRequestExecuted=false,hostDistanceRejectionExecuted=false,chain=chains};
File.WriteAllText(Path.Combine(args[3],"result.json"),JsonSerializer.Serialize(result,json));Console.WriteLine(JsonSerializer.Serialize(result,json));
