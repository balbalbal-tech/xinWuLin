using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;

if(args.Length!=9)throw new ArgumentException("definitions config navigation maps script-data projection scratch result envelope");
string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] Read(string p,int max){using var f=File.OpenRead(p);if(f.Length is <1||f.Length>max)throw new InvalidDataException("test_input_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("test_input_changed");return b;}
int checks=0;var refusals=new List<string>();
void Check(bool v,string label){checks++;if(!v)throw new InvalidDataException("failed:"+label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException or InvalidOperationException or IOException){refusals.Add(label);return;}throw new InvalidDataException("accepted:"+label);}
var defs=SourceMapDefinitionCompiler.Compile(new(Read(Path.Combine(args[0],"raw/maps__map_list.ini"),16000000),Read(Path.Combine(args[0],"raw/servercfg.ini"),16000000),Read(Path.Combine(args[0],"raw/maps__worldset_1.ini"),16000000),Read(Path.Combine(args[0],"effective-map-catalog.json"),16000000)));
byte[] config=Read(args[1],32768),nav=Read(args[2],64*1024*1024),maps=Read(args[3],27162910);
var prepared=SourceSingleMapStartup.Prepare(config,Sha(config),defs,nav,maps);
var identity=prepared.Plan.Identity;
Reject(()=>SourceSingleMapStartup.Load(prepared,identity with{PlanSha256=new string('0',64)}),"load_identity_drift");
// All mutable path inputs are private copies. Corrupt them after Prepare to prove retained-input use.
string snapshotInputs=Path.Combine(Path.GetFullPath(args[6]),"snapshot-inputs-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(snapshotInputs);
var env=System.Text.Json.Nodes.JsonNode.Parse(Read(args[8],65536))!.AsObject();var inp=env["inputs"]!.AsObject();int inputNumber=0;
string CopyInput(string path){string copy=Path.Combine(snapshotInputs,(inputNumber++).ToString()+".input");File.Copy(path,copy);return copy;}
foreach(var loose in inp["looseFiles"]!.AsArray())loose!["path"]=CopyInput(loose["path"]!.GetValue<string>());
foreach(var key in new[]{"visualCatalogPath","visualEvidencePath"})inp[key]=CopyInput(inp[key]!.GetValue<string>());
foreach(var key in new[]{"visualCatalogPath","visualEvidencePath"})inp["fixedPopulation"]![key]=CopyInput(inp["fixedPopulation"]![key]!.GetValue<string>());
string privateEnvelope=Path.Combine(snapshotInputs,"envelope.json");File.WriteAllText(privateEnvelope,env.ToJsonString());
foreach(var mutate in new Action<System.Text.Json.Nodes.JsonObject>[] {
    x=>x["acceptedSourceKinds"]=new System.Text.Json.Nodes.JsonArray(0,6),
    x=>x["internalHp"]=1,
    x=>x["internalLevel"]=18,
    x=>x["profile"]="NEW-fixed-source-default-scalars-display-v1"})
{
    var bad=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(privateEnvelope))!.AsObject();
    mutate(bad["inputs"]!["fixedPopulation"]!["initialization"]!.AsObject());
    string badPath=Path.Combine(snapshotInputs,"bad-"+Guid.NewGuid().ToString("N")+".json");File.WriteAllText(badPath,bad.ToJsonString());
    Reject(()=>SourceSingleMapPopulationPreparation.Prepare(prepared,defs,badPath,Sha(Read(badPath,65536))),"exact_kind0_policy_allowlist");
}
var population=SourceSingleMapPopulationPreparation.Prepare(prepared,defs,privateEnvelope,Sha(Read(privateEnvelope,65536)));
foreach(string path in Directory.EnumerateFiles(snapshotInputs))File.WriteAllText(path,"invalid after prepare");
Reject(()=>SourceSingleMapStartup.Load(prepared,identity,population,population.Identity with{PreparationSha256=new string('0',64)}),"population_identity_drift");
Array.Fill(nav,(byte)0);Array.Fill(maps,(byte)0);Array.Fill(config,(byte)0);
var startup=SourceSingleMapStartup.Load(prepared,identity,population,population.Identity);
Check(startup.Plan.Identity==identity,"retained_input_snapshot");
using var projectionDoc=JsonDocument.Parse(Read(args[5],32768));
var projection=projectionDoc.RootElement.GetProperty("projection").Deserialize<MobileBootstrapProjection>(new JsonSerializerOptions(JsonSerializerDefaults.Web))??throw new InvalidDataException("projection");
string scratch=Path.GetFullPath(args[6]);Directory.CreateDirectory(scratch);
string NewPath(string name)=>Path.Combine(scratch,name+"-"+Guid.NewGuid().ToString("N"));
BusinessServerOptions Options(string save)=>new(args[4],save,args[3],Port:0,MobileBootstrap:new(projection,MobileMapId:startup.Plan.Definition.MobileMapId,SingleMap:startup));
var options=Options(NewPath("valid"));
Check(population.Startup.Plan.Attempts.Count==255,"real_source_attempt_count");
Check(population.Startup.FixedPopulation!.ReadyCount==2&&population.Startup.FixedPopulation.SourceRecordCount==2,"kind0_positive_fixed_ready");
Reject(()=>population.Startup.Revalidate(args[3],args[2]),"single_map_path_revalidation_forbidden");
JsonElement populationInspection=default;var fixedBodyReadbacks=new List<object>();
Reject(()=>new BusinessServer(options),"constructor_cannot_skip_scope");
foreach(var bad in new[]{options with {Port=9001},options with{AdventurePathEnabled=true},options with{MobileBootstrap=options.MobileBootstrap! with{EnableBoundedPortalLifetimeTransfer=true}},options with{MobileBootstrap=options.MobileBootstrap! with{MobileMapId=25}},options with{MobileBootstrap=options.MobileBootstrap! with{EnableCombatPractice=true}},options with{MobileBootstrap=options.MobileBootstrap! with{EnableSourceLoop=true}}})
    Reject(()=>BusinessServer.CreateUninitialized(bad),"scope_or_capability_denied");
Check(!Directory.Exists(options.SaveDirectory),"invalid_options_no_save_side_effect");
string occupied=NewPath("occupied");Directory.CreateDirectory(occupied);File.WriteAllText(Path.Combine(occupied,"business-world.json"),"DO NOT READ OR MODIFY");
Reject(()=>BusinessServer.CreateUninitialized(Options(occupied)),"existing_world_denied");
Check(File.ReadAllText(Path.Combine(occupied,"business-world.json"))=="DO NOT READ OR MODIFY","old_world_unchanged");
using(var scope=BusinessServer.CreateUninitialized(options))
{
    await using var host=scope.Initialize();
    Reject(()=>scope.Initialize(),"double_initialize_denied");
    Reject(()=>host.StartAsync().GetAwaiter().GetResult(),"start_forbidden");
    var inspection=JsonSerializer.SerializeToElement(host.InspectSingleMapInitialization());populationInspection=inspection.Clone();
    Check(inspection.GetProperty("populationVerified").GetBoolean(),"actual_population_initialized");
    int expectedReady=population.Startup.Plan.Attempts.Count(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&a.Sort.Template.Capabilities.StationaryDisplayPlan);
    var actual=inspection.GetProperty("population");
    Check(expectedReady>0&&actual.GetProperty("allocated").GetInt32()==expectedReady&&actual.GetProperty("attached").GetInt32()==expectedReady&&actual.GetProperty("live").GetInt32()==expectedReady,"all_admitted_attempts_have_live_canonical_roots");
    Check(actual.GetProperty("Queued82").GetInt64()==0&&actual.GetProperty("fixedAllocated").GetInt32()==2&&actual.GetProperty("fixedBlocked").GetInt32()==0&&actual.GetProperty("fixedQueued82").GetInt64()==0,"fixed_initialized_without_network");
    Check(population.Startup.PublicContract.Templates.All(t=>t.MappedVisualIdentitySha256 is null&&t.VisualBindingKind=="UnmappedClientPlaceholder"),"unknown_visual_mapping_preserved");
    var livePopulation=(SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
    foreach(var receipt in livePopulation.Receipts)
    {
        var root=receipt.Entry.Creature.InspectSourceRuntime();var attempt=receipt.Attempt;var display=attempt.Display.Projection.Display??throw new InvalidDataException("missing_display");
        var snapshot=receipt.Entry.Creature.Capture();
        Check(root.NativeX==attempt.Candidate.Native.X&&root.NativeY==attempt.Candidate.Native.Y&&root.Hp==attempt.Sort.Template.InitialHp&&root.NativeTemplateInitialLevel==attempt.Sort.Template.NativeTemplateInitialLevel,"native_source_scalars_preserved");
        Check(snapshot.Position.X==display.X&&snapshot.Position.Z==display.Z&&prepared.Navigation.Contains(new(display.X,display.Z)),"metric_projection_and_pinned_navigation_preserved");
    }

    Check(livePopulation.FixedReceipts.Count==2&&livePopulation.FixedOutcomes.All(o=>o.Allocated&&o.Attached),"fixed_allocation_attachment_conservation");
    Check(livePopulation.FixedRoster(9).Length==2,"existing_fixed_roster_reused");
    foreach(var receipt in livePopulation.FixedReceipts)
    {
        var entry=receipt.Entry;var admission=receipt.Admission;var source=admission.Plan.Template;
        var root=entry.Creature.InspectFixedRuntime();var snap=entry.Creature.Capture();
        var wireTemplate=population.Startup.FixedPublicContract!.Templates.Single(t=>t.FixedTemplateIdentitySha256==source.IdentitySha256);
        Check(wireTemplate.Initialization.Profile==NewFixedNoncombatPolicy.Kind0PositiveProfile&&wireTemplate.SourceHp==wireTemplate.Initialization.InternalHp&&wireTemplate.SourceLevel==wireTemplate.Initialization.InternalLevel&&wireTemplate.MappedVisualIdentitySha256 is null,"fixed_roster_contract_source_scalars_bound");
        int hp=admission.Plan.DisplayName=="章伟刚"?8250:admission.Plan.DisplayName=="姚立诚"?3456:throw new InvalidDataException("unexpected_fixed_record");
        int level=admission.Plan.DisplayName=="章伟刚"?18:10;
        Check(source.SourceKind==0&&source.SourceHp==hp&&source.SourceLevel==level&&root.Hp==hp&&root.MaxHp==hp&&root.NativeTemplateInitialLevel==level&&root.Kind==0&&root.HpRecoveryGate==0,"fixed_original_and_engine_scalars_exact");
        Check(snap.ResourceState.Hp==hp&&snap.ResourceState.MaxHp==hp&&snap.Configuration.SourceTemplateLevel==level&&snap.Live&&!snap.IsInCombat,"fixed_canonical_snapshot_scalars_exact");
        Check(root.NativeX==admission.Plan.Native.X&&root.NativeY==admission.Plan.Native.Y&&snap.Position.X==admission.Display.X&&snap.Position.Z==admission.Display.Z&&prepared.Navigation.Contains(new(admission.Display.X,admission.Display.Z)),"fixed_native_metric_identity");
        Check(source.VisualBindingKind=="UnmappedClientPlaceholder"&&source.MappedVisualIdentitySha256 is null,"fixed_unknown_model_mapping_preserved");
        Check(!entry.Creature.TryBuildCreate(entry.RegionOwner,entry.Instance,out _,out var genericRefusal)&&genericRefusal=="fixed_wire_not_negotiated","generic_create_still_forbidden");
        Check(entry.Creature.TryBuildFixedCreate(entry.RegionOwner,entry.Instance,out var body,out _)&&body is not null,"fixed_82_body_constructed_only");
        Check(body!.Values32[4]==level&&body.Values64[3]==hp&&body.Values64[4]==hp&&!body.Unit.IsInCombat&&body.Values32[22]==0,"fixed_82_body_preserves_scalars_no_gameplay_capability");
        var hero=ObjGuid.Create(1,11);var packet=MobileWorldCodec.EncodeCreateObject(new(entry.Creature.Guid,body),hero);
        var decoded=(CreatureCreateBody)MobileWorldCodec.DecodeCreateObject(packet,hero).Body;
        Check(packet.Opcode==82&&decoded.Values32[4]==level&&decoded.Values64[3]==hp&&decoded.Values64[4]==hp,"fixed_82_codec_roundtrip_without_enqueue");
        fixedBodyReadbacks.Add(new {name=admission.Plan.DisplayName,sourceHp=source.SourceHp,sourceLevel=source.SourceLevel,rootHp=root.Hp,rootMaxHp=root.MaxHp,rootLevel=root.NativeTemplateInitialLevel,canonicalHp=snap.ResourceState.Hp,canonicalLevel=snap.Configuration.SourceTemplateLevel,bodyHp=body.Values64[3],bodyMaxHp=body.Values64[4],bodyLevel=body.Values32[4],decodedHp=decoded.Values64[3],decodedLevel=decoded.Values32[4],opcode=packet.Opcode,nativeX=root.NativeX,nativeY=root.NativeY,metricX=snap.Position.X,metricZ=snap.Position.Z,mappedIdentity=source.MappedVisualIdentitySha256,queued82=livePopulation.FixedQueued82});
    }
    Check(inspection.GetProperty("worlds").GetInt32()==1&&inspection.GetProperty("typedWorlds").GetInt32()==1,"one_real_catalog_and_typed_world");
    Check(!inspection.GetProperty("listenerOpened").GetBoolean()&&inspection.GetProperty("retainedFixtures").GetInt32()==0,"zero_listener_and_fixture");
    Check(File.Exists(Path.Combine(options.SaveDirectory,"business-world.json")),"real_fresh_business_store_created");
    using var persisted=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(options.SaveDirectory,"business-world.json")));
    Check(persisted.RootElement.GetProperty("SingleMapPopulationIdentity").Deserialize<SourceSingleMapPopulationIdentity>()==population.Identity,"fresh_store_population_identity_exact");
}
Reject(()=>BusinessServer.CreateUninitialized(options),"fresh_session_reopen_denied");
string abandoned=NewPath("abandoned");
using(var scope=BusinessServer.CreateUninitialized(Options(abandoned))){}
Check(!File.Exists(Path.Combine(abandoned,"business-world.json"))&&!File.Exists(Path.Combine(abandoned,"business-world.lock")),"uninitialized_scope_owned_files_cleanup");
string failed=NewPath("initialize-failure");
var failedScope=BusinessServer.CreateUninitialized(Options(failed));
var failedHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(failedScope)!;
Jianxia2.MobileWorldRegions.New_MobileWorldRegionSet? failedWorlds=null;
MobileOrdinaryMapEntry[] failedEntries=[];
failedHost.SharedProfileFaultForTest=stage=>
{
    if(stage!="after-bootstrap")return;
    failedWorlds=(Jianxia2.MobileWorldRegions.New_MobileWorldRegionSet)typeof(BusinessServer).GetField("_mobileTypedWorlds",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(failedHost)!;
    failedEntries=((SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(failedHost)!).Entries.ToArray();
    throw new InvalidOperationException("test_injected_single_map_initialization_failure");
};
Reject(()=>failedScope.Initialize(),"mid_initialize_failure");failedHost.SharedProfileFaultForTest=null;
failedScope.Dispose();failedScope.Dispose();
Check(!File.Exists(Path.Combine(failed,"business-world.json"))&&!File.Exists(Path.Combine(failed,"business-world.lock")),"failed_initialize_owned_files_removed");
Check(failedWorlds is not null,"failed_initialize_had_real_typed_world");
Check(failedEntries.Length>0&&failedEntries.All(e=>!e.Creature.Live),"mid_initialization_all_canonical_roots_retired");
Reject(()=>{_=failedWorlds!.Count;},"failed_initialize_typed_world_retired");
string conflict=NewPath("eligible-conflict");
var conflictScope=BusinessServer.CreateUninitialized(Options(conflict));
var conflictHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(conflictScope)!;
uint eligibleUid=checked(910000u+(uint)population.Startup.Plan.Attempts.ToList().FindIndex(a=>a.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&a.Sort.Template.Capabilities.StationaryDisplayPlan));
conflictHost.SingleMapOccupiedUidsForTest=new[]{eligibleUid};MobileOrdinaryMapEntry[] partialEntries=[];
conflictHost.SharedProfileFaultForTest=stage=>{if(stage=="single-map-after-population")partialEntries=((SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(conflictHost)!).Entries.ToArray();};
Reject(()=>conflictScope.Initialize(),"eligible_allocation_failure_rejects_whole_initialization");conflictScope.Dispose();
Check(partialEntries.Length>0&&partialEntries.All(e=>!e.Creature.Live)&&!File.Exists(Path.Combine(conflict,"business-world.json")),"partial_population_roots_and_owned_save_retired");
string fixedConflict=NewPath("fixed-eligible-conflict");
var fixedConflictScope=BusinessServer.CreateUninitialized(Options(fixedConflict));
var fixedConflictHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(fixedConflictScope)!;
fixedConflictHost.SingleMapOccupiedUidsForTest=new uint[]{920000};MobileOrdinaryMapEntry[] fixedPartial=[];
fixedConflictHost.SharedProfileFaultForTest=stage=>{if(stage=="single-map-after-population")fixedPartial=((SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(fixedConflictHost)!).Entries.ToArray();};
Reject(()=>fixedConflictScope.Initialize(),"eligible_fixed_allocation_failure_rejects_whole_initialization");fixedConflictScope.Dispose();
Check(fixedPartial.Length==211&&fixedPartial.All(e=>!e.Creature.Live)&&!File.Exists(Path.Combine(fixedConflict,"business-world.json")),"fixed_conflict_retires_dynamic_and_fixed_partial_roots");
// Same-byte replacement is a different file and must survive scope cleanup.
string replaced=NewPath("replaced");
using(var scope=BusinessServer.CreateUninitialized(Options(replaced)))
{
    string world=Path.Combine(replaced,"business-world.json"),other=Path.Combine(replaced,"replacement.tmp");
    File.Copy(world,other);File.Move(other,world,true);
}
Check(File.Exists(Path.Combine(replaced,"business-world.json")),"same_bytes_replacement_preserved");
// Simulate an in-place modification through the retained handle: identity alone must not authorize deletion.
string modified=NewPath("modified-in-place");
using(var scope=BusinessServer.CreateUninitialized(Options(modified)))
{
    var host=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(scope)!;
    var store=typeof(BusinessServer).GetField("_store",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
    var handle=(FileStream)store.GetType().GetField("_singleMapOwnedWorldHandle",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(store)!;
    handle.Position=0;handle.WriteByte((byte)'!');handle.Flush(true);
}
Check(File.Exists(Path.Combine(modified,"business-world.json"))&&File.ReadAllBytes(Path.Combine(modified,"business-world.json"))[0]==(byte)'!',"same_inode_modified_contents_preserved");
if(OperatingSystem.IsLinux())
{
    string linked=NewPath("linked"),target=NewPath("external.json");
    using(var scope=BusinessServer.CreateUninitialized(Options(linked)))
    {
        string world=Path.Combine(linked,"business-world.json");File.Copy(world,target);File.Delete(world);File.CreateSymbolicLink(world,target);
    }
    Check(File.Exists(target)&&(File.GetAttributes(Path.Combine(linked,"business-world.json"))&FileAttributes.ReparsePoint)!=0,"external_target_and_link_preserved");
    string real=NewPath("real");Directory.CreateDirectory(real);string alias=NewPath("alias");Directory.CreateSymbolicLink(alias,real);
    Reject(()=>BusinessServer.CreateUninitialized(Options(Path.Combine(alias,"child"))),"parent_directory_link_rejected");
    Check(!Directory.Exists(Path.Combine(real,"child")),"link_rejection_before_write");
}
var output=new{status="passed",checks,rejections=refusals.Count,refusals,identity,hostInitialized=true,listenerOpened=false,clientActivated=false,gameRun=false,sourcePopulationVerified=true,populationIdentity=population.Identity,populationInspection,kind0PopulationAdmitted=true,fixedBodyReadbacks,fixedBodiesBuilt=fixedBodyReadbacks.Count,fixedBodiesCodecRoundtripped=2,queued82=0};
File.WriteAllText(args[7],JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(output));
