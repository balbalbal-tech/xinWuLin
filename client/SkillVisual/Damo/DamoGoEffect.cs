using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;
using NVector = System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Damo;

/// <summary>Original Damo Go tiaodai/tiaodai2/hexin1/hexin2 only (4/6). Frozen actual195 target position,
/// world-identity root. No caster/target attachment and no fallback geometry.</summary>
public partial class DamoGoEffect : Node3D
{
    private readonly DamoGoTimeline _timeline = new();
    private DamoGoSourceData? _data;
    private readonly List<MeshInstance3D> _particles = new(3);
    private ArrayMesh? _mesh;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private ImageTexture? _texture;
    private bool _initialized, _exited;
    public double Age => _timeline.Age;
    public bool Finished { get; private set; }
    public int VisibleParticleCount => _particles.Count(p => Valid(p) && p.Visible) +
        _hexinParticles.Count(p => Valid(p) && p.Visible);
    internal IReadOnlyList<MeshInstance3D> ParticlesForInspection => _particles.AsReadOnly();
    internal ShaderMaterial? MaterialForInspection => _material;
    public void Initialize(DamoGoSourceData data, long owner, NVector unityTargetPosition)
    {
        if (_initialized || _exited || Finished || !Valid(this)) throw new InvalidOperationException("damo_go_initialize_once");
        _initialized = true; _data = data;
        try
        {
            if (!_timeline.Begin(owner, unityTargetPosition)) throw new InvalidDataException("damo_go_source_target_position");
            TopLevel = true; GlobalTransform = new(Basis.Identity, V(_timeline.CapturedPosition));
            _mesh = CreateMesh(data.Vertices, data.Normals, data.Uvs, data.Indices);
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DamoGoSourceData.Root + DamoGoSourceData.Texture, default, 1_500_000);
            using var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GenerateMipmaps() != Error.Ok)
                throw new InvalidDataException("damo_go_original_texture_decode");
            _texture = ImageTexture.CreateFromImage(image); _shader = new Shader { Code = ShaderCode };
            _material = new ShaderMaterial { Shader = _shader }; _material.SetShaderParameter("original_texture", _texture);
            // Exact Unlit/Transparent consumes UV and uniform _Color only. Particle
            // startColor and ColorModule are NOT multiplied into this source shader.
            for (int i = 0; i < 2; i++)
            {
                var particle = new MeshInstance3D { Name = "DamoOriginalTiaodai_" + i, Mesh = _mesh, MaterialOverride = _material,
                    TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                AddChild(particle); _particles.Add(particle);
                // SpellEffect.OnSfxLoadFinish overrides prefab layer0/order1 to modle/0.
                SourceRenderOrder.Track(particle, 8, 0, 3000, -GlobalPosition.Z, boundsCenter: true);
            }
            AddOriginalTiaodai2(data);
            AddOriginalHexin();
            Apply();
        }
        catch { Finish(); throw; }
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || Finished || !_initialized || owner != _timeline.Owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        if (!Valid(this) || _particles.Concat(_hexinParticles).Any(p => !Valid(p) || p.GetParent() != this)) { Finish(); return false; }
        if (!_timeline.Advance(owner, delta)) return false;
        if (!_timeline.Active) { Finish(); return true; }
        Apply(); return true;
    }
    private void Apply()
    {
        // Root and particles are world-space. Neither actor movement nor facing can
        // relocate a prior burst. Velocity is authored local-space, transformed once.
        GlobalTransform = new(Basis.Identity, V(_timeline.CapturedPosition));
        foreach (var particle in _particles)
        {
            particle.Visible = _timeline.ParticleVisible;
            if (particle.Visible) particle.GlobalTransform = new(new Basis(Q(_data!.ParticleRotation(Age))) *
                Basis.Identity.Scaled(V(_data.StartSize)), V(_data.ParticlePosition(_timeline.CapturedPosition, Age)));
        }
        ApplyOriginalHexin();
    }
    public bool Retire(long owner)
    {
        if (_exited || Finished || owner != _timeline.Owner) return false;
        Finish(); return true;
    }
    private void Finish()
    {
        Finished = true; _timeline.Exit(); Release();
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
    }
    private void Release()
    {
        foreach (var particle in _particles)
            if (GodotObject.IsInstanceValid(particle)) { particle.Visible = false; SourceRenderOrder.Forget(particle); particle.Mesh = null; particle.MaterialOverride = null; }
        _particles.Clear(); ReleaseTiaodai2(); ReleaseHexin(); _material?.Dispose(); _material = null; _shader?.Dispose(); _shader = null;
        _mesh?.Dispose(); _mesh = null; _texture?.Dispose(); _texture = null; _data = null;
    }
    public override void _ExitTree() { _exited = true; Finished = true; _timeline.Exit(); Release(); }
}
