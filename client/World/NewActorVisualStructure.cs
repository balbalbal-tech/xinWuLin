namespace Jianxia2.Client.World;

// Pure evidence policy. No actor identity, health, authority or visual-similarity guesses.
internal static class NewActorVisualStructure
{
    // Godot 4.6.3 Skeleton3D resolves nonempty names before numeric indices.
    // A missing named bone must not silently fall through to a valid integer.
    internal static int ResolveBind(bool hasName, int namedBone, int indexedBone) =>
        hasName ? namedBone : indexedBone;

    internal static string? Surface(int vertices, bool finiteVertices, int[] indices,
        int[] bones, float[] weights, int? bindCount)
    {
        if (vertices < 3) return "empty_or_nonrenderable_surface";
        if (!finiteVertices) return "nonfinite_vertices";
        if (indices.Length == 0 ? vertices % 3 != 0 : indices.Length < 3 || indices.Length % 3 != 0)
            return "invalid_triangle_surface";
        if (indices.Any(i => i < 0 || i >= vertices)) return "invalid_surface_index";
        if (bindCount is null)
            return bones.Length == 0 && weights.Length == 0 ? null : "skin_mapping_missing";
        if (bindCount <= 0 || bones.Length != weights.Length || bones.Length % vertices != 0 ||
            bones.Length / vertices is not (4 or 8)) return "invalid_skin_layout";
        for (int vertex = 0, influences = bones.Length / vertices; vertex < vertices; vertex++)
        {
            float total = 0;
            for (int j = 0; j < influences; j++)
            {
                int at = vertex * influences + j;
                float weight = weights[at];
                if (!float.IsFinite(weight) || weight < 0) return "invalid_skin_weight";
                if (weight > 0 && (bones[at] < 0 || bones[at] >= bindCount)) return "invalid_skin_joint";
                total += weight;
            }
            if (!float.IsFinite(total) || total <= 0) return "invalid_skin_weight_sum";
        }
        return null;
    }
}
