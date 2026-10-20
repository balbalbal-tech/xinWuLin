using System.Numerics;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Damo;

/// <summary>Closed original second layer. Its exact mesh and all motion parameters
/// match tiaodai; only burst count and source material differ.</summary>
public static class DamoGoTiaodai2SourceData
{
    public const string Profile = "damo-go-tiaodai2.json", Texture = "fx_smoke_40_1.png";
    public const int BurstCount = 1;
    public static void Validate(byte[] bytes, DamoGoSourceData data)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        ArgumentNullException.ThrowIfNull(data);
        if (bytes.Length is < 1 or > 20_000) throw new InvalidDataException("damo_go_tiaodai2_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        var root = document.RootElement;
        if (root.GetProperty("Version").GetInt32() != 1 || root.GetProperty("UnitySpellId").GetInt32() != 11038 ||
            root.GetProperty("Effect").GetString() != DamoGoSourceData.Effect || root.GetProperty("Layer").GetString() != "tiaodai2" ||
            root.GetProperty("LayerFileId").GetString() != "1303401524635136" ||
            root.GetProperty("ParticleSystemFileId").GetString() != "198415670349205086" ||
            root.GetProperty("RendererFileId").GetString() != "199838204105785228" ||
            root.GetProperty("TransformFileId").GetString() != "4409245609236273" ||
            root.GetProperty("BaseProfile").GetString() != DamoGoSourceData.Profile ||
            root.GetProperty("BaseProfileSha256").GetString() != "7510a23fa743d9c8bb96a5cd928fd74071d9ab1de795a485ca020e65501870b0" ||
            root.GetProperty("MeshGuid").GetString() != "cb61a7a22ce7dc34fa71dc487b0c5762" ||
            root.GetProperty("MaterialGuid").GetString() != "17b69659ae1d704408a37d16a7966c5c" ||
            root.GetProperty("TextureGuid").GetString() != "cc90c4c3eb0eae8468d4389d50795f97" ||
            root.GetProperty("Texture").GetString() != Texture || root.GetProperty("BurstCount").GetInt32() != BurstCount ||
            root.GetProperty("ParticleLifetime").GetSingle() != DamoGoSourceData.ParticleLifetime ||
            root.GetProperty("AngularVelocity").GetSingle() != DamoGoSourceData.AngularVelocity)
            throw new InvalidDataException("damo_go_tiaodai2_profile_identity");
        static Vector3 V(JsonElement a) => new(a[0].GetSingle(), a[1].GetSingle(), a[2].GetSingle());
        var q = root.GetProperty("Rotation");
        var original = new Quaternion(q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle(), q[3].GetSingle());
        if (DamoGoSourceData.Reflect(V(root.GetProperty("Position"))) != data.EmitterPosition ||
            V(root.GetProperty("StartSize")) != data.StartSize ||
            DamoGoSourceData.Reflect(V(root.GetProperty("LocalVelocity"))) != data.LocalVelocity ||
            original != new Quaternion(.002026337f, -.2641565f, -.94777954f, .17869328f))
            throw new InvalidDataException("damo_go_tiaodai2_motion_mismatch");
    }
}
