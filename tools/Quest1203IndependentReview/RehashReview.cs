using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using XinWuLin.NewQuest1201;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldCombat.Persistence;
var policy=PinnedPolicy.Load(File.ReadAllBytes(args[0]));var registry=VerifiedMonsterRegistry.Load(File.ReadAllBytes(args[1]));var original=Path.GetFullPath(args[2]);var root=Path.GetFullPath(args[3]);Directory.CreateDirectory(root);var results=new List<object>();int failures=0;
var cases=new Dictionary<string,Action<JsonNode>>{
["valid_rehash_control"]=a=>{},
["fake_GUID_bound_without_real1202_receipt"]=a=>{a["guideQuest"]!["prerequisiteReceiptSha256"]=new string('0',64);a["guideQuest"]!["rewardReceipt"]!["prerequisiteReceiptSha256"]=new string('0',64);},
["1202_ready_not_submitted"]=a=>{a["killQuest"]!["phase"]=2;a["killQuest"]!["rewardReceipt"]=null;},
["duplicate_explore_and_submit_event"]=a=>a["guideQuest"]!["rewardReceipt"]!["eventId"]=a["guideQuest"]!["explorationEvent"]!.DeepClone(),
["wrong651_reward"]=a=>a["guideQuest"]!["rewardReceipt"]!["experienceDelta"]=651,
["crossquest_source_hash"]=a=>a["guideQuest"]!["rewardReceipt"]!["sourceQuestSha256"]=FreshCombatQuestStore.Quest1202SourceSha256,
["portal_verifier_collision"]=a=>a["guideQuest"]!["rewardReceipt"]!["verifier"]!["role"]="Portal",
["wrong_verifier_rawhash_domain"]=a=>a["guideQuest"]!["rewardReceipt"]!["verifier"]!["binarySpawnRowSha256"]=new string('b',64),
["accept_before_real1202_submit"]=a=>a["guideQuest"]!["acceptedAtStoreRevision"]=1,
["explore_not_after_accept"]=a=>a["guideQuest"]!["exploredAtStoreRevision"]=a["guideQuest"]!["acceptedAtStoreRevision"]!.DeepClone(),
["submit_not_after_explore"]=a=>a["guideQuest"]!["rewardReceipt"]!["committedAtStoreRevision"]=a["guideQuest"]!["exploredAtStoreRevision"]!.DeepClone(),
["outside_original_verifier_3d_contact"]=a=>a["guideQuest"]!["rewardReceipt"]!["position"]!["y"]=2,
["verifier_generation_zero"]=a=>a["guideQuest"]!["rewardReceipt"]!["verifier"]!["generation"]=0};
foreach(var test in cases){string dest=Path.Combine(root,test.Key);Directory.CreateDirectory(dest);foreach(var path in Directory.GetFiles(original))File.Copy(path,Path.Combine(dest,Path.GetFileName(path)),true);string commit=Directory.GetFiles(dest,"commit-*.json").OrderBy(p=>p,StringComparer.Ordinal).Last();var c=JsonNode.Parse(File.ReadAllBytes(commit))!;var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(dest,c["aggregateFile"]!.GetValue<string>())))!;test.Value(a);
var receipt=a["guideQuest"]!["rewardReceipt"]!.Deserialize<Quest1203RewardReceipt>(new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;a["guideQuest"]!["rewardReceipt"]!["sha256"]=NewCombatPolicy.Hash(receipt with{Sha256=""});byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(a);string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(dest,"state-"+hash+".json"),bytes);c["aggregateFile"]="state-"+hash+".json";c["aggregateSha256"]=hash;File.WriteAllBytes(commit,JsonSerializer.SerializeToUtf8Bytes(c));bool rejected=false;string reason="";try{using var store=FreshCombatQuestStore.Open(dest,policy,registry);if(store.Read().TotalExperience!=920)throw new Exception("control wrongXP");}catch(InvalidDataException e){rejected=true;reason=e.Message;}bool passed=rejected!=(test.Key=="valid_rehash_control");if(!passed)failures++;results.Add(new{name=test.Key,passed,rejected,reason});}
Console.WriteLine(JsonSerializer.Serialize(new{status=failures==0?"PASS":"FAIL",passed=results.Count-failures,failed=failures,checks=results,outerAggregateAndCommitRehashed=true,innerGuideRewardReceiptRehashed=true,scope="Actual disk structural negative checks; not a claim of cryptographic protection against an attacker who controls all store files"},new JsonSerializerOptions{WriteIndented=true}));return failures==0?0:1;
