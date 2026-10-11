using Godot;
using System.Security.Cryptography;
using NVector = System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Blade;

/// <summary>Isolated, caller-clocked original trail geometry/material. No game cast hook.
/// Begin/Advance endpoints are already transformed UNITY-WORLD coordinates, not guessed sockets.
/// The owner must sample once per presentation frame; no timer or combat event is scheduled here.</summary>
public sealed partial class SourceBladeTrailMesh : Node3D
{
    internal const string TexturePath = "res://assets/skill-visual/blade-source/dg_03_0.png";
    internal const string TextureSha256 = "7ab8441d97513e36d1d503225131448483c5ccf7648955cb699a62cdea18ae53";
    internal const double OriginalRootLifetime = 1.5;
    internal const string ShaderCode = """
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        void fragment() {
            vec2 uv=vec2(UV.x,1.0-UV.y);
            // Original importer: bilinear, mipmaps enabled. NEW compatibility LOD
            // approximation uses an isotropic footprint and nearest mip level.
            // Original Unity generated mip bytes/native LOD are not certified.
            vec2 texel_uv=uv*vec2(textureSize(original_texture,0));
            vec2 dx=dFdx(texel_uv),dy=dFdy(texel_uv);
            float lambda=0.5*log2(max(max(dot(dx,dx),dot(dy,dy)),0.00000001));
            float max_lod=floor(log2(float(max(textureSize(original_texture,0).x,textureSize(original_texture,0).y))));
            float lod=clamp(floor(lambda+0.5),0.0,max_lod);
            vec4 c=textureLod(original_texture,uv,lod);
            ALBEDO=c.rgb;
            ALPHA=c.a;
        }
        """;
    private readonly SourceBladeTrailGeometry _geometry = new();
    private ArrayMesh? _mesh;
    private MeshInstance3D? _display;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private ImageTexture? _texture;
    private bool _exited;
    private double _age, _duration;
    internal SourceBladeTrailGeometry Geometry => _geometry;
    internal double Age => _age;
    internal bool Active => !_exited && _geometry.Active;
    internal ArrayMesh? MeshForInspection => Usable() ? _mesh : null;
    internal MeshInstance3D? DisplayForInspection => Usable() ? _display : null;
    internal ShaderMaterial? MaterialForInspection => Usable() ? _material : null;
    private bool Usable() => !_exited && GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() && IsInsideTree();
    internal bool Begin(long owner, NVector unityStart, NVector unityEnd, double duration = OriginalRootLifetime)
    {
        if (!Usable() || !double.IsFinite(duration) || duration <= 0 || duration > OriginalRootLifetime) return false;
        // Validate before touching current owned mesh. A stale Begin is a no-op.
        if (!_geometry.Begin(owner, unityStart, unityEnd)) return false;
        _age = 0; _duration = duration;
        try { EnsureResources(); Upload(); return true; }
        catch { _geometry.Retire(owner); ReleaseNative(); throw; }
    }
    internal bool Advance(long owner, float delta, NVector unityStart, NVector unityEnd)
    {
        if (!Usable() || !_geometry.Advance(owner, delta, unityStart, unityEnd)) return false;
        _age += delta;
        if (_age >= _duration) _geometry.Retire(owner);
        try { if (!_geometry.Active) ClearMesh(); else Upload(); }
        catch { _geometry.Retire(owner); ReleaseNative(); throw; }
        return true;
    }
    internal bool StopSmoothly(long owner, float seconds) => Usable() && _geometry.StopSmoothly(owner, seconds);
    internal bool Retire(long owner)
    {
        if (!Usable() || !_geometry.Retire(owner)) return false;
        ClearMesh(); return true;
    }
    private void EnsureResources()
    {
        if (_mesh is not null) return;
        byte[] bytes = File.ReadAllBytes(ProjectSettings.GlobalizePath(TexturePath));
        if (bytes.Length != 5860 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != TextureSha256)
            throw new InvalidDataException("blade_original_texture_identity");
        using var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GetWidth() != 64 || image.GetHeight() != 64)
            throw new InvalidDataException("blade_original_texture_decode");
        if (image.GenerateMipmaps() != Error.Ok) throw new InvalidDataException("blade_original_mipmap_generation");
        _texture = ImageTexture.CreateFromImage(image);
        _shader = new Shader { Code = ShaderCode };
        _material = new ShaderMaterial { Shader = _shader };
        _material.SetShaderParameter("original_texture", _texture);
        _mesh = new ArrayMesh();
        _display = new MeshInstance3D { Name = "OriginalBladeTrailStrip", Mesh = _mesh,
            MaterialOverride = _material, TopLevel = true,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(_display);
        // Source VertexPool stores world vertices. The child deliberately ignores
        // this root/ancestors' transforms; incoming points must contain the full pose.
        _display.GlobalTransform = Transform3D.Identity;
    }
    private void Upload()
    {
        if (_mesh is null || !GodotObject.IsInstanceValid(_mesh) || _display is null || !GodotObject.IsInstanceValid(_display))
            throw new InvalidOperationException("blade_owned_native_mesh_retired");
        var vertices = new Vector3[SourceBladeTrailGeometry.VertexCount];
        var uvs = new Vector2[SourceBladeTrailGeometry.VertexCount];
        for (int i = 0; i < vertices.Length; i++)
        {
            var v = _geometry.Vertices[i]; vertices[i] = new Vector3(v.X, v.Y, -v.Z);
            var uv = _geometry.Uvs[i]; uvs[i] = new Vector2(uv.X, uv.Y);
        }
        using var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices; arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        arrays[(int)Mesh.ArrayType.Index] = _geometry.Indices.ToArray();
        _mesh.ClearSurfaces(); _mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        _display.Visible = true;
    }
    private void ClearMesh()
    {
        if (_display is not null && GodotObject.IsInstanceValid(_display)) _display.Visible = false;
        if (_mesh is not null && GodotObject.IsInstanceValid(_mesh)) _mesh.ClearSurfaces();
    }
    public override void _ExitTree()
    {
        _exited = true; _geometry.Retire(_geometry.Owner);
        ReleaseNative();
    }
    private void ReleaseNative()
    {
        ClearMesh();
        if (_display is not null && GodotObject.IsInstanceValid(_display))
        { _display.Mesh = null; _display.MaterialOverride = null; _display.QueueFree(); }
        _display = null;
        _mesh?.Dispose(); _mesh = null; _material?.Dispose(); _material = null;
        _shader?.Dispose(); _shader = null; _texture?.Dispose(); _texture = null;
    }
}
