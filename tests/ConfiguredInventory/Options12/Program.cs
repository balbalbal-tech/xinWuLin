using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
void Reject(string[] args,string name){bool rejected=false;try{NewConfiguredWorldClientOptions.Parse(args);}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
string file(string name)=>Path.GetFullPath(Path.Combine("fixture",name));
string[] basic=["--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",file("maps.json"),"--configured-world-population",file("population.json"),"--configured-world-token-file",file("token")];
string[] manual=[..basic,NewConfiguredNpcReadProtocol.SourceOption,file("npc.json.gz"),NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicyOption,file("quest.json"),NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistryOption,file("registry.json"),NewConfiguredManualLevelProtocol.ModeOption,NewConfiguredManualLevelProtocol.Mode];
Check(!NewConfiguredWorldClientOptions.Parse(basic).InventoryReadEnabled,"ordinary_default_off");
Check(!NewConfiguredWorldClientOptions.Parse(manual).InventoryReadEnabled,"manual_default_off");
var on=NewConfiguredWorldClientOptions.Parse([..manual,NewConfiguredInventoryRead.Option,NewConfiguredInventoryRead.Mode]);Check(on.InventoryReadEnabled&&on.ManualLevelEnabled,"explicit_manual_inventory_on");
Reject([..manual,NewConfiguredInventoryRead.Option,"wrong"],"wrong_mode_rejected");
Reject([..basic,NewConfiguredInventoryRead.Option,NewConfiguredInventoryRead.Mode],"nonmanual_rejected");
Reject([..manual,NewConfiguredInventoryRead.Option,NewConfiguredInventoryRead.Mode,NewConfiguredInventoryRead.Option,NewConfiguredInventoryRead.Mode],"duplicate_rejected");
Reject([..manual,NewConfiguredInventoryRead.Option],"missing_value_rejected");
Reject([..manual,NewConfiguredInventoryRead.Option,""],"empty_value_rejected");
Reject([..manual,NewConfiguredInventoryRead.Option,"false"],"boolean_not_mode_rejected");
Reject([..manual,"--inventory-magic","yes"],"unknown_option_rejected");
Check(!new NewConfiguredWorldClientOptions(file("config"),file("pop"),file("token"),9007).InventoryReadEnabled,"record_default_false");
Reject([..manual,NewConfiguredInventoryRead.Option,NewConfiguredInventoryRead.Mode.ToUpperInvariant()],"case_changed_mode_rejected");
if(count!=12)throw new Exception("expected12");Console.WriteLine("RESULT 12 PASS; actual Options/Shared; no Main/Host/Godot");
