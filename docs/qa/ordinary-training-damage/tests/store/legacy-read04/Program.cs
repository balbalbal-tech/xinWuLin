using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
// Read only: runtime supplies a complete private copy of a lawful old-DLL ordinary terminal.
if(args.Length!=3)throw new ArgumentException("repo complete-private-aggregate expected-final-sequence");
var config=Path.Combine(Path.GetFullPath(args[0]),"config/new-configured-world");var root=Path.GetFullPath(args[1]);long seq=long.Parse(args[2]);
Dictionary<string,string> Files()=>Directory.GetFiles(root).Where(p=>!p.EndsWith(".lease",StringComparison.Ordinal)).ToDictionary(p=>Path.GetFileName(p)!,p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant())!;
var before=Files();var checks=new List<string>();void Check(bool b,string label){if(!b)throw new Exception(label);checks.Add(label);}
using var marker=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,FreshCombatQuestStore.MarkerName)));var m=marker.RootElement;
int schema=m.GetProperty("schemaVersion").GetInt32();Check(schema is 12 or 13&&m.GetProperty("profile").GetString()==(schema==12?FreshCombatQuestStore.OrdinaryPlayerLifeProfile:FreshCombatQuestStore.TrainingEquipmentProfile),"actual complete source is original schema12 or13");
var career=m.GetProperty("ordinaryCreatedCareer").GetInt32();var creation=m.TryGetProperty("ordinaryCreatedName",out var name)?OrdinaryGenericFreshCreationPolicy.CreateNamed(name.GetString()!,career):OrdinaryGenericFreshCreationPolicy.Create(career);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
using(var s=schema==12?FreshCombatQuestStore.OpenOrdinaryGeneric(root,policy,registry,startup.GuideBinding!.Deployment,creation):FreshCombatQuestStore.OpenTrainingEquipmentGeneric(root,policy,registry,startup.GuideBinding!.Deployment,creation))
{
 var state=s.Read();Check(state.StoreRevision==seq&&!s.IsTrainingDamageProfile&&(schema==12?state.Equipment is null:state.Equipment is{Equipped:true}&&state.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1),"old-DLL full terminal recovered without migration");
 Check(state.PlayerLife!.Hp==100&&(schema==12?state.TotalExperience==70&&state.SpentExperience==10&&state.AvailableExperience==60&&state.DerivedLevel==2:state.TotalExperience==0&&state.SpentExperience==0&&state.DerivedLevel==1),"actual E5 or equipped B7 life and XP ledger unchanged");
 using var c=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,$"commit-{seq:0000000000000000}.json")));
 var old=File.ReadAllBytes(Path.Combine(root,c.RootElement.GetProperty("aggregateFile").GetString()!));Check(s.ReadCommittedBytes().SequenceEqual(old),"old-DLL terminal root exact bytes preserved");s.VerifyHistoryBytes();Check(true,"all historical root/map payload bytes verified");
}
var after=Files();Check(before.Count==after.Count&&before.All(x=>after.GetValueOrDefault(x.Key)==x.Value),"complete old-DLL directory all file hashes unchanged; zero new root commits");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,expectedSequence=seq,filesVerified=after.Count,scope="read-only complete original old-DLL history recovered with candidate Store; no migration or gameplay"},new JsonSerializerOptions{WriteIndented=true}));
