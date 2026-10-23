using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessScripts;
using Jianxia2.GS;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
void Reject(Action run,string why){try{run();}catch(InvalidDataException){checks++;return;}catch(InvalidOperationException){checks++;return;}throw new Exception(why);}
if(args.Length!=2)throw new ArgumentException("actual_pak_and_navigation_paths");
var d=SourceTargetDefense.Descriptor;var adapters=OrdinaryGsTemplateAdapters.Load(AppContext.BaseDirectory);
var root=New_CanonicalCreatureState.RequireTemplateContract(8,28732).Template;var binding=adapters.Resolve(root)!;
var slots=OrdinaryGsTemplateAdapters.InitialDefense(binding);Check(slots.SequenceEqual(SourceTargetDefense.InitialWrites),"actual_row_projection");
Check(slots.Single(x=>x.AttributeIndex==0x1b).Value==4&&slots.Single(x=>x.AttributeIndex==0x1a).Value==0&&slots.Single(x=>x.AttributeIndex==0x9e).Value==3&&slots.Single(x=>x.AttributeIndex==0x9d).Value==4,"original_four_distinct_slots");
var data=Jianxia2.BusinessHost.CombatTestMap.CombatTestMapCatalog.ReadVerified(Path.Combine(AppContext.BaseDirectory,"CombatTestMap/Resources/npcs.original.txt"),d.SourceBytes,d.SourceSha256);
var parsed=Jianxia2.BusinessHost.CombatTestMap.GsNpcTemplateCatalog.Parse(data);var actual=parsed.RequireUniqueSpawnTemplate(d.TemplateKey);
Check(actual.RawRowSha256==d.RowSha256&&actual.PhysicalLine==d.PhysicalLine,"actual_full_table_row");
foreach(var col in d.Columns)Check(parsed.Headers[col.Column-1]==col.Header&&actual.Cells[col.Column-1]==col.Value,"actual_column_value_and_header");
var cells=actual.Cells.ToArray();cells[20]="4";
Reject(()=>OrdinaryGsTemplateAdapters.InitialDefense(binding with{Source=new(actual.PhysicalLine,cells,Encoding.Latin1.GetBytes(Encoding.Latin1.GetString(data).Split('\n')[actual.PhysicalLine-1].TrimEnd('\r')))}),"altered_cell_rejected");
Reject(()=>OrdinaryGsTemplateAdapters.InitialDefense(binding with{TemplateKey="other"}),"different_source_not_global_override");
Reject(()=>OrdinaryGsTemplateAdapters.InitialDefense(binding with{Source=new(actual.PhysicalLine,actual.Cells.ToArray(),[1,2,3])}),"wrong_row_pin");
Check(SourceTargetDefense.Project([-1,65536,32768,-65537]).Select(x=>x.Value).SequenceEqual(new[]{-1,0,-32768,-1}),"source_low16_signed_not_clamped");
using(var stream=typeof(SourceTargetDefense).Assembly.GetManifestResourceStream(SourceTargetDefense.ResourceName)!){using var m=new MemoryStream();stream.CopyTo(m);var b=m.ToArray();Check(SourceTargetDefense.Parse(b).RowSha256==d.RowSha256,"pinned_descriptor");b[^2]^=1;Reject(()=>SourceTargetDefense.Parse(b),"changed_descriptor");}
var pakBytes=File.ReadAllBytes(args[0]);Check(Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant()==TransferWorldCatalog.PackageSha256,"actual_pak");var pak=new Recovered_KapkArchive(pakBytes);
byte[] Read(byte[] path){if(!pak.TryFind(path,out var e)||e.DecodedSize>65536)throw new InvalidDataException("source_entry");return pak.Extract(e);}
var mapList=Read("\\maps\\map_list.ini"u8.ToArray());var original=Read("\\maps\\worldset_1.ini"u8.ToArray());var lines=new List<string>{"[WorldList]"};bool section=false;
foreach(var line in Encoding.Latin1.GetString(original).Split(['\r','\n'])){if(line.StartsWith('[')){section=line=="[WorldList]";continue;}if(section&&line.StartsWith("World_105=",StringComparison.Ordinal))lines.Add(line);}
var nav=MetricNavigation.Load(args[1],MobileMapDefinition.Resolve(8,true));
using var worlds=New_MobileWorldRegionSet.Load(mapList,Encoding.Latin1.GetBytes(string.Join('\n',lines)),1,[1],[new(nav,Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DDB8AECEF72E776F72")))]);
var world=worlds.FindBySourceMapId(105)!;var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1,ordinaryNpcCapacity:30);using var registry=pool.CreateRegistry(nav,1);
DaxumiTargetDefenseSnapshot? example=null;
foreach(var template in new[]{root}.Concat(MobileBladeEnduranceCampContract.TargetCatalog.Select(t=>New_CanonicalCreatureState.SelectEnduranceCampSpawn(root,t.SpawnId))))
{
 var point=projection.Classify(nav,new(template.X,template.Z))??throw new Exception("actual_projection");
 using var creature=new New_CanonicalCreatureState(template,InstGuid.Create(1,8,1),world,TimeProvider.System,point.ClassifiedNativeX,point.ClassifiedNativeY,0,registry,sourceProjection:projection,targetHealth:MobileBladeRootEnduranceContract.TargetHealth,gsAdapters:adapters);
 var before=creature.Capture();var lease=creature.PrepareCombatHealth(before.CreationIdentity,before.Revision);
 var snapshot=creature.CaptureDaxumiTargetDefense(lease,new string('a',32),1);example??=snapshot;
 DaxumiRootCombatArithmetic.ValidateDefense(snapshot);Check(snapshot.FixedDefense1a==0&&snapshot.ExternalPercent9e==3&&snapshot.InternalPercent9d==4,"actual_live_target_source_defense");
 Check(snapshot.SourceRowSha256==d.RowSha256&&snapshot.SourceDescriptorSha256==SourceTargetDefense.ConfigurationSha256,"actual_live_provenance");
 creature.ValidateDaxumiTargetDefense(lease,snapshot,new string('a',32),1,true);checks++;
 Reject(()=>creature.ValidateDaxumiTargetDefense(lease,snapshot with{FixedDefense1a=4},new string('a',32),1,true),"immutable_instance_snapshot");
 Reject(()=>creature.ValidateDaxumiTargetDefense(lease,snapshot,new string('b',32),1,true),"session_stale");
 Reject(()=>creature.ValidateDaxumiTargetDefense(lease,snapshot,new string('a',32),2,true),"creation_stale");
}
var good=example!;
foreach(var bad in new[]{good with{Version=1},good with{PolicyId="NEW-root1183-target-defense-snapshot-v1"},good with{FixedDefense1a=4,ExternalPercent9e=3,InternalPercent9d=3},good with{SourceRowSha256=new string('0',64)},good with{SourceDescriptorSha256=null},good with{Uid=1}})Reject(()=>DaxumiRootCombatArithmetic.ValidateDefense(bad),"old_or_forged_defense");
var roundtrip=JsonSerializer.Deserialize<DaxumiTargetDefenseSnapshot>(JsonSerializer.Serialize(good))!;DaxumiRootCombatArithmetic.ValidateDefense(roundtrip);Check(roundtrip==good,"stored_snapshot_roundtrip");
var oldJson=System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(good))!.AsObject();oldJson.Remove("SourceDescriptorSha256");
try{_=JsonSerializer.Deserialize<DaxumiTargetDefenseSnapshot>(oldJson.ToJsonString());throw new Exception("old_json_missing_proof_accepted");}catch(JsonException){checks++;}
var targetDefinition=BladeRootEnduranceDefinitions.All.Single(x=>x.SourceSkillId==41);Check(MobileBladeObserverContract.IsDefinitionValid(targetDefinition),"client_current41_definition");
foreach(bool endurance in new[]{false,true})foreach(var current in (endurance?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All)){Check(MobileSkillCostDomains.MatchesDefinition(current),"all26_exact_current_definitions");}
foreach(bool endurance in new[]{false,true})foreach(var entry in MobileSkillRuntimeConfiguration.Current.Rows)
{
 var old=(endurance?BladeRootEnduranceDefinitions.Catalog45All:BladeRootCombatDefinitions.Catalog45All).Single(x=>x.SourceSkillId==entry.SourceSkillId);var current=MobileSkillCostDomains.Upgrade(old);
 string hp=endurance?"|source-health="+SourceTargetHealth.ConfigurationSha256:"";
 string oldDigest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"startup-resource-domain-v2|base={old.ConfigurationDigest}|content={MobileSkillCostDomains.SourceDigest}|script={entry.Source.Sha256}|line={entry.TableLineSha256}|kind={entry.Cost.ConsumerKind}|field={entry.Cost.SourceField}|cost={entry.Cost.Amount}|effective-table={MobileSkillRuntimeConfiguration.Current.EffectiveGasTable.Sha256}{hp}"))));
 Check((current.ConfigurationDigest==oldDigest)==(entry.SourceSkillId!=41),"only41_definition_changes");
 if(entry.SourceSkillId==41)Check(!MobileBladeObserverContract.IsDefinitionValid(current with{ConfigurationDigest=oldDigest}),"old41_definition_rejected");
}
// Actual existing source weapon projection, no fake target/world capability.
const uint seed=12345,creation=6789;var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate,seed,creation);
var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var attack=SourceAttack.Project(new(5,0,attrs,new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var caster=new LuohanMagicAttackSnapshot(1,1,23456,23456,2,1,seed,creation,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attrs,attack.Physical,attack.Magic);
int hits=0;
for(uint p=0;p<256;p++)
{
 var trace=Type1PrimaryExecutionPlan.Require(41,1).Resolve(caster,MobileBladeRootEnduranceContract.TargetHealth.MaxHp,p,12345,MobileBladeRootEnduranceContract.TargetHealth,MobileDachengPassiveContract.Grant,good);
 if(trace.Outcome!="hit")continue;hits++;Check(trace.DrawCount==6,"unchanged_amplifier_factor_rng_order");var magic=trace.MagicAttack!;Check(magic.DaxumiAmplifier!.GroupPercent==magic.DaxumiAmplifier.ResolvedZ*good.ExternalPercent9e,"source_9e_amplifier_no_divide");
 Check(magic.Type1Settlement!.Defense.Fixed==0,"source_1a_not_physical_1b");
 var settlement=magic.Type1Settlement;int expectedPercent=checked(good.InternalPercent9d*settlement.PreDefense*100/10000);Check(settlement.Defense.Percent==expectedPercent&&settlement.Defense.Residual==settlement.PreDefense-Math.Clamp(expectedPercent,0,settlement.PreDefense),"source_9d_integer_formula");
}
Check(hits>0,"actual_source_damage_hits");
foreach(var mode in new[]{0,1,2})
{
 string dir=Path.Combine(Path.GetTempPath(),"source-defense-"+Guid.NewGuid().ToString("N"));
 using(var store=new BusinessStore(dir,bladeRootCombatEnabled:mode==0,bladeRootFieldEnabled:mode==1,bladeRootEnduranceEnabled:mode==2))Check(store.State.MobileTumoWorld?.Version==58+mode,"new_store_version");
 var saved=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));
 using(var store=new BusinessStore(dir,bladeRootCombatEnabled:mode==0,bladeRootFieldEnabled:mode==1,bladeRootEnduranceEnabled:mode==2))Check(MobileBladeRootCombatPolicy.WorldEnabled(store.State),"fresh_reopen");Check(saved.SequenceEqual(File.ReadAllBytes(Path.Combine(dir,"business-world.json"))),"save_unchanged");
 var state=new OnlineState();MobileBladeRootCombatPolicy.Open(state,false,field:mode==1,endurance:mode==2);state.MobileTumoWorld=state.MobileTumoWorld! with{Version=mode==0?54:mode==1?55:57};Reject(()=>MobileBladeRootCombatPolicy.Open(state,true,field:mode==1,endurance:mode==2),"old_save_marker_rejected");
}
Console.WriteLine($"PASS {checks}; 29 actual target snapshots; source slots1b4/9e3/1a0/9d4; no game/listener/old-save");
