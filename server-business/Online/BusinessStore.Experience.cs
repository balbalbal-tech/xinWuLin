using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat.Experience;

namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // This owner already holds the same exclusive store lock used by the server.
    // All identity, HP, EXP and source effects stay in one atomic snapshot.
    internal IReadOnlyList<uint> ImportWantedExperience(TrustedWantedExperienceImport input, OrdinaryExperienceCatalog catalog)
    {
        var proposal = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        var imported = ExperienceAuthority.Import(proposal, input, catalog);
        Write(proposal);
        State = proposal;
        return imported;
    }
}
