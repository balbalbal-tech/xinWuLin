using Godot;
using Jianxia2.Client.World;
using NVector = System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Weituo;

// Narrow shared Ready/Hit conversion extracted from the existing source previews.
// Pure profiles/timelines remain unchanged. No preview node or replacement actor is instantiated.
internal static class WeituoEffectAssets
{
    internal static Vector3 V(NVector value) => new(value.X, value.Y, value.Z);
    internal static Quaternion Q(System.Numerics.Quaternion value) => new(value.X, value.Y, value.Z, value.W);
    internal static bool Valid(Node? node) => node is not null && GodotObject.IsInstanceValid(node) &&
        !node.IsQueuedForDeletion() && node.IsInsideTree();
    // Matches the original source-preview material conversion, including source UV ST and tint.
    // Mip generation/filtering remains NEW compatibility behavior, not Unity importer pixel parity.
    internal const string ShaderCode = """
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        uniform vec4 original_texture_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_tint : source_color=vec4(1.0);
        void fragment(){vec2 uv=UV*original_texture_st.xy+original_texture_st.zw;
            vec4 c=texture(original_texture,vec2(uv.x,1.0-uv.y))*original_tint;ALBEDO=c.rgb;ALPHA=c.a;}
        """;
    internal static ArrayMesh CreateMesh(IEnumerable<NVector> vertices, IEnumerable<NVector> normals,
        IEnumerable<System.Numerics.Vector2> uvs, IEnumerable<int> indices)
    {
        using var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices.Select(V).ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals.Select(V).ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = uvs.Select(v => new Vector2(v.X, v.Y)).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = indices.ToArray();
        var mesh = new ArrayMesh();
        try { mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays); return mesh; }
        catch { mesh.Dispose(); throw; }
    }
    internal static ImageTexture LoadTexture(string name)
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), WeituoSourceData.Root + name, default, 1_500_000);
        using var image = new Image();
        // Provenance digests belong to offline QA; runtime uses the fixed original
        // path, bounded read and actual decoder, consistent with existing clients.
        if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GenerateMipmaps() != Error.Ok)
            throw new InvalidDataException("weituo_original_texture_decode");
        return ImageTexture.CreateFromImage(image);
    }
}
