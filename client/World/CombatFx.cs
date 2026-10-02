using Godot;
using System;
using System.Collections.Generic;

namespace Jianxia2.Client.World;

/// <summary>
/// Short-lived original-art combat feedback. Call Play with a Godot world position
/// (x, RenderHeightForActor, -sourceZ). This node never mutates gameplay state.
/// PNG bytes load directly, so these assets do not require an editor import.
/// </summary>
public partial class CombatFx : Node3D
{
    private const string AssetRoot = "res://assets/effects/";
    private const int MaxActiveEffects = 48;
    private const int MaxActiveLayers = 192;
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly HashSet<string> _missing = new();
    private readonly List<Burst> _active = new();
    private int _layerCount;

    // Useful for lifecycle diagnostics; no network or gameplay semantics.
    public int ActiveEffectCount => _active.Count;
    public int ActiveLayerCount => _layerCount;

    private sealed record LayerSpec(string Texture, Vector2 Size, float Duration,
        float Delay = 0, Vector2 Offset = default, Vector2 Drift = default,
        float StartScale = 1, float EndScale = 1, float Opacity = 1,
        int Columns = 1, int Rows = 1, bool Reverse = false);
    private sealed class Layer
    {
        public required MeshInstance3D Mesh;
        public required StandardMaterial3D Material;
        public required LayerSpec Spec;
        public required Vector2 TextureSize;
    }
    private sealed class Burst
    {
        public required Node3D Root;
        public readonly List<Layer> Layers = new();
        public float Age;
        public float Lifetime;
    }

    /// <summary>Supported kinds: strike, power, heal, levelup, loot. Unknown kinds are ignored.</summary>
    public void Play(string kind, Vector3 position)
    {
        if (!IsInsideTree() || !position.IsFinite()) return;
        var specs = Definition(kind);
        if (specs.Length == 0) return;
        while (_active.Count > 0 && (_active.Count >= MaxActiveEffects || _layerCount + specs.Length > MaxActiveLayers))
            RemoveBurst(0);
        var root = new Node3D { Name = "Fx_" + kind, TopLevel = true };
        AddChild(root);
        // World Y is camera depth in the source's flattened map projection.
        // Offset only slightly toward the camera; never write depth or bypass its test.
        root.GlobalPosition = position + new Vector3(0, .035f, 0);
        var burst = new Burst { Root = root };
        foreach (var spec in specs)
        {
            var texture = Texture(spec.Texture);
            if (texture is null) continue;
            var material = new StandardMaterial3D
            {
                AlbedoTexture = texture,
                AlbedoColor = new Color(1, 1, 1, 0),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Mix,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
                NoDepthTest = false,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                BillboardKeepScale = true,
                TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                TextureRepeat = false,
                RenderPriority = 12,
            };
            var mesh = new MeshInstance3D
            {
                Name = spec.Texture,
                Mesh = new QuadMesh { Size = spec.Size },
                MaterialOverride = material,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                IgnoreOcclusionCulling = true,
                Visible = false,
            };
            mesh.SetMeta("source_texture", spec.Texture);
            root.AddChild(mesh);
            burst.Layers.Add(new Layer { Mesh = mesh, Material = material, Spec = spec, TextureSize = texture.GetSize() });
            burst.Lifetime = Math.Max(burst.Lifetime, spec.Delay + spec.Duration);
        }
        if (burst.Layers.Count == 0) { root.QueueFree(); return; }
        _active.Add(burst);
        _layerCount += burst.Layers.Count;
        SetProcess(true);
        UpdateBurst(burst);
    }

    public override void _Ready() => SetProcess(false);

    public override void _Process(double delta)
    {
        var elapsed = (float)Math.Max(0, delta);
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            var burst = _active[i];
            burst.Age += elapsed;
            if (burst.Age >= burst.Lifetime || !GodotObject.IsInstanceValid(burst.Root)) RemoveBurst(i);
            else UpdateBurst(burst);
        }
        if (_active.Count == 0) SetProcess(false);
    }

    /// <summary>Remove transient visuals when changing worlds or disconnecting.</summary>
    public void Clear()
    {
        for (int i = _active.Count - 1; i >= 0; i--) RemoveBurst(i);
        SetProcess(false);
    }

    public override void _ExitTree()
    {
        _active.Clear();
        _layerCount = 0;
        _textures.Clear();
    }

    private void RemoveBurst(int index)
    {
        var burst = _active[index];
        if (GodotObject.IsInstanceValid(burst.Root))
        {
            burst.Root.Visible = false;
            burst.Root.QueueFree();
        }
        _layerCount -= burst.Layers.Count;
        _active.RemoveAt(index);
    }

    private static void UpdateBurst(Burst burst)
    {
        foreach (var layer in burst.Layers)
        {
            var spec = layer.Spec;
            var time = burst.Age - spec.Delay;
            layer.Mesh.Visible = time >= 0 && time < spec.Duration;
            if (!layer.Mesh.Visible) continue;
            var t = Mathf.Clamp(time / spec.Duration, 0, 1);
            var offset = spec.Offset + spec.Drift * t;
            // These offsets are on the camera's screen plane: right is +X, up is -Z.
            layer.Mesh.Position = new Vector3(offset.X, 0, -offset.Y);
            var scale = Mathf.Lerp(spec.StartScale, spec.EndScale, 1 - Mathf.Pow(1 - t, 2));
            layer.Mesh.Scale = Vector3.One * Math.Max(.001f, scale);
            var fade = Math.Min(1, t * 12 + .15f) * Mathf.Pow(1 - t, .8f);
            layer.Material.AlbedoColor = new Color(1, 1, 1, spec.Opacity * fade);
            if (spec.Columns * spec.Rows > 1)
            {
                var count = spec.Columns * spec.Rows;
                int frame = Math.Min(count - 1, (int)(t * count));
                if (spec.Reverse) frame = count - 1 - frame;
                // Half-texel inset prevents filtering adjacent cells from the original atlas.
                var inset = new Vector2(.5f / layer.TextureSize.X, .5f / layer.TextureSize.Y);
                layer.Material.Uv1Scale = new Vector3(1f / spec.Columns - 2 * inset.X, 1f / spec.Rows - 2 * inset.Y, 1);
                layer.Material.Uv1Offset = new Vector3(frame % spec.Columns / (float)spec.Columns + inset.X,
                    frame / spec.Columns / (float)spec.Rows + inset.Y, 0);
            }
        }
    }

    private Texture2D? Texture(string name)
    {
        if (_textures.TryGetValue(name, out var cached)) return cached;
        if (_missing.Contains(name)) return null;
        string path = AssetRoot + name + ".png";
        // Raw source PNG in the workspace; imported texture fallback for exported PCKs.
        if (!Godot.FileAccess.FileExists(path) && ResourceLoader.Exists(path))
        {
            var imported = GD.Load<Texture2D>(path);
            if (imported is not null) { _textures[name] = imported; return imported; }
        }
        var bytes = Godot.FileAccess.FileExists(path) ? Godot.FileAccess.GetFileAsBytes(path) : Array.Empty<byte>();
        using var image = new Image();
        if (bytes.Length == 0 || image.LoadPngFromBuffer(bytes) != Error.Ok)
        {
            _missing.Add(name);
            GD.PushWarning("Original combat FX texture could not load: " + path);
            return null;
        }
        var texture = ImageTexture.CreateFromImage(image);
        _textures[name] = texture;
        return texture;
    }

    private static LayerSpec[] Definition(string kind) => kind switch
    {
        "strike" => new[]
        {
            new LayerSpec("strike_flash", new(.92f, .92f), .26f, Offset: new(0, .48f), StartScale: .35f, EndScale: 1.1f, Opacity: .95f),
            new LayerSpec("strike_arc", new(1.1f, 1.1f), .38f, Offset: new(0, .46f), StartScale: .55f, EndScale: 1.2f),
        },
        "power" => new[]
        {
            new LayerSpec("power_slash", new(1.65f, 1.65f), .34f, Offset: new(0, .45f), StartScale: .35f, EndScale: 1.25f),
            new LayerSpec("power_ring", new(1.8f, 1.8f), .55f, .04f, new(0, .15f), StartScale: .18f, EndScale: 1.4f, Opacity: .75f),
            new LayerSpec("power_smoke", new(1.6f, 1.6f), .62f, .04f, new(0, .30f), Drift: new(0, .20f), StartScale: .65f, EndScale: 1.2f, Opacity: .65f, Columns: 4, Rows: 3, Reverse: true),
        },
        "heal" => new[]
        {
            new LayerSpec("heal_glow", new(1.8f, 1.8f), 1.15f, Offset: new(0, .4f), StartScale: .6f, EndScale: 1.05f, Opacity: .65f),
            new LayerSpec("heal_swirl", new(1.8f, 1.8f), 1.2f, Offset: new(0, .15f), StartScale: .65f, EndScale: 1.1f),
            new LayerSpec("heal_stars", new(.95f, 1.3f), .75f, .12f, new(-.2f, .35f), new(0, .65f), Columns: 3, Rows: 3),
            new LayerSpec("heal_stars", new(.8f, 1.1f), .75f, .35f, new(.25f, .15f), new(0, .75f), Columns: 3, Rows: 3),
        },
        "levelup" => new[]
        {
            new LayerSpec("level_ring", new(2.2f, 2.2f), 1.25f, Offset: new(0, .15f), StartScale: .4f, EndScale: 1.15f),
            new LayerSpec("level_rays", new(1.65f, 2.3f), 1.35f, Offset: new(0, .85f), StartScale: .65f, EndScale: 1.1f),
            new LayerSpec("level_streak", new(.4f, 1.7f), .8f, .1f, new(-.5f, .35f), new(0, .8f)),
            new LayerSpec("level_streak", new(.4f, 1.8f), .8f, .2f, new(.5f, .25f), new(0, 1f)),
            new LayerSpec("level_stars", new(1.4f, 1.4f), .65f, .25f, new(0, .6f), new(0, .7f), Columns: 3, Rows: 3),
            new LayerSpec("level_stars", new(1.1f, 1.1f), .65f, .65f, new(-.2f, .7f), new(0, .65f), Columns: 3, Rows: 3),
        },
        "loot" => new[]
        {
            new LayerSpec("loot_glow", new(1.1f, 1.1f), .9f, Offset: new(0, .12f), StartScale: .2f, EndScale: 1.05f, Opacity: .8f),
            new LayerSpec("loot_flash", new(.9f, .9f), .55f, .06f, new(0, .2f), new(0, .25f), StartScale: .35f, EndScale: .85f),
        },
        _ => Array.Empty<LayerSpec>(),
    };
}
