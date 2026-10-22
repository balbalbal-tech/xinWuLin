using Jianxia2.Shared;
using Jianxia2.BusinessHost;
if(args.Length!=2)throw new ArgumentException("repo-root fresh-private-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(output);
int checks=0;void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action a,string label){bool bad=false;try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException){bad=true;}Check(bad,label);}
Check(ConfiguredWeaponCombatLaunch.ServerAdmission([],false)is null,"server default off");Check(!ConfiguredWeaponCombatLaunch.ClientEnabled([],false,false),"client and export default off");
Check(ConfiguredWeaponCombatLaunch.ClientEnabled([],true,true,true),"explicit exported switch forwarded");
Check(!ConfiguredWeaponCombatLaunch.ClientEnabled([ConfiguredWeaponCombatLaunch.ClientFlag,"false"],true,true,true),"explicit CLI false overrides export true");
Check(ConfiguredWeaponCombatLaunch.ClientEnabled([ConfiguredWeaponCombatLaunch.ClientFlag,"true"],true,true),"explicit CLI true accepted for supported profile");
Reject(()=>ConfiguredWeaponCombatLaunch.ClientEnabled([ConfiguredWeaponCombatLaunch.ClientFlag,"yes"],true,true),"invalid client boolean rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ClientEnabled([ConfiguredWeaponCombatLaunch.ClientFlag,"true",ConfiguredWeaponCombatLaunch.ClientFlag,"false"],true,true),"duplicate conflicting client flags rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ClientEnabled([],true,false,true),"export does not bypass supported profile");
Reject(()=>ConfiguredWeaponCombatLaunch.ServerAdmission([ConfiguredWeaponCombatLaunch.ServerFlag,"relative.json"],true),"relative admission rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ServerAdmission([ConfiguredWeaponCombatLaunch.ServerFlag],true),"missing admission value rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ServerAdmission([ConfiguredWeaponCombatLaunch.ServerFlag,"/tmp/a",ConfiguredWeaponCombatLaunch.ServerFlag,"/tmp/b"],true),"duplicate admission rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ServerAdmission([ConfiguredWeaponCombatLaunch.ServerFlag,"/tmp/a"],false),"unsupported server profile rejected");
Reject(()=>ConfiguredWeaponCombatLaunch.ServerAdmission([ConfiguredWeaponCombatLaunch.ServerFlag,"/tmp/a","--import-characters","x"],true),"offline import cannot enable combat");
string save=Path.Combine(output,"configured-equipment-combat-entry");Directory.CreateDirectory(save);string admission=Path.Combine(save,"admission.json");File.WriteAllText(admission,"{}");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",Path.Combine(root,"server-business/ModernLua/data/npc-learning"),"--maps",Path.GetFullPath(Path.Combine(root,"../../runtime-assets/maps_s.pak")),"--data-dir",save,"--adventure-navigation",Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),"--mobile-navigation",Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true",ConfiguredWeaponCombatLaunch.ServerFlag,admission];
// Only parser/source-entry checks: supplied maps need not be opened before admission fails.
var profile=MobileBootstrapLaunch.Parse(cli);Check(profile?.EnableBladeRootEndurance==true,"real strict profile parser accepts only added optional admission flag");
string[] before=Directory.GetFiles(save);bool rejected=false;
try{await BusinessEntry.RunAsync(cli);}catch(InvalidDataException e)when(e.Message=="configured_combat_admission_domain"){rejected=true;}
Check(rejected,"real BusinessEntry source invokes strict admission preflight");Check(before.SequenceEqual(Directory.GetFiles(save))&&!File.Exists(Path.Combine(save,"business-world.json")),"invalid admission before save preparation or listening");
Console.WriteLine($"FINALPASS ConfiguredEquipmentLaunch {checks}; production entry source linked; final Godot runtime smoke remains root gate");
