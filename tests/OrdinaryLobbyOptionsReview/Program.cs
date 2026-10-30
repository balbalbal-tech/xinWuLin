using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;void Check(bool v,string msg){if(!v)throw new Exception("FAIL "+msg);Console.WriteLine($"PASS {++count} {msg}");}
bool Bad(string[] args){try{NewConfiguredWorldClientOptions.Parse(args);return false;}catch(InvalidDataException){return true;}}
string[] common=["--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config","/tmp/maps.json","--configured-world-population","/tmp/population.json",NewConfiguredNpcReadProtocol.SourceOption,"/tmp/npcs.gz",NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicyOption,"/tmp/policy.json",NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistryOption,"/tmp/registry.json",NewConfiguredManualLevelProtocol.ModeOption,NewConfiguredManualLevelProtocol.Mode];
var direct=NewConfiguredWorldClientOptions.Parse([..common,"--configured-world-token-file","/tmp/root.access-token"]);Check(!direct.OrdinaryLobbyEnabled&&direct.DirectoryTokenFile is null&&direct.TokenFile=="/tmp/root.access-token","old root token path unchanged and lobby disabled by default");
string[] extra=[NewConfiguredWorldClientOptions.OrdinaryLobbyOption,NewOrdinaryCharacterLobbyProtocol.Mode,NewConfiguredWorldClientOptions.DirectoryTokenFileOption,"/tmp/directory.access-token"];
var lobby=NewConfiguredWorldClientOptions.Parse([..common,..extra]);Check(lobby.OrdinaryLobbyEnabled&&lobby.DirectoryTokenFile=="/tmp/directory.access-token"&&lobby.TokenFile=="","directory credential has separate option and never fills root TokenFile");
Check(Bad([..common,NewConfiguredWorldClientOptions.OrdinaryLobbyOption,NewOrdinaryCharacterLobbyProtocol.Mode]),"lobby requires dedicated credential path");
Check(Bad([..common,..extra,"--configured-world-token-file","/tmp/root.access-token"]),"ambiguous root+directory credentials rejected");
Check(Bad([..common,"--configured-world-token-file","/tmp/root.access-token",NewConfiguredWorldClientOptions.DirectoryTokenFileOption,"/tmp/directory.access-token"]),"dedicated credential cannot silently enable lobby");
Check(Bad([..common,NewConfiguredWorldClientOptions.OrdinaryLobbyOption,"other",NewConfiguredWorldClientOptions.DirectoryTokenFileOption,"/tmp/directory.access-token"]),"unknown directory mode rejected");
Check(Bad([..common,NewConfiguredWorldClientOptions.OrdinaryLobbyOption,NewOrdinaryCharacterLobbyProtocol.Mode,NewConfiguredWorldClientOptions.DirectoryTokenFileOption,"relative.token"]),"directory token must be local absolute file");
Check(Bad(["--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config","/tmp/maps.json","--configured-world-population","/tmp/pop.json",..extra]),"lobby cannot attach non-normal nonmanual world");
Check(Bad([..common,..extra,NewConfiguredWorldClientOptions.OrdinaryLobbyOption,NewOrdinaryCharacterLobbyProtocol.Mode]),"duplicate lobby option rejected");
Check(Bad([..common]),"legacy direct mode still requires root token");
Console.WriteLine($"LOBBY_OPTIONS {count} PASS; no file/token contents or Main side effects");
