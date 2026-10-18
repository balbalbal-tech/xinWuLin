using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Original sfx_sl_skr3003_hit: four local mesh bursts and one zero-capacity
/// continuous emitter. Original shader ignores particle color. No billboard or substitute geometry.</summary>
public partial class LuohanMeshImpact : Node3D
{
    public sealed record Sample(string Layer, int Particle, bool Visible, int SheetFrame, double Size,
        double RotationRadians, Vector3 Position, Vector3 Scale);
    private sealed record Particle(LuohanSourceData.Layer Layer, int Index, Node3D Emitter, MeshInstance3D Mesh, ShaderMaterial Material);
    private readonly List<Particle> _particles = new();
    private Node3D? _socket;
    private ActorView? _placementTarget;
    private ArrayMesh? _mesh;
    private ImageTexture? _texture;
    private Shader? _shader;
    private bool _initialized;
    public double Age { get; private set; }
    public bool Finished { get; private set; }
    public int VisibleCount => _particles.Count(p => p.Mesh.Visible);
    public int AllocatedParticleCount => _particles.Count;
    public int ZeroCapacityEmitterCount { get; private set; }
    public bool AutomaticAdvance { get; set; } = true;
    public LuohanImpactPlacement Placement { get; init; } = LuohanImpactPlacement.Raw;
    public string PlacementDiagnostic { get; private set; } = "not_initialized";
    public void Initialize(LuohanSourceData data, ActorView target, bool applyWorldOrderCompatibility = false)
    {
        if (_initialized || !IsInsideTree()) throw new InvalidOperationException("luohan_impact_initialize_once_in_tree");
        _socket = target.ResolveSourceSocket(LuohanSourceData.HitSocket) ?? throw new InvalidDataException("luohan_original_hit_socket_missing");
        Placement.ValidateTarget(target, _socket);
        if (Placement.Id == LuohanImpactPlacement.HumanoidId) HumanoidImpactTargets.VerifyLoaded(target, _socket);
        _placementTarget = target;
        // Source HealthComponent resets this exact child and the instantiated effect to world identity.
        _socket.GlobalBasis = Basis.Identity.Scaled(_socket.GlobalBasis.Scale);
        Reparent(_socket, false); Transform = Transform3D.Identity;
        GlobalBasis = Basis.Identity.Scaled(GlobalBasis.Scale);
        // NEW model-specific fixed translation in the world-aligned, unit-scale root space.
        // Only this root moves. Every original child position and authored curve is retained.
        Position = Placement.Offset;
        PlacementDiagnostic = Placement.Id;
        _initialized = true;
        _mesh = data.CreateMesh(); _texture = LuohanSourceData.LoadTexture();
        _shader = new Shader { Code = """
            shader_type spatial;
            render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
            uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
            uniform vec2 sheet_cell=vec2(0.0,2.0);
            void fragment() {
                vec2 uv=(UV+sheet_cell)/vec2(4.0,3.0);
                vec2 atlas_uv=vec2(uv.x,1.0-uv.y);
                // Original Unity Bilinear + mipmaps: interpolate within the nearest mip only.
                // Isolated explicit LOD keeps the rest of the project's sampler policy unchanged.
                // NEW Compatibility fallback: isotropic derivative footprint, not Unity's native LOD calculation.
                vec2 texel_uv=atlas_uv*vec2(textureSize(original_texture,0));
                vec2 dx=dFdx(texel_uv),dy=dFdy(texel_uv);
                float lambda=0.5*log2(max(max(dot(dx,dx),dot(dy,dy)),0.00000001));
                float max_lod=floor(log2(float(max(textureSize(original_texture,0).x,textureSize(original_texture,0).y))));
                float source_lod=clamp(floor(lambda+0.5),0.0,max_lod);
                vec4 c=textureLod(original_texture,atlas_uv,source_lod);
                ALBEDO=c.rgb;
                ALPHA=c.a;
            }
            """ };
        foreach (var layer in data.Layers)
        {
            if (layer.Capacity == 0) { ZeroCapacityEmitterCount++; continue; }
            var emitter = new Node3D { Name = "OriginalEmitter_" + layer.Id,
                Transform = new Transform3D(new Basis(layer.Rotation) * Basis.Identity.Scaled(layer.Scale), layer.Position) };
            AddChild(emitter);
            for (int i = 0; i < Math.Min(layer.Count, layer.Capacity); i++)
            {
                var material = new ShaderMaterial { Shader = _shader };
                material.SetShaderParameter("original_texture", _texture);
                var mesh = new MeshInstance3D { Name = "OriginalMeshParticle_" + i, Mesh = _mesh, MaterialOverride = material,
                    CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, TopLevel = true };
                emitter.AddChild(mesh);
                // Original EffectInstance.RestOrder sets sortingLayerName="modle", order32767.
                // NEW: invoke those recovered values for the reconstructed world compositor.
                // The recovered Addressable hurt path does not establish that original call.
                SourceRenderOrder.Track(mesh, applyWorldOrderCompatibility ? 8 : 0,
                    applyWorldOrderCompatibility ? 32767 : 2, 3000, -emitter.GlobalPosition.Z, boundsCenter: true);
                _particles.Add(new Particle(layer, i, emitter, mesh, material));
            }
        }
        UpdateParticles();
    }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        if (Finished || !_initialized) return;
        if (_socket is null || !GodotObject.IsInstanceValid(_socket) || !_socket.IsInsideTree()) { Stop(); return; }
        if (Placement.Id != LuohanImpactPlacement.RawId)
        {
            try { Placement.ValidateTarget(_placementTarget!, _socket); }
            catch (InvalidDataException error) { PlacementDiagnostic = "retired:" + error.Message; Stop(); return; }
        }
        // Original HealthComponent sets world identity once at attachment. The
        // local effect then follows its exact hit socket, including legal turns.
        // Keep the owned local pose and positive, orthonormal unit world basis;
        // inherited scaling, reflection and shear remain unsupported.
        if (Placement.Id == LuohanImpactPlacement.HumanoidId &&
            (GetParent() != _socket || Position != Vector3.Zero || !Transform.Basis.IsEqualApprox(Basis.Identity) ||
             !GlobalTransform.IsFinite() || GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f ||
             Math.Abs(GlobalBasis.Determinant() - 1) > .0001f || !GlobalBasis.IsEqualApprox(GlobalBasis.Orthonormalized())))
        { PlacementDiagnostic = "retired:luohan_humanoid_root_changed"; Stop(); return; }
        Age += delta;
        // Pinned original jian2Code GoLifeTime invokes callback then destroys at this timer.
        // Godot QueueFree replaces original Addressables pooling; duration remains source1.5s.
        if (Age >= LuohanSourceData.EffectDuration) { Stop(); return; }
        UpdateParticles();
    }
    private void UpdateParticles()
    {
        foreach (var p in _particles)
        {
            double age = Age - p.Layer.Delay;
            p.Mesh.Visible = age >= -1e-10 && age < p.Layer.Lifetime - 1e-10;
            if (!p.Mesh.Visible) continue;
            double time = Math.Clamp(age / p.Layer.Lifetime, 0, 1);
            float size = (float)(p.Layer.StartSize * p.Layer.Size!.Sample(time));
            float rotation = (float)(p.Layer.Lifetime * p.Layer.AngularVelocity!.Integral(time));
            // Local simulation and Local scaling: follows emitter pose, keeps its own local scale.
            // Reflection of Unity Z keeps rotations around that reflected local Z axis positive here.
            var basis = p.Emitter.GlobalBasis.Orthonormalized() * new Basis(Vector3.Back, rotation)
                * Basis.Identity.Scaled(p.Layer.Scale * size);
            p.Mesh.GlobalTransform = new Transform3D(basis, p.Emitter.GlobalPosition);
            int frame = Math.Clamp((int)Math.Floor(p.Layer.Frame!.Sample(time) * 12), 0, 11);
            p.Material.SetShaderParameter("sheet_cell", new Vector2(frame % 4, 2 - frame / 4));
        }
    }
    public Sample[] Samples() => _particles.Select(p =>
    {
        double t = Math.Clamp((Age - p.Layer.Delay) / p.Layer.Lifetime, 0, 1);
        return new Sample(p.Layer.Id, p.Index, p.Mesh.Visible, Math.Clamp((int)Math.Floor(p.Layer.Frame!.Sample(t) * 12), 0, 11),
            p.Layer.StartSize * p.Layer.Size!.Sample(t), p.Layer.Lifetime * p.Layer.AngularVelocity!.Integral(t), p.Mesh.GlobalPosition, p.Mesh.GlobalBasis.Scale);
    }).ToArray();
    public void Stop()
    {
        if (Finished) return; Finished = true;
        foreach (var p in _particles) { p.Mesh.Visible = false; SourceRenderOrder.Forget(p.Mesh); }
        QueueFree();
    }
    public override void _ExitTree()
    {
        if (!_initialized) return; // Initialize reparents the still-empty node onto the original socket.
        Finished = true; Visible = false;
        foreach (var p in _particles) { if (GodotObject.IsInstanceValid(p.Mesh)) SourceRenderOrder.Forget(p.Mesh); p.Material.Dispose(); }
        _particles.Clear(); _mesh?.Dispose(); _texture?.Dispose(); _shader?.Dispose();
        _mesh = null; _texture = null; _shader = null;
        if (!IsQueuedForDeletion()) QueueFree(); // Detached/re-added targets must not resurrect a retired impact.
    }
}
