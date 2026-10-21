using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileBawangRootContract;
if(args.Length!=4)throw new ArgumentException("checkout maps actual-private107-TCP-save fresh-output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
var old=JsonNode.Parse(original)!;bool endurance=old["MobileTumoWorld"]!["Version"]!.GetValue<int>()==50, field=old["MobileTumoWorld"]!["Version"]!.GetValue<int>()==49;
string id=old["MobileTumoCasts"]!.AsObject().Single(p=>p.Value!["Casts"]!.AsArray().Any(c=>c!["DefinitionId"]!.GetValue<string>()==C.DefinitionId)).Key;
JsonObject Ledger(JsonNode n)=>n["MobileTumoCasts"]![id]!.AsObject();
JsonObject Cast(JsonNode n)=>Ledger(n)["Casts"]!.AsArray().First(c=>c!["DefinitionId"]!.GetValue<string>()==C.DefinitionId&&c["Status"]?.GetValue<string>()=="resolved"&&c["RootImpact"] is JsonObject)!.AsObject();
JsonObject Snapshot(JsonNode n)=>Cast(n)["BawangSnapshot"]!.AsObject();
JsonObject Attributes(JsonNode n)=>Snapshot(n)["Attributes"]!.AsObject();
var originalTrace=Cast(old)["RootImpact"]!["Trace"]!;string originalOutcome=originalTrace["Outcome"]!.GetValue<string>();int originalExternalDrawCount=originalTrace["PhysicalAttack"]!["ExternalDrawCount"]!.GetValue<int>();
var cases=new List<(string Name,Action<JsonNode>? Mutate)>{("unchanged",null),
("policy-id",n=>Ledger(n)["BawangPolicyId"]="lost31"),("policy-hash",n=>Ledger(n)["BawangPolicySha256"]=new string('0',64)),
("first-sequence",n=>Ledger(n)["BawangPolicyFirstSequence"]=999999),("value-id",n=>Ledger(n)["BawangValuePolicyId"]="original-birth"),
("value-hash",n=>Ledger(n)["BawangValuePolicySha256"]=new string('0',64)),("value-first-sequence",n=>Ledger(n)["BawangValuePolicyFirstSequence"]=999999),
("missing-marker",n=>Ledger(n).Remove("BawangPolicyId")),("missing-snapshot",n=>Cast(n).Remove("BawangSnapshot")),
("missing-glove",n=>Snapshot(n).Remove("Glove")),("missing-root-bone",n=>Attributes(n).Remove("RootBone")),
("unknown-root-bone",n=>Attributes(n)["RootBone"]=null),("changed-root-bone",n=>Attributes(n)["RootBone"]=11),
("foreign-producer",n=>Attributes(n)["ProducerId"]="NEW-root-L1-route0-finite-attributes-v1"),
("foreign-producer-hash",n=>Attributes(n)["ProducerHash"]=new string('0',64)),
("future-actor-revision",n=>Attributes(n)["ActorRevision"]=long.MaxValue),("future-player-revision",n=>Attributes(n)["PlayerRevision"]=long.MaxValue),
("future-weapon-owner",n=>Attributes(n)["WeaponOwnerRevision"]=long.MaxValue),("foreign-world",n=>Attributes(n)["WorldHash"]=new string('0',64)),
("other-valid-world-witness",n=>Attributes(n)["WorldHash"]=endurance?MobileBladeRootCombatPolicy.Hash:MobileBladeRootCombatPolicy.EnduranceHash),
("glove-source-instance",n=>Snapshot(n)["Glove"]!["SourceInstanceId"]=8),("glove-packed-attack",n=>Snapshot(n)["Glove"]!["PhysicalPacked"]=0),
("wrong-cost",n=>Cast(n)["ManaCost"]=3),("forged-definition-hash",n=>Cast(n)["ConfigurationDigest"]=new string('0',64)),
("other-valid-world-hash",n=>Cast(n)["ConfigurationDigest"]=endurance?C.Sha256:C.EnduranceSha256),
("private-v2-identity",n=>Cast(n)["DefinitionId"]="gs107-mobile11793-l1-root-primary-recovery-v2"),
("lost31-identity",n=>Cast(n)["DefinitionId"]="gs107-mobile11793-l1-root-primary-v1"),
("foreign-outer-physical",n=>Cast(n)["PhysicalAttack"]=Snapshot(n)["Glove"]!.DeepClone()),
("source-sub236-invented-followup",n=>Cast(n)["FollowupImpact"]=Cast(n)["RootImpact"]!.DeepClone()),
("raw-factor-tamper",n=>Cast(n)["RootImpact"]!["Trace"]!["RawFactor"]=99999),
("damage-tamper",n=>Cast(n)["RootImpact"]!["Trace"]!["Damage"]=99999),
("external-draw-tamper",n=>Cast(n)["RootImpact"]!["Trace"]!["PhysicalAttack"]!["ExternalDrawCount"]=checked(Cast(n)["RootImpact"]!["Trace"]!["PhysicalAttack"]!["ExternalDrawCount"]!.GetValue<int>()+1))};
Directory.CreateDirectory(output);var results=new List<object>();
foreach(var test in cases)
{
 string folder=Path.Combine(output,test.Name);Directory.CreateDirectory(folder);foreach(string f in Directory.GetFiles(source,"*.json"))File.Copy(f,Path.Combine(folder,Path.GetFileName(f)));
 string file=Path.Combine(folder,"business-world.json");if(test.Mutate is not null){var n=JsonNode.Parse(original)!;test.Mutate(n);if(JsonNode.DeepEquals(old,n))throw new InvalidOperationException("cold_mutation_semantically_unchanged:"+test.Name);File.WriteAllText(file,n.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(file),beforeMarker=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));bool accepted=false;string code="";
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",endurance?"--mobile-blade-root-endurance":field?"--mobile-blade-root-field":"--mobile-blade-root-combat","true"];
 try{var h=new BusinessServer(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:MobileBootstrapLaunch.Parse(cli)!));accepted=true;h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(Exception e)when(e is InvalidDataException or JsonException or NotSupportedException){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(file))&&beforeMarker.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool pass=unchanged&&(test.Mutate is null?accepted:!accepted&&code.Length>0);results.Add(new{test=test.Name,pass,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});Console.WriteLine($"{(pass?"PASS":"FAIL")} BAWANG_COLD {test.Name} accepted={accepted} unchanged={unchanged} code={code}");if(!pass)throw new Exception("cold test failed "+test.Name);
}
if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("original fixture changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,count=cases.Count,originalUnchanged=true,scope="actual Host constructors on private copies of actual TCP receipts; tamper never sent as positive gameplay",originalOutcome,originalPositive=originalOutcome=="hit",originalExternalDrawCount,everyMutationSemanticallyChanged=true,results},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("BAWANG_ACTUAL_COLD_PASS "+cases.Count);
