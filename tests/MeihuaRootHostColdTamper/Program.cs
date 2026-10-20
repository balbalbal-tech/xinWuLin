using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

if(args.Length!=4)throw new ArgumentException("source-root maps actual-Meihua-save fresh-tamper-output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
const string Definition="gs2374-mobile11063-l1-root-primary-v1";
if(Directory.Exists(output))throw new IOException("fresh tamper output required");
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
var old=JsonNode.Parse(original)!;bool endurance=old["MobileTumoWorld"]!["Version"]!.GetValue<int>()==50;
JsonObject Owner(JsonNode doc)=>doc["MobileTumoCasts"]!.AsObject().Select(k=>k.Value!.AsObject()).First(o=>o["Casts"]!.AsArray().Any(c=>c!["DefinitionId"]?.GetValue<string>()==Definition&&c["RootImpact"] is not null));
JsonObject Cast(JsonNode doc)=>Owner(doc)["Casts"]!.AsArray().First(c=>c!["DefinitionId"]?.GetValue<string>()==Definition&&c["RootImpact"] is not null)!.AsObject();
JsonObject Blade(JsonNode doc,int gs)=>Owner(doc)["Casts"]!.AsArray().First(c=>c!["SourceSkillId"]!.GetValue<int>()==gs)!.AsObject();
JsonObject Snapshot(JsonNode doc)=>Cast(doc)["MeihuaSnapshot"]!.AsObject();
JsonObject Attributes(JsonNode doc)=>Snapshot(doc)["Attributes"]!.AsObject();
// Require actual completed Meihua history before producing any copies. This
// runner cannot manufacture the missing positive fixture or authorize its root.
_ = Attributes(old)["RootBone"]!.GetValue<int>();
_ = Blade(old,2458)["AggregatedQi"]!.AsObject();
_ = Blade(old,1056)["LieyangTwo"]!.AsObject();
Directory.CreateDirectory(output);
var cases=new (string Name,string[] Codes,Action<JsonNode>? Mutate)[]{
 ("unchanged",[],null),
 ("yangyan-foreign-meihua-snapshot",["meihua_snapshot_for_other_root"],n=>Blade(n,2458)["MeihuaSnapshot"]=Snapshot(n).DeepClone()),
 ("lieyang-foreign-meihua-snapshot",["meihua_snapshot_for_other_root"],n=>Blade(n,1056)["MeihuaSnapshot"]=Snapshot(n).DeepClone()),
 ("meihua-foreign-lieyang-plan",["lieyang_plan_forbidden"],n=>Cast(n)["LieyangTwo"]=Blade(n,1056)["LieyangTwo"]!.DeepClone()),
 ("meihua-foreign-qi-stamp",["aggregated_qi_stamp_forbidden"],n=>Cast(n)["AggregatedQi"]=Blade(n,2458)["AggregatedQi"]!.DeepClone()),
 ("value-policy-id",["meihua_value_receipt_policy"],n=>Owner(n)["MeihuaValuePolicyId"]="original-birth"),
 ("value-policy-hash",["meihua_value_receipt_policy"],n=>Owner(n)["MeihuaValuePolicySha256"]=new string('0',64)),
 ("value-first-sequence",["meihua_value_receipt_policy"],n=>Owner(n)["MeihuaValuePolicyFirstSequence"]=Owner(n)["MeihuaValuePolicyFirstSequence"]!.GetValue<long>()+1),
 ("missing-snapshot",["meihua_snapshot_required"],n=>Cast(n).Remove("MeihuaSnapshot")),
 ("extra-old-magic-slot",["luohan_magic_snapshot_source"],n=>Cast(n)["MagicAttack"]=Snapshot(n)["Glove"]!.DeepClone()),
 ("source-child-2377",["blade_root_impact_identity"],n=>Cast(n)["RootImpact"]!["Trace"]!["SourceSkillId"]=2377),
 ("coherent-rootbone-value",["meihua_attribute_producer_replay"],n=>
 {
   // Tamper construction only: reconstruct a consistent projection using the
   // accepted revision view in an in-memory private copy. Never send this to TCP.
   var memory=JsonSerializer.Deserialize<OnlineState>(n.ToJsonString(),BusinessStore.Json)!;
   uint id=Owner(n)["Character"]!.GetValue<uint>();var cast=memory.MobileTumoCasts![id].Casts.First(c=>c.DefinitionId==Definition&&c.RootImpact is not null);
   var accepted=cast.MeihuaSnapshot!.Attributes;
   memory.Gameplay.Actors[id].Revision=accepted.ActorRevision;memory.AdventurePlayers[id].Revision=accepted.PlayerRevision;
   memory.MobileTumoWeapons![id]=memory.MobileTumoWeapons[id] with{Revision=accepted.WeaponOwnerRevision};
   var coherent=MeihuaRootCombatArithmetic.Capture(memory,id,accepted with{RootBone=11});
   Cast(n)["MeihuaSnapshot"]=JsonSerializer.SerializeToNode(coherent,BusinessStore.Json);
 }),
 ("producer-id",["meihua_attribute_producer_identity"],n=>Attributes(n)["ProducerId"]="original-birth"),
 ("producer-hash",["meihua_attribute_producer_identity"],n=>Attributes(n)["ProducerHash"]=new string('0',64)),
 ("witness-world",["meihua_attribute_live_owner_mismatch"],n=>Attributes(n)["WorldHash"]=new string('0',64)),
 ("witness-character",["meihua_attribute_live_owner_mismatch","meihua_glove_snapshot_identity"],n=>Attributes(n)["Character"]=Attributes(n)["Character"]!.GetValue<uint>()+1),
 ("witness-generation",["meihua_attribute_live_owner_mismatch"],n=>Attributes(n)["Generation"]=Attributes(n)["Generation"]!.GetValue<int>()+1),
 ("future-actor-revision",["meihua_attribute_live_owner_mismatch"],n=>Attributes(n)["ActorRevision"]=long.MaxValue),
 ("future-player-revision",["meihua_attribute_live_owner_mismatch"],n=>Attributes(n)["PlayerRevision"]=long.MaxValue),
 ("future-weapon-revision",["meihua_attribute_live_owner_mismatch","meihua_glove_snapshot_identity"],n=>Attributes(n)["WeaponOwnerRevision"]=long.MaxValue),
 ("null-rootbone",["meihua_attribute_unknown_root_bone"],n=>Attributes(n)["RootBone"]=null),
 ("changed-rootbone",["meihua_glove_snapshot_identity","meihua_attribute_producer_replay"],n=>Attributes(n)["RootBone"]=11),
 ("missing-rootbone",["JSON_REQUIRED_RootBone"],n=>Attributes(n).Remove("RootBone")),
 ("glove-source-instance",["meihua_glove_snapshot_identity"],n=>Snapshot(n)["Glove"]!["SourceInstanceId"]=1),
 ("glove-source-packed",["meihua_glove_source_rebuild"],n=>Snapshot(n)["Glove"]!["MagicPacked"]=0)
};
var results=new List<object>();
foreach(var c in cases)
{
 string folder=Path.Combine(output,c.Name);Directory.CreateDirectory(folder);
 foreach(string file in Directory.GetFiles(source,"*.json"))File.Copy(file,Path.Combine(folder,Path.GetFileName(file)));
 string filePath=Path.Combine(folder,"business-world.json");
 if(c.Mutate is not null){var doc=JsonNode.Parse(original)!;c.Mutate(doc);File.WriteAllText(filePath,doc.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(filePath),beforeMarker=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",endurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat","true"];
 var options=MobileBootstrapLaunch.Parse(cli)!;string code="";bool accepted=false;
 try{var host=new BusinessServer(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));accepted=true;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidDataException e){code=e.Message;}
 catch(NotSupportedException e){code=e.Message;}
 catch(JsonException e) when(c.Name=="missing-rootbone"&&e.Message.Contains("RootBone",StringComparison.Ordinal)){code="JSON_REQUIRED_RootBone";}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(filePath))&&beforeMarker.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool passed=unchanged&&(c.Mutate is null?accepted:!accepted&&c.Codes.Contains(code));
 results.Add(new{test=c.Name,passed,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});
 Console.WriteLine($"{(passed?"PASS":"FAIL")} actual Meihua Host cold {c.Name} accepted={accepted} code={code} unchanged={unchanged}");
 if(!passed)throw new InvalidOperationException("cold_tamper_failed:"+c.Name+":"+code);
}
if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("original_save_changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,count=cases.Length,originalUnchanged=true,scope="real BusinessServer constructors on private copies of actual TCP receipts; never tamper positive gameplay",results},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("MEIHUA_ACTUAL_COLD_TAMPER_PASS "+cases.Length);
