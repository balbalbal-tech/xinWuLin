using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Ranmu;
namespace Jianxia2.Client.QA;

// Read-only adaptation of the exercised GS24/GS38 production witnesses.
// Never drives a source clock, actor pose, receipt, HP, FX or node lifetime.
internal partial class RanmuLiveWitness : Node
{
    private AdventureView _view=null!;private ActorView _caster=null!,_target=null!;
    private Func<bool> _canonicalChanged=null!;
    private ZhanmoUnityVisuals? _module;private ZhanmoSourceAnimation? _animation;private ZhanmoWeaponTrail? _ready;
    private readonly List<object> _frames=[],_events=[];private readonly List<Action> _detach=[];
    private long _priorOwner;private bool _started,_detached,_downStarted,_animationNatural,_animationInvalid,_readyNatural;
    private ulong _downTicks;private int _soundNodes;
    private int _baseImpact,_baseHurt,_baseDeath,_baseDamageText,_baseMissText,_baseSound;
    internal string? Failure {get;private set;}
    internal bool PreCastObserved {get;private set;}
    internal bool NoEarlyFeedback {get;private set;}=true;
    internal bool CanonicalBeforeFeedback {get;private set;}=true;
    internal bool ReadyBeforeCast {get;private set;}
    internal bool Animation123BeforeCast {get;private set;}
    internal bool FeedbackDueObserved {get;private set;}
    internal bool FullKeyTailObserved {get;private set;}
    internal bool FullKeyExtentCompleted=>_animationNatural;
    internal bool NoInventedGoHitOrSound {get;private set;}=true;
    internal int SoundStarts=>_soundNodes;
    internal bool Complete=>Failure is null&&Valid(_module)&&_module!.CastOwner>_priorOwner&&_module.ActiveNodeCount==0&&
        _animationNatural&&_animationInvalid&&_readyNatural&&FeedbackDueObserved&&NoInventedGoHitOrSound;
    private static bool Exists(GodotObject? n)=>n is not null&&GodotObject.IsInstanceValid(n);
    private static bool Valid(Node? n)=>Exists(n)&&!n!.IsQueuedForDeletion()&&n.IsInsideTree();
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    internal void Begin(AdventureView view,ActorView caster,ActorView target,Func<bool> canonicalChanged)
    {
        if(_started||!IsInsideTree()||!Valid(view)||!Valid(caster)||!Valid(target))throw new InvalidDataException("ranmu_observer_context");
        _view=view;_caster=caster;_target=target;_canonicalChanged=canonicalChanged;_started=true;
        var adapter=view.QaVisualAdapter;
        if(adapter is not null)
        {
            _module=Nodes(adapter).OfType<ZhanmoUnityVisuals>().SingleOrDefault();_priorOwner=_module?.CastOwner??0;
            _baseImpact=adapter.ImpactCount;_baseHurt=adapter.HurtCount;_baseDeath=adapter.DeathCount;
            _baseDamageText=adapter.DamageTextCount;_baseMissText=adapter.MissTextCount;_baseSound=adapter.HitSoundCount;
        }
        ProcessPriority=100;GetTree().NodeAdded+=NodeAdded;SetProcess(true);
    }
    internal void MarkPhysicalDown()
    {if(_downStarted)throw new InvalidOperationException("ranmu_second_down_same_cast");_downStarted=true;_downTicks=Time.GetTicksMsec();}
    private void Event(string kind,object? details=null)
    {
        if(_events.Count>=32){Failure??="ranmu_event_observation_limit";return;}
        _events.Add(new{kind,ticks=Time.GetTicksMsec(),frame=Engine.GetProcessFrames(),moduleAge=Valid(_module)?_module!.Age:(double?)null,details});
    }
    private void NodeAdded(Node node)
    {
        if(!_started||_detached||!_downStarted)return;
        try
        {
            if(node is ZhanmoUnityVisuals module&&node.GetParent() is CombatTestVisualAdapter adapter&&ReferenceEquals(adapter,_view.QaVisualAdapter))
            {_module=module;Event("module_added");}
            if(node is ZhanmoSourceAnimation animation&&ReferenceEquals(node.GetParent(),_caster))
            {
                if(_animation is not null){Failure??="second_sampler_one_cast";return;}_animation=animation;
                Action exit=()=>{_animationNatural=animation.Completed&&animation.Age==RanmuPresentationProfile.KeyExtent&&animation.Data?.IsRanmu==true;
                    Event("animation_exit",new{animation.Age,animation.Completed,clip=animation.Data?.ClipName});};
                animation.TreeExiting+=exit;_detach.Add(()=>{if(Exists(animation))animation.TreeExiting-=exit;});Event("original_animation_added");
            }
            if(node is ZhanmoWeaponTrail ready&&ReferenceEquals(node.GetParent(),_module))
            {if(_ready is not null){Failure??="second_ready_one_cast";return;}_ready=ready;Event("original_ready_added");}
            if(node is AudioStreamPlayer&&ReferenceEquals(node.GetParent(),_module))
            {_soundNodes++;NoInventedGoHitOrSound=false;Failure??="ranmu_original_empty_sound_fields_but_sound_created";Event("unexpected_sound_node");}
        }
        catch(Exception e){Failure??="node_observation_"+e.GetType().Name;}
    }
    public override void _Process(double delta)
    {
        if(!_started||_detached||!_downStarted||Failure is not null)return;
        Capture("frame");if(Time.GetTicksMsec()-_downTicks>8000&&!Complete)Failure??="natural_observation_timeout8s";
    }
    internal void Capture(string moment)
    {
        if(!_started||_detached||!_downStarted)return;
        if(_frames.Count>=2048){Failure??="frame_observation_limit";return;}
        try
        {
            var adapter=_view.QaVisualAdapter;var module=_module;
            if(!Valid(module)||module!.CastOwner<=_priorOwner)return;
            if(_animation is not null&&!Exists(_animation))_animationInvalid=true;
            double age=module.Age;bool pending=adapter?.ZhanmoFeedbackPending==true;
            bool originalPose=false;double maxPosition=0,maxRotation=0,maxScale=0;int paths=0;
            if(Valid(_animation)&&_animation!.Data is{} data&&!_animation.Finished)
            {
                double time=Math.Min(_animation.Age,data.SourceKeyExtent);
                originalPose=data.IsRanmu&&data.ClipName==RanmuPresentationProfile.ClipName&&data.AppearanceId==1011&&_animation.BoundTrackCount==123;
                foreach(var group in data.Tracks.GroupBy(t=>t.Path))
                {
                    var pose=_animation.ReadBoundPose(group.Key);if(pose is null){originalPose=false;continue;}paths++;
                    maxPosition=Math.Max(maxPosition,pose.Position.DistanceTo(ZhanmoSourceData.Reflect(group.Single(t=>t.Kind=="Position").Vector(time))));
                    maxRotation=Math.Max(maxRotation,1-Math.Abs(pose.Rotation.Dot(group.Single(t=>t.Kind=="Rotation").Rotation(time))));
                    maxScale=Math.Max(maxScale,pose.Scale.DistanceTo(group.Single(t=>t.Kind=="Scale").Vector(time)));
                }
                originalPose&=paths==41&&maxPosition<.0001&&maxRotation<.0001&&maxScale<.0001;
                if(originalPose&&_animation.Age>1&&_animation.Age<RanmuPresentationProfile.KeyExtent)FullKeyTailObserved=true;
            }
            bool readyMesh=false;
            if(Valid(_ready)&&!_ready!.Finished&&_ready.DurationMilliseconds==1033)
            {
                var meshData=_ready.Snapshot();var meshNode=Nodes(_ready).OfType<MeshInstance3D>().SingleOrDefault(n=>n.Name=="OriginalXftWeaponTrail");
                if(meshNode?.Mesh is ArrayMesh mesh&&mesh.GetSurfaceCount()==1)
                {
                    using var arrays=mesh.SurfaceGetArrays(0);var v=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var ix=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                    readyMesh=v.Length==90&&ix.Length==348&&v.SequenceEqual(meshData.Vertices.Select(x=>new Vector3(x.X,x.Y,x.Z)))&&ix.SequenceEqual(meshData.Indices);
                }
            }
            if(Exists(_ready)&&_ready!.Finished&&_ready.Age>=1.033&&_ready.Diagnostic=="original_ready_duration_complete")_readyNatural=true;
            NoInventedGoHitOrSound&=adapter!.ImpactCount==_baseImpact&&adapter.HitSoundCount==_baseSound&&!module.SoundPlaying&&_soundNodes==0;
            if(age<.666&&pending)
            {
                PreCastObserved=true;CanonicalBeforeFeedback&=_canonicalChanged();ReadyBeforeCast|=readyMesh;Animation123BeforeCast|=originalPose;
                NoEarlyFeedback&=adapter.ImpactCount==_baseImpact&&adapter.HurtCount==_baseHurt&&adapter.DeathCount==_baseDeath&&
                    adapter.DamageTextCount==_baseDamageText&&adapter.MissTextCount==_baseMissText&&adapter.HitSoundCount==_baseSound;
            }
            if(age>=.666-1e-12&&module.CastDue&&!pending)FeedbackDueObserved=true;
            _frames.Add(new{moment,frame=Engine.GetProcessFrames(),ticks=Time.GetTicksMsec(),age,module.CastDue,module.Active,module.ActiveNodeCount,pending,
                canonicalChanged=_canonicalChanged(),originalPose,paths,maxPosition,maxRotation,maxScale,readyMesh,
                animationAge=Exists(_animation)?_animation!.Age:(double?)null,readyAge=Exists(_ready)?_ready!.Age:(double?)null,
                readyDurationMs=Exists(_ready)?_ready!.DurationMilliseconds:(int?)null,
                impact=adapter.ImpactCount-_baseImpact,hurt=adapter.HurtCount-_baseHurt,death=adapter.DeathCount-_baseDeath,
                damageText=adapter.DamageTextCount-_baseDamageText,missText=adapter.MissTextCount-_baseMissText,
                sounds=adapter.HitSoundCount-_baseSound,soundPlaying=module.SoundPlaying,NoInventedGoHitOrSound,FullKeyTailObserved,module.Diagnostic});
        }
        catch(Exception e){Failure??="frame_observation_"+e.GetType().Name;}
    }
    internal object Evidence()=>new{complete=Complete,Failure,PreCastObserved,NoEarlyFeedback,CanonicalBeforeFeedback,ReadyBeforeCast,Animation123BeforeCast,
        FeedbackDueObserved,FullKeyTailObserved,FullKeyExtentCompleted,NoInventedGoHitOrSound,SoundStarts,animationNatural=_animationNatural,animationInvalid=_animationInvalid,readyNatural=_readyNatural,
        frames=_frames,events=_events,manualAdvance=false,pixelsReviewed=false,audibilityTested=false,sourceClientSkillId=11037,
        sourceKeyExtent=1.0333334,serializedClipStopTime=1,readyDurationMs=1033,newDefaultCastMs=666,originalGoHitSoundFieldsEmpty=true,missileEventImplemented=false};
    internal void Detach(){if(_detached)return;_detached=true;SetProcess(false);if(_started)GetTree().NodeAdded-=NodeAdded;foreach(var detach in _detach)detach();_detach.Clear();}
    public override void _ExitTree()=>Detach();
}
