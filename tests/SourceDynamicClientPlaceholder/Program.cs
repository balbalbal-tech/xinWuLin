using System.Reflection;
using Jianxia2.Shared;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

// Real prepared GS105 source identities; transport UID/generation are synthetic.
// References the actual compiled client, not reimplemented or stubbed client types.
if(args.Length!=8)throw new ArgumentException("catalog evidence externalEvidenceSha contract wireRows assetProject exactSourceRoot actualCanonical82Fixtures");
int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
void Reject(Action action,string why){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+why);}
string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] cb=File.ReadAllBytes(args[0]),eb=File.ReadAllBytes(args[1]);Check(Sha(eb)==args[2],"external_pin");
var catalog=SourceVisualCatalog.LoadForDynamicPresentation(cb,eb,args[2]);
var contract=SourceNpcRoster.Decode<SourceWorldPublicContract>(File.ReadAllBytes(args[3]));
var rows=JsonSerializer.Deserialize<SourceNpcWireInstance[]>(File.ReadAllBytes(args[4]),WireJson.Options)!;
Check(contract.Identity.Version==2&&contract.Templates.Length==5&&rows.Length>5,"real_gs105_fixture");
Check(catalog.Bindings.Count==0&&catalog.DynamicSourceEvidence.Count==5,"no_invented_mappings");
var configuration=new SourceNpcClientConfiguration(contract,catalog);var descriptor=catalog.DynamicPlaceholderPolicy!.Descriptor;
Check(contract.Templates.Select(t=>t.VisualDescriptorId).Distinct().Count()==1&&contract.Templates.Select(t=>t.SourceIdentitySha256).Distinct().Count()==5,"shared_display_independent_sources");
var map=InstGuid.Create(1,checked((ushort)descriptor.MobileMapId),1);string epoch=Guid.NewGuid().ToString("N");
SourceNpcRoster Commit(SourceNpcClientConfiguration cfg,SourceWorldPublicContract c,SourceNpcWireInstance[] rr)
{
 var roster=new SourceNpcRoster(cfg,map,()=>true,(_,_)=>true);int chunks=(rr.Length+15)/16;string digest=SourceWorldWire.Digest(c.Identity,epoch,1,map.Raw,c.Templates,rr);
 Check(!roster.Receive(new(SourceWorldWire.RosterBegin,WireJson.Encode(new SourceNpcRosterBegin(1,c.Identity,epoch,1,map.Raw,rr.Length,chunks,digest,c.Templates))))&&roster.Count==0,"atomic_begin");
 for(int i=0;i<chunks;i++)Check(!roster.Receive(new(SourceWorldWire.RosterChunk,WireJson.Encode(new SourceNpcRosterChunk(1,epoch,1,map.Raw,i,rr.Skip(i*16).Take(16).ToArray()))))&&roster.Count==0,"atomic_chunk");
 Check(roster.Receive(new(SourceWorldWire.RosterCommit,WireJson.Encode(new SourceNpcRosterCommit(1,epoch,1,map.Raw,rr.Length,chunks,digest))))&&roster.Count==rr.Length,"atomic_commit");return roster;
}
var roster=Commit(configuration,contract,rows);
foreach(var row in rows){var shown=roster.Find(ObjGuid.Create(row.RuntimeUid,10))!;Check(shown.Current&&shown.Visual is null,"binding_null");Check(ReferenceEquals(shown.PresentationDescriptor,descriptor),"verified_fallback");Check(shown.Instance==row&&shown.Template==contract.Templates[row.TemplateOrdinal],"source_values_unchanged");}
var first=contract.Templates[0];void BadTemplate(SourceNpcWireTemplate t,string why){var ts=(SourceNpcWireTemplate[])contract.Templates.Clone();ts[0]=t;Reject(()=>new SourceNpcClientConfiguration(contract with{Templates=ts},catalog),why);}
BadTemplate(first with{VisualBindingKind="SourceMapped",MappedVisualIdentitySha256=new string('a',64),FallbackPolicySha256=null},"invented_mapping");
BadTemplate(first with{FallbackPolicySha256=new string('a',64)},"policy_pin");BadTemplate(first with{MappedVisualIdentitySha256=new string('a',64)},"mixed_kind");BadTemplate(first with{VisualBindingKind=null},"missing_kind");
BadTemplate(first with{SourceIdentitySha256=new string('a',64)},"source_identity");BadTemplate(first with{NativeTemplateLookupHash=123},"lookup");BadTemplate(first with{VisualDescriptorId="wrong"},"descriptor");BadTemplate(first with{PrototypeId=first.PrototypeId+1},"prototype");BadTemplate(first with{ModelId=first.ModelId+1},"model");
Reject(()=>new SourceNpcClientConfiguration(contract with{Identity=contract.Identity with{Version=1,Profile=SourceWorldWire.Profile}},catalog),"v2_to_v1");
Reject(()=>new SourceNpcClientConfiguration(contract with{Identity=contract.Identity with{SourceInventorySha256=new string('b',64)}},catalog),"inventory");
var damaged=(byte[])eb.Clone();damaged[^2]^=1;Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(cb,damaged,args[2]),"bad_evidence");
Reject(()=>SourceVisualCatalog.Load(cb,eb,args[2]),"legacy_loader_rejects_v4");Reject(()=>SourceVisualCatalog.LoadForFixedPopulation(cb,eb,args[2]),"fixed_loader_rejects_v4");
var bc=JsonNode.Parse(cb)!.AsObject();bc["clientPlaceholder"]!["descriptorId"]="absent";Reject(()=>SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(bc),eb,args[2]),"bad_explicit_config");
// Synthetic mapping mutation checks the actual mapped-vs-unmapped gate. This is not
// an approved model association or a publication configuration.
var mc=JsonNode.Parse(cb)!.AsObject();var ej=JsonNode.Parse(eb)!.AsObject();var sj=ej["sourceTemplates"]!.AsArray().Single(x=>x!["sourceTemplateLookupHash"]!.GetValue<uint>()==first.NativeTemplateLookupHash)!;
mc["mappings"]=new JsonArray(new JsonObject{["source"]=sj.DeepClone(),["client"]=new JsonObject{["descriptorId"]=descriptor.DescriptorId,["mobileMapId"]=descriptor.MobileMapId,["prototypeId"]=descriptor.PrototypeId,["modelId"]=descriptor.ModelId,["resourceName"]=descriptor.ResourceName}});
var mapped=SourceVisualCatalog.LoadForDynamicPresentation(JsonSerializer.SerializeToUtf8Bytes(mc),eb,args[2]);var binding=mapped.Bindings.Single();
var mt=first with{Ordinal=0,VisualBindingKind="SourceMapped",MappedVisualIdentitySha256=mapped.DynamicMappedIdentity(binding.Source.Identity,contract.Identity.SourceInventorySha256),FallbackPolicySha256=null};
var mcontract=contract with{Identity=contract.Identity with{VisualCatalogSha256=mapped.ConfigurationSha256},Templates=[mt]};var mappedCfg=new SourceNpcClientConfiguration(mcontract,mapped);
var mappedRoster=Commit(mappedCfg,mcontract,[rows[0] with{TemplateOrdinal=0}]);Check(mappedRoster.Entries.Single().Visual==binding,"real_binding_retained");
Reject(()=>new SourceNpcClientConfiguration(mcontract with{Templates=[mt with{VisualBindingKind="UnmappedClientPlaceholder",MappedVisualIdentitySha256=null,FallbackPolicySha256=mapped.DynamicPlaceholderPolicy!.IdentitySha256}]},mapped),"known_mapping_cannot_fallback");
// New loader mode is explicit; the outer bootstrap container profile remains v1.
string[] launch=[MobileSourceWorldLaunchOptions.ProfileFlag,SourceWorldWire.Profile,MobileSourceWorldLaunchOptions.ContractFlag,Path.GetFullPath(args[3]),MobileSourceWorldLaunchOptions.CatalogFlag,Path.GetFullPath(args[0]),MobileSourceWorldLaunchOptions.EvidenceFlag,Path.GetFullPath(args[1]),MobileSourceWorldLaunchOptions.EvidencePinFlag,args[2],MobileSourceWorldLaunchOptions.DynamicCatalogModeFlag,MobileSourceWorldLaunchOptions.SourcePresentationV2Mode];
var parsed=MobileSourceWorldLaunchOptions.ParseConfigurations(launch,true);Check(parsed.Dynamic!.Identity==contract.Identity&&parsed.Fixed is null,"explicit_dynamic_mode");
Reject(()=>MobileSourceWorldLaunchOptions.ParseConfigurations(launch,false),"not_mobile_world");Reject(()=>MobileSourceWorldLaunchOptions.ParseConfigurations(launch[..^2],true),"no_mode_no_fallback");
var wrongMode=(string[])launch.Clone();wrongMode[^1]=MobileSourceWorldLaunchOptions.FixedWorldV2Mode;Reject(()=>MobileSourceWorldLaunchOptions.ParseConfigurations(wrongMode,true),"fixed_mode_not_dynamic");
var wrongProfile=(string[])launch.Clone();wrongProfile[1]=SourceWorldWire.PresentationProfile;Reject(()=>MobileSourceWorldLaunchOptions.ParseConfigurations(wrongProfile,true),"outer_inner_profiles_distinct");
var fixtureDir=Path.GetDirectoryName(Path.GetFullPath(args[0]))!;
string[] fixedFlags=[MobileSourceFixedLaunchOptions.ContractFlag,Path.Combine(fixtureDir,"prepared/public-contract.json.fixed.json"),MobileSourceFixedLaunchOptions.CatalogFlag,Path.Combine(fixtureDir,"fixed-catalog.v3.json"),MobileSourceFixedLaunchOptions.EvidenceFlag,Path.Combine(fixtureDir,"fixed-evidence.v3.json"),MobileSourceFixedLaunchOptions.EvidencePinFlag,Sha(File.ReadAllBytes(Path.Combine(fixtureDir,"fixed-evidence.v3.json")))];
var combined=MobileSourceWorldLaunchOptions.ParseConfigurations(launch.Concat(fixedFlags).ToArray(),true);
Check(combined.Dynamic!.Identity==contract.Identity&&combined.Fixed is not null&&combined.Dynamic.RequiredFixedIdentity==combined.Fixed.Identity,"explicit_independent_fixed_identity");
Check(combined.Fixed!.Identity.SourceInventorySha256==combined.Dynamic.Identity.SourceInventorySha256,"combined_source_inventory");
using(var combinedClient=new MobileBootstrapClient(sourceWorldConfiguration:combined.Dynamic,sourceFixedConfiguration:combined.Fixed))Check(!combinedClient.CanUseCombatBasicAttack,"combined_display_no_combat");
try{using var missingFixed=new MobileBootstrapClient(sourceWorldConfiguration:combined.Dynamic);throw new Exception("required_fixed_missing_accepted");}catch(ArgumentException){checks++;}

// Synthetic transport collision cases use real GS source coordinates/properties.
// The production codec, registry, render scope and actual static input guard run;
// no Godot BusinessMain instance, socket connection or entity allocator is created.
var hero=ObjGuid.Create(42,11);
Packet Create(SourceNpcWireInstance row,SourceNpcWireTemplate t,Action<CreatureCreateBody>? mutate=null)
{
 var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(row.X,row.Y,row.Z),Direction=new(0,0,1),ModelId=t.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=t.PrototypeId},Creature=new(){SpawnId=row.RuntimeUid,NameOverride=t.DisplayName}};
 body.Values32[4]=t.Level;body.Values32[18]=-1;body.Values64[3]=body.Values64[4]=t.InitialHp;mutate?.Invoke(body);
 return MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(row.RuntimeUid,10),body),hero);
}
uint[] collisionUids=[24849,24860,28732,1183];var collisionRows=collisionUids.Select((uid,i)=>rows[i] with{RuntimeUid=uid}).ToArray();
var collisionRoster=Commit(configuration,contract,collisionRows);var scope=new New_OrdinaryRenderScope(hero,map,collisionRows.Length,OrdinaryAdmissionPolicy.SourceNpcDisplayV1,sourceRoster:collisionRoster);
var business=typeof(SourceNpcRoster).Assembly.GetType("Jianxia2.Client.Business.BusinessMain",true)!;
// Do not invoke a Godot-derived class or its static initializer.
Check(business.TypeInitializer is not null,"engine_class_not_executed");
var targetGuard=business.GetMethod("MobileNpcTargetSupported",BindingFlags.Static|BindingFlags.NonPublic)!;
using(var owner=new MobileBootstrapClient(sourceWorldConfiguration:configuration))
{
 typeof(MobileBootstrapClient).GetProperty("OrdinaryScope")!.SetValue(owner,scope);
 foreach(var row in collisionRows)
 {
  var t=contract.Templates[row.TemplateOrdinal];scope.Receive(Create(row,t));var entry=scope.Registry.FindController(ObjGuid.Create(row.RuntimeUid,10))!;var projection=scope.Project(entry);
  Check(projection.Asset==OrdinaryAssetContract.SourceNpc&&projection.Asset!=OrdinaryAssetContract.Creature1183,"presentation_never_combat_asset");
  Check(projection.Name==t.DisplayName&&projection.Health64==t.InitialHp&&projection.MaximumHealth64==t.InitialHp&&projection.Level==t.Level&&projection.Position==new Vector3f(row.X,row.Y,row.Z),"source_name_position_health_preserved");
  Check(SourceNpcPresentation.BlocksLegacyInteraction(scope.FindSourcePresentation(entry.Guid)),"production_policy_blocks_uid_collision");
  Check(!owner.CanCastCombatBasicAttack(entry),"no_basic_attack");
 }
}
using(var isolated=new MobileBootstrapClient(sourceWorldConfiguration:configuration))Check(!isolated.CanUseCombatBasicAttack&&!isolated.EnableRegisteredSkillTargets,"source_client_display_only");
try{using var badClient=new MobileBootstrapClient(sourceWorldConfiguration:configuration,enableCombatBasicAttack:true);throw new Exception("combat_mix_accepted");}catch(ArgumentException){checks++;}
// Invalid create82 values still fail before admission; display does not supply GS data.
foreach(var mutate in new Action<CreatureCreateBody>[] {b=>b.Values64[3]++,b=>b.Values64[4]++,b=>b.Values32[4]++,b=>b.Unit.IsInCombat=true,b=>b.Locatable.ModelId++,b=>b.Unit.CharPrototypeId++,b=>b.Creature.NameOverride+="x"})
 Reject(()=>New_OrdinaryRenderProjection.Project(MobileWorldCodec.DecodeCreateObject(Create(collisionRows[0],first,mutate),hero),hero,map,OrdinaryAdmissionPolicy.SourceNpcDisplayV1,sourceNpc:collisionRoster.Find(ObjGuid.Create(collisionRows[0].RuntimeUid,10))),"invalid_create82");
scope.Retire();Check(!collisionRoster.Active,"scope_retire");

// Actual server canonical82 exports from three separate managed-root constructions.
// These deliberately reuse one source attempt; each gets its own single-row scope.
using(var fixture=JsonDocument.Parse(File.ReadAllBytes(args[7])))
foreach(var f in fixture.RootElement.EnumerateArray())
{
 var row=new SourceNpcWireInstance(f.GetProperty("uid").GetUInt32(),f.GetProperty("templateOrdinal").GetInt32(),f.GetProperty("generation").GetInt64(),f.GetProperty("attemptIdentitySha256").GetString()!,f.GetProperty("nativeX").GetInt32(),f.GetProperty("nativeY").GetInt32(),f.GetProperty("x").GetSingle(),f.GetProperty("y").GetSingle(),f.GetProperty("z").GetSingle(),f.GetProperty("nativeDirection64").GetByte());
 var rr=Commit(configuration,contract,[row]);var actualHero=ObjGuid.Create(999,11);
 var actualScope=new New_OrdinaryRenderScope(actualHero,map,1,OrdinaryAdmissionPolicy.SourceNpcDisplayV1,sourceRoster:rr);
 actualScope.Receive(new Packet(82,Convert.FromBase64String(f.GetProperty("payloadBase64").GetString()!)));
 var entry=actualScope.Registry.FindController(ObjGuid.Create(row.RuntimeUid,10))!;var shown=actualScope.Project(entry);
 Check(shown.Asset==OrdinaryAssetContract.SourceNpc&&shown.SourceNpc!.Visual is null,"actual_canonical82_source_asset");
 Check(shown.Name==contract.Templates[row.TemplateOrdinal].DisplayName&&shown.Health64==contract.Templates[row.TemplateOrdinal].InitialHp&&shown.Position==new Vector3f(row.X,row.Y,row.Z),"actual_canonical82_source_fields");
 Check(SourceNpcPresentation.BlocksLegacyInteraction(actualScope.FindSourcePresentation(entry.Guid)),"actual_canonical82_collision_blocked");
 actualScope.Retire();Check(!rr.Active,"actual_canonical82_retire");
}
// V1 regression uses the actual preexisting catalog. Old binary digest sequence
// below is copied from the independently pinned pre-v2 wire source, not new Digest.
var oldRoot=Path.GetFullPath(args[6]);var oldCatalog=SourceVisualCatalog.Load(File.ReadAllBytes(Path.Combine(oldRoot,"config/source-monster-visual-adapter-v1.json")),File.ReadAllBytes(Path.Combine(oldRoot,"config/source-monster-visual-evidence-v1.json")));
var oldIdentity=new SourceWorldIdentity(1,SourceWorldWire.Profile,new string('a',64),new string('b',64),oldCatalog.ConfigurationSha256,new string('c',64),new string('d',64));
var oldTemplates=oldCatalog.Bindings.Select((b,i)=>new SourceNpcWireTemplate(i,Sha(System.Text.Encoding.UTF8.GetBytes("oldsource"+i)),Sha(System.Text.Encoding.UTF8.GetBytes("oldbound"+i)),b.Source.Identity.SourceTemplateLookupHash,b.Client.DescriptorId,b.Client.PrototypeId,b.Client.ModelId,b.Client.ClientName,2+i,50+i)).ToArray();
var oldConfig=new SourceNpcClientConfiguration(new(oldIdentity,oldTemplates),oldCatalog);Check(oldConfig.Templates.Count==oldCatalog.Bindings.Count,"v1_complete_coverage");
Check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(oldTemplates)).Contains("visualBindingKind",StringComparison.Ordinal),"v1_optional_fields_omitted");
Reject(()=>new SourceNpcClientConfiguration(new(oldIdentity,oldTemplates[..^1]),oldCatalog),"v1_missing_coverage");
var oldBad=(SourceNpcWireTemplate[])oldTemplates.Clone();oldBad[0]=oldBad[0] with{VisualBindingKind="UnmappedClientPlaceholder",FallbackPolicySha256=new string('a',64)};Reject(()=>new SourceNpcClientConfiguration(new(oldIdentity,oldBad),oldCatalog),"v1_reject_new_fields");
var oldRows=new[]{new SourceNpcWireInstance(123456,0,1,new string('e',64),100,200,1,0,2,0)};
using(var stream=new MemoryStream())
{
 using var w=new BinaryWriter(stream,new System.Text.UTF8Encoding(false,true),true);
 w.Write("NEW-source-npc-roster-v1");w.Write(oldIdentity.Version);w.Write(oldIdentity.Profile);w.Write(oldIdentity.SourceInventorySha256);w.Write(oldIdentity.PlanSha256);w.Write(oldIdentity.VisualCatalogSha256);w.Write(oldIdentity.PlacementPolicySha256);w.Write(oldIdentity.DisplayPolicySha256);w.Write(epoch);w.Write(1L);w.Write(map.Raw);w.Write(oldTemplates.Length);w.Write(oldRows.Length);
 foreach(var t in oldTemplates){w.Write(t.Ordinal);w.Write(t.SourceIdentitySha256);w.Write(t.BoundTemplateSha256);w.Write(t.NativeTemplateLookupHash);w.Write(t.VisualDescriptorId);w.Write(t.PrototypeId);w.Write(t.ModelId);w.Write(t.DisplayName);w.Write(t.Level);w.Write(t.InitialHp);}
 foreach(var row in oldRows){w.Write(row.RuntimeUid);w.Write(row.TemplateOrdinal);w.Write(row.Generation);w.Write(row.AttemptIdentitySha256);w.Write(row.NativeX);w.Write(row.NativeY);w.Write(row.X);w.Write(row.Y);w.Write(row.Z);w.Write(row.NativeDirection64);}w.Flush();
 Check(Sha(stream.ToArray())==SourceWorldWire.Digest(oldIdentity,epoch,1,map.Raw,oldTemplates,oldRows),"independent_old_v1_digest_sequence");
}
// Inspect exact production IL without invoking the Godot-derived class.
var guardCalls=Calls(targetGuard);var approachCalls=Calls(business.GetMethod("RequestApproachedNpc",BindingFlags.Instance|BindingFlags.NonPublic)!);
Check(guardCalls.IndexOf("BlocksLegacyInteraction")>=0&&guardCalls.IndexOf("BlocksLegacyInteraction")<guardCalls.IndexOf("IsTaskFlowNpc"),"input_policy_before_legacy_IL");
Check(approachCalls.IndexOf("BlocksLegacyInteraction")>=0&&approachCalls.IndexOf("BlocksLegacyInteraction")<approachCalls.IndexOf("MobileNpcSelectionCurrent")&&approachCalls.IndexOf("BlocksLegacyInteraction")<approachCalls.IndexOf("IsTaskFlowNpc"),"approach_policy_before_legacy_IL");
Check(!SourceNpcPresentation.BlocksLegacyInteraction(null),"null_is_not_dynamic_provenance");

// Exact compiled client asset verifier only; no Godot object or importer is used.
var client=typeof(SourceNpcRoster).Assembly;var verify=client.GetType("Jianxia2.Client.Business.MobileBootstrapAssets",true)!.GetMethod("VerifySourceCreature",BindingFlags.Static|BindingFlags.NonPublic)!;
void Verify(string root){try{_=verify.Invoke(null,new object[]{root,descriptor,CancellationToken.None});}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){throw (InvalidDataException)e.InnerException;}}
Verify(Path.GetFullPath(args[5]));Check(true,"actual_assets_valid");string temp=Path.Combine(Path.GetTempPath(),"dynamic-placeholder-assets-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try{foreach(string f in Directory.EnumerateFiles(Path.GetFullPath(args[5]),"*",SearchOption.AllDirectories)){string dest=Path.Combine(temp,Path.GetRelativePath(Path.GetFullPath(args[5]),f));Directory.CreateDirectory(Path.GetDirectoryName(dest)!);File.Copy(f,dest);}string file=Path.Combine(temp,descriptor.BufferPath[6..]);byte[] good=File.ReadAllBytes(file),bad=(byte[])good.Clone();bad[^1]^=1;File.WriteAllBytes(file,bad);Reject(()=>Verify(temp),"known_bad_hash_no_fallback");File.WriteAllBytes(file,good);file=Path.Combine(temp,descriptor.TexturePath[6..]);byte[] png=File.ReadAllBytes(file);File.Delete(file);Reject(()=>Verify(temp),"missing_known_texture_no_fallback");File.WriteAllBytes(file,png);Verify(temp);Check(true,"restored_assets");}finally{Directory.Delete(temp,true);}
roster.Retire();Check(roster.Count==0&&!roster.Entries.Any(),"retire");
Console.WriteLine(JsonSerializer.Serialize(new{checks,actualPreparedAttempts=rows.Length,sourceTemplates=5,syntheticTransportUids=true,realClientDllSha256=Sha(File.ReadAllBytes(client.Location)),gameRun=false,nativeAllocated=false,networkOpened=false}));

static List<string> Calls(MethodInfo method)
{
 var codes=typeof(System.Reflection.Emit.OpCodes).GetFields(BindingFlags.Static|BindingFlags.Public).Where(f=>f.FieldType==typeof(System.Reflection.Emit.OpCode)).Select(f=>(System.Reflection.Emit.OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));
 byte[] il=method.GetMethodBody()!.GetILAsByteArray()!;var calls=new List<string>();int i=0;
 while(i<il.Length)
 {
  ushort key=il[i++];if(key==0xfe)key=(ushort)(0xfe00|il[i++]);var op=codes[key];
  if(op.OperandType==System.Reflection.Emit.OperandType.InlineMethod){var member=method.Module.ResolveMethod(BitConverter.ToInt32(il,i))!;calls.Add(member.Name);}
  i+=op.OperandType switch{System.Reflection.Emit.OperandType.InlineNone=>0,System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar=>1,System.Reflection.Emit.OperandType.InlineVar=>2,System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR=>8,System.Reflection.Emit.OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),_=>4};
 }
 return calls;
}
