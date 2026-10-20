using System.Numerics;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Damo;

/// <summary>Only the original tiaodai layer, one of six visible Damo Go layers.
/// Source mesh/material/texture and deterministic burst are closed; other layers stay absent.</summary>
public sealed class DamoGoSourceData
{
    public const string Root = "SkillVisual/Damo/Source/", Profile = "damo-go-tiaodai.json", Texture = "达摩武经A_0.png";
    public const string Effect = "sfx_sl_skr1006_sf", Descriptor = "sfx_sl_skr1006_sf|true";
    public const float ParticleLifetime = .28f, EffectDuration = 1.5f, AngularVelocity = -6.283185f;
    public IReadOnlyList<Vector3> Vertices { get; }
    public IReadOnlyList<Vector3> Normals { get; }
    public IReadOnlyList<Vector2> Uvs { get; }
    public IReadOnlyList<int> Indices { get; }
    public Vector3 EmitterPosition { get; }
    public Quaternion EmitterRotation { get; }
    public Vector3 StartSize { get; }
    public Vector3 LocalVelocity { get; }
    public static Vector3 Reflect(Vector3 v) => new(v.X, v.Y, -v.Z);
    private static Vector3 V(JsonElement a) => new(a[0].GetSingle(), a[1].GetSingle(), a[2].GetSingle());
    public static DamoGoSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length is < 1 or > 100_000) throw new InvalidDataException("damo_go_profile_bytes");
        using var document = JsonDocument.Parse(bytes); return new(document.RootElement);
    }
    private DamoGoSourceData(JsonElement root)
    {
        if (root.GetProperty("Version").GetInt32() != 1 || root.GetProperty("UnitySpellId").GetInt32() != 11038 ||
            root.GetProperty("Effect").GetString() != Effect || root.GetProperty("Layer").GetString() != "tiaodai" ||
            root.GetProperty("LayerFileId").GetString() != "1396980283526611" || root.GetProperty("SupportedLayers").GetInt32() != 1 ||
            root.GetProperty("VisibleSourceLayers").GetInt32() != 6 || root.GetProperty("CasterType").GetInt32() != 0 ||
            root.GetProperty("SfxGo").GetString() != Descriptor || root.GetProperty("BurstCount").GetInt32() != 2 ||
            root.GetProperty("EffectDuration").GetSingle() != EffectDuration || root.GetProperty("ParticleLifetime").GetSingle() != ParticleLifetime ||
            root.GetProperty("AngularVelocity").GetSingle() != AngularVelocity || root.GetProperty("Texture").GetString() != Texture)
            throw new InvalidDataException("damo_go_profile_identity");
        var mesh = root.GetProperty("Mesh"); var vertices = mesh.GetProperty("Vertices").EnumerateArray().ToArray();
        var indices = mesh.GetProperty("Indices").EnumerateArray().Select(i => i.GetInt32()).ToArray();
        if (mesh.GetProperty("Guid").GetString() != "cb61a7a22ce7dc34fa71dc487b0c5762" || vertices.Length != 72 || indices.Length != 180 ||
            indices.Any(i => i < 0 || i >= 72) || vertices.Any(v => v.GetArrayLength() != 12 || v.EnumerateArray().Any(x => !float.IsFinite(x.GetSingle()))))
            throw new InvalidDataException("damo_go_mesh_shape");
        Vertices = Array.AsReadOnly(vertices.Select(v => new Vector3(v[0].GetSingle(), v[1].GetSingle(), -v[2].GetSingle())).ToArray());
        Normals = Array.AsReadOnly(vertices.Select(v => new Vector3(v[3].GetSingle(), v[4].GetSingle(), -v[5].GetSingle())).ToArray());
        Uvs = Array.AsReadOnly(vertices.Select(v => new Vector2(v[10].GetSingle(), v[11].GetSingle())).ToArray());
        for (int i = 0; i < indices.Length; i += 3) (indices[i + 1], indices[i + 2]) = (indices[i + 2], indices[i + 1]);
        Indices = Array.AsReadOnly(indices);
        EmitterPosition = Reflect(V(root.GetProperty("Position"))); StartSize = V(root.GetProperty("StartSize"));
        LocalVelocity = Reflect(V(root.GetProperty("LocalVelocity"))); var q = root.GetProperty("Rotation");
        var original = new Quaternion(q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle(), q[3].GetSingle());
        if (EmitterPosition != new Vector3(0, .1f, 0) || StartSize != new Vector3(.5f, .5f, .46f) || LocalVelocity != new Vector3(0, 0, -3.5f) ||
            original != new Quaternion(.002026337f, -.2641565f, -.94777954f, .17869328f))
            throw new InvalidDataException("damo_go_emitter_constants");
        EmitterRotation = Quaternion.Normalize(new(-original.X, -original.Y, original.Z, original.W));
    }
    public Vector3 ParticlePosition(Vector3 capturedGodotPosition, double age) => capturedGodotPosition + EmitterPosition +
        Vector3.Transform(LocalVelocity * (float)Math.Min(age, ParticleLifetime), EmitterRotation);
    public Quaternion ParticleRotation(double age) => Quaternion.Normalize(EmitterRotation *
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, AngularVelocity * (float)Math.Min(age, ParticleLifetime)));
}
