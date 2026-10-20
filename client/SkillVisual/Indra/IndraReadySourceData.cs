using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Indra;

/// <summary>Exact source-closed four guangdai systems, eight mesh particles.
/// The two builtin zero-capacity systems and the separate Go remain unimplemented.</summary>
public sealed class IndraReadySourceData
{
    public const string Root = "SkillVisual/Indra/Source/";
    public const string Profile = "indra-ready.json", Texture = "因陀罗雷印破B.png";
    public const string ProfileSha256 = "5b0997b2e58bbbc42b700ff37d298f0f92f11051652cf58b9a3dad4c5ea0c90a";
    public const string TextureSha256 = "657ba633b8136def938b49fc98c73e6a62a6a0481d970f631aa68aa4c95e54f6";
    public const double RootDuration = 1.5, ParticleLifetime = 1;
    public const int SystemCount = 4, ParticleCount = 8;
    public IReadOnlyList<Vector3> Vertices { get; }
    public IReadOnlyList<Vector3> Normals { get; }
    public IReadOnlyList<Vector2> Uvs { get; }
    public IReadOnlyList<int> Indices { get; }
    public IReadOnlyList<IndraReadyLayer> Layers { get; }
    public static IndraReadySourceData Parse(byte[] bytes)
    {
        if (bytes is null || bytes.Length is < 1 or > 100_000 || Digest(bytes) != ProfileSha256)
            throw new InvalidDataException("indra_ready_profile_hash");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
        return new(document.RootElement);
    }
    public static bool ValidateTexture(byte[] bytes) => bytes.Length == 5987 && Digest(bytes) == TextureSha256;
    private IndraReadySourceData(JsonElement root)
    {
        if (root.GetProperty("GsSkillId").GetInt32() != 51 || root.GetProperty("ClientSkillId").GetInt32() != 11058 ||
            root.GetProperty("SupportedSystemCount").GetInt32() != SystemCount ||
            root.GetProperty("BurstParticleCount").GetInt32() != ParticleCount ||
            root.GetProperty("RootDuration").GetDouble() != RootDuration)
            throw new InvalidDataException("indra_ready_identity");
        var mesh = root.GetProperty("Mesh");
        var sourceVertices = mesh.GetProperty("Vertices").EnumerateArray().Select(x => x.EnumerateArray().Select(x => x.GetSingle()).ToArray()).ToArray();
        var sourceIndices = mesh.GetProperty("Indices").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        if (sourceVertices.Length != 15 || sourceIndices.Length != 24 || sourceVertices.Any(v => v.Length != 12 || v.Any(x => !float.IsFinite(x))) ||
            sourceIndices.Any(i => i is < 0 or >= 15))
            throw new InvalidDataException("indra_ready_mesh_shape");
        var vb = new byte[720]; var ib = new byte[48];
        for (int i = 0; i < 15; i++) for (int j = 0; j < 12; j++)
            BinaryPrimitives.WriteSingleLittleEndian(vb.AsSpan(i * 48 + j * 4, 4), sourceVertices[i][j]);
        for (int i = 0; i < 24; i++) BinaryPrimitives.WriteUInt16LittleEndian(ib.AsSpan(i * 2, 2), (ushort)sourceIndices[i]);
        if (Digest(vb) != "2183431461647049f5fb00d79bb7686b61d65878295142f843df4d6beefe8790" ||
            Digest(ib) != "b744d9f3ded48cb0c964348a720e80248051603d69e526aeb7302c56f8c94425")
            throw new InvalidDataException("indra_ready_lossless_mesh");
        Vertices = Array.AsReadOnly(sourceVertices.Select(v => new Vector3(v[0], v[1], -v[2])).ToArray());
        Normals = Array.AsReadOnly(sourceVertices.Select(v => new Vector3(v[3], v[4], -v[5])).ToArray());
        Uvs = Array.AsReadOnly(sourceVertices.Select(v => new Vector2(v[10], v[11])).ToArray());
        for (int i = 0; i < 24; i += 3) (sourceIndices[i + 1], sourceIndices[i + 2]) = (sourceIndices[i + 2], sourceIndices[i + 1]);
        Indices = Array.AsReadOnly(sourceIndices);
        Layers = Array.AsReadOnly(root.GetProperty("Layers").EnumerateArray().Select(x => new IndraReadyLayer(x)).ToArray());
    }
    private static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static Vector3 ReadVector(JsonElement value) => new(value.GetProperty("x").GetSingle(), value.GetProperty("y").GetSingle(), value.GetProperty("z").GetSingle());
    internal static Vector3 ReadArrayVector(JsonElement value) => new(value[0].GetSingle(), value[1].GetSingle(), value[2].GetSingle());
    internal static Quaternion ReadQuaternion(JsonElement value) => Quaternion.Normalize(new(value[0].GetSingle(), value[1].GetSingle(), value[2].GetSingle(), value[3].GetSingle()));
    internal static float Constant(JsonElement value)
    {
        if (value.GetProperty("minMaxState").GetInt32() != 0) throw new InvalidDataException("indra_ready_nonconstant");
        return value.GetProperty("scalar").GetSingle();
    }
    internal static Quaternion Euler(Vector3 radians) => Quaternion.Normalize(
        Quaternion.CreateFromAxisAngle(Vector3.UnitY, radians.Y) *
        Quaternion.CreateFromAxisAngle(Vector3.UnitX, radians.X) *
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, radians.Z));
    internal static Vector3 Reflect(Vector3 value) => new(value.X, value.Y, -value.Z);
    internal static Quaternion Reflect(Quaternion value) => Quaternion.Normalize(new(-value.X, -value.Y, value.Z, value.W));
}

public sealed class IndraReadyLayer
{
    public string Name { get; }
    public Quaternion UnityEmitterRotation { get; }
    public Quaternion UnityShapeRotation { get; }
    public Vector3 StartRotationRadians { get; }
    public Vector3 AngularVelocityRadians { get; }
    public Vector3 WorldForce { get; }
    public Vector3 StartSize { get; }
    public float Radius { get; }
    public float RadiusThickness { get; }
    public float ConeAngleDegrees { get; }
    public float StartSpeed { get; }
    public UnitySourceCurve SizeCurve { get; }
    internal IndraReadyLayer(JsonElement layer)
    {
        Name = layer.GetProperty("Name").GetString()!;
        Quaternion q = Quaternion.Identity;
        foreach (var t in layer.GetProperty("TransformChain").EnumerateArray())
        {
            if (IndraReadySourceData.ReadArrayVector(t.GetProperty("Position")) != Vector3.Zero ||
                IndraReadySourceData.ReadArrayVector(t.GetProperty("Scale")) != Vector3.One)
                throw new InvalidDataException("indra_ready_transform_domain");
            q = Quaternion.Normalize(q * IndraReadySourceData.ReadQuaternion(t.GetProperty("Rotation")));
        }
        UnityEmitterRotation = q;
        var initial = layer.GetProperty("InitialModule");
        float C(string name) => IndraReadySourceData.Constant(initial.GetProperty(name));
        StartSize = new(C("startSize"), C("startSizeY"), C("startSizeZ"));
        StartRotationRadians = new(C("startRotationX"), C("startRotationY"), C("startRotation"));
        StartSpeed = C("startSpeed");
        var shape = layer.GetProperty("ShapeModule");
        Radius = shape.GetProperty("radius").GetProperty("value").GetSingle();
        RadiusThickness = shape.GetProperty("radiusThickness").GetSingle();
        ConeAngleDegrees = shape.GetProperty("angle").GetSingle();
        UnityShapeRotation = IndraReadySourceData.Euler(IndraReadySourceData.ReadVector(shape.GetProperty("m_Rotation")) * (MathF.PI / 180));
        var rotation = layer.GetProperty("RotationModule");
        AngularVelocityRadians = new(IndraReadySourceData.Constant(rotation.GetProperty("x")),
            IndraReadySourceData.Constant(rotation.GetProperty("y")), IndraReadySourceData.Constant(rotation.GetProperty("curve")));
        var force = layer.GetProperty("ForceModule");
        WorldForce = new(IndraReadySourceData.Constant(force.GetProperty("x")),
            IndraReadySourceData.Constant(force.GetProperty("y")), IndraReadySourceData.Constant(force.GetProperty("z")));
        var curve = layer.GetProperty("SizeModule").GetProperty("curve");
        SizeCurve = new UnitySourceCurve(curve.GetProperty("maxCurve").GetProperty("m_Curve").EnumerateArray().Select(k =>
            new UnitySourceCurve.Key(k.GetProperty("time").GetDouble(), k.GetProperty("value").GetDouble(),
                k.GetProperty("inSlope").GetDouble(), k.GetProperty("outSlope").GetDouble(), k.GetProperty("weightedMode").GetInt32(),
                k.GetProperty("inWeight").GetDouble(), k.GetProperty("outWeight").GetDouble())), curve.GetProperty("scalar").GetDouble());
    }
}
