using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.SourceEvidence;

if(args.Length!=1)throw new ArgumentException("Complete GS checkout root required; no game/server is started.");
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or JsonException){checks++;return;}throw new Exception("NOT REJECTED "+name);}
var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
var aliases=CombatTestEquipmentVisualAliases.Entries;
Check(aliases.Select(x=>x.PresentationType).Distinct().Count()==aliases.Count,"unique presentation registry");
var alias=aliases.Single(x=>x.Genre==0&&x.Detail==5&&x.Particular==27);
byte[] AliasJson()=>JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,authority="new-explicit-cosmetic-alias-no-item-admission",aliases},options);
byte[] Change(Action<JsonObject> change){var root=JsonNode.Parse(AliasJson())!.AsObject();change(root["aliases"]![0]!.AsObject());return JsonSerializer.SerializeToUtf8Bytes(root);}
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["evidenceMode"]="historical")),"cannot label alias as historical");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["reason"]="")),"explicit NEW reason required");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["presentationType"]=900005)),"ordinary mobile namespace forbidden");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["donorDetail"]=3)),"cross weapon class forbidden");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["donorHandType"]=0)),"unknown handheld rule forbidden");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["donorResource"]="../model")),"resource traversal forbidden");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["supportedBodies"]=new JsonArray())),"body scope required");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["sourceSha256"]=new string('Z',64))),"invalid source pin");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a.Remove("rawRowSha256"))),"missing source pin");
Reject(()=>CombatTestEquipmentVisualAliases.Parse(Change(a=>a["damage"]=999)),"no donor stats fields");
Reject(()=>CombatTestEquipmentVisualAliases.ValidateRegisteredTypes(new[]{alias.PresentationType}),"actual original registry collision refused");
var duplicate=JsonNode.Parse(AliasJson())!.AsObject();duplicate["aliases"]!.AsArray().Add(duplicate["aliases"]![0]!.DeepClone());
Reject(()=>CombatTestEquipmentVisualAliases.Parse(JsonSerializer.SerializeToUtf8Bytes(duplicate)),"duplicate identity refused");

var sources=new Dictionary<string,byte[]>();
foreach(string file in new[]{"cap","cloth","ring","shoe","usable","weapon"})sources.Add("settings/item/"+file+".txt",File.ReadAllBytes(Path.Combine(args[0],"settings","item",file+".txt")));
byte[] manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
var catalog=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);
var row=catalog.RequireUnique(new(alias.Genre,alias.Detail,alias.Particular));
var entry=new ConfiguredCombatTestItemCatalog.Entry(ConfiguredCombatTestItemCatalog.Profile,alias.Genre,alias.Detail,alias.Particular,row.Origin.SourcePath,row.Origin.PhysicalLine,row.Origin.FileSha256,row.Origin.RawRowSha256,row.Cells);
byte[] Selection(ConfiguredCombatTestItemCatalog.Entry selected)=>JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,revision=1,authority="source-bound-new-test-capabilities-not-original-full-behavior",entries=new[]{selected}},options);
var candidate=ConfiguredCombatTestItemCatalog.ParseSelection(Selection(entry));
var actual=ConfiguredCombatTestItemCatalog.VerifySources(candidate,manifest,sources).Single();
Check(actual.PhysicalMin==10&&actual.PhysicalMax==20&&actual.Weight==40,"real source values, not donor 18..36/50");
Check(candidate.AppearanceAlias(actual.Key)==alias,"explicit NEW metadata retained");
Check(candidate.Appearance(actual.Key).UnityItem==alias.PresentationType&&candidate.Appearance(actual.Key).Model==alias.DonorModel,"only presentation borrowed");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Selection(entry with{RawRowSha256=new string('0',64)})),"alias row pin mismatch");
Reject(()=>ConfiguredCombatTestItemCatalog.ParseSelection(Selection(entry with{PhysicalLine=67})),"alias physical line mismatch");
var forged=row.Cells.ToArray();forged[9]="999;999";
var forgedCandidate=ConfiguredCombatTestItemCatalog.ParseSelection(Selection(entry with{SourceCells=forged}));
Reject(()=>ConfiguredCombatTestItemCatalog.VerifySources(forgedCandidate,manifest,sources),"forged stats cannot bypass actual source verifier");
Check(ConfiguredCombatTestItemCatalog.Registry.Require(actual.Key)==actual,"explicit active selection is exact source definition");
Check(CombatTestItemPolicy.Definition(alias.Genre,alias.Detail,alias.Particular)==actual,"active selection reaches existing item capability");
// Both separately parsed and deployed registries use the same compatibility function.
var male=AdventureInitialPolicy.NewPlayer(1,DateTimeOffset.UnixEpoch,AdventureInitialPolicy.AppearanceId,"male");
var female=AdventureInitialPolicy.NewPlayer(2,DateTimeOffset.UnixEpoch,AdventureInitialPolicy.FemaleAppearanceId,"female");
Check(ConfiguredEquipmentBodyPolicy.Unavailable(male,actual,candidate) is null,"verified male model body1 allowed");
Check(ConfiguredEquipmentBodyPolicy.Unavailable(female,actual,candidate)==ConfiguredEquipmentBodyPolicy.Unsupported,"verified female body2 refused for body1 alias");
var wrongPair=AdventureInitialPolicy.NewPlayer(3,DateTimeOffset.UnixEpoch,AdventureInitialPolicy.FemaleAppearanceId,"male");
Check(ConfiguredEquipmentBodyPolicy.Unavailable(wrongPair,actual,candidate)==ConfiguredEquipmentBodyPolicy.Unsupported,"appearance gender mismatch refused");
var unknown=AdventureInitialPolicy.NewPlayer(4,DateTimeOffset.UnixEpoch,999999,"male");
Check(ConfiguredEquipmentBodyPolicy.Unavailable(unknown,actual,candidate)==ConfiguredEquipmentBodyPolicy.Unsupported,"unknown appearance refused");
var saved=JsonSerializer.Deserialize<StoredAdventurePlayer>(JsonSerializer.SerializeToUtf8Bytes(male))!;
ConfiguredEquipmentBodyPolicy.RequireCompatible(saved,actual,candidate);checks++;
saved.Gender="female";
Reject(()=>ConfiguredEquipmentBodyPolicy.RequireCompatible(saved,actual,candidate),"stored mismatched profile refused on revalidation");
Reject(()=>ConfiguredEquipmentBodyPolicy.RequireCompatible(female,actual,candidate),"stored unsupported body refused on revalidation");
foreach(var deployed in ConfiguredCombatTestItemCatalog.Registry.Definitions.Where(d=>ConfiguredCombatTestItemCatalog.Registry.AppearanceAlias(d.Key) is null))
 Check(ConfiguredEquipmentBodyPolicy.Unavailable(female,deployed) is null,"existing nonalias definition unchanged "+deployed.Key);
Console.WriteLine($"PASS {checks} alias metadata/source/configuration checks; no issuance or gameplay executed.");
