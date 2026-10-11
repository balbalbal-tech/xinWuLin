using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using NVector=System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>Original11073 meshes/textures/curves with explicitly NEW bounded particle scheduling.
/// It accepts no server HP or hits. Raw source hit/1 placement only; no35/36 anchor offset.</summary>
public partial class WenshuMeshImpact:Node3D
{
    private sealed record Particle(int Layer,Node3D Emitter,MeshInstance3D Mesh,ShaderMaterial Material);
    private readonly List<Particle> _particles=[];
    private readonly List<ShaderMaterial> _materials=[];
    private readonly Dictionary<string,ArrayMesh> _meshes=[];
    private readonly Dictionary<string,ImageTexture> _textures=[];
    private readonly List<(Node Node,Node? Parent)> _anchors=[];
    private readonly WenshuParticleTimeline _timeline=new();
    private WenshuSourceData? _data;
    private ActorView? _target;
    private Node3D? _socket;
    private Shader? _shader;
    private long _owner;
    private bool _initialized,_initializing,_exited;
    public bool Finished {get;private set;}
    public bool AutomaticAdvance {get;set;}=true;
    public double Age=>_timeline.Age;
    public string Diagnostic {get;private set;}="not_initialized";
    public int AllocatedParticleCount=>_particles.Count;
    internal IReadOnlyList<WenshuParticleTimeline.Sample> Samples=>_timeline.Samples;
    internal IEnumerable<MeshInstance3D> DisplaysForInspection=>_particles.Select(p=>p.Mesh);
    internal IEnumerable<ShaderMaterial> MaterialsForInspection=>_materials;
    public int VisibleCount=>_particles.Count(p=>GodotObject.IsInstanceValid(p.Mesh)&&p.Mesh.Visible);
    public const string PlacementPolicy="raw_source_hit1_no_anchor_compensation";
    internal const string ShaderCode="""
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        uniform vec4 original_texture_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_tint : source_color=vec4(1.0);
        void fragment() {
            // Original UV module disabled: retain source mesh UV, including negative V.
            // UV animation disabled does not disable material TRANSFORM_TEX.
            vec2 source_uv=UV*original_texture_st.xy+original_texture_st.zw;
            vec2 uv=vec2(source_uv.x,1.0-source_uv.y);
            vec2 pixel_uv=uv*vec2(textureSize(original_texture,0));
            vec2 dx=dFdx(pixel_uv),dy=dFdy(pixel_uv);
            // NEW isotropic nearest-mip selection; original Unity import bytes are not certified.
            float lambda=0.5*log2(max(max(dot(dx,dx),dot(dy,dy)),0.00000001));
            float max_lod=floor(log2(float(max(textureSize(original_texture,0).x,textureSize(original_texture,0).y))));
            vec4 c=textureLod(original_texture,uv,clamp(floor(lambda+0.5),0.0,max_lod));
            c*=original_tint; ALBEDO=c.rgb; ALPHA=c.a;
        }
        """;
    public void Initialize(WenshuSourceData data,ActorView target,long owner)
    {
        if(_exited||_initialized||_initializing||owner<=0||!GodotObject.IsInstanceValid(this)||!IsInsideTree())throw new InvalidOperationException("wenshu_impact_initialize_once");
        _target=target;_data=data;_owner=owner;
        if(!Valid(target)||target.ModelPath!="res://assets/characters/monster_10025.gltf")throw new InvalidDataException("wenshu_target_scope_not_verified");
        _socket=target.ResolveSourceSocket(WenshuSourceData.HitSocket)??throw new InvalidDataException("wenshu_hit1_missing");
        ValidateTarget();
        NoviceHuntingAssets.VerifyLoaded(target,false);
        bool ExactRoot(Node n)=>n is Node3D model&&SourceModelLoader.HasExactLoadedSource(model,NoviceHuntingAssets.Model,NoviceHuntingAssets.Files)&&model.IsAncestorOf(_socket)&&model.GetParent()?.Name=="Facing"||n.GetChildren().Any(ExactRoot);
        if(!ExactRoot(target))throw new InvalidDataException("wenshu_original_socket_asset_closure");
        _initializing=true;
        try
        {
            // Original HealthComponent resets the selected hit child and effect world rotation.
            _socket.GlobalBasis=Basis.Identity.Scaled(_socket.GlobalBasis.Scale);
            Reparent(_socket,false);Transform=Transform3D.Identity;GlobalBasis=Basis.Identity.Scaled(GlobalBasis.Scale);
            for(Node? n=_socket;n is not null&&n!=target;n=n.GetParent())_anchors.Add((n,n.GetParent()));
            _shader=new Shader{Code=ShaderCode};
            foreach(var source in data.Meshes)_meshes.Add(source.Guid,CreateMesh(source));
            _textures.Add("4c2a9b55169e1a64f99482b1b3c0a803",LoadTexture("yan_01_11.png","1e007527279f8f57460713e7c31b14d9b7fdd07806a52a8be45399535e1999c3"));
            _textures.Add("5f80aa664bb8c634fa9b1ce8004cd404",LoadTexture("罗汉阵_(光晕)_0.png","e5d6455358b5215b95ca761e59f5fffcba6034356b334e209f7e17040425dffb"));
            for(int i=0;i<data.Layers.Count;i++)
            {
                var layer=data.Layers[i];if(layer.Capacity==0)continue;
                var original=layer.Original;
                if(original.GetProperty("AllModuleRaw").GetProperty("TrailModule").GetProperty("enabled").GetInt32()!=0||
                    original.GetProperty("SimulationSpaceRaw").GetInt32()!=0||original.GetProperty("ScalingModeRaw").GetInt32()!=1||
                    original.GetProperty("ShapeRaw").GetProperty("type").GetInt32()!=4||original.GetProperty("ShapeRaw").GetProperty("radius").GetProperty("value").GetDouble()!=.06)
                    throw new InvalidDataException("wenshu_layer_unimplemented_shape_or_space");
                var emitter=new Node3D{Name="WenshuOriginalEmitter_"+layer.Id,Transform=new Transform3D(new Basis(layer.Rotation)*Basis.Identity.Scaled(layer.Scale),layer.Position)};AddChild(emitter);
                var sourceMaterial=data.Materials.Single(m=>m.Guid==layer.MaterialGuid);
                var material=new ShaderMaterial{Shader=_shader};_materials.Add(material);
                material.SetShaderParameter("original_texture",_textures[layer.MaterialGuid]);
                material.SetShaderParameter("original_texture_st",new Vector4(sourceMaterial.UvScale.X,sourceMaterial.UvScale.Y,sourceMaterial.UvOffset.X,sourceMaterial.UvOffset.Y));
                material.SetShaderParameter("original_tint",sourceMaterial.Tint);
                var mesh=new MeshInstance3D{Name="WenshuOriginalMeshParticle",Mesh=_meshes[layer.MeshGuid],MaterialOverride=material,TopLevel=true,Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
                emitter.AddChild(mesh);_particles.Add(new(i,emitter,mesh,material));
                // Renderer slot1 is TrailMaterial, not a second particle pass. Original trails are disabled.
                SourceRenderOrder.Track(mesh,0,1,3000,-emitter.GlobalPosition.Z,boundsCenter:true);
            }
            if(!_timeline.Begin(owner,data.Layers.Select(l=>new WenshuParticleTimeline.Definition(l.Delay,l.Duration,l.Lifetime,l.Capacity,l.Rate,l.BurstCount,l.Seed,l.Capacity==0?1:.06))))
                throw new InvalidDataException("wenshu_timeline_initialization");
            _initialized=true;Diagnostic=WenshuParticleTimeline.Policy;UpdateParticles();
        }
        catch{Stop();throw;}
        finally{_initializing=false;}
    }
    private void ValidateTarget()
    {
        var target=_target??throw new InvalidDataException("wenshutarget_missing");
        var socket=_socket??throw new InvalidDataException("wenshusocket_missing");
        if(!Valid(target)||!Valid(socket)||!target.IsAncestorOf(socket)||target.ModelPath!="res://assets/characters/monster_10025.gltf"||
            !ReferenceEquals(target.ResolveSourceSocket(WenshuSourceData.HitSocket),socket)||socket.GetParent() is not Node3D parent||parent.Name!="$hit"||socket.Name!="1"||
            socket.Position.DistanceTo(new Vector3(0,.0394f,0))>.00001f||!socket.GlobalTransform.IsFinite()||socket.GlobalBasis.Scale.DistanceTo(Vector3.One)>.0001f||Math.Abs(target.SourceModelScale-1)>.0001f)
            throw new InvalidDataException("wenshu_original_rabbit_hit1_changed");
        var projection=target.GetNodeOrNull<Node3D>("SourceProjectionPose");
        var facing=projection?.GetNodeOrNull<Node3D>("Facing");
        bool Unit(Basis b)=>b.Scale.DistanceTo(Vector3.One)<.0001f&&Math.Abs(b.Determinant()-1)<.0001f&&b.IsEqualApprox(b.Orthonormalized());
        if(!target.GlobalTransform.IsFinite()||!target.GlobalBasis.IsEqualApprox(Basis.Identity)||parent.Position.DistanceTo(Vector3.Zero)>.00001f||!parent.Basis.IsEqualApprox(Basis.Identity)||
            projection is null||projection.GetParent()!=target||projection.Position!=Vector3.Zero||!projection.Basis.IsEqualApprox(new Basis(Vector3.Right,-Mathf.Pi/3))||
            facing is null||facing.GetParent()!=projection||!facing.IsAncestorOf(socket)||facing.Position!=Vector3.Zero||!Unit(facing.Basis)||facing.Basis.Y.DistanceTo(Vector3.Up)>.0001f)
            throw new InvalidDataException("wenshu_rabbit_original_ancestor_changed");
    }
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override void _Process(double delta){if(AutomaticAdvance)Advance(_owner,delta);}
    public bool Advance(long owner,double delta)
    {
        if(_exited||Finished||!_initialized||owner!=_owner||!double.IsFinite(delta)||delta<0||delta>60)return false;
        try
        {
            ValidateTarget();
            if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||GetParent()!=_socket||Position!=Vector3.Zero||!GlobalTransform.IsFinite()||!GlobalBasis.IsEqualApprox(Basis.Identity)||
                _anchors.Any(a=>!Valid(a.Node)||a.Node.GetParent()!=a.Parent))throw new InvalidDataException("wenshu_target_owner_retired");
            if(!_timeline.Advance(owner,delta))return false;
            if(!_timeline.Active){Stop();return true;}
            UpdateParticles();return true;
        }
        catch(InvalidDataException e){Diagnostic="retired:"+e.Message;Stop();return false;}
    }
    private void UpdateParticles()
    {
        foreach(var p in _particles)
        {
            var sample=_timeline.Samples[p.Layer];p.Mesh.Visible=sample.Visible;if(!sample.Visible)continue;
            var layer=_data!.Layers[p.Layer];double t=Math.Clamp(sample.ParticleAge/layer.Lifetime,0,1);float size=(float)layer.Size!.Sample(t);
            var e=layer.StartRotationRadians;var n=WenshuParticleTimeline.UnityEulerZxy(new NVector(e.X,e.Y,e.Z));var q=new Quaternion(-n.X,-n.Y,n.Z,n.W).Normalized();
            var pos=sample.ShapePosition;Vector3 local=new(pos.X,pos.Y,-pos.Z);
            var basis=p.Emitter.GlobalBasis.Orthonormalized()*new Basis(q)*Basis.Identity.Scaled(layer.Scale*layer.StartSize*size);
            p.Mesh.GlobalTransform=new Transform3D(basis,p.Emitter.ToGlobal(local));
        }
    }
    public bool Retire(long owner){if(owner!=_owner||_exited||Finished)return false;Stop();return true;}
    private void Stop()
    {
        if(_exited||Finished)return;Finished=true;_timeline.Exit();
        foreach(var p in _particles)if(GodotObject.IsInstanceValid(p.Mesh)){p.Mesh.Visible=false;SourceRenderOrder.Forget(p.Mesh);}
        if(GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion())QueueFree();
    }
    public override void _ExitTree()
    {
        if(_initializing)return;
        _exited=true;Finished=true;_timeline.Exit();
        foreach(var p in _particles)
        {if(GodotObject.IsInstanceValid(p.Mesh)){SourceRenderOrder.Forget(p.Mesh);p.Mesh.Mesh=null;p.Mesh.MaterialOverride=null;}}
        foreach(var material in _materials)material.Dispose();_materials.Clear();
        _particles.Clear();foreach(var m in _meshes.Values)m.Dispose();foreach(var t in _textures.Values)t.Dispose();_shader?.Dispose();
        _meshes.Clear();_textures.Clear();_shader=null;_anchors.Clear();_data=null;_target=null;_socket=null;
        if(!IsQueuedForDeletion())QueueFree();
    }
    private static ArrayMesh CreateMesh(WenshuSourceData.SourceMesh s)
    {
        using var a=new Godot.Collections.Array();a.Resize((int)Mesh.ArrayType.Max);a[(int)Mesh.ArrayType.Vertex]=s.Vertices;a[(int)Mesh.ArrayType.Normal]=s.Normals;a[(int)Mesh.ArrayType.TexUV]=s.Uvs;a[(int)Mesh.ArrayType.Index]=s.Indices;
        var m=new ArrayMesh();try{m.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);return m;}catch{m.Dispose();throw;}
    }
    private static ImageTexture LoadTexture(string name,string hash)
    {
        byte[] bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WenshuSourceData.Root+name,CancellationToken.None,500_000);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("wenshu_texture_digest");
        using var im=new Image();if(im.LoadPngFromBuffer(bytes)!=Error.Ok||im.GenerateMipmaps()!=Error.Ok)throw new InvalidDataException("wenshu_original_texture_decode");return ImageTexture.CreateFromImage(im);
    }
}
