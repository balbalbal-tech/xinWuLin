using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// QA-only binding/geometry fixture in the actual Client assembly. DTO values are
// synthetic observations; this bypasses no production network acceptance path.
internal partial class AdventureView
{
    internal void QaBeginMonsterView(AdventureMovementState movement, long authentication, string mapEpoch)
    {
        Clear(false);
        _binding = new Binding(authentication, movement.CharacterId, movement.CharacterGeneration, movement.Session,
            1011, "male", movement.GsMap, movement.ClientMap, movement.PolicyId, movement.PolicyVersion, movement.NavigationSha256, mapEpoch);
        _latest = movement; Phase = "loading";
    }
    internal void QaPublishMonsterGeometry()
    {
        if (_binding is not { } binding || _latest is not { } movement || _held is not null)
            throw new InvalidOperationException("qa_geometry_requires_fresh_binding");
        var profile = AdventureMapProfiles.Find(binding.GsMap, binding.ClientMap) ?? throw new InvalidDataException("real_combat_map_profile_missing");
        var root = new Node3D { Name = "QaActualCombatMap", Visible = false }; AddChild(root); CreatedScenes++;
        try
        {
            var map = new MapLoader(); root.AddChild(map); map.LoadMap(profile.MapPath);
            if (map.MapId != 10008) throw new InvalidDataException("real_combat_map_id_mismatch");
            var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 13, Near = .001f, Far = 30,
                RotationDegrees = new(-90, 0, 0), Position = map.RenderActorPosition(movement.Position) + new Vector3(0, 14.001f, 0), Current = true };
            root.AddChild(camera); _held = root; _map = map; _camera = camera;
            root.Visible = true; Phase = "ready"; SyncCombatTestActors();
        }
        catch { ReleaseScene(root); _held = null; _map = null; _camera = null; ReleasedScenes++; throw; }
    }
    internal ActorView[] QaCombatActorReferences() => _combatActors.OrderBy(p => p.Key).Select(p => p.Value.Actor).ToArray();
    internal CombatTestMonsterFrame? QaCombatFrame => _combatProjection.Frame;
    internal string QaCombatLabel(long id) => _combatActors[id].Label.Text;
    internal static void QaVerifyMonsterResourcesAt(CombatTestMonsterFrame frame, string isolatedProject) => VerifyCombatModelClosuresAt(frame, isolatedProject);
}
