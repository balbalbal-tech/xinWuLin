using Jianxia2.Shared;
int assertions=0;
void Check(bool ok,string name){assertions++;if(!ok)throw new Exception(name);}
Check(PlayerSkillCatalog.All.Count==374,"unique-study-roots");
Check(PlayerSkillCatalog.All.Sum(x=>x.CareerIds.Count)==395,"source-career-slots");
Check(PlayerSkillCatalog.All.Count(x=>x.GsSkillId>0)==362,"gs-exact-roots");
Check(PlayerSkillCatalog.All.Select(x=>x.ClientSkillId).Distinct().Count()==374,"client-unique");
Check(!PlayerSkillCatalog.TryByClient(11001,out _),"basic-action-not-learned");
Check(!PlayerSkillCatalog.TryByClient(11242,out _),"medicine-not-learned");
Check(!PlayerSkillCatalog.TryByGs(177,out _),"internal-stage-not-learned");
Check(PlayerSkillCatalog.Matches(42,11076)&&PlayerSkillCatalog.Matches(51,11058),"exact-extension-source");
Check(!PlayerSkillCatalog.Matches(42,11069)&&!PlayerSkillCatalog.Matches(51,11046),"no-lookalike-alias");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,0),"missing-version-explicit-reject");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,18),"old-version-explicit-reject");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,19),"catalog19-client-update-required");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,20),"catalog20-client-update-required");
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,MobileBladeRootCombatContract.ActionCatalogVersion),"exact-current-version-admit");
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,0),"non-root-unchanged");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,19),"non-root-unrequested-extension");
Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,MobileBladeRootCombatContract.ActionCatalogVersion),"non-root-current-extension-not-requested");
Check(System.Text.Json.JsonSerializer.Deserialize<AuthRequest>("{}")!.PlayerRootCatalogVersion==0,"old-json-not-silently-upgraded");
foreach(var s in MobilePlayerRootExtensionContract.All)
{
 var d=MobilePlayerRootExtensionContract.Definition(s);
 Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(d),"root-shape-"+s.GsSkillId);
 Check(MobileBladeObserverContract.IsDefinitionValid(d),"observer-shape-"+s.GsSkillId);
 Check(MobileLuohanRootContract.IsRequirementValid(d),"resource-shape-"+s.GsSkillId);
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{ManaCost=d.ManaCost+1}),"cost-tamper");
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{SourceSkillId=177}),"stage-tamper");
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{DisplaySkillId=11069}),"display-tamper");
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Requirement=d.Requirement! with{Amount=0}}),"free-cast-tamper");
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{NormalStopMilliseconds=1}),"stop-tamper");
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"no-arbitrary-child");
 Check(MobileBladeRootCombatContract.ExpectedImpactCount(d)==1,"one-new-primary");
 Check(MobileLuohanRootContract.HasResources(d,d.ManaCost,new(MobileLuohanRootContract.GasPolicyId,1,10,10,1)),"exact-cost-affordable");
 Check(!MobileLuohanRootContract.HasResources(d,d.ManaCost==0?0:d.ManaCost-1,new(MobileLuohanRootContract.GasPolicyId,1,0,10,1)),"not-free");
}
Console.WriteLine($"PASS PlayerSkillCatalog {assertions} assertions");
