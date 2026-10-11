using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using NVector=System.Numerics.Vector3;
using NQuaternion=System.Numerics.Quaternion;
namespace Jianxia2.Client.SkillVisual.Weituo;

// Standalone hit-only preview owns its real10025 model and raw hit/0 socket.
// It has no ActorView, Saved receipt, HP, gameplay RNG, damage or borrowed39 profile.
public partial class WeituoHitPreview:Node3D
{
    private sealed record Particle(int Layer,Node3D Emitter,MeshInstance3D Node,ShaderMaterial Material);
    private readonly WeituoHitTimeline _timeline=new();
    private readonly List<Particle> _particles=[];
    private readonly Dictionary<string,ArrayMesh> _meshes=[];
    private readonly Dictionary<string,ImageTexture> _textures=[];
    private readonly List<ShaderMaterial> _materials=[];
    private WeituoHitSourceData? _data;
    private Node3D? _model,_socket,_effect;
    private Shader? _shader;
    private bool _exited;
    private long _attemptedOwner;
    public bool AutomaticAdvance {get;set;}=true;
    public long LogicalOwner=>_attemptedOwner;
    public double Age=>_timeline.Age;
    public bool Active=>_timeline.Active;
    public bool Finished=>_attemptedOwner>0&&!Active;
    public int ActiveNodeCount=>(Valid(_model)?1:0)+(Valid(_effect)?1:0);
    public int AllocatedParticleCount=>_particles.Count;
    public int VisibleCount=>_particles.Count(x=>Valid(x.Node)&&x.Node.Visible);
    public string Diagnostic {get;private set;}="not_initialized";
    internal Node3D? ModelForInspection=>_model;
    internal Node3D? SocketForInspection=>_socket;
    internal Node3D? EffectForInspection=>_effect;
    internal IReadOnlyList<WeituoHitTimeline.Sample> Samples=>_timeline.Samples;
    internal IEnumerable<(int Layer,MeshInstance3D Node,ShaderMaterial Material)> DisplaysForInspection=>_particles.Select(x=>(x.Layer,x.Node,x.Material));
    internal const string ShaderCode="""
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        uniform vec4 original_texture_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_tint : source_color=vec4(1.0);
        void fragment(){vec2 uv=UV*original_texture_st.xy+original_texture_st.zw;
            vec4 c=texture(original_texture,vec2(uv.x,1.0-uv.y))*original_tint;ALBEDO=c.rgb;ALPHA=c.a;}
        """;
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private static IEnumerable<Node> Descendants(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var d in Descendants(child))yield return d;}
    private static Vector3 V(NVector n)=>new(n.X,n.Y,n.Z);
    private static Quaternion Q(NQuaternion q)=>new(q.X,q.Y,q.Z,q.W);
    public bool Begin(long owner,uint previewSeed)
    {
        if(_exited||!Valid(this)||owner<=_attemptedOwner)return false;
        _attemptedOwner=owner;_timeline.Retire(_timeline.Owner);ClearOwned();
        try
        {
            string project=ProjectSettings.GlobalizePath("res://");
            _data=WeituoHitSourceData.Parse(AssetFile.Read(project,WeituoHitSourceData.Root+"weituo-hit-source.json",default,1_500_000));
            if(!_timeline.Begin(owner,_data.Layers.Select(l=>l.Clock),previewSeed))throw new InvalidDataException("weituo_hit_timeline_begin");
            NoviceHuntingAssets.Verify(project,default);
            _model=SourceModelLoader.Instantiate(NoviceHuntingAssets.Model)??throw new InvalidDataException("weituo_hit_original10025_load");AddChild(_model);
            if(!SourceModelLoader.HasExactLoadedSource(_model,NoviceHuntingAssets.Model,NoviceHuntingAssets.Files))throw new InvalidDataException("weituo_hit_original10025_loader");
            var slots=Descendants(_model).OfType<Node3D>().Where(n=>n.Name=="0"&&n.GetParent()?.Name=="$hit").ToArray();
            if(slots.Length!=1)throw new InvalidDataException("weituo_hit_original_hit0_count");_socket=slots[0];
            if(_socket.Position!=new Vector3(0,.0076f,-.0255f)||_socket.Scale!=Vector3.One)throw new InvalidDataException("weituo_hit_original_hit0_transform");
            // HealthComponent's literal '|0' addresses this child and resets world rotation.
            _socket.GlobalBasis=Basis.Identity;
            _effect=new Node3D{Name="WeituoOriginalHit",Transform=Transform3D.Identity};_socket.AddChild(_effect);_effect.GlobalBasis=Basis.Identity;
            _shader=new Shader{Code=ShaderCode};
            foreach(var m in _data.Meshes)_meshes.Add(m.Guid,CreateMesh(m));
            foreach(var t in _data.Textures)
            {
                byte[] png=AssetFile.Read(project,WeituoHitSourceData.Root+t.Name,default,1_500_000);
                if(png.Length!=t.Bytes||Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant()!=t.Sha256)throw new InvalidDataException("weituo_hit_texture_digest");
                using var image=new Image();if(image.LoadPngFromBuffer(png)!=Error.Ok||image.GetWidth()!=t.Width||image.GetHeight()!=t.Height||image.GenerateMipmaps()!=Error.Ok)
                    throw new InvalidDataException("weituo_hit_texture_decode");_textures.Add(t.Guid,ImageTexture.CreateFromImage(image));
            }
            for(int i=0;i<_data.Layers.Count;i++)
            {
                var l=_data.Layers[i];if(l.Clock.Capacity==0)continue;
                var emitter=new Node3D{Name="OriginalEmitter_"+l.Id,Transform=new Transform3D(new Basis(Q(l.Rotation))*Basis.Identity.Scaled(V(l.Scale)),V(l.Position))};_effect.AddChild(emitter);
                var source=_data.Materials.Single(m=>m.Guid==l.MaterialGuid);var material=new ShaderMaterial{Shader=_shader};_materials.Add(material);
                material.SetShaderParameter("original_texture",_textures[source.TextureGuid]);material.SetShaderParameter("original_texture_st",new Vector4(source.UvScale.X,source.UvScale.Y,source.UvOffset.X,source.UvOffset.Y));
                material.SetShaderParameter("original_tint",new Color(source.Tint.X,source.Tint.Y,source.Tint.Z,source.Tint.W));
                var particle=new MeshInstance3D{Name="OriginalParticle_"+i,Mesh=_meshes[l.MeshGuid],MaterialOverride=material,TopLevel=true,Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};emitter.AddChild(particle);
                _particles.Add(new(i,emitter,particle,material));
                // Original slot1 is the disabled TrailModule's material, not a duplicate particle pass.
            }
            if(_particles.Count!=7)throw new InvalidDataException("weituo_hit_seven_layers");Apply();Diagnostic="standalone38_hit_only_NEW_seed_shape_ZXY_mips";return true;
        }
        catch(Exception e){Diagnostic="failed:"+e.Message;_timeline.Retire(owner);ClearOwned();return false;}
    }
    internal static ArrayMesh CreateMesh(WeituoHitSourceData.MeshData source)
    {
        using var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex]=source.Vertices.Select(V).ToArray();arrays[(int)Mesh.ArrayType.Normal]=source.Normals.Select(V).ToArray();
        arrays[(int)Mesh.ArrayType.TexUV]=source.Uvs.Select(v=>new Vector2(v.X,v.Y)).ToArray();arrays[(int)Mesh.ArrayType.Index]=source.Indices;
        var mesh=new ArrayMesh();mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);return mesh;
    }
    public override void _Process(double delta){if(AutomaticAdvance)Advance(LogicalOwner,delta);}
    public bool Advance(long owner,double delta)
    {
        if(_exited||!Valid(this)||owner!=_attemptedOwner||!Active||!double.IsFinite(delta)||delta<0||delta>60)return false;
        try
        {
            if(!Valid(_model)||!Valid(_socket)||!Valid(_effect)||_model!.GetParent()!=this||!_model.IsAncestorOf(_socket)||_socket!.GetParent()?.Name!="$hit"||_socket.Name!="0"||
                _socket.Position!=new Vector3(0,.0076f,-.0255f)||_effect!.GetParent()!=_socket||_effect.Position!=Vector3.Zero||!_effect.GlobalTransform.IsFinite()||
                !_effect.GlobalBasis.IsEqualApprox(Basis.Identity)||_particles.Any(p=>!Valid(p.Emitter)||!Valid(p.Node)||p.Emitter.GetParent()!=_effect||p.Node.GetParent()!=p.Emitter))
                throw new InvalidDataException("weituo_hit_owned_context_changed");
            if(!_timeline.Advance(owner,delta))return false;if(!Active){ClearOwned();return true;}Apply();return true;
        }
        catch(Exception e){Diagnostic="retired:"+e.Message;_timeline.Retire(owner);ClearOwned();return false;}
    }
    private void Apply()
    {
        foreach(var p in _particles)
        {
            var sample=_timeline.Samples[p.Layer];p.Node.Visible=sample.Visible;if(!sample.Visible)continue;
            var l=_data!.Layers[p.Layer];float size=(float)l.Size!.Sample(sample.ParticleAge/l.Clock.Lifetime);
            var orientation=Q(WeituoHitSourceData.ReflectQ(WeituoHitSourceData.EulerZxy(sample.RotationRadians)));
            var shape=new Basis(Q(l.ShapeRotation))*(V(WeituoHitSourceData.Reflect(sample.ShapePosition))*V(l.ShapeScale))+V(l.ShapePosition);
            p.Node.GlobalTransform=new Transform3D(p.Emitter.GlobalBasis.Orthonormalized()*new Basis(orientation)*Basis.Identity.Scaled(V(l.Scale*l.StartSize)*size),p.Emitter.ToGlobal(shape));
        }
    }
    public bool Retire(long owner)
    {if(_exited||!Valid(this)||owner!=_attemptedOwner||!_timeline.Retire(owner))return false;ClearOwned();return true;}
    private void ClearOwned()
    {
        foreach(var p in _particles)if(GodotObject.IsInstanceValid(p.Node)){p.Node.Visible=false;p.Node.Mesh=null;p.Node.MaterialOverride=null;}
        _particles.Clear();foreach(var n in new[]{_effect,_model})if(GodotObject.IsInstanceValid(n)&&!n!.IsQueuedForDeletion())n.QueueFree();
        _model=_socket=_effect=null;
        foreach(var m in _materials)m.Dispose();_materials.Clear();foreach(var m in _meshes.Values)m.Dispose();_meshes.Clear();foreach(var t in _textures.Values)t.Dispose();_textures.Clear();
        _shader?.Dispose();_shader=null;_data=null;
    }
    public override void _ExitTree(){_exited=true;_timeline.Exit();ClearOwned();}
}
