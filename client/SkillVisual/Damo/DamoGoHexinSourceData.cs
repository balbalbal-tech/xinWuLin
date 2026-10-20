using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using static Jianxia2.Client.SkillVisual.Damo.DamoGoHexinSourceData;

namespace Jianxia2.Client.SkillVisual.Damo;

/// <summary>Only the source-closed hexin1/hexin2 meshes and deterministic particle parameters.
/// The original shader does not consume particle or mesh vertex color, so there is no opacity curve.</summary>
public sealed class DamoGoHexinSourceData
{
    public const string Profile = "damo-go-hexin.json", Texture = "光束01_1_6.png";
    public IReadOnlyList<DamoGoHexinLayer> Layers { get; }

    // Source identity is checked independently of JSON whitespace/property ordering.
    private static readonly string[][] SourcePins =
    {
        new[] { "sfx_sl_skr1006_sf.prefab", "9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d", "508cf1b7dbd886f1fc0b440d68207e748fbb84aa50571ccae1f55be109db744b" },
        new[] { "FBX_Cylinder_601_1.asset", "e8aaa3b164bae659fa3b686d4e9da5b970b8b145", "0924ac04ba26f44653543216d98db2e7b3731bea857651ac4a655ceb27132531" },
        new[] { "FBX_Cylinder_601_1.asset.meta", "7f718f4bc42a7ab95a6718408ab579c80f90dd97", "31b6746cd591f53fd8b4fa8eee196c86d45ff5f9e02e8a08c4a568e5d92fa92d" },
        new[] { "FBX_Cylinder_06.asset", "4a92efc0390531449d3aeaf2a925bc3a936a5144", "c737d44178c44e85e93e65e02298d8a10d6ebdbfec1925eda04d64704b38d66a" },
        new[] { "FBX_Cylinder_06.asset.meta", "e7c057b61980a67b222b9cbabf6751a61dc9b4c0", "f35546a5e5dfdb9678a91988e67e56ca9f4edbb3a70f8618708e9254314cd680" },
        new[] { "光束01_1_4.mat", "b7dd38d535f33482cf1b0abd017e4012914ea39b", "c2ca384c8c84f2f0f2ad916740b5030c29345a28441601b6e08c19c07dda3df0" },
        new[] { "光束01_1_4.mat.meta", "77fd3e7d0d1108002141242aa92d667c3d90b77c", "54fe009bbfb052341b875172bb4c5d4139b57d2ae38ed9adfdc13fbb8a6511d9" },
        new[] { "光束01_1_6.png", "8da4ab2b30b3277715279786563804fb67d1d7f9", "715b7ce27f1bdb1fb0eac7d249fe09809831e90c8498e75409e4b85e114b67eb" },
        new[] { "光束01_1_6.png.meta", "de0ab73a88bd28d6fe42bb7205ec72b4f0cf27c0", "82980da5cacced9a18c32bd51595bfd245758d45a769949a15804f406048e2c5" },
        new[] { "UnlitTransparent.shader", "9e010fc06967e2a399f2496d11df9a272ccca200", "43f82b23fac9cdc07c65494bd5019d80fbd5960f9f13c427a3d7e0264546a034" },
        new[] { "UnlitTransparent.shader.meta", "cbe0ff5482f95748f1f0c9abeb968cc3e28dd627", "e131235bf8aba99e821f6ea576e8253208bf52639b741c648f695c9ace4876f8" }
    };

    public static DamoGoHexinSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        RequireHexin(bytes.Length is > 0 and <= 100_000, "bytes");
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
            return new(document.RootElement);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or KeyNotFoundException
                                 or FormatException or OverflowException or ArgumentOutOfRangeException or IndexOutOfRangeException)
        {
            throw new InvalidDataException("damo_go_hexin_malformed", e);
        }
    }

    private DamoGoHexinSourceData(JsonElement root)
    {
        Fields(root, "Version UnitySpellId Effect SfxGo CasterType SupportedLayers VisibleSourceLayers MaterialGuid Texture TextureGuid ShaderGuid TextureScale TextureOffset ShaderConsumesVertexColor SourceCommit SourceGitBlobs SourceSha256 Layers");
        RequireHexin(root.GetProperty("Version").GetInt32() == 1 && root.GetProperty("UnitySpellId").GetInt32() == 11038
            && root.GetProperty("Effect").GetString() == "sfx_sl_skr1006_sf" && root.GetProperty("SfxGo").GetString() == "sfx_sl_skr1006_sf|true"
            && root.GetProperty("CasterType").GetInt32() == 0 && root.GetProperty("SupportedLayers").GetInt32() == 2
            && root.GetProperty("VisibleSourceLayers").GetInt32() == 6
            && root.GetProperty("MaterialGuid").GetString() == "e7b4a3b25ab55e340ac6cce51dabe5d2"
            && root.GetProperty("Texture").GetString() == Texture && root.GetProperty("TextureGuid").GetString() == "b07238a573ff4544eb6721dec3ad8836"
            && root.GetProperty("ShaderGuid").GetString() == "90273b91ae034497a243136ba05af062"
            && !root.GetProperty("ShaderConsumesVertexColor").GetBoolean()
            && root.GetProperty("SourceCommit").GetString() == "10997606fbcb870f23762487239e6a5fa9f7db72", "identity");
        EqualFloats(root.GetProperty("TextureScale"), 2, 1);
        EqualFloats(root.GetProperty("TextureOffset"), 0, 0);
        foreach (var pair in new[] { ("SourceGitBlobs", 1), ("SourceSha256", 2) })
        {
            var pins = root.GetProperty(pair.Item1);
            Fields(pins, string.Join(" ", SourcePins.Select(p => p[0])));
            foreach (var pin in SourcePins) RequireHexin(pins.GetProperty(pin[0]).GetString() == pin[pair.Item2], "source_identity");
        }
        var layers = root.GetProperty("Layers");
        Count(layers, 2);
        Layers = Array.AsReadOnly(new[] { new DamoGoHexinLayer(layers[0], 0), new DamoGoHexinLayer(layers[1], 1) });
    }

    internal static void RequireHexin(bool condition, string reason)
    {
        if (!condition) throw new InvalidDataException("damo_go_hexin_" + reason);
    }

    internal static void Fields(JsonElement value, string names)
    {
        RequireHexin(value.ValueKind == JsonValueKind.Object, "object");
        var expected = new HashSet<string>(names.Split(' '), StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) RequireHexin(expected.Remove(property.Name), "unknown_or_duplicate_field");
        RequireHexin(expected.Count == 0, "missing_field");
    }

    internal static void Count(JsonElement value, int count) =>
        RequireHexin(value.ValueKind == JsonValueKind.Array && value.GetArrayLength() == count, "array_shape");

    internal static float Number(JsonElement value)
    {
        float result = value.GetSingle();
        RequireHexin(float.IsFinite(result), "nonfinite");
        return result;
    }

    internal static float[] Floats(JsonElement value, int count)
    {
        Count(value, count);
        return value.EnumerateArray().Select(Number).ToArray();
    }

    internal static void EqualFloats(JsonElement value, params float[] expected) =>
        RequireHexin(Floats(value, expected.Length).SequenceEqual(expected), "source_constants");

    internal static Vector3 Vector(JsonElement value)
    {
        var v = Floats(value, 3);
        return new(v[0], v[1], v[2]);
    }

    internal static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}

/// <summary>A single delayed source burst. Age arguments are seconds since the Damo Go effect began,
/// not since this particle's birth. Geometry and transform are reflected from Unity Z to Godot Z.</summary>
public sealed class DamoGoHexinLayer
{
    public string Name { get; }
    public IReadOnlyList<Vector3> Vertices { get; }
    public IReadOnlyList<Vector3> Normals { get; }
    public IReadOnlyList<Vector2> Uvs { get; }
    public IReadOnlyList<int> Indices { get; }
    public Vector3 Position { get; }
    public Quaternion Rotation { get; }
    public float Delay { get; }
    public float Lifetime { get; }
    public Vector3 StartSize { get; }
    private readonly HermiteCurve[] _sizeCurves;

    internal DamoGoHexinLayer(JsonElement layer, int index)
    {
        Fields(layer, "Name LayerFileId TransformFileId ParticleSystemFileId RendererFileId Position Rotation Delay Lifetime StartSize BurstCount LocalVelocity AngularVelocity SizeSeparateAxes SizeCurves SortingOrder StartColor ColorOverLifetimeEnabled IgnoredSourceAlphaKeys Mesh");
        bool first = index == 0;
        Name = first ? "hexin1" : "hexin2";
        RequireHexin(layer.GetProperty("Name").GetString() == Name
            && layer.GetProperty("LayerFileId").GetString() == (first ? "1517579241313440" : "1599440528691556")
            && layer.GetProperty("TransformFileId").GetString() == (first ? "4720157157723035" : "4002675421906445")
            && layer.GetProperty("ParticleSystemFileId").GetString() == (first ? "198378844806970868" : "198072550977211893")
            && layer.GetProperty("RendererFileId").GetString() == (first ? "199818372128590713" : "199708095341206579")
            && layer.GetProperty("BurstCount").GetInt32() == 1 && layer.GetProperty("SizeSeparateAxes").GetBoolean()
            && layer.GetProperty("SortingOrder").GetInt32() == index + 1
            && layer.GetProperty("ColorOverLifetimeEnabled").GetBoolean(), "layer_identity");
        Delay = Number(layer.GetProperty("Delay"));
        Lifetime = Number(layer.GetProperty("Lifetime"));
        RequireHexin(Delay == (first ? .4f : .35f) && Lifetime == (first ? .3f : .65f), "timing");
        var position = Vector(layer.GetProperty("Position"));
        RequireHexin(position == (first ? new Vector3(0, .069f, -.053f) : new Vector3(0, .065f, -.061f)), "position");
        Position = new(position.X, position.Y, -position.Z);
        var q = Floats(layer.GetProperty("Rotation"), 4);
        RequireHexin(q.SequenceEqual(new[] { -.258819f, 0, 0, .9659259f }), "rotation");
        Rotation = Quaternion.Normalize(new(-q[0], -q[1], q[2], q[3]));
        StartSize = Vector(layer.GetProperty("StartSize"));
        RequireHexin(StartSize == (first ? new Vector3(1, 1, 3) : new Vector3(.8f, .8f, 1.5f)), "start_size");
        EqualFloats(layer.GetProperty("LocalVelocity"), 0, 0, 0);
        EqualFloats(layer.GetProperty("AngularVelocity"), 0, 0, 0);
        EqualFloats(layer.GetProperty("StartColor"), 1, .603502f, .3254717f, first ? 1 : .78431374f);
        var alpha = layer.GetProperty("IgnoredSourceAlphaKeys");
        Count(alpha, 4);
        EqualFloats(alpha[0], 0, 0); EqualFloats(alpha[1], 7325, 1);
        EqualFloats(alpha[2], 57247, 1); EqualFloats(alpha[3], 65535, 0);
        var curves = layer.GetProperty("SizeCurves");
        Count(curves, 3);
        float[][] expected = first
            ? new[] { new[] { .5452909f, .50558233f, -.039708555f }, new[] { .53731626f, .50558233f, -.03173393f }, new[] { .18023682f, 1, .8197632f } }
            : new[] { new[] { .67961156f, 1, .32038844f }, new[] { .67961156f, .7565893f, .07697773f }, new[] { .2815506f, 1, .7184494f } };
        _sizeCurves = Enumerable.Range(0, 3).Select(axis => new HermiteCurve(curves[axis], axis, expected[axis], !first && axis == 1)).ToArray();

        var mesh = layer.GetProperty("Mesh");
        Fields(mesh, "Name Guid Stride Color32Offset UvOffset VertexCount IndexCount VertexStreamSha256 IndexStreamSha256 Vertices Colors32 Indices");
        int count = first ? 114 : 231, indexCount = first ? 540 : 1200, stride = first ? 52 : 48, uvOffset = first ? 44 : 40;
        string vertexHash = first ? "0e7ffb962c8d06e487e3e699b4df4b522a802b9390f5e211571ac5a25fab2917" : "8ea83beaa603f56b19baa02f25dfa4fff2e0aaf46329f27a60dbfb678c8149f0";
        string indexHash = first ? "f19a8a664b444783da73efa350cc4c136807ec97876735e4720079c28600b21d" : "73bf872c05753c88851391c42bc686df4c59c506908d51368c52fbecc6760c96";
        RequireHexin(mesh.GetProperty("Name").GetString() == (first ? "FBX_Cylinder_601_1" : "FBX_Cylinder_06")
            && mesh.GetProperty("Guid").GetString() == (first ? "505ce12f655195b4daaee035feb52bfa" : "b8c8e576162b9c74c995dafc9bc11e23")
            && mesh.GetProperty("Stride").GetInt32() == stride && mesh.GetProperty("Color32Offset").GetInt32() == (first ? 40 : -1)
            && mesh.GetProperty("UvOffset").GetInt32() == uvOffset && mesh.GetProperty("VertexCount").GetInt32() == count
            && mesh.GetProperty("IndexCount").GetInt32() == indexCount && mesh.GetProperty("VertexStreamSha256").GetString() == vertexHash
            && mesh.GetProperty("IndexStreamSha256").GetString() == indexHash, "mesh_identity");
        var vertices = mesh.GetProperty("Vertices");
        var colors = mesh.GetProperty("Colors32");
        var indices = mesh.GetProperty("Indices");
        Count(vertices, count); Count(colors, first ? count : 0); Count(indices, indexCount);
        var vertexBytes = new byte[count * stride];
        var indexBytes = new byte[indexCount * 2];
        var positions = new Vector3[count];
        var normals = new Vector3[count];
        var uvs = new Vector2[count];
        for (int n = 0; n < count; n++)
        {
            // Float channels are not rounded. Reconstruct the source stream to check every bit;
            // mesh1's four Color32 bytes are not float/tangent/UV data.
            var v = Floats(vertices[n], 12);
            for (int c = 0; c < 10; c++) BinaryPrimitives.WriteSingleLittleEndian(vertexBytes.AsSpan(n * stride + c * 4, 4), v[c]);
            for (int c = 0; c < 2; c++) BinaryPrimitives.WriteSingleLittleEndian(vertexBytes.AsSpan(n * stride + uvOffset + c * 4, 4), v[c + 10]);
            if (first)
            {
                Count(colors[n], 4);
                for (int c = 0; c < 4; c++) vertexBytes[n * stride + 40 + c] = colors[n][c].GetByte();
            }
            positions[n] = new(v[0], v[1], -v[2]);
            normals[n] = new(v[3], v[4], -v[5]);
            uvs[n] = new(v[10], v[11]);
        }
        var triangles = new int[indexCount];
        for (int n = 0; n < indexCount; n++)
        {
            int value = indices[n].GetInt32();
            RequireHexin(value >= 0 && value < count, "index_range");
            triangles[n] = value;
            BinaryPrimitives.WriteUInt16LittleEndian(indexBytes.AsSpan(n * 2, 2), (ushort)value);
        }
        RequireHexin(Digest(vertexBytes) == vertexHash && Digest(indexBytes) == indexHash, "mesh_content");
        for (int n = 0; n < triangles.Length; n += 3) (triangles[n + 1], triangles[n + 2]) = (triangles[n + 2], triangles[n + 1]);
        Vertices = Array.AsReadOnly(positions); Normals = Array.AsReadOnly(normals);
        Uvs = Array.AsReadOnly(uvs); Indices = Array.AsReadOnly(triangles);
    }

    /// <summary>The endpoint sum is deliberately in double using the original stored float operands.
    /// Decimal substitutions such as .7 or 1.0 would change this adapter's birth/death boundaries.</summary>
    public bool IsVisible(double age) => double.IsFinite(age) && age >= Delay && age < (double)Delay + Lifetime;

    /// <summary>Source start size times each independent size-over-life curve. Outside the lifetime,
    /// size clamps to the nearest source endpoint; callers use IsVisible to control visibility.</summary>
    public Vector3 SizeAtAge(double age)
    {
        if (!double.IsFinite(age)) throw new ArgumentOutOfRangeException(nameof(age));
        float t = (float)Math.Clamp((age - Delay) / Lifetime, 0d, 1d);
        return StartSize * new Vector3(_sizeCurves[0].At(t), _sizeCurves[1].At(t), _sizeCurves[2].At(t));
    }

    private readonly struct HermiteCurve
    {
        private readonly float _start, _end, _outSlope, _inSlope;
        internal HermiteCurve(JsonElement curve, int axis, float[] expected, bool firstInWeight)
        {
            Fields(curve, "Axis Mode Scalar PreInfinity PostInfinity Keys");
            RequireHexin(curve.GetProperty("Axis").GetString() == "xyz"[axis].ToString() && curve.GetProperty("Mode").GetInt32() == 1
                && Number(curve.GetProperty("Scalar")) == 1 && curve.GetProperty("PreInfinity").GetInt32() == 2
                && curve.GetProperty("PostInfinity").GetInt32() == 2, "curve_mode");
            var keys = curve.GetProperty("Keys");
            Count(keys, 2);
            for (int n = 0; n < 2; n++)
            {
                var key = keys[n];
                Fields(key, "Time Value InSlope OutSlope TangentMode WeightedMode InWeight OutWeight");
                RequireHexin(Number(key.GetProperty("Time")) == n && Number(key.GetProperty("Value")) == expected[n]
                    && Number(key.GetProperty("InSlope")) == expected[2] && Number(key.GetProperty("OutSlope")) == expected[2]
                    && key.GetProperty("TangentMode").GetInt32() == 0 && key.GetProperty("WeightedMode").GetInt32() == 0
                    && Number(key.GetProperty("InWeight")) == (n == 1 || firstInWeight ? .33333334f : 0)
                    && Number(key.GetProperty("OutWeight")) == (n == 0 ? .33333334f : 0), "curve_keys");
            }
            _start = Number(keys[0].GetProperty("Value")); _end = Number(keys[1].GetProperty("Value"));
            _outSlope = Number(keys[0].GetProperty("OutSlope")); _inSlope = Number(keys[1].GetProperty("InSlope"));
        }

        internal float At(float t)
        {
            if (t <= 0) return _start;
            if (t >= 1) return _end;
            // Keys are exactly at normalized ages 0 and 1, so tangent span is one.
            // Do not replace the source slopes with an endpoint-derived linear interpolation.
            float t2 = t * t, t3 = t2 * t;
            return (2 * t3 - 3 * t2 + 1) * _start + (t3 - 2 * t2 + t) * _outSlope
                + (-2 * t3 + 3 * t2) * _end + (t3 - t2) * _inSlope;
        }
    }
}
