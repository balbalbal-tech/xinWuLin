using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
void Record(string step,object evidence)=>Console.WriteLine(JsonSerializer.Serialize(new {step,evidence}));
// Verify reviewed production source identity before invoking any Host consumer.
if(args.Length!=2||args[0]!="--source-root")throw new ArgumentException("usage: --source-root <repository-root>");
string sourceRoot=Path.GetFullPath(args[1]);
byte[] expectedBytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"expected.v21.json"));
if(Hash(expectedBytes)!="f1bb24743fc3221a6f982f9be2f71f08759c36ca3b1b34f54fdf014a64e18ac5")throw new InvalidDataException("preflight_manifest_pin");
using var expectedDocument=JsonDocument.Parse(expectedBytes);
var expected=expectedDocument.RootElement;
foreach(var pin in expected.GetProperty("reviewedSourceFiles").EnumerateArray()) {
 var bytes=File.ReadAllBytes(Path.Combine(sourceRoot,pin.GetProperty("path").GetString()!));
 if(Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_source_pin:"+pin.GetProperty("path").GetString());
}
var assemblies=new[]{typeof(MobileMapDefinition).Assembly,typeof(RuntimeSkillCostSource).Assembly};
foreach(var pin in expected.GetProperty("resources").EnumerateArray()) {
 string name=pin.GetProperty("name").GetString()!;
 var owners=assemblies.Where(a=>a.GetManifestResourceNames().Contains(name)).ToArray();
 if(owners.Length!=1)throw new InvalidDataException("preflight_resource_owner:"+name);
 using var stream=owners[0].GetManifestResourceStream(name)!;using var memory=new MemoryStream();stream.CopyTo(memory);
 if(memory.Length!=pin.GetProperty("bytes").GetInt64()||Hash(memory.ToArray())!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_resource_pin:"+name);
}
if(Hash(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath)))!=expected.GetProperty("runtimeConfigurationSha256").GetString())throw new InvalidDataException("preflight_runtime_configuration_pin");
foreach(var pin in expected.GetProperty("runtimeSources").EnumerateArray()) {
 byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources",pin.GetProperty("LocalPath").GetString()!));
 if(bytes.Length!=pin.GetProperty("Bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("Sha256").GetString())throw new InvalidDataException("preflight_runtime_source_pin");
}
foreach(var pin in expected.GetProperty("jingangOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_jingang_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("dachengOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_dacheng_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("mingjingOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_mingjing_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("yangyanOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_yangyan_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("lieyangOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_lieyang_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("npc701OriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_npc701_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("legacyGs35OriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_legacy_gs35_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("rootWeaponOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_root_weapon_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("pinnedDamageOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_pinned_damage_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("beggarOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_beggar_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("monsterStickOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_monster_stick_original_pin:"+path);
}
foreach(var pin in expected.GetProperty("bladeGroupOriginalFiles").EnumerateArray()) {
 string path=pin.GetProperty("path").GetString()!;byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,path));
 if(bytes.Length!=pin.GetProperty("bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_blade_group_original_pin:"+path);
}
Record("checkpointPins",new {sources=expected.GetProperty("reviewedSourceFiles").GetArrayLength(),resources=expected.GetProperty("resources").GetArrayLength(),runtimeSources=expected.GetProperty("runtimeSources").GetArrayLength()});
RuntimeSkillCostSource.ValidateStartup();
var config=MobileSkillRuntimeConfiguration.Current;
if(config.Rows.Count!=26)throw new InvalidDataException("expected_26_runtime_rows");
Record("ValidateStartup",new {status="pass",rows=config.Rows.Count,config.Identity,config.SourceProfile});
var pins=config.Rows.Select(r=>r.Source).Concat(new[]{config.Table,config.Helper,config.EffectiveGasTable}).DistinctBy(p=>p.LocalPath).ToArray();
Record("deployedRuntimeSources",pins.Select(p=>new {p.LocalPath,p.Bytes,p.Sha256,p.GitBlob}));
Record("maps",new[]{MobileMapDefinition.Resolve(25),MobileMapDefinition.Resolve(8),MobileMapDefinition.ResolveOfflineCandidate(9)}.Select(m=>new{m.MobileMapId,m.SourceGsMapId,m.ResourceMapId}));
Record("portalPolicy",new[]{MobileWalkPortal.ForMap(25),MobileWalkPortal.ForMap(8)}.Select(p=>new{p.SourceMapId,p.TargetMapId}));
var items=SourceItemConfiguration.Current;
Record("itemConfiguration",new{items.NumericDescriptorRows,tables=items.Document.GetProperty("tables").GetArrayLength(),sha256=SourceItemConfiguration.TrustedRawSha256});
foreach(string path in new[]{"settings/item/weapon.txt","settings/item/cloth.txt","settings/item/other.txt"}) {
 var table=items.Document.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()==path);
 var bytes=CanonicalItemSourceBytes.ReadTable(items,path,table.GetProperty("sha256").GetString()!,2_000_000);
 Record("canonicalItemSource",new{path,bytes=bytes.Length,sha256=Hash(bytes)});
}
Record("weaponShippingCatalog",new {rows=GsWeaponSourceCatalog.Shipping.Rows.Count,columns=GsWeaponSourceCatalog.Shipping.Headers.Count});
Record("skillCatalog",new {rows=SourceSkillConfiguration.Current.Skills.Count,columns=SourceSkillConfiguration.Current.Columns.Count});
foreach(int id in new[]{35,1228}) {var row=SourceSkillConfiguration.Current.Require(id);Record("selectedSkillRow",new{row.SourceSkillId,row.SourceLine,row.RawRowSha256,row.MaxLevel});}
Record("learningParameters",new[]{new {id=35,parameters=ConfiguredLearningExperience.Luohan},new {id=1228,parameters=ConfiguredLearningExperience.Existing1228}});
// Only existing source-row construction: no Resolve/Select, ownership, casts,
// services, world state or RNG. The exact source guards remain in each provider.
foreach(var pin in expected.GetProperty("existingChildL1Rows").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 LuohanSourceRow row=id switch {
  179 or 180=>JiayeSource.Row(id,level),
  182=>WeituoSource.Row(id,level),
  184 or 185=>WenshuSource.Row(id,level),
  _=>throw new InvalidDataException("preflight_child_l1_source_domain")
 };
 string rowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(row));
 if(rowSha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_child_l1_row_pin:"+id);
 Record("existingChildL1Row",new{sourceSkillId=id,level,rowSha256,row});
}
var fuhuPin=expected.GetProperty("fuhuL1Row");
if(fuhuPin.GetProperty("sourceSkillId").GetInt32()!=46||fuhuPin.GetProperty("level").GetInt32()!=1)throw new InvalidDataException("preflight_fuhu_l1_domain");
var fuhuRow=FuhuSource.Row(1);string fuhuRowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(fuhuRow));
if(fuhuRowSha256!=fuhuPin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_fuhu_l1_row_pin");
Record("fuhuL1Row",new{sourceSkillId=46,level=1,rowSha256=fuhuRowSha256,row=fuhuRow});
foreach(var pin in expected.GetProperty("ordinaryL1Rows").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 BasicAttackSourceRow row=id switch {
  1=>BasicAttackSource.Row(id,level),
  2=>OrdinaryGloveRootCombatArithmetic.Row(id,level),
  3=>OrdinaryBladeRootCombatArithmetic.Row(id,level),
  6=>OrdinaryStaffRootCombatArithmetic.Row(id,level),
  _=>throw new InvalidDataException("preflight_ordinary_l1_source_domain")
 };
 string rowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(row));
 if(rowSha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_ordinary_l1_row_pin:"+id);
 Record("ordinaryL1Row",new{sourceSkillId=id,level,rowSha256,row});
}
var daxumiPin=expected.GetProperty("daxumiL1Row");
if(daxumiPin.GetProperty("sourceSkillId").GetInt32()!=41||daxumiPin.GetProperty("level").GetInt32()!=1)throw new InvalidDataException("preflight_daxumi_l1_domain");
var daxumiRow=DaxumiSource.Row(41,1);string daxumiRowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(daxumiRow));
if(daxumiRowSha256!=daxumiPin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_daxumi_l1_row_pin");
Record("daxumiL1Row",new{sourceSkillId=41,level=1,rowSha256=daxumiRowSha256,row=daxumiRow});
foreach(var pin in expected.GetProperty("jingangParameters").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 var parameters=JingangSource.Parameters(id,level);string parameterSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameters));
 if(parameterSha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_jingang_parameters_pin:"+id);
 Record("jingangL1Parameters",new{sourceSkillId=id,level,parameterSha256,parameters});
}
var jingangChild=FiniteNpcSubSkillArithmetic.JingangChild;string descriptorSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(jingangChild));
if(descriptorSha256!=expected.GetProperty("jingangChildDescriptorSha256").GetString())throw new InvalidDataException("preflight_jingang_child_descriptor_pin");
Record("jingangChildDescriptor",new{descriptorSha256,descriptor=jingangChild});
Record("jingangOriginalSources",expected.GetProperty("jingangOriginalFiles"));
var dachengPin=expected.GetProperty("dachengSourceValues");
if(dachengPin.GetProperty("sourceSkillId").GetInt32()!=30||dachengPin.GetProperty("level").GetInt32()!=1)throw new InvalidDataException("preflight_dacheng_l1_domain");
var dachengValues=DachengPassiveSource.Original.Values;string dachengValuesSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(dachengValues));
if(dachengValuesSha256!=dachengPin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_dacheng_values_pin");
Record("dachengL1Values",new{sourceSkillId=30,level=1,valuesSha256=dachengValuesSha256,values=dachengValues});
// Read-only pure projection of the already-fixed source30 grant shape. No
// Select/Rebase/Retire, live owner, store mutation, character, clock or RNG.
var dachengState=new DachengPassiveState(NewDachengPassiveContributions.Policy,1,new(1,1),2,true,false,new(100,100,100));
var dachengProjection=NewDachengPassiveContributions.Project(dachengState,new(DachengKnownInt.FromKnown(100),DachengKnownInt.FromKnown(100)));
string dachengProjectionSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(dachengProjection));
if(dachengProjectionSha256!=expected.GetProperty("dachengProjectionSha256").GetString())throw new InvalidDataException("preflight_dacheng_projection_pin");
Record("dachengExistingProjection",new{projectionSha256=dachengProjectionSha256,projection=dachengProjection});
Record("dachengOriginalSources",expected.GetProperty("dachengOriginalFiles"));
// Existing closed consumer inputs only; no Resolve/Select/Draw, cast, clock or owner mutation.
var missileStages=new List<object>();
foreach(int root in new[]{38,39,41})for(int stage=0;stage<MobilePracticeMissileSource.StageCount(root);stage++)
 missileStages.Add(new{root,stage,skill=MobilePracticeMissileSource.StageSkill(root,stage),level=1,count=MobilePracticeMissileSource.MissileCount(root,stage)});
var missile=new{stages=missileStages,waits=new[]{new{root=38,wait=MobilePracticeMissileSource.NextWait(38)},new{root=39,wait=MobilePracticeMissileSource.NextWait(39)}}};
string missileSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(missile));
if(missileSha256!=expected.GetProperty("existingMissileParametersSha256").GetString())throw new InvalidDataException("preflight_existing_missile_parameters_pin");
Record("existingMissileConsumerParameters",new{sha256=missileSha256,parameters=missile});
var fuhuDamage=ConfiguredFuhuL1Parameters.Damage;var ff=fuhuDamage.Factors;
var fuhuConsumer=new{vector=fuhuDamage.Value,x=fuhuDamage.X,z=fuhuDamage.Z,pa=ff[10],pb=ff[11],pc=ff[12],pd=ff[13],px=ff[14]};
string fuhuConsumerSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(fuhuConsumer));
if(fuhuConsumerSha256!=expected.GetProperty("fuhuConsumerParametersSha256").GetString())throw new InvalidDataException("preflight_fuhu_consumer_parameters_pin");
Record("fuhuConsumerParameters",new{sourceSkillId=46,level=1,sha256=fuhuConsumerSha256,parameters=fuhuConsumer});
var mingjing=MingjingSourceConfig.OriginalParameters;string mingjingSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(mingjing));
if(mingjingSha256!=expected.GetProperty("mingjingConsumerParametersSha256").GetString())throw new InvalidDataException("preflight_mingjing_consumer_parameters_pin");
int mingjingRaw=MingjingSourceConfig.RawL1(new(10,10,10,10,10));
int mingjingChance=Jianxia2.BusinessHost.Training.TrainingArithmetic.Probability(new(mingjing.PA,mingjing.PB,mingjing.PC,mingjing.PD,mingjing.PX,0,0,1));
if(mingjingRaw!=expected.GetProperty("mingjingPureInputs").GetProperty("raw").GetInt32()||mingjingChance!=expected.GetProperty("mingjingPureInputs").GetProperty("chance").GetInt32())throw new InvalidDataException("preflight_mingjing_pure_inputs_pin");
Record("mingjingConsumerParameters",new{sourceSkillId=2367,level=1,sha256=mingjingSha256,parameters=mingjing,raw=mingjingRaw,chance=mingjingChance});
Record("mingjingOriginalSources",expected.GetProperty("mingjingOriginalFiles"));
// Original2458 parameters and pure known-witness inputs only; never Resolve/Draw.
var yangyan=YangyanRootCombatArithmetic.OriginalParameters;string yangyanSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(yangyan));
if(yangyanSha256!=expected.GetProperty("yangyanConsumerParametersSha256").GetString())throw new InvalidDataException("preflight_yangyan_consumer_parameters_pin");
int yangyanRaw=Jianxia2.BusinessHost.Training.TrainingArithmetic.Factor(new(new(10,10,10,10,10),yangyan.Coefficients,0,0,1));
int yangyanChance=Jianxia2.BusinessHost.Training.TrainingArithmetic.Probability(new(yangyan.PA,yangyan.PB,yangyan.PC,yangyan.PD,yangyan.PX,0,0,1));
if(yangyanRaw!=expected.GetProperty("yangyanPureInputs").GetProperty("raw").GetInt32()||yangyanChance!=expected.GetProperty("yangyanPureInputs").GetProperty("chance").GetInt32())throw new InvalidDataException("preflight_yangyan_pure_inputs_pin");
Record("yangyanConsumerParameters",new{sourceSkillId=2458,level=1,sha256=yangyanSha256,parameters=yangyan,raw=yangyanRaw,chance=yangyanChance});
Record("yangyanOriginalSources",expected.GetProperty("yangyanOriginalFiles"));
// Original1056/1069 L1 operands and pure witness inputs only; never Resolve/Draw.
var lieyang=new[]{LieyangRootCombatArithmetic.OriginalParameters(1056),LieyangRootCombatArithmetic.OriginalParameters(1069)};
string lieyangSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(lieyang));
if(lieyangSha256!=expected.GetProperty("lieyangConsumerParametersSha256").GetString())throw new InvalidDataException("preflight_lieyang_consumer_parameters_pin");
var lieyangPure=new[]{1056,1069}.Select((id,index)=>{
 var p=lieyang[index];int raw=Jianxia2.BusinessHost.Training.TrainingArithmetic.Factor(new(new(0,0,0,0,0),p.Coefficients,17,31,1));
 int chance=Jianxia2.BusinessHost.Training.TrainingArithmetic.Probability(new(p.PA,p.PB,p.PC,p.PD,p.PX,0,0,1));
 return new{sourceSkillId=id,attack=17,weapon=31,raw,chance};
}).ToArray();
if(JsonSerializer.Serialize(lieyangPure)!=JsonSerializer.Serialize(expected.GetProperty("lieyangPureInputs")))throw new InvalidDataException("preflight_lieyang_pure_inputs_pin");
Record("lieyangConsumerParameters",new{sourceSkillIds=new[]{1056,1069},level=1,sha256=lieyangSha256,parameters=lieyang,pureInputs=lieyangPure});
Record("lieyangOriginalSources",expected.GetProperty("lieyangOriginalFiles"));
// Same original-sealed snapshot already loaded by daxumiL1Row; no Resolve/Draw.
var daxumiParameters=ConfiguredDaxumiL1Parameters.Parameters;
var daxumiConsumer=new{damage=new{vector=daxumiParameters.Damage.Value,factors=daxumiParameters.Damage.Factors},amplifier=new{vector=daxumiParameters.Amplifier.Value,factors=daxumiParameters.Amplifier.Factors}};
string daxumiConsumerSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(daxumiConsumer));
if(daxumiConsumerSha256!=expected.GetProperty("daxumiConsumerParametersSha256").GetString())throw new InvalidDataException("preflight_daxumi_consumer_parameters_pin");
var ddf=daxumiParameters.Damage.Factors;var daf=daxumiParameters.Amplifier.Factors;
int daxumiDamageProbability=Jianxia2.BusinessHost.Training.TrainingArithmetic.Probability(new(ddf[10],ddf[11],ddf[12],ddf[13],ddf[14],100,0,1));
int daxumiAmplifierProbability=Jianxia2.BusinessHost.Training.TrainingArithmetic.Probability(new(daf[10],daf[11],daf[12],daf[13],daf[14],100,0,1));
if(daxumiDamageProbability!=expected.GetProperty("daxumiConsumerPureInputs").GetProperty("damageProbability").GetInt32()||daxumiAmplifierProbability!=expected.GetProperty("daxumiConsumerPureInputs").GetProperty("amplifierProbability").GetInt32())throw new InvalidDataException("preflight_daxumi_consumer_pure_inputs_pin");
Record("daxumiConsumerParameters",new{sourceSkillId=41,level=1,sha256=daxumiConsumerSha256,parameters=daxumiConsumer,damageProbability=daxumiDamageProbability,amplifierProbability=daxumiAmplifierProbability});
// Owned original701/L2 data only; no wrapper Resolve, Draw, actor or AI admission.
var npc701Parameters=MobileNpc701OriginalParameters.Current;string npc701ParametersSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(npc701Parameters));
if(npc701ParametersSha256!=expected.GetProperty("npc701ParametersSha256").GetString()||MobileNpc701OriginalParameters.MasterRowSha256!=expected.GetProperty("npc701MasterRowSha256").GetString())throw new InvalidDataException("preflight_npc701_parameters_pin");
Record("npc701OriginalParameters",new{sourceSkillId=701,level=2,sha256=npc701ParametersSha256,parameters=npc701Parameters,masterRowSha256=MobileNpc701OriginalParameters.MasterRowSha256,scriptSha256=MobileNpc701OriginalParameters.ScriptSha256});
Record("npc701OriginalSources",expected.GetProperty("npc701OriginalFiles"));
// Read only the independently sealed GS35/L1 vector, never construct the
// legacy service or invoke Cast/Tick/persistence replay from this preflight.
var legacyGs35Parameters=LegacyGs35OriginalParameters.Current;string legacyGs35ParametersSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(legacyGs35Parameters));
if(legacyGs35ParametersSha256!=expected.GetProperty("legacyGs35ParametersSha256").GetString()||LegacyGs35OriginalParameters.MasterRowSha256!=expected.GetProperty("legacyGs35MasterRowSha256").GetString())throw new InvalidDataException("preflight_legacy_gs35_parameters_pin");
Record("legacyGs35LiveParameters",new{sourceSkillId=35,level=1,sha256=legacyGs35ParametersSha256,parameters=legacyGs35Parameters,masterRowSha256=LegacyGs35OriginalParameters.MasterRowSha256,replayBound=false});
Record("legacyGs35OriginalSources",expected.GetProperty("legacyGs35OriginalFiles"));
// Static original-only configuration and private-cache preparation. No Resolve,
// item capture, owner, probability/external RNG, or legacy VM-reading API.
RootWeaponCombatArithmetic.ValidateSource();
foreach(var pin in expected.GetProperty("rootWeaponL1Configurations").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 if(id is not(116 or 722)||level!=1)throw new InvalidDataException("preflight_root_weapon_configuration_domain");
 var definition=SourceSkillConfiguration.Current.Require(id);
 if(definition.SourceLine!=pin.GetProperty("masterLine").GetInt32()||definition.RawRowSha256!=pin.GetProperty("masterRowSha256").GetString())throw new InvalidDataException("preflight_root_weapon_master_pin");
 string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 var configuration=RootWeaponSourceConfig.ReadOriginalLiteral(id,level,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(root,"root-weapons",id+".lua")));
 RootWeaponCombatArithmetic.ValidateConfiguration(configuration);
 string configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration));
 if(configurationSha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_root_weapon_configuration_pin:"+id);
 Record("rootWeaponL1Configuration",new{sourceSkillId=id,level,configurationSha256,configuration});
}
// Existing original-pinned parameter owners only. Family2377/190/191 are
// byte witnesses, never additional executable parameter observations.
MeihuaSource.ValidateSource();
WuyingThreeImpactSource.ValidateOriginalSources(Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources"));
foreach(var pin in expected.GetProperty("pinnedDamageL1Parameters").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 if(level!=1)throw new InvalidDataException("preflight_pinned_damage_level");
 var definition=SourceSkillConfiguration.Current.Require(id);
 if(definition.SourceLine!=pin.GetProperty("masterLine").GetInt32()||definition.RawRowSha256!=pin.GetProperty("masterRowSha256").GetString())throw new InvalidDataException("preflight_pinned_damage_master_pin");
 object parameters=id switch {
  2374=>MeihuaSource.Parameters,
  51=>IndraRootCombatArithmetic.Parameters,
  42 or 188 or 189=>WuyingThreeImpactSource.DamageParameters(id),
  _=>throw new InvalidDataException("preflight_pinned_damage_source_domain")
 };
 string parameterSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameters,parameters.GetType()));
 if(parameterSha256!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_pinned_damage_parameters_pin:"+id);
 Record("pinnedDamageL1Parameters",new{sourceSkillId=id,level,parameterSha256,parameters});
}
// Existing private original L1 caches; state_vertigo remains a record witness.
// No legacy VM API, state application, child dispatch, Resolve or RNG.
BawangSource.ValidateSource();_=BawangSource.Parameters;LiuheSource.ValidateSource();
foreach(var pin in expected.GetProperty("beggarL1Configurations").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 if(id is not(107 or 110)||level!=1)throw new InvalidDataException("preflight_beggar_configuration_domain");
 var definition=SourceSkillConfiguration.Current.Require(id);
 if(definition.SourceLine!=pin.GetProperty("masterLine").GetInt32()||definition.RawRowSha256!=pin.GetProperty("masterRowSha256").GetString())throw new InvalidDataException("preflight_beggar_master_pin");
 string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),script=File.ReadAllBytes(Path.Combine(root,id==107?"bawang":"liuhe",id+".lua"));
 object typed=id==107?BawangSourceConfig.ReadOriginalLiteral(id,level,helper,script):LiuheSourceConfig.ReadOriginalLiteral(id,level,helper,script);
 var configuration=id==107?(TumoSourceConfiguration)typed:((LiuheL1Parameters)typed).Configuration;
 string configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration)),typedSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(typed,typed.GetType()));
 if(configurationSha256!=pin.GetProperty("configurationSha256").GetString()||typedSha256!=pin.GetProperty("typedSha256").GetString())throw new InvalidDataException("preflight_beggar_configuration_pin:"+id);
 Record("beggarL1Configuration",new{sourceSkillId=id,level,configurationSha256,typedSha256,configuration,typed});
}
// Existing original NPC-primary parameter sources only; no monster AI,
// snapshot capture, Resolve, child/missile dispatch or probability/RNG call.
QiongtuRootCombatArithmetic.ValidateSource();GunsaoRootCombatArithmetic.ValidateSource();
foreach(var pin in expected.GetProperty("monsterStickL1Configurations").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 if(id is not(2336 or 2337)||level!=1)throw new InvalidDataException("preflight_monster_stick_configuration_domain");
 var definition=SourceSkillConfiguration.Current.Require(id);
 if(definition.SourceLine!=pin.GetProperty("masterLine").GetInt32()||definition.RawRowSha256!=pin.GetProperty("masterRowSha256").GetString())throw new InvalidDataException("preflight_monster_stick_master_pin");
 string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),script=File.ReadAllBytes(Path.Combine(root,id==2336?"qiongtu":"gunsao",id+".lua"));
 var configuration=id==2336?QiongtuSourceConfig.ReadOriginalLiteral(id,level,helper,script):GunsaoSourceConfig.ReadOriginalLiteral(id,level,helper,script);
 if(id==2336)QiongtuRootCombatArithmetic.ValidateConfiguration(configuration);else GunsaoRootCombatArithmetic.ValidateConfiguration(configuration);
 var parameters=SourceDamageMonsterParameters.Parse(configuration);
 string configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration)),parameterSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameters));
 if(configurationSha256!=pin.GetProperty("configurationSha256").GetString()||parameterSha256!=pin.GetProperty("parameterSha256").GetString())throw new InvalidDataException("preflight_monster_stick_configuration_pin:"+id);
 Record("monsterStickL1Configuration",new{sourceSkillId=id,level,configurationSha256,parameterSha256,configuration,parameters});
}
// Ten existing group/L1 source consumers only. Do not initialize the aggregate
// BladeRootCombatDefinitions or call Evaluate/Resolve, child scheduling or RNG.
foreach(var pin in expected.GetProperty("bladeGroupL1Configurations").EnumerateArray()) {
 int id=pin.GetProperty("sourceSkillId").GetInt32(),level=pin.GetProperty("level").GetInt32();
 string group=pin.GetProperty("group").GetString()!;
 string ownedGroup=id switch {2359=>"tumo",2360=>"wubu",30=>"dacheng",24=>"zhanmo",27=>"ranmu",25=>"fengmo",28 or 1910=>"wuchang",31 or 172=>"damo",_=>throw new InvalidDataException("preflight_blade_group_skill_domain")};
 if(level!=1||group!=ownedGroup)throw new InvalidDataException("preflight_blade_group_level_or_group_domain");
 var definition=SourceSkillConfiguration.Current.Require(id);
 if(definition.SourceLine!=pin.GetProperty("masterLine").GetInt32()||definition.RawRowSha256!=pin.GetProperty("masterRowSha256").GetString())throw new InvalidDataException("preflight_blade_group_master_pin");
 string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
 var configuration=TumoSourceConfig.ReadOriginalLiteral(group,id,level,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(root,group,id+".lua")));
 // The old BladeRootFactor guard is damage-row-only, not a full-record guard.
 // The configuration SHA below independently seals every emitted record.
 string typedGuard;
 switch(id) {
  case 2359: case 2360: _=BladeRootFactor.Parse(configuration);typedGuard="BladeRootFactor.Parse";break;
  case 30: _=DachengPassiveSource.Parse(configuration);typedGuard="DachengPassiveSource.Parse";break;
  case 24: _=ZhanmoRootFactor.Parse(configuration);typedGuard="ZhanmoRootFactor.Parse";break;
  case 27: _=RanmuRootFactor.Parse(configuration);typedGuard="RanmuRootFactor.Parse";break;
  case 25: _=FengmoRootFactor.Parse(configuration);typedGuard="FengmoRootFactor.Parse";break;
  case 28: _=WuchangRootFactor.Parse(configuration);typedGuard="WuchangRootFactor.Parse";break;
  case 31: _=DamoRootFactor.Parse(configuration);typedGuard="DamoRootFactor.Parse";break;
  case 1910: case 172:
   if(id==1910)WuchangRootFactor.ValidateNextConfiguration(configuration);else DamoRootFactor.ValidateNextConfiguration(configuration);
   var parameters=SourceDamageLifeParameters.Parse(configuration.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"&&r.Value.StartsWith("damage_life,",StringComparison.Ordinal)));
   if(parameters.Maximum!=0)throw new NotSupportedException(id==1910?"wuchang_next_factor_cap_not_admitted":"damo_next_factor_cap_not_admitted");
   typedGuard=id==1910?"WuchangRootFactor.ValidateNextConfiguration+SourceDamageLifeParameters.Parse":"DamoRootFactor.ValidateNextConfiguration+SourceDamageLifeParameters.Parse";break;
  default:throw new InvalidDataException("preflight_blade_group_typed_domain");
 }
 string configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration));
 if(configurationSha256!=pin.GetProperty("configurationSha256").GetString())throw new InvalidDataException("preflight_blade_group_configuration_pin:"+id);
 Record("bladeGroupL1Configuration",new{group,sourceSkillId=id,level,configurationSha256,typedGuard,configuration});
}
foreach(var assembly in new[]{typeof(MobileMapDefinition).Assembly,typeof(RuntimeSkillCostSource).Assembly}) {
 foreach(var name in assembly.GetManifestResourceNames().Where(n=>n.StartsWith("MobileMapPolicy.")||n.StartsWith("MobilePortalPolicy.")||n.StartsWith("SourceItems.FullConfiguration")||n.StartsWith("SourceSkills.")||n=="MobileSkillRuntime.ExecutionTemplates"||n.StartsWith("ConfiguredChildLevels.")||n.StartsWith("ConfiguredRootLevels."))) {
 using var stream=assembly.GetManifestResourceStream(name)!; using var memory=new MemoryStream(); stream.CopyTo(memory);Record("deployedResource",new {name,bytes=memory.Length,sha256=Hash(memory.ToArray())});
 }
}
Record("complete",new{status="pass",scope="readonly configuration preflight; no gameplay/store/listener/RNG/Lua execution"});
