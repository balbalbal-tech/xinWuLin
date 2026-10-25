namespace Jianxia2.BusinessHost;

// NEW configured-supply binds the requested definition to this proposal's captured descriptor.
// This does not provide global file/index hot-reload atomicity or replace replay ownership gates.
internal static class ConfiguredMedicineSupplyProfile
{
    internal static void RequireRequestedDefinition(ConfiguredMedicineDefinition descriptor,string? expectedDefinitionSha256)
    {
        if(descriptor.Execution.DefinitionSha256!=expectedDefinitionSha256)
            throw new InvalidOperationException("configured_medicine_supply_definition");
    }
}
