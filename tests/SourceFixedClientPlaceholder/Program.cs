using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

// Actual prepared GS records; transport UID/generation are explicitly synthetic.
// No socket, native allocation, Godot object, or game execution.
if(args.Length!=7)throw new ArgumentException("catalog evidence externalEvidenceSha publicContract wireRows clientDll assetProject");
int checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
void Reject(Action action,string why){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+why);}
string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] configBytes=File.ReadAllBytes(args[0]),evidenceBytes=File.ReadAllBytes(args[1]);
Check(Sha(evidenceBytes)==args[2],"external_evidence_pin");
var catalog=SourceVisualCatalog.LoadForFixedPopulation(configBytes,evidenceBytes,args[2]);
var contract=SourceFixedWire.Decode<SourceFixedPublicContract>(File.ReadAllBytes(args[3]));
var rows=JsonSerializer.Deserialize<SourceFixedWireInstance[]>(File.ReadAllBytes(args[4]))!;
var configuration=new SourceFixedClientConfiguration(contract,catalog);
var descriptor=catalog.FixedPlaceholderPolicy!.Descriptor;
Check(rows.Length==38&&contract.Templates.Length==20,"actual_gs_counts");
Check(catalog.Bindings.Count==0&&contract.Templates.All(t=>t.VisualBindingKind=="UnmappedClientPlaceholder"),"actual_empty_mapping");
var map=InstGuid.Create(7,checked((ushort)descriptor.MobileMapId),1);const string epoch="11111111111111111111111111111111";
string digest=SourceFixedWire.Digest(contract.Identity,epoch,1,map.Raw,contract.Templates,rows);
int chunks=(rows.Length+SourceFixedWire.InstancesPerChunk-1)/SourceFixedWire.InstancesPerChunk;
var begin=new SourceFixedRosterBegin(1,contract.Identity,epoch,1,map.Raw,rows.Length,chunks,digest,contract.Templates);
var roster=new SourceFixedRoster(configuration,map,()=>true,(e,s)=>e==epoch&&s==1);
Check(!roster.Receive(new(SourceFixedWire.RosterBegin,SourceFixedWire.Encode(begin)))&&roster.Count==0,"atomic_begin");
for(int i=0;i<chunks;i++)Check(!roster.Receive(new(SourceFixedWire.RosterChunk,SourceFixedWire.Encode(new SourceFixedRosterChunk(1,epoch,1,map.Raw,i,rows.Skip(i*SourceFixedWire.InstancesPerChunk).Take(SourceFixedWire.InstancesPerChunk).ToArray()))))&&roster.Count==0,"atomic_chunks");
Check(roster.Receive(new(SourceFixedWire.RosterCommit,SourceFixedWire.Encode(new SourceFixedRosterCommit(1,epoch,1,map.Raw,rows.Length,chunks,digest))))&&roster.Count==38,"atomic_commit");
foreach(var row in rows){var shown=roster.Find(ObjGuid.Create(row.RuntimeUid,10))!;Check(shown.Current&&shown.Visual is null,"real_binding_remains_null");Check(ReferenceEquals(shown.PresentationDescriptor,descriptor)&&ReferenceEquals(((ISourceNpcPresentation)shown).PresentationDescriptor,descriptor),"one_verified_placeholder");Check(shown.Instance==row&&shown.Template==contract.Templates[row.TemplateOrdinal],"gs_record_and_values_unchanged");}
Reject(()=>configuration.VisualForMap(0,map),"no_fabricated_binding");
Reject(()=>configuration.DescriptorForMap(0,InstGuid.Create(7,8,1)),"wrong_map");
Reject(()=>configuration.DescriptorForMap(-1,map),"wrong_ordinal");
void BadTemplate(SourceFixedWireTemplate template,string reason){var t=(SourceFixedWireTemplate[])contract.Templates.Clone();t[0]=template;Reject(()=>new SourceFixedClientConfiguration(contract with{Templates=t},catalog),reason);}
var first=contract.Templates[0];
BadTemplate(first with{VisualBindingKind="OriginMapped",FallbackPolicySha256=null,MappedVisualIdentitySha256=new string('a',64)},"cannot_invent_mapping");
BadTemplate(first with{FallbackPolicySha256=new string('a',64)},"wrong_fallback_policy");
BadTemplate(first with{MappedVisualIdentitySha256=new string('a',64)},"mixed_discriminant");
BadTemplate(first with{VisualBindingKind=null},"v2_requires_kind");
BadTemplate(first with{FixedTemplateIdentitySha256=new string('a',64)},"wrong_source_template_identity");
BadTemplate(first with{VisualDescriptorId="unconfigured"},"wrong_descriptor");
BadTemplate(first with{ModelId=first.ModelId+1},"wrong_model");
BadTemplate(first with{PrototypeId=first.PrototypeId+1},"wrong_prototype");
BadTemplate(first with{NativeTemplateLookupHash=0},"wrong_source_lookup");
Reject(()=>new SourceFixedClientConfiguration(contract with{Identity=contract.Identity with{Version=1,Profile=SourceFixedWire.Profile}},catalog),"v2_cannot_downgrade");
Reject(()=>new SourceFixedClientConfiguration(contract with{Identity=contract.Identity with{SourceInventorySha256=new string('a',64)}},catalog),"wrong_inventory");
var damaged=(byte[])evidenceBytes.Clone();damaged[^2]^=1;Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(configBytes,damaged,args[2]),"bad_evidence_never_fallback");
var badConfig=JsonNode.Parse(configBytes)!.AsObject();badConfig["clientPlaceholder"]!["descriptorId"]="missing";Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(JsonSerializer.SerializeToUtf8Bytes(badConfig),evidenceBytes,args[2]),"missing_configured_descriptor_never_fallback");
var badRows=(SourceFixedWireInstance[])rows.Clone();badRows[0]=badRows[0] with{RecordSha256=new string('a',64)};
Reject(()=>SourceFixedWire.Digest(contract.Identity,epoch,1,map.Raw,contract.Templates,badRows),"bad_record_identity");
// Explicitly synthetic catalog mutation exercises the mapped branch and downgrade
// rejection. It is not a new historical model association or a deployment catalog.
var syntheticEvidence=JsonNode.Parse(evidenceBytes)!.AsObject();var syntheticConfig=JsonNode.Parse(configBytes)!.AsObject();
var mappedRow=rows[0];var mappedOriginal=contract.Templates[mappedRow.TemplateOrdinal];
var sourceJson=syntheticEvidence["sourceTemplates"]!.AsArray().Single(x=>x!["sourceTemplateLookupHash"]!.GetValue<uint>()==mappedOriginal.NativeTemplateLookupHash)!;
syntheticEvidence["fixedOrigins"]=new JsonArray(new JsonObject{
 ["source"]=sourceJson.DeepClone(),["sourceInventorySha256"]=contract.Identity.SourceInventorySha256,
 ["regionVirtualPath"]=mappedRow.RegionVirtualPath,["regionSha256"]=mappedRow.RegionSha256,["recordIndex"]=mappedRow.RecordIndex,
 ["recordOffset"]=mappedRow.RecordOffset,["recordSha256"]=mappedRow.RecordSha256,["originIdentitySha256"]=mappedRow.OriginIdentitySha256,
 ["associationKind"]="uniqueSameMapName",["clientMapId"]=descriptor.MobileMapId,["clientPrototypeId"]=descriptor.PrototypeId,
 ["clientModelId"]=descriptor.ModelId,["clientSpawnIds"]=new JsonArray(JsonValue.Create(1u))});
syntheticConfig["mappings"]=new JsonArray(new JsonObject{["source"]=sourceJson.DeepClone(),["client"]=new JsonObject{
 ["descriptorId"]=descriptor.DescriptorId,["mobileMapId"]=descriptor.MobileMapId,["prototypeId"]=descriptor.PrototypeId,
 ["modelId"]=descriptor.ModelId,["resourceName"]=descriptor.ResourceName},["originIdentities"]=new JsonArray(JsonValue.Create(mappedRow.OriginIdentitySha256))});
byte[] syntheticBytes=JsonSerializer.SerializeToUtf8Bytes(syntheticEvidence);string syntheticPin=Sha(syntheticBytes);syntheticConfig["evidenceSha256"]=syntheticPin;
var mappedCatalog=SourceVisualCatalog.LoadForFixedPopulation(JsonSerializer.SerializeToUtf8Bytes(syntheticConfig),syntheticBytes,syntheticPin);
var binding=mappedCatalog.Bindings.Single();var mappedTemplate=mappedOriginal with{Ordinal=0,FixedTemplateIdentitySha256=mappedCatalog.FixedOriginTemplateIdentity(binding,contract.Identity.SourceInventorySha256),VisualBindingKind="OriginMapped",MappedVisualIdentitySha256=binding.FixedScope!.IdentitySha256,FallbackPolicySha256=null};
var mappedContract=contract with{Identity=contract.Identity with{VisualCatalogSha256=mappedCatalog.ConfigurationSha256},Templates=[mappedTemplate]};
var mappedConfiguration=new SourceFixedClientConfiguration(mappedContract,mappedCatalog);mappedConfiguration.RequireOrigin(mappedRow with{TemplateOrdinal=0});Check(ReferenceEquals(mappedConfiguration.VisualForMap(0,map),binding),"v2_real_binding_not_placeholder");
Reject(()=>mappedConfiguration.RequireOrigin(rows[1] with{TemplateOrdinal=0}),"mapped_record_scope_mismatch");
Reject(()=>new SourceFixedClientConfiguration(mappedContract with{Templates=[mappedTemplate with{MappedVisualIdentitySha256=new string('a',64)}]},mappedCatalog),"mapped_scope_sha_mismatch");
var downgrade=mappedOriginal with{Ordinal=0,FixedTemplateIdentitySha256=mappedCatalog.FixedPlaceholderTemplateIdentity(binding.Source.Identity,contract.Identity.SourceInventorySha256),FallbackPolicySha256=mappedCatalog.FixedPlaceholderPolicy!.IdentitySha256};
var downgraded=new SourceFixedClientConfiguration(mappedContract with{Templates=[downgrade]},mappedCatalog);
Reject(()=>downgraded.RequireOrigin(mappedRow with{TemplateOrdinal=0}),"mapped_origin_cannot_downgrade_to_placeholder");
roster.Retire();Check(roster.Count==0&&!roster.Entries.Any(),"retirement");
// The exact compiled client exposes a read-only asset verifier. Calling this method
// does not instantiate Godot nodes or invoke the engine importer.
var clientPath=Path.GetFullPath(args[5]);Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(clientPath)!,"GodotSharp.dll"));
var client=Assembly.LoadFrom(clientPath);var method=client.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!.GetMethod("VerifySourceCreature",BindingFlags.Static|BindingFlags.NonPublic)!;
Check(method is not null,"real_client_asset_verifier_present");
void VerifyAssets(string directory){try{_=method!.Invoke(null,new object[]{directory,descriptor,CancellationToken.None});}catch(TargetInvocationException e) when(e.InnerException is InvalidDataException){throw (InvalidDataException)e.InnerException;}}
VerifyAssets(Path.GetFullPath(args[6]));Check(true,"real_client_verifies_complete_pinned_placeholder_assets");
string temp=Path.Combine(Path.GetTempPath(),"fixed-placeholder-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try{
 var original=Path.GetFullPath(args[6]);foreach(string path in Directory.EnumerateFiles(original,"*",SearchOption.AllDirectories)){var dest=Path.Combine(temp,Path.GetRelativePath(original,path));Directory.CreateDirectory(Path.GetDirectoryName(dest)!);File.Copy(path,dest);}
 string bin=Path.Combine(temp,descriptor.BufferPath[6..]);byte[] good=File.ReadAllBytes(bin);var broken=(byte[])good.Clone();broken[^1]^=1;File.WriteAllBytes(bin,broken);Reject(()=>VerifyAssets(temp),"known_buffer_hash_damage_never_fallback");File.WriteAllBytes(bin,good);
 string image=Path.Combine(temp,descriptor.TexturePath[6..]);byte[] png=File.ReadAllBytes(image);File.Delete(image);Reject(()=>VerifyAssets(temp),"known_texture_missing_never_fallback");File.WriteAllBytes(image,png);VerifyAssets(temp);Check(true,"exact_resources_restore");
}finally{Directory.Delete(temp,true);}
Console.WriteLine(JsonSerializer.Serialize(new{checks,actualSourceRecords=rows.Length,placeholderRecords=38,syntheticTransportUids=true,realClientDllSha256=Sha(File.ReadAllBytes(clientPath)),gameRun=false,nativeAllocated=false,realClientAssetVerifierExecuted=true}));
