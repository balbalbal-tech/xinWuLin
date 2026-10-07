using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    // Observation only: never assigns a position, model, pose or gameplay state.
    internal object CityTourVisualEvidence(string key)
    {
        if (!IsReady || _world?.Npcs.SingleOrDefault(n => n.Key == key) is not { } state || !_npcs.TryGetValue(key, out var actor))
            throw new InvalidDataException("city_actor_not_present_" + key);
        string path = "res://assets/characters/" + state.ModelResource + ".gltf";
        if (!CityTourNpcAssets.IsCityModel(state.ModelResource) || actor.ModelPath != path || actor.EntityId != CityTourNpcAssets.SourceSpawnId(state.ModelResource) ||
            actor.SourceMeshCount < 1 || !actor.IsVisibleInTree() || actor.SourceHeadingDegrees != state.HeadingDegrees || actor.CurrentClip != "idle")
            throw new InvalidDataException("city_actor_presentation_mismatch_" + key);
        var body = Nodes(actor).OfType<Node3D>().SingleOrDefault(n => SourceModelLoader.HasExactLoadedSource(n, path, CityTourNpcAssets.Closure(state.ModelResource)))
            ?? throw new InvalidDataException("city_exact_loaded_body_closure_missing_" + key);
        string? socketPath = null;
        bool? rightPropIdentity = null;
        if (key == "city-guard")
        {
            var socket = actor.ResolveSourceSocket("$youshou") ?? throw new InvalidDataException("city_guard_exact_right_socket_missing");
            var prop = socket.GetChildren().OfType<Node3D>().SingleOrDefault(n => SourceModelLoader.HasExactLoadedSource(n,
                "res://assets/characters/wea_npc_10093_spear.gltf", CityTourNpcAssets.Closure("wea_npc_10093_spear")))
                ?? throw new InvalidDataException("city_guard_exact_spear_not_attached_to_right_hand");
            if (!prop.IsVisibleInTree() || !prop.Transform.IsEqualApprox(Transform3D.Identity)) throw new InvalidDataException("city_guard_spear_root_transform");
            socketPath = socket.GetPath().ToString(); rightPropIdentity = true;
        }
        return new { key, state.Name, state.ModelResource, actor.EntityId, actor.ModelPath, actor.CurrentClip, actor.SourceHeadingDegrees,
            actor.SourceMeshCount, bodyNode = body.GetPath().ToString(), exactLoadedClosure = true, socketPath, rightPropIdentity,
            guardDefaultAnimation = key == "city-guard" ? "Current converted idle=stand_133; original Unity default=walk_21. This proves selected idle and exact prop binding, not default-animation equivalence or the three unmatched run left-hand tracks." : null };
        static IEnumerable<Node> Nodes(Node n) { yield return n; foreach (var child in n.GetChildren()) foreach (var found in Nodes(child)) yield return found; }
    }
}
