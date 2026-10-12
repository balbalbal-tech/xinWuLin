using Godot;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Weituo;

// Original seven live mesh layers on the existing defender's raw $hit/0.
// Uses the unchanged source clock/shape policy, never creates a target or interprets HP.
public partial class WeituoMeshImpact : Node3D
{
    private sealed record Particle(int Layer, Node3D Emitter, MeshInstance3D Node, ShaderMaterial Material);
    private readonly WeituoHitTimeline _timeline = new();
    private readonly List<Particle> _particles = new();
    private readonly Dictionary<string, ArrayMesh> _meshes = new();
    private readonly Dictionary<string, ImageTexture> _textures = new();
    private readonly List<ShaderMaterial> _materials = new();
    private readonly List<(Node Node, Node? Parent)> _anchors = new();
    private WeituoHitSourceData? _data;
    private ActorView? _target;
    private Node3D? _socket;
    private Node? _targetParent;
    private Shader? _shader;
    private long _owner;
    private bool _initialized, _initializing, _exited;
    public double Age => _timeline.Age;
    public bool Finished { get; private set; }
    public int AllocatedParticleCount => _particles.Count;
    public int VisibleCount => _particles.Count(p => Valid(p.Node) && p.Node.Visible);
    public string Diagnostic { get; private set; } = "not_initialized";
    internal Node3D? SocketForInspection => _socket;
    internal IReadOnlyList<WeituoHitTimeline.Sample> Samples => _timeline.Samples;
    internal IEnumerable<(int Layer, MeshInstance3D Node, ShaderMaterial Material)> DisplaysForInspection =>
        _particles.Select(p => (p.Layer, p.Node, p.Material));
    public void Initialize(WeituoHitSourceData data, ActorView target, long owner, uint presentationSeed)
    {
        if (_initialized || _exited || Finished || owner <= 0 || !Valid(this)) throw new InvalidOperationException("weituo_hit_initialize_once");
        _initialized = true; _owner = owner; _data = data; _target = target; _targetParent = target.GetParent();
        try
        {
            if (!Valid(target) || !WeituoImpactTargets.Supports(target.ModelPath)) throw new InvalidDataException("weituo_hit_target_scope_unbound");
            _socket = target.ResolveSourceSocket(WeituoHitSourceData.HitSocket) ?? throw new InvalidDataException("weituo_original_hit0_missing");
            WeituoImpactTargets.Validate(target, _socket); WeituoImpactTargets.VerifyLoaded(target, _socket);
            _initializing = true;
            // HealthComponent's literal '|0' resets this exact child and effect world rotation.
            // Translation is the source socket itself, with no body/foot compensation.
            _socket.GlobalBasis = Basis.Identity;
            Reparent(_socket, false); Transform = Transform3D.Identity; GlobalBasis = Basis.Identity;
            _initializing = false;
            for (Node? n = _socket; n is not null && n != target; n = n.GetParent()) _anchors.Add((n, n.GetParent()));
            _shader = new Shader { Code = ShaderCode };
            foreach (var mesh in data.Meshes) _meshes.Add(mesh.Guid, CreateMesh(mesh.Vertices, mesh.Normals, mesh.Uvs, mesh.Indices));
            foreach (var texture in data.Textures)
                _textures.Add(texture.Guid, LoadTexture(texture.Name));
            for (int i = 0; i < data.Layers.Count; i++)
            {
                var layer = data.Layers[i]; if (layer.Clock.Capacity == 0) continue;
                var emitter = new Node3D { Name = "WeituoOriginalHitEmitter_" + layer.Id,
                    Transform = new(new Basis(Q(layer.Rotation)) * Basis.Identity.Scaled(V(layer.Scale)), V(layer.Position)) }; AddChild(emitter);
                var source = data.Materials.Single(m => m.Guid == layer.MaterialGuid);
                var material = new ShaderMaterial { Shader = _shader }; _materials.Add(material);
                material.SetShaderParameter("original_texture", _textures[source.TextureGuid]);
                material.SetShaderParameter("original_texture_st", new Vector4(source.UvScale.X, source.UvScale.Y, source.UvOffset.X, source.UvOffset.Y));
                material.SetShaderParameter("original_tint", new Color(source.Tint.X, source.Tint.Y, source.Tint.Z, source.Tint.W));
                var particle = new MeshInstance3D { Name = "WeituoOriginalHitParticle_" + i, Mesh = _meshes[layer.MeshGuid],
                    MaterialOverride = material, TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                emitter.AddChild(particle); _particles.Add(new(i, emitter, particle, material));
                // Exact profile RawRenderer order: layers1..3 = 8, layers4..7 = 1, all layer0.
                // Slot1 is the disabled TrailModule material, never a second particle pass.
                SourceRenderOrder.Track(particle, 0, i <= 3 ? 8 : 1, 3000, -emitter.GlobalPosition.Z, boundsCenter: true);
            }
            if (_particles.Count != 7 || !_timeline.Begin(owner, data.Layers.Select(l => l.Clock), presentationSeed))
                throw new InvalidDataException("weituo_original_seven_layers_or_clock");
            Apply(); Diagnostic = "original_hit0_seven_layers;" + WeituoHitTimeline.RandomPolicy + ";NEW_ZXY_mips";
        }
        catch { _initializing = false; Retire(owner); throw; }
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || Finished || !_initialized || owner != _owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        try
        {
            // Dead is deliberately not an invalid target: the confirmed effect can finish
            // its original1.5s lifetime after this receipt's terminal death pose starts.
            if (!Valid(_target) || !Valid(_socket) || _target!.GetParent() != _targetParent) throw new InvalidDataException("weituo_hit_target_retired");
            WeituoImpactTargets.Validate(_target, _socket!);
            if (!Valid(this) || GetParent() != _socket || Position != Vector3.Zero || !GlobalTransform.IsFinite() ||
                !GlobalBasis.IsEqualApprox(Basis.Identity) || _anchors.Any(a => !Valid(a.Node) || a.Node.GetParent() != a.Parent) ||
                _particles.Any(p => !Valid(p.Emitter) || !Valid(p.Node) || p.Emitter.GetParent() != this || p.Node.GetParent() != p.Emitter))
                throw new InvalidDataException("weituo_hit_owned_context_retired");
            if (!_timeline.Advance(owner, delta)) return false;
            if (!_timeline.Active) { Retire(owner); return true; }
            Apply(); return true;
        }
        catch (InvalidDataException error) { Diagnostic = "retired:" + error.Message; Retire(owner); return false; }
    }
    private void Apply()
    {
        foreach (var particle in _particles)
        {
            var sample = _timeline.Samples[particle.Layer]; particle.Node.Visible = sample.Visible; if (!sample.Visible) continue;
            var layer = _data!.Layers[particle.Layer]; float size = (float)layer.Size!.Sample(sample.ParticleAge / layer.Clock.Lifetime);
            var orientation = Q(WeituoHitSourceData.ReflectQ(WeituoHitSourceData.EulerZxy(sample.RotationRadians)));
            var shape = new Basis(Q(layer.ShapeRotation)) * (V(WeituoHitSourceData.Reflect(sample.ShapePosition)) * V(layer.ShapeScale)) + V(layer.ShapePosition);
            particle.Node.GlobalTransform = new(particle.Emitter.GlobalBasis.Orthonormalized() * new Basis(orientation) *
                Basis.Identity.Scaled(V(layer.Scale * layer.StartSize) * size), particle.Emitter.ToGlobal(shape));
        }
    }
    public bool Retire(long owner)
    {
        if (_exited || Finished || owner != _owner) return false;
        Finished = true; _timeline.Exit(); Release();
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree(); return true;
    }
    private void Release()
    {
        foreach (var p in _particles) if (GodotObject.IsInstanceValid(p.Node))
        { p.Node.Visible = false; SourceRenderOrder.Forget(p.Node); p.Node.Mesh = null; p.Node.MaterialOverride = null; }
        _particles.Clear(); foreach (var material in _materials) material.Dispose(); _materials.Clear();
        foreach (var mesh in _meshes.Values) mesh.Dispose(); _meshes.Clear();
        foreach (var texture in _textures.Values) texture.Dispose(); _textures.Clear();
        _shader?.Dispose(); _shader = null; _data = null; _anchors.Clear();
    }
    public override void _ExitTree()
    {
        if (_initializing) return;
        _exited = true; Finished = true; _timeline.Exit(); Release(); _target = null; _socket = null;
        if (!IsQueuedForDeletion()) QueueFree();
    }
}
