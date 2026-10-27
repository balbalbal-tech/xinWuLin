using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;

public partial class NewConfiguredWorldPresentation
{
    // Full roster, source registry and full health-page assembly are validated by the owner before these calls.
    public void AdmitNewCombatTargets(IReadOnlyCollection<uint> ids)
    {
        if (!Current || ids.Count != 210 || ids.Distinct().Count() != 210) throw new InvalidDataException("combat_presentation_target_count");
        foreach (uint id in ids)
            if (!_actors.TryGetValue(id, out var value) || value.Row.Role != "Monster" || value.Row.ClientMapId != 1 || value.Row.PrototypeId != 1087 || value.Actor.ModelPath != NewConfiguredPresentationPolicy.WulaiModelPath || !value.Mesh.IsFallback)
                throw new InvalidDataException("combat_presentation_source_identity");
        foreach (uint id in ids) { var value = _actors[id]; _actors[id] = (value.Row with { CombatEnabled = true }, value.Actor, value.Mesh); }
    }
    public void ApplyNewCombatSnapshot(long epoch, IReadOnlyCollection<NewConfiguredCombatHealthRow> rows)
    {
        if (!Current || epoch != Epoch || rows.Count != 210 || rows.Select(r => r.EntityId).Distinct().Count() != 210) throw new InvalidDataException("combat_presentation_snapshot_scope");
        foreach (var row in rows)
            if (!_actors.TryGetValue(row.EntityId, out var value) || !value.Row.CombatEnabled || value.Row.Role != "Monster" || value.Row.PrototypeId != 1087 || value.Row.ClientMapId != 1 || row.Generation < value.Row.Generation || !GodotObject.IsInstanceValid(value.Actor))
                throw new InvalidDataException("combat_presentation_life_scope");
        foreach (var row in rows)
        {
            var value = _actors[row.EntityId];
            if (!value.Actor.ApplyNewConfiguredCombatHealth(row.Generation, row.TargetRevision, row.Hp, row.MaxHp)) throw new InvalidDataException("combat_presentation_health_refused");
            _actors[row.EntityId] = (value.Row with { Generation = row.Generation, Alive = row.Hp > 0 }, value.Actor, value.Mesh);
        }
    }
    public void SelectNewCombatTarget(uint entityId)
    {
        if (!Current) return;
        foreach (var (id, value) in _actors) if (value.Row.CombatEnabled) value.Actor.SetSelected(id == entityId && value.Row.Alive);
    }
    public bool TryPickCombatMonster(Camera3D camera, Vector2 screen, out uint entityId)
    {
        entityId = 0;
        if (!Current || !IsVisibleInTree() || !screen.IsFinite() || !GodotObject.IsInstanceValid(camera) || !camera.IsInsideTree() || !GetViewport().GetVisibleRect().HasPoint(screen)) return false;
        float meshDistance = float.PositiveInfinity, labelDistance = float.PositiveInfinity; uint labelId = 0;
        foreach (var (id, value) in _actors)
        {
            if (!value.Row.CombatEnabled || value.Row.Role != "Monster" || value.Row.PrototypeId != 1087 || !value.Row.Alive || !value.Actor.IsVisibleInTree() || value.Actor.Dead || camera.IsPositionBehind(value.Actor.GlobalPosition)) continue;
            if (value.Actor.TrySourceMeshHit(camera.ProjectRayOrigin(screen), camera.ProjectRayNormal(screen), float.MaxValue, out float hit) && hit < meshDistance) { meshDistance = hit; entityId = id; }
            foreach (var label in value.Actor.GetChildren().OfType<Label3D>().Where(n => n.Name == "SourceIdentityName" && n.IsVisibleInTree()))
            {
                Vector2 anchor = camera.UnprojectPosition(label.GlobalPosition);
                if (new Rect2(anchor - new Vector2(85, 18), new Vector2(170, 36)).HasPoint(screen) && screen.DistanceSquaredTo(anchor) < labelDistance) { labelDistance = screen.DistanceSquaredTo(anchor); labelId = id; }
            }
        }
        if (entityId == 0) entityId = labelId;
        return entityId != 0;
    }
}
