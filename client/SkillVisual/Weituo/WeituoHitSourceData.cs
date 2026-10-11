using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.SkillVisual.Weituo;

// Exact GS38/client11072 hit-only profile. No receipt or combat interpretation.
public sealed class WeituoHitSourceData
{
    public const string Root="SkillVisual/Weituo/Source/",EffectName="sfx_sl_skr3008_hit",HitSocket="$hit/0";
    public const string ProfileSha256="5c513fbcd035795fcb22292c5552ae674d47f44e11f71907a63b9100226d4d0e";
    public sealed record MeshData(string Name,string Guid,Vector3[] Vertices,Vector3[] Normals,Vector2[] Uvs,int[] Indices);
    public sealed record MaterialData(string Guid,string TextureGuid,Vector2 UvScale,Vector2 UvOffset,Vector4 Tint);
    public sealed record TextureData(string Guid,string Name,string Sha256,int Bytes,int Width,int Height);
    public sealed record Layer(string Id,Vector3 Position,Quaternion Rotation,Vector3 Scale,Vector3 StartSize,
        Vector3 ShapePosition,Quaternion ShapeRotation,Vector3 ShapeScale,string MeshGuid,string MaterialGuid,
        UnitySourceCurve? Size,WeituoHitTimeline.Definition Clock);
    public IReadOnlyList<Layer> Layers {get;}
    public IReadOnlyList<MeshData> Meshes {get;}
    public IReadOnlyList<MaterialData> Materials {get;}
    public IReadOnlyList<TextureData> Textures {get;}
    public static WeituoHitSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length>1_500_000||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=ProfileSha256)throw new InvalidDataException("weituo_hit_profile_digest");
        using var doc=JsonDocument.Parse(bytes);return new(doc.RootElement);
    }
    private WeituoHitSourceData(JsonElement root)
    {
        if(root.GetProperty("Version").GetInt32()!=1||root.GetProperty("UnitySpellId").GetInt32()!=11072||root.GetProperty("GsDisplayJoinId").GetInt32()!=38||
            root.GetProperty("Effect").GetString()!=EffectName||root.GetProperty("HitSocket").GetString()!=HitSocket||root.GetProperty("EffectDuration").GetDouble()!=1.5)
            throw new InvalidDataException("weituo_hit_profile_identity");
        Meshes=root.GetProperty("Meshes").EnumerateArray().Select(m=>
        {
            var a=m.GetProperty("Vertices").EnumerateArray().ToArray();var indices=m.GetProperty("Indices").EnumerateArray().Select(i=>i.GetInt32()).ToArray();
            if(a.Length is <1 or >66||a.Any(x=>x.GetArrayLength()!=12||x.EnumerateArray().Any(n=>!float.IsFinite(n.GetSingle())))||indices.Length%3!=0||indices.Any(i=>i<0||i>=a.Length))throw new InvalidDataException("weituo_hit_mesh_shape");
            for(int i=0;i<indices.Length;i+=3)(indices[i+1],indices[i+2])=(indices[i+2],indices[i+1]);
            return new MeshData(m.GetProperty("Name").GetString()!,m.GetProperty("Guid").GetString()!,a.Select(x=>new Vector3(x[0].GetSingle(),x[1].GetSingle(),-x[2].GetSingle())).ToArray(),
                a.Select(x=>new Vector3(x[3].GetSingle(),x[4].GetSingle(),-x[5].GetSingle())).ToArray(),a.Select(x=>new Vector2(x[10].GetSingle(),x[11].GetSingle())).ToArray(),indices);
        }).ToArray();
        if(!Meshes.Select(m=>(m.Vertices.Length,m.Indices.Length)).SequenceEqual(new[]{(16,39),(24,36),(66,66)}))throw new InvalidDataException("weituo_hit_three_original_meshes");
        Materials=root.GetProperty("Materials").EnumerateArray().Select(m=>
        {
            var props=m.GetProperty("Raw").GetProperty("m_SavedProperties");var tex=props.GetProperty("m_TexEnvs").EnumerateArray().Single(x=>x.TryGetProperty("_MainTex",out _)).GetProperty("_MainTex");
            Vector4 tint=Vector4.One;var colors=props.GetProperty("m_Colors");
            if(colors.ValueKind==JsonValueKind.Array)foreach(var c in colors.EnumerateArray())if(c.TryGetProperty("_Color",out var v))tint=new(v.GetProperty("r").GetSingle(),v.GetProperty("g").GetSingle(),v.GetProperty("b").GetSingle(),v.GetProperty("a").GetSingle());
            return new MaterialData(m.GetProperty("Guid").GetString()!,m.GetProperty("TextureGuid").GetString()!,Pair(tex.GetProperty("m_Scale")),Pair(tex.GetProperty("m_Offset")),tint);
        }).ToArray();
        Textures=root.GetProperty("Textures").EnumerateArray().Select(t=>new TextureData(t.GetProperty("Guid").GetString()!,t.GetProperty("Name").GetString()!,
            t.GetProperty("Sha256").GetString()!,t.GetProperty("Bytes").GetInt32(),t.GetProperty("Width").GetInt32(),t.GetProperty("Height").GetInt32())).ToArray();
        Layers=root.GetProperty("Layers").EnumerateArray().Select((p,index)=>
        {
            int capacity=p.GetProperty("Capacity").GetInt32();var raw=p.GetProperty("RawParticleSystem");
            if(capacity!=(index==0?0:1)||raw.GetProperty("moveWithTransform").GetInt32()!=0||raw.GetProperty("scalingMode").GetInt32()!=1||raw.GetProperty("looping").GetInt32()!=0)
                throw new InvalidDataException("weituo_hit_layer_source_contract");
            if(capacity>0&&(raw.GetProperty("TrailModule").GetProperty("enabled").GetInt32()!=0||raw.GetProperty("UVModule").GetProperty("enabled").GetInt32()!=0||
                raw.GetProperty("ShapeModule").GetProperty("type").GetInt32()!=4||raw.GetProperty("ShapeModule").GetProperty("alignToDirection").GetInt32()!=0))
                throw new InvalidDataException("weituo_hit_unimplemented_module");
            var initial=raw.GetProperty("InitialModule");
            var serializedSize=V(p.GetProperty("StartSize"));
            // Unity InitialModuleUI only enables Y/Z for size3D. Disabled serialized
            // values remain provenance but must not stretch the scalar-size layers.
            var effectiveSize=initial.GetProperty("size3D").GetInt32()==1?serializedSize:new Vector3(serializedSize.X);
            if(capacity>0&&initial.GetProperty("rotation3D").GetInt32()!=1)throw new InvalidDataException("weituo_hit_rotation3d_contract");
            var clock=new WeituoHitTimeline.Definition(p.GetProperty("Delay").GetDouble(),p.GetProperty("Duration").GetDouble(),p.GetProperty("Lifetime").GetDouble(),capacity,
                p.GetProperty("Rate").GetDouble(),p.GetProperty("BurstCount").GetInt32(),V(p.GetProperty("StartRotationRadians")),V(p.GetProperty("AngularVelocityRadians")),
                p.GetProperty("SourceSeed").GetUInt32(),p.GetProperty("AutoRandomSeed").GetBoolean(),p.GetProperty("ShapeRadius").GetDouble(),p.GetProperty("ShapeRadiusThickness").GetDouble(),p.GetProperty("ShapeArcMode").GetInt32());
            return new Layer(p.GetProperty("Id").GetString()!,Reflect(V(p.GetProperty("Position"))),ReflectQ(p.GetProperty("Rotation")),V(p.GetProperty("Scale")),effectiveSize,
                Reflect(V(p.GetProperty("ShapePosition"))),ReflectQ(EulerZxy(V(p.GetProperty("ShapeRotationDegrees"))*(MathF.PI/180))),V(p.GetProperty("ShapeScale")),
                p.GetProperty("MeshGuid").GetString()!,p.GetProperty("MaterialGuid").GetString()!,capacity==0?null:UnitySourceCurve.Read(p.GetProperty("SizeCurve")),clock);
        }).ToArray();
        if(Layers.Count!=8||Materials.Count!=3||Textures.Count!=3||Layers.Skip(1).Any(l=>!Meshes.Any(m=>m.Guid==l.MeshGuid)||!Materials.Any(m=>m.Guid==l.MaterialGuid)))
            throw new InvalidDataException("weituo_hit_complete_source_layers");
    }
    public static Vector3 Reflect(Vector3 v)=>new(v.X,v.Y,-v.Z);
    private static Vector3 V(JsonElement a)=>new(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());
    private static Vector2 Pair(JsonElement a)=>new(a.GetProperty("x").GetSingle(),a.GetProperty("y").GetSingle());
    private static Quaternion ReflectQ(JsonElement q)=>Quaternion.Normalize(new(-q[0].GetSingle(),-q[1].GetSingle(),q[2].GetSingle(),q[3].GetSingle()));
    public static Quaternion ReflectQ(Quaternion q)=>Quaternion.Normalize(new(-q.X,-q.Y,q.Z,q.W));
    // NEW explicit mesh-particle rotation convention; not Unity native PRNG or pixel parity.
    public static Quaternion EulerZxy(Vector3 radians)=>Quaternion.Normalize(Quaternion.CreateFromAxisAngle(Vector3.UnitY,radians.Y)*Quaternion.CreateFromAxisAngle(Vector3.UnitX,radians.X)*Quaternion.CreateFromAxisAngle(Vector3.UnitZ,radians.Z));
}
