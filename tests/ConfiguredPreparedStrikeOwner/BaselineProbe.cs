using System.Reflection;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
static class Probe
{
 internal static void Run()
 {
  var catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.GetFullPath("config/new-configured-world/population.packed.v1.json"),true);
  var npcs=NewConfiguredNpcSourceCatalog.Load(Path.GetFullPath("config/new-configured-world/npc-readonly-source.v1.json.gz"));
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  var target=registry.Monsters.Values.Where(m=>m.MapId==9&&catalog.Contains(9,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
  using var save=new NewConfiguredManualLevelWorldSave(Path.GetFullPath("tests/ConfiguredPreparedStrikeOwner/runtime/baseline"),catalog,9,Path.GetFullPath("config/new-configured-world/quest1201-new-policy.v1.json"),Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256);
  var flags=BindingFlags.Instance|BindingFlags.NonPublic;typeof(NewConfiguredManualLevelWorldSave).GetMethod("BindAuthorizedOwner",flags)!.Invoke(save,null);
  var position=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1,X=target.X,Z=target.Z};
  using var session=new NewConfiguredManualLevelCombatSession(new object(),save,catalog,population,()=>position,position);
  var core=(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",flags)!.GetValue(session)!;
  var state=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);
  var request=new NewConfiguredAll31Attack(1,1,position.ClientMapId,position.MapEpoch,position.Revision,target.EntityId,state.Generation,state.Revision){RuntimePoseRevision=save.Aggregate.Read().OrdinaryPoses?.PoseRevision};
  if(typeof(NewConfiguredManualLevelCombatSession).Assembly!=typeof(Probe).Assembly)throw new Exception("stale_session");
  if(session.Attack(request).Code!="Committed"||core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId).Hp!=75)throw new Exception("baseline_real_attack25");
  if(!session.Attack(request).Code.StartsWith("Rejected:"))throw new Exception("baseline_duplicate");
  Console.WriteLine("PASS 3 baseline checks: original complete session/source, actual persisted damage25, duplicate ordinary sequence rejected; no new feature claim");
 }
}
