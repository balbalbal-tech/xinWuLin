using System.Text.Json;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.WantedCombat.Experience;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal IReadOnlyList<uint> ImportPlayerGrowth(TrustedPlayerGrowthImport input, OrdinaryExperienceCatalog catalog)
    {
        var proposal = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        var imported = PlayerGrowthService.Import(proposal, input, catalog);
        Write(proposal); State = proposal; return imported;
    }
}
