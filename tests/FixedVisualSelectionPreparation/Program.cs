using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceWorld;
if(args.Length!=5||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("original launch, two-source launch, maps, navigation, exported fixed contract: all absolute paths");
int checks=0;void Check(bool value,string code){if(!value)throw new InvalidDataException(code);checks++;}
var original=SourceWorldStartup.Load(args[0],args[2],args[3]);original.Revalidate(args[2],args[3]);
var selected=SourceWorldStartup.Load(args[1],args[2],args[3]);var again=selected.Revalidate(args[2],args[3]);
Check(selected.Identity==again.Identity&&selected.FixedPublicContract?.Identity==again.FixedPublicContract?.Identity,"revalidation");
var before=original.FixedPopulation??throw new Exception("original fixed required");var after=selected.FixedPopulation??throw new Exception("selected fixed required");
Check(before.SourceRecordCount==38&&after.SourceRecordCount==38&&before.ReadyCount==2&&after.ReadyCount==3,"reviewed_gs100_fixture_counts");
Check(selected.Identity.SourceInventorySha256==original.Identity.SourceInventorySha256,"source_inventory_changed");
Check(selected.FixedPublicContract!.Identity!=original.FixedPublicContract!.Identity,"selection_identity_not_changed");
Check(before.MissingRegions.SequenceEqual(after.MissingRegions),"source_region_coverage_changed");
foreach(var a in before.Entries)
{
 var b=after.Entries.Single(v=>v.RegionPath==a.RegionPath&&v.RecordIndex==a.RecordIndex);
 Check(a.SourceTemplateKey==b.SourceTemplateKey&&a.Plan?.OriginIdentitySha256==b.Plan?.OriginIdentitySha256&&a.Plan?.Native==b.Plan?.Native&&a.Plan?.DisplayName==b.Plan?.DisplayName,"original_record_changed");
 if(a.ReadyForAllocation)Check(b.ReadyForAllocation,"old_selection_lost");
}
var added=after.Entries.Where(v=>v.ReadyForAllocation&&!before.Entries.Single(a=>a.RegionPath==v.RegionPath&&a.RecordIndex==v.RecordIndex).ReadyForAllocation).ToArray();
Check(added.Length==1&&added[0].SourceTemplateKey=="江湖豪杰"&&added[0].DisplayName=="武师","unexpected_new_selection");
byte[] bytes=File.ReadAllBytes(args[4]);var contract=SourceFixedWire.Decode<SourceFixedPublicContract>(bytes);SourceFixedWire.ValidatePublicContract(contract);
Check(contract.Identity==selected.FixedPublicContract.Identity&&contract.Templates.SequenceEqual(selected.FixedPublicContract.Templates),"contract_export");
Check(SourceFixedWire.Encode(contract).SequenceEqual(bytes),"codec_bytes_roundtrip");
Check(contract.Templates.Length==2&&contract.Templates.Select(t=>t.VisualDescriptorId).Distinct().Count()==1,"two_sources_one_verified_body");
Check(contract.Templates.All(t=>t.SourceKind==6&&t.SourceHp is null&&t.SourceLevel is null),"source_unknown_attributes_changed");
Check(selected.ShopPreview is null,"unexpected_shop_grant");
Console.WriteLine(JsonSerializer.Serialize(new {checks,sourceRecords=after.SourceRecordCount,preallocationReady=after.ReadyCount,
 blocked=after.Entries.Count(e=>!e.ReadyForAllocation),blockers=after.Entries.Where(e=>!e.ReadyForAllocation).GroupBy(e=>e.Blocker).ToDictionary(g=>g.Key,g=>g.Count()),
 fixedTemplates=contract.Templates.Length,sharedDescriptors=contract.Templates.Select(t=>t.VisualDescriptorId).Distinct().Count(),
 originalSourceCoordinatesAndNamesUnchanged=true,newSelectionIsTemporaryPlaceholder=true,contractCodecRoundtrip=true,
 identity=contract.Identity,contractSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),
 sourceHpAndLevelRemainUnknown=true,teachingGranted=false,shopGranted=false,combatGranted=false,
 nativeRootsAllocated=false,listenerOpened=false,gameRun=false,deployed=false}));
