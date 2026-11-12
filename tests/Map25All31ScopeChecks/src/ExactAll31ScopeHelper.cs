// Test-only type shell. Exact candidate helper follows; no WorldSave constructor or store implementation.
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public sealed class NewConfiguredManualLevelWorldSave
{
    internal static void RequireCompleteAll31Catalog(NewConfiguredWorldCatalog catalog,string populationSha)
    {
        var actualMaps=catalog.PlayableMaps.Select(m=>m.ClientMapId).Order().ToArray();
        if(!actualMaps.SequenceEqual(All31Registry.AllowedMaps))
            throw new InvalidDataException($"all31_exact_catalog_population_scope:catalogHistoricalId={All31Registry.MapConfigurationSha256};catalogContentIdentity={catalog.IdentitySha256};populationHistoricalId={All31Registry.PopulationSha256};populationContentIdentity={populationSha};mapIdsExpected=[{string.Join(",",All31Registry.AllowedMaps)}];mapIdsActual=[{string.Join(",",actualMaps)}];missingMapIds=[{string.Join(",",All31Registry.AllowedMaps.Except(actualMaps))}];extraMapIds=[{string.Join(",",actualMaps.Except(All31Registry.AllowedMaps))}]");
    }
}
