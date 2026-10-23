using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceWorld;
if(args.Length!=6||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("original launch, extended launch, maps, navigation, exported fixed contract, expected fixture: all absolute paths");
// This file is only a test oracle. It never grants runtime admission or bypasses Startup.
byte[] expectedBytes;using(var input=File.OpenRead(args[5])){if(input.Length>65536)throw new InvalidDataException("fixture_budget");expectedBytes=new byte[checked((int)input.Length)];input.ReadExactly(expectedBytes);if(input.ReadByte()!=-1)throw new InvalidDataException("fixture_changed");}
using var expected=JsonDocument.Parse(expectedBytes);var fixture=expected.RootElement;
var fields=new[]{"sourceRecords","beforeReady","afterReady","addedRecords","addedSourceTemplate","addedDisplayNames","templates","descriptors","sourceKind"};
if(fixture.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("fixture_object");
var properties=fixture.EnumerateObject().Select(x=>x.Name).ToArray();if(properties.Length!=fields.Length||!properties.ToHashSet(StringComparer.Ordinal).SetEquals(fields))throw new InvalidDataException("fixture_fields");
int E(string key)=>fixture.GetProperty(key).GetInt32();
foreach(string k in fields.Where(x=>x!="addedSourceTemplate"&&x!="addedDisplayNames")){if(fixture.GetProperty(k).ValueKind!=JsonValueKind.Number||!fixture.GetProperty(k).TryGetInt32(out int n)||n<0||n>1800)throw new InvalidDataException("fixture_integer");}
bool ValidName(JsonElement x)=>x.ValueKind==JsonValueKind.String&&x.GetString() is {Length:>0 and <=128} text&&!text.Any(char.IsControl);
if(!ValidName(fixture.GetProperty("addedSourceTemplate")))throw new InvalidDataException("fixture_name");var names=fixture.GetProperty("addedDisplayNames");
if(names.ValueKind!=JsonValueKind.Array||names.GetArrayLength()!=E("addedRecords")||!names.EnumerateArray().All(ValidName)||E("afterReady")!=E("beforeReady")+E("addedRecords")||E("afterReady")>E("sourceRecords")||E("descriptors")>E("templates"))throw new InvalidDataException("fixture_counts");
int checks=0;void Check(bool value,string code){if(!value)throw new InvalidDataException(code);checks++;}
var original=SourceWorldStartup.Load(args[0],args[2],args[3]);original.Revalidate(args[2],args[3]);
var selected=SourceWorldStartup.Load(args[1],args[2],args[3]);var again=selected.Revalidate(args[2],args[3]);
Check(selected.Identity==again.Identity&&selected.FixedPublicContract?.Identity==again.FixedPublicContract?.Identity,"revalidation");
var before=original.FixedPopulation??throw new Exception("original fixed required");var after=selected.FixedPopulation??throw new Exception("selected fixed required");
Check(before.SourceRecordCount==E("sourceRecords")&&after.SourceRecordCount==E("sourceRecords")&&before.ReadyCount==E("beforeReady")&&after.ReadyCount==E("afterReady"),"reviewed_fixture_counts");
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
Check(added.Length==E("addedRecords")&&added.All(e=>e.SourceTemplateKey==fixture.GetProperty("addedSourceTemplate").GetString())&&added.Select(e=>e.DisplayName).Order().SequenceEqual(fixture.GetProperty("addedDisplayNames").EnumerateArray().Select(e=>e.GetString()).Order()),"unexpected_new_selection");
byte[] bytes=File.ReadAllBytes(args[4]);var contract=SourceFixedWire.Decode<SourceFixedPublicContract>(bytes);SourceFixedWire.ValidatePublicContract(contract);
Check(contract.Identity==selected.FixedPublicContract.Identity&&contract.Templates.SequenceEqual(selected.FixedPublicContract.Templates),"contract_export");
Check(SourceFixedWire.Encode(contract).SequenceEqual(bytes),"codec_bytes_roundtrip");
Check(contract.Templates.Length==E("templates")&&contract.Templates.Select(t=>t.VisualDescriptorId).Distinct().Count()==E("descriptors"),"exact_expected_visual_counts");
Check(contract.Templates.All(t=>t.SourceKind==E("sourceKind")&&t.SourceHp is null&&t.SourceLevel is null),"source_unknown_attributes_changed");
Check(selected.ShopPreview is null,"unexpected_shop_grant");
using var oldOrigins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(args[0])!,"fixed-source-origins.json")));
using var newOrigins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(args[1])!,"fixed-source-origins.json")));
var sourceFields=new[]{"regionPath","recordIndex","sourceTemplateKey","originIdentitySha256","regionSha256","recordOffset","recordSha256","displayName","scriptRawHex"};
var oldRecords=oldOrigins.RootElement.GetProperty("records").EnumerateArray().ToArray();var newRecords=newOrigins.RootElement.GetProperty("records").EnumerateArray().ToArray();
Check(oldRecords.Length==E("sourceRecords")&&newRecords.Length==E("sourceRecords"),"origins_count");
foreach(var a in oldRecords){var b=newRecords.Single(v=>v.GetProperty("originIdentitySha256").GetString()==a.GetProperty("originIdentitySha256").GetString());Check(sourceFields.All(k=>a.GetProperty(k).GetRawText()==b.GetProperty(k).GetRawText()),"original_script_and_record_evidence_changed");}
Console.WriteLine(JsonSerializer.Serialize(new {checks,sourceRecords=after.SourceRecordCount,preallocationReady=after.ReadyCount,
 blocked=after.Entries.Count(e=>!e.ReadyForAllocation),blockers=after.Entries.Where(e=>!e.ReadyForAllocation).GroupBy(e=>e.Blocker).ToDictionary(g=>g.Key,g=>g.Count()),
 fixedTemplates=contract.Templates.Length,sharedDescriptors=contract.Templates.Select(t=>t.VisualDescriptorId).Distinct().Count(),
 originalSourceCoordinatesAndNamesUnchanged=true,originalScriptsAndRecordEvidenceUnchanged=true,newSelectionIsExplicitVisualAssignment=true, historicalGsForeignKeyVerified=false, transportGranted=false,bankOrPawnshopGranted=false,contractCodecRoundtrip=true,
 identity=contract.Identity,contractSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),
 sourceHpAndLevelRemainUnknown=true,teachingGranted=false,shopGranted=false,combatGranted=false,
 nativeRootsAllocated=false,listenerOpened=false,gameRun=false,deployed=false}));
