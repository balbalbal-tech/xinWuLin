using System.Text.Json;
namespace Npc1267RealRoot;

internal static class Program
{
    internal static int Main(string[] args)
    {
        if (args.Length == 3 && args[0] == "--verify-only")
        {
            ClosureIdentity.Verify(args[1], args[2]);
            Console.WriteLine("PASS identity-only NPC1267 ten-library closure; no Store root created.");
            return 0;
        }
        if (args.Length != 6 || args[0] != "--run-one-career" || !int.TryParse(args[5], out int career) || career is not (1 or 2 or 3))
            return 64;
        Scenario? scenario = null; Exception? failure = null;
        try
        {
            ClosureIdentity.Verify(args[1], args[2]); // Same-process identity before input parsing or Store creation.
            var inputs = Inputs.Load(args[3]);
            var budget = new Budget(args[4]);
            scenario = new(inputs, budget, career);
            scenario.Run();
        }
        catch (Exception e) { failure = e; }
        finally
        {
            try { scenario?.Dispose(); }
            catch (Exception e) { failure = failure is null ? e : new AggregateException(failure, e); }
        }
        Console.WriteLine(JsonSerializer.Serialize(new { kind = "npc1267-root-result", career, passed = failure is null,
            failure = failure?.ToString(), checks = scenario?.Checks, result = scenario?.Result,
            rootsPreserved = true, coldPhase = "verified history reads only; no cold owner rebind",
            hostMainGodotNetworkExecuted = false, fixtureAuthenticationAndPositionAdapter = true }));
        return failure is null ? 0 : 1;
    }
}
