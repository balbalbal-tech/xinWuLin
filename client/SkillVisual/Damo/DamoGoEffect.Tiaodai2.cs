using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Damo;

public partial class DamoGoEffect
{
    private ShaderMaterial? _tiaodai2Material;
    private ImageTexture? _tiaodai2Texture;
    internal ShaderMaterial? Tiaodai2MaterialForInspection => _tiaodai2Material;
    private void AddOriginalTiaodai2(DamoGoSourceData data)
    {
        string root = ProjectSettings.GlobalizePath("res://");
        DamoGoTiaodai2SourceData.Validate(AssetFile.Read(root, DamoGoSourceData.Root + DamoGoTiaodai2SourceData.Profile,
            default, 20_000), data);
        byte[] bytes = AssetFile.Read(root, DamoGoSourceData.Root + DamoGoTiaodai2SourceData.Texture, default, 1_500_000);
        using var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GenerateMipmaps() != Error.Ok)
            throw new InvalidDataException("damo_go_tiaodai2_original_texture_decode");
        _tiaodai2Texture = ImageTexture.CreateFromImage(image);
        _tiaodai2Material = new ShaderMaterial { Shader = _shader };
        _tiaodai2Material.SetShaderParameter("original_texture", _tiaodai2Texture);
        // Same original mesh/motion, one burst particle. Shape/Size/Trail disabled.
        // Same exact Unlit/Transparent shader ignores particle ColorModule alpha.
        for (int i = 0; i < DamoGoTiaodai2SourceData.BurstCount; i++)
        {
            var particle = new MeshInstance3D { Name = "DamoOriginalTiaodai2_" + i, Mesh = _mesh,
                MaterialOverride = _tiaodai2Material, TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(particle); _particles.Add(particle);
            // Original OnSfxLoadFinish overrides all child renderers to modle/0.
            SourceRenderOrder.Track(particle, 8, 0, 3000, -GlobalPosition.Z, boundsCenter: true);
        }
    }
    private void ReleaseTiaodai2()
    {
        _tiaodai2Material?.Dispose(); _tiaodai2Material = null;
        _tiaodai2Texture?.Dispose(); _tiaodai2Texture = null;
    }
}
