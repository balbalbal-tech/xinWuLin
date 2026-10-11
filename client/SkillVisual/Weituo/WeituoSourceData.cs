using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Weituo;

/// <summary>Exact male1 source clip and ready-only geometry. No GS execution admission.</summary>
public sealed class WeituoSourceData
{
    public const string Root="SkillVisual/Weituo/Source/", ClipName="skill_sl_3008_m1", EffectName="sfx_sl_skr3008_sf";
    public const string ProfileSha256="5e9c24d98093476b3612e7fa2d54a30b8cf2c3ec1509283c87d99ae2d71f86fe";
    public const string TextureSha256="9267d88ed1626905c1a3348f6c98280c32898ebfece0b2dc6ba0021d83342482";
    public const double KeyExtent=.6, SerializedStopTime=1, EffectDuration=1.5, ParticleLifetime=.3, AngularVelocity=-8.377581;
    public sealed record Track(string Path,string Kind,UnitySourceCurve[] Components)
    {
        public string BoneName=>Path.Split('/')[^1];
        public Vector3 Vector(double t)=>new((float)Components[0].Sample(t),(float)Components[1].Sample(t),(float)Components[2].Sample(t));
        public Quaternion Rotation(double t)=>Quaternion.Normalize(new(-(float)Components[0].Sample(t),-(float)Components[1].Sample(t),(float)Components[2].Sample(t),(float)Components[3].Sample(t)));
    }
    public IReadOnlyList<Track> Tracks {get;}
    public IReadOnlyList<Vector3> Vertices {get;}
    public IReadOnlyList<Vector3> Normals {get;}
    public IReadOnlyList<Vector2> Uvs {get;}
    public IReadOnlyList<int> Indices {get;}
    public Vector3 EmitterPosition {get;}
    public Quaternion EmitterRotation {get;}
    public Vector3 StartSize {get;}
    public UnitySourceCurve SizeCurve {get;}
    private static Vector3 V(JsonElement a)=>new(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());
    public static Vector3 Reflect(Vector3 a)=>new(a.X,a.Y,-a.Z);
    public static WeituoSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length>1_500_000||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=ProfileSha256)throw new InvalidDataException("weituo_profile_digest");
        using var doc=JsonDocument.Parse(bytes);return new(doc.RootElement);
    }
    private WeituoSourceData(JsonElement root)
    {
        if(root.GetProperty("Version").GetInt32()!=1||root.GetProperty("UnitySpellId").GetInt32()!=11072||root.GetProperty("Clip").GetString()!=ClipName||root.GetProperty("Effect").GetString()!=EffectName||root.GetProperty("KeyExtent").GetDouble()!=KeyExtent||root.GetProperty("SerializedStopTime").GetDouble()!=SerializedStopTime||root.GetProperty("EffectDuration").GetDouble()!=EffectDuration)throw new InvalidDataException("weituo_profile_identity");
        Tracks=root.GetProperty("Tracks").EnumerateArray().Select(t=>
        {
            string path=t.GetProperty("Path").GetString()!,kind=t.GetProperty("Kind").GetString()!;int dimensions=kind=="Rotation"?4:3;
            var keys=t.GetProperty("Keys").EnumerateArray().ToArray();
            if(kind is not ("Position" or "Rotation" or "Scale")||string.IsNullOrWhiteSpace(path))throw new InvalidDataException("weituo_track_shape");
            return new Track(path,kind,Enumerable.Range(0,dimensions).Select(i=>new UnitySourceCurve(keys.Select(k=>new UnitySourceCurve.Key(k[0].GetDouble(),k[1][i].GetDouble(),k[2][i].GetDouble(),k[3][i].GetDouble())))).ToArray());
        }).ToArray();
        if(Tracks.Count!=123||Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=123||Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=123)throw new InvalidDataException("weituo_track_coverage");
        var mesh=root.GetProperty("Mesh");var vertices=mesh.GetProperty("Vertices").EnumerateArray().ToArray();var indices=mesh.GetProperty("Indices").EnumerateArray().Select(i=>i.GetInt32()).ToArray();
        if(mesh.GetProperty("Guid").GetString()!="750175cdbac234f4c8765da542f2c2af"||vertices.Length!=48||indices.Length!=117||indices.Any(i=>i<0||i>=48)||vertices.Any(v=>v.GetArrayLength()!=12||v.EnumerateArray().Any(x=>!float.IsFinite(x.GetSingle()))))throw new InvalidDataException("weituo_mesh_shape");
        Vertices=vertices.Select(v=>new Vector3(v[0].GetSingle(),v[1].GetSingle(),-v[2].GetSingle())).ToArray();
        Normals=vertices.Select(v=>new Vector3(v[3].GetSingle(),v[4].GetSingle(),-v[5].GetSingle())).ToArray();
        Uvs=vertices.Select(v=>new Vector2(v[10].GetSingle(),v[11].GetSingle())).ToArray();
        for(int i=0;i<indices.Length;i+=3)(indices[i+1],indices[i+2])=(indices[i+2],indices[i+1]);Indices=indices;
        var ready=root.GetProperty("Ready");EmitterPosition=Reflect(V(ready.GetProperty("Position")));StartSize=V(ready.GetProperty("StartSize"));
        var q=ready.GetProperty("Rotation");EmitterRotation=Quaternion.Normalize(new(-q[0].GetSingle(),-q[1].GetSingle(),q[2].GetSingle(),q[3].GetSingle()));
        SizeCurve=UnitySourceCurve.Read(ready.GetProperty("SizeCurve"));
        if(ready.GetProperty("Lifetime").GetDouble()!=ParticleLifetime||ready.GetProperty("AngularVelocity").GetDouble()!=AngularVelocity||StartSize!=new Vector3(13,13,12))throw new InvalidDataException("weituo_ready_constants");
    }
}
