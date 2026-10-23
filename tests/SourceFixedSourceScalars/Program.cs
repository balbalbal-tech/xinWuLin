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
if(args.Length!=4||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("herb preparation envelope, maps, navigation, fresh output: absolute paths required");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
int checks=0;void Check(bool b,string s){if(!b)throw new InvalidDataException(s);checks++;}
void Reject(Action a,string s){try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException or FormatException){checks++;return;}throw new Exception("accepted:"+s);}
if(Directory.Exists(args[3]))throw new IOException("output_exists");Directory.CreateDirectory(args[3]);
var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[0]),json)!;
var envelope=JsonNode.Parse(File.ReadAllBytes(args[0]))!;
var oldOutput=Path.Combine(args[3],"old");SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],oldOutput,true);
var old=SourceWorldStartup.Load(Path.Combine(oldOutput,"launch.json"),args[1],args[2]);
Check(old.FixedPopulation!.ReadyCount==10,"legacy herb ready");Check(old.FixedPublicContract!.Templates.All(t=>t.Initialization.InternalHp==1),"legacy HP remains 1");
var config=envelope["inputs"]!["fixedPopulation"]!;
config["membershipProfile"]=SourceFixedPopulationPlan.SharedStationaryMembershipProfile;
config["initialization"]!["profile"]=NewFixedNoncombatPolicy.SourceScalarsProfile;
config["initialization"]!["internalHp"]=0;config["initialization"]!["internalLevel"]=0;
config["initialization"]!["reason"]="Use proved positive source HP and nonwrapping positive source level only; all behavior stays NEW fixed idle noncombat.";
var prep=Path.Combine(args[3],"source-envelope.json");File.WriteAllText(prep,envelope.ToJsonString(json));
var output=Path.Combine(args[3],"source");SourceWorldContractPreparation.PrepareBundle(prep,args[1],args[2],output,true);
var startup=SourceWorldStartup.Load(Path.Combine(output,"launch.json"),args[1],args[2]);var part=startup.FixedPopulation!;
Check(startup.Revalidate(args[1],args[2]).Identity==startup.Identity,"revalidate");
Check(part.ReadyCount==10&&part.SourceRecordCount==10,"all real herbs admitted");
Check(part.IdentitySha256!=old.FixedPopulation.IdentitySha256&&startup.Plan.IdentitySha256==old.Plan.IdentitySha256,"new fixed identity, unchanged dynamic");
Check(part.Entries.Select(e=>e.Plan!.OriginIdentitySha256).SequenceEqual(old.FixedPopulation.Entries.Select(e=>e.Plan!.OriginIdentitySha256)),"source origins unchanged");
var contract=startup.FixedPublicContract!;SourceFixedWire.ValidatePublicContract(contract);
var visuals=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(config["visualCatalogPath"]!.GetValue<string>()),
 File.ReadAllBytes(config["visualEvidencePath"]!.GetValue<string>()),config["visualEvidenceSha256"]!.GetValue<string>());
var clientConfiguration=new SourceFixedClientConfiguration(contract,visuals);
Check(clientConfiguration.Templates.All(t=>t.Initialization.InternalHp==5),"actual client configuration accepts source initialization profile");
var decoded=SourceFixedWire.Decode<SourceFixedPublicContract>(SourceFixedWire.Encode(contract));
Check(decoded.Templates.SequenceEqual(contract.Templates),"public codec");
foreach(var t in contract.Templates)Check(t.SourceKind==3&&t.SourceHp==5&&t.SourceLevel==1&&t.Initialization.Profile==NewFixedNoncombatPolicy.SourceScalarsProfile&&t.Initialization.InternalHp==5&&t.Initialization.InternalLevel==1&&t.Initialization.InternalKind==0&&t.Initialization.InternalHpRecoveryGate==0,"public effective scalars");
var policy=part.InitializationPolicy!;
Check(policy.InternalHp==0&&policy.InternalLevel==0&&policy.ResolvedTemplateIdentitySha256 is null,"unresolved markers stay separate");
Reject(()=>policy.RequireResolvedFor(part.Entries[0].Plan!.Template),"unresolved cannot allocate");
Reject(()=>new NewFixedNoncombatPolicy(NewFixedNoncombatPolicy.SourceScalarsProfile,1,5,[3],"cannot bypass resolution"),"manual source effective policy rejects");
foreach(var e in part.Entries){var a=e.Preallocation!;a.Policy.RequireResolvedFor(a.Plan.Template);Check(a.Policy.ResolvedTemplateIdentitySha256==a.Plan.Template.IdentitySha256&&a.Policy.InternalHp==5,"template-bound admission");}
foreach(var bad in new[]{contract.Templates[0] with {Initialization=contract.Templates[0].Initialization with{InternalHp=1}},contract.Templates[0] with{SourceHp=null},contract.Templates[0] with{SourceLevel=0},contract.Templates[0] with{SourceKind=4}})
 Reject(()=>SourceFixedWire.ValidatePublicContract(new(contract.Identity,[bad])),"source-profile inconsistent wire");
// Negative source-field fixtures modify only independently isolated template copies.
// Reflection is test-only; production has no unvalidated template or policy constructor.
var template=part.Entries[0].Plan!.Template;
var clone=typeof(object).GetMethod("MemberwiseClone",BindingFlags.Instance|BindingFlags.NonPublic)!;
var resolve=typeof(NewFixedNoncombatPolicy).GetMethod("Resolve",BindingFlags.Instance|BindingFlags.NonPublic)!;
foreach(var (field,value) in new (string,object?)[]{("SourceHp",null),("SourceHp",0),("SourceHp",-1),("SourceHp",1000001),("SourceLevel",null),("SourceLevel",0),("SourceLevel",-1),("SourceLevel",65536),("SourceKind",4)}){
 var changed=(SourceFixedTemplate)clone.Invoke(template,null)!;
 typeof(SourceFixedTemplate).GetField("<"+field+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(changed,value);
 try{resolve.Invoke(policy,[changed]);throw new Exception("accepted source mutation "+field);}catch(TargetInvocationException e)when(e.InnerException is SourceSpawnDescriptorException){checks++;}
}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var files=original.Inputs.LooseFiles.Select(x=>new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),File.ReadAllBytes(x.Path),x.Sha256)).ToArray();
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(File.ReadAllBytes(args[1])))],files);
Check(source.TryRead(gbk.GetBytes("\\maps\\"+startup.Plan.Map.MapStem+".wor"),out var wor),"original WOR");
Check(source.TryRead(gbk.GetBytes("\\maps\\map_list.ini"),out var mapList),"original map list");
var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);var chains=new List<object>();int dynamicRoots=0;
using(var worlds=New_MobileWorldRegionSet.Load(mapList!.Bytes,"[WorldList]\nWorld_105=1\n"u8.ToArray(),1,[1],[new(nav,wor!.Bytes)]))
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))
using(var registry=pool.CreateRegistry(nav)){
 var world=worlds.FindBySourceMapId(105)!;SourceWorldPopulation? retained=null;
 var population=SourceWorldPopulation.Create(startup,TimeProvider.System,registry,world,[],p=>retained=p);
 Check(ReferenceEquals(retained,population)&&population.UsesSharedFixed,"actual retained shared Population");
 using(var entries=new MobileOrdinaryMapEntries(population.Entries,sourcePlan:startup.Plan,sourceBinding:startup.RuntimeMapBinding,fixedPlan:part)){
  population.CommitMembership();Check(population.FixedReceipts.Count==10,"ten committed actual fixed roots");dynamicRoots=population.Receipts.Count;
  var wireRows=population.FixedRoster(8);var instance=population.FixedReceipts[0].Instance;
  var clientRoster=new SourceFixedRoster(clientConfiguration,instance,()=>true,(epoch,sequence)=>epoch==population.WorldEpoch&&sequence==1);
  string digest=SourceFixedWire.Digest(contract.Identity,population.WorldEpoch,1,instance.Raw,contract.Templates,wireRows);
  var begin=new SourceFixedRosterBegin(1,contract.Identity,population.WorldEpoch,1,instance.Raw,wireRows.Length,1,digest,contract.Templates);
  Check(!clientRoster.Receive(new(SourceFixedWire.RosterBegin,SourceFixedWire.Encode(begin))),"client atomic begin");
  Check(!clientRoster.Receive(new(SourceFixedWire.RosterChunk,SourceFixedWire.Encode(new SourceFixedRosterChunk(1,population.WorldEpoch,1,instance.Raw,0,wireRows)))),"client atomic chunk");
  Check(clientRoster.Receive(new(SourceFixedWire.RosterCommit,SourceFixedWire.Encode(new SourceFixedRosterCommit(1,population.WorldEpoch,1,instance.Raw,wireRows.Length,1,digest))))&&clientRoster.Count==10,"actual client roster commits ten actual server instances");
  foreach(var receipt in population.FixedReceipts){var entry=receipt.Entry;var s=entry.Creature.Capture();var root=entry.Creature.InspectFixedRuntime();
   var shown=clientRoster.Find(s.Guid)!;
   Check(shown.Current&&shown.Template.Initialization.InternalHp==5&&shown.Template.Initialization.InternalLevel==1&&shown.Visual is null,"client source values and placeholder");
   Check(root.Hp==5&&root.MaxHp==5&&root.BaseHp==5&&root.NativeTemplateInitialLevel==1&&root.Kind==0&&root.HpRecoveryGate==0,"actual native readback");
   Check(s.ResourceState.Hp==5&&s.ResourceState.MaxHp==5&&s.Configuration.SourceTemplateLevel==1,"canonical scalar chain");
   Check(entry.SourceDisplayOnly&&entry.Role==MobileConfiguredSpawnRole.NonCombatNpc&&entry.SourceScript is null,"no behavior expansion");
   Check(entry.Creature.TryBuildFixedCreate(entry.RegionOwner,entry.Instance,out var body,out _),"fixed create82 body");
   Check(body!.Values64[3]==5&&body.Values64[4]==5&&body.Values32[4]==1,"wire HP5 maxHP5 level1");
   Check(!entry.Creature.TryBuildCreate(entry.RegionOwner,entry.Instance,out _,out _),"no generic create");
   Reject(()=>entry.Creature.SetHealth(s.CreationIdentity,s.Revision,0,5),"no combat permission");Check(entry.Creature.CapturePracticeRespawnDue() is null,"no respawn");
   Check(receipt.Admission.Plan.Template.Visual is null&&receipt.Admission.Plan.Template.PresentationDescriptor is not null,"placeholder remains separate");
   chains.Add(new{sourceOrigin=receipt.Admission.Plan.OriginIdentitySha256,sourceHp=receipt.Admission.Plan.Template.SourceHp,sourceLevel=receipt.Admission.Plan.Template.SourceLevel,rootHp=root.Hp,rootMaxHp=root.MaxHp,canonicalHp=s.ResourceState.Hp,create82Hp=body.Values64[3],create82MaxHp=body.Values64[4],create82Level=body.Values32[4],kind=root.Kind});
  }
 }
 population.RetrySharedFixedCleanup();Check(population.SharedFixedClosed,"shared session retired");
 foreach(var receipt in population.FixedReceipts)Check(registry.InspectActualNpcPoolRoot(receipt.PoolIndex) is null,"actual root retired");
}
var result=new{passed=true,checks,sourceMap=105,fixedCreated=chains.Count,dynamicRoots,sourceHp=5,sourceLevel=1,engineKind=0,engineRecovery=0,originalInitializationReplayed=false,originalDistributionRestored=false,gameRun=false,listenerOpened=false,combatEnabled=false,newFixedIdentity=part.IdentitySha256,oldFixedIdentity=old.FixedPopulation.IdentitySha256,chain=chains};
File.WriteAllText(Path.Combine(args[3],"result.json"),JsonSerializer.Serialize(result,json));Console.WriteLine(JsonSerializer.Serialize(result,json));
