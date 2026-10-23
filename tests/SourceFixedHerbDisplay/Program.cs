using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Server.GS.Files;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=5||args.Any(x=>!Path.IsPathFullyQualified(x)))throw new ArgumentException("absolute preparation-envelope, maps-pak, navigation, explicit herb initialization JSON, fresh output");
byte[] Read(string p,int max){using var f=File.OpenRead(p);if(f.Length>max)throw new InvalidDataException("input_budget");using var output=new MemoryStream();var buffer=new byte[8192];int n;while((n=f.Read(buffer))>0){if(output.Length+n>max)throw new InvalidDataException("input_budget");output.Write(buffer,0,n);}return output.ToArray();}
var strict=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,WriteIndented=true};
var inputBytes=Read(args[0],65536);var policyBytes=Read(args[3],4096);
using var policyDoc=JsonDocument.Parse(policyBytes);var keys=policyDoc.RootElement.EnumerateObject().Select(x=>x.Name).ToArray();
string[] expected=["profile","internalLevel","internalHp","acceptedSourceKinds","reason"];
if(keys.Length!=expected.Length||keys.Distinct().Count()!=keys.Length||!keys.Order().SequenceEqual(expected.Order()))throw new InvalidDataException("policy_fields");
var policy=JsonSerializer.Deserialize<SourceFixedInitializationConfiguration>(policyBytes,strict)!;
if(policy.Profile!=NewFixedNoncombatPolicy.Profile||policy.InternalLevel!=1||policy.InternalHp!=1||policy.AcceptedSourceKinds is null||!policy.AcceptedSourceKinds.SequenceEqual([3])||string.IsNullOrWhiteSpace(policy.Reason))throw new InvalidDataException("herb_display_policy");
var envelope=JsonNode.Parse(inputBytes)!.AsObject();if(envelope["kind"]?.GetValue<string>()!="NEW-source-world-contract-preparation-v1")throw new InvalidDataException("preparation_only");
var inputs=envelope["inputs"]!.AsObject();if(inputs["fixedPopulation"]?["initialization"]?["acceptedSourceKinds"] is not JsonArray oldKinds||oldKinds.Count!=1||oldKinds[0]!.GetValue<int>()!=6||inputs["shopPreview"] is not null)throw new InvalidDataException("baseline_kind6_without_shop_required");
if(Directory.Exists(args[4])||File.Exists(args[4]))throw new IOException("output_exists");Directory.CreateDirectory(args[4]);
int checks=0;void Check(bool c,string m){if(!c)throw new InvalidDataException(m);checks++;}
void Reject(Action a,string m){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks++;return;}throw new Exception("accepted:"+m);}
string Write(string n,byte[] b){var p=Path.Combine(args[4],n);using(var f=new FileStream(p,FileMode.CreateNew)){f.Write(b);}return p;}
string before=Path.Combine(args[4],"baseline-bundle");SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],before,true);
var baseline=SourceWorldStartup.Load(Path.Combine(before,"launch.json"),args[1],args[2]);
Check(baseline.RuntimeMapBinding.RequireDisplayProjection().SourceGsMapId==105,"GS105 only");
Check(baseline.FixedPopulation!.SourceRecordCount==10&&baseline.FixedPopulation.ReadyCount==0,"actual original ten kind3 blocked under unchanged kind6 policy");
Check(baseline.FixedPopulation.Entries.All(e=>e.Blocker=="fixed_preallocation_unaccepted_source_kind"),"baseline exact blocker");
inputs["fixedPopulation"]!["initialization"]=JsonNode.Parse(policyBytes);inputs["fixedPopulation"]!.AsObject().Remove("expectedPlanSha256");inputs.Remove("expectedPlanSha256");
byte[] next=JsonSerializer.SerializeToUtf8Bytes(envelope,strict);if(next.Length>65536)throw new InvalidDataException("output_envelope_budget");
string prep=Write("prepare-envelope.json",next),bundle=Path.Combine(args[4],"herb-bundle");SourceWorldContractPreparation.PrepareBundle(prep,args[1],args[2],bundle,true);
var startup=SourceWorldStartup.Load(Path.Combine(bundle,"launch.json"),args[1],args[2]);var again=startup.Revalidate(args[1],args[2]);
Check(startup.Identity==again.Identity&&startup.FixedPublicContract!.Identity==again.FixedPublicContract!.Identity,"normal load revalidate");
Check(startup.FixedPopulation!.SourceRecordCount==10,"ten original records");
Check(startup.FixedPopulation.SourceInventorySha256==baseline.FixedPopulation.SourceInventorySha256&&startup.FixedPopulation.IdentitySha256!=baseline.FixedPopulation.IdentitySha256,"source unchanged policy identity changed");
Check(startup.Plan.IdentitySha256==baseline.Plan.IdentitySha256,"dynamic plan unchanged");
foreach(var e in startup.FixedPopulation.Entries){var p=e.Plan!;var originalRecord=baseline.FixedPopulation.Entries.Single(b=>b.Plan!.OriginIdentitySha256==p.OriginIdentitySha256).Plan!;
 Check(p.IdentitySha256==originalRecord.IdentitySha256&&p.Native==originalRecord.Native&&p.DisplayName==originalRecord.DisplayName&&p.ScriptRawHex==originalRecord.ScriptRawHex,"origin coordinate script unchanged");
 Check(p.Template.SourceKind==3&&p.Template.SourceHp==5&&p.Template.SourceLevel==1,"actual GS attributes");
 Check(p.Template.Visual is null&&p.Template.PresentationDescriptor is not null,"real model null presentation separate");
}
var contract=startup.FixedPublicContract!;var encoded=SourceFixedWire.Encode(contract);var decoded=SourceFixedWire.Decode<SourceFixedPublicContract>(encoded);SourceFixedWire.ValidatePublicContract(decoded);
Check(decoded.Identity==contract.Identity&&decoded.Templates.SequenceEqual(contract.Templates),"fixed codec roundtrip");
Check(contract.Templates.All(t=>t.SourceKind==3&&t.SourceHp==5&&t.SourceLevel==1&&t.VisualBindingKind=="UnmappedClientPlaceholder"),"contract original facts");
var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);int roots=0;var slots=new List<int>();
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))using(var registry=pool.CreateRegistry(nav)){
 foreach(var e in startup.FixedPopulation.Entries.Where(e=>e.Preallocation is not null)){
  var a=e.Preallocation!;Reject(()=>SourceFixedRootLease.Create(a,994999,new object(),registry,_=>false),"navigation denied before allocation");using(var lease=SourceFixedRootLease.Create(a,checked((uint)(995000+roots)),new object(),registry,p=>nav.Contains(new(p.X,p.Z)))){
   var s=lease.InspectEngine();slots.Add(s.PoolIndex);roots++;
   Check(lease.SourceKind==3&&lease.SourceHp==5&&lease.SourceLevel==1,"lease source attributes");
   Check(s.Kind==0&&s.Hp==1&&s.NativeTemplateInitialLevel==1&&s.HpRecoveryGate==0,"explicit internal display values not source facts");
   Check(s.PoolResolvesSame&&s.SameFifo&&s.AttributeOwnerIsSelf,"actual budget root owner");
   Check(checked(s.PrivateShimLocation.BaseX+(s.PrivateShimLocation.OffsetX>>10))==a.Plan.Native.X&&checked(s.PrivateShimLocation.BaseY+(s.PrivateShimLocation.OffsetY>>10))==a.Plan.Native.Y,"actual location readback");
  }
 }
 Check(slots.All(i=>registry.InspectActualNpcPoolRoot(i) is null),"all roots retired");
}
// Actual fixed canonical owners in a private test topology; no membership or receipt is installed.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(inputBytes,strict)!;
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var pak=File.ReadAllBytes(args[1]);Check(Sha(pak)==original.Inputs.MapsPackageSha256,"original package pin");
var loose=original.Inputs.LooseFiles.Select(f=>{Check(!f.Gzip,"raw source fixture");var b=Read(f.Path,64*1024*1024);Check(Sha(b)==f.Sha256,"source bytes pin");return new Recovered_LooseMemoryFile(gbk.GetBytes(f.VirtualPath),b,"pinned/"+f.Sha256);}).ToArray();
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(pak))],loose);
var sourceMap=startup.FixedPopulation.Entries[0].Plan!.Template.Map;string worPath="\\maps\\"+sourceMap.MapStem+".wor";
Check(source.TryRead(gbk.GetBytes(worPath),out var wor),"original wor");Check(Sha(wor!.Bytes)==sourceMap.Files.Single(f=>f.VirtualPath==worPath).Sha256,"same WOR inventory");
Check(source.TryRead(gbk.GetBytes("\\maps\\map_list.ini"),out var mapList),"original map list");
int owners=0;var displays=new List<object>();var used=new HashSet<uint>();
using(var worlds=New_MobileWorldRegionSet.Load(mapList!.Bytes,"[WorldList]\nWorld_105=1\n"u8.ToArray(),1,[1],[new(nav,wor.Bytes)]))
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))using(var registry=pool.CreateRegistry(nav)){
 using var emptyEntries=new MobileOrdinaryMapEntries([]);var world=worlds.FindBySourceMapId(105)!;
 foreach(var e in startup.FixedPopulation.Entries.Where(e=>e.Preallocation is not null)){
  var a=e.Preallocation!;uint uid=checked((uint)(996000+owners));
  using(var entry=MobileOrdinaryMapEntry.CreateFixed(a,uid,InstGuid.Create(1,8,1),TimeProvider.System,registry,world,used)){
   owners++;var snap=entry.Creature.Capture();var descriptor=a.Plan.Template.PresentationDescriptor!;
   Check(entry.SourceDisplayOnly&&entry.Role==MobileConfiguredSpawnRole.NonCombatNpc&&entry.SourceScript is null,"fixed source no legacy permission");
   Check(snap.Configuration.PrototypeId==descriptor.PrototypeId&&snap.Configuration.ModelId==descriptor.ModelId&&snap.Configuration.Name==a.Plan.DisplayName,"actual owner display fields");
   Check(snap.ResourceState.Hp==1&&snap.ResourceState.MaxHp==1,"canonical HP is internal not source HP5");
   Check(!entry.Creature.TryBuildCreate(entry.RegionOwner,entry.Instance,out _,out _),"no unnegotiated generic create");
   Check(entry.Creature.TryBuildFixedCreate(entry.RegionOwner,entry.Instance,out var body,out _),"test-only fixed create body");
   Check(body!.Values64[3]==1&&body.Values64[4]==1&&body.Values32[4]==1&&body.Creature.NameOverride==a.Plan.DisplayName,"wire internal HP1 and original name");
   Reject(()=>entry.Creature.SetHealth(snap.CreationIdentity,snap.Revision,0,1),"no damage domain");
   Check(entry.Creature.CapturePracticeRespawnDue() is null,"no respawn");Reject(()=>emptyEntries.ValidateCombatReplacement(entry),"no combat replacement");
   displays.Add(new{origin=a.Plan.OriginIdentitySha256,sourceKind=a.Plan.Template.SourceKind,sourceHp=a.Plan.Template.SourceHp,sourceLevel=a.Plan.Template.SourceLevel,actualVisualMapped=a.Plan.Template.Visual is not null,presentationDescriptor=descriptor.DescriptorId,ownerPrototype=snap.Configuration.PrototypeId,ownerModel=snap.Configuration.ModelId,ownerHp=snap.ResourceState.Hp,ownerMaxHp=snap.ResourceState.MaxHp,wireHp=body.Values64[3],wireMaxHp=body.Values64[4],testOnlyUid=uid});
  }
  Check(!used.Contains(uid),"canonical retirement releases UID");
 }
 Check(used.Count==0,"all canonical UIDs retired");
}
Check(startup.ShopPreview is null,"no shop capability configured");
Write("display-chain.json",JsonSerializer.SerializeToUtf8Bytes(displays,strict));
Check(startup.Plan.Templates.All(t=>!t.Capabilities.AI&&!t.Capabilities.BasicDamage&&!t.Capabilities.SkillDamage&&!t.Capabilities.Drops&&!t.Capabilities.Respawn),"dynamic capabilities unchanged");
Check(File.ReadAllBytes(args[0]).AsSpan().SequenceEqual(inputBytes)&&File.ReadAllBytes(args[3]).AsSpan().SequenceEqual(policyBytes),"original inputs unchanged");
var result=new{passed=true,checks,sourceMap=105,sourceRecords=startup.FixedPopulation.SourceRecordCount,preallocationReady=startup.FixedPopulation.ReadyCount,blocked=startup.FixedPopulation.Entries.Where(e=>e.Preallocation is null).Select(e=>new{e.RegionPath,e.RecordIndex,e.Blocker}).ToArray(),managedRootsCreated=roots,managedRootsRetired=roots,canonicalOwnersCreated=owners,canonicalOwnersRetired=owners,sourceKind=3,sourceHp=5,sourceLevel=1,internalKind=0,internalHp=1,internalLevel=1,sourceInventory=startup.FixedPopulation.SourceInventorySha256,policySha256=startup.FixedPopulation.InitializationPolicy!.IdentitySha256,fixedPlanSha256=startup.FixedPopulation.IdentitySha256,gameRun=false,listenerOpened=false,worldMembershipActivated=false,harvestingEnabled=false,dropsEnabled=false,questsEnabled=false,aiEnabled=false,combatEnabled=false,originalKind3BehaviorImplemented=false};
Write("result.json",JsonSerializer.SerializeToUtf8Bytes(result,strict));Console.WriteLine(JsonSerializer.Serialize(result,strict));
