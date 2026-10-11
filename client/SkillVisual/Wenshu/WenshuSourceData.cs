using Godot;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>Original Unity11073 source data. It does not authorize GS39 or implement original GS mechanics.</summary>
public sealed class WenshuSourceData
{
    public const string ClipName="skill_sl_3007_m1", EffectName="sfx_sl_skr3007_hit", HitSocket="$hit/1";
    public const string Root="SkillVisual/Wenshu/Source/";
    public const string ProfileSha256="80362f35a6265c1844322d36e37a934f66456b222aa59ac4771c2588a966b778";
    public const double KeyExtent=.43333337, SerializedClipStopTime=1, EffectDuration=1.5;
    public sealed record Track(string Path,string Kind,UnitySourceCurve[] Components)
    {
        public string BoneName=>Path.Split('/')[^1];
        public Vector3 Vector(double t)=>new((float)Components[0].Sample(t),(float)Components[1].Sample(t),(float)Components[2].Sample(t));
        public Quaternion Rotation(double t)=>new Quaternion(-(float)Components[0].Sample(t),-(float)Components[1].Sample(t),(float)Components[2].Sample(t),(float)Components[3].Sample(t)).Normalized();
    }
    public sealed record Layer(string Id,Vector3 Position,Quaternion Rotation,Vector3 Scale,double Delay,double Duration,double Lifetime,
        int Capacity,double Rate,int BurstCount,Vector3 StartSize,Vector3 StartRotationRadians,uint Seed,string MeshGuid,string MaterialGuid,
        UnitySourceCurve? Size,JsonElement Original);
    public sealed record SourceMaterial(string Guid,string TextureGuid,Vector2 UvScale,Vector2 UvOffset,Color Tint);
    public sealed record SourceMesh(string Name,string Guid,Vector3[] Vertices,Vector3[] Normals,Vector2[] Uvs,int[] Indices);
    public IReadOnlyList<Track> Tracks {get;}
    public IReadOnlyList<Layer> Layers {get;}
    public IReadOnlyList<SourceMesh> Meshes {get;}
    public IReadOnlyList<SourceMaterial> Materials {get;}
    private WenshuSourceData(JsonElement root)
    {
        if(root.GetProperty("Version").GetInt32()!=1||root.GetProperty("UnitySpellId").GetInt32()!=11073||root.GetProperty("Clip").GetString()!=ClipName||
            root.GetProperty("Effect").GetString()!=EffectName||root.GetProperty("HitSocket").GetString()!=HitSocket||
            root.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent||root.GetProperty("SerializedClipStopTime").GetDouble()!=SerializedClipStopTime||
            root.GetProperty("EffectDuration").GetDouble()!=EffectDuration) throw new InvalidDataException("wenshu_profile_identity");
        Tracks=root.GetProperty("Tracks").EnumerateArray().Select(t=>
        {
            string path=t.GetProperty("Path").GetString()??"",kind=t.GetProperty("Kind").GetString()??"";
            int dims=kind switch {"Rotation"=>4,"Position" or "Scale"=>3,_=>0};var keys=t.GetProperty("Keys").EnumerateArray().ToArray();
            if(dims==0||string.IsNullOrWhiteSpace(path)||keys.Length is <1 or >128||keys.Any(k=>k.GetArrayLength()!=4||Enumerable.Range(1,3).Any(i=>k[i].GetArrayLength()!=dims)))throw new InvalidDataException("wenshu_track_shape");
            return new Track(path,kind,Enumerable.Range(0,dims).Select(i=>new UnitySourceCurve(keys.Select(k=>new UnitySourceCurve.Key(k[0].GetDouble(),k[1][i].GetDouble(),k[2][i].GetDouble(),k[3][i].GetDouble())))).ToArray());
        }).ToArray();
        if(Tracks.Count!=123||Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=123||Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=123)throw new InvalidDataException("wenshu_track_coverage");
        Meshes=root.GetProperty("Meshes").EnumerateArray().Select(m=>
        {
            var vv=m.GetProperty("Vertices").EnumerateArray().ToArray();var ii=m.GetProperty("Indices").EnumerateArray().Select(i=>i.GetInt32()).ToArray();
            if(vv.Any(v=>v.GetArrayLength()!=12||v.EnumerateArray().Any(x=>!float.IsFinite(x.GetSingle())))||ii.Length%3!=0||ii.Any(i=>i<0||i>=vv.Length))throw new InvalidDataException("wenshu_mesh_shape");
            // Original clockwise triangles reflected through Z need reversed indices for Godot.
            for(int i=0;i<ii.Length;i+=3)(ii[i+1],ii[i+2])=(ii[i+2],ii[i+1]);
            return new SourceMesh(m.GetProperty("Name").GetString()!,m.GetProperty("Guid").GetString()!,vv.Select(v=>new Vector3(v[0].GetSingle(),v[1].GetSingle(),-v[2].GetSingle())).ToArray(),
                vv.Select(v=>new Vector3(v[3].GetSingle(),v[4].GetSingle(),-v[5].GetSingle())).ToArray(),vv.Select(v=>new Vector2(v[10].GetSingle(),v[11].GetSingle())).ToArray(),ii);
        }).ToArray();
        if(Meshes.Count!=2||Meshes[0].Vertices.Length!=24||Meshes[0].Indices.Length!=36||Meshes[1].Vertices.Length!=66||Meshes[1].Indices.Length!=66)throw new InvalidDataException("wenshu_mesh_counts");
        Materials=root.GetProperty("Materials").EnumerateArray().Select(m=>
        {
            string guid=m.GetProperty("Name").GetString() switch {
                "yanwu_01_add_pfq_7"=>"4c2a9b55169e1a64f99482b1b3c0a803",
                "罗汉阵_(光晕)_0"=>"5f80aa664bb8c634fa9b1ce8004cd404",_=>throw new InvalidDataException("wenshu_material_identity")};
            var raw=m.GetProperty("Raw");
            if(raw.GetProperty("m_Shader").GetProperty("guid").GetString()!="90273b91ae034497a243136ba05af062")throw new InvalidDataException("wenshu_material_shader");
            var props=raw.GetProperty("m_SavedProperties");
            var tex=props.GetProperty("m_TexEnvs").EnumerateArray().Single(t=>t.TryGetProperty("_MainTex",out _)).GetProperty("_MainTex");
            Vector2 Pair(JsonElement v)=>new(v.GetProperty("x").GetSingle(),v.GetProperty("y").GetSingle());
            var scale=Pair(tex.GetProperty("m_Scale"));var offset=Pair(tex.GetProperty("m_Offset"));var tint=Colors.White;
            foreach(var item in props.GetProperty("m_Colors").EnumerateArray())if(item.TryGetProperty("_Color",out var c))
                tint=new Color(c.GetProperty("r").GetSingle(),c.GetProperty("g").GetSingle(),c.GetProperty("b").GetSingle(),c.GetProperty("a").GetSingle());
            if(!scale.IsFinite()||!offset.IsFinite()||!new[]{tint.R,tint.G,tint.B,tint.A}.All(float.IsFinite))throw new InvalidDataException("wenshu_material_finite");
            return new SourceMaterial(guid,tex.GetProperty("m_Texture").GetProperty("guid").GetString()!,scale,offset,tint);
        }).ToArray();
        if(Materials.Count!=2||Materials.Select(m=>m.Guid).Distinct().Count()!=2||Materials[0].UvScale!=new Vector2(.25f,.33333f)||Materials[1].UvScale!=Vector2.One||Materials.Any(m=>m.UvOffset!=Vector2.Zero||m.Tint!=Colors.White))throw new InvalidDataException("wenshu_material_source_contract");
        Layers=root.GetProperty("Layers").EnumerateArray().Select(p=>
        {
            int cap=p.GetProperty("Capacity").GetInt32();var rot=p.GetProperty("Rotation");var size=V(p.GetProperty("StartSize"));
            if(!p.GetProperty("Size3D").GetBoolean())size=new Vector3(size.X,size.X,size.X);
            int count=p.GetProperty("Bursts").EnumerateArray().Sum(b=>b.GetProperty("countCurve").GetProperty("scalar").GetInt32());
            string mat=cap==0?"":p.GetProperty("Materials")[0].GetProperty("guid").GetString()!;
            if(rot.GetArrayLength()!=4||rot.EnumerateArray().Any(v=>!float.IsFinite(v.GetSingle())))throw new InvalidDataException("wenshu_rotation_shape");
            var q=new Quaternion(-rot[0].GetSingle(),-rot[1].GetSingle(),rot[2].GetSingle(),rot[3].GetSingle());
            if(q.LengthSquared()<1e-12)throw new InvalidDataException("wenshu_rotation_zero");
            var layer=new Layer(p.GetProperty("Id").GetString()!,Reflect(V(p.GetProperty("Position"))),q.Normalized(),V(p.GetProperty("Scale")),
                p.GetProperty("Delay").GetDouble(),p.GetProperty("Duration").GetDouble(),p.GetProperty("Lifetime").GetDouble(),cap,p.GetProperty("Rate").GetDouble(),count,size,
                V(p.GetProperty("StartRotationRadians")),p.GetProperty("RandomSeed").GetUInt32(),p.GetProperty("MeshGuid").GetString()??"",mat,
                cap==0?null:UnitySourceCurve.Read(p.GetProperty("SizeCurve")),p.Clone());
            if(cap is <0 or >1||!new[]{layer.Delay,layer.Duration,layer.Lifetime,layer.Rate}.All(double.IsFinite)||layer.Delay<0||layer.Duration<=0||layer.Lifetime<=0||layer.Rate<0)throw new InvalidDataException("wenshu_layer_bounds");
            if(cap!=0&&(layer.Rate!=30||count!=1||p.GetProperty("UvRaw").GetProperty("enabled").GetInt32()!=0||!p.GetProperty("RendererEnabled").GetBoolean()||
                !p.GetProperty("GameObjectActive").GetBoolean()||p.GetProperty("RenderMode").GetInt32()!=4||p.GetProperty("RendererRaw").GetProperty("m_RenderAlignment").GetInt32()!=2||p.GetProperty("StartSpeed").GetDouble()!=0||layer.Seed!=613373832||p.GetProperty("AutoRandomSeed").GetBoolean()))throw new InvalidDataException("wenshu_layer_source_contract");
            return layer;
        }).ToArray();
        if(Layers.Count!=5||Layers[0].Capacity!=0||Layers.Skip(1).Any(p=>p.Capacity!=1)||!Layers.Skip(1).Select(p=>p.Lifetime).SequenceEqual(new[]{.1,.1,.3,.25}))throw new InvalidDataException("wenshu_layers_shape");
    }
    public static WenshuSourceData Parse(byte[] bytes)
    { if(bytes.Length is <1 or >1_500_000)throw new InvalidDataException("wenshu_profile_bytes");using var d=JsonDocument.Parse(bytes);return new WenshuSourceData(d.RootElement); }
    public static WenshuSourceData Load()
    {
        byte[] bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),Root+"wenshu-source.json",CancellationToken.None,1_500_000);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=ProfileSha256)throw new InvalidDataException("wenshu_source_profile_digest");
        return Parse(bytes);
    }
    internal static Vector3 V(JsonElement a)
    {if(a.GetArrayLength()!=3)throw new InvalidDataException("wenshu_vector_shape");var v=new Vector3(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());if(!v.IsFinite())throw new InvalidDataException("wenshu_vector_finite");return v;}
    internal static Vector3 Reflect(Vector3 v)=>new(v.X,v.Y,-v.Z);
}
