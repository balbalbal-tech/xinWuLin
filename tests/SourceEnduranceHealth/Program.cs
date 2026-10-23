using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTestMap;
using System.Security.Cryptography;
using System.Text;
int checks=0;
void Check(bool b,string code){if(!b)throw new Exception(code);checks++;}
void Reject(Action a,string code){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception(code);}
var d=SourceTargetHealth.Descriptor;var health=MobileBladeRootEnduranceContract.TargetHealth;
var bytes=CombatTestMapCatalog.ReadVerified(Path.Combine(AppContext.BaseDirectory,"CombatTestMap/Resources/npcs.original.txt"),d.SourceBytes,d.SourceSha256);
var source=GsNpcTemplateCatalog.Parse(bytes);var row=source.RequireUniqueSpawnTemplate(d.TemplateKey);
int originalHp=int.Parse(row.Cells[d.Column-1],System.Globalization.CultureInfo.InvariantCulture);
Check(row.PhysicalLine==d.PhysicalLine&&row.RawRowSha256==d.RowSha256&&source.Headers[d.Column-1]==d.Header,"actual_source_proof");
Check(health.BaseHp==originalHp&&health.MaxHp==originalHp&&health.Multiplier==1,"actual_source_no_multiplier");
Check(health.Id.EndsWith(SourceTargetHealth.ConfigurationSha256,StringComparison.Ordinal)&&health.Version==2,"source_identity");
var adapters=OrdinaryGsTemplateAdapters.Load(AppContext.BaseDirectory);
var root=New_CanonicalCreatureState.RequireTemplateContract(8,28732).Template;
var bound=adapters.Resolve(root)!;
Check(OrdinaryGsTemplateAdapters.InitialHp(bound,health)==originalHp,"root_actual_source_hp");
foreach(var target in MobileBladeEnduranceCampContract.TargetCatalog)
{
 var clone=New_CanonicalCreatureState.SelectEnduranceCampSpawn(root,target.SpawnId);var binding=adapters.Resolve(clone)!;
 Check(binding.Source.RawRowSha256==row.RawRowSha256&&OrdinaryGsTemplateAdapters.InitialHp(binding,health)==originalHp,"all_targets_same_source_not_global_override");
}
Reject(()=>OrdinaryGsTemplateAdapters.InitialHp(bound with{BaseHp=originalHp+1},health),"changed_source_hp");
Reject(()=>OrdinaryGsTemplateAdapters.InitialHp(bound with{Source=new GsNpcTemplateRow(row.PhysicalLine,row.Cells.ToArray(),[1,2,3])},health),"changed_row");
var oldHealth=new MobileBladeTargetHealthPolicy("NEW-single28732-test144x10-v1",1,144,10,1440);
Check(!MobileBladeRootEnduranceContract.IsTargetHealthValid(oldHealth),"old_health_shape");
Reject(()=>OrdinaryGsTemplateAdapters.InitialHp(bound,oldHealth),"old_multiplier_rejected");
using(var stream=typeof(SourceTargetHealth).Assembly.GetManifestResourceStream(SourceTargetHealth.ResourceName)!)
{
 using var mem=new MemoryStream();stream.CopyTo(mem);var config=mem.ToArray();Check(SourceTargetHealth.Parse(config)==d,"pinned_config");config[config.Length/2]^=1;Reject(()=>SourceTargetHealth.Parse(config),"bad_config_pin");
}
int count=0;
foreach(var old in BladeRootEnduranceDefinitions.Catalog45All.Where(x=>MobileSkillRuntimeConfiguration.Current.Rows.Any(r=>r.SourceSkillId==x.SourceSkillId)))
{
 var current=MobileSkillCostDomains.Upgrade(old);var entry=MobileSkillRuntimeConfiguration.Current.Rows.Single(r=>r.SourceSkillId==old.SourceSkillId&&r.Level==old.Level);
 var oldDigest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"startup-resource-domain-v2|base={old.ConfigurationDigest}|content={MobileSkillCostDomains.SourceDigest}|script={entry.Source.Sha256}|line={entry.TableLineSha256}|kind={entry.Cost.ConsumerKind}|field={entry.Cost.SourceField}|cost={entry.Cost.Amount}|effective-table={MobileSkillRuntimeConfiguration.Current.EffectiveGasTable.Sha256}"))));
 Check(MobileBladeObserverContract.IsDefinitionValid(current),"client_full_definition");
 var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.PolicyIdFor(current),PolicyVersion=MobileBladeObserverContract.VersionFor(current),PublicationId=new string('a',32),ObserverCharacterId=1,ObserverGeneration=1,ObserverMovementSession=new string('b',32),MapId=8,RuntimeMode=MobileBladeRootEnduranceContract.RuntimeMode,CasterUid=2,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=new string('c',32),TargetUid=28732,TargetCreationGeneration=1,CastSerial=1,CastInstance=(2UL<<32)|1,Definition=current,TargetHealth=health,MaximumHp=originalHp};
 Check(MobileBladeObserverContract.IsStartValid(start),"client_full_observer_start");
 Check(!MobileBladeObserverContract.IsStartValid(start with{TargetHealth=oldHealth,MaximumHp=1440}),"client_old_observer_health");
 Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=current with{ConfigurationDigest=oldDigest}}),"client_old_observer_definition");
 Check(current==BladeRootEnduranceDefinitions.All.Single(x=>x.SourceSkillId==old.SourceSkillId),"host_current_catalog");
 Check(MobileSkillCostDomains.MatchesWorldDefinition(current,MobileBladeRootEnduranceContract.RuntimeMode),"client_current_domain");
 Check(!MobileSkillCostDomains.MatchesWorldDefinition(current with{ConfigurationDigest=oldDigest},MobileBladeRootEnduranceContract.RuntimeMode),"old_actual_definition_rejected");
 Check(!MobileSkillCostDomains.MatchesWorldDefinition(old,MobileBladeRootEnduranceContract.RuntimeMode),"historical_template_not_authority");
 Check(MobileSkillCostDomains.RequireCost(current)==entry.Cost,"cost_unchanged");count++;
}
Check(count==MobileSkillRuntimeConfiguration.Current.Rows.Count,"all_entries_exact");
Check(MobileAggregatedQiRecoveryWireContract.MatchesCatalog(BladeRootEnduranceDefinitions.All,MobileBladeRootEnduranceContract.RuntimeMode),"four_qi_current_catalog");
var hit=new MobileBladeRootImpactWitness{CastSerial=1,CastInstance=1,DefinitionId=BladeRootEnduranceDefinitions.All.Single(x=>x.SourceSkillId==35).DefinitionId,TargetUid=28732,TargetCreationGeneration=1,Ordinal=1,AttackResult=2,Damage=1,HpBefore=originalHp,HpAfter=originalHp-1,MaximumHp=originalHp,TargetHealth=health};
Check(MobileBladeRootEnduranceContract.IsWitnessShapeValid(hit)&&MobileBladeEnduranceCampContract.IsWitnessShapeValid(hit),"source_hp_witness");
Check(!MobileBladeRootEnduranceContract.IsWitnessShapeValid(hit with{MaximumHp=1440,TargetHealth=oldHealth})&&!MobileBladeEnduranceCampContract.IsWitnessShapeValid(hit with{HpBefore=originalHp+1}),"old_or_over_source_hp_witness");
var state=new OnlineState();MobileBladeRootCombatPolicy.Open(state,false,endurance:true);
Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)&&state.MobileTumoWorld!.Version==57,"new_world_only");
var marker=state.MobileTumoWorld!;state.MobileTumoWorld=marker with{Version=56};Check(!MobileBladeRootCombatPolicy.WorldEnabled(state),"old_marker_rejected");
Reject(()=>MobileBladeRootCombatPolicy.Open(state,true,endurance:true),"old_marker_open_rejected");
state.MobileTumoWorld=marker with{Policy="new-mobile-blade-root-endurance-25-8-v1"};Check(!MobileBladeRootCombatPolicy.WorldEnabled(state),"old_mode_rejected");
// Only a newly created isolated empty-world save. No old user's archive is read.
string directory=Path.Combine(Path.GetTempPath(),"source-endurance-health-"+Guid.NewGuid().ToString("N"));
using(var store=new BusinessStore(directory,bladeRootEnduranceEnabled:true))
 Check(store.State.MobileTumoWorld?.Version==57&&MobileBladeRootCombatPolicy.EnduranceWorldEnabled(store.State),"fresh_real_store_source_domain");
byte[] saved=File.ReadAllBytes(Path.Combine(directory,"business-world.json"));
using(var store=new BusinessStore(directory,bladeRootEnduranceEnabled:true))
 Check(MobileBladeRootCombatPolicy.HealthPolicy(store.State)==health,"new_save_reopen_same_source_policy");
Check(saved.SequenceEqual(File.ReadAllBytes(Path.Combine(directory,"business-world.json"))),"reopen_does_not_rewrite");
if(args.Length!=2)throw new ArgumentException("actual_pak_and_navigation_paths_required");
checks+=ProjectedRuntimeCases.Run(args[0],args[1]);
Console.WriteLine($"PASS {checks}; {count} source-health definitions; original HP {originalHp}; managed projected roots; no listener/GS executable/game/old-save");
