// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using Godot;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wenshu;
using static Jianxia2.Client.SkillVisual.Wubu.WubuEffectAssets;

namespace Jianxia2.Client.SkillVisual.Bawang;

/// <summary>Original fourth Sphere source layer only on the confirmed defender's raw hit/1.
/// NEW policies are explicitly named below. No authority, HP or damage interpretation.</summary>
public partial class BawangSphereHitEffect:Node3D
{
    public const string RenderPolicy="NEW_view_plane_billboards_signed_stretch_Vflip_half_short_viewport_edge;NEW_top_row_sheet;Local_follow";
    private sealed record Particle(int Layer,int Slot,Node3D Emitter,MeshInstance3D Node,ShaderMaterial Material);
    private readonly List<Particle> _particles=[];
    private readonly List<Node3D> _emitters=[];
    private readonly List<ShaderMaterial> _materials=[];
    private readonly List<ImageTexture> _textures=[];
    private readonly List<ArrayMesh> _meshes=[];
    private readonly List<(Node Node,Node? Parent)> _anchors=[];
    private readonly BawangSphereHitTimeline _timeline=new();
    private WubuHitSourceData? _data;
    private ActorView? _target;
    private Node3D? _socket;
    private Node? _targetParent;
    private Shader? _shader;
    private long _owner;
    private uint _targetId;
    private bool _initialized,_initializing,_exited;
    public bool Finished {get;private set;}
    public double Age=>_timeline.Age;
    public int AllocatedParticleCount=>_particles.Count;
    public int VisibleCount=>_particles.Count(p=>Valid(p.Node)&&p.Node.Visible);
    public string Diagnostic {get;private set;}="not_initialized";
    internal Node3D? SocketForInspection=>_socket;
    internal IReadOnlyList<BawangSphereHitTimeline.Sample> Samples=>_timeline.Samples;
    internal IEnumerable<(int Layer,int Slot,MeshInstance3D Node,ShaderMaterial Material)> DisplaysForInspection=>
        _particles.Select(p=>(p.Layer,p.Slot,p.Node,p.Material));
    internal IReadOnlyList<ShaderMaterial> MaterialsForInspection=>_materials;
    public void Initialize(byte[] originalProfile,ActorView target,long owner,uint seed)
    {
        if(_initialized||_exited||Finished||owner<=0||!Valid(this))throw new InvalidOperationException("wubu_hit_initialize_once");
        ArgumentNullException.ThrowIfNull(originalProfile);
        if(originalProfile.Length is <1 or >2_000_000)throw new InvalidDataException("bawang_hit_source_size");
        var data=WubuHitSourceData.Parse(originalProfile.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?originalProfile[3..]:originalProfile);
        if(data.Layers[3].Id!="198268884817056729"||data.Layers[3].Clock.ShapeType!=0||data.Layers[3].RenderMode!=1)throw new InvalidDataException("bawang_only_original_sphere");
        _initialized=true;_owner=owner;_data=data;_target=target;
        try
        {
            if(!Valid(target)||!WenshuImpactTargets.Supports(target.ModelPath))throw new InvalidDataException("wubu_hit_target_scope");
            _targetId=target.EntityId;_targetParent=target.GetParent();
            _socket=target.ResolveSourceSocket(WubuHitSourceData.HitSocket)??throw new InvalidDataException("wubu_original_hit1_missing");
            WenshuImpactTargets.Validate(target,_socket);WenshuImpactTargets.VerifyLoadedPaths(target,_socket);
            // Original HealthComponent resets the exact hit child and effect world rotation.
            _socket.GlobalBasis=Basis.Identity;
            _initializing=true;Reparent(_socket,false);Transform=Transform3D.Identity;GlobalBasis=Basis.Identity;_initializing=false;
            for(Node? n=_socket;n is not null&&n!=target;n=n.GetParent())_anchors.Add((n,n.GetParent()));
            if(!_timeline.Begin(owner,new[]{data.Layers[3].Clock},seed))throw new InvalidDataException("wubu_hit_clock");
            _shader=new Shader{Code=ShaderCode};
            var quad=CreateQuad();_meshes.Add(quad);
            foreach(var source in new[]{data.Materials[3]})
            {
                var texture=LoadTexture(source.TextureName);_textures.Add(texture);
                var material=new ShaderMaterial{Shader=_shader};_materials.Add(material);
                material.SetShaderParameter("original_texture",texture);
                material.SetShaderParameter("original_texture_st",new Vector4(source.UvScale.X,source.UvScale.Y,source.UvOffset.X,source.UvOffset.Y));
                material.SetShaderParameter("original_tint",new Color(source.Tint.X,source.Tint.Y,source.Tint.Z,source.Tint.W));
                material.SetShaderParameter("original_sheet_st",new Vector4(1,1,0,0));
                material.SetShaderParameter("original_flip_long_axis",false);
            }
            for(int layer=3;layer<4;layer++)
            {
                var l=data.Layers[layer];var emitter=new Node3D{Name="WubuOriginalEmitter_"+l.Id,
                    Transform=new Transform3D(new Basis(Q(l.Rotation))*Basis.Identity.Scaled(V(l.Scale)),V(l.Position))};
                AddChild(emitter);_emitters.Add(emitter);
            }
            foreach(var sample in _timeline.Samples)
            {
                var l=data.Layers[3];var emitter=_emitters[0];var material=_materials[0];
                var display=new MeshInstance3D{Name="WubuHitParticle_"+sample.Layer+"_"+sample.Slot,
                    Mesh=quad,MaterialOverride=material,TopLevel=true,Visible=false,
                    CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
                emitter.AddChild(display);_particles.Add(new(3,sample.Slot,emitter,display,material));
                SourceRenderOrder.Track(display,0,l.SortingOrder,3000,-emitter.GlobalPosition.Z,boundsCenter:true);
            }
            Apply();Diagnostic="original_hit1_Sphere_layer198268884817056729_only;three_Shape19_nullSprite_layers_disabled;"+BawangSphereHitTimeline.Policy+";"+RenderPolicy;
        }
        catch{_initializing=false;Retire(owner);throw;}
    }
    public bool Advance(long owner,double delta)
    {
        if(_exited||Finished||!_initialized||owner!=_owner||!double.IsFinite(delta)||delta<0||delta>BawangSphereHitTimeline.MaximumDelta)return false;
        try
        {
            // Death within this same actor life is allowed. The adapter owns entity-generation
            // cancellation; detach/replacement and ancestor tampering are also rejected here.
            if(!Valid(_target)||!Valid(_socket)||_target!.GetParent()!=_targetParent||_target.EntityId!=_targetId)
                throw new InvalidDataException("wubu_hit_target_retired");
            WenshuImpactTargets.Validate(_target,_socket!);
            if(!Valid(this)||GetParent()!=_socket||Position!=Vector3.Zero||!Basis.IsEqualApprox(Basis.Identity)||
                !GlobalTransform.IsFinite()||_anchors.Any(a=>!Valid(a.Node)||a.Node.GetParent()!=a.Parent)||
                _emitters.Any(e=>!Valid(e)||e.GetParent()!=this)||
                _particles.Any(p=>!Valid(p.Node)||p.Node.GetParent()!=p.Emitter))throw new InvalidDataException("wubu_hit_owned_context_retired");
            if(!_timeline.Advance(owner,delta))return false;
            if(!_timeline.Active){Retire(owner);return true;}
            Apply();return true;
        }
        catch(InvalidDataException error){Diagnostic="retired:"+error.Message;Retire(owner);return false;}
    }
    private void Apply()
    {
        var camera=GetViewport().GetCamera3D();
        foreach(var p in _particles)
        {
            var sample=_timeline.Samples[p.Slot];p.Node.Visible=sample.Visible;if(!sample.Visible)continue;
            var layer=_data!.Layers[p.Layer];double normalized=sample.ParticleAge/layer.Clock.Lifetime;
            float curve=layer.Size is null?1:(float)layer.Size.Sample(normalized);
            // Serialized simulationSpace0 is Local. Current source emitter/socket transformation
            // applies to the fixed local birth position plus local velocity, including later motion.
            var local=WubuHitSourceData.Reflect(sample.ShapePosition+sample.Velocity*(float)sample.ParticleAge);
            var position=p.Emitter.ToGlobal(V(local));var dimensions=V(layer.StartSize*layer.Scale)*(curve*sample.SizeMultiplier);
            if(!position.IsFinite()||!dimensions.IsFinite())throw new InvalidDataException("wubu_hit_nonfinite_sample");
            if(layer.RenderMode==4)
            {
                var rotation=Weituo.WeituoHitSourceData.ReflectQ(Weituo.WeituoHitSourceData.EulerZxy(layer.StartRotationRadians));
                p.Node.GlobalTransform=new Transform3D(p.Emitter.GlobalBasis.Orthonormalized()*new Basis(Q(rotation))*Basis.Identity.Scaled(dimensions),position);
            }
            else
            {
                if(!Valid(camera)||camera!.IsPositionBehind(position)){p.Node.Visible=false;continue;}
                var cameraBasis=camera.GlobalBasis.Orthonormalized();Vector3 right=cameraBasis.X,up=cameraBasis.Y,normal=cameraBasis.Z;
                if(layer.RenderMode==1)
                {
                    Vector3 velocity=p.Emitter.GlobalBasis.Orthonormalized()*V(WubuHitSourceData.Reflect(sample.Velocity));
                    var projected=velocity-normal*velocity.Dot(normal);
                    // NEW view-plane long axis. Degenerate projected velocity uses camera-up.
                    up=projected.LengthSquared()>1e-12f?projected.Normalized():cameraBasis.Y;
                    right=up.Cross(normal).Normalized();
                    // Preserve signed source length separately: magnitude controls extent,
                    // negative sign reverses the long-axis texture orientation. Never add velocityScale.
                    dimensions.Y*=Math.Abs(layer.LengthScale);
                    p.Material.SetShaderParameter("original_flip_long_axis",layer.LengthScale<0);
                }
                float clamp=ScreenScale(camera,position,right,up,dimensions.X,dimensions.Y,layer.MaximumScreenSize);
                if(clamp<=0){p.Node.Visible=false;continue;}
                p.Node.GlobalTransform=new Transform3D(new Basis(right*dimensions.X*clamp,up*dimensions.Y*clamp,normal),position);
            }
            if(layer.Frame is not null)
            {
                // NEW explicit raster convention: custom row0 is the top source-image row;
                // one discrete column selected by floor(curve*tilesX), never WholeSheet/fps6.
                int column=Math.Clamp((int)Math.Floor(layer.Frame.Sample(normalized)*layer.TilesX),0,layer.TilesX-1);
                p.Material.SetShaderParameter("original_sheet_st",new Vector4(1f/layer.TilesX,1f/layer.TilesY,
                    (float)column/layer.TilesX,(float)(layer.TilesY-1-layer.Row)/layer.TilesY));
            }
        }
    }
    private static float ScreenScale(Camera3D camera,Vector3 p,Vector3 right,Vector3 up,float width,float height,float maximum)
    {
        // NEW bounded maxParticleSize policy: each complete quad edge must fit within
        // source maximum(.5) times the viewport's shorter pixel dimension; preserve aspect.
        var viewport=camera.GetViewport().GetVisibleRect().Size;float limit=Math.Min(viewport.X,viewport.Y)*maximum;
        if(limit<=0||width<=0||height<=0)return 0;
        float x=camera.UnprojectPosition(p+right*width*.5f).DistanceTo(camera.UnprojectPosition(p-right*width*.5f));
        float y=camera.UnprojectPosition(p+up*height*.5f).DistanceTo(camera.UnprojectPosition(p-up*height*.5f));
        if(!float.IsFinite(x)||!float.IsFinite(y))return 0;
        return Math.Min(1,limit/Math.Max(.000001f,Math.Max(x,y)));
    }
    public bool Retire(long owner)
    {
        if(_exited||Finished||owner!=_owner)return false;
        Finished=true;_timeline.Exit();Release();
        if(GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion())QueueFree();return true;
    }
    private void Release()
    {
        foreach(var p in _particles)if(GodotObject.IsInstanceValid(p.Node))
        {p.Node.Visible=false;SourceRenderOrder.Forget(p.Node);p.Node.Mesh=null;p.Node.MaterialOverride=null;}
        _particles.Clear();foreach(var m in _materials)m.Dispose();_materials.Clear();
        foreach(var m in _meshes)m.Dispose();_meshes.Clear();foreach(var t in _textures)t.Dispose();_textures.Clear();
        _shader?.Dispose();_shader=null;_emitters.Clear();_anchors.Clear();_data=null;
    }
    public override void _ExitTree()
    {
        if(_initializing)return;
        _exited=true;Finished=true;_timeline.Exit();Release();_target=null;_socket=null;
        if(!IsQueuedForDeletion())QueueFree();
    }
}
