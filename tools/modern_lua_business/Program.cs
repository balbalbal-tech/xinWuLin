using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessScripts;

try
{
    if(args.Length>0 && args[0].StartsWith("npc-",StringComparison.Ordinal))return NpcLearningCli.Run(args);
    if (args.Length < 3) throw new ArgumentException("usage: init data save player generation task149 slots | replay data save player generation | inspect data save");
    static long Number(string value) => long.Parse(value, CultureInfo.InvariantCulture);
    IReadOnlyList<ActorSeed>? seeds = args[0] switch
    {
        "init" when args.Length == 7 => [new(Number(args[3]), checked((int)Number(args[4])), checked((int)Number(args[6])), Number(args[5]))],
        "replay" when args.Length == 5 => null,
        "inspect" when args.Length == 3 => null,
        _ => throw new ArgumentException("invalid_command_arguments")
    };
    using FishTaskService service = new(args[1], args[2], seeds);
    ExecutionResult? result = args[0] == "replay" ? service.ReplayOnDeath(new(Number(args[3]), checked((int)Number(args[4])))) : null;
    BusinessState state = service.Snapshot();
    Console.WriteLine(JsonSerializer.Serialize(new { runtime = FishTaskService.RuntimeVersion, scope = "derived-OnDeath-entry-only", result, state,
        messages = state.Events.Where(e => e.Kind is "Msg2Player" or "TaskTip").Select(e => new { e.Player, e.Kind, text = FishTaskService.DisplayMessage(e), e.MessageBase64 }) }, new JsonSerializerOptions { WriteIndented = true }));
    return result is not null && (!result.ScriptSucceeded || !result.Saved) ? 2 : 0;
}
catch (Exception ex) { Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message); return 1; }
