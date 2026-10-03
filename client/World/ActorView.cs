using Godot;
namespace Jianxia2.Client.World;

/// <summary>Presentation-only interpolation of server-owned entities using converted original meshes and animation curves.</summary>
public partial class ActorView : Node3D
{
    public uint EntityId {get;private set;}
    public Vector3 DesiredPosition {get;private set;}
    public bool Dead {get;private set;}
    private Node3D? _model;
    private Node3D _facing=null!;
    private AnimationPlayer? _anim;
    private Label3D _name=null!;
    private MeshInstance3D _ring=null!;
    private string _playing="",_weaponDefinition="__unset";
    private Node3D? _weaponAttachment,_mountModel;
    private AnimationPlayer? _mountAnim;
    private bool _mounted;
    private Transform3D _originalModelTransform;
    private bool _moving,_initializedPosition;
    private readonly List<Material> _sourceMaterials = new();
    private readonly HashSet<ulong> _sourceMeshes = new();
    private double _actionTime;
    private float _heading;
    private float _desiredHeading;
    public void Initialize(uint id,string title,string path,Color nameColor)
    {
        EntityId=id;Name="Actor_"+id;
        var pose=new Node3D{Name="SourceProjectionPose"};AddChild(pose);
        _facing=new Node3D{Name="Facing"};pose.AddChild(_facing);
        pose.RotationDegrees=new Vector3(-60,0,0);
        if(ResourceLoader.Exists(path))
        {
            var scene=GD.Load<PackedScene>(path);_model=scene.Instantiate<Node3D>();_facing.AddChild(_model);_originalModelTransform=_model.Transform;_anim=FindAnimation(_model);
            if(_anim is not null)foreach(var animName in _anim.GetAnimationList())if(animName=="idle"||animName=="run"||animName=="ride_idle"||animName=="ride_run"||animName.EndsWith("/idle")||animName.EndsWith("/run"))_anim.GetAnimation(animName).LoopMode=Animation.LoopModeEnum.Linear;
        }
        else GD.PushError("Missing converted source character: "+path);
        if (_model is not null) RegisterSourceModel(_model);
        _name=new Label3D{Text=title,Font=GD.Load<Font>("res://assets/fonts/simhei.ttf"),FontSize=36,PixelSize=.007f,Modulate=nameColor,
          Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,RenderPriority=110,OutlineRenderPriority=109,OutlineSize=8,Position=new Vector3(0,.08f,-1.12f)};AddChild(_name);
        var mesh=new TorusMesh{InnerRadius=.25f,OuterRadius=.28f,Rings=24,RingSegments=6};
        _ring=new MeshInstance3D{Mesh=mesh,Position=new Vector3(0,.025f,0),Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
          MaterialOverride=new StandardMaterial3D{AlbedoColor=new Color("e3c168"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,NoDepthTest=true,Transparency=BaseMaterial3D.TransparencyEnum.Alpha,RenderPriority=100}};AddChild(_ring);
        Play("idle");
    }
    private static AnimationPlayer? FindAnimation(Node node)
    {if(node is AnimationPlayer a)return a;foreach(var child in node.GetChildren()){var found=FindAnimation(child);if(found is not null)return found;}return null;}
    public void UpdateState(Vector3 point,bool moving,bool dead,bool snap=false)
    {
        var delta=point-DesiredPosition;
        if(_initializedPosition&&delta.LengthSquared()>.00002f){_desiredHeading=Mathf.Atan2(-delta.X,-delta.Z);}
        DesiredPosition=point;_moving=moving;
        if(!_initializedPosition||snap||Position.DistanceSquaredTo(point)>100)Position=point;_initializedPosition=true;
        if(dead!=Dead){Dead=dead;_actionTime=dead?999:0;Play(dead?"death":"idle");}
    }
    public void SetWeapon(string definition,string modelPath="")
    {
        string key=definition+"|"+modelPath;
        if(_weaponDefinition==key)return;_weaponDefinition=key;
        if(_weaponAttachment is not null){_weaponAttachment.GetParent().RemoveChild(_weaponAttachment);_weaponAttachment.QueueFree();_weaponAttachment=null;}
        if(string.IsNullOrEmpty(definition)||_model is null)return;
        var hand=_model.FindChild("$youshou",true,false) as Node3D;if(hand is null)return;
        var filename=definition=="iron_blade"?"wea_knife_1.gltf":"wea_sword_1.gltf";
        var supplied=System.IO.Path.GetFileName(modelPath);
        if(supplied.StartsWith("wea_",StringComparison.Ordinal)&&supplied.EndsWith(".gltf",StringComparison.Ordinal)&&supplied.All(c=>char.IsLetterOrDigit(c)||c is '_' or '.' or '-')&&ResourceLoader.Exists("res://assets/characters/"+supplied))filename=supplied;
        var path="res://assets/characters/"+filename;if(!ResourceLoader.Exists(path))return;
        _weaponAttachment=new Node3D{Name="ServerEquippedWeapon"};hand.AddChild(_weaponAttachment);
        _weaponAttachment.AddChild(GD.Load<PackedScene>(path).Instantiate<Node3D>());
        RegisterSourceModel(_weaponAttachment);
    }
    public void SetMounted(bool mounted)
    {
        if(_mounted==mounted||_model is null)return;_mounted=mounted;_playing="";_name.Position=new Vector3(0,.08f,mounted?-1.8f:-1.12f);
        if(mounted)
        {
            var path="res://assets/characters/pet_mod001.gltf";
            if(!ResourceLoader.Exists(path)){_mounted=false;return;}
            _mountModel=GD.Load<PackedScene>(path).Instantiate<Node3D>();_facing.AddChild(_mountModel);_mountAnim=FindAnimation(_mountModel);
            RegisterSourceModel(_mountModel);
            var anchor=_mountModel.FindChild("$mount",true,false) as Node3D;
            if(anchor is null){GD.PushError("Source horse has no mount attachment");_mounted=false;_mountModel.QueueFree();_mountModel=null;return;}
            if(_mountAnim is not null)foreach(var n in _mountAnim.GetAnimationList())if(n=="idle"||n=="run")_mountAnim.GetAnimation(n).LoopMode=Animation.LoopModeEnum.Linear;
            _model.Reparent(anchor,false);_model.Transform=Transform3D.Identity;
        }
        else
        {
            _model.Reparent(_facing,false);_model.Transform=_originalModelTransform;_mountModel?.QueueFree();_mountModel=null;_mountAnim=null;
        }
        Play(_moving?"run":"idle");
    }
    private void RegisterSourceModel(Node node)
    {
        if (node is MeshInstance3D mesh && _sourceMeshes.Add(mesh.GetInstanceId()))
        {
            // LocatableController assigns every loaded body/weapon renderer the
            // model layer. The approved correction uses one feet-root Z order.
            // Source Unlit/AlphaShader clips alpha at .5, blends straight alpha,
            // uses transparent queue 3000 and writes depth; no depth prepass.
            if (mesh.Mesh is { } geometry)
                for (int surface = 0; surface < geometry.GetSurfaceCount(); surface++)
                    if (mesh.GetActiveMaterial(surface) is StandardMaterial3D source && source.AlbedoTexture is { } texture)
                    {
                        var material = SourceMaterials.Create(texture, "alpha", true, source.AlphaScissorThreshold, source.AlbedoColor, false);
                        _sourceMaterials.Add(material); mesh.SetSurfaceOverrideMaterial(surface, material);
                    }
            SourceRenderOrder.Track(mesh, 8, 0, 3000, -GlobalPosition.Z, this);
        }
        foreach (Node child in node.GetChildren()) RegisterSourceModel(child);
    }
    public override void _ExitTree()
    {
        foreach (var material in _sourceMaterials) material.Dispose();
        _sourceMaterials.Clear(); _sourceMeshes.Clear();
    }
    private static Skeleton3D? FindSkeleton(Node n)
    {if(n is Skeleton3D s)return s;foreach(var c in n.GetChildren()){var found=FindSkeleton(c);if(found is not null)return found;}return null;}
    public void SetSelected(bool selected){if(_ring is not null)_ring.Visible=selected&&!Dead;}
    public void Action(string action,double duration=.55){if(Dead)return;_actionTime=duration;Play(action);}
    public void FacePoint(Vector3 p){var d=p-Position;if(d.LengthSquared()>.001f)_desiredHeading=Mathf.Atan2(-d.X,-d.Z);}
    public override void _Process(double delta)
    {
        Position=Position.Lerp(DesiredPosition,Mathf.Min(1,(float)delta*14));
        _heading=Mathf.LerpAngle(_heading,_desiredHeading,Mathf.Min(1,(float)delta*12));if(_facing is not null)_facing.Rotation=new Vector3(0,_heading,0);
        if(_actionTime>0){_actionTime-=delta;return;}if(!Dead)Play(_moving?"run":"idle");
    }
    private void Play(string name)
    {
        if(_mounted&&_mountAnim is not null){string horse=_moving?"run":"idle";if(_mountAnim.CurrentAnimation!=horse)_mountAnim.Play(horse,.1);if(name=="idle"||name=="run")name="ride_"+name;}
        if(_anim is null||_playing==name)return;
        var actual=_anim.GetAnimationList().FirstOrDefault(x=>x==name||x.EndsWith("/"+name,StringComparison.Ordinal));
        if(actual is null)return;_anim.Play(actual,.12);_playing=name;
    }
}
