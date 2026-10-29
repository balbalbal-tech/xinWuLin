using System.Text.Json;
namespace Jianxia2.Client.Business;
internal static partial class MobileBootstrapAssets
{
    // Derived from the verified original glTF, never a map/spawn/prototype admission list.
    internal sealed record OriginalNpcPropSocket(string Hand, string PropPath, bool Joint, string ParentName, bool ParentJoint);
    private static IReadOnlyList<OriginalNpcPropSocket> ReadNpcPropSockets(JsonElement scene,
        IReadOnlyList<(string Hand, string Path)> props)
    {
        var nodes = scene.GetProperty("nodes").EnumerateArray().ToArray();
        var parents = new Dictionary<int, int>();
        for (int i = 0; i < nodes.Length; i++)
            if (nodes[i].TryGetProperty("children", out var children))
                foreach (var child in children.EnumerateArray())
                {
                    int index = child.GetInt32();
                    if (index < 0 || index >= nodes.Length || !parents.TryAdd(index, i))
                        throw new InvalidDataException("npc_prop_original_parent_graph");
                }
        var joints = scene.GetProperty("skins").EnumerateArray()
            .SelectMany(s => s.GetProperty("joints").EnumerateArray().Select(j => j.GetInt32())).ToHashSet();
        var result = new List<OriginalNpcPropSocket>();
        foreach (var prop in props)
        {
            var matches = Enumerable.Range(0, nodes.Length).Where(i =>
                nodes[i].TryGetProperty("name", out var name) && name.GetString() == prop.Hand).ToArray();
            if (matches.Length != 1 || !parents.TryGetValue(matches[0], out int parent) ||
                !nodes[parent].TryGetProperty("name", out var parentName) || string.IsNullOrEmpty(parentName.GetString()) ||
                nodes.Count(n => n.TryGetProperty("name", out var pn) && pn.GetString() == parentName.GetString()) != 1 ||
                joints.Contains(matches[0]) && !joints.Contains(parent))
                throw new InvalidDataException("npc_prop_original_socket_structure_unsupported");
            result.Add(new(prop.Hand, prop.Path, joints.Contains(matches[0]), parentName.GetString()!, joints.Contains(parent)));
        }
        return result.AsReadOnly();
    }
}
