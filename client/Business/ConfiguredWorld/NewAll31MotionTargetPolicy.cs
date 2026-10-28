using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business.ConfiguredWorld;

// Presentation only: registry membership remains mandatory at the caller.
// Normal binding is NOT a generic permission for arbitrary imported models.
internal static class NewAll31MotionTargetPolicy
{
 internal static bool Allows(NewConfiguredEntityPresentation row, NewConfiguredMeshChoice mesh,
     MonsterRow source, uint mapId, string actorModelPath)
 {
  if (!row.CombatEnabled || row.Role != "Monster" || row.ClientMapId != mapId ||
      row.EntityId != source.EntityId || row.SourceId != source.SpawnId ||
      row.PrototypeId != source.PrototypeId || row.ModelId != source.ModelId ||
      source.MapId != mapId || source.RuntimeMapId != 1_000_000UL + mapId ||
      source.EntityId != 100_000_000UL + source.SpawnId || source.Role != "Monster" ||
      source.SourceTable != "creature_spawn" || !source.SourceJoinCombat || source.SourceUndead) return false;
  // Caller additionally requires the actual mounted body+prop owned witness.
  if (NewConfiguredPresentationPolicy.IsConfiguredRetained1184(row) && !mesh.IsFallback &&
      actorModelPath == NewConfiguredPresentationPolicy.Retained1184ModelPath &&
      mesh.ModelPath == actorModelPath && mesh.ResourceName == NewConfiguredPresentationPolicy.Retained1184Resource) return true;
  if (actorModelPath != NewConfiguredPresentationPolicy.WulaiModelPath ||
      mesh.ModelPath != NewConfiguredPresentationPolicy.WulaiModelPath ||
      mesh.ResourceName != NewConfiguredPresentationPolicy.WulaiResource) return false;
  // Existing source-authorized substitution remains eligible. Native playback
  // still checks exact imported Wulai structure/tracks and server life ownership.
  if (mesh.IsFallback) return true;
  return row.ModelBindingVerified &&
      row.PrototypeId == NewConfiguredPresentationPolicy.WulaiPrototypeId &&
      row.ModelId == NewConfiguredPresentationPolicy.WulaiModelId &&
      row.ResourceName == NewConfiguredPresentationPolicy.WulaiResource;
 }
}
