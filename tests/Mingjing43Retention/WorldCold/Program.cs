using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length<5||args[2] is not("standard" or "field" or "endurance"))throw new ArgumentException("root maps exact-mode actual-save fresh-output optional-SAME-MODE-historical-saves");
string mode=args[2],root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[3]),output=Path.GetFullPath(args[4]);
int expectedVersion=mode=="standard"?48:mode=="field"?49:50;
void Preflight(string folder,bool requireMingjing)
{
 var bytes=File.ReadAllBytes(Path.Combine(folder,"business-world.json"));var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)??throw new InvalidDataException("fixture_null_state");
 bool exact=mode=="standard"?MobileBladeRootCombatPolicy.SingleWorldEnabled(state):mode=="field"?MobileBladeRootCombatPolicy.FieldWorldEnabled(state):MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state);
 var world=state.MobileTumoWorld??throw new InvalidDataException("fixture_actual_world_marker_required");
 if(!exact||world.Version!=expectedVersion)throw new InvalidDataException("fixture_actual_save_mode_mismatch_before_constructor");
 var casts=state.MobileTumoCasts?.Values.SelectMany(o=>o.Casts).Where(c=>c.SourceSkillId==2367).ToArray()??[];
 if(requireMingjing&&!casts.Any(c=>c.Status=="resolved"&&c.RootImpact is not null))throw new InvalidDataException("fixture_real_resolved_2367_receipt_required_hit_or_miss");
 foreach(var c in casts)
 {
  var a=c.MingjingSnapshot?.Attributes??throw new InvalidDataException("fixture_real_Mingjing_witness_required");
  if(a.WorldPolicy!=world.Policy||a.WorldHash!=world.Sha256)throw new InvalidDataException("fixture_actual_world_witness_mismatch");
  if(c.ConfigurationDigest!=(mode=="endurance"?MobileMingjingRootContract.EnduranceSha256:MobileMingjingRootContract.Sha256))throw new InvalidDataException("fixture_actual_definition_world_mismatch");
  if(mode=="standard"?c.TargetUid is not null:c.TargetUid is null)throw new InvalidDataException("fixture_actual_target_nullable_mode_mismatch");
  if(mode=="endurance"?c.TargetHealth!=MobileBladeRootEnduranceContract.TargetHealth:c.TargetHealth is not null)throw new InvalidDataException("fixture_actual_target_health_mode_mismatch");
  if(c.RootImpact is{} impact&&(impact.TargetUid!=(c.TargetUid??28732u)||impact.TargetCreation!=c.TargetCreation||impact.MaximumHp!=(mode=="endurance"?1440:144)))throw new InvalidDataException("fixture_actual_impact_owner_mode_mismatch");
 }
}
Preflight(source,true);
foreach(string historical in args.Skip(5))Preflight(Path.GetFullPath(historical),false);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
JsonObject Owner(JsonNode n)=>n["MobileTumoCasts"]!.AsObject().Select(x=>x.Value!.AsObject()).First(x=>x["Casts"]!.AsArray().Any(c=>c!["SourceSkillId"]?.GetValue<int>()==2367));
JsonObject Cast(JsonNode n,int gs=2367)=>Owner(n)["Casts"]!.AsArray().First(c=>c!["SourceSkillId"]!.GetValue<int>()==gs&&c["Status"]!.GetValue<string>()=="resolved")!.AsObject();
JsonObject Physical(JsonNode n)=>Cast(n)["MingjingSnapshot"]!["Staff"]!.AsObject();
JsonObject Trace(JsonNode n)=>Cast(n)["RootImpact"]!["Trace"]!.AsObject();
void Increment(JsonObject n,string property)=>n[property]=n[property]!.GetValue<long>()+1;
JsonObject Witness(JsonNode n)=>Cast(n)["MingjingSnapshot"]!["Attributes"]!.AsObject();
var cases=new(string Name,string Prefix,Action<JsonNode>? Mutate)[]{
 ("unchanged","",null),
 ("policy","mingjing_first_receipt_policy",n=>Owner(n)["MingjingPolicyId"]="forged"),
 ("hash","mingjing_first_receipt_policy",n=>Owner(n)["MingjingPolicySha256"]=new string('0',64)),
 ("first-sequence","mingjing_first_receipt_policy",n=>Increment(Owner(n),"MingjingPolicyFirstSequence")),
 ("removed-marker","mingjing_first_receipt_policy",n=>{Owner(n).Remove("MingjingPolicyId");Owner(n).Remove("MingjingPolicySha256");Owner(n).Remove("MingjingPolicyFirstSequence");}),
 ("GS-child-not-root","mingjing_receipt_identity",n=>Cast(n)["SourceSkillId"]=2372),
 ("Unity-alias","mingjing_receipt_identity",n=>Cast(n)["DisplaySkillId"]=11806),
 ("mana-cost","blade_action_cast_definition",n=>Cast(n)["ManaCost"]=3),
 ("mana-refund","mobile_tumo_cast_receipt",n=>Increment(Cast(n),"MpAfter")),
 ("wrong-weapon","luohan_cast_requirement",n=>Cast(n)["Requirement"]!["WeaponType"]=1006),
 ("snapshot-removed","mingjing_explicit_attribute_snapshot_required",n=>Cast(n).Remove("MingjingSnapshot")),
 ("attribute-null","mingjing_explicit_attribute_snapshot_required",n=>Witness(n)["Strength"]=null),
 ("attribute-omitted","JSON deserialization for type 'Jianxia2.BusinessHost.MingjingAttributeWitness' was missing required properties, including the following: RootBone",n=>Witness(n).Remove("RootBone")),
 ("attribute-changed","mingjing_explicit_attribute_snapshot_required",n=>Increment(Witness(n),"Observe")),
 ("attribute-policy","mingjing_explicit_attribute_snapshot_required",n=>Witness(n)["PolicyHash"]="bad"),
 ("foreign-generation","mingjing_historical_attribute_producer_changed",n=>Increment(Witness(n),"Generation")),
 ("foreign-world","mingjing_historical_attribute_producer_changed",n=>Witness(n)["WorldPolicy"]="forged"),
 ("future-actor-revision","mingjing_historical_attribute_producer_changed",n=>Witness(n)["ActorRevision"]=999999),
 ("future-player-revision","mingjing_historical_attribute_producer_changed",n=>Witness(n)["PlayerRevision"]=999999),
 ("future-owner-revision","mingjing_explicit_attribute_snapshot_required",n=>Witness(n)["WeaponOwnerRevision"]=999999),
 ("source-instance-stick","mingjing_real_staff_finite_domain",n=>Physical(n)["SourceInstanceId"]=8),
 ("source-detail-spear","mingjing_real_staff_finite_domain",n=>Physical(n)["Detail"]=6),
 ("packed-source","mingjing_real_staff_source_item",n=>Increment(Physical(n),"PhysicalPacked")),
 ("seed-source","mingjing_real_staff_source_item",n=>Increment(Physical(n),"ItemSeed")),
 ("external-endpoint","blade_root_impact_arithmetic",n=>Increment(Trace(n)["MagicAttack"]!.AsObject(),"ExternalSeedAfter")),
 ("probability-endpoint","blade_root_impact_arithmetic",n=>Increment(Trace(n),"SeedAfter")),
 ("external-draw-count","blade_root_impact_arithmetic",n=>Increment(Trace(n)["MagicAttack"]!.AsObject(),"ExternalDrawCount")),
 ("damage","blade_root_impact_arithmetic",n=>Increment(Trace(n),"Damage")),
 ("invented-child-impact","blade_single_impact_plan",n=>Cast(n)["FollowupImpact"]=Cast(n)["RootImpact"]!.DeepClone()),
 ("zero-cooldown","blade_root_cooldown_receipt",n=>Cast(n)["Cooldown"]!["DurationMs"]=0),
 ("unknown-new-field","The JSON property 'ForgedField' could not be mapped to any .NET member contained in type 'Jianxia2.BusinessHost.StoredMobileTumoCasts'.",n=>Owner(n)["ForgedField"]=1)
};
var results=new List<object>();int passedCount=0;
BusinessServer Open(string folder)
{
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",mode=="standard"?"--mobile-blade-root-combat":mode=="field"?"--mobile-blade-root-field":"--mobile-blade-root-endurance","true"])!;
 return new(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));
}
if(cases[0].Mutate is not null||cases.Any(c=>c.Mutate is not null&&string.IsNullOrEmpty(c.Prefix)))throw new InvalidDataException("fixture_named_errors_and_control_first_required");
var more=new List<(string Name,string Prefix,Action<JsonNode>? Mutate)>(cases)
{
 ("known-other-world-witness","mingjing_historical_attribute_producer_changed",n=>{Witness(n)["WorldPolicy"]=mode=="standard"?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode;Witness(n)["WorldHash"]=mode=="standard"?MobileBladeRootCombatPolicy.FieldHash:MobileBladeRootCombatPolicy.Hash;}),
 ("known-other-digest","blade_action_cast_definition",n=>Cast(n)["ConfigurationDigest"]=mode=="endurance"?MobileMingjingRootContract.Sha256:MobileMingjingRootContract.EnduranceSha256),
 ("wrong-target-nullability","blade_root_accepted_target_uid",n=>{if(mode=="standard")Cast(n)["TargetUid"]=28732;else Cast(n).Remove("TargetUid");}),
 ("fake-target","blade_root_accepted_target_uid",n=>Cast(n)["TargetUid"]=999999),
 ("wrong-target-health","blade_root_accepted_target_health",n=>{if(mode=="endurance")Cast(n).Remove("TargetHealth");else Cast(n)["TargetHealth"]=JsonSerializer.SerializeToNode(MobileBladeRootEnduranceContract.TargetHealth);}),
 ("impact-creation","blade_root_impact_identity",n=>Increment(Cast(n)["RootImpact"]!.AsObject(),"TargetCreation")),
 ("impact-maximum","blade_root_impact_identity",n=>Increment(Cast(n)["RootImpact"]!.AsObject(),"MaximumHp")),
 ("impact-target","blade_root_impact_identity",n=>Cast(n)["RootImpact"]!["TargetUid"]=999999)
};
foreach(var c in more)
{
 string folder=Path.Combine(output,c.Name);Directory.CreateDirectory(folder);
 foreach(string f in Directory.GetFiles(source,"*.json"))File.Copy(f,Path.Combine(folder,Path.GetFileName(f)));
 string file=Path.Combine(folder,"business-world.json");
 if(c.Mutate is not null){var n=JsonNode.Parse(original)!;var beforeMutation=n.DeepClone();c.Mutate(n);if(JsonNode.DeepEquals(n,beforeMutation))throw new InvalidDataException("fixture_mutation_semantic_noop_"+c.Name);File.WriteAllText(file,n.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(file),markerBefore=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));bool accepted=false;string code="";
 try{var h=Open(folder);accepted=true;
 if(c.Mutate is null&&JsonSerializer.Serialize(h.Store.State,BusinessStore.Json)!=JsonSerializer.Serialize(JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json),BusinessStore.Json))throw new Exception("fixture_control_semantic_change");
 h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(file))&&markerBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool exactError=code==c.Prefix;
 bool passed=unchanged&&(c.Mutate is null?accepted:!accepted&&exactError);
 results.Add(new{test=c.Name,passed,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});
 Console.WriteLine($"{(passed?"PASS":"FAIL")} real Host cold {c.Name} accepted={accepted} code={code} unchanged={unchanged}");if(!passed)throw new Exception(c.Name);passedCount++;
}
for(int i=5;i<args.Length;i++)
{
 string old=Path.GetFullPath(args[i]);byte[] a=File.ReadAllBytes(Path.Combine(old,"business-world.json")),b=File.ReadAllBytes(Path.Combine(old,"mobile-bootstrap-save.json"));
 string copy=Path.Combine(output,"historical-"+(i-5));Directory.CreateDirectory(copy);
 foreach(string file in Directory.GetFiles(old,"*.json"))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
 var host=Open(copy);string decoded=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);var expected=JsonSerializer.Serialize(JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json),BusinessStore.Json);
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();bool same=decoded==expected&&a.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json")))&&a.SequenceEqual(File.ReadAllBytes(Path.Combine(old,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(old,"mobile-bootstrap-save.json")));
 if(!same)throw new Exception("historical save changed");Console.WriteLine("PASS historical cold semantic and byte exact "+i);passedCount++;results.Add(new{test="historical"+i,passed=true,unchanged=true});
}
// Additional historical inputs are genuine read-only TCP saves, not manually
// composed old histories. Copy only real typed witnesses into private negative
// copies and require the actual new Host constructor to reject unchanged files.
var mingjingSnapshot=Cast(JsonNode.Parse(original)!)["MingjingSnapshot"]!.DeepClone();
void ForeignCold(string label,string baseSave,Action<JsonNode> mutate,string expectedPrefix)
{
 string folder=Path.Combine(output,"foreign-"+label);Directory.CreateDirectory(folder);
 var inputFiles=Directory.GetFiles(baseSave,"*.json").ToDictionary(f=>Path.GetFileName(f)!,f=>File.ReadAllBytes(f));
 foreach(var pair in inputFiles)File.WriteAllBytes(Path.Combine(folder,pair.Key!),pair.Value);
 string file=Path.Combine(folder,"business-world.json");var node=JsonNode.Parse(File.ReadAllBytes(file))!;var unchangedNode=node.DeepClone();mutate(node);if(JsonNode.DeepEquals(node,unchangedNode))throw new InvalidDataException("fixture_foreign_mutation_semantic_noop_"+label);File.WriteAllText(file,node.ToJsonString(new(){WriteIndented=true}));
 var before=File.ReadAllBytes(file);var mark=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));string code="";bool accepted=false;
 try{var h=Open(folder);accepted=true;h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(file))&&mark.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")))&&inputFiles.All(pair=>pair.Value.SequenceEqual(File.ReadAllBytes(Path.Combine(baseSave,pair.Key!))));
 bool passed=!accepted&&unchanged&&code==expectedPrefix;
 results.Add(new{test="foreign-"+label,passed,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});
 Console.WriteLine($"{(passed?"PASS":"FAIL")} actual Host foreign field {label} code={code} originalAndNegativeBytesUnchanged={unchanged}");
 if(!passed)throw new Exception("foreign_"+label);passedCount++;
}
IEnumerable<JsonObject> AllCasts(JsonNode n)=>n["MobileTumoCasts"]!.AsObject().SelectMany(o=>o.Value!["Casts"]!.AsArray()).Select(v=>v!.AsObject());
var coveredForeign=new HashSet<string>();
for(int i=5;i<args.Length;i++)
{
 string old=Path.GetFullPath(args[i]);var node=JsonNode.Parse(File.ReadAllBytes(Path.Combine(old,"business-world.json")))!;
 foreach(int gs in new[]{2336,2337,2376,107})if(AllCasts(node).Any(c=>c["SourceSkillId"]!.GetValue<int>()==gs)&&coveredForeign.Add("into-old-"+gs))
  ForeignCold("mingjing-into-old-"+gs,old,n=>AllCasts(n).First(c=>c["SourceSkillId"]!.GetValue<int>()==gs)["MingjingSnapshot"]=mingjingSnapshot.DeepClone(),"mingjing_snapshot_for_other_root");
 foreach(var (field,prefix) in new[]{("BawangSnapshot","bawang_snapshot_for_other_root"),("GunsaoSnapshot","gunsao_snapshot_for_other_root"),("QiongtuSnapshot","qiongtu_snapshot_for_other_root"),("JingangSnapshot","jingang_fields_for_other_root"),("MeihuaSnapshot","meihua_snapshot_for_other_root"),("JingangCleanup","jingang_fields_for_other_root"),("AggregatedQiExtension","aggregated_qi_extension_stamp_forbidden")})
 {
  var foreign=AllCasts(node).Select(c=>c[field]).FirstOrDefault(v=>v is not null);if(foreign is null||!coveredForeign.Add("into-mingjing-"+field))continue;
  var witness=foreign.DeepClone();ForeignCold(field+"-into-mingjing",source,n=>Cast(n)[field]=witness.DeepClone(),prefix);
 }
}
// Historical coverage is reported only for real supplied SAME-MODE saves.
// Standard/Field are not required to manufacture50-only Qi/Qiongtu histories.
if(args.Length>5&&!coveredForeign.Contains("into-old-2337"))throw new InvalidDataException("missing_actual_same_mode_Gunsao_history");

if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("source changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,mode,worldVersion=expectedVersion,checks=passedCount,originalUnchanged=true,foreignCovered=coveredForeign.OrderBy(x=>x).ToArray(),transport="real Host constructors over private copied actual TCP save, no source GS executable",results},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"FINALPASS MINGJING_WORLD_COLD {mode} {passedCount}");
