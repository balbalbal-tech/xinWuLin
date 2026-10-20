using Godot;
using System.Text.Json;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.World;

/// <summary>Original sfx_ty1003 mesh/texture/material/size curves. One two-layer
/// selection effect per view, never one effect per monster. Selection is local
/// presentation only; this component cannot issue attacks or change server HP.</summary>
public partial class OriginalTargetSelection : Node3D
{
    public sealed record Identity(long Authentication,long ViewEpoch,long Character,int CharacterGeneration,
        string MovementSession,string MapEpoch,string CombatEpoch,long EntityId,int Generation);
    private sealed record Layer(MeshInstance3D Node,ShaderMaterial Material,ImageTexture Texture,
        UnitySourceCurve Size,float StartSize,Basis Rotation);
    private readonly List<Layer> _layers=[];
    private readonly List<ArrayMesh> _meshes=[];
    private Shader? _shader;
    private ActorView? _target;
    private Node? _targetParent;
    private Action? _exit;
    private long _serial;
    private bool _loaded,_disposed,_loadFailed;
    public Identity? Current { get; private set; }
    public double Age { get; private set; }
    public string Diagnostic { get; private set; }="inactive";
    public int MeshCount=>_layers.Count;
    public int VisibleMeshCount=>_layers.Count(l=>GodotObject.IsInstanceValid(l.Node)&&l.Node.IsVisibleInTree());
    public ulong TargetInstanceId=>_target is not null&&GodotObject.IsInstanceValid(_target)?_target.GetInstanceId():0;
    public static readonly string ShaderCode="""
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        uniform vec4 original_texture_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_tint : source_color=vec4(1.0);
        void fragment() {
            vec2 source_uv=UV*original_texture_st.xy+original_texture_st.zw;
            vec4 c=texture(original_texture,vec2(source_uv.x,1.0-source_uv.y))*original_tint;
            // The recovered shader has no COLOR vertex input. Do not invent a
            // particle-color tint, additive blending, or always-on-top outline.
            ALBEDO=c.rgb; ALPHA=c.a;
        }
        """;
    public override void _Ready(){ProcessPriority=40;Visible=false;}
    private static bool Live(Node? node)=>node is not null&&GodotObject.IsInstanceValid(node)&&node.IsInsideTree()&&!node.IsQueuedForDeletion();
    private bool TargetValid()=>Live(_target)&&_target!.GetParent()==_targetParent&&!_target.Dead&&
        _target.NativePresentation&&_target.SourceMeshCount>0&&
        (Current is{} id&&_target.EntityId==id.EntityId || _localIdentity is not null&&_target.EntityId==_localEntityId);
    public bool Bind(Identity identity,ActorView target)
    {
        if(_disposed||_loadFailed||!Live(this)||!Live(target)||target.Dead||!target.NativePresentation||target.SourceMeshCount<1||
            identity.EntityId!=target.EntityId||identity.EntityId<=0||identity.Generation<1||identity.ViewEpoch<0)return false;
        if(Current==identity&&ReferenceEquals(_target,target))return TargetValid();
        double retainedAge=HasSelection?Age:0;
        Clear("rebind");
        try
        {
            EnsureLoaded();Current=identity;_target=target;_targetParent=target.GetParent();Age=retainedAge;long serial=++_serial;
            _exit=()=>{if(serial==_serial&&Current==identity&&ReferenceEquals(_target,target))Clear("target_retired");};
            target.TreeExiting+=_exit;TopLevel=true;GlobalTransform=NewTopDownSelectionTransform(target);Visible=true;
            Diagnostic="original_sfx_ty1003";UpdateLayers();return true;
        }
        catch(Exception error){_loadFailed=true;Clear("original_selection_assets_failed");GD.PrintErr("ORIGINAL_TARGET_SELECTION_FAILED "+error.GetType().Name+" "+error.Message);return false;}
    }
    public void Clear(string reason="cancelled")
    {
        ++_serial;
        if(_exit is not null&&_target is not null&&GodotObject.IsInstanceValid(_target))_target.TreeExiting-=_exit;
        _exit=null;_target=null;_targetParent=null;Current=null;_localIdentity=null;_localEntityId=0;Age=0;Visible=false;Diagnostic=reason;
        foreach(var layer in _layers)if(GodotObject.IsInstanceValid(layer.Node))layer.Node.Visible=false;
    }
    public override void _Process(double delta)
    {
        if(!HasSelection)return;
        if(!TargetValid()){Clear("target_retired");return;}
        if(!double.IsFinite(delta)||delta<0){Clear("invalid_frame_delta");return;}
        var target=_target!;
        Age+=delta;GlobalTransform=NewTopDownSelectionTransform(target);
        // A hidden parent (map transition/occlusion tooling) must not leave a
        // detached TopLevel visual. Ordinary depth occlusion remains in shader.
        Visible=target.IsVisibleInTree();UpdateLayers();
    }
    // NEW selection-only presentation adaptation for the reconstruction's -90 X
    // top-down camera. Source layers compose to -30 X; this additional -60 X
    // makes their authored XY graphic parallel to the XZ ground plane.
    // This is not original Unity attachment parity. Keep the controller origin,
    // ignore model amendment/heading/scale, and retain source depth testing.
    private static Transform3D NewTopDownSelectionTransform(ActorView target) =>
        target.GlobalTransform * new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 3), Vector3.Zero);

    private void UpdateLayers()
    {
        // NEW bounded deterministic scheduling: source rate=10, capacity=1,
        // lifetime=1.2, no burst, looping. The recovered Sprite shape has no
        // sprite reference; its stationary particle is placed at emitter origin.
        // Unity's frame-specific particle PRNG/scheduler is not claimed.
        bool emitted=Age>=.1;
        double lifetime=emitted?(Age-.1)%1.2:0;
        foreach(var layer in _layers)
        {
            layer.Node.Visible=HasSelection&&emitted;
            float size=layer.StartSize*(float)layer.Size.Sample(lifetime/1.2);
            layer.Node.Transform=new Transform3D(layer.Rotation.Scaled(Vector3.One*size),Vector3.Zero);
        }
    }
    private void EnsureLoaded()
    {
        if(_loaded)return;if(_disposed||_layers.Count!=0)throw new InvalidDataException("selection_partial_load");
        const string root="World/TargetSelection/Source/";
        using var doc=JsonDocument.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),root+"selection-source.json",CancellationToken.None,256*1024));
        var data=doc.RootElement;
        if(data.GetProperty("Schema").GetString()!="original-target-selection-sfx-ty1003-v1"||data.GetProperty("Effect").GetString()!="sfx_ty1003"||
            data.GetProperty("Shader").GetString()!="Unlit/Transparent"||!data.GetProperty("RootLoop").GetBoolean())throw new InvalidDataException("selection_source_shape");
        var vertices=data.GetProperty("Vertices").EnumerateArray().ToArray();var indices=data.GetProperty("Indices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        if(vertices.Length!=72||indices.Length!=96||vertices.Any(v=>v.GetArrayLength()!=12||v.EnumerateArray().Any(x=>!float.IsFinite(x.GetSingle())))||indices.Any(i=>i<0||i>=72))throw new InvalidDataException("selection_mesh_shape");
        var points=vertices.Select(v=>new Vector3(v[0].GetSingle(),v[1].GetSingle(),-v[2].GetSingle())).ToArray();
        var uv=vertices.Select(v=>new Vector2(v[10].GetSingle(),v[11].GetSingle())).ToArray();
        for(int i=0;i<indices.Length;i+=3)(indices[i+1],indices[i+2])=(indices[i+2],indices[i+1]);
        var source=Mesh(points,uv,indices);_meshes.Add(source);
        // RenderMode=0 is Unity's local-aligned billboard quad; the renderer's
        // stored m_Mesh reference is inactive for this aureole layer.
        var quad=Mesh([new(-.5f,-.5f,0),new(.5f,-.5f,0),new(.5f,.5f,0),new(-.5f,.5f,0)],
            [new(0,0),new(1,0),new(1,1),new(0,1)],[0,2,1,0,3,2]);_meshes.Add(quad);
        _shader=new Shader{Code=ShaderCode};var layers=data.GetProperty("Layers").EnumerateArray().ToArray();
        if(layers.Length!=2)throw new InvalidDataException("selection_layer_count");
        for(int i=0;i<2;i++)
        {
            var l=layers[i];string name=i==0?"mesh":"aureole",texture=i==0?"white_01.png":"aureole_01.png";
            if(l.GetProperty("Name").GetString()!=name||l.GetProperty("Texture").GetString()!=texture||l.GetProperty("RenderMode").GetInt32()!=(i==0?4:0)||
                l.GetProperty("Lifetime").GetDouble()!=1.2||l.GetProperty("Rate").GetInt32()!=10)throw new InvalidDataException("selection_layer_shape");
            using var image=new Image();var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),root+texture,CancellationToken.None,1024*1024);
            if(image.LoadPngFromBuffer(bytes)!=Error.Ok||image.GetWidth()!=(i==0?32:64)||image.GetHeight()!=(i==0?32:64))throw new InvalidDataException("selection_original_texture_decode");
            image.GenerateMipmaps();var tex=ImageTexture.CreateFromImage(image);var material=new ShaderMaterial{Shader=_shader};
            var st=l.GetProperty("TextureST").EnumerateArray().Select(x=>x.GetSingle()).ToArray();var tint=l.GetProperty("Tint").EnumerateArray().Select(x=>x.GetSingle()).ToArray();
            if(st.Length!=4||tint.Length!=4||st.Concat(tint).Any(x=>!float.IsFinite(x)))throw new InvalidDataException("selection_material_shape");
            material.SetShaderParameter("original_texture",tex);material.SetShaderParameter("original_texture_st",new Vector4(st[0],st[1],st[2],st[3]));
            material.SetShaderParameter("original_tint",new Color(tint[0],tint[1],tint[2],tint[3]));
            var q=l.GetProperty("LocalRotation").EnumerateArray().Select(x=>x.GetSingle()).ToArray();float rotation=l.GetProperty("StartRotationX").GetSingle(),size=l.GetProperty("StartSize").GetSingle();
            if(q.Length!=4||q.Any(x=>!float.IsFinite(x))||!float.IsFinite(rotation)||!float.IsFinite(size)||size<=0||size>2)throw new InvalidDataException("selection_transform_shape");
            Basis basis=new Basis(new Quaternion(-q[0],-q[1],q[2],q[3]).Normalized())*new Basis(Vector3.Right,-rotation);
            var mesh=new MeshInstance3D{Name="OriginalSelection_"+name,Mesh=i==0?source:quad,MaterialOverride=material,Visible=false,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};AddChild(mesh);
            _layers.Add(new(mesh,material,tex,UnitySourceCurve.Read(l.GetProperty("Size")),size,basis));
            SourceRenderOrder.Track(mesh,0,1,3000,0,boundsCenter:true);
        }
        _loaded=true;
    }
    private static ArrayMesh Mesh(Vector3[] vertices,Vector2[] uv,int[] indices)
    {var mesh=new ArrayMesh();var arrays=new Godot.Collections.Array();arrays.Resize((int)Godot.Mesh.ArrayType.Max);arrays[(int)Godot.Mesh.ArrayType.Vertex]=vertices;arrays[(int)Godot.Mesh.ArrayType.TexUV]=uv;arrays[(int)Godot.Mesh.ArrayType.Index]=indices;mesh.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles,arrays);return mesh;}
    public override void _ExitTree()
    {
        Clear("view_retired");_disposed=true;
        foreach(var layer in _layers){SourceRenderOrder.Forget(layer.Node);layer.Node.Mesh=null;layer.Node.MaterialOverride=null;layer.Material.Dispose();layer.Texture.Dispose();}
        foreach(var mesh in _meshes)mesh.Dispose();_layers.Clear();_meshes.Clear();_shader?.Dispose();_shader=null;
    }
}
