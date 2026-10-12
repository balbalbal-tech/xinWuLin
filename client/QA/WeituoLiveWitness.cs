using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
namespace Jianxia2.Client.QA;

// Read-only observations on the actual receipt-owned production nodes. Never
// calls Begin/Play/Advance/Retire on any visual, actor, receipt or saved state.
internal partial class WeituoLiveWitness : Node
{
    private AdventureView _view=null!;private ActorView _caster=null!,_target=null!;
    private Func<bool> _canonicalChanged=null!;
    private WeituoUnityVisuals? _module;private WeituoSourceAnimation? _animation;
    private WeituoReadyEffect? _ready;private WeituoMeshImpact? _hit;private AudioStreamPlayer? _sound;
    private readonly List<object> _frames=[],_events=[];private readonly List<Action> _detach=[];
    private readonly HashSet<ulong> _playingSounds=[];
    private long _priorOwner;private bool _started,_detached,_downStarted,_animationNatural,_readyNatural,_hitNatural,_soundFinished;
    private ulong _downTicks;
    private int _baseImpact,_baseHurt,_baseDeath,_baseDamageText,_baseMissText,_baseSound;
    internal string? Failure {get;private set;}
    internal bool PreCastObserved {get;private set;}
    internal bool NoEarlyFeedback {get;private set;}=true;
    internal bool CanonicalBeforeFeedback {get;private set;}=true;
    internal bool ReadyBeforeCast {get;private set;}
    internal bool Animation123BeforeCast {get;private set;}
    internal bool FeedbackDueObserved {get;private set;}
    internal bool HitStartedAfterCast {get;private set;}
    internal int HitLayers {get;private set;}
    internal int SoundStarts=>_playingSounds.Count;
    internal bool Complete=>Failure is null&&Valid(_module)&&_module!.CastOwner>_priorOwner&&
        !_module.Active&&_module.ActiveNodeCount==0&&_animationNatural&&_readyNatural&&
        FeedbackDueObserved&&(_hit is null||_hitNatural&&_soundFinished);
    private static bool Exists(GodotObject? n)=>n is not null&&GodotObject.IsInstanceValid(n);
    private static bool Valid(Node? n)=>Exists(n)&&!n!.IsQueuedForDeletion()&&n.IsInsideTree();
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static Vector3 V(System.Numerics.Vector3 v)=>new(v.X,v.Y,v.Z);
    private static Quaternion Q(System.Numerics.Quaternion q)=>new(q.X,q.Y,q.Z,q.W);
    internal void Begin(AdventureView view,ActorView caster,ActorView target,Func<bool> canonicalChanged)
    {
        if(_started||!IsInsideTree()||!Valid(view)||!Valid(caster)||!Valid(target))throw new InvalidDataException("weituo_observer_context");
        _view=view;_caster=caster;_target=target;_canonicalChanged=canonicalChanged;_started=true;
        var adapter=view.QaVisualAdapter;
        if(adapter is not null)
        {
            _module=Nodes(adapter).OfType<WeituoUnityVisuals>().SingleOrDefault();_priorOwner=_module?.CastOwner??0;
            _baseImpact=adapter.ImpactCount;_baseHurt=adapter.HurtCount;_baseDeath=adapter.DeathCount;
            _baseDamageText=adapter.DamageTextCount;_baseMissText=adapter.MissTextCount;_baseSound=adapter.HitSoundCount;
        }
        ProcessPriority=100;GetTree().NodeAdded+=NodeAdded;SetProcess(true);
    }
    internal void MarkPhysicalDown()
    {if(_downStarted)throw new InvalidOperationException("weituo_second_down_same_cast");_downStarted=true;_downTicks=Time.GetTicksMsec();}
    private void Event(string kind,object? details=null)
    {
        if(_events.Count>=32){Failure??="weituo_event_observation_limit";return;}
        _events.Add(new{kind,ticks=Time.GetTicksMsec(),frame=Engine.GetProcessFrames(),moduleAge=Valid(_module)?_module!.Age:(double?)null,details});
    }
    private void NodeAdded(Node node)
    {
        if(!_started||_detached||!_downStarted)return;
        try
        {
            if(node is WeituoUnityVisuals module&&node.GetParent() is CombatTestVisualAdapter adapter&&ReferenceEquals(adapter,_view.QaVisualAdapter))
            {_module=module;Event("module_added");}
            if(node is WeituoSourceAnimation animation&&ReferenceEquals(node.GetParent(),_caster))
            {
                if(_animation is not null){Failure??="second_sampler_one_cast";return;}_animation=animation;
                Action exit=()=>{_animationNatural=animation.Completed&&animation.Age==1;Event("animation_exit",new{animation.Age,animation.Completed});};
                animation.TreeExiting+=exit;_detach.Add(()=>{if(Exists(animation))animation.TreeExiting-=exit;});
                Event("original_animation_added");
            }
            if(node is WeituoReadyEffect ready&&ReferenceEquals(node.GetParent(),_module))
            {
                if(_ready is not null){Failure??="second_ready_one_cast";return;}_ready=ready;
                Action exit=()=>{_readyNatural=ready.Finished&&ready.Age>=1.5;Event("ready_exit",new{ready.Age,ready.Finished});};
                ready.TreeExiting+=exit;_detach.Add(()=>{if(Exists(ready))ready.TreeExiting-=exit;});Event("original_ready_added");
            }
            if(node is WeituoMeshImpact hit&&(ReferenceEquals(node.GetParent(),_module)||_target.IsAncestorOf(hit)))
            {
                if(ReferenceEquals(_hit,hit))return;
                if(_hit is not null){Failure??="second_hit_one_cast";return;}_hit=hit;
                HitStartedAfterCast=Valid(_module)&&_module!.CastDue&&_module.Age>=.166-1e-12;
                Action exit=()=>{if(!hit.Finished)return;_hitNatural=hit.Age>=1.5;Event("hit_exit",new{hit.Age,hit.Finished});};
                hit.TreeExiting+=exit;_detach.Add(()=>{if(Exists(hit))hit.TreeExiting-=exit;});Event("original_hit_added");
            }
            if(node is AudioStreamPlayer sound&&ReferenceEquals(node.GetParent(),_module))
            {
                if(_sound is not null){Failure??="second_wtq_one_cast";return;}_sound=sound;
                Action finished=()=>{_soundFinished=true;Event("wtq_finished");};sound.Finished+=finished;
                _detach.Add(()=>{if(Exists(sound))sound.Finished-=finished;});Event("wtq_node_added");
            }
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
            double age=module.Age;bool pending=adapter?.WeituoFeedbackPending==true;
            bool originalPose=false;double maxPosition=0,maxRotation=0,maxScale=0;int paths=0;
            if(Valid(_animation)&&_animation!.Data is{} data&&!_animation.Finished)
            {
                double time=Math.Min(_animation.Age,WeituoSourceData.KeyExtent);originalPose=_animation.BoundTrackCount==123;
                foreach(var group in data.Tracks.GroupBy(t=>t.Path))
                {
                    var pose=_animation.ReadBoundPose(group.Key);if(pose is null){originalPose=false;continue;}paths++;
                    maxPosition=Math.Max(maxPosition,pose.Position.DistanceTo(V(WeituoSourceData.Reflect(group.Single(t=>t.Kind=="Position").Vector(time)))));
                    maxRotation=Math.Max(maxRotation,1-Math.Abs(pose.Rotation.Dot(Q(group.Single(t=>t.Kind=="Rotation").Rotation(time)))));
                    maxScale=Math.Max(maxScale,pose.Scale.DistanceTo(V(group.Single(t=>t.Kind=="Scale").Vector(time))));
                }
                originalPose&=paths==41&&maxPosition<.0001&&maxRotation<.0001&&maxScale<.0001;
            }
            bool readyMesh=Valid(_ready)&&_ready!.ParticleVisible&&_ready.ParticleForInspection?.Mesh is ArrayMesh mesh&&mesh.GetSurfaceCount()==1&&mesh.SurfaceGetArrayLen(0)==48&&mesh.SurfaceGetArrayIndexLen(0)==117;
            if(age<.166&&pending)
            {
                PreCastObserved=true;CanonicalBeforeFeedback&=_canonicalChanged();ReadyBeforeCast|=readyMesh;Animation123BeforeCast|=originalPose;
                NoEarlyFeedback&=adapter!.ImpactCount==_baseImpact&&adapter.HurtCount==_baseHurt&&adapter.DeathCount==_baseDeath&&
                    adapter.DamageTextCount==_baseDamageText&&adapter.MissTextCount==_baseMissText&&adapter.HitSoundCount==_baseSound&&_hit is null&&_sound is null;
            }
            if(age>=.166-1e-12&&module.CastDue&&!pending)FeedbackDueObserved=true;
            if(Valid(_hit))
            {
                var displays=_hit!.DisplaysForInspection.ToArray();
                if(_hit.AllocatedParticleCount==7&&displays.Select(d=>d.Layer).Order().SequenceEqual(Enumerable.Range(1,7))&&
                    displays.All(d=>Valid(d.Node)&&d.Node.Mesh is ArrayMesh&&d.Node.MaterialOverride==d.Material))HitLayers=7;
            }
            if(Valid(_sound)&&_sound!.Playing&&_sound.Stream is AudioStreamOggVorbis)_playingSounds.Add(_sound.GetInstanceId());
            _frames.Add(new{moment,frame=Engine.GetProcessFrames(),ticks=Time.GetTicksMsec(),age,module.CastDue,module.Active,module.ActiveNodeCount,pending,
                canonicalChanged=_canonicalChanged(),originalPose,paths,maxPosition,maxRotation,maxScale,readyMesh,
                animationAge=Exists(_animation)?_animation!.Age:(double?)null,readyAge=Exists(_ready)?_ready!.Age:(double?)null,
                hitAge=Exists(_hit)?_hit!.Age:(double?)null,hitLayers=HitLayers,hitVisible=Valid(_hit)?_hit!.VisibleCount:0,
                impact=adapter!.ImpactCount-_baseImpact,hurt=adapter.HurtCount-_baseHurt,death=adapter.DeathCount-_baseDeath,
                damageText=adapter.DamageTextCount-_baseDamageText,missText=adapter.MissTextCount-_baseMissText,
                sounds=adapter.HitSoundCount-_baseSound,soundPlaying=Valid(_sound)&&_sound!.Playing,module.Diagnostic});
        }
        catch(Exception e){Failure??="frame_observation_"+e.GetType().Name;}
    }
    internal object Evidence()=>new{complete=Complete,Failure,PreCastObserved,NoEarlyFeedback,CanonicalBeforeFeedback,ReadyBeforeCast,Animation123BeforeCast,
        FeedbackDueObserved,HitStartedAfterCast,HitLayers,SoundStarts,animationNatural=_animationNatural,readyNatural=_readyNatural,hitNatural=_hitNatural,soundFinished=_soundFinished,
        frames=_frames,events=_events,manualAdvance=false,pixelsReviewed=false,audibilityTested=false};
    internal void Detach(){if(_detached)return;_detached=true;SetProcess(false);if(_started)GetTree().NodeAdded-=NodeAdded;foreach(var detach in _detach)detach();_detach.Clear();}
    public override void _ExitTree()=>Detach();
}
