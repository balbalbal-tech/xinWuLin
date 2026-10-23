using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Actors;
if(args.Length!=6||args.Any(x=>!Path.IsPathFullyQualified(x)))throw new ArgumentException("absolute base-envelope, maps, map8-navigation, existing map-bindings-v1, pinned fallback evidence-v3, fresh output");
if(Directory.Exists(args[5])||File.Exists(args[5]))throw new IOException("output exists");
Directory.CreateDirectory(args[5]);
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
int checks=0;void Check(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);checks++;}
void Reject(Action action,string reason){try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException or InvalidOperationException){checks++;return;}throw new Exception("accepted:"+reason);}
var golden=JsonNode.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"legacy-v1-golden.json")))!;
var h=new string('a',64);var legacyId=new SourceWorldIdentity(1,SourceWorldWire.Profile,h,h,h,h,h);
var legacyTemplate=new SourceNpcWireTemplate(0,h,h,1,"synthetic",1,1,"synthetic source",1,100);
Check(Convert.ToBase64String(WireJson.Encode(new SourceWorldPublicContract(legacyId,[legacyTemplate])))==golden["jsonBase64"]!.GetValue<string>(),"legacy full JSON bytes");
Check(SourceWorldWire.Digest(legacyId,"123456781234123412341234567890ab",1,1,[legacyTemplate],[])==golden["digest"]!.GetValue<string>(),"legacy full digest");
Reject(()=>SourceWorldWire.Digest(legacyId,"123456781234123412341234567890ab",1,1,[legacyTemplate with {VisualBindingKind="UnmappedClientPlaceholder",FallbackPolicySha256=h}],[]),"v1 rejects new fields");
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string Write(string name,JsonNode value){string p=Path.Combine(args[5],name);File.WriteAllText(p,value.ToJsonString(json),new UTF8Encoding(false));return p;}
var envelope=JsonNode.Parse(File.ReadAllBytes(args[0]))!.AsObject();var inputs=envelope["inputs"]!.AsObject();
var old=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(args[0]),json)!;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
byte[] pak=File.ReadAllBytes(args[1]);Check(Hash(pak)==old.Inputs.MapsPackageSha256,"pak pin");
var loose=old.Inputs.LooseFiles.Select(x=>{Check(!x.Gzip,"uncompressed inputs");byte[] b=File.ReadAllBytes(x.Path);Check(Hash(b)==x.Sha256,"source pin");return new Recovered_LooseMemoryFile(gbk.GetBytes(x.VirtualPath),b,"pinned-source/"+x.Sha256);}).ToArray();
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"maps_s.pak",new Recovered_KapkArchive(pak))],loose);
var catalog=New_GsSpawnCatalogReader.Read(source,105,old.Inputs.SourceRevisionSha1);
var proofs=catalog.Sources.Select(s=>{Check(source.TryRead(gbk.GetBytes(s.VirtualPath),out var f),"source available");return SourceSpawnFileDigest.Capture(s.VirtualPath,f!.Bytes,s.ContentSha256);}).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pak,old.Inputs.MapsPackageSha256)).ToArray();
var map=new SourceSpawnMapIdentity(old.Inputs.SourceRevisionSha1,105,catalog.MapStem,proofs);
var templateBytes=File.ReadAllBytes(old.Inputs.LooseFiles.Single(x=>x.VirtualPath=="\\settings\\npcs.txt").Path);
var rowBytes=new List<byte[]>();int start=0;for(int i=0;i<templateBytes.Length;i++)if(templateBytes[i]==10){rowBytes.Add(templateBytes[start..(i+1)]);start=i+1;}if(start<templateBytes.Length)rowBytes.Add(templateBytes[start..]);
var supplied=JsonNode.Parse(File.ReadAllBytes(args[4]))!.AsObject();
JsonObject SourceRow(New_GsTemplateRow row)=>new(){["sourceGsMapId"]=105,["sourceTemplateKey"]=row.TemplateKey,["sourceTemplateLookupHash"]=row.NativeLookupHash,["sourceRevisionSha1"]=map.RevisionSha1,["templateTableSha256"]=Hash(templateBytes),["templateRowSha256"]=row.RawRowSha256,["templatePhysicalLine"]=row.PhysicalLine,["rawRowIncludingNewlineSha256"]=Hash(rowBytes[row.PhysicalLine-1]),["npcResType"]=row.Cells[10]};
var descriptor=supplied["clientDescriptors"]![0]!.DeepClone().AsObject();descriptor["mobileMapId"]=8;
JsonObject Evidence(int schema,IEnumerable<New_GsTemplateRow> rows){var o=new JsonObject{["schemaVersion"]=schema,["historicalForeignKeyStatus"]="UNKNOWN",["pins"]=supplied["pins"]!.DeepClone(),["sourceTemplates"]=new JsonArray(rows.DistinctBy(x=>x.TemplateKey).Select(x=>(JsonNode)SourceRow(x)).ToArray()),["clientDescriptors"]=new JsonArray(descriptor.DeepClone())};if(schema==3)o["fixedOrigins"]=new JsonArray();return o;}
JsonObject Config(int schema,string evidenceSha)=>new(){["schemaVersion"]=schema,["adapterPolicy"]="NEW",["adapterId"]="NEW-test-source-display-placeholder",["historicalForeignKeyStatus"]="UNKNOWN",["ordinaryWorldActivation"]=false,["matchingPolicy"]=schema==3?"explicit-fixed-origin-identity-only":"explicit-source-identity-only",["missingMappingPolicy"]="client-placeholder-only",["evidenceSha256"]=evidenceSha,["pins"]=supplied["pins"]!.DeepClone(),["mappings"]=new JsonArray(),["clientPlaceholder"]=new JsonObject{["profile"]=SourceFixedPlaceholderPolicy.Profile,["sourceInventorySha256"]=map.IdentitySha256,["sourceGsMapId"]=105,["descriptorId"]=descriptor["descriptorId"]!.DeepClone(),["mobileMapId"]=8,["reason"]="Explicit client presentation only; no GS model binding or gameplay permission; existing NEW map8 diagnostic projection is not original GS distribution."}};
string dynamicEvidence=Write("dynamic-evidence.v4.json",Evidence(4,catalog.DynamicRecords.Select(x=>x.Template.UniqueRow!)));
string dynamicCatalog=Write("dynamic-catalog.v4.json",Config(4,Hash(File.ReadAllBytes(dynamicEvidence))));
string fixedEvidence=Write("fixed-evidence.v3.json",Evidence(3,catalog.Regions.SelectMany(r=>r.FixedNpcs).Select(x=>x.Template.UniqueRow!)));
string fixedCatalog=Write("fixed-catalog.v3.json",Config(3,Hash(File.ReadAllBytes(fixedEvidence))));
inputs["version"]=SourceWorldWire.PresentationVersion;inputs["profile"]=SourceWorldWire.PresentationProfile;inputs["dynamicCatalogMode"]="source-presentation-v2";
inputs["sourceInventorySha256"]=map.IdentitySha256;inputs["navigationSha256"]=Hash(File.ReadAllBytes(args[2]));inputs["visualCatalogPath"]=dynamicCatalog;inputs["visualEvidencePath"]=dynamicEvidence;inputs["visualEvidenceSha256"]=Hash(File.ReadAllBytes(dynamicEvidence));
inputs.Remove("expectedPlanSha256");inputs.Remove("shopPreview");inputs.Remove("mapSourceOverlays");inputs.Remove("joinExclusions");
inputs["runtimeMapBinding"]!["configurationPath"]=args[3];inputs["runtimeMapBinding"]!["configurationSha256"]=Hash(File.ReadAllBytes(args[3]));
inputs["fixedPopulation"]!["visualCatalogPath"]=fixedCatalog;inputs["fixedPopulation"]!["visualEvidencePath"]=fixedEvidence;inputs["fixedPopulation"]!["visualEvidenceSha256"]=Hash(File.ReadAllBytes(fixedEvidence));inputs["fixedPopulation"]!.AsObject().Remove("expectedPlanSha256");
string input=Write("prepare-envelope.json",envelope);string bundle=Path.Combine(args[5],"prepared");
SourceWorldContractPreparation.PrepareBundle(input,args[1],args[2],bundle,true);
var startup=SourceWorldStartup.Load(Path.Combine(bundle,"launch.json"),args[1],args[2]);var again=startup.Revalidate(args[1],args[2]);
Check(startup.Identity==again.Identity,"revalidate");Check(startup.Identity.Version==2,"v2 profile");
Check(startup.Plan.Sorts.Count==5&&startup.Plan.Attempts.Count==351,"original source counts retained; not live count");
Check(startup.Plan.Templates.All(t=>t.VisualBinding is null&&t.PresentationDescriptor is not null),"source model remains null");
Check(startup.Plan.Templates.All(t=>!t.Capabilities.AI&&!t.Capabilities.BasicDamage&&!t.Capabilities.SkillDamage&&!t.Capabilities.Drops&&!t.Capabilities.Respawn),"no gameplay grant");
Check(startup.Plan.Attempts.All(a=>a.OriginalSelectionStatus==SourceOriginalSelectionStatus.NotReplayed&&a.OriginalSelectedPoint is null),"not original allocator replay");
var contract=startup.PublicContract;Check(contract.Templates.Length==5&&contract.Templates.All(t=>t.VisualBindingKind=="UnmappedClientPlaceholder"),"five sources one presentation");
var bytes=WireJson.Encode(contract);var round=JsonSerializer.Deserialize<SourceWorldPublicContract>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web))!;Check(round.Identity==contract.Identity&&round.Templates.SequenceEqual(contract.Templates),"wire roundtrip");
var visual=SourceVisualCatalog.LoadForDynamicPresentation(File.ReadAllBytes(dynamicCatalog),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence)));
foreach(var t in startup.Plan.Templates){var s=visual.DynamicSourceEvidence.Single(x=>x.Identity.SourceTemplateLookupHash==t.SourceTemplateLookupHash);Check(visual.DynamicSourceIdentity(s.Identity,map.IdentitySha256)==t.SourceIdentitySha256,"same source digest both ends");}
Reject(()=>SourceVisualCatalog.Load(File.ReadAllBytes(dynamicCatalog),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence))),"old loader");
Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(dynamicCatalog),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence))),"fixed loader");
var wrong=JsonNode.Parse(File.ReadAllBytes(dynamicCatalog))!;wrong["clientPlaceholder"]!["sourceInventorySha256"]=new string('0',64);var wrongCatalog=SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(wrong,json),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence)));
var row=catalog.DynamicRecords[0].Template.UniqueRow!;var table=proofs.Single(x=>x.VirtualPath=="\\settings\\npcs.txt");
Reject(()=>SourceBoundTemplate.Create(map,table,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,catalog.TemplateHeaders,row.Cells,wrongCatalog),"wrong inventory");
// Synthetic configuration variations over the actual source rows; no production mapping is changed.
Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(File.ReadAllBytes(dynamicCatalog),File.ReadAllBytes(dynamicEvidence),new string('0',64)),"wrong evidence pin");
var mappedJson=JsonNode.Parse(File.ReadAllBytes(dynamicCatalog))!.AsObject();
var mapping=new JsonObject{["source"]=SourceRow(row),["client"]=new JsonObject{["descriptorId"]=descriptor["descriptorId"]!.DeepClone(),["mobileMapId"]=8,["prototypeId"]=descriptor["prototypeId"]!.DeepClone(),["modelId"]=descriptor["modelId"]!.DeepClone(),["resourceName"]=descriptor["resourceName"]!.DeepClone()}};
mappedJson["mappings"]!.AsArray().Add(mapping);
var mappedCatalog=SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(mappedJson,json),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence)));
var originalTemplate=startup.Plan.Templates.Single(t=>t.SourceTemplateLookupHash==row.NativeLookupHash);
var mappedTemplate=SourceBoundTemplate.Create(map,table,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,catalog.TemplateHeaders,row.Cells,mappedCatalog);
Check(mappedTemplate.VisualBinding is not null&&mappedTemplate.VisualBindingKind=="SourceMapped"&&mappedTemplate.FallbackPolicySha256 is null,"explicit mapping not fallback");
Check(mappedTemplate.SourceIdentitySha256==originalTemplate.SourceIdentitySha256&&mappedTemplate.IdentitySha256!=originalTemplate.IdentitySha256&&mappedTemplate.InitialHp==originalTemplate.InitialHp&&mappedTemplate.SourceKind==originalTemplate.SourceKind&&mappedTemplate.NativeTemplateInitialLevel==originalTemplate.NativeTemplateInitialLevel,"presentation switch preserves GS source and stats");
var badMapped=mappedJson.DeepClone();badMapped["mappings"]![0]!["client"]!["modelId"]=999999;
Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(badMapped,json),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence))),"known mapping wrong target no downgrade");
var duplicate=mappedJson.DeepClone();duplicate["mappings"]!.AsArray().Add(mapping.DeepClone());
Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(duplicate,json),File.ReadAllBytes(dynamicEvidence),Hash(File.ReadAllBytes(dynamicEvidence))),"duplicate source");
var emptyEvidence=JsonNode.Parse(File.ReadAllBytes(dynamicEvidence))!;emptyEvidence["sourceTemplates"]=new JsonArray();var eb=JsonSerializer.SerializeToUtf8Bytes(emptyEvidence,json);
Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(File.ReadAllBytes(dynamicCatalog),eb,Hash(eb)),"empty source evidence");
Reject(()=>SourceWorldWire.ValidateIdentity(contract.Identity with {Profile=SourceWorldWire.Profile}),"mixed profile");
var noMode=envelope.DeepClone();noMode["inputs"]!["dynamicCatalogMode"]=null;
string noModePath=Write("synthetic-no-mode.json",noMode);
Reject(()=>SourceWorldContractPreparation.PrepareBundle(noModePath,args[1],args[2],Path.Combine(args[5],"rejected-no-mode")),"missing explicit mode");
Check(!Directory.Exists(Path.Combine(args[5],"rejected-no-mode")),"rejected prepare no output");
int roots=0;var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))using(var registry=pool.CreateRegistry(nav))
{
    var slots=new List<int>();
    foreach(var attempt in startup.Plan.Attempts.Where(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&a.Sort.Template.Capabilities.StationaryDisplayPlan).Take(5))
    {
        var t=attempt.Sort.Template;var owner=new object();using var runtime=NewSourceStationaryNpcRuntime.Create(checked((uint)(990000+roots)),new SourceStationaryNativeSeed(t.SourceTemplateLookupHash,t.NativeTemplateInitialLevel,t.InitialHp,t.SourceKind,t.HpRecoveryGate),owner,attempt.Candidate.Native.X,attempt.Candidate.Native.Y,0,registry);
        var state=runtime.Inspect();slots.Add(state.PoolIndex);roots++;
        Check(state.PoolResolvesSame&&state.SameFifo&&state.AttributeOwnerIsSelf&&state.Kind==t.SourceKind&&state.Hp==t.InitialHp&&state.NativeTemplateInitialLevel==t.NativeTemplateInitialLevel,"actual root GS attributes");
        Check(checked(state.PrivateShimLocation.BaseX+(state.PrivateShimLocation.OffsetX>>10))==attempt.Candidate.Native.X&&checked(state.PrivateShimLocation.BaseY+(state.PrivateShimLocation.OffsetY>>10))==attempt.Candidate.Native.Y,"actual root source point");
    }
    Check(slots.All(s=>registry.InspectActualNpcPoolRoot(s) is null),"all roots released");
}
// Actual managed canonical owners using original WOR/map-list; test-only one-map deployment, no registry membership/listener.
Check(source.TryRead(gbk.GetBytes("\\maps\\"+catalog.MapStem+".wor"),out var wor),"original wor available");
byte[] mapList=File.ReadAllBytes(old.Inputs.LooseFiles.Single(x=>x.VirtualPath=="\\maps\\map_list.ini").Path);
using(var worlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_105=1\n"u8.ToArray(),1,[1],[new(nav,wor!.Bytes)]))
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget()))using(var registry=pool.CreateRegistry(nav))
{
    var world=worlds.FindBySourceMapId(105)!;var attempt=startup.Plan.Attempts.First(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&a.Sort.Template.Capabilities.StationaryDisplayPlan);
    var packets=new List<object>();
    using var emptyEntries=new MobileOrdinaryMapEntries([]);
    foreach(uint uid in new uint[]{24849,24860,1183})
    {
        using var entry=MobileOrdinaryMapEntry.CreateSource(attempt,uid,InstGuid.Create(1,8,1),TimeProvider.System,registry,world);
        Check(entry.SourceDisplayOnly&&entry.Role==MobileConfiguredSpawnRole.NonCombatNpc&&entry.SourceScript is null,"source provenance before legacy UID");
        Check(entry.Creature.CapturePracticeRespawnDue() is null,"source no respawn");
        Reject(()=>emptyEntries.ValidateCombatReplacement(entry),"source replacement denied before legacy UID");
        Reject(()=>entry.Creature.ReadPracticeRespawnDelay(),"source respawn API denied");
        var snap=entry.Creature.Capture();Reject(()=>entry.Creature.SetHealth(snap.CreationIdentity,snap.Revision,0,snap.ResourceState.MaxHp),"source damage API denied");
        Check(entry.Creature.TryBuildCreate(entry.RegionOwner,entry.Instance,out var body,out var refusal),"canonical82:"+refusal);
        var packet=MobileWorldCodec.EncodeCreateObject(new(entry.Creature.Guid,body!),ObjGuid.Create(999,11));
        packets.Add(new{uid,templateOrdinal=contract.Templates.Single(t=>t.BoundTemplateSha256==attempt.Sort.Template.IdentitySha256).Ordinal,
            generation=entry.Creature.SourceGeneration,attemptIdentitySha256=attempt.IdentitySha256,nativeX=attempt.Candidate.Native.X,nativeY=attempt.Candidate.Native.Y,
            x=attempt.Display.Projection.Display!.Value.X,y=0,z=attempt.Display.Projection.Display.Value.Z,nativeDirection64=0,
            payloadBase64=Convert.ToBase64String(packet.Payload)});
    }
    // Explicit synthetic client prototype collision, not a verified GS-to-Unity association.
    var collisionEvidence=JsonNode.Parse(File.ReadAllBytes(dynamicEvidence))!;
    collisionEvidence["clientDescriptors"]![0]!["prototypeId"]=1183;
    var collisionEvidenceBytes=JsonSerializer.SerializeToUtf8Bytes(collisionEvidence,json);
    var collisionConfig=mappedJson.DeepClone();collisionConfig["evidenceSha256"]=Hash(collisionEvidenceBytes);
    collisionConfig["mappings"]![0]!["client"]!["prototypeId"]=1183;
    var collisionCatalog=SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(collisionConfig,json),collisionEvidenceBytes,Hash(collisionEvidenceBytes));
    var limits=SourceWorldPopulationLimits.Resolve(old.Inputs.PopulationLimits);
    var collisionPlan=SourceWorldPlanner.CompileDynamicPartV2(catalog,map,collisionCatalog,limits.Options,
        new SourceAnchorCyclePreviewV1(map.IdentitySha256,limits.Options.MaximumDynamicAttempts,limits.NonDefaultIdentitySha256),
        new SourceWorldDisplayAdmission(startup.RuntimeMapBinding.RequireDisplayProjection(),Hash(File.ReadAllBytes(args[2])),p=>nav.Contains(new(p.X,p.Z))));
    var collisionAttempt=collisionPlan.Attempts.First(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation);
    using(var collision=MobileOrdinaryMapEntry.CreateSource(collisionAttempt,28732,InstGuid.Create(1,8,1),TimeProvider.System,registry,world))
    {
        Check(collision.Creature.Capture().Configuration.PrototypeId==1183&&collision.Role==MobileConfiguredSpawnRole.NonCombatNpc,"prototype1183 does not grant CombatMonster");
        Check(collision.Creature.CapturePracticeRespawnDue() is null,"prototype1183 legacy practice UID cannot respawn");
        Reject(()=>emptyEntries.ValidateCombatReplacement(collision),"prototype1183 cannot enter replacement");
    }
    File.WriteAllBytes(Path.Combine(args[5],"canonical82-collision-fixtures.json"),JsonSerializer.SerializeToUtf8Bytes(packets,json));
}
var rows=startup.Plan.Attempts.Where(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&a.Sort.Template.Capabilities.StationaryDisplayPlan).Select((a,i)=>new SourceNpcWireInstance(checked((uint)(980000+i)),contract.Templates.Single(t=>t.BoundTemplateSha256==a.Sort.Template.IdentitySha256).Ordinal,1,a.IdentitySha256,a.Candidate.Native.X,a.Candidate.Native.Y,a.Display.Projection.Display!.Value.X,0,a.Display.Projection.Display.Value.Z,0)).ToArray();
File.WriteAllBytes(Path.Combine(args[5],"synthetic-wire-instances.json"),JsonSerializer.SerializeToUtf8Bytes(rows,json));
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,sourceMap=105,sourceSorts=startup.Plan.Sorts.Count,sourceAttempts=startup.Plan.Attempts.Count,templates=contract.Templates.Length,navEligibleAttempts=rows.Length,managedRootsCreated=roots,managedRootsRetired=roots,canonicalOwnersCreated=4,canonicalOwnersRetired=4,fixedSourceRecords=startup.FixedPopulation!.SourceRecordCount,fixedReady=startup.FixedPopulation.ReadyCount,gameRun=false,listenerOpened=false,worldMembershipActivated=false,originalDistributionReplayed=false,syntheticTransportUids=true,identity=startup.Identity},json));
