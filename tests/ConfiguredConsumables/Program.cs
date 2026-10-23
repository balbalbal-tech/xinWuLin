using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.SourceEvidence;
if(args.Length!=1)throw new ArgumentException("complete pinned GS root required");
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or JsonException){checks++;return;}throw new Exception("NOT REJECTED "+name);}
var sources=new Dictionary<string,byte[]>();foreach(string name in new[]{"cap","cloth","ring","shoe","usable","weapon"})sources.Add("settings/item/"+name+".txt",File.ReadAllBytes(Path.Combine(args[0],"settings","item",name+".txt")));
var manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
var source=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);
var row=source.RequireUnique(new(1,0,32));
var entry=new ConfiguredConsumableCatalog.Entry(ConfiguredConsumableCatalog.Profile,1,0,32,row.Origin.SourcePath,row.Origin.PhysicalLine,row.Origin.FileSha256,row.Origin.RawRowSha256,row.Cells);
byte[] Selection(params ConfiguredConsumableCatalog.Entry[] entries)=>JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,revision=1,authority="source-bound-new-test-capabilities-not-original-full-behavior",entries},new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase});
var selected=ConfiguredConsumableCatalog.ParseSelection(Selection(entry));var actual=ConfiguredConsumableCatalog.VerifySources(selected,manifest,sources).Single();
Check(actual is{Genre:1,Detail:0,Particular:32,Name:"九转回魂丹",HpPercent:100,ManaPercent:100,MaximumStack:9999,SourceCooldownFrames:5400,SourceEffectId:190,EquipmentSlot:0},"exact source mechanics retained without cooldown conversion");
var deployed=ConfiguredConsumableCatalog.Registry;
Check(deployed.Revision==3&&deployed.Definitions.Select(d=>d.Key).SequenceEqual(new[]{"1/0/32","1/0/422"}),"reviewed revision3 exact selection");
Check(ConfiguredConsumableCatalog.VerifySources(deployed,manifest,sources).Single(d=>d.Key=="1/0/32")==actual,"deployed entry independently source verified");
Check(CombatTestItemPolicy.Definition(1,0,32)==actual,"active definition comes from source profile");
Check(CombatTestService.KnownAction("grant-configured-consumable:1/0/32"),"typed deployed action admitted");
Check(!CombatTestService.KnownAction("grant-configured-consumable:1/0/33"),"undeployed source tuple still refused");
Check(ConfiguredConsumableCatalog.ParseSelection(Selection()).Definitions.Count==0,"empty deployment schema remains legal");
var guanyin=ConfiguredConsumableCatalog.VerifySources(deployed,manifest,sources).Single(d=>d.Key=="1/0/422");
Check(guanyin is{Name:"观音莲",HpPercent:66,ManaPercent:0,MaximumStack:999,SourceCooldownFrames:18,SourceEffectId:199,EquipmentSlot:0},"second exact source definition, no cooldown conversion");
Check(CombatTestItemPolicy.Definition(1,0,422)==guanyin&&CombatTestService.KnownAction("grant-configured-consumable:1/0/422"),"same generic production authority admits selected second item");
Check(CombatTestItemPins.Items.Single(d=>d.Key=="1/0/42").SourceEffectId==guanyin.SourceEffectId,"source-derived shared cooldown group199");
Reject(()=>ConfiguredConsumableCatalog.ParseSelection(Selection(entry,entry)),"duplicate tuple");
Reject(()=>ConfiguredConsumableCatalog.ParseSelection(Selection(entry with{Profile="static-base-weapon-v1"})),"not an equipment profile");
ConfiguredConsumableCatalog.Entry Cell(int column,string value){var cells=entry.SourceCells.ToArray();cells[column]=value;return entry with{SourceCells=cells};}
foreach(var changed in new[]{Cell(7,"state_life_per_per8f"),Cell(8,"101"),Cell(15,"1"),Cell(16,"0"),Cell(17,"0"),Cell(21,"extra"),Cell(23,"\\script\\anything.lua"),Cell(6,"10001"),Cell(28,"0"),Cell(12,"99")})
 Reject(()=>ConfiguredConsumableCatalog.ParseSelection(Selection(changed)),"unsupported source field");
var changedCells=entry.SourceCells.ToArray();changedCells[8]=changedCells[12]="99";
var forged=ConfiguredConsumableCatalog.ParseSelection(Selection(entry with{SourceCells=changedCells}));
Reject(()=>ConfiguredConsumableCatalog.VerifySources(forged,manifest,sources),"schema-valid fabricated effect still rejected by source");
Console.WriteLine($"PASS {checks} consumable source checks; no issuance/use/gameplay executed");
