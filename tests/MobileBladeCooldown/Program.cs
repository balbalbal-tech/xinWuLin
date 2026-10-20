using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=5)throw new ArgumentException("root maps fresh-output copied-original25-save copied-Camp10-save");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string Json(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
MobileBootstrapOptions Options(string save)=>MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",maps,"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new Exception("options");
BusinessServer Host(string save,MobileBootstrapOptions options)=>new(new(business,save,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
var catalog=MobileBladeEnduranceCampContract.TargetCatalog;var ids=new uint[]{28732}.Concat(catalog.Select(d=>d.SpawnId)).ToArray();
Check(MobileBladeEnduranceCampContract.CatalogVersion==2&&catalog.Count==28&&ids.Length==29,"explicit Camp2 has28 new plus original29 total");
Check(ids.Order().SequenceEqual(MobileBladeRootFieldContract.TargetCatalog.Select(d=>d.SpawnId).Order()),"exact existing Field29 identity set without switching25 mode");
foreach(var a in catalog){var nearest=catalog.Where(b=>b.SpawnId!=a.SpawnId).Min(b=>Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Z-b.Z,2)));Check(nearest>=5&&nearest<=6,"nearest-neighbor5-to6meters "+a.SpawnId);}
string fresh=Path.Combine(output,"fresh-save");var options=Options(fresh);Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootField,"same current25 runtime profile");MobileBootstrapLaunch.PrepareSaveDirectory(fresh,options.Audience,25,bladeRootEndurance:true);
var host=Host(fresh,options);
try{
 var snapshots=ids.Select(uid=>host.CaptureOrdinaryCreature(8,uid)).ToArray();Check(snapshots.Select(s=>s.CreationIdentity).Distinct(ReferenceEqualityComparer.Instance).Count()==29&&snapshots.All(s=>s.ResourceState.Hp==1440&&s.ResourceState.MaxHp==1440&&!s.IsDead),"29 independent live1440 owners");
 foreach(var d in catalog){var s=host.CaptureOrdinaryCreature(8,d.SpawnId);Check(s.Position.X==d.X&&s.Position.Z==d.Z&&!s.Move.IsMoving&&host.InspectMobileCombatRespawnWait(d.SpawnId).DelayFrames==540,"actual passive position and540 timer "+d.SpawnId);MobileBladeRootCombatPolicy.RequireAcceptedTargetUid(host.Store.State,d.SpawnId);}
 Check(host.CaptureOrdinaryCreature(8,28732).Position.X==34.099998474121094f,"old28732 unchanged position");
 bool denied=false;try{MobileBladeRootCombatPolicy.RequireAcceptedTargetUid(host.Store.State,999999);}catch(InvalidDataException){denied=true;}Check(denied,"arbitraryUID still rejected");
 Check(BladeRootEnduranceDefinitions.All.Count==13&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"existing13 skill definitions unchanged; no full combat matrix");
}finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
for(int index=3;index<5;index++){
 string save=Path.GetFullPath(args[index]);string file=Path.Combine(save,"business-world.json"),marker=Path.Combine(save,"mobile-bootstrap-save.json");var before=File.ReadAllBytes(file);var markerBefore=File.ReadAllBytes(marker);var expected=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)??throw new Exception("old fixture");var casts=expected.MobileTumoCasts!.Values.SelectMany(c=>c.Casts).ToArray();
 Check(expected.Characters.Count>0&&casts.Length>0&&(index==3?casts.All(c=>c.TargetUid==28732):casts.Any(c=>c.TargetUid==28733)&&casts.Any(c=>c.TargetUid==28734)&&casts.Any(c=>c.RootImpact?.OrdinaryCollision is not null)),"provenance fixture includes original or historical oldCamp10 collision");
 host=Host(save,Options(save));try{Check(Json(expected)==Json(host.Store.State),"entire historical state preserved while changed layout loads "+index);Check(ids.All(uid=>host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==1440),"expanded runtime available on unchanged old save "+index);}finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Check(before.SequenceEqual(File.ReadAllBytes(file))&&markerBefore.SequenceEqual(File.ReadAllBytes(marker)),"exact old save and marker bytes unchanged "+index);
}
Console.WriteLine($"FINALPASS {checks} Camp2 expansion count/layout/admission and historical-save checks; no live combat or kill/respawn rerun");
