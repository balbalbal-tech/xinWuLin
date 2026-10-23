using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Shared.SourceVisuals;

// Real Host APIs and existing friend assembly. Inputs are local pinned source snapshots, never synthetic catalogs.
if(args.Length!=1)throw new ArgumentException("usage: <absolute-cases.json>");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
var cases=JsonSerializer.Deserialize<Case[]>(File.ReadAllBytes(Path.GetFullPath(args[0])),json)??throw new Exception("cases");
if(cases.Length<3)throw new Exception("requires legacy pinned launch plus INI and DAT exclusion preparation cases");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string scratch=Path.Combine(Path.GetTempPath(),"join-exclusion-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(scratch);
int assertions=0;bool old=false,ini=false,dat=false,valid=false;
void Check(bool value,string name){if(!value)throw new Exception(name);assertions++;}
void Reject(Action action,string prefix)
{
    try{action();}catch(Exception e)when(e is InvalidDataException or SourceSpawnDescriptorException or JsonException)
    {Check(e is JsonException||e.Message.StartsWith(prefix,StringComparison.Ordinal),"wrong_failure:"+e.Message);return;}
    throw new Exception("did_not_reject:"+prefix);
}
string Write(string name,object value){string path=Path.Combine(scratch,name+".json");File.WriteAllBytes(path,JsonSerializer.SerializeToUtf8Bytes(value,json));return path;}
SourceWorldPlan Copy(SourceWorldPlan p,string? marker)=>new(p.Map,p.RegionRect,p.Templates,p.Sorts,p.Attempts,p.FixedRecords,p.Regions,p.Budget,p.PlacementPolicyId,p.PlacementPolicyIdentitySha256,p.DisplayPolicyIdentitySha256,p.IsDynamicPartV2,marker);
foreach(var item in cases)
{
    foreach(var path in new[]{item.Input,item.Maps,item.Navigation})Check(Path.IsPathFullyQualified(path),"absolute_input");
    if(item.LegacyLaunch)
    {
        var c=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(File.ReadAllBytes(item.Input),json)!;
        Check(c.JoinExclusions is null,"legacy_no_policy");
        // This expected hash must be retained from the prior accepted launch, NOT prepared by this test.
        var a=SourceWorldStartup.Load(item.Input,item.Maps,item.Navigation);
        var node=JsonNode.Parse(File.ReadAllBytes(item.Input))!.AsObject();node["joinExclusions"]=null;
        var b=SourceWorldStartup.Load(Write("legacy-explicit-null",node),item.Maps,item.Navigation);
        Check(a.Identity.PlanSha256==c.ExpectedPlanSha256&&a.Identity==b.Identity,"legacy_identity_changed");old=true;continue;
    }
    var envelope=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(File.ReadAllBytes(item.Input),json)!;
    var config=envelope.Inputs;var policyConfig=config.JoinExclusions??throw new Exception("positive_policy_required");
    string bundle=Path.Combine(scratch,"bundle-"+Guid.NewGuid().ToString("N"));
    SourceWorldContractPreparation.PrepareBundle(item.Input,item.Maps,item.Navigation,bundle);
    var startup=SourceWorldStartup.Load(Path.Combine(bundle,"launch.json"),item.Maps,item.Navigation);
    var wrapper=startup.PlanV2??throw new Exception("v2_required");var policy=wrapper.JoinExclusions??throw new Exception("policy_missing");
    Check(File.Exists(Path.Combine(bundle,"join-exclusions-receipt.json")),"receipt_missing");
    Check(policy.IdentitySha256==startup.Plan.JoinExclusionPolicyIdentitySha256,"marker");
    Check(startup.Revalidate(item.Maps,item.Navigation).Identity==startup.Identity,"revalidate");
    Reject(()=>new SourceWorldPlanV2(startup.Plan,wrapper.FixedPart,wrapper.FixedPart.SourceRecordCount),"source_world_v2_exclusion_marker");
    Reject(()=>new SourceWorldPlanV2(Copy(startup.Plan,null),wrapper.FixedPart,wrapper.FixedPart.SourceRecordCount,policy),"source_world_v2_exclusion_marker");
    string other=policy.IdentitySha256[0]=='0'?"1"+policy.IdentitySha256[1..]:"0"+policy.IdentitySha256[1..];
    Reject(()=>new SourceWorldPlanV2(Copy(startup.Plan,other),wrapper.FixedPart,wrapper.FixedPart.SourceRecordCount,policy),"source_world_v2_exclusion_marker");
    var sourceFiles=config.LooseFiles.Concat(config.MapSourceOverlays??[]).Select(f=>{
        byte[] bytes=File.ReadAllBytes(f.Path);
        if(f.Gzip){using var gz=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);using var output=new MemoryStream();gz.CopyTo(output);bytes=output.ToArray();}
        return new Recovered_LooseMemoryFile(gbk.GetBytes(f.VirtualPath),bytes,"test-verified-input/"+f.Sha256);
    }).ToArray();
    var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"test-source/maps_s.pak",new Recovered_KapkArchive(File.ReadAllBytes(item.Maps)))],sourceFiles);
    var catalog=New_GsSpawnCatalogReader.Read(source,startup.Plan.Map.SourceGsMapId,config.SourceRevisionSha1);
    var rebuilt=SourceJoinExclusionPolicy.Compile(policyConfig,catalog,startup.Plan.Map);
    Check(rebuilt.IdentitySha256==policy.IdentitySha256,"actual_policy_identity");
    Check(SourceJoinExclusionPolicy.Compile(policyConfig with {ExcludedIni=policyConfig.ExcludedIni.Reverse().ToArray(),ExcludedDat=policyConfig.ExcludedDat.Reverse().ToArray()},catalog,startup.Plan.Map).IdentitySha256==policy.IdentitySha256,"canonical_order");
    Reject(()=>SourceJoinExclusionPolicy.Compile(policyConfig with {IniSourceSha256=new string('0',64)},catalog,startup.Plan.Map),"source_join_exclusion_source_pin");
    Reject(()=>SourceJoinExclusionPolicy.Compile(policyConfig with {DatSourceSha256=new string('0',64)},catalog,startup.Plan.Map),"source_join_exclusion_source_pin");
    Reject(()=>SourceJoinExclusionPolicy.Compile(policyConfig with {SourceInventorySha256=new string('0',64)},catalog,startup.Plan.Map),"source_join_exclusion_configuration");
    var resolved=catalog.Sorts.FirstOrDefault(s=>s.NativeJoinedDatIndex is not null&&s.NativeAnchorNumberOperand is not null);
    if(resolved is not null)
    {
        Reject(()=>SourceJoinExclusionPolicy.Compile(policyConfig with {ExcludedIni=policyConfig.ExcludedIni.Append(new(resolved.IniIndex,resolved.IniNameLine,resolved.Name,"negative test")).ToArray()},catalog,startup.Plan.Map),"source_join_exclusion_cannot_exclude_resolved_ini");valid=true;
    }
    void Prepare(SourceWorldLaunchConfiguration changed,string code)
    {
        string input=Write(Guid.NewGuid().ToString("N"),envelope with {Inputs=changed});
        Reject(()=>SourceWorldContractPreparation.PrepareBundle(input,item.Maps,item.Navigation,Path.Combine(scratch,Guid.NewGuid().ToString("N"))),code);
    }
    Prepare(config with {JoinExclusions=null},"source_world_");
    Prepare(config with {PlanVersion=1},"source_join_exclusion_explicit_v2_required");
    Prepare(config with {InputPinMode=null},"source_join_exclusion_explicit_v2_required");
    var changedPolicy=policyConfig.ExcludedIni.Length>0?
        policyConfig with {ExcludedIni=policyConfig.ExcludedIni.Select((x,i)=>i==0?x with {Reason="changed reason test"}:x).ToArray()}:
        policyConfig with {ExcludedDat=policyConfig.ExcludedDat.Select((x,i)=>i==0?x with {Reason="changed reason test"}:x).ToArray()};
    var changed=SourceJoinExclusionPolicy.Compile(changedPolicy,catalog,startup.Plan.Map);
    Check(changed.IdentitySha256!=policy.IdentitySha256,"reason_is_identity");
    Reject(()=>new SourceWorldPlanV2(startup.Plan,wrapper.FixedPart,wrapper.FixedPart.SourceRecordCount,changed),"source_world_v2_exclusion_marker");
    string launchPath=Path.Combine(bundle,"launch.json");byte[] savedLaunch=File.ReadAllBytes(launchPath);
    try
    {
        var launch=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(savedLaunch,json)!;
        File.WriteAllBytes(launchPath,JsonSerializer.SerializeToUtf8Bytes(launch with {JoinExclusions=changedPolicy},json));
        Reject(()=>startup.Revalidate(item.Maps,item.Navigation),"source_world_plan_pin");
    }
    finally{File.WriteAllBytes(launchPath,savedLaunch);}
    if(policyConfig.ExcludedDat.Length>0)
    {
        dat=true;var missing=JsonSerializer.SerializeToNode(envelope,json)!.AsObject();
        missing["inputs"]!["joinExclusions"]!["excludedDat"]![0]!.AsObject().Remove("datRecordIndex");
        string missingFile=Write(Guid.NewGuid().ToString("N"),missing);
        Reject(()=>SourceWorldContractPreparation.PrepareBundle(missingFile,item.Maps,item.Navigation,Path.Combine(scratch,Guid.NewGuid().ToString("N"))),"unused-for-json-exception");
    }
    if(policyConfig.ExcludedIni.Length>0)
    {
        ini=true;
        using var overrides=JsonDocument.Parse(JsonSerializer.Serialize(new {policyId=SourcePopulationRuntimePolicy.PolicyId,initialAttemptOverrides=new[]{new {iniSort=policyConfig.ExcludedIni[0].IniSortIndex,requestedAttempts=0,reason="negative test"}}},json));
        var runtimePolicy=SourcePopulationRuntimePolicy.Read(overrides.RootElement,catalog.Sorts.Select(s=>s.IniIndex));
        var visuals=config.DynamicCatalogMode=="fixed-world-v2"?SourceVisualCatalog.LoadForFixedWorldV2(File.ReadAllBytes(config.VisualCatalogPath),File.ReadAllBytes(config.VisualEvidencePath),config.VisualEvidenceSha256!):SourceVisualCatalog.Load(File.ReadAllBytes(config.VisualCatalogPath),File.ReadAllBytes(config.VisualEvidencePath),config.VisualEvidenceSha256!);
        var options=new SourceWorldPlannerOptions(SourceWorldPlan.MaximumAttempts,SourceWorldPlan.MaximumFixedRecords,SourceWorldPlan.MaximumAnchors,0,1,512L*1024*1024);
        var placement=new SourceAnchorCyclePreviewV1(startup.Plan.Map.IdentitySha256,SourceWorldPlan.MaximumAttempts);
        var display=new SourceWorldDisplayAdmission(startup.RuntimeMapBinding.RequireDisplayProjection(),config.NavigationSha256,null);
        Reject(()=>SourceWorldPlanner.CompileDynamicPartV2(catalog,startup.Plan.Map,visuals,options,placement,display,runtimePolicy,policy),"source_world_override_targets_excluded_ini");
    }
}
Check(old&&ini&&dat&&valid,"coverage_requires_legacy_ini_dat_resolved_sort");
Console.WriteLine($"PASS {assertions} actual API assertions; no native roots/listener/game. Test files retained at {scratch}");
sealed record Case(string Input,string Maps,string Navigation,bool LegacyLaunch=false);
