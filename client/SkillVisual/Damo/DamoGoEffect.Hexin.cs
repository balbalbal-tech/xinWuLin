using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Damo;

public partial class DamoGoEffect
{
    private DamoGoHexinSourceData? _hexinData;
    private readonly List<MeshInstance3D> _hexinParticles = new(2);
    private readonly List<ArrayMesh> _hexinMeshes = new(2);
    private ShaderMaterial? _hexinMaterial;
    private ImageTexture? _hexinTexture;
    internal IReadOnlyList<MeshInstance3D> HexinParticlesForInspection => _hexinParticles.AsReadOnly();
    internal ShaderMaterial? HexinMaterialForInspection => _hexinMaterial;
    private void AddOriginalHexin()
    {
        string root = ProjectSettings.GlobalizePath("res://");
        _hexinData = DamoGoHexinSourceData.Parse(AssetFile.Read(root, DamoGoSourceData.Root + DamoGoHexinSourceData.Profile,
            default, 150_000));
        byte[] bytes = AssetFile.Read(root, DamoGoSourceData.Root + DamoGoHexinSourceData.Texture, default, 1_500_000);
        using var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GenerateMipmaps() != Error.Ok)
            throw new InvalidDataException("damo_go_hexin_original_texture_decode");
        _hexinTexture = ImageTexture.CreateFromImage(image);
        _hexinMaterial = new ShaderMaterial { Shader = _shader };
        _hexinMaterial.SetShaderParameter("original_texture", _hexinTexture);
        // Exact original material repeats U twice. No particle tint/alpha input.
        _hexinMaterial.SetShaderParameter("original_texture_st", new Vector4(2, 1, 0, 0));
        foreach (var layer in _hexinData.Layers)
        {
            var mesh = CreateMesh(layer.Vertices, layer.Normals, layer.Uvs, layer.Indices);
            _hexinMeshes.Add(mesh);
            var particle = new MeshInstance3D { Name = "DamoOriginal_" + layer.Name, Mesh = mesh, Visible = false,
                MaterialOverride = _hexinMaterial, TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(particle); _hexinParticles.Add(particle);
            SourceRenderOrder.Track(particle, 8, 0, 3000, -GlobalPosition.Z, boundsCenter: true);
        }
    }
    private void ApplyOriginalHexin()
    {
        for (int i = 0; i < _hexinParticles.Count; i++)
        {
            var particle = _hexinParticles[i]; var layer = _hexinData!.Layers[i];
            particle.Visible = _timeline.Active && layer.IsVisible(Age);
            if (particle.Visible)
                particle.GlobalTransform = new(new Basis(Q(layer.Rotation)) * Basis.Identity.Scaled(V(layer.SizeAtAge(Age))),
                    V(_timeline.CapturedPosition + layer.Position));
        }
    }
    private void ReleaseHexin()
    {
        foreach (var particle in _hexinParticles)
            if (GodotObject.IsInstanceValid(particle))
            { particle.Visible = false; SourceRenderOrder.Forget(particle); particle.Mesh = null; particle.MaterialOverride = null; }
        _hexinParticles.Clear();
        _hexinMaterial?.Dispose(); _hexinMaterial = null;
        _hexinTexture?.Dispose(); _hexinTexture = null;
        foreach (var mesh in _hexinMeshes) mesh.Dispose();
        _hexinMeshes.Clear(); _hexinData = null;
    }
}
