using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Current-schema task worlds opt into explicitly NEW semantic contacts. The
    // descriptor factory owns presentation provenance; no GS spawn is inferred.
    partial void CollectConfiguredTaskNpcDescriptors(List<MobileConfiguredSpawnDescriptor> result)
    {
        if(_mobileTaskFlowV2Catalog is null)return;
        // The explicit NEW source adapter uses only already loaded exact GS roots.
        // Do not append the old task-only fixture. Default/readonly/legacy unchanged.
        if(_sourceWorldStartup?.FixedTaskContacts is not null)return;
        foreach(var role in _mobileTaskFlowV2Catalog.MobileNpcRoles)
        {
            var configured=MobileConfiguredSpawnCatalog.TaskNonCombatNpcs.SingleOrDefault(x=>x.RuntimeUid==role.SourceSpawnId);
            if(configured is not null)
            {
                MobileConfiguredSpawnCatalog.RequireCanonical(configured);
                if(configured.Role!=MobileConfiguredSpawnRole.NonCombatNpc||configured.MapId!=role.MapId||
                    configured.GsMapId!=role.SourceMapId||configured.PrototypeId!=role.EntryId||configured.ModelId!=role.ModelId||
                    configured.Name!=role.Name||Math.Abs(configured.X-role.X)>0.00001||Math.Abs(configured.Z-role.Z)>0.00001||
                    configured.SourceTemplateKey.Length!=0)
                    throw new InvalidDataException("mobile_task_configured_contact_binding");
                result.Add(configured);continue;
            }
            // Existing noncombat templates remain on their existing lifecycle;
            // this branch is a capability check, not a new spawn or task-ID rule.
            var legacy=New_CanonicalCreatureState.TemplateContracts.SingleOrDefault(x=>x.SpawnId==role.SourceSpawnId&&x.MapId==role.MapId);
            if(legacy is null||legacy.Template.PrototypeId!=role.EntryId||legacy.Template.ModelId!=role.ModelId||
                legacy.Template.Race!=1||Math.Abs(legacy.Template.X-role.X)>0.00001||Math.Abs(legacy.Template.Z-role.Z)>0.00001)
                throw new InvalidDataException("mobile_task_unbound_contact");
        }
    }
}
