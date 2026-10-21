using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.GS;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
if(args.Length!=4)throw new ArgumentException("private checkout, exact input pins, maps, fresh output");
string checkout=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[3]);if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int passed=0;void Check(bool b,string label){if(!b)throw new Exception("FAIL "+label);passed++;Console.WriteLine("PASS "+label);}
void Reject(Action a,string code){try{a();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or JsonException){Check(e.Message.Contains(code,StringComparison.Ordinal),"rejected "+code+" actual="+e.Message);return;}throw new Exception("FAIL expected "+code);}
string Json<T>(T x)=>JsonSerializer.Serialize(x,BusinessStore.Json);T Clone<T>(T x)=>JsonSerializer.Deserialize<T>(Json(x),BusinessStore.Json)!;
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var pin=JsonNode.Parse(File.ReadAllBytes(args[1]))!.AsArray().Single(x=>x!["label"]!.GetValue<string>()=="v3")!;
string input=pin["path"]!.GetValue<string>();byte[] original=File.ReadAllBytes(input);Check(Hash(original)==pin["sha256"]!.GetValue<string>(),"exact new official250 generated v3 seed");
byte[] mapBytes=File.ReadAllBytes(args[2]);Check(Hash(mapBytes)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","exact original map package");
var pak=new Recovered_KapkArchive(mapBytes);byte[] Read(byte[] p){if(!pak.TryFind(p,out var e)||e.DecodedSize>65536)throw new Exception("map resource");return pak.Extract(e);}
var navs=new Dictionary<uint,MetricNavigation>();foreach(uint map in new uint[]{25,8}){var d=MobileMapDefinition.Resolve(map,true);navs[map]=MetricNavigation.Load(Path.Combine(checkout,d.NavigationRelativePath),d);}
var deploy=Read("\\maps\\worldset_1.ini"u8.ToArray());var lines=new List<string>{"[WorldList]"};bool section=false;
foreach(string line in Encoding.Latin1.GetString(deploy).Split(['\r','\n'])){if(line.StartsWith('[')){section=line=="[WorldList]";continue;}if(section&&line.StartsWith("World_105="))lines.Add(line);}
using var worlds=New_MobileWorldRegionSet.Load(Read("\\maps\\map_list.ini"u8.ToArray()),Encoding.Latin1.GetBytes(string.Join('\n',lines)),1,[1],[new(navs[8],Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DDB8AECEF72E776F72")))]);
var world=worlds.FindBySourceMapId(105)!;using var registry=new NewMobileRuntimeRegistry(navs[8],NewMobileAdmissionMode.MetricRepeatedV1);
var template=New_CanonicalCreatureState.ReadTemplate(Path.Combine(checkout,"server-business/Online/Adventure/Resources/canonical-creature1183-v1.json"),8,28732);
New_CanonicalCreatureState Make()=>New_CanonicalCreatureState.CreateProjected(template,InstGuid.Create(1,8,1),world,TimeProvider.System,0,registry,world,targetHealth:MobileBladeRootEnduranceContract.TargetHealth,rootEnemyChase:true);
BusinessStore Open(string dir)=>new(dir,WantedLifecycleWorlds.Default.Append(105).ToHashSet(),portalNavigations:navs,bladeRootEnduranceEnabled:true);
uint Id(OnlineState s)=>s.MobileTumoCasts!.Single(x=>x.Value.Casts.Count>0).Key;
StoredMobileTumoCast Last(OnlineState s)=>s.MobileTumoCasts![Id(s)].Casts[^1];
const string Session="aBCDEF0123456789ABCDEF0123456789";const long Creation=1L<<42;
StoredMobileTumoCast Accept(OnlineState s,string def,bool slow,uint targetUid=28732)
{
 uint id=Id(s);long seq=s.MobileTumoCasts![id].NextSequence;var m=s.MobileMetricRecords[id];var old=Last(s);long now=Math.Max(old.AcceptedMs,old.EndedMs)+10000;
 var c=MobileTumoDemoPolicy.StageAccept(s,id,s.AdventurePlayers[id].CharacterGeneration,Hash(Encoding.UTF8.GetBytes("private43-whole-"+seq)),new('B',64),checked((uint)seq+900),now,m.Resources.Mp,m.Resources.MaxMp,Creation,
  MobileAggregatedQiRecoveryDefinitions.Find(s,def)!,Session,targetUid,aggregatedQiMovementSession:Session,aggregatedQiPublicationComplete:true);
 return slow?MobileLieyangSlowStorePolicy.StageAccepted(s,id,c,targetUid==28732):c;
}
void Publish(BusinessStore b,OnlineState n)
{
 uint id=Id(n);b.State.AdventurePlayers[id].Revision=n.AdventurePlayers[id].Revision;b.State.Gameplay.Actors[id].Revision=n.Gameplay.Actors[id].Revision;
 b.State.MobileMetricRecords[id]=n.MobileMetricRecords[id];b.State.MobileTumoCasts=n.MobileTumoCasts;b.State.MobileBladeRootCombats=n.MobileBladeRootCombats;b.State.MobileDachengPassives=n.MobileDachengPassives;
 b.State.MobileAggregatedQi=n.MobileAggregatedQi;b.State.MobileAggregatedQiExtensions=n.MobileAggregatedQiExtensions;b.State.MobileAggregatedQiRecovery=n.MobileAggregatedQiRecovery;
}
void Commit(BusinessStore b,OnlineState n,Action? validate=null){BusinessStore.Validate(n);b.CommitMobileTumoCastProposal(n,()=>Publish(b,n),validate??(()=>{}));}
Check(MobileBladeRootCombatContract.ActionCatalogVersion==43&&BladeRootCombatDefinitions.All.Count==25&&BladeRootCombatDefinitions.Catalog40All.Count==25&&BladeRootCombatDefinitions.Catalog36All.Count==24&&BladeRootCombatDefinitions.Catalog28All.Count==22,"current43 has25 roots, exact formal40 and published36/28 histories");
foreach(string scenario in new[]{"success","pre-replace","post-replace"})
{
 string dir=Path.Combine(output,scenario);Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),original);string expected="",beforeState="";byte[] beforeDisk=[];
 using(var b=Open(dir))using(var npc=Make())
 {
  uint id=Id(b.State);Check(MobileTumoEquipmentPolicy.View(b.State,id).Type==1001,"actual real blade equipment "+scenario);
  var n=Clone(b.State);Accept(n,C.YangyanDefinitionId,false);Commit(b,n);n=Clone(b.State);var c=Last(n);
  MobileBladeRootCombatPolicy.StageImpact(n,id,n.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+633,200,Session,Creation,1,1440,28732);Commit(b,n);
  n=Clone(b.State);c=Last(n);MobileTumoDemoPolicy.StageEnd(n,id,c.Sequence,c.AcceptedMs+1000,false,"root_combat_complete");Commit(b,n);
  n=Clone(b.State);Accept(n,C.LieyangDefinitionId,true);Commit(b,n);
  Check(Last(b.State).AggregatedQiRecovery is not null&&Last(b.State).AggregatedQiExtension is null&&Last(b.State).LieyangSlowPlan is{ChaseEnabledAtAcceptance:true},"new accepted facts plus explicit plan "+scenario);
  var snap=npc.Capture();var target=npc.EnsureOrdinaryLieyangSlow(snap.CreationIdentity,snap.Revision,Creation,Session);
  for(int ordinal=1;ordinal<=2;ordinal++)
  {
   n=Clone(b.State);c=Last(n);snap=npc.Capture();var hp=npc.PrepareCombatHealth(snap.CreationIdentity,snap.Revision);long elapsed=ordinal==1?333:599;
   var impact=MobileBladeRootCombatPolicy.StageLieyangImpact(n,id,n.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+elapsed,checked((uint)(201+ordinal)),Session,Creation,snap.Revision,checked((int)hp.Hp),28732,ordinal,elapsed);
   New_CanonicalCreatureState.LieyangSlowHealthLease? held=null;
   if(ordinal==2)
   {
    Check(MobileLieyangSlowStorePolicy.Eligible(Last(n),impact,ordinal),"natural second source roll is positive and surviving "+scenario);
    Reject(()=>BusinessStore.Validate(n),"lieyang_slow_audit_parent");
    var parent=MobileLieyangSlowStorePolicy.Parent(id,n.AdventurePlayers[id].CharacterGeneration,Last(n),impact,n.AdventurePlayers[id].Revision-1,target);
    held=npc.PrepareLieyangSlowHealth(hp,parent);MobileLieyangSlowStorePolicy.StageImpact(n,id,impact,held);BusinessStore.Validate(n);
    Check(Last(n).LieyangSlowAudit is{Disposition:MobileLieyangSlowDisposition.Started}&&Last(n).LieyangSlowAudit!.Parent==parent,"same source1069 HP audit proposal "+scenario);
    Check(npc.Capture().ResourceState.Hp==hp.Hp&&npc.Capture().Movement.MoveSpeed==4,"proposal has no actual HP or speed publication "+scenario);
   }
   void Validate(){npc.ValidateCombatHealth(hp);if(held is not null)npc.ValidateLieyangSlowHealth(held);}
   if(ordinal==2&&scenario!="success")
   {
    beforeState=Json(b.State);beforeDisk=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));expected=Json(n);bool published=false;
    if(scenario=="pre-replace")b.BeforeReplace=()=>throw new InvalidOperationException("TEST_slow_pre_replace");else b.AfterWholeTransitionReplace=()=>throw new InvalidOperationException("TEST_slow_post_replace");
    Reject(()=>b.CommitMobileTumoCastProposal(n,()=>{published=true;Publish(b,n);},Validate),scenario=="pre-replace"?"TEST_slow_pre_replace":"mobile_tumo_cast_cold_reload_required");
    Check(!published&&Json(b.State)==beforeState&&!hp.Consumed&&!held!.Consumed&&npc.Capture().ResourceState.Hp==hp.Hp&&npc.Capture().Movement.MoveSpeed==4&&npc.PeekLieyangSlowChange() is null,"failed whole commit publishes no actual HP speed or84 proposal "+scenario);
    if(scenario=="pre-replace")Check(File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(beforeDisk)&&!b.WholeTransitionUnpublished,"pre replace exact original bytes and no latch");
    else{Check(b.WholeTransitionUnpublished,"post replace requires cold recovery");Reject(b.Save,"whole_proposal_unpublished_snapshot_write_forbidden");}
    break;
   }
   Commit(b,n,Validate);Check(npc.ApplyCombatDamage(hp,impact.Trace.Damage)==impact.Trace.HpAfter,"actual source arithmetic HP writer ordinal"+ordinal+" "+scenario);
   if(held is not null)
   {
    var change=npc.CommitLieyangSlowHealth(held)!;Check(change.Speed==3.4f&&npc.Capture().Movement.MoveSpeed==3.4f,"same durable audit then actual speed85");
    Reject(()=>npc.ValidateLieyangSlowEnqueue(change),"lieyang_slow_wire_held_change");npc.ValidateLieyangSlowChange(change);npc.ValidateLieyangSlowEnqueue(change);npc.CompleteLieyangSlowChange(change);
    Check(npc.PeekLieyangSlowChange() is null,"typed queue proof consumed once by fixture not network");Reject(()=>npc.ValidateLieyangSlowEnqueue(change),"lieyang_slow_wire_held_change");
    var committed=Clone(b.State);committed.MobileTumoCasts![id]=committed.MobileTumoCasts[id] with{Casts=[..committed.MobileTumoCasts[id].Casts.Take(committed.MobileTumoCasts[id].Casts.Count-1),Last(committed) with{LieyangSlowAudit=null}]};
    Reject(()=>BusinessStore.Validate(committed),"lieyang_slow_audit_parent");
    var removed=Clone(b.State);removed.MobileTumoCasts![id]=removed.MobileTumoCasts[id] with{Casts=[..removed.MobileTumoCasts[id].Casts.Take(removed.MobileTumoCasts[id].Casts.Count-1),Last(removed) with{LieyangSlowPlan=null,LieyangSlowAudit=null}]};
    Reject(()=>BusinessStore.Validate(removed),"lieyang_slow_plan_required");
    string removedDir=Path.Combine(output,"deleted-plan-and-audit");Directory.CreateDirectory(removedDir);byte[] removedBytes=JsonSerializer.SerializeToUtf8Bytes(removed,BusinessStore.Json);File.WriteAllBytes(Path.Combine(removedDir,"business-world.json"),removedBytes);
    Reject(()=>{using var tampered=Open(removedDir);},"lieyang_slow_plan_required");Check(File.ReadAllBytes(Path.Combine(removedDir,"business-world.json")).SequenceEqual(removedBytes),"deleted plan audit cold rejection writes nothing");
    var audit=Last(b.State).LieyangSlowAudit!;committed=Clone(b.State);committed.MobileTumoCasts![id]=committed.MobileTumoCasts[id] with{Casts=[..committed.MobileTumoCasts[id].Casts.Take(committed.MobileTumoCasts[id].Casts.Count-1),Last(committed) with{LieyangSlowAudit=audit with{Parent=audit.Parent with{ImpactDigest=new('0',64)}}}]};
    Reject(()=>BusinessStore.Validate(committed),"lieyang_slow_audit_parent");
    var restore=npc.RetireLieyangSlow(MobileLieyangSlowRetirement.ActivatorScopeExit)!;Check(restore.Speed==4,"explicit source activator retirement restores4");npc.ValidateLieyangSlowChange(restore);npc.CompleteLieyangSlowChange(restore);
   }
  }
 }
 byte[] cold=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));using(var reopened=Open(dir))using(var replacement=Make())
 {
  Check(File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(cold),"cold validation never writes "+scenario);
  Check(replacement.Capture().Movement.MoveSpeed==4&&replacement.PeekLieyangSlowChange() is null,"cold process never reapplies persisted slow audit "+scenario);
  if(scenario!="success")Check(Json(reopened.State)==(scenario=="post-replace"?expected:beforeState),"cold fault has exact whole prior or after state "+scenario);
 }
 Check(Directory.GetFiles(dir,"*.tmp").Length==0,"no abandoned whole temporary file "+scenario);
}
// Other legal passive-camp targets retain exact two source impacts and an explicit no-slow plan.
{
 string dir=Path.Combine(output,"other-target");Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),original);
 using var b=Open(dir);uint id=Id(b.State);var n=Clone(b.State);Accept(n,C.YangyanDefinitionId,false);Commit(b,n);n=Clone(b.State);var c=Last(n);
 MobileBladeRootCombatPolicy.StageImpact(n,id,n.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+633,200,Session,Creation,1,1440,28732);Commit(b,n);
 n=Clone(b.State);c=Last(n);MobileTumoDemoPolicy.StageEnd(n,id,c.Sequence,c.AcceptedMs+1000,false,"root_combat_complete");Commit(b,n);
 n=Clone(b.State);Accept(n,C.LieyangDefinitionId,true,28733);Commit(b,n);Check(Last(b.State).LieyangSlowPlan is{ChaseEnabledAtAcceptance:false},"other legal passive28733 explicit ineligible plan");
 int hp=1440;long revision=1;for(int ordinal=1;ordinal<=2;ordinal++)
 {
  n=Clone(b.State);c=Last(n);long elapsed=ordinal==1?333:599;var impact=MobileBladeRootCombatPolicy.StageLieyangImpact(n,id,n.AdventurePlayers[id].CharacterGeneration,c.Sequence,c.AcceptedMs+elapsed,(uint)(201+ordinal),Session,Creation,revision,hp,28733,ordinal,elapsed);
  Check(!MobileLieyangSlowStorePolicy.Eligible(Last(n),impact,ordinal),"passive target no speed intent ordinal"+ordinal);Commit(b,n);hp=impact.Trace.HpAfter;if(impact.Trace.Damage>0)revision++;
 }
 Check(Last(b.State).LieyangTwo!.Impacts.Length==2&&Last(b.State).LieyangSlowAudit is null,"other target two unchanged source damage traces and no audit");
}
Check(File.ReadAllBytes(input).SequenceEqual(original),"real private input immutable");
File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{status="PASS_PRIVATE43_SLOW_ACTUAL_WHOLE_STORE_AND_HELD_HP",passed,ordinary187=false,actualNetwork84=false,actualHeldHp=true,actualWholeStore=true}));
Console.WriteLine("RECOVERY43_WHOLE_STORE_PASS "+passed);
