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
if(args.Length!=4||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("GS100 legacy preparation envelope, maps, navigation, fresh output: absolute paths required");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
int checks=0;void Check(bool b,string s){if(!b)throw new InvalidDataException(s);checks++;}
void Reject(Action a,string s){try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException or FormatException){checks++;return;}throw new Exception("accepted:"+s);}
if(Directory.Exists(args[3]))throw new IOException("output_exists");Directory.CreateDirectory(args[3]);
var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[0]),json)!;
var envelope=JsonNode.Parse(File.ReadAllBytes(args[0]))!;
var oldOutput=Path.Combine(args[3],"old");SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],oldOutput,true);
var old=SourceWorldStartup.Load(Path.Combine(oldOutput,"launch.json"),args[1],args[2]);
Check(old.FixedPopulation!.ReadyCount==38,"legacy GS100 ready");Check(old.FixedPublicContract!.Templates.All(t=>t.Initialization.InternalHp==1),"legacy HP remains 1");
var config=envelope["inputs"]!["fixedPopulation"]!;
config["membershipProfile"]=SourceFixedPopulationPlan.SharedStationaryMembershipProfile;
config["initialization"]!["profile"]=NewFixedNoncombatPolicy.SourceDefaultsProfile;
config["initialization"]!["internalHp"]=0;config["initialization"]!["internalLevel"]=0;
config["initialization"]!["reason"]="Use proved loader0 and nonpositive HP fallback1; all behavior stays NEW fixed idle noncombat; source empty numeric fields use original loader defaults and HP fallback.";
var prep=Path.Combine(args[3],"source-envelope.json");File.WriteAllText(prep,envelope.ToJsonString(json));
var output=Path.Combine(args[3],"source");SourceWorldContractPreparation.PrepareBundle(prep,args[1],args[2],output,true);
var startup=SourceWorldStartup.Load(Path.Combine(output,"launch.json"),args[1],args[2]);var part=startup.FixedPopulation!;
Check(startup.Revalidate(args[1],args[2]).Identity==startup.Identity,"revalidate");
Check(part.ReadyCount==38&&part.SourceRecordCount==38,"all 38 real GS100 records admitted");
Check(part.IdentitySha256!=old.FixedPopulation.IdentitySha256&&startup.Plan.IdentitySha256==old.Plan.IdentitySha256,"new fixed identity, unchanged dynamic");
Check(part.Entries.Select(e=>e.Plan!.OriginIdentitySha256).SequenceEqual(old.FixedPopulation.Entries.Select(e=>e.Plan!.OriginIdentitySha256)),"source origins unchanged");
var contract=startup.FixedPublicContract!;SourceFixedWire.ValidatePublicContract(contract);
var visuals=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(config["visualCatalogPath"]!.GetValue<string>()),
 File.ReadAllBytes(config["visualEvidencePath"]!.GetValue<string>()),config["visualEvidenceSha256"]!.GetValue<string>());
var clientConfiguration=new SourceFixedClientConfiguration(contract,visuals);
Check(clientConfiguration.Templates.All(t=>t.Initialization.InternalHp==1),"actual client configuration accepts source initialization profile");
var decoded=SourceFixedWire.Decode<SourceFixedPublicContract>(SourceFixedWire.Encode(contract));
Check(decoded.Templates.SequenceEqual(contract.Templates),"public codec");
foreach(var t in contract.Templates)Check(t.SourceKind==6&&t.SourceHp is null&&t.SourceLevel is null&&t.Initialization.Profile==NewFixedNoncombatPolicy.SourceDefaultsProfile&&t.Initialization.InternalHp==1&&t.Initialization.InternalLevel==0&&t.Initialization.InternalKind==0&&t.Initialization.InternalHpRecoveryGate==0,"public effective scalars");
foreach(var t in contract.Templates)Check(t.Initialization.HpSourceRule=="source-empty-loader0-nonpositive-hp1"&&t.Initialization.LevelSourceRule=="source-empty-loader0-word0","explicit source-default provenance");
var policy=part.InitializationPolicy!;
Check(policy.InternalHp==0&&policy.InternalLevel==0&&policy.ResolvedTemplateIdentitySha256 is null,"unresolved markers stay separate");
Reject(()=>policy.RequireResolvedFor(part.Entries[0].Plan!.Template),"unresolved cannot allocate");
Reject(()=>new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.SourceDefaultsProfile,0,1,[6],"cannot bypass resolution"),"manual source effective policy rejects");
foreach(var e in part.Entries){var a=e.Preallocation!;a.Policy.RequireResolvedFor(a.Plan.Template);Check(a.Policy.ResolvedTemplateIdentitySha256==a.Plan.Template.IdentitySha256&&a.Policy.InternalHp==1&&a.Policy.InternalLevel==0,"template-bound admission");}
foreach(var bad in new[]{contract.Templates[0] with {Initialization=contract.Templates[0].Initialization with{InternalHp=5}},
 contract.Templates[0] with{Initialization=contract.Templates[0].Initialization with{LevelSourceRule="invented"}},
 contract.Templates[0] with{Initialization=contract.Templates[0].Initialization with{HpSourceRule=null}},
 contract.Templates[0] with{SourceLevel=-1},contract.Templates[0] with{SourceKind=4}})
 Reject(()=>SourceFixedWire.ValidatePublicContract(new(contract.Identity,[bad])),"source-default profile inconsistent wire");
var legacyTemplate=old.FixedPublicContract!.Templates[0];
Reject(()=>SourceFixedWire.ValidatePublicContract(new(old.FixedPublicContract.Identity,[legacyTemplate with{Initialization=legacyTemplate.Initialization with{HpSourceRule="source-positive-hp"}}])),"legacy profile forbids provenance");
Reject(()=>new SourceStationaryNativeSeed(123,0,1,0,0),"old public seed still rejects level0");
Reject(()=>SourceStationaryNativeSeed.FromFixedSourceDefaults(old.FixedPopulation.Entries[0].Preallocation!),"legacy admission cannot use default source seed");
var first=part.Entries[0].Preallocation!;
var other=part.Entries.Select(e=>e.Plan!.Template).First(t=>t.IdentitySha256!=first.Plan.Template.IdentitySha256);
Reject(()=>first.Policy.RequireResolvedFor(other),"resolved proof bound to exact template");
var low=SourceStationaryNativeSeed.FromFixedSourceDefaults(first);
Check(low.NativeTemplateInitialLevel==0&&low.InitialHp==1&&low.SourceKind==0&&low.HpRecoveryGate==0,"narrow seed consumes exact admission proof");
// Negative source-field fixtures modify only independently isolated template copies.
// Reflection is test-only; production has no unvalidated template or policy constructor.
var template=part.Entries[0].Plan!.Template;
var clone=typeof(object).GetMethod("MemberwiseClone",BindingFlags.Instance|BindingFlags.NonPublic)!;
var resolve=typeof(NewFixedNoncombatPolicy).GetMethod("Resolve",BindingFlags.Instance|BindingFlags.NonPublic)!;
foreach(var (field,value) in new (string,object?)[]{("SourceHp",1000001),("SourceLevel",-1),("SourceLevel",65536),("SourceKind",4)}){
 var changed=(SourceFixedTemplate)clone.Invoke(template,null)!;
 typeof(SourceFixedTemplate).GetField("<"+field+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(changed,value);
 try{resolve.Invoke(policy,[changed]);throw new Exception("accepted source mutation "+field);}catch(TargetInvocationException e)when(e.InnerException is SourceSpawnDescriptorException){checks++;}
}
foreach(int hp in new[]{0,-1,int.MinValue,5}){
 var changed=(SourceFixedTemplate)clone.Invoke(template,null)!;
 typeof(SourceFixedTemplate).GetField("<SourceHp>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(changed,hp);
 var effective=(NewFixedNoncombatPolicy)resolve.Invoke(policy,[changed])!;
 Check(effective.InternalHp==(hp<=0?1:hp)&&effective.InternalLevel==0&&effective.HpSourceRule==SourceFixedWire.HpDefaultRule(hp),"nonpositive HP conversion separated from raw");
}
var forged=(NewFixedNoncombatPolicy)clone.Invoke(first.Policy,null)!;
typeof(NewFixedNoncombatPolicy).GetField("<HpSourceRule>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(forged,"invented");
Reject(()=>forged.RequireResolvedFor(first.Plan.Template),"forged provenance proof rejected");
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
var result=new{passed=true,checks,sourceMap=100,fixedCreated=chains.Count,dynamicRoots,sourceHp=(int?)null,sourceLevel=(int?)null,effectiveHp=1,effectiveLevel=0,engineKind=0,engineRecovery=0,originalInitializationReplayed=false,originalDistributionRestored=false,gameRun=false,listenerOpened=false,combatEnabled=false,newFixedIdentity=part.IdentitySha256,oldFixedIdentity=old.FixedPopulation.IdentitySha256,chain=chains};
File.WriteAllText(Path.Combine(args[3],"result.json"),JsonSerializer.Serialize(result,json));Console.WriteLine(JsonSerializer.Serialize(result,json));
