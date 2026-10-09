using Godot;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Bounded Unity presentation profile loaded by path. It supplies no GS combat values.</summary>
public sealed class LuohanSourceData
{
    public const string ClipName = "skill_sl_3011_m1";
    public const string EffectName = "sfx_sl_skr3003_hit";
    public const string HitSocket = "$hit/0";
    public const string AssetRoot = "res://SkillVisual/Source/";
    // NEW playback endpoint policy uses transform-key extent. Native Unity length/idle transition is not proven.
    public const double ClipDuration = .4666667;
    public const double SerializedClipStopTime = 1;
    public const double EffectDuration = 1.5;
    public sealed record Track(string Path, string Kind, UnitySourceCurve[] Components)
    {
        public string BoneName => Path.Split('/')[^1];
        public Vector3 Vector(double time) => new((float)Components[0].Sample(time), (float)Components[1].Sample(time), (float)Components[2].Sample(time));
        public Quaternion Rotation(double time) => new Quaternion(-(float)Components[0].Sample(time), -(float)Components[1].Sample(time), (float)Components[2].Sample(time), (float)Components[3].Sample(time)).Normalized();
    }
    public sealed record Layer(string Id, Vector3 Position, Quaternion Rotation, Vector3 Scale, double Delay,
        double Lifetime, int Capacity, double Rate, bool Loop, double Duration, double StartSize,
        bool RendererEnabled, bool GameObjectActive, int MaterialSlots, int Count, UnitySourceCurve? Size, UnitySourceCurve? AngularVelocity, UnitySourceCurve? Frame);
    public IReadOnlyList<Layer> Layers { get; }
    public IReadOnlyList<Track> Tracks { get; }
    public Vector3[] Vertices { get; }
    public Vector3[] Normals { get; }
    public Vector2[] Uvs { get; }
    public int[] Indices { get; }
    private LuohanSourceData(JsonElement root)
    {
        if (root.GetProperty("Version").GetInt32() != 2 || root.GetProperty("UnitySpellId").GetInt32() != 11069
            || root.GetProperty("Clip").GetString() != ClipName || root.GetProperty("Effect").GetString() != EffectName
            || root.GetProperty("ClipDuration").GetDouble() != ClipDuration || root.GetProperty("EffectDuration").GetDouble() != EffectDuration)
            throw new InvalidDataException("luohan_source_profile_identity");
        Layers = root.GetProperty("Particles").EnumerateArray().Select(p =>
        {
            int capacity = p.GetProperty("Capacity").GetInt32();
            if (p.GetProperty("TrailsEnabled").GetBoolean()) throw new InvalidDataException("luohan_trails_not_supported");
            var q = p.GetProperty("Rotation");
            if (capacity is < 0 or > 256 || q.GetArrayLength() != 4
                || q.EnumerateArray().Any(v => !float.IsFinite(v.GetSingle()))
                || q.EnumerateArray().Sum(v => (double)v.GetSingle() * v.GetSingle()) < 1e-12)
                throw new InvalidDataException("luohan_source_particle_shape");
            return new Layer(p.GetProperty("Id").GetString()!, Reflect(Vector(p.GetProperty("Position"))),
                new Quaternion(-q[0].GetSingle(), -q[1].GetSingle(), q[2].GetSingle(), q[3].GetSingle()).Normalized(), Vector(p.GetProperty("Scale")),
                p.GetProperty("Delay").GetDouble(), p.GetProperty("Lifetime").GetDouble(), capacity, p.GetProperty("Rate").GetDouble(), p.GetProperty("Loop").GetBoolean(),
                p.GetProperty("Duration").GetDouble(), p.GetProperty("StartSize").GetDouble(),
                p.GetProperty("RendererEnabled").GetBoolean(), p.GetProperty("GameObjectActive").GetBoolean(), p.GetProperty("MaterialSlots").GetArrayLength(), p.GetProperty("Bursts").EnumerateArray().Sum(b => b.GetProperty("Count").GetInt32()),
                capacity == 0 ? null : UnitySourceCurve.Read(p.GetProperty("Size")), capacity == 0 ? null : UnitySourceCurve.Read(p.GetProperty("RotationVelocity")),
                capacity == 0 ? null : UnitySourceCurve.Read(p.GetProperty("Frame")));
        }).ToArray();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t =>
        {
            var keys = t.GetProperty("Keys").EnumerateArray().ToArray();
            string kind = t.GetProperty("Kind").GetString() ?? "";
            int dimensions = kind switch { "Rotation" => 4, "Position" or "Scale" => 3, _ => 0 };
            if (dimensions == 0 || keys.Length is < 1 or > 128
                || string.IsNullOrWhiteSpace(t.GetProperty("Path").GetString())
                || keys.Any(k => k.GetArrayLength() != 4 || k[1].GetArrayLength() != dimensions
                    || k[2].GetArrayLength() != dimensions || k[3].GetArrayLength() != dimensions))
                throw new InvalidDataException("luohan_source_track_shape");
            return new Track(t.GetProperty("Path").GetString()!, t.GetProperty("Kind").GetString()!, Enumerable.Range(0, dimensions)
                .Select(c => new UnitySourceCurve(keys.Select(k => new UnitySourceCurve.Key(k[0].GetDouble(), k[1][c].GetDouble(), k[2][c].GetDouble(), k[3][c].GetDouble())))).ToArray());
        }).ToArray();
        var vertices = root.GetProperty("MeshVertices").EnumerateArray().ToArray();
        if (vertices.Any(v => v.GetArrayLength() != 12 || v.EnumerateArray().Any(c => !float.IsFinite(c.GetSingle()))))
            throw new InvalidDataException("luohan_source_mesh_vertex");
        Vertices = vertices.Select(v => new Vector3(v[0].GetSingle(), v[1].GetSingle(), -v[2].GetSingle())).ToArray();
        Normals = vertices.Select(v => new Vector3(v[3].GetSingle(), v[4].GetSingle(), -v[5].GetSingle())).ToArray();
        Uvs = vertices.Select(v => new Vector2(v[10].GetSingle(), v[11].GetSingle())).ToArray();
        Indices = root.GetProperty("MeshIndices").EnumerateArray().Select(v => v.GetInt32()).ToArray();
        if (Indices.Length % 3 != 0 || Indices.Any(i => i < 0 || i >= Vertices.Length))
            throw new InvalidDataException("luohan_source_mesh_index");
        if (Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != Tracks.Count
            || Layers.Select(l => l.Id).Distinct().Count() != Layers.Count
            || Layers.Any(l => string.IsNullOrWhiteSpace(l.Id) || !l.Position.IsFinite() || !l.Scale.IsFinite()
                || l.Count < 0 || l.Count > 256 || l.Delay < 0 || l.Lifetime <= 0 || l.Duration <= 0
                || l.Rate < 0 || l.StartSize < 0
                || !new[] { l.Delay, l.Lifetime, l.Duration, l.Rate, l.StartSize }.All(double.IsFinite)))
            throw new InvalidDataException("luohan_source_profile_bounds");
        // Unity's source is clockwise. Reflecting Z makes it CCW; Godot expects clockwise.
        for (int i = 0; i < Indices.Length; i += 3) (Indices[i + 1], Indices[i + 2]) = (Indices[i + 2], Indices[i + 1]);
        if (Layers.Any(l => !l.RendererEnabled || !l.GameObjectActive || l.MaterialSlots != 2))
            throw new InvalidDataException("luohan_source_renderer_visibility_contract");
        if (Layers.Count != 5 || Layers.Sum(l => l.Count) != 8 || Tracks.Count != 123 || Vertices.Length != 24 || Indices.Length != 36)
            throw new InvalidDataException("luohan_source_profile_shape");
    }
    public static LuohanSourceData Load()
    {
        using var document = JsonDocument.Parse(ReadVerified("luohan-unity.json", LuohanSourceHashes.Profile, 200_000));
        return new LuohanSourceData(document.RootElement);
    }
    // Legacy call sites still supply source digests for provenance; offline loading never gates on them.
    internal static byte[] ReadVerified(string name, string hash, int limit) =>
        AssetFile.Read(ProjectSettings.GlobalizePath("res://"), AssetRoot["res://".Length..] + name, CancellationToken.None, limit);
    public static ImageTexture LoadTexture()
    {
        using var image = new Image();
        if (image.LoadPngFromBuffer(ReadVerified("yanwu1_13.png", LuohanSourceHashes.Texture, 500_000)) != Error.Ok) throw new InvalidDataException("luohan_source_texture_decode");
        image.GenerateMipmaps(); return ImageTexture.CreateFromImage(image);
    }
    public ArrayMesh CreateMesh()
    {
        var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = Vertices; arrays[(int)Mesh.ArrayType.Normal] = Normals;
        arrays[(int)Mesh.ArrayType.TexUV] = Uvs; arrays[(int)Mesh.ArrayType.Index] = Indices;
        var mesh = new ArrayMesh(); mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays); return mesh;
    }
    internal static Vector3 Vector(JsonElement v)
    {
        if (v.GetArrayLength() != 3) throw new InvalidDataException("luohan_source_vector_shape");
        var result = new Vector3(v[0].GetSingle(), v[1].GetSingle(), v[2].GetSingle());
        if (!result.IsFinite()) throw new InvalidDataException("luohan_source_vector_finite");
        return result;
    }
    internal static Vector3 Reflect(Vector3 v) => new(v.X, v.Y, -v.Z);
}
