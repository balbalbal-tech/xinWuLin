using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private sealed record ConfiguredNpcPropNode(Node Node, Node? Parent, Transform3D? LocalTransform);
    private sealed record ConfiguredNpcPropOwner(MobileBootstrapAssets.OriginalNpcPropSocket Source,
        Node3D Socket, Skeleton3D Skeleton, int SocketBone, int ParentBone, Node3D Root,
        Transform3D RootTransform, Retained1184Mesh[] Meshes, ConfiguredNpcPropNode[] Nodes);

    private ConfiguredNpcPropOwner[] CaptureConfiguredNpcProps(IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure, string? left, string? right)
    {
        var sources = closure[0].NpcPropSockets ?? Array.Empty<MobileBootstrapAssets.OriginalNpcPropSocket>();
        if (closure.Count != 1 + sources.Count || _nativeProps.Count != sources.Count)
            throw new InvalidDataException("configured_npc_prop_count");
        var expected = new[] { (Hand: "$zuoshou", Path: left), (Hand: "$youshou", Path: right) }.Where(x => x.Path is not null).ToArray();
        if (sources.Count != expected.Length || sources.Where((x, i) => x.Hand != expected[i].Hand || x.PropPath != expected[i].Path).Any())
            throw new InvalidDataException("configured_npc_prop_source_binding");
        var result = new List<ConfiguredNpcPropOwner>();
        for (int i = 0; i < sources.Count; i++)
        {
            var source = sources[i]; var proof = closure[i + 1];
            if (source.PropPath != proof.Path || !_nativeProps.TryGetValue(source.Hand, out var prop) ||
                prop.Path != proof.Path || !RetainedLive(prop.Node) ||
                !_sockets.TryGetValue(source.Hand, out var socket) || !RetainedLive(socket) ||
                !_model!.IsAncestorOf(socket) || prop.Node.GetParent() != socket ||
                prop.Node.Position != Vector3.Zero || prop.Node.Rotation != Vector3.Zero || !prop.Node.Scale.IsFinite() ||
                !SourceModelLoader.HasExactLoadedSource(prop.Node, proof.Path, proof.Files))
                throw new InvalidDataException("configured_npc_prop_original_instance");
            var skeletons = DescendantSkeletons(_model).Where(s => s.FindBone(source.ParentName) >= 0 &&
                (!source.Joint || s.FindBone(source.Hand) >= 0)).ToArray();
            if (skeletons.Length != 1) throw new InvalidDataException("configured_npc_prop_unique_source_skeleton");
            var skeleton = skeletons[0]; int parent = skeleton.FindBone(source.ParentName), bone = skeleton.FindBone(source.Hand);
            var meshes = RetainedNodes(prop.Node).OfType<MeshInstance3D>().ToArray();
            if (meshes.Length == 0 || meshes.Any(m => m.Skin is not null) ||
                RetainedNodes(prop.Node).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0))
                throw new InvalidDataException("configured_npc_prop_static_structure");
            var owner = new ConfiguredNpcPropOwner(source, socket, skeleton, bone, parent, prop.Node,
                prop.Node.Transform, meshes.Select(CaptureRetainedMesh).ToArray(),
                RetainedNodes(prop.Node).Select(n => new ConfiguredNpcPropNode(n, n.GetParent(), n is Node3D spatial ? spatial.Transform : null)).ToArray());
            if (!ConfiguredNpcPropCurrent(owner, true)) throw new InvalidDataException("configured_npc_prop_socket");
            result.Add(owner);
        }
        return result.ToArray();
    }

    private bool ConfiguredNpcPropCurrent(ConfiguredNpcPropOwner owner, bool full)
    {
        var source = owner.Source;
        if (!RetainedLive(_model) || !RetainedLive(owner.Root) || !RetainedLive(owner.Socket) || !RetainedLive(owner.Skeleton) ||
            !_model!.IsAncestorOf(owner.Socket) || !_model.IsAncestorOf(owner.Skeleton) ||
            owner.Root.GetParent() != owner.Socket || owner.Root.Transform != owner.RootTransform ||
            !_nativeProps.TryGetValue(source.Hand, out var prop) || !ReferenceEquals(prop.Node, owner.Root) || prop.Path != source.PropPath ||
            !_sockets.TryGetValue(source.Hand, out var socket) || !ReferenceEquals(socket, owner.Socket) ||
            owner.ParentBone < 0 || owner.ParentBone >= owner.Skeleton.GetBoneCount() ||
            owner.Skeleton.GetBoneName(owner.ParentBone).ToString() != source.ParentName) return false;
        if (source.Joint)
        {
            if (owner.Socket is not BoneAttachment3D joint || owner.SocketBone < 0 ||
                owner.SocketBone >= owner.Skeleton.GetBoneCount() || owner.Skeleton.GetBoneName(owner.SocketBone).ToString() != source.Hand ||
                owner.Skeleton.GetBoneParent(owner.SocketBone) != owner.ParentBone ||
                !ConfiguredNpcBoneSocket(joint, owner.Skeleton, owner.SocketBone, source.Hand)) return false;
        }
        else if (owner.Socket.GetClass() != "Node3D" || owner.Socket.Name.ToString() != source.Hand || owner.SocketBone >= 0 ||
            owner.Socket.GetParent() is not BoneAttachment3D parent ||
            !ConfiguredNpcBoneSocket(parent, owner.Skeleton, owner.ParentBone, source.ParentName)) return false;
        if (!full) return true;
        var nodes = RetainedNodes(owner.Root).ToArray();
        if (nodes.Length != owner.Nodes.Length || nodes.Any(n => !owner.Nodes.Any(saved => ReferenceEquals(saved.Node, n))) ||
            owner.Nodes.Any(n => !RetainedLive(n.Node) || n.Node.GetParent() != n.Parent ||
                n.LocalTransform is { } transform && (n.Node is not Node3D spatial || spatial.Transform != transform))) return false;
        var meshes = RetainedNodes(owner.Root).OfType<MeshInstance3D>().ToArray();
        if (meshes.Length != owner.Meshes.Length || meshes.Any(m => !owner.Meshes.Any(x => ReferenceEquals(x.Node, m))) ||
            RetainedNodes(owner.Root).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0)) return false;
        return owner.Meshes.All(m => RetainedLive(m.Node) && (ReferenceEquals(owner.Root, m.Node) || owner.Root.IsAncestorOf(m.Node)) &&
            ReferenceEquals(m.Node.Mesh, m.Mesh) && m.Node.Skin is null && m.Node.Transform == m.Transform);
    }
    private static bool ConfiguredNpcBoneSocket(BoneAttachment3D socket, Skeleton3D skeleton, int bone, string name) =>
        socket.GetParent() == skeleton && socket.GetSkeleton() == skeleton && !socket.UseExternalSkeleton && !socket.OverridePose &&
        socket.Name.ToString() == name && socket.BoneName.ToString() == name && socket.BoneIdx == bone;
    private static IEnumerable<Node> ConfiguredNpcBodyNodes(Node root, ConfiguredNpcPropOwner[] props) =>
        RetainedNodes(root).Where(n => !props.Any(p => ReferenceEquals(p.Root, n) || p.Root.IsAncestorOf(n)));
    private static void RequireConfiguredNpcBodyTopology(Node3D body, MobileBootstrapAssets.ModelClosure closure,
        int expectedSkinCount, ConfiguredNpcPropOwner[] props)
    {
        var nodes = ConfiguredNpcBodyNodes(body, props).ToArray();
        var meshes = nodes.OfType<MeshInstance3D>().ToArray();
        if (closure.Topology is not { } source || source.SkinCount != expectedSkinCount || source.SkinCount < 1 ||
            meshes.Count(m => m.Skin is not null) != source.SkinnedMeshNodes ||
            meshes.Count(m => m.Skin is null) != source.RigidMeshNodes ||
            nodes.OfType<AnimationPlayer>().Count() != 1 ||
            nodes.OfType<AnimationPlayer>().Single().GetAnimationList().Length != source.AnimationCount)
            throw new InvalidDataException("configured_npc_prop_body_original_topology");
    }

}
