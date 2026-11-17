using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

/// <summary>Presentation-only interpolation of server-owned entities using converted original meshes and animation curves.</summary>
public partial class ActorView : Node3D
{
    public uint EntityId {get;private set;}
    public Vector3 DesiredPosition {get;private set;}
    public bool Dead {get;private set;}
    public string ModelPath {get;private set;}="";
    public bool NativePresentation {get;private set;}
    public float SourceHeadingDegrees {get;private set;}
    // Read-only actual model presentation, not an authoritative or target heading.
    public float? DisplayHeadingRadians=>GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&_facing is not null&&GodotObject.IsInstanceValid(_facing)&&
        !_facing.IsQueuedForDeletion()&&_facing.IsInsideTree()&&IsAncestorOf(_facing)&&float.IsFinite(_facing.Rotation.Y)
        ?_facing.Rotation.Y:null;
    public float SourceModelScale {get;private set;}=1;
    public string CurrentClip=>_playing;
    public int SourceMeshCount=>_sourceMeshes.Count;
    public bool MatchesPresentation(uint id,string path,bool native)=>EntityId==id&&ModelPath==path&&NativePresentation==native;
    private Node3D? _model;
    private Node3D _facing=null!;
    private AnimationPlayer? _anim;
    private Label3D? _name;
    private MeshInstance3D? _ring;
    private string _playing="",_weaponDefinition="__unset";
    private float _playingSpeed=1;
    private Node3D? _weaponAttachment,_mountModel;
    private AnimationPlayer? _mountAnim;
    private bool _mounted;
    private Transform3D _originalModelTransform;
    private bool _moving,_initializedPosition;
    private BufferedActorMotion? _snapshotMotion;
    private bool _snapshotLocomotionStopsWhenCaughtUp;
    // NEW local presentation policy, not an original-game timing claim. The
    // successful explicit hero initializer captures ownership; NPCs cannot opt
    // in merely by loading the same path. A replaced/reparented body fails closed.
    private Node3D? _configuredHeroArrivalModel;
    private AnimationPlayer? _configuredHeroArrivalPlayer;
    private bool HasConfiguredHeroArrivalBlendOwner()
    {
        var model=_model;var player=_anim;
        return NativePresentation&&ModelPath==Jianxia2.Client.SkillVisual.Unarmed.UnarmedSourceData.ModelPath
            &&GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()
            &&model is not null&&GodotObject.IsInstanceValid(model)&&!model.IsQueuedForDeletion()
            &&player is not null&&GodotObject.IsInstanceValid(player)&&!player.IsQueuedForDeletion()
            &&ReferenceEquals(model,_configuredHeroArrivalModel)&&ReferenceEquals(player,_configuredHeroArrivalPlayer)
            &&IsAncestorOf(model)&&model.IsAncestorOf(player)&&NewWorldSourceMotionAssets.ExactHero(model);
    }
    private static double SelectConfiguredHeroArrivalBlend(string previous,string next,bool snapshotOptIn,
        bool snapshotActive,bool predicted,bool mounted,bool dead,bool animationUnblocked,bool ownedHero)
        =>previous==next?0:previous=="run"&&next=="idle"&&snapshotOptIn&&snapshotActive
            &&!predicted&&!mounted&&!dead&&animationUnblocked&&ownedHero?.04:.12;
    private Func<double,long,PredictedActorPose>? _predictedMotion;
    internal readonly record struct PredictedActorPose(Vector3 Position,Vector3 Direction,bool Moving);
    internal void ConfigurePredictedMotion(Func<double,long,PredictedActorPose> step)
    { _predictedMotion=step;_snapshotMotion=null;_playing=""; }
    internal void ClearPredictedMotion()
    { if(_predictedMotion is null)return;_predictedMotion=null;_snapshotMotion=null;_playing=""; }
    private bool UsesSourceLocomotion=>_snapshotMotion is not null||_predictedMotion is not null;
    internal void ConfigureSnapshotMotion(float speed, bool stopWhenCaughtUp = false)
    {if(_predictedMotion is not null)return;_snapshotLocomotionStopsWhenCaughtUp=stopWhenCaughtUp;if(_snapshotMotion is null){_snapshotMotion=new(speed);_playing="";}else _snapshotMotion.SetSpeed(speed);}
    private readonly Dictionary<ulong,List<Material>> _sourceMaterials = new();
    private readonly Dictionary<ulong,MeshInstance3D> _sourceMeshes = new();
    private readonly Dictionary<string,Node3D> _sockets=new();
    private readonly Dictionary<string,(string Path,Node3D Node)> _nativeProps=new();
    private double _actionTime;
    private long _nativeCombatActionSequence;
    private float _heading;
    private float _desiredHeading;
    public void Initialize(uint id,string title,string path,Color nameColor,bool nativePresentation=false)
        =>Initialize(id,title,path,nameColor,nativePresentation,null);
    internal void Initialize(uint id,string title,string path,Color nameColor,bool nativePresentation,SourceModelLoader? sourceLoader)
    {
        if(_facing is not null)throw new InvalidOperationException("Actor cannot be initialized twice");
        ModelPath=path;NativePresentation=nativePresentation;
        EntityId=id;Name="Actor_"+id;
        var pose=new Node3D{Name="SourceProjectionPose"};AddChild(pose);
        _facing=new Node3D{Name="Facing"};pose.AddChild(_facing);
        pose.RotationDegrees=new Vector3(-60,0,0);
        _model=sourceLoader is null?SourceModelLoader.Instantiate(path):sourceLoader.Create(path);
        if(_model is not null)
        {
            _facing.AddChild(_model);_originalModelTransform=_model.Transform;_anim=FindAnimation(_model);
            if(_anim is not null)foreach(var animName in _anim.GetAnimationList())if(animName=="idle"||animName=="locomotion_idle"||animName=="locomotion_run"||animName=="run"||animName=="ride_idle"||animName=="ride_run"||animName.EndsWith("/idle")||animName.EndsWith("/run"))_anim.GetAnimation(animName).LoopMode=Animation.LoopModeEnum.Linear;
        }
        else throw new InvalidDataException("Original model load failed: "+path+" "+(sourceLoader?.Error??SourceModelLoader.LastError));
        if (_model is not null) RegisterSourceModel(_model);
        if(!NativePresentation)
        {
        _name=new Label3D{Text=title,Font=Jianxia2.Client.UI.SourceFonts.Load("res://assets/fonts/simhei.ttf"),FontSize=36,PixelSize=.007f,Modulate=nameColor,
          Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,RenderPriority=110,OutlineRenderPriority=109,OutlineSize=8,Position=new Vector3(0,.08f,-1.12f)};AddChild(_name);
        var mesh=new TorusMesh{InnerRadius=.25f,OuterRadius=.28f,Rings=24,RingSegments=6};
        _ring=new MeshInstance3D{Mesh=mesh,Position=new Vector3(0,.025f,0),Visible=false,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
          MaterialOverride=new StandardMaterial3D{AlbedoColor=new Color("e3c168"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,NoDepthTest=true,Transparency=BaseMaterial3D.TransparencyEnum.Alpha,RenderPriority=100}};AddChild(_ring);
        }
        Play("idle");
    }
    private static AnimationPlayer? FindAnimation(Node node)
    {if(node is AnimationPlayer a)return a;foreach(var child in node.GetChildren()){var found=FindAnimation(child);if(found is not null)return found;}return null;}
    public void UpdateState(Vector3 point,bool moving,bool dead,bool snap=false)
    {
        if(_predictedMotion is not null)
        {
            DesiredPosition=point;
            if(dead!=Dead){Dead=dead;_actionTime=dead?999:0;Play(dead?"death":"idle");}
            return; // Authority snapshots cannot also advance predicted presentation.
        }
        var delta=point-DesiredPosition;
        if(!dead&&MovementMayFace&&_snapshotMotion is null&&_initializedPosition&&!snap&&delta.LengthSquared()>.00002f){_desiredHeading=Mathf.Atan2(-delta.X,-delta.Z);}
        DesiredPosition=point;_moving=moving;
        _snapshotMotion?.Push(new(point.X,point.Y,point.Z),AuthoritativeNetworkMoving(moving),snap||dead);
        if(!_initializedPosition||snap||Position.DistanceSquaredTo(point)>100)Position=point;_initializedPosition=true;
        if(dead!=Dead){Dead=dead;_actionTime=dead?999:0;Play(dead?"death":"idle");}
    }
    public void SetWeapon(string definition,string modelPath="")
    {
        string key=definition+"|"+modelPath;
        if(_weaponDefinition==key)return;
        if(NativePresentation)SetLocomotionEquipment(string.IsNullOrEmpty(definition)?0u:definition=="unity:1001"?1001u:uint.MaxValue);
        ClearWeaponAttachments();
        if(string.IsNullOrEmpty(definition)||_model is null){_weaponDefinition=key;return;}
        var hand=ResolveSourceSocket("$youshou");if(hand is null)throw new InvalidDataException("Original right-hand socket missing");
        var filename=definition=="iron_blade"?"wea_knife_1.gltf":"wea_sword_1.gltf";
        var supplied=System.IO.Path.GetFileName(modelPath);
        if(supplied.StartsWith("wea_",StringComparison.Ordinal)&&supplied.EndsWith(".gltf",StringComparison.Ordinal)&&supplied.All(c=>char.IsLetterOrDigit(c)||c is '_' or '.' or '-'))filename=supplied;
        var path=NativePresentation?modelPath:"res://assets/characters/"+filename;
        var weapon=SourceModelLoader.Instantiate(path);if(weapon is null)throw new InvalidDataException("Exact weapon load failed: "+SourceModelLoader.LastError);
        _weaponAttachment=new Node3D{Name="ServerEquippedWeapon"};hand.AddChild(_weaponAttachment);
        _weaponAttachment.AddChild(weapon);
        RegisterSourceModel(_weaponAttachment);
        _weaponDefinition=key;
    }
    public void SetNativeEquippedWeapon(InventoryItem? item)
    {
        if(!NativePresentation)throw new InvalidOperationException("Native equipment on demo actor");
        if(item is null){SetWeapon("");return;}
        if(!item.Equipped||item.NativeItemId!=1001||item.ModelId!=3009||item.ModelPath!="res://assets/characters/wea_knife_5.gltf")
            throw new InvalidDataException("Unsupported exact native item/model binding");
        SetWeapon("unity:1001",item.ModelPath);
    }
    public void SetSourceHeading(float degrees)
    {
        if(!float.IsFinite(degrees))throw new InvalidDataException("Nonfinite source heading");
        _mobileBladeIdleHeadingOwner=null; // A new explicit heading supersedes the blade-only idle owner.
        _npcFacingOwner=null;SourceHeadingDegrees=degrees;_heading=_desiredHeading=-Mathf.DegToRad(degrees);_facing.Rotation=new Vector3(0,_heading,0);
    }
    public void SetSourceScale(float scale)
    {
        if(!float.IsFinite(scale)||scale<=0||scale>100)throw new InvalidDataException("Invalid source model scale");
        SourceModelScale=scale;_facing.Scale=Vector3.One*scale;
    }
    /// <summary>Exact source nodes or joints; nested $hit/1 is resolved without guessed bones.</summary>
    public Node3D? ResolveSourceSocket(string path)
    {
        if(_model is null)return null;
        if(_sockets.TryGetValue(path,out var cached)&&GodotObject.IsInstanceValid(cached))return cached;
        var parts=path.Split('/');Node3D? node=_model.FindChild(parts[0],true,false) as Node3D;
        if(node is null)
            foreach(var skeleton in DescendantSkeletons(_model))
            {
                int bone=skeleton.FindBone(parts[0]);if(bone<0)continue;
                var anchor=new BoneAttachment3D{Name=parts[0],BoneName=parts[0],BoneIdx=bone};skeleton.AddChild(anchor);node=anchor;break;
            }
        foreach(var name in parts.Skip(1))node=node?.GetChildren().OfType<Node3D>().FirstOrDefault(x=>x.Name.ToString()==name);
        if(node is not null)_sockets[path]=node;return node;
    }
    private static IEnumerable<Skeleton3D> DescendantSkeletons(Node node)
    {if(node is Skeleton3D skeleton)yield return skeleton;foreach(Node child in node.GetChildren())foreach(var found in DescendantSkeletons(child))yield return found;}
    public void SetSourceProps(NativeModelState? left,NativeModelState? right)
        => SetSourcePropsCore(left,right,preserveSourceRootScale:false);
    // Separate name preserves the established two-argument/reflection API.
    public void SetSourcePropsPreservingRootScale(NativeModelState? left,NativeModelState? right)
        => SetSourcePropsCore(left,right,preserveSourceRootScale:true);
    private void SetSourcePropsCore(NativeModelState? left,NativeModelState? right,bool preserveSourceRootScale)
    {
        foreach(var (socket,prop) in new[]{("$zuoshou",left),("$youshou",right)})
        {
            if(prop is not null)SourceActorBindings.ValidateModel(prop);
            string path=prop?.ModelPath??"";
            if(_nativeProps.TryGetValue(socket,out var previous))
            {
                if(previous.Path==path)continue;
                RemoveSourceNode(previous.Node);_nativeProps.Remove(socket);
            }
            if(prop is null)continue;
            var anchor=ResolveSourceSocket(socket)??throw new InvalidDataException("Missing exact NPC socket "+socket);
            var model=SourceModelLoader.Instantiate(path)??throw new InvalidDataException("Original NPC prop load failed: "+SourceModelLoader.LastError);
            anchor.AddChild(model);
            if(preserveSourceRootScale){model.Position=Vector3.Zero;model.Rotation=Vector3.Zero;}
            else model.Transform=Transform3D.Identity;
            RegisterSourceModel(model);_nativeProps[socket]=(path,model);
        }
    }
    public void SetMounted(bool mounted)
    {
        if(NativePresentation&&mounted)throw new InvalidDataException("Native mount resource binding unavailable");
        if(_mounted==mounted||_model is null)return;_mounted=mounted;_playing="";if(_name is not null)_name.Position=new Vector3(0,.08f,mounted?-1.8f:-1.12f);
        if(mounted)
        {
            var path="res://assets/characters/pet_mod001.gltf";
            _mountModel=SourceModelLoader.Instantiate(path);if(_mountModel is null){_mounted=false;return;}
            _facing.AddChild(_mountModel);_mountAnim=FindAnimation(_mountModel);
            RegisterSourceModel(_mountModel);
            var anchor=_mountModel.FindChild("$mount",true,false) as Node3D;
            if(anchor is null){GD.PushError("Source horse has no mount attachment");_mounted=false;_mountModel.QueueFree();_mountModel=null;return;}
            if(_mountAnim is not null)foreach(var n in _mountAnim.GetAnimationList())if(n=="idle"||n=="run")_mountAnim.GetAnimation(n).LoopMode=Animation.LoopModeEnum.Linear;
            _model.Reparent(anchor,false);_model.Transform=Transform3D.Identity;
        }
        else
        {
            _model.Reparent(_facing,false);_model.Transform=_originalModelTransform;if(_mountModel is not null)RemoveSourceNode(_mountModel);_mountModel=null;_mountAnim=null;
        }
        Play(_moving?"run":"idle");
    }
    private void RegisterSourceModel(Node node)
    {
        if (node is MeshInstance3D mesh && !_sourceMeshes.ContainsKey(mesh.GetInstanceId()))
        {
            _sourceMeshes.Add(mesh.GetInstanceId(),mesh);var materials=new List<Material>();_sourceMaterials[mesh.GetInstanceId()]=materials;
            // LocatableController assigns every loaded body/weapon renderer the
            // model layer. The approved correction uses one feet-root Z order.
            // Source Unlit/AlphaShader clips alpha at .5, blends straight alpha,
            // uses transparent queue 3000 and writes depth; no depth prepass.
            if (mesh.Mesh is { } geometry)
                for (int surface = 0; surface < geometry.GetSurfaceCount(); surface++)
                    if (mesh.GetActiveMaterial(surface) is StandardMaterial3D source && source.AlbedoTexture is { } texture)
                    {
                        var material = SourceMaterials.Create(texture, "alpha", true, source.AlphaScissorThreshold, source.AlbedoColor, false, textureRepeat:source.TextureRepeat);
                        materials.Add(material); mesh.SetSurfaceOverrideMaterial(surface, material);
                    }
            if (!_deferPreparedOrder) SourceRenderOrder.Track(mesh, 8, 0, 3000, -GlobalPosition.Z, this);
        }
        foreach (Node child in node.GetChildren()) RegisterSourceModel(child);
    }
    public override void _ExitTree()
    {
        CancelAll31SourceMotion(); // Strong lifecycle retirement, never interaction preservation.
        WakeConfiguredIdleAnimation(); _configuredIdleBudget = null; _configuredIdleEnvelope = null;
        foreach(var mesh in _sourceMeshes.Values)if(GodotObject.IsInstanceValid(mesh)){SourceRenderOrder.Forget(mesh);ClearOverrides(mesh);}
        foreach (var materials in _sourceMaterials.Values)foreach(var material in materials)material.Dispose();
        _sourceMaterials.Clear(); _sourceMeshes.Clear();
        ReleaseDetachedPreparationResources();
    }
    private void RemoveSourceNode(Node node)
    {
        Unregister(node);node.GetParent()?.RemoveChild(node);node.QueueFree();
        void Unregister(Node n)
        {
            foreach(Node child in n.GetChildren())Unregister(child);
            if(n is not MeshInstance3D mesh)return;
            ulong id=mesh.GetInstanceId();SourceRenderOrder.Forget(mesh);_sourceMeshes.Remove(id);ClearOverrides(mesh);
            if(_sourceMaterials.Remove(id,out var materials))foreach(var material in materials)material.Dispose();
        }
    }
    private static void ClearOverrides(MeshInstance3D mesh)
    {if(mesh.Mesh is { } geometry)for(int surface=0;surface<geometry.GetSurfaceCount();surface++)mesh.SetSurfaceOverrideMaterial(surface,null);}
    private static Skeleton3D? FindSkeleton(Node n)
    {if(n is Skeleton3D s)return s;foreach(var c in n.GetChildren()){var found=FindSkeleton(c);if(found is not null)return found;}return null;}
    public void SetSelected(bool selected){if(_ring is not null)_ring.Visible=selected&&!Dead;}
    public void Action(string action,double duration=.55){if(Dead)return;_actionTime=duration;Play(action);}
    internal bool PlayNativeCombatCastAnimation(string sourceClip,long sequence,double elapsedSeconds,double remainingSeconds)
    {
        if(!NativePresentation||Dead||sequence<=_nativeCombatActionSequence||sourceClip!=Jianxia2.Client.NativeCombatCastAnimationAdmission.SourceClip||
            !double.IsFinite(elapsedSeconds)||!double.IsFinite(remainingSeconds)||elapsedSeconds<0||remainingSeconds<=0||
            _playing is "hurt" or "death" or "k_hit_m1" or "die_m1"||_anim is null||!GodotObject.IsInstanceValid(_anim)||
            _anim.IsQueuedForDeletion()||!_anim.IsInsideTree())return false;
        string? actual=_anim.GetAnimationList().FirstOrDefault(name=>name==sourceClip||name.EndsWith("/"+sourceClip,StringComparison.Ordinal));
        if(actual is null)return false;
        var animation=_anim.GetAnimation(actual);
        if(animation is null||!double.IsFinite(animation.Length)||animation.Length<=elapsedSeconds)return false;
        _nativeCombatActionSequence=sequence;
        _actionTime=remainingSeconds;
        _anim.Stop();
        _anim.Play(actual,0,1,false);
        _anim.Seek(Math.Min(elapsedSeconds,animation.Length),true);
        _playing=sourceClip;_playingSpeed=1;
        return true;
    }
    public void FacePoint(Vector3 p){_npcFacingOwner=null;var d=p-Position;if(d.LengthSquared()>.001f)_desiredHeading=Mathf.Atan2(-d.X,-d.Z);}
    public override void _Process(double delta)
    {
        TickConfiguredIdleAnimation(delta);
        TickAuthoritativeMotion(delta);
        if(_predictedMotion is not null)
        {
            var before=Position;var pose=_predictedMotion(delta,checked((long)Engine.GetProcessFrames()));
            Position=pose.Position;_initializedPosition=true;_moving=pose.Moving&&!Dead;
            // Retained idle route tangents have no heading ownership. Include
            // actual displacement so the final arrival frame still turns.
            if(MovementMayFace&&(pose.Moving||Position.DistanceSquaredTo(before)>1e-10f)&&pose.Direction.LengthSquared()>1e-10f)
                _heading=_desiredHeading=Mathf.Atan2(-pose.Direction.X,-pose.Direction.Z);
        }
        else if(_snapshotMotion is not null)
        {
            var before=Position;var point=_snapshotMotion.Step(delta);Position=new(point.X,point.Y,point.Z);
            var tangent=Position-before;tangent.Y=0;
            // NEW configured hero opt-in: replayed points own displayed motion.
            // Once caught up, do not keep running in place on the last packet's
            // inferred moving flag. Other buffered actor modes retain old policy.
            _moving=AuthoritativeLocomotion(_snapshotLocomotionStopsWhenCaughtUp
                ? _snapshotMotion.PendingPoints>0||_snapshotMotion.IsMoving
                : _snapshotMotion.WantsLocomotion)&&!Dead;
            if(MovementMayFace&&tangent.LengthSquared()>1e-10f)
            {
                // The reflected original forward axis is -Z. Follow the actual
                // rendered segment, never the unreceived final destination.
                _heading=_desiredHeading=Mathf.Atan2(-tangent.X,-tangent.Z);
            }
        }
        else Position=Position.Lerp(DesiredPosition,Mathf.Min(1,(float)delta*14));
        if(!Dead)_heading=Mathf.LerpAngle(_heading,_desiredHeading,Mathf.Min(1,(float)delta*12));if(_facing is not null)_facing.Rotation=new Vector3(0,_heading,0);
        if(_trainingPlayback||SourceSkillHoldsAnimation)return;
        if(_actionTime>0){_actionTime-=delta;return;}if(!Dead)Play(_moving?"run":"idle");
    }
    private void Play(string name)
    {
        if (_deferPreparedOrder) { _preparedAnimation=name; return; }
        if (TryPlayConfiguredNpcIdle(name)) return;
        if (name != "idle") WakeConfiguredIdleAnimation();
        if(_mounted&&_mountAnim is not null){string horse=_moving?"run":"idle";if(_mountAnim.CurrentAnimation!=horse)_mountAnim.Play(horse,.1);if(name=="idle"||name=="run")name="ride_"+name;}
        float speed=SourceAnimationSpeed(name);
        if(_anim is null||_playing==name&&_playingSpeed==speed)return;
        string lookup=ResolveSourceLocomotion(name);
        var actual=_anim.GetAnimationList().FirstOrDefault(x=>x==lookup||x.EndsWith("/"+lookup,StringComparison.Ordinal));
        // A changed rate resumes the same Godot track at its current position.
        // Unchanged rates do not call Play every frame. Per-play customSpeed
        // leaves direct training/skill Play calls at their existing default1.
        if(actual is null)return;
        double blend=SelectConfiguredHeroArrivalBlend(_playing,name,_snapshotLocomotionStopsWhenCaughtUp,
            _snapshotMotion is not null,_predictedMotion is not null,_mounted,Dead,
            _actionTime<=0&&!_trainingPlayback&&!SourceSkillHoldsAnimation,
            _playing=="run"&&name=="idle"&&HasConfiguredHeroArrivalBlendOwner());
        _anim.Play(actual,blend,speed);_playing=name;_playingSpeed=speed;
    }
}
