using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length is not(2 or 3))throw new ArgumentException("read-only-generated-test-fixture source-root");
string fixture=Path.GetFullPath(args[0]),root=Path.GetFullPath(args[1]);byte[] original=File.ReadAllBytes(fixture);int checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
OnlineState Clone(OnlineState state)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
var historical=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
if(args.Length==3)
{
 if(args[2]!="--expect-cross-config-rejection")throw new ArgumentException("negative mode");
 Check(!MobileBladeRootCombatPolicy.WorldEnabled(historical),"different startup identity not accepted as current world");
 bool denied=false;try{BusinessStore.Validate(historical);}catch(InvalidDataException e){denied=true;Console.WriteLine("EXPECTED_CROSS_CONFIG_ERROR "+e.Message);}
 Check(denied&&original.SequenceEqual(File.ReadAllBytes(fixture)),"cross config cold read fails without migration or write");Console.WriteLine("FINALPASS CrossConfigurationRejection "+checks);return;
}
BusinessStore.Validate(historical);int catalog=MobileBladeRootCombatPolicy.CatalogVersion(historical);Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(historical)&&catalog==46,"current fresh-world fixture exact catalog46");
foreach(var receipt in historical.MobileTumoCasts!.Values.SelectMany(l=>l.Casts))Check(MobileTumoDemoPolicy.DefinitionFor(historical,receipt).ManaCost==receipt.ManaCost,"current receipt decoded at configured cost");
var nav=MetricNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
var east=MetricNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileMapDefinition.Resolve(25,true));
var west=MetricNavigation.Load(Path.Combine(root,"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"),MobileMapDefinition.Resolve(8,true));
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
// Live registry is an isolated finite original-map25 owner; no TCP/target simulation is claimed here.
using var worlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(nav,eastWor)]);
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
foreach(int display in new[]{11793,11798})
{
 var initial=Clone(historical);
 uint fixturePlayer=initial.MobileTumoCasts!.Single().Key;
 Check(MobileTumoEquipmentPolicy.View(initial,fixturePlayer) is{Approved:true,Type:1005},"actual fixture already equipped original glove1005");
 string directory=Path.Combine(Path.GetDirectoryName(fixture)!,"transaction-"+display+"-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);string file=Path.Combine(directory,"business-world.json");File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(initial,BusinessStore.Json));
 using(var store=new BusinessStore(directory,permittedWorlds:Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:new Dictionary<uint,MetricNavigation>{{25,east},{8,west}},bladeRootEnduranceEnabled:true))
 {
  uint id=store.State.MobileTumoCasts!.Single().Key;var state=store.State;var resources=state.MobileMetricRecords[id].Resources;int before=resources.Mp;
  var definition=BladeRootEnduranceDefinitions.Find(display,catalog)!;
  var debit=MobileSkillCostDomains.DomainFor(definition.DefinitionId) is{} domain?ConfiguredSkillManaDebit.RequireDomain(domain,MobileSkillCostDomains.SourceDigest,definition.SourceSkillId,display,1,definition.ManaCost):ConfiguredSkillManaDebit.Require(definition.SourceSkillId,display,1,definition.ManaCost,true);
  Check(definition.ManaCost==debit.Cost,"Host definition and trusted runtime token use same bound cost");
  using var registry=pool.CreateRegistry(nav,2);using var membership=registry.CreateTypedRegionMembership(worlds.FindBySourceMapId(100)!,NewRegionObserverDomain.DisabledForFiniteAvatarDeployment);
  var origin=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);Check(MetricProjection.TryBusinessMirror(origin,nav.Map,out var mirror),"runtime test owner mirror");
  var handle=registry.PrepareMetric(new("mana-v2-txn",id.ToString(),1,"player",id,resources.Hp,resources.MaxHp,mirror.XQ16,mirror.YQ16),origin,new(1,0),1,new(resources.Hp,resources.MaxHp,before,resources.MaxMp,100,100));registry.BindPlayerConnection(handle,new object(),1);registry.Publish(handle);
  var low=registry.PrepareMetric(new("startup-low-mp",(id+1000).ToString(),1,"player",id+1000,resources.Hp,resources.MaxHp,mirror.XQ16,mirror.YQ16),origin,new(1,0),1,new(resources.Hp,resources.MaxHp,debit.Cost-1,resources.MaxMp,100,100));registry.BindPlayerConnection(low,new object(),1);registry.Publish(low);
  var lowBefore=registry.CaptureMetric(low);bool insufficient=false;try{registry.PrepareConfiguredSkillMana(low,lowBefore.RootRevision,debit.Cost-1,resources.MaxMp,debit);}catch(InvalidOperationException){insufficient=true;}
  Check(insufficient&&registry.CaptureMetric(low)==lowBefore,"insufficient configured MP rejects without mutation");registry.Retire(low);
  var captured=registry.CaptureMetric(handle);var prepared=registry.PrepareConfiguredSkillMana(handle,captured.RootRevision,before,resources.MaxMp,debit);
  var proposal=Clone(state);string operation=new('A',64),request=new('B',64),epoch=state.MobileTumoCasts![id].Casts.Last().TargetSessionEpoch!;uint serial=checked(state.MobileTumoCasts[id].Casts.Max(c=>c.Serial)+1);long now=MobileTumoDemoPolicy.MaximumAcceptedMs(proposal,id)+100000;
  foreach(var bad in new[]{definition with{ManaCost=definition.ManaCost+1},definition with{ConfigurationDigest=new string('0',64)},definition with{SourceSkillId=definition.SourceSkillId+100000}})
  {
   var untouched=JsonSerializer.SerializeToUtf8Bytes(proposal,BusinessStore.Json);bool denied=false;
   try{MobileTumoDemoPolicy.StageAccept(proposal,id,proposal.AdventurePlayers[id].CharacterGeneration,operation,request,serial,now,before,resources.MaxMp,1,bad,epoch,28732);}catch(InvalidDataException e){denied=e.Message=="blade_action_cast_definition";}
   Check(denied,"forged cost/source/configuration digest rejected by actual server definition authority");
   Check(untouched.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(proposal,BusinessStore.Json))&&registry.CaptureMetric(handle).Resources.Mp==before,"forged definition cannot mutate proposal or live resources");
  }
  var accepted=MobileTumoDemoPolicy.StageAccept(proposal,id,proposal.AdventurePlayers[id].CharacterGeneration,operation,request,serial,now,before,resources.MaxMp,1,definition,epoch,28732);
  BusinessStore.Validate(proposal);Check(accepted.MpAfter==before-definition.ManaCost&&registry.CaptureMetric(handle).Resources.Mp==before,"staging does not debit live runtime");
  byte[] diskBefore=File.ReadAllBytes(file);store.BeforeReplace=()=>throw new IOException("test definite before replace");bool failed=false;
  try{store.CommitMobileTumoCastProposal(proposal,()=>throw new Exception("must not publish"),()=>registry.ValidateMetricMana(prepared));}catch(IOException){failed=true;}
  Check(failed&&diskBefore.SequenceEqual(File.ReadAllBytes(file))&&registry.CaptureMetric(handle).Resources.Mp==before&&!store.WholeTransitionUnpublished,"failed durable commit leaves file and runtime unchanged");store.BeforeReplace=null;
  store.CommitMobileTumoCastProposal(proposal,()=>{state.MobileMetricRecords=proposal.MobileMetricRecords;state.MobileTumoCasts=proposal.MobileTumoCasts;state.AdventurePlayers=proposal.AdventurePlayers;state.Gameplay=proposal.Gameplay;},()=>registry.ValidateMetricMana(prepared));
  Check(registry.CaptureMetric(handle).Resources.Mp==before,"durable replacement precedes live debit");registry.ApplyMetricMana(prepared);
  Check(registry.CaptureMetric(handle).Resources.Mp==accepted.MpAfter&&state.MobileMetricRecords[id].Resources.Mp==accepted.MpAfter,"real committed store and live registry consume same startup configured cost");
  var reloaded=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(file),BusinessStore.Json)!;BusinessStore.Validate(reloaded);Check(MobileTumoDemoPolicy.DefinitionFor(reloaded,accepted)==definition,"cold receipt resolves exact version and digest");
  var replay=MobileTumoDemoPolicy.StageAccept(reloaded,id,reloaded.AdventurePlayers[id].CharacterGeneration,operation,request,serial,now,before,resources.MaxMp,1,definition,epoch,28732);Check(replay==accepted&&reloaded.MobileMetricRecords[id].Resources.Mp==accepted.MpAfter,"same operation replay preserves original receipt without another debit");
  bool twice=false;try{registry.ApplyMetricMana(prepared);}catch(InvalidOperationException){twice=true;}Check(twice,"live CAS rejects replay apply");
  Console.WriteLine($"CATALOG {catalog} COST {definition.ManaCost} STORE_AND_RUNTIME_COMMIT_PASS SKILL {definition.SourceSkillId}");
 }
 // Keep all newly generated transaction evidence.
}
Check(SHA256.HashData(original).SequenceEqual(SHA256.HashData(File.ReadAllBytes(fixture))),"historical test fixture remained byte identical");
Console.WriteLine("FINALPASS RuntimeSkillConfigurationTransactions "+checks);
