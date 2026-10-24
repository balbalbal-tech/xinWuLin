using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.SourceEvidence;
if(args.Length!=2)throw new ArgumentException("Usage: ItemConfiguration <repository-root> <verified-source-directory>");
string root=Path.GetFullPath(args[0]),sourceRoot=Path.GetFullPath(args[1]);
var configuration=SourceItemConfiguration.Current;
var petSummon=configuration.PetSummon; // Read-only typed metadata; never invokes a summon.
string resources=Path.Combine(root,"server-business/Online/CombatTestItems/Resources");var manifest=File.ReadAllBytes(Path.Combine(resources,"full-source-tables.json"));
using var full=JsonDocument.Parse(manifest);var sixSources=full.RootElement.GetProperty("tables").EnumerateArray().ToDictionary(t=>t.GetProperty("sourcePath").GetString()!,t=>File.ReadAllBytes(Path.Combine(sourceRoot,t.GetProperty("sourcePath").GetString()!)));
var six=GsFullItemCatalog.Load(manifest,GsFullItemCatalog.Hash(manifest),sixSources);
foreach(var row in six.Rows){var configured=configuration.RequireOrigin(row.Origin.SourcePath,row.Origin.PhysicalLine);if(configured.GetProperty("rawRowSha256").GetString()!=row.Origin.RawRowSha256||!configured.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).SequenceEqual(row.Cells))throw new InvalidDataException("existing_six_table_parser_disagrees");}
string policyRoot=Path.Combine(root,"server-business/Online/SourceItems/Resources");byte[] policy=File.ReadAllBytes(Path.Combine(policyRoot,"source-item-capabilities.json"));using var policyDoc=JsonDocument.Parse(policy);var grantSources=policyDoc.RootElement.GetProperty("sources").EnumerateArray().ToDictionary(t=>t.GetProperty("sourcePath").GetString()!,t=>File.ReadAllBytes(Path.Combine(sourceRoot,t.GetProperty("sourcePath").GetString()!)));
var existing=SourceItemCatalog.Load(policy,SourceItemCatalog.Digest(policy),grantSources);existing.BindFullConfiguration(configuration);
if(existing.FullConfiguration is null||existing.Grants.Count!=policyDoc.RootElement.GetProperty("grants").GetArrayLength())throw new InvalidDataException("existing_grant_policy_changed");
// Only parse configuration and source identity. No grant/equip/use operations are invoked.
Console.WriteLine(JsonSerializer.Serialize(new{status=configuration.Document.GetProperty("coverage").GetProperty("unavailableFiles").GetInt32()==0?"CONFIGURATION_SCHEMA_AND_EXISTING_PARSER_INTEGRITY_PASS_WITH_OPAQUE_SOURCES":"CONFIGURATION_SCHEMA_AND_EXISTING_PARSER_INTEGRITY_PASS_WITH_SOURCE_GAPS",coverage=configuration.Document.GetProperty("coverage"),existingSixTableRows=six.Rows.Count,existingSourceItemRows=existing.Rows.Count,existingSourceGrantDefinitions=existing.Grants.Count,configuredNumericDescriptorRows=configuration.NumericDescriptorRows,typedPetSummonRows=petSummon.Rows.Count,petSummonRuntime="unsupported-pet-summon-runtime",runtimeAdmissionChanged=false,issuancePlanChanged=false,functionalRegressionExecuted=false}));
