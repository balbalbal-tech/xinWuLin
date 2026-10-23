using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.SourceMapDefinitions;

internal static class Program
{
    private static int checks, rejections;
    private static readonly List<string> rejectionNames = [];
    private static void Check(bool value, string label)
    { checks++; if (!value) throw new InvalidOperationException("check_failed:" + label); }
    private static void Reject<T>(Action action, string label) where T : Exception
    {
        try { action(); } catch (T) { checks++; rejections++; rejectionNames.Add(label); return; }
        throw new InvalidOperationException("accepted_invalid:" + label);
    }
    private static string Sha(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    private static byte[] Change(byte[] original, Action<JsonObject> change)
    {
        var node = JsonNode.Parse(original)!.AsObject(); change(node);
        return Encoding.UTF8.GetBytes(node.ToJsonString());
    }
    private static JsonObject Row(JsonObject root, int index = 0) => root["bindings"]!.AsArray()[index]!.AsObject();
    private static SourceSpawnMapIdentity SyntheticInventory(SourceMapDefinition definition, int? gs = null,
        string? stem = null, string? revision = null)
        => new(revision ?? definition.SourceRevisionSha1, gs ?? definition.SourceGsMapId, stem ?? definition.SourceStem,
            [SourceSpawnFileDigest.Capture("unit-test-only/synthetic.dat", new byte[8])]);

    private static int Main(string[] args)
    {
        try
        {
            if(args.Length>0 && args[0]=="--single-map-domain")return SingleMapDomainChecks.Run(args);
            if(args.Length>0 && args[0]=="--candidate")return CandidateChecks.Run(args);
            if (args.Length != 4) throw new ArgumentException("inputsRoot bindingJson scratch resultJson");
            string input = Path.GetFullPath(args[0]), configPath = Path.GetFullPath(args[1]), scratch = Path.GetFullPath(args[2]);
            Directory.CreateDirectory(scratch);
            var inputs = new SourceMapDefinitionInputs(File.ReadAllBytes(Path.Combine(input,"raw","maps__map_list.ini")),
                File.ReadAllBytes(Path.Combine(input,"raw","servercfg.ini")), File.ReadAllBytes(Path.Combine(input,"raw","maps__worldset_1.ini")),
                File.ReadAllBytes(Path.Combine(input,"effective-map-catalog.json")));
            var definitions = SourceMapDefinitionCompiler.Compile(inputs);
            byte[] config = File.ReadAllBytes(configPath);
            var plan = SourceRuntimeMapBindingCompiler.Compile(config, definitions);
            var west = plan.ActiveSourceDisplayBinding;
            var city = plan.Find("gs100-map25-identity")!;
            Check(definitions.Maps.Count == 693 && definitions.StemGroups.Count == 255 && definitions.ServerSelectedCandidateCount == 318, "real_definition_counts");
            Check(definitions.IdentitySha256 == "f2495470ad8562181f91a73e151835ddf6d5c55a4e37509405dc586b4d5768e0", "real_definition_identity");
            Check(definitions.InputWitnesses.Count(x=>x.Kind==SourceMapInputKind.OriginalGsBytes)==3 && definitions.InputWitnesses.Count(x=>x.Kind==SourceMapInputKind.DerivedOfflineCatalog)==1, "three_original_one_derived");
            Check(plan.Bindings.Count==2 && west.SourceGsMapId==105 && west.MobileMapId==8 && west.ResourceMapId==10008, "west_identity");
            Check(city.SourceGsMapId==100 && city.MobileMapId==25 && city.ResourceMapId==10025, "city_identity");
            Check(west.Admission==SourceRuntimeMapAdmission.ValidatedDisplayPlan && city.Admission==SourceRuntimeMapAdmission.IdentityOnly, "separate_admission");
            Check(ReferenceEquals(west.SourceDefinition,definitions.Find(105)) && ReferenceEquals(city.SourceDefinition,definitions.Find(100)), "actual_definition_references");
            Check(ReferenceEquals(west.MobileMap,MobileMapDefinition.Resolve(8,true)), "actual_canonical_mobile_map");
            Check(plan.ConfigurationSha256==Sha(config) && plan.DefinitionPlanIdentitySha256==definitions.IdentitySha256, "distinct_input_identity_domains");
            Check(!plan.ActivatesMaps && plan.Bindings.All(x=>!x.ActivatesMap), "compiler_never_activates");
            Check(plan.Bindings.All(x=>x.ClientResourceClosure==SourceMapKnowledge.Unknown && x.OriginalCoordinateProjection==SourceMapKnowledge.Unknown), "no_source_resource_or_projection_claim");
            foreach(var map in definitions.Maps)
            {
                Check(map.MobileMapId is null && map.ClientResourceMapId is null, "source_ids_remain_unassigned");
                Check(map.CoordinateProjection==SourceMapKnowledge.Unknown && map.RuntimeReadiness==SourceMapKnowledge.Unknown, "source_knowledge_remains_unknown");
                Check(!map.RuntimeActivation && !map.OriginalRegionPayloadsParsedByThisCompile, "source_payloads_not_read_by_binding");
            }
            Check(definitions.AllOriginalRegionsParsed==SourceMapKnowledge.Unknown, "coverage_unknown_preserved");
            Check(plan.RequireDisplayBinding(west.Key)==west, "active_binding_lookup");
            Check(plan.Find("not-present") is null, "unknown_lookup");
            Reject<InvalidDataException>(()=>city.RequireDisplayProjection(), "city_projection_unknown");
            Reject<InvalidDataException>(()=>plan.RequireDisplayBinding(city.Key), "city_display_rejected");
            Reject<InvalidDataException>(()=>plan.RequireDisplayBinding("not-present"), "unknown_display_rejected");
            Reject<NotSupportedException>(()=>((IList<SourceRuntimeMapBinding>)plan.Bindings)[0]=city, "immutable_bindings");
            Check(SourceRuntimeMapBindingCompiler.Compile(config,definitions).IdentitySha256==plan.IdentitySha256,"deterministic_binding");
            byte[] mutable=config.ToArray();var immutable=SourceRuntimeMapBindingCompiler.Compile(mutable,definitions);Array.Fill(mutable,(byte)0);
            Check(immutable.IdentitySha256==plan.IdentitySha256 && immutable.ActiveSourceDisplayBinding.SourceGsMapId==105,"snapshot_not_alias");
            byte[] whitespace=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(config)+" ");
            Check(SourceRuntimeMapBindingCompiler.Compile(whitespace,definitions).IdentitySha256!=plan.IdentitySha256,"byte_drift_changes_identity");
            var projection=west.RequireDisplayProjection();var baselineProjection=NewSourceSpawnDisplayProjection.CreateFiniteMap8Diagnostic();
            Check(projection.IdentitySha256==baselineProjection.IdentitySha256 && projection.IdentitySha256=="eac6e17156ce1fce1553e4d765a6c56c3fae759911dcbb4ff3b71f9d7e61fcba","exact_existing_projection");
            var inventory=SyntheticInventory(west.SourceDefinition);west.RequireSourceInventory(inventory);
            Check(inventory.IdentitySha256!=west.SourceDefinition.IdentitySha256,"inventory_not_definition_digest");
            foreach(var point in new[]{new SourceNativePoint(0,0),projection.NativeAnchor,new SourceNativePoint(int.MinValue,int.MaxValue),new SourceNativePoint(int.MaxValue,int.MinValue)})
            {
                var file=inventory.Files[0];
                var descriptor=new SourceNativeSpawnDescriptor(inventory,"synthetic-unit-only",1,file,1,file.Sha256,file,0,0,0,file.Sha256,0,0,point,SourceSpawnPointKind.CandidateAnchor,null,point);
                var actual=projection.Project(descriptor);var expected=baselineProjection.Project(descriptor);
                Check(actual==expected && descriptor.Native==point && !actual.Activatable,"production_projection_preserved");
            }
            Reject<InvalidDataException>(()=>west.RequireSourceInventory(SyntheticInventory(west.SourceDefinition,gs:100)),"foreign_inventory_map");
            Reject<InvalidDataException>(()=>west.RequireSourceInventory(SyntheticInventory(west.SourceDefinition,stem:"other-stem")),"foreign_inventory_stem");
            Reject<InvalidDataException>(()=>west.RequireSourceInventory(SyntheticInventory(west.SourceDefinition,revision:new string('a',40))),"foreign_inventory_revision");
            Reject<InvalidDataException>(()=>city.RequireSourceInventory(SyntheticInventory(city.SourceDefinition)),"city_inventory_cannot_activate");
            void Bad(Action<JsonObject> change,string label)=>Reject<InvalidDataException>(()=>SourceRuntimeMapBindingCompiler.Compile(Change(config,change),definitions),label);
            Bad(x=>x["version"]=2,"unknown_binding_version");
            Bad(x=>x.Remove("version"),"missing_version");
            Bad(x=>x["policyId"]="source-original","not_explicit_new_policy");
            Bad(x=>x["definitionPlanIdentitySha256"]=new string('0',64),"foreign_definition_plan");
            Bad(x=>x["sourceDisplayBindingKey"]=city.Key,"city_active_key");
            Bad(x=>x["sourceDisplayBindingKey"]="unknown","unknown_active_key");
            Bad(x=>x.Remove("sourceDisplayBindingKey"),"missing_active_key");
            Bad(x=>x["bindings"]=null,"null_rows");
            Bad(x=>x["bindings"]!.AsArray().RemoveAt(1),"missing_city_row");
            Bad(x=>x["bindings"]!.AsArray().Add(Row(x).DeepClone()),"extra_row");
            Bad(x=>x["bindings"]!.AsArray()[0]=null,"null_row");
            Bad(x=>Row(x,1)["key"]=west.Key,"duplicate_key");
            Bad(x=>Row(x,1)["mobileMapId"]=8,"duplicate_mobile_map");
            Bad(x=>Row(x,1)["sourceGsMapId"]=105,"duplicate_source_map");
            Bad(x=>Row(x)["sourceGsMapId"]=100,"crossed_source_map");
            Bad(x=>Row(x)["mobileMapId"]=105,"no_gs_to_mobile_cast");
            Bad(x=>Row(x)["resourceMapId"]=10025,"wrong_resource_identity");
            Bad(x=>Row(x)["sourceDefinitionIdentitySha256"]=city.SourceDefinition.IdentitySha256,"crossed_source_definition");
            Bad(x=>Row(x)["sourceDefinitionIdentitySha256"]=inventory.IdentitySha256,"inventory_digest_not_definition_digest");
            Bad(x=>Row(x)["projectionIdentitySha256"]=new string('0',64),"projection_sha_tampered");
            Bad(x=>Row(x)["projectionPolicyId"]="NEW-other-affine","projection_policy_tampered");
            Bad(x=>Row(x)["projectionState"]="Unknown","active_projection_unknown");
            Bad(x=>Row(x)["admission"]="IdentityOnly","active_identity_only");
            Bad(x=>Row(x,1)["admission"]="ValidatedDisplayPlan","city_admission_escalation");
            Bad(x=>Row(x,1)["projectionState"]="ApprovedNewPolicy","city_projection_escalation");
            Bad(x=>Row(x,1)["projectionPolicyId"]=projection.PolicyId,"city_cannot_borrow_west_policy");
            Bad(x=>Row(x,1)["projectionIdentitySha256"]=projection.IdentitySha256,"city_cannot_borrow_west_projection");
            Bad(x=>Row(x,1).Remove("projectionState"),"city_requires_explicit_unknown");
            Bad(x=>Row(x)["affineScaleX"]=0.32,"no_arbitrary_affine");
            Bad(x=>Row(x)["resourcePath"]="res://arbitrary","no_arbitrary_resource_path");
            Bad(x=>Row(x)["worldsetSelected"]=true,"no_worldset_override");
            Bad(x=>x["enableAllMaps"]=true,"no_global_activation_switch");
            foreach(string key in new[]{"","UPPER","space key","../path","中文",new string('a',81)})Bad(x=>Row(x)["key"]=key,"bad_key:"+key);
            foreach(var definition in definitions.Maps.Where(m=>m.SourceGsMapId is not(100 or 105)))
                Bad(x=>Row(x)["sourceGsMapId"]=definition.SourceGsMapId,"unbound_gs:"+definition.SourceGsMapId);
            void Raw(string text,string label)=>Reject<InvalidDataException>(()=>SourceRuntimeMapBindingCompiler.Compile(Encoding.UTF8.GetBytes(text),definitions),label);
            string original=Encoding.UTF8.GetString(config);
            Raw(original.Replace("\"version\": 1","\"version\": 1, \"Version\": 1"),"duplicate_root_case_insensitive");
            Raw(original.Replace("\"mobileMapId\": 8","\"mobileMapId\": 8, \"MobileMapId\": 8"),"duplicate_nested_case_insensitive");
            Raw(original.Replace("\"mobileMapId\": 8","\"mobileMapId\": \"8\""),"numeric_string_rejected");
            Raw(original.Replace("\"mobileMapId\": 8","\"mobileMapId\": -1"),"negative_mobile_rejected");
            Raw(original+"{}","trailing_document");Raw("null","null_document");Raw("[]","wrong_root");Raw("{","incomplete_document");
            Raw(new string(' ',SourceRuntimeMapBindingCompiler.MaximumConfigurationBytes+1),"configuration_budget");Raw("","empty_configuration");
            var reference=new SourceRuntimeMapBindingReference(configPath,Sha(config),input);
            Check(SourceRuntimeMapBindingLoader.Load(2,reference).IdentitySha256==plan.IdentitySha256,"actual_launch_loader");
            foreach(int? schema in new int?[]{null,0,1,3})Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(schema,reference),"unsupported_launch_schema:"+schema);
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,null),"missing_launch_binding_no_fallback");
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{ConfigurationPath="relative.json"}),"relative_binding_path");
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{DefinitionInputsRoot="relative"}),"relative_definition_root");
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{ConfigurationSha256=new string('0',64)}),"binding_file_pin");
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{ConfigurationSha256=Sha(config).ToUpperInvariant()}),"noncanonical_binding_sha");
            string changedPath=Path.Combine(scratch,"changed-binding.json");File.WriteAllBytes(changedPath,whitespace);
            Reject<InvalidDataException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{ConfigurationPath=changedPath}),"changed_config_rejected_before_use");
            Check(SourceRuntimeMapBindingLoader.Load(2,reference with{ConfigurationPath=changedPath,ConfigurationSha256=Sha(whitespace)}).IdentitySha256!=plan.IdentitySha256,"explicit_repin_still_changes_local_identity");
            string badRoot=Path.Combine(scratch,"tampered-witnesses");Directory.CreateDirectory(Path.Combine(badRoot,"raw"));
            foreach(string path in new[]{"raw/maps__map_list.ini","raw/servercfg.ini","raw/maps__worldset_1.ini","effective-map-catalog.json"})File.Copy(Path.Combine(input,path),Path.Combine(badRoot,path),overwrite:true);
            string changedInput=Path.Combine(badRoot,"raw","maps__map_list.ini");byte[] changed=File.ReadAllBytes(changedInput);changed[0]^=1;File.WriteAllBytes(changedInput,changed);
            Reject<SourceMapDefinitionException>(()=>SourceRuntimeMapBindingLoader.Load(2,reference with{DefinitionInputsRoot=badRoot}),"original_witness_tamper");
            var result=new {status="passed",checks,rejections,rejectionNames,sourceGsDefinitions=definitions.Maps.Count,sourceStems=definitions.StemGroups.Count,serverCandidates=definitions.ServerSelectedCandidateCount,
                newRuntimeBindingRows=plan.Bindings.Count,sourceDisplayBindingMobileMapId=west.MobileMapId,cityAdmission=city.Admission.ToString(),sourcePlanSha256=definitions.IdentitySha256,bindingConfigurationSha256=plan.ConfigurationSha256,
                bindingPlanSha256=plan.IdentitySha256,projectionSha256=projection.IdentitySha256,runtimeActivation=false,originalCoverage="Unknown",realHostRegression="Not run by this standalone compiler test"};
            string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(args[3],json+Environment.NewLine);
            Console.WriteLine(JsonSerializer.Serialize(new{result.status,checks,rejections,result.newRuntimeBindingRows,result.bindingPlanSha256}));return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
