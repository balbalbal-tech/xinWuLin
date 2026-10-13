using Godot;
using Jianxia2.Client.World;
using NVector3 = System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

/// <summary>Original sfx_sl_ty_dg ready trail. Advance after the original animation
/// has updated the actor's real $youshou attachment. This node never supplies a cast.</summary>
public partial class ZhanmoWeaponTrail : Node3D
{
    public const double LifetimeSeconds = 1.0; // GS24 sfxReady duration=1000ms, not prefab default 1.5s.
    public const string TexturePath = "res://assets/skill_visual/zhanmo/dg_03_0.png";
    private readonly ZhanmoTrailGeometry _geometry = new();
    private ActorView? _caster;
    private Node3D? _socket;
    private ArrayMesh? _mesh;
    private MeshInstance3D? _instance;
    private ImageTexture? _texture;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private bool _initialized, _subscribed;
    public bool Finished { get; private set; }
    public double Age { get; private set; }
    public int DurationMilliseconds { get; private set; } = 1000;
    public float ReadyScale { get; private set; } = .8f;
    public int VertexCount => _initialized ? ZhanmoTrailGeometry.VertexCount : 0;
    public int IndexCount => _initialized ? ZhanmoTrailGeometry.IndexCount : 0;
    public string Diagnostic { get; private set; } = "not_initialized";
    public Vector3 StartWorld { get; private set; }
    public Vector3 EndWorld { get; private set; }
    public ZhanmoTrailGeometry.State Snapshot() => _geometry.Snapshot();

    public void Initialize(ActorView caster, int durationMilliseconds = 1000, float readyScale = .8f)
    {
        if (_initialized || Finished || !IsInsideTree()) throw new InvalidOperationException("zhanmo_trail_initialize_once_in_tree");
        if (durationMilliseconds is < 1 or > 60_000) throw new ArgumentOutOfRangeException(nameof(durationMilliseconds));
        if (!float.IsFinite(readyScale) || readyScale <= 0 || readyScale > 100) throw new ArgumentOutOfRangeException(nameof(readyScale));
        DurationMilliseconds = durationMilliseconds; ReadyScale = readyScale;
        _caster = caster;
        _socket = caster.ResolveZhanmoReadySocket();
        if (!ValidOwner()) throw new InvalidDataException("zhanmo_trail_original_socket");
        // Xft draws world-space vertices with identity mesh transform. Moving the caster
        // must not move older samples. Parentage is only lifetime ownership here.
        TopLevel = true; GlobalTransform = Transform3D.Identity;
        try
        {
            SampleEndpoints(); _geometry.Activate(ToNumerics(StartWorld), ToNumerics(EndWorld));
            using var image = new Image();
            var bytes = Godot.FileAccess.GetFileAsBytes(TexturePath);
            if (bytes.Length == 0 || image.LoadPngFromBuffer(bytes) != Error.Ok) throw new InvalidDataException("zhanmo_trail_original_texture");
            image.GenerateMipmaps(); _texture = ImageTexture.CreateFromImage(image);
            _shader = new Shader { Code = """
                shader_type spatial;
                render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
                uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
                void fragment() {
                    vec2 uv=vec2(UV.x,1.0-UV.y);
                    // Original importer: Bilinear + mipmaps. Explicit nearest mip selection
                    // is the existing port's isotropic-derivative compatibility calculation.
                    vec2 texel_uv=uv*vec2(textureSize(original_texture,0));
                    vec2 dx=dFdx(texel_uv),dy=dFdy(texel_uv);
                    float lod=0.5*log2(max(max(dot(dx,dx),dot(dy,dy)),0.00000001));
                    float last=floor(log2(float(max(textureSize(original_texture,0).x,textureSize(original_texture,0).y))));
                    vec4 color=textureLod(original_texture,uv,clamp(floor(lod+0.5),0.0,last));
                    // Recovered Unlit/Transparent samples _MainTex * white _Color.
                    // It has no COLOR input; prefab MyColor is nevertheless preserved in mesh data.
                    ALBEDO=color.rgb; ALPHA=color.a;
                }
                """ };
            _material = new ShaderMaterial { Shader = _shader }; _material.SetShaderParameter("original_texture", _texture);
            _mesh = new ArrayMesh();
            _instance = new MeshInstance3D { Name = "OriginalXftWeaponTrail", Mesh = _mesh, MaterialOverride = _material,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(_instance); _initialized = true;
            _caster.TreeExiting += OwnerExit; _socket!.TreeExiting += OwnerExit; _subscribed = true;
            RebuildMesh(); Diagnostic = DurationMilliseconds == 1000 ? "original_xft_ready_youshou_1s" :
                "original_xft_ready_youshou_" + DurationMilliseconds + "ms";
        }
        catch { Retire(); throw; }
    }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0 || delta > float.MaxValue) throw new ArgumentOutOfRangeException(nameof(delta));
        if (!_initialized || Finished) return;
        if (!ValidOwner()) { Diagnostic = "original_socket_retired"; Retire(); return; }
        Age += delta;
        if (Age >= DurationMilliseconds / 1000.0) { Diagnostic = "original_ready_duration_complete"; Retire(); return; }
        SampleEndpoints(); _geometry.Advance((float)delta, ToNumerics(StartWorld), ToNumerics(EndWorld)); RebuildMesh();
    }
    public void Retire()
    {
        if (Finished) return;
        Finished = true; _geometry.Deactivate();
        if (_subscribed)
        {
            if (GodotObject.IsInstanceValid(_caster)) _caster!.TreeExiting -= OwnerExit;
            if (GodotObject.IsInstanceValid(_socket)) _socket!.TreeExiting -= OwnerExit;
            _subscribed = false;
        }
        if (GodotObject.IsInstanceValid(_instance)) { _instance!.Visible = false; _instance.Mesh = null; _instance.MaterialOverride = null; _instance.QueueFree(); }
        _instance = null;
        _mesh?.Dispose(); _mesh = null; _material?.Dispose(); _material = null; _shader?.Dispose(); _shader = null; _texture?.Dispose(); _texture = null;
    }
    public override void _ExitTree() => Retire();
    private void OwnerExit() { Diagnostic = "owner_tree_exiting"; Retire(); }
    private bool ValidOwner() => GodotObject.IsInstanceValid(_caster) && _caster!.IsInsideTree() && !_caster.IsQueuedForDeletion()
        && GodotObject.IsInstanceValid(_socket) && _socket!.IsInsideTree() && !_socket.IsQueuedForDeletion()
        && _socket.Name == "$youshou" && _caster.IsAncestorOf(_socket)
        && ReferenceEquals(_caster.ResolveZhanmoReadySocket(), _socket);
    private void SampleEndpoints()
    {
        // SpellEffect resets the XWeaponTrail child localPosition to zero at runtime.
        // Original table root scale (default .8; GS25 .6); child .002 survives.
        // Apply scale only to new socket endpoints, never to world-space history.
        // Unity Z reflection is applied once before the already-converted source socket basis.
        StartWorld = _socket!.GlobalTransform * Reflect(ReadyScale * (.002f * new Vector3(1f, 0f, -25f)));
        EndWorld = _socket.GlobalTransform * Reflect(ReadyScale * (.002f * new Vector3(-578f, -12f, -22f)));
        if (!StartWorld.IsFinite() || !EndWorld.IsFinite()) throw new InvalidDataException("zhanmo_trail_world_endpoints");
    }
    private void RebuildMesh()
    {
        var data = _geometry.Snapshot(); var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = data.Vertices.Select(v => new Vector3(v.X, v.Y, v.Z)).ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = data.Uvs.Select(v => new Vector2(v.X, v.Y)).ToArray();
        arrays[(int)Mesh.ArrayType.Color] = data.Colors.Select(v => new Color(v.X, v.Y, v.Z, v.W)).ToArray();
        arrays[(int)Mesh.ArrayType.Index] = data.Indices;
        _mesh!.ClearSurfaces(); _mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
    }
    private static Vector3 Reflect(Vector3 p) => new(p.X, p.Y, -p.Z);
    private static NVector3 ToNumerics(Vector3 p) => new(p.X, p.Y, p.Z);
}
