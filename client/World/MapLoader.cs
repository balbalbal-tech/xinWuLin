using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Jianxia2.Client.World;

/// <summary>Loads deterministic source-art map payloads into native Godot ArrayMeshes.
/// Authoritative coordinates are Unity X/Z. Godot position is (X, visual Y, -Z).
/// Render depth is exclusively visual and is never used as collision height.</summary>
public partial class MapLoader : Node3D
{
    public Vector2 SourceSpawn { get; private set; }
    public Rect2 SourceBounds { get; private set; }
    public int MapId { get; private set; }
    public string MapName { get; private set; } = "";
    public string DisplayName { get; private set; } = "";
    public float CameraSize { get; private set; } = 7f;
    public int BatchCount { get; private set; }
    public int SourceSpriteCount { get; private set; }
    public int SourceTileCellCount { get; private set; }
    public int VisibleTileCellCount { get; private set; }
    public int TilemapCount { get; private set; }
    public int LoadedTilemapBatchCount { get; private set; }
    public static float RenderHeightForActor(float sourceZ) => -sourceZ * 0.0001f;
    private Vector2[] _navVertices = Array.Empty<Vector2>();
    private int[] _navIndices = Array.Empty<int>();
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly List<ArrayMesh> _meshes = new();
    private readonly List<Material> _materials = new();
    private sealed class SceneryAnimation
    {
        public MultiMesh Mesh = null!;
        public ArrayMesh[] Frames = Array.Empty<ArrayMesh>();
        public float[] Times = Array.Empty<float>();
        public float Duration, Speed = 1;
        public bool Loop;
        public int Current = -1;
    }
    private readonly List<SceneryAnimation> _animations = new();
    private double _animationTime;
    private float _sortingOrderScale = 0.3f;

    /// <summary>Caller owns this node and the camera. Accepts a res:// map.json path.
    /// Throws on missing/malformed data rather than substituting a fake map.</summary>
    public void LoadMap(string mapPath)
    {
        if (!Godot.FileAccess.FileExists(mapPath)) throw new System.IO.FileNotFoundException("Converted map is missing", mapPath);
        foreach (Node child in GetChildren()) { RemoveChild(child); child.Free(); }
        ReleaseManagedResources();
        using var doc = JsonDocument.Parse(Godot.FileAccess.GetFileAsString(mapPath));
        var root = doc.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1) throw new InvalidOperationException("Unsupported converted-map schema");
        MapId = root.GetProperty("id").GetInt32();
        _sortingOrderScale = root.GetProperty("coordinateSystem").TryGetProperty("orderScale", out var orderScale) ? orderScale.GetSingle() : 0.3f;
        MapName = root.GetProperty("name").GetString() ?? "";
        DisplayName = root.TryGetProperty("displayName", out var displayName) ? displayName.GetString() ?? MapName : MapName;
        Name = "SourceMap_" + MapId;
        CameraSize = root.GetProperty("camera").GetProperty("size").GetSingle();
        var statistics = root.GetProperty("statistics");
        SourceSpriteCount = statistics.GetProperty("visibleSpriteRenderers").GetInt32();
        SourceTileCellCount = statistics.TryGetProperty("sourceTileCells", out var sourceCells) ? sourceCells.GetInt32() : 0;
        VisibleTileCellCount = statistics.TryGetProperty("visibleTileCells", out var visibleCells) ? visibleCells.GetInt32() : 0;
        TilemapCount = statistics.TryGetProperty("sourceTilemaps", out var tilemaps) ? tilemaps.GetInt32() : 0;
        var nav = root.GetProperty("navigation");
        var spawn = nav.GetProperty("spawn");
        SourceSpawn = new Vector2(spawn[0].GetSingle(), spawn[1].GetSingle());
        var bounds = nav.GetProperty("bounds");
        if (bounds.GetArrayLength() == 4)
            SourceBounds = new Rect2(bounds[0].GetSingle(), bounds[1].GetSingle(), bounds[2].GetSingle() - bounds[0].GetSingle(), bounds[3].GetSingle() - bounds[1].GetSingle());
        else SourceBounds = default;
        var nv = nav.GetProperty("vertices");
        _navVertices = new Vector2[nv.GetArrayLength() / 2];
        for (int i = 0; i < _navVertices.Length; i++) _navVertices[i] = new Vector2(nv[i * 2].GetSingle(), nv[i * 2 + 1].GetSingle());
        _navIndices = nav.GetProperty("indices").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var texture in root.GetProperty("textures").EnumerateObject())
        {
            string path = texture.Value.GetProperty("path").GetString()!;
            // Load original PNG bytes directly. This avoids a mandatory full Godot texture import
            // and keeps the exact same path working in PCK exports with PNGs included as raw files.
            if (Godot.FileAccess.FileExists(path))
            {
                var bytes = Godot.FileAccess.GetFileAsBytes(path);
                using var img = new Image();
                if (img.LoadPngFromBuffer(bytes) != Error.Ok) throw new InvalidOperationException("PNG decode failed: " + path);
                _textures.Add(texture.Name, ImageTexture.CreateFromImage(img));
            }
            else
            {
                // Standard Godot PCK exports may keep the imported .ctex and remap only.
                var imported = ResourceLoader.Load<Texture2D>(path);
                if (imported is null) throw new InvalidOperationException("Map texture is missing from export: " + path);
                _textures.Add(texture.Name, imported);
            }
        }
        var materials = new Dictionary<string, StandardMaterial3D>();
        BatchCount = 0; LoadedTilemapBatchCount = 0;
        foreach (var b in root.GetProperty("batches").EnumerateArray())
        {
            string textureKey = b.GetProperty("texture").GetString()!;
            if (!materials.TryGetValue(textureKey, out var material))
            {
                material = new StandardMaterial3D
                {
                    AlbedoTexture = _textures[textureKey],
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    Transparency = BaseMaterial3D.TransparencyEnum.AlphaDepthPrePass,
                    TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                    VertexColorUseAsAlbedo = true,
                    DisableReceiveShadows = true,
                };
                materials.Add(textureKey, material);
                _materials.Add(material);
            }
            var v = Floats(b.GetProperty("vertices")); var u = Floats(b.GetProperty("uv"));
            var c = Floats(b.GetProperty("colors")); var ix = Ints(b.GetProperty("indices"));
            var vertices = new Vector3[v.Length / 3]; var uv = new Vector2[u.Length / 2]; var colors = new Color[c.Length / 4];
            for (int i = 0; i < vertices.Length; i++) vertices[i] = new Vector3(v[i * 3], v[i * 3 + 1], v[i * 3 + 2]);
            for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(u[i * 2], u[i * 2 + 1]);
            for (int i = 0; i < colors.Length; i++) colors[i] = new Color(c[i * 4], c[i * 4 + 1], c[i * 4 + 2], c[i * 4 + 3]);
            var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = vertices; arrays[(int)Mesh.ArrayType.TexUV] = uv;
            arrays[(int)Mesh.ArrayType.Color] = colors; arrays[(int)Mesh.ArrayType.Index] = ix;
            var mesh = new ArrayMesh(); mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays); mesh.SurfaceSetMaterial(0, material);
            _meshes.Add(mesh);
            var instance = new MeshInstance3D { Name = "Batch_" + BatchCount++, Mesh = mesh, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(instance);
            if (b.TryGetProperty("sourceKind", out var sourceKind) && sourceKind.GetString() == "tilemap") LoadedTilemapBatchCount++;
        }
        GD.Print($"MAP_TILEMAP_LOADED tilemaps={TilemapCount} source_cells={SourceTileCellCount} visible_cells={VisibleTileCellCount} batches={LoadedTilemapBatchCount}");
        AddSceneryAnimations(root);
        AddSourceRoadCollision();
        GD.Print($"MAP_LOADED id={MapId} sprites={SourceSpriteCount} batches={BatchCount} textures={_textures.Count} nav_triangles={_navIndices.Length / 3}");
    }

    public override void _ExitTree() => ReleaseManagedResources();

    private void ReleaseManagedResources()
    {
        foreach (var animation in _animations) animation.Mesh.Dispose();
        foreach (var mesh in _meshes) mesh.Dispose();
        foreach (var material in _materials) material.Dispose();
        foreach (var texture in _textures.Values) texture.Dispose();
        _textures.Clear(); _meshes.Clear(); _materials.Clear(); _animations.Clear(); _animationTime = 0;
    }

    public override void _Process(double delta)
    {
        _animationTime += delta;
        foreach (var animation in _animations)
        {
            double time = _animationTime * animation.Speed;
            if (animation.Duration > 0) time = animation.Loop ? time % animation.Duration : Math.Min(time, animation.Duration);
            int frame = 0;
            for (int i = 1; i < animation.Times.Length && animation.Times[i] <= time; i++) frame = i;
            if (frame != animation.Current) { animation.Mesh.Mesh = animation.Frames[frame]; animation.Current = frame; }
        }
    }

    private void AddSceneryAnimations(JsonElement root)
    {
        if (!root.TryGetProperty("animationInstances", out var instances)) return;
        var frameData = root.GetProperty("spriteFrames");
        var meshCache = new Dictionary<string, ArrayMesh>();
        ArrayMesh FrameMesh(string guid, string blend)
        {
            string key = guid + ":" + blend;
            if (meshCache.TryGetValue(key, out var existing)) return existing;
            var frame = frameData.GetProperty(guid);
            var v = Floats(frame.GetProperty("vertices")); var u = Floats(frame.GetProperty("uv"));
            var verts = new Vector3[v.Length / 3]; var uv = new Vector2[u.Length / 2];
            for (int i = 0; i < verts.Length; i++) verts[i] = new Vector3(v[i * 3], v[i * 3 + 1], v[i * 3 + 2]);
            for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(u[i * 2], u[i * 2 + 1]);
            var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = verts; arrays[(int)Mesh.ArrayType.TexUV] = uv;
            arrays[(int)Mesh.ArrayType.Index] = Ints(frame.GetProperty("indices"));
            var material = new StandardMaterial3D
            {
                AlbedoTexture = _textures[frame.GetProperty("texture").GetString()!],
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = blend == "additive" ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix,
                TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                VertexColorUseAsAlbedo = true,
                DisableReceiveShadows = true,
            };
            _materials.Add(material);
            var mesh = new ArrayMesh(); mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays); mesh.SurfaceSetMaterial(0, material);
            _meshes.Add(mesh); meshCache[key] = mesh; return mesh;
        }
        foreach (var group in instances.EnumerateArray().GroupBy(x => (Clip: x.GetProperty("animation").GetString()!, Blend: x.TryGetProperty("blend", out var blend) ? blend.GetString()! : "alpha")))
        {
            var clip = root.GetProperty("animations").GetProperty(group.Key.Clip);
            var frames = clip.GetProperty("frames").EnumerateArray().ToArray();
            var multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, InstanceCount = group.Count() };
            int i = 0;
            foreach (var instance in group)
            {
                var matrix = instance.GetProperty("matrix"); var flips = instance.GetProperty("flip");
                float fx = flips[0].GetInt32() == 0 ? 1 : -1, fy = flips[1].GetInt32() == 0 ? 1 : -1;
                var x = new Vector3(matrix[0].GetSingle() * fx, 0, -matrix[8].GetSingle() * fx);
                var y = new Vector3(matrix[1].GetSingle() * fy, 0, -matrix[9].GetSingle() * fy);
                float sourceZ = matrix[11].GetSingle();
                float height = (instance.GetProperty("layer").GetInt32() - 8) * 4 + instance.GetProperty("order").GetInt32() * _sortingOrderScale + RenderHeightForActor(sourceZ);
                var basis = new Basis(x, y, x.Cross(y).Normalized());
                multimesh.SetInstanceTransform(i, new Transform3D(basis, new Vector3(matrix[3].GetSingle(), height, -sourceZ)));
                var color = instance.GetProperty("color"); multimesh.SetInstanceColor(i, new Color(color[0].GetSingle(), color[1].GetSingle(), color[2].GetSingle(), color[3].GetSingle())); i++;
            }
            var sequence = new SceneryAnimation { Mesh = multimesh, Frames = frames.Select(f => FrameMesh(f.GetProperty("sprite").GetString()!, group.Key.Blend)).ToArray(), Times = frames.Select(f => f.GetProperty("time").GetSingle()).ToArray(), Duration = clip.GetProperty("duration").GetSingle(), Speed = clip.GetProperty("speed").GetSingle(), Loop = clip.GetProperty("loop").GetBoolean() };
            multimesh.Mesh = sequence.Frames[0];
            AddChild(new MultiMeshInstance3D { Name = "SceneryAnimation_" + _animations.Count, Multimesh = multimesh, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            _animations.Add(sequence);
        }
        GD.Print($"MAP_SCENERY_ANIMATION clips={_animations.Count} frames={meshCache.Count} instances={instances.GetArrayLength()}");
    }

    public bool IsWalkable(Vector2 point)
    {
        const float eps = 0.00001f;
        for (int i = 0; i + 2 < _navIndices.Length; i += 3)
        {
            var a = _navVertices[_navIndices[i]]; var b = _navVertices[_navIndices[i + 1]]; var c = _navVertices[_navIndices[i + 2]];
            if (Mathf.Abs((b - a).Cross(c - a)) <= eps) continue;
            float d1 = (b - a).Cross(point - a), d2 = (c - b).Cross(point - b), d3 = (a - c).Cross(point - c);
            if (!((d1 < -eps || d2 < -eps || d3 < -eps) && (d1 > eps || d2 > eps || d3 > eps))) return true;
        }
        return false;
    }

    private void AddSourceRoadCollision()
    {
        if (_navIndices.Length == 0) return;
        var faces = new Vector3[_navIndices.Length];
        for (int i = 0; i < faces.Length; i++) { var p = _navVertices[_navIndices[i]]; faces[i] = new Vector3(p.X, 0, -p.Y); }
        var shape = new ConcavePolygonShape3D { BackfaceCollision = true }; shape.SetFaces(faces);
        var ground = new StaticBody3D { Name = "OriginalRoadCollider", CollisionLayer = 1, CollisionMask = 0 };
        ground.AddChild(new CollisionShape3D { Shape = shape }); AddChild(ground);
    }
    private static float[] Floats(JsonElement element)
    {
        byte[] bytes = Convert.FromBase64String(element.GetString()!);
        var output = new float[bytes.Length / 4]; Buffer.BlockCopy(bytes, 0, output, 0, bytes.Length); return output;
    }
    private static int[] Ints(JsonElement element)
    {
        byte[] bytes = Convert.FromBase64String(element.GetString()!);
        var output = new int[bytes.Length / 4]; Buffer.BlockCopy(bytes, 0, output, 0, bytes.Length); return output;
    }
}
