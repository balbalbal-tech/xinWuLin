using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Indra;

/// <summary>Original 4/6 Ready systems. Same existing1011 model origin, no new actor,
/// authority, animation lease or damage timer. Eight exact source mesh instances.</summary>
public partial class IndraReadyEffect : Node3D
{
    private readonly IndraReadyTimeline _timeline = new();
    private readonly List<MeshInstance3D> _particles = new(8);
    private ActorView? _caster;
    private Node3D? _origin;
    private Node? _casterParent, _originParent;
    private ArrayMesh? _mesh;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private ImageTexture? _texture;
    private long _owner;
    private bool _initialized, _exited;
    private Action? _ownerExit;
    public bool Finished { get; private set; }
    public double Age => _timeline.Age;
    public int VisibleParticleCount => _particles.Count(p => Valid(p) && p.Visible);
    public string Diagnostic { get; private set; } = "waiting_for_admitted193";
    internal IReadOnlyList<MeshInstance3D> ParticlesForInspection => _particles.AsReadOnly();
    internal ShaderMaterial? MaterialForInspection => _material;
    internal IndraReadyTimeline TimelineForInspection => _timeline;
    public void Initialize(ActorView caster, IndraReadySourceData data, long owner, uint presentationSeed)
    {
        if (_initialized || _exited || Finished || !Valid(this) || owner <= 0)
            throw new InvalidOperationException("indra_ready_initialize_once");
        _initialized = true; _caster = caster; _owner = owner;
        // This existing accessor validates the exact1011 native rig and model.
        // It identifies the common source model origin, not a skill-specific bone.
        _origin = caster.ResolveWeituoReadyRoot();
        _casterParent = caster.GetParent(); _originParent = _origin?.GetParent();
        try
        {
            ValidateOwner();
            if (!_timeline.Begin(owner, data, presentationSeed)) throw new InvalidDataException("indra_ready_owner");
            TopLevel = true; GlobalTransform = new(Basis.Identity, _origin!.GlobalPosition);
            _mesh = CreateMesh(data.Vertices, data.Normals, data.Uvs, data.Indices);
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                IndraReadySourceData.Root + IndraReadySourceData.Texture, default, 32_768);
            if (!IndraReadySourceData.ValidateTexture(bytes)) throw new InvalidDataException("indra_ready_texture_hash");
            using var source = new Image();
            if (source.LoadPngFromBuffer(bytes) != Error.Ok || source.GenerateMipmaps() != Error.Ok)
                throw new InvalidDataException("indra_ready_texture_decode");
            _texture = ImageTexture.CreateFromImage(source);
            _shader = new Shader { Code = ShaderCode };
            _material = new ShaderMaterial { Shader = _shader };
            _material.SetShaderParameter("original_texture", _texture);
            // Exact original Unlit/Transparent ignores particle startColor and
            // ColorModule. White shader default, UV-ST(1,1,0,0), no invented fade.
            for (int i = 0; i < 8; i++)
            {
                var particle = new MeshInstance3D
                {
                    Name = "IndraOriginal_guangdai" + (i / 2 + 1) + "_" + (i % 2),
                    Mesh = _mesh, MaterialOverride = _material,
                    TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
                };
                AddChild(particle); _particles.Add(particle);
                // Original OnSfxLoadFinish assigns modle/0, overriding prefab0/8.
                SourceRenderOrder.Track(particle, 8, 0, 3000, -GlobalPosition.Z, boundsCenter: true);
            }
            _ownerExit = () => Retire(_owner);
            caster.TreeExiting += _ownerExit; _origin.TreeExiting += _ownerExit;
            Apply(); Diagnostic = "original_ready_guangdai4_of6_mesh15v_24i_8particles_NEW_seed_integrator_mips";
        }
        catch { Retire(owner); throw; }
    }
    private void ValidateOwner()
    {
        if (!Valid(_caster) || !Valid(_origin) || _caster!.Dead ||
            !ReferenceEquals(_caster.GetParent(), _casterParent) || !ReferenceEquals(_origin!.GetParent(), _originParent) ||
            !ReferenceEquals(_caster.ResolveWeituoReadyRoot(), _origin) || !_caster.IsAncestorOf(_origin) ||
            !_caster.GlobalTransform.IsFinite() || !_origin.GlobalTransform.IsFinite() ||
            _caster.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f || _origin.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f)
            throw new InvalidDataException("indra_ready_origin_retired");
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || Finished || !_initialized || owner != _owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        try
        {
            ValidateOwner();
            if (!Valid(this) || _particles.Count != 8 || _particles.Any(p => !Valid(p) || p.GetParent() != this))
                throw new InvalidDataException("indra_ready_owned_nodes_retired");
            if (!_timeline.Advance(owner, delta)) return false;
            if (!_timeline.Active) { Retire(owner); return true; }
            Apply(); return true;
        }
        catch (InvalidDataException e) { Diagnostic = "retired:" + e.Message; Retire(owner); return false; }
    }
    private void Apply()
    {
        // Source self/follow with default NoRotation: root follows the original
        // model position but never caster facing. Local particle simulation0 is
        // not confused with ForceModule.inWorldSpace1.
        GlobalTransform = new(Basis.Identity, _origin!.GlobalPosition);
        for (int i = 0; i < 8; i++)
        {
            var sample = _timeline.Samples[i]; var particle = _particles[i];
            particle.Visible = sample.Visible;
            if (sample.Visible) particle.GlobalTransform = new(new Basis(Q(sample.Rotation)) * Basis.Identity.Scaled(V(sample.Size)),
                GlobalPosition + V(sample.Position));
        }
    }
    public bool Retire(long owner)
    {
        if (_exited || Finished || owner != _owner) return false;
        Finished = true; _timeline.Exit(); Release();
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
        return true;
    }
    private void Release()
    {
        if (_ownerExit is { } exit)
        {
            if (GodotObject.IsInstanceValid(_caster)) _caster!.TreeExiting -= exit;
            if (GodotObject.IsInstanceValid(_origin)) _origin!.TreeExiting -= exit;
        }
        _ownerExit = null;
        foreach (var particle in _particles)
            if (GodotObject.IsInstanceValid(particle))
            { particle.Visible = false; SourceRenderOrder.Forget(particle); particle.Mesh = null; particle.MaterialOverride = null; }
        _particles.Clear();
        _material?.Dispose(); _material = null; _shader?.Dispose(); _shader = null;
        _mesh?.Dispose(); _mesh = null; _texture?.Dispose(); _texture = null;
        _caster = null; _origin = null; _casterParent = null; _originParent = null;
    }
    public override void _ExitTree() { _exited = true; Finished = true; _timeline.Exit(); Release(); }
}
