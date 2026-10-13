using System.Numerics;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Wubu;

/// <summary>Bounded four-renderer sfx_ks_hit profile. Digests remain offline QA only.</summary>
public sealed partial class WubuHitSourceData
{
    public const string Root="SkillVisual/Wubu/Source/", ProfileName="wubu-hit-source.json", EffectName="sfx_ks_hit", HitSocket="$hit/1";
    public const double RootDuration=1.5;
    public sealed record MeshData(Vector3[] Vertices,Vector3[] Normals,Vector2[] Uvs,int[] Indices);
    public sealed record MaterialData(string Name,string TextureName,Vector2 UvScale,Vector2 UvOffset,Vector4 Tint);
    public sealed record Layer(string Id,string Name,Vector3 Position,Quaternion Rotation,Vector3 Scale,
        int RenderMode,int Alignment,int SortingOrder,float LengthScale,float MaximumScreenSize,
        Vector3 StartSize,Vector3 StartRotationRadians,UnitySourceCurve? Size,UnitySourceCurve? Frame,
        int TilesX,int TilesY,int Row,string MaterialName,WubuHitTimeline.Definition Clock,JsonElement Original);
    public MeshData Mesh {get;}
    public IReadOnlyList<Layer> Layers {get;}
    public IReadOnlyList<MaterialData> Materials {get;}
    private static readonly string[] MaterialNames=["yan_01_add_5","flashd_01_add_3","flashd_02_add_3","light_190_add_retiling_1"];
    private static readonly string[] TextureNames=["yan_01_14.png","flashd_01_3.png","flashd_02_3.png","light_190_1.png"];
    public static WubuHitSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >2_000_000)throw new InvalidDataException("wubu_hit_profile_size");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=48});return new(doc.RootElement);
    }
    private WubuHitSourceData(JsonElement root)
    {
        if(root.GetProperty("Version").GetInt32()!=1||root.GetProperty("Effect").GetString()!=EffectName||
            root.GetProperty("HitSocket").GetString()!=HitSocket||D(root,"Duration")!=RootDuration)
            throw new InvalidDataException("wubu_hit_profile_identity");
        var m=root.GetProperty("Mesh");var a=m.GetProperty("Vertices");var idx=m.GetProperty("Indices");
        if(m.GetProperty("Name").GetString()!="GeoSphere001_14"||a.GetArrayLength() is <1 or >4096||
            idx.GetArrayLength() is <3 or >24000||idx.GetArrayLength()%3!=0)throw new InvalidDataException("wubu_mesh_bounds");
        var vertices=new List<Vector3>();var normals=new List<Vector3>();var uvs=new List<Vector2>();
        foreach(var row in a.EnumerateArray())
        {
            if(row.GetArrayLength()!=12)throw new InvalidDataException("wubu_mesh_vertex_layout");
            var f=row.EnumerateArray().Select(x=>Finite(x.GetSingle())).ToArray();
            vertices.Add(new(f[0],f[1],-f[2]));normals.Add(new(f[3],f[4],-f[5]));uvs.Add(new(f[10],f[11]));
        }
        var indices=idx.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        if(indices.Any(x=>x<0||x>=vertices.Count))throw new InvalidDataException("wubu_mesh_index");
        for(int n=0;n<indices.Length;n+=3)(indices[n+1],indices[n+2])=(indices[n+2],indices[n+1]);
        Mesh=new(vertices.ToArray(),normals.ToArray(),uvs.ToArray(),indices);
        var materialElements=root.GetProperty("Materials");if(materialElements.GetArrayLength()!=4)throw new InvalidDataException("wubu_material_count");
        Materials=Array.AsReadOnly(materialElements.EnumerateArray().Select((e,i)=>
        {
            if(e.GetProperty("Name").GetString()!=MaterialNames[i]||e.GetProperty("TextureName").GetString()!=TextureNames[i])
                throw new InvalidDataException("wubu_material_filename");
            var raw=e.GetProperty("Raw");if(raw.GetProperty("m_Shader").GetProperty("guid").GetString()!="90273b91ae034497a243136ba05af062")
                throw new InvalidDataException("wubu_original_shader");
            var props=raw.GetProperty("m_SavedProperties");var tex=props.GetProperty("m_TexEnvs").EnumerateArray().Single().GetProperty("_MainTex");
            Vector4 tint=Vector4.One;
            foreach(var color in props.GetProperty("m_Colors").EnumerateArray())if(color.TryGetProperty("_Color",out var c))
                tint=new(F(c,"r"),F(c,"g"),F(c,"b"),F(c,"a"));
            return new MaterialData(MaterialNames[i],TextureNames[i],Pair(tex.GetProperty("m_Scale")),Pair(tex.GetProperty("m_Offset")),tint);
        }).ToArray());
        var layerElements=root.GetProperty("Layers");if(layerElements.GetArrayLength()!=4)throw new InvalidDataException("wubu_four_layers");
        Layers=Array.AsReadOnly(layerElements.EnumerateArray().Select((e,i)=>ReadLayer(e,i)).ToArray());
    }
    private static Layer ReadLayer(JsonElement e,int index)
    {
        var p=e.GetProperty("ParticleSystem");var initial=p.GetProperty("InitialModule");var shape=p.GetProperty("ShapeModule");
        var r=e.GetProperty("Renderer");var t=e.GetProperty("Transform");var em=p.GetProperty("EmissionModule");
        var expected=index switch{0=>new[]{4,2,10,19},1=>new[]{0,0,1,19},2=>new[]{0,0,1,19},_=>new[]{1,0,20,0}};
        if(r.GetProperty("m_Enabled").GetInt32()!=1||r.GetProperty("m_RenderMode").GetInt32()!=expected[0]||
            r.GetProperty("m_RenderAlignment").GetInt32()!=expected[1]||initial.GetProperty("maxNumParticles").GetInt32()!=expected[2]||
            shape.GetProperty("type").GetInt32()!=expected[3]||p.GetProperty("moveWithTransform").GetInt32()!=0||
            p.GetProperty("scalingMode").GetInt32()!=1||p.GetProperty("looping").GetInt32()!=0||D(p,"simulationSpeed")!=1||
            Scalar(p.GetProperty("startDelay"))!=0||D(p,"lengthInSec")!=.2||p.GetProperty("autoRandomSeed").GetInt32()!=1||
            r.GetProperty("m_SortingLayerID").GetInt32()!=0||r.GetProperty("m_SortMode").GetInt32()!=0||
            V(r.GetProperty("m_Pivot"))!=Vector3.Zero||V(r.GetProperty("m_Flip"))!=Vector3.Zero||
            D(r,"m_CameraVelocityScale")!=0||D(r,"m_VelocityScale")!=0||D(r,"m_MinParticleSize")!=0||D(r,"m_MaxParticleSize")!=.5)
            throw new InvalidDataException("wubu_layer_contract");
        var allowed=new HashSet<string>{"InitialModule","ShapeModule","EmissionModule","ColorModule"};
        if(index<3)allowed.Add("SizeModule");if(index==0)allowed.Add("UVModule");
        foreach(var property in p.EnumerateObject())if(property.Name.EndsWith("Module",StringComparison.Ordinal)&&
            property.Value.GetProperty("enabled").GetInt32()!=(allowed.Contains(property.Name)?1:0))throw new InvalidDataException("wubu_unsupported_module");
        if(V(shape.GetProperty("m_Position"))!=Vector3.Zero||V(shape.GetProperty("m_Rotation"))!=Vector3.Zero||
            V(shape.GetProperty("m_Scale"))!=Vector3.One||shape.GetProperty("alignToDirection").GetInt32()!=0||
            D(shape,"randomDirectionAmount")!=0||D(shape,"sphericalDirectionAmount")!=0||D(shape,"randomPositionAmount")!=0||
            shape.GetProperty("m_Sprite").GetProperty("fileID").GetInt64()!=0||
            shape.GetProperty("m_Texture").GetProperty("fileID").GetInt64()!=0||D(shape,"radiusThickness")!=1||
            Scalar(initial.GetProperty("gravityModifier"))!=0||Scalar(em.GetProperty("rateOverDistance"))!=0||
            Scalar(em.GetProperty("rateOverTime"))!=10)throw new InvalidDataException("wubu_shape_or_emission");
        int bursts=em.GetProperty("m_BurstCount").GetInt32(),burstCount=0;
        if(bursts!=(index==3?1:0)||em.GetProperty("m_Bursts").GetArrayLength()!=bursts)throw new InvalidDataException("wubu_burst_count");
        if(bursts==1)
        {
            var b=em.GetProperty("m_Bursts")[0];burstCount=(int)Scalar(b.GetProperty("countCurve"));
            if(burstCount!=10||D(b,"time")!=0||D(b,"probability")!=1||b.GetProperty("cycleCount").GetInt32()!=1)
                throw new InvalidDataException("wubu_burst_contract");
        }
        var size=initial.GetProperty("startSize");float minSize,maxSize;Vector3 startSize;
        if(index==3)
        {
            if(size.GetProperty("minMaxState").GetInt32()!=3||initial.GetProperty("size3D").GetInt32()!=0)throw new InvalidDataException("wubu_spark_size_mode");
            minSize=F(size,"minScalar");maxSize=F(size,"scalar");startSize=Vector3.One;
            if(minSize<=0||maxSize<minSize||maxSize>1)throw new InvalidDataException("wubu_random_size_bounds");
        }
        else
        {
            if(initial.GetProperty("size3D").GetInt32()!=1)throw new InvalidDataException("wubu_size3d");
            startSize=new((float)Scalar(size),(float)Scalar(initial.GetProperty("startSizeY")),(float)Scalar(initial.GetProperty("startSizeZ")));
            minSize=maxSize=1;
        }
        var rotation=new Vector3((float)Scalar(initial.GetProperty("startRotationX")),(float)Scalar(initial.GetProperty("startRotationY")),(float)Scalar(initial.GetProperty("startRotation")));
        if(initial.GetProperty("rotation3D").GetInt32()!=(index==0?1:0)||Scalar(initial.GetProperty("startSpeed"))!=(index==3?2:0))throw new InvalidDataException("wubu_rotation_speed");
        UnitySourceCurve? sizeCurve=null,frame=null;int tilesX=1,tilesY=1,row=0;
        if(index<3)
        {var module=p.GetProperty("SizeModule");if(module.GetProperty("separateAxes").GetInt32()!=0)throw new InvalidDataException("wubu_size_axes");sizeCurve=Curve(module.GetProperty("curve"));}
        if(index==0)
        {
            var uv=p.GetProperty("UVModule");tilesX=uv.GetProperty("tilesX").GetInt32();tilesY=uv.GetProperty("tilesY").GetInt32();row=uv.GetProperty("rowIndex").GetInt32();
            if(tilesX!=4||tilesY!=3||row!=0||uv.GetProperty("mode").GetInt32()!=0||uv.GetProperty("timeMode").GetInt32()!=0||
                uv.GetProperty("animationType").GetInt32()!=1||uv.GetProperty("rowMode").GetInt32()!=0||D(uv,"cycles")!=1||
                Scalar(uv.GetProperty("startFrame"))!=0||D(uv,"flipU")!=0||D(uv,"flipV")!=0)throw new InvalidDataException("wubu_uv_mode");
            frame=Curve(uv.GetProperty("frameOverTime"));
        }
        double radius=index==3?D(shape.GetProperty("radius"),"value"):0;
        if(index==3&&radius!=.22)throw new InvalidDataException("wubu_sphere_radius");
        if(e.GetProperty("MaterialName").GetString()!=MaterialNames[index])throw new InvalidDataException("wubu_layer_material");
        var clock=new WubuHitTimeline.Definition(0,.2,Scalar(initial.GetProperty("startLifetime")),expected[2],10,burstCount,expected[3],radius,minSize,maxSize,index==3?2:0);
        var q=t.GetProperty("m_LocalRotation");var rotationQ=Quaternion.Normalize(new Quaternion(-F(q,"x"),-F(q,"y"),F(q,"z"),F(q,"w")));
        var scale=V(t.GetProperty("m_LocalScale"));if(scale.X<=0||scale.Y<=0||scale.Z<=0||scale.Length()>20)throw new InvalidDataException("wubu_scale_bounds");
        if(V(t.GetProperty("m_LocalPosition"))!=Vector3.Zero||!float.IsFinite(rotationQ.LengthSquared())||rotationQ.LengthSquared()<.99f||!FiniteVector(startSize)||startSize.Length()>200)
            throw new InvalidDataException("wubu_transform_bounds");
        return new(e.GetProperty("Id").GetString()!,e.GetProperty("Name").GetString()!,Reflect(V(t.GetProperty("m_LocalPosition"))),rotationQ,scale,
            expected[0],expected[1],r.GetProperty("m_SortingOrder").GetInt32(),F(r,"m_LengthScale"),F(r,"m_MaxParticleSize"),startSize,rotation,
            sizeCurve,frame,tilesX,tilesY,row,MaterialNames[index],clock,e.Clone());
    }
    private static UnitySourceCurve Curve(JsonElement curve)
    {
        if(curve.GetProperty("minMaxState").GetInt32()!=1)throw new InvalidDataException("wubu_curve_mode");
        return new(curve.GetProperty("maxCurve").GetProperty("m_Curve").EnumerateArray().Select(k=>new UnitySourceCurve.Key(
            D(k,"time"),D(k,"value"),D(k,"inSlope"),D(k,"outSlope"),k.GetProperty("weightedMode").GetInt32(),D(k,"inWeight"),D(k,"outWeight"))),D(curve,"scalar"));
    }
    private static double Scalar(JsonElement x){if(x.GetProperty("minMaxState").GetInt32()!=0)throw new InvalidDataException("wubu_constant_mode");return D(x,"scalar");}
    private static double D(JsonElement x,string key){double v=x.GetProperty(key).GetDouble();if(!double.IsFinite(v))throw new InvalidDataException("wubu_nonfinite");return v;}
    private static float F(JsonElement x,string key)=>Finite(x.GetProperty(key).GetSingle());
    private static float Finite(float x)=>float.IsFinite(x)?x:throw new InvalidDataException("wubu_nonfinite");
    private static Vector3 V(JsonElement x)=>new(F(x,"x"),F(x,"y"),F(x,"z"));
    private static Vector2 Pair(JsonElement x)=>new(F(x,"x"),F(x,"y"));
    internal static bool FiniteVector(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
    internal static Vector3 Reflect(Vector3 v)=>new(v.X,v.Y,-v.Z);
}
