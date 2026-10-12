using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Weituo;

// The original self/follow Ready effect, attached to the existing actor's model origin.
// ParserCache default noRotation=true: world identity root, never the caster's facing.
public partial class WeituoReadyEffect : Node3D
{
    private readonly WeituoReadyTimeline _timeline = new();
    private WeituoSourceData? _data;
    private ActorView? _caster;
    private Node3D? _root, _emitter;
    private Node? _casterParent, _rootParent;
    private MeshInstance3D? _particle;
    private ArrayMesh? _mesh;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private ImageTexture? _texture;
    private long _owner;
    private bool _initialized, _exited;
    public double Age => _timeline.Age;
    public bool Finished { get; private set; }
    public bool ParticleVisible => Valid(_particle) && _particle!.Visible;
    public string Diagnostic { get; private set; } = "not_initialized";
    internal MeshInstance3D? ParticleForInspection => _particle;
    internal Node3D? EmitterForInspection => _emitter;
    internal ShaderMaterial? MaterialForInspection => _material;
    public void Initialize(ActorView caster, WeituoSourceData data, long owner)
    {
        if (_initialized || _exited || Finished || !Valid(this) || owner <= 0) throw new InvalidOperationException("weituo_ready_initialize_once");
        _initialized = true; _caster = caster; _data = data; _owner = owner;
        _root = caster.ResolveWeituoReadyRoot(); _casterParent = caster.GetParent(); _rootParent = _root?.GetParent();
        try
        {
            ValidateOwner();
            if (!_timeline.Begin(owner)) throw new InvalidOperationException("weituo_ready_owner");
            TopLevel = true;
            _emitter = new Node3D { Name = "WeituoOriginalEmitter1129352648806390",
                Transform = new(new Basis(Q(data.EmitterRotation)), V(data.EmitterPosition)) }; AddChild(_emitter);
            _mesh = CreateMesh(data.Vertices, data.Normals, data.Uvs, data.Indices);
            _texture = LoadTexture("韦陀拳B.png");
            _shader = new Shader { Code = ShaderCode }; _material = new ShaderMaterial { Shader = _shader };
            _material.SetShaderParameter("original_texture", _texture);
            _particle = new MeshInstance3D { Name = "WeituoOriginalReadyMesh131", Mesh = _mesh, MaterialOverride = _material,
                TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off }; _emitter.AddChild(_particle);
            // Recovered prefab renderer layer0/order1; sorting is the existing port compositor.
            SourceRenderOrder.Track(_particle, 0, 1, 3000, -_root!.GlobalPosition.Z, boundsCenter: true);
            Apply(); Diagnostic = "original_ready_self_follow_NEW_mips";
        }
        catch { Retire(owner); throw; }
    }
    private void ValidateOwner()
    {
        if (!Valid(_caster) || !Valid(_root) || _caster!.GetParent() != _casterParent || _root!.GetParent() != _rootParent ||
            !ReferenceEquals(_caster.ResolveWeituoReadyRoot(), _root) || !_caster.IsAncestorOf(_root) ||
            !_caster.GlobalTransform.IsFinite() || !_root.GlobalTransform.IsFinite() ||
            _caster.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f || _root.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f)
            throw new InvalidDataException("weituo_ready_actor_origin_retired");
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || Finished || !_initialized || owner != _owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        try
        {
            ValidateOwner();
            if (!Valid(this) || !Valid(_emitter) || !Valid(_particle) || _emitter!.GetParent() != this || _particle!.GetParent() != _emitter)
                throw new InvalidDataException("weituo_ready_owned_nodes_retired");
            if (!_timeline.Advance(owner, delta)) return false;
            if (!_timeline.Active) { Retire(owner); return true; }
            Apply(); return true;
        }
        catch (InvalidDataException error) { Diagnostic = "retired:" + error.Message; Retire(owner); return false; }
    }
    private void Apply()
    {
        GlobalTransform = new(Basis.Identity, _root!.GlobalPosition);
        _particle!.Visible = _timeline.ParticleVisible;
        if (!_particle.Visible) return;
        float size = (float)_data!.SizeCurve.Sample(Age / WeituoSourceData.ParticleLifetime);
        var roll = new Basis(Vector3.Back, (float)_timeline.RotationRadians);
        _particle.GlobalTransform = new(_emitter!.GlobalBasis.Orthonormalized() * roll * Basis.Identity.Scaled(V(_data.StartSize) * size), _emitter.GlobalPosition);
    }
    public bool Retire(long owner)
    {
        if (_exited || Finished || owner != _owner) return false;
        Finished = true; _timeline.Exit(); Release();
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree(); return true;
    }
    private void Release()
    {
        if (GodotObject.IsInstanceValid(_particle)) { _particle!.Visible = false; SourceRenderOrder.Forget(_particle); _particle.Mesh = null; _particle.MaterialOverride = null; }
        _particle = null; _emitter = null;
        _material?.Dispose(); _material = null; _shader?.Dispose(); _shader = null;
        _mesh?.Dispose(); _mesh = null; _texture?.Dispose(); _texture = null; _data = null;
    }
    public override void _ExitTree()
    {
        _exited = true; Finished = true; _timeline.Exit(); Release(); _caster = null; _root = null;
        if (!IsQueuedForDeletion()) QueueFree();
    }
}
