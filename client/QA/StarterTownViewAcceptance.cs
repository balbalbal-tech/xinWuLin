using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    internal (long Epoch, ulong Instance, Vector3 Position)? StarterTownCameraProbe =>
        _camera is null ? null : (_epoch, _camera.GetInstanceId(), _camera.Position);
    // Read the production projection without moving the camera, actor or target.
    internal object StarterTownTrainingPointerEvidence(int id, Vector2 pointer)
    {
        if (_camera is null || _player is null || !_starterTargets.TryGetValue(id, out var target))
            return new { ready = false };
        Vector2 feet = _camera.UnprojectPosition(target.Actor.GlobalPosition);
        Vector2 head = _camera.UnprojectPosition(target.Actor.GlobalPosition + new Vector3(0, .08f, -.9f));
        var rect = new Rect2(Math.Min(feet.X, head.X) - 21, Math.Min(feet.Y, head.Y) - 8,
            Math.Abs(feet.X - head.X) + 42, Math.Abs(feet.Y - head.Y) + 24);
        bool hit = TryStarterTrainingTarget(pointer, out int picked);
        return new { ready = IsReady, epoch = _epoch, generation = _binding?.Generation,
            playerInstance = _player.GetInstanceId(), cameraInstance = _camera.GetInstanceId(),
            player = V(_player.Position), playerDestination = V(_player.DesiredPosition), camera = V(_camera.Position),
            target = id, picked = hit ? picked : 0, point = new { x = pointer.X, y = pointer.Y },
            bounds = new { x = rect.Position.X, y = rect.Position.Y, width = rect.Size.X, height = rect.Size.Y },
            moving = _latest?.Moving, positionRevision = _latest?.PositionRevision };
        static object V(Vector3 p) => new { x = p.X, y = p.Y, z = p.Z };
    }
    // Observe exact bytes actually loaded, without assigning pose or state.
    internal object StarterTownVisualEvidence(string key)
    {
        if (!IsReady || _world?.Npcs.SingleOrDefault(n => n.Key == key) is not { } state || !_npcs.TryGetValue(key, out var actor))
            throw new InvalidDataException("town_actor_not_present_" + key);
        string path = "res://assets/characters/" + state.ModelResource + ".gltf";
        if (!StarterTownNpcAssets.IsTownModel(state.ModelResource) || !StarterTownNpcAssets.NpcValid(state) || actor.ModelPath != path ||
            actor.EntityId != StarterTownNpcAssets.SourceSpawnId(state.ModelResource) || actor.SourceMeshCount < 1 ||
            !actor.IsVisibleInTree() || actor.SourceHeadingDegrees != state.HeadingDegrees || actor.CurrentClip != "idle")
            throw new InvalidDataException("town_actor_presentation_mismatch_" + key);
        var body = Nodes(actor).OfType<Node3D>().SingleOrDefault(n => SourceModelLoader.HasExactLoadedSource(n, path, StarterTownNpcAssets.Closure(state.ModelResource)))
            ?? throw new InvalidDataException("town_exact_loaded_body_closure_missing_" + key);
        return new { key, state.Name, state.ModelResource, actor.EntityId, actor.ModelPath, actor.CurrentClip, actor.SourceHeadingDegrees,
            actor.SourceMeshCount, bodyNode = body.GetPath().ToString(), exactLoadedClosure = true,
            scope = "Original Unity display actor under explicit NEW semantic GS-role pairing; original GS spawn/template equivalence is unproved." };
        static IEnumerable<Node> Nodes(Node node) { yield return node; foreach (var child in node.GetChildren()) foreach (var found in Nodes(child)) yield return found; }
    }
}
