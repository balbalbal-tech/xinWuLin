using System.Reflection;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.BusinessHost.ActiveSkills;
int checks=0;
void Check(bool value,string message){if(!value)throw new Exception(message);checks++;}
object Call(MobileBootstrapClient client,string method,object value){try{return typeof(MobileBootstrapClient).GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(client,new[]{value})!;}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
var fields=typeof(MobileBootstrapClient).GetFields(BindingFlags.Instance|BindingFlags.NonPublic).Where(f=>f.FieldType==typeof(bool)&&f.Name.EndsWith("Accepted")).OrderBy(f=>f.Name).ToArray();
bool[] Snapshot(MobileBootstrapClient c)=>fields.Select(f=>(bool)f.GetValue(c)!).ToArray();
foreach(int catalog in new[]{44,45})foreach(bool seeded in new[]{false,true})
{
 using var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
 if(seeded)foreach(var f in fields)f.SetValue(c,true);
 var before=Snapshot(c);
 var auth=new AuthResult{PlayerRootCatalogVersion=catalog,BladeRootCombatAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true,BladeRootStaffBasicAttackAccepted=true,BladeRootGloveBasicAttackAccepted=true,BladeRootBladeBasicAttackAccepted=true,BladeRootEnemyCombatAccepted=true,BladeRootEnemyChaseAccepted=true,BladeRootObserverGloveGroupAccepted=true,BladeRootObserverCompleteAccepted=true};
 var decision=Call(c,"PreflightTumoAuthentication",auth);
 Check(Snapshot(c).SequenceEqual(before),"pure preflight preserves all accepted fields");
 try{Call(c,"AcceptFemaleEquipmentAuthentication",auth with{FemaleEquipmentAccepted=true});throw new Exception("downstream failure not raised");}catch(InvalidDataException e){Check(e.Message=="mobile_female_equipment_capability_not_accepted","real downstream feature rejects");}
 Check(Snapshot(c).SequenceEqual(before),"later feature failure without commit leaves original accepted fields unchanged");
 foreach(var bad in new[]{auth with{PlayerRootCatalogVersion=43},auth with{BladeRootEnduranceCampVersion=99},auth with{WuxiangObserverAcceptedVersion=99}})
 {try{Call(c,"PreflightTumoAuthentication",bad);throw new Exception("bad capability accepted");}catch(InvalidDataException){checks++;}Check(Snapshot(c).SequenceEqual(before),"failed preflight has no partial writes");}
 Call(c,"CommitTumoAuthentication",decision);
 foreach(var prop in decision.GetType().GetProperties()){var name="_"+char.ToLowerInvariant(prop.Name[0])+prop.Name[1..];var field=typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!;Check(Equals(field.GetValue(c),prop.GetValue(decision)),"explicit commit "+name);}
}
Check(MobileBladeManaV2Contract.MatchesCatalogVersion(44,BladeRootCombatDefinitions.Catalog44All),"44/v1 accepted");
Check(MobileBladeManaV2Contract.MatchesCatalogVersion(45,BladeRootCombatDefinitions.All),"45/v2 accepted");
Check(!MobileBladeManaV2Contract.MatchesCatalogVersion(44,BladeRootCombatDefinitions.All),"44/v2 rejected");
Check(!MobileBladeManaV2Contract.MatchesCatalogVersion(45,BladeRootCombatDefinitions.Catalog44All),"45/v1 rejected");
Console.WriteLine($"PASS {checks} pure client authentication/commit/pairing checks; all-feature orchestration is tested by root integration.");
