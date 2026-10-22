using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed partial class New_CanonicalCreatureState
{
    internal static Template ConfiguredTemplate(MobileConfiguredSpawnDescriptor d)
    {
        MobileConfiguredSpawnCatalog.RequireCanonical(d);
        if(d.Role==MobileConfiguredSpawnRole.CombatMonster)
        {
            var baseline=RequireTemplateContract(8,28732).Template;
            return baseline with{SpawnId=d.RuntimeUid,X=d.X,Y=d.Y,Z=d.Z,SourceHeadingDegrees=d.Heading,ConfiguredSpawn=d};
        }
        // NEW display-only merchant. The pinned Unity source has this exact row;
        // no GS template, collision model, original HP, or attack authority is inferred.
        return new("NEW-configured-noncombat-template-v1",d.SourceSha256,d.DisplaySha256,d.RuntimeUid,d.PrototypeId,d.ModelId,d.Name,d.X,d.Y,d.Z,d.Heading,0,80,1,0,0,0,0,0,0,0,0){ConfiguredSpawn=d};
    }
    private static void ValidateConfiguredTemplate(Template v,MobileConfiguredSpawnDescriptor d)
    {
        MobileConfiguredSpawnCatalog.RequireCanonical(d);
        if(v!=ConfiguredTemplate(d)||v.EnduranceCamp)throw new InvalidDataException("configured_template_exact_descriptor");
    }
}
