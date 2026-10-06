using System.Text.Json;
if (args.Length != 1) throw new ArgumentException("repository-root required");
int catalog = MonsterConfigurationChecks.Run(Path.GetFullPath(args[0]));
int rewards = ScriptedRewardChecks.Run();
Console.WriteLine(JsonSerializer.Serialize(new
{
    success = true, catalogAssertions = catalog, rewardProjectionAssertions = rewards,
    totalAssertions = catalog + rewards,
    scope = "managed source catalog and pure reward-suffix projection; no GS execution, combat, native host outcomes or persistence"
}, new JsonSerializerOptions { WriteIndented = true }));
