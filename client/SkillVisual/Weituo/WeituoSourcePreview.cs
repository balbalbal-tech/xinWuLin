using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using NVector=System.Numerics.Vector3;
using NQuaternion=System.Numerics.Quaternion;

namespace Jianxia2.Client.SkillVisual.Weituo;

/// <summary>Standalone source preview with its own exact1011 model. This never borrows an
/// AdventureView/ActorView model, changes combat state, or admits a GS receipt.</summary>
public partial class WeituoSourcePreview:Node3D
{
    public sealed record Pose(Vector3 Position,Quaternion Rotation,Vector3 Scale);
    private sealed record Binding(WeituoSourceData.Track Track,Node3D Node,int Bone);
    private readonly List<Binding> _bindings=[];
    private readonly WeituoReadyTimeline _clock=new();
    private WeituoSourceData? _data;
    private Node3D? _model,_effect,_emitter;
    private AnimationPlayer? _animation;
    private MeshInstance3D? _particle;
    private ArrayMesh? _mesh;
    private Shader? _shader;
    private ShaderMaterial? _material;
    private ImageTexture? _texture;
    private string? _idle;
    private bool _exited,_restoredIdle;
    public bool AutomaticAdvance {get;set;}=true;
    public string Diagnostic {get;private set;}="not_initialized";
    public long LogicalOwner=>_clock.LogicalOwner;
    public double Age=>_clock.Age;
    public bool Active=>_clock.Active;
    public bool AnimationFinished=>!_clock.AnimationActive;
    public int BoundTrackCount=>_bindings.Count;
    public int ActiveNodeCount=>(Valid(_model)?1:0)+(Valid(_effect)?1:0);
    public bool ParticleVisible=>Valid(_particle)&&_particle!.Visible;
    internal Node3D? ModelForInspection=>_model;
    internal Node3D? EffectForInspection=>_effect;
    internal MeshInstance3D? ParticleForInspection=>_particle;
    internal ShaderMaterial? MaterialForInspection=>_material;
    internal const string ShaderCode="""
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        void fragment(){vec4 c=texture(original_texture,vec2(UV.x,1.0-UV.y));ALBEDO=c.rgb;ALPHA=c.a;}
        """;
    public bool Begin(long owner)
    {
        if(_exited||!Valid(this)||!_clock.Begin(owner))return false;
        ClearOwned(); // New owner retires old geometry immediately; no old callback owns new state.
        try
        {
            string project=ProjectSettings.GlobalizePath("res://");
            _data=WeituoSourceData.Parse(AssetFile.Read(project,WeituoSourceData.Root+"weituo-ready-source.json",default,1_500_000));
            TrainingAssets.Verify(project,default);
            _model=SourceModelLoader.Instantiate(TrainingAssets.Model)??throw new InvalidDataException("weituo_exact1011_load_failed");
            AddChild(_model);
            if(!TrainingAssets.IsExactLoadedAvatar(_model))throw new InvalidDataException("weituo_exact1011_closure");
            var nodes=Descendants(_model).OfType<Node3D>().ToArray();
            var animations=Descendants(_model).OfType<AnimationPlayer>().ToArray();
            if(animations.Length!=1)throw new InvalidDataException("weituo_owned_animation_player_count");
            _animation=animations[0];_idle=_animation.GetAnimationList().FirstOrDefault(n=>n=="idle"||n.EndsWith("/idle",StringComparison.Ordinal))??throw new InvalidDataException("weituo_owned_idle_missing");
            _animation.Stop();_animation.ProcessMode=ProcessModeEnum.Disabled;
            foreach(var t in _data.Tracks)
            {
                var bones=nodes.OfType<Skeleton3D>().Select(s=>(Node:s,Bone:s.FindBone(t.BoneName))).Where(b=>b.Bone>=0).ToArray();
                if(bones.Length==1){_bindings.Add(new(t,bones[0].Node,bones[0].Bone));continue;}
                var matching=nodes.Where(n=>n.Name.ToString()==t.BoneName&&n is not BoneAttachment3D).ToArray();
                if(bones.Length!=0||matching.Length!=1)throw new InvalidDataException("weituo_owned_bone_missing_or_ambiguous_"+t.Path);
                _bindings.Add(new(t,matching[0],-1));
            }
            if(_bindings.Count!=123)throw new InvalidDataException("weituo_owned123_tracks");
            _effect=new Node3D{Name="WeituoOriginalReady",TopLevel=true};AddChild(_effect);
            _emitter=new Node3D{Name="OriginalEmitter1129352648806390",Transform=new(new Basis(Q(_data.EmitterRotation)),V(_data.EmitterPosition))};_effect.AddChild(_emitter);
            using(var arrays=new Godot.Collections.Array())
            {
                arrays.Resize((int)Mesh.ArrayType.Max);arrays[(int)Mesh.ArrayType.Vertex]=_data.Vertices.Select(V).ToArray();arrays[(int)Mesh.ArrayType.Normal]=_data.Normals.Select(V).ToArray();
                arrays[(int)Mesh.ArrayType.TexUV]=_data.Uvs.Select(x=>new Vector2(x.X,x.Y)).ToArray();arrays[(int)Mesh.ArrayType.Index]=_data.Indices.ToArray();
                _mesh=new ArrayMesh();_mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            }
            byte[] png=AssetFile.Read(project,WeituoSourceData.Root+"韦陀拳B.png",default,20_000);
            if(Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant()!=WeituoSourceData.TextureSha256)throw new InvalidDataException("weituo_texture_digest");
            using(var image=new Image()){if(image.LoadPngFromBuffer(png)!=Error.Ok||image.GenerateMipmaps()!=Error.Ok)throw new InvalidDataException("weituo_texture_decode");_texture=ImageTexture.CreateFromImage(image);}
            _shader=new Shader{Code=ShaderCode};_material=new ShaderMaterial{Shader=_shader};_material.SetShaderParameter("original_texture",_texture);
            _particle=new MeshInstance3D{Name="OriginalMesh131",Mesh=_mesh,MaterialOverride=_material,TopLevel=true,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};_emitter.AddChild(_particle);
            _restoredIdle=false;Apply();Diagnostic="standalone38_source_ready_only_NEW_mip_and_clock";return true;
        }
        catch(Exception e){Diagnostic="failed:"+e.Message;_clock.Retire(owner);ClearOwned();return false;}
    }
    private static Vector3 V(NVector p)=>new(p.X,p.Y,p.Z);
    private static Quaternion Q(NQuaternion q)=>new(q.X,q.Y,q.Z,q.W);
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private static IEnumerable<Node> Descendants(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var d in Descendants(child))yield return d;}
    public override void _Process(double delta){if(AutomaticAdvance)Advance(LogicalOwner,delta);}
    public bool Advance(long owner,double delta)
    {
        if(_exited||!Valid(this)||owner!=LogicalOwner||!_clock.Active||!double.IsFinite(delta)||delta<0||delta>60)return false;
        try
        {
            if(!Valid(_model)||!Valid(_animation)||!Valid(_effect)||!Valid(_emitter)||!Valid(_particle)||_model!.GetParent()!=this||_effect!.GetParent()!=this||_emitter!.GetParent()!=_effect||_particle!.GetParent()!=_emitter||_bindings.Any(b=>!Valid(b.Node)||!_model.IsAncestorOf(b.Node)))throw new InvalidDataException("weituo_owned_context_retired");
            if(!_clock.Advance(owner,delta))return false;
            if(!_clock.Active){ClearOwned();return true;}
            Apply();return true;
        }
        catch(Exception e){Diagnostic="retired:"+e.Message;_clock.Retire(owner);ClearOwned();return false;}
    }
    private void Apply()
    {
        if(_data is null||!Valid(_model)||!Valid(_effect)||!Valid(_particle)||!Valid(_emitter))throw new InvalidDataException("weituo_apply_invalid");
        if(!GlobalTransform.IsFinite()||!_model!.GlobalTransform.IsFinite()||GlobalBasis.Scale.DistanceTo(Vector3.One)>.0001f||_model.GlobalBasis.Scale.DistanceTo(Vector3.One)>.0001f)throw new InvalidDataException("weituo_preview_unit_scale_required");
        if(_clock.AnimationActive)Sample(_clock.SampleTime);
        else if(!_restoredIdle){_animation!.Play(_idle!);_animation.Advance(0);_restoredIdle=true;}
        // Original self/follow effect has ParserCache default noRotation=true.
        // It follows the model origin, while its root world rotation remains identity.
        _effect!.GlobalTransform=new Transform3D(Basis.Identity,_model.GlobalPosition);
        _particle!.Visible=_clock.ParticleVisible;
        if(_particle.Visible)
        {
            float size=(float)_data.SizeCurve.Sample(_clock.Age/WeituoSourceData.ParticleLifetime);
            // Reflecting Z preserves rotations around Z; the original emitter X quaternion was reflected in data.
            var roll=new Basis(Vector3.Back,(float)_clock.RotationRadians);
            _particle.GlobalTransform=new(_emitter!.GlobalBasis.Orthonormalized()*roll*Basis.Identity.Scaled(V(_data.StartSize)*size),_emitter.GlobalPosition);
        }
    }
    private void Sample(double time)
    {
        foreach(var b in _bindings)
        {
            var t=b.Track;
            if(b.Node is Skeleton3D s&&b.Bone>=0)
            {
                if(t.Kind=="Position")s.SetBonePosePosition(b.Bone,V(WeituoSourceData.Reflect(t.Vector(time))));
                else if(t.Kind=="Rotation")s.SetBonePoseRotation(b.Bone,Q(t.Rotation(time)));
                else s.SetBonePoseScale(b.Bone,V(t.Vector(time)));
            }
            else if(t.Kind=="Position")b.Node.Position=V(WeituoSourceData.Reflect(t.Vector(time)));
            else if(t.Kind=="Rotation")b.Node.Quaternion=Q(t.Rotation(time));
            else b.Node.Scale=V(t.Vector(time));
        }
    }
    public Pose? ReadPose(string sourcePath)
    {
        if(_exited||!Valid(this))return null;var b=_bindings.FirstOrDefault(b=>b.Track.Path==sourcePath);
        if(b is null||!Valid(b.Node))return null;
        return b.Node is Skeleton3D s&&b.Bone>=0?new(s.GetBonePosePosition(b.Bone),s.GetBonePoseRotation(b.Bone),s.GetBonePoseScale(b.Bone)):new(b.Node.Position,b.Node.Quaternion,b.Node.Scale);
    }
    public bool Retire(long owner)
    {if(_exited||!Valid(this)||!_clock.Retire(owner))return false;ClearOwned();return true;}
    private void ClearOwned()
    {
        _bindings.Clear();
        if(GodotObject.IsInstanceValid(_particle)){_particle!.Visible=false;_particle.Mesh=null;_particle.MaterialOverride=null;}
        foreach(var n in new[]{_effect,_model})if(GodotObject.IsInstanceValid(n)&&!n!.IsQueuedForDeletion())n.QueueFree();
        _particle=null;_emitter=null;_effect=null;_model=null;_animation=null;_idle=null;
        _material?.Dispose();_material=null;_shader?.Dispose();_shader=null;_mesh?.Dispose();_mesh=null;_texture?.Dispose();_texture=null;_data=null;
    }
    public override void _ExitTree(){_exited=true;_clock.Exit();ClearOwned();}
}
