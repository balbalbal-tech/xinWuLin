using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessScripts;
using Jianxia2.GS;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
internal static class ProjectedRuntimeCases
{
 internal static int Run(string packagePath,string navigationPath)
 {
  int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
  void RejectState(Action a,string why){try{a();}catch(InvalidOperationException){checks++;return;}throw new Exception(why);}
  void Reject(Action a,string why){try{a();}catch(ArgumentException){checks++;return;}throw new Exception(why);}
  var pakBytes=File.ReadAllBytes(packagePath);Check(Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant()==TransferWorldCatalog.PackageSha256,"actual_package_pin");
  var pak=new Recovered_KapkArchive(pakBytes);
  byte[] Read(byte[] path){if(!pak.TryFind(path,out var e)||e.DecodedSize>65536)throw new InvalidDataException("actual_source_entry");return pak.Extract(e);}
  var mapList=Read("\\maps\\map_list.ini"u8.ToArray());var worldset=Read("\\maps\\worldset_1.ini"u8.ToArray());
  var lines=new List<string>{"[WorldList]"};bool section=false;
  foreach(var line in Encoding.Latin1.GetString(worldset).Split(['\r','\n'])){if(line.StartsWith('[')){section=line=="[WorldList]";continue;}if(section&&line.StartsWith("World_105=",StringComparison.Ordinal))lines.Add(line);}
  var map=MobileMapDefinition.Resolve(8,true);var navigation=MetricNavigation.Load(navigationPath,map);
  using var worlds=New_MobileWorldRegionSet.Load(mapList,Encoding.Latin1.GetBytes(string.Join('\n',lines)),1,[1],[new(navigation,Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DDB8AECEF72E776F72")))]);
  var world=worlds.FindBySourceMapId(105)??throw new Exception("actual_world");var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
  using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1,ordinaryNpcCapacity:30);using var registry=pool.CreateRegistry(navigation,1);
  var source=OrdinaryGsTemplateAdapters.Load(AppContext.BaseDirectory);var root=New_CanonicalCreatureState.RequireTemplateContract(8,28732).Template;
  var all=new List<New_CanonicalCreatureState.Template>{root};all.AddRange(MobileBladeEnduranceCampContract.TargetCatalog.Select(t=>New_CanonicalCreatureState.SelectEnduranceCampSpawn(root,t.SpawnId)));
  foreach(var template in all)
  {
   var hp=OrdinaryGsTemplateAdapters.InitialHp(source.Resolve(template)!,MobileBladeRootEnduranceContract.TargetHealth);
   NewOrdinaryNpcRuntime Create(int h,bool chase=false)=>NewOrdinaryNpcRuntime.CreateProjected(template.SpawnId,checked((int)template.PrototypeId),world,projection,new(template.X,template.Z),0,registry,h,h,enduranceTarget:true,enduranceCamp:template.SpawnId!=28732,rootEnemyChase:chase);
   using(var runtime=Create(hp)){Check(runtime.CaptureHealth().Hp==hp&&runtime.CaptureHealth().MaxHp==hp,"actual_constructed_health");Check(runtime.ReadPracticeRespawnDelay()==540,"separate_respawn540");Check(runtime.Inspect().PoolResolvesSame,"real_registry_membership");runtime.SetHealth(hp-1,hp);Check(runtime.CaptureHealth().Hp==hp-1,"actual_health_write");var before=runtime.CaptureHealth();RejectState(()=>runtime.SetHealth(1440,1440),"old_stationary_max_rejected");Reject(()=>runtime.SetHealth(-1,hp),"negative_hp_rejected");Reject(()=>runtime.SetHealth(hp+1,hp),"over_source_hp_rejected");Check(runtime.CaptureHealth()==before,"rejected_writes_no_health_mutation");}
   Reject(()=>{using var bad=Create(1440);},"old_runtime_hp_rejected");
   // Real reinitialization uses a fresh root after disposal, with the same verified source.
   using(var replacement=Create(hp))Check(replacement.CaptureHealth().Hp==hp&&replacement.ReadPracticeRespawnDelay()==540,"new_root_reinitialization");
   if(template.SpawnId==28732){using(var standard=NewOrdinaryNpcRuntime.CreateProjected(28732,1183,world,projection,new(template.X,template.Z),0,registry,144,144))Check(standard.CaptureHealth().Hp==144&&standard.ReadPracticeRespawnDelay()==540,"unchanged_nonendurance_fixture");using var chase=Create(hp,true);Check(chase.CaptureHealth().MaxHp==hp,"source_chase_constructed");var lifetime=chase.CaptureMotion()!.State.Lifetime;var slowTarget=new MobileLieyangSlowTarget(28732,8,1,new string('a',32),lifetime.Character,lifetime.Generation,lifetime.SelectionEpoch);chase.BindLieyangSlow(slowTarget);Check(chase.ReadLieyangSlow()?.Target==slowTarget,"source_slow_real_owner_gate");chase.SetHealth(hp-1,hp);Check(chase.CaptureHealth().Hp==hp-1,"source_chase_health_write");Reject(()=>{using var bad=Create(1440,true);},"old_chase_hp_rejected");}
  }
  return checks;
 }
}
