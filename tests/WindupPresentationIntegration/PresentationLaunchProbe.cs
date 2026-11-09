using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class PresentationLaunchProbe
{
 internal static void Run()
 {
  string path=Path.GetFullPath("tests/WindupFeedbackReceipt/fixture-path-not-read");
  var args=new Dictionary<string,string>{{"--configured-world-profile",NewConfiguredWorldContract.Profile},{"--configured-world-config",path},{"--configured-world-population",path},{"--configured-world-token-file",path},{NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.Mode},{NewConfiguredQuest1201Protocol.PolicyOption,path},{NewConfiguredNpcReadProtocol.SourceOption,path},{NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.Mode},{NewConfiguredAll31CombatProtocol.RegistryOption,path},{NewConfiguredManualLevelProtocol.ModeOption,NewConfiguredManualLevelProtocol.Mode},{NewConfiguredFieldAiProtocol.ModeOption,NewConfiguredMapScopedFieldPresentation.Mode},{NewConfiguredFieldPresentationV2.PolicyOption,path},{NewConfiguredPlayerHealthProtocol.ModeOption,NewConfiguredMapOwnedPlayerHealthProtocol.Mode}};
  NewConfiguredWorldClientOptions Parse()=>NewConfiguredWorldClientOptions.Parse(args.SelectMany(p=>new[]{p.Key,p.Value}).ToArray());
  if(Parse().WindupPresentationEnabled)throw new Exception("legacy default changed");args[NewFieldWindupPresentation.Option]=NewFieldWindupPresentation.Mode;if(!Parse().WindupPresentationEnabled)throw new Exception("explicit opt-in not reachable");
  int checks=2;foreach(string bad in new[]{"wrong","missingHealth","notV4"}){var copy=new Dictionary<string,string>(args);if(bad=="wrong")args[NewFieldWindupPresentation.Option]="unknown";if(bad=="missingHealth")args.Remove(NewConfiguredPlayerHealthProtocol.ModeOption);if(bad=="notV4"){args[NewConfiguredFieldAiProtocol.ModeOption]=NewConfiguredFieldPresentationV3.Mode;args[NewConfiguredPlayerHealthProtocol.ModeOption]=NewConfiguredPlayerHealthProtocol.Mode;}bool rejected=false;try{Parse();}catch(InvalidDataException){rejected=true;}if(!rejected)throw new Exception("invalid launch accepted");checks++;args=copy;}
  Console.WriteLine($"PASS {checks} actual client launch parser checks; PowerShell not executed");
 }
}
