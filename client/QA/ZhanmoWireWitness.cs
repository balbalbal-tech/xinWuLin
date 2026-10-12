using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Read-only production observation. No production clock, pose, receipt or node lifetime is written.
internal partial class ZhanmoWireWitness : Node
{
    private AdventureView _view=null!;private ActorView _caster=null!,_target=null!;
    private Func<object> _canonical=null!;private Func<object> _capture=null!;private Func<bool> _canonicalChanged=null!,_canonicalDead=null!;
    private ZhanmoSourceAnimation? _animation;private ZhanmoWeaponTrail? _trail;private ZhanmoUnityVisuals? _module;private AudioStreamPlayer? _sound;
    private readonly List<object> _frames=[],_events=[];private readonly List<Action> _detach=[];
    private bool _started,_detached,_animationNatural,_animationInvalid,_soundFinished,_soundExited;
    private ulong _startedTicks;private bool _downStarted;private double _seconds;
    internal string? Failure {get;private set;}
    internal bool Complete=>Failure is null&&_animationNatural&&_animationInvalid&&_trail is{Finished:true,Age:>=1}&&_soundFinished&&_soundExited;
    internal int FrameCount=>_frames.Count;
    internal bool PreCastPendingObserved {get;private set;}
    internal bool FeedbackDueObserved {get;private set;}
    internal bool PreCastNoFeedback {get;private set;}=true;
    internal bool CanonicalUpdatedBeforeCast {get;private set;}=true;
    internal bool PoseMatchesSource {get;private set;}=true;
    internal bool SourceGeometryObserved {get;private set;}
    internal bool SoundNodeObserved {get;private set;}
    internal bool CanonicalDeathHeldObserved {get;private set;}
    internal bool NativeDeathAfterCastObserved {get;private set;}
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private static bool Exists(GodotObject? n)=>n is not null&&GodotObject.IsInstanceValid(n);
    private static string? Id(GodotObject? n)=>Exists(n)?n!.GetInstanceId().ToString(System.Globalization.CultureInfo.InvariantCulture):null;
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
    private static float[] V(Vector3 p)=>[p.X,p.Y,p.Z];private static float[] Q(Quaternion p)=>[p.X,p.Y,p.Z,p.W];
    internal void Begin(AdventureView view,ActorView caster,ActorView target,Func<object> canonical,Func<object> capture,Func<bool> canonicalChanged,Func<bool> canonicalDead)
    {
        if(_started||!IsInsideTree()||!Valid(view)||!Valid(caster)||!Valid(target))throw new InvalidDataException("zhanmo_witness_begin_context");
        _view=view;_caster=caster;_target=target;_canonical=canonical;_capture=capture;_canonicalChanged=canonicalChanged;_canonicalDead=canonicalDead;_started=true;_startedTicks=Time.GetTicksMsec();
        ProcessPriority=100;GetTree().NodeAdded+=NodeAdded;SetProcess(true);Capture("before_down",0);
    }
    internal void MarkPhysicalDown(){if(_downStarted)throw new InvalidDataException("zhanmo_second_physical_hud_down");_downStarted=true;_startedTicks=Time.GetTicksMsec();}
    private void Structural(string kind,Node n,object? details=null)
    {
        if(_events.Count>=32){Failure??="zhanmo_structural_budget";return;}
        _events.Add(new{kind,instance=Id(n),ticks=Time.GetTicksMsec(),frame=Engine.GetProcessFrames(),processSeconds=_seconds,details});
    }
    private void NodeAdded(Node n)
    {
        if(!_started||_detached)return;
        try
        {
            if(n is ZhanmoSourceAnimation a&&ReferenceEquals(n.GetParent(),_caster))
            {
                if(_animation is not null){Failure??="zhanmo_multiple_actual_samplers";return;}_animation=a;
                Structural("sampler_added",a);
                Action exit=()=>{_animationNatural=a.Finished&&a.Age>=1;Structural("sampler_exiting",a,new{a.Age,a.Finished,natural=_animationNatural});};
                a.TreeExiting+=exit;_detach.Add(()=>{if(Exists(a))a.TreeExiting-=exit;});
            }
            if(n is ZhanmoUnityVisuals module&&n.GetParent() is CombatTestVisualAdapter adapter&&ReferenceEquals(adapter,_view.QaVisualAdapter))
            {if(_module is not null){Failure??="zhanmo_multiple_actual_modules";return;}_module=module;Structural("module_added",module);}
            if(n is ZhanmoWeaponTrail trail&&n.GetParent() is ZhanmoUnityVisuals parent&&ReferenceEquals(parent,_module))
            {if(_trail is not null){Failure??="zhanmo_multiple_actual_trails";return;}_trail=trail;Structural("trail_added",trail);}
            if(n is AudioStreamPlayer sound&&n.GetParent() is ZhanmoUnityVisuals soundOwner&&ReferenceEquals(soundOwner,_module))
            {
                if(_sound is not null){Failure??="zhanmo_multiple_actual_sounds";return;}_sound=sound;SoundNodeObserved=sound.Stream is AudioStreamOggVorbis;
                Structural("sound_added",sound,new{streamType=sound.Stream?.GetType().Name,lengthSeconds=sound.Stream?.GetLength(),bus=sound.Bus.ToString()});
                Action finished=()=>{_soundFinished=true;Structural("sound_finished",sound);};Action exit=()=>{_soundExited=true;Structural("sound_exiting",sound,new{finished=_soundFinished});};
                sound.Finished+=finished;sound.TreeExiting+=exit;_detach.Add(()=>{if(Exists(sound)){sound.Finished-=finished;sound.TreeExiting-=exit;}});
            }
        }
        catch(Exception e){Failure??="zhanmo_node_observer_"+e.GetType().Name;}
    }
    public override void _Process(double delta)
    {
        if(!_started||_detached||Failure is not null)return;
        if(!double.IsFinite(delta)||delta<0||delta>60){Failure="zhanmo_bad_process_delta";return;}
        _seconds+=delta;Capture("frame",delta);
        if(_downStarted&&Time.GetTicksMsec()-_startedTicks>=8000&&!Complete)Failure??="zhanmo_natural_observation_timeout";
    }
    internal void Capture(string moment,double delta=0)
    {
        if(!_started||_detached)return;
        if(_frames.Count>=2048){Failure??="zhanmo_every_frame_budget";return;}
        try
        {
            var adapter=_view.QaVisualAdapter;var module=_module;var sampler=_animation;var trail=_trail;
            if(sampler is not null&&!Exists(sampler))_animationInvalid=true;
            double? age=Valid(module)?module!.Age:null;
            bool pending=Valid(adapter)&&adapter!.ZhanmoFeedbackPending;
            int chant=adapter?.ChantCount??0,impact=adapter?.ImpactCount??0,hurt=adapter?.HurtCount??0,death=adapter?.DeathCount??0,damageText=adapter?.DamageTextCount??0,missText=adapter?.MissTextCount??0;
            if(age is>=0 and<.666&&pending)
            {PreCastPendingObserved=true;PreCastNoFeedback&=impact==0&&hurt==0&&death==0&&damageText==0&&missText==0&&!_target.Dead;CanonicalUpdatedBeforeCast&=_canonicalChanged();CanonicalDeathHeldObserved|=_canonicalDead()&&!_target.Dead;}
            if(age is>=.666&&module?.CastDue==true&&!pending){FeedbackDueObserved=true;NativeDeathAfterCastObserved|=_canonicalDead()&&_target.Dead;}
            var poses=new List<object>();double maximumPositionError=0,maximumRotationError=0,maximumScaleError=0;
            if(Valid(sampler)&&sampler!.Data is{} data&&!sampler.Finished)
            {
                foreach(var group in data.Tracks.GroupBy(t=>t.Path))
                {
                    var actual=sampler.ReadBoundPose(group.Key);if(actual is null){PoseMatchesSource=false;continue;}
                    var p=group.Single(t=>t.Kind=="Position");var r=group.Single(t=>t.Kind=="Rotation");var s=group.Single(t=>t.Kind=="Scale");
                    var expectedPosition=ZhanmoSourceData.Reflect(p.Vector(sampler.Age));var expectedRotation=r.Rotation(sampler.Age);var expectedScale=s.Vector(sampler.Age);
                    double pe=actual.Position.DistanceTo(expectedPosition),re=1-Math.Abs(actual.Rotation.Dot(expectedRotation)),se=actual.Scale.DistanceTo(expectedScale);
                    maximumPositionError=Math.Max(maximumPositionError,pe);maximumRotationError=Math.Max(maximumRotationError,re);maximumScaleError=Math.Max(maximumScaleError,se);
                    poses.Add(new{sourcePath=group.Key,position=V(actual.Position),rotation=Q(actual.Rotation),scale=V(actual.Scale),positionError=pe,rotationError=re,scaleError=se});
                }
                PoseMatchesSource&=poses.Count==41&&sampler.BoundTrackCount==123&&maximumPositionError<.0001&&maximumRotationError<.0001&&maximumScaleError<.0001;
            }
            object? geometry=null;
            if(Valid(trail)&&!trail!.Finished&&trail.VertexCount>0)
            {
                var meshData=trail.Snapshot();var meshNode=Nodes(trail).OfType<MeshInstance3D>().SingleOrDefault(n=>n.Name=="OriginalXftWeaponTrail");
                bool exact=false;int realVertices=0,realIndices=0;
                if(meshNode?.Mesh is ArrayMesh mesh&&mesh.GetSurfaceCount()==1)
                {
                    using var arrays=mesh.SurfaceGetArrays(0);var v=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var ix=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                    realVertices=v.Length;realIndices=ix.Length;exact=v.SequenceEqual(meshData.Vertices.Select(x=>new Vector3(x.X,x.Y,x.Z)))&&ix.SequenceEqual(meshData.Indices);
                }
                SourceGeometryObserved|=exact&&realVertices==90&&realIndices==348;
                geometry=new{instance=Id(trail),trail.Age,trail.Finished,trail.Diagnostic,trail.VertexCount,trail.IndexCount,realVertices,realIndices,meshMatchesObservedGeometry=exact,
                    startWorld=V(trail.StartWorld),endWorld=V(trail.EndWorld),vertices=meshData.Vertices.Select(v=>new[]{v.X,v.Y,v.Z}).ToArray(),indices=meshData.Indices,
                    meshData.SnapshotCount,meshData.RecordedSamples,meshData.TrailWidth,meshData.Active};
            }
            else if(Exists(trail))geometry=new{instance=Id(trail),trail!.Age,trail.Finished,trail.Diagnostic};
            _frames.Add(new{moment,frame=Engine.GetProcessFrames(),ticks=Time.GetTicksMsec(),processSeconds=_seconds,processDelta=delta,
                canonical=_canonical(),capture=_capture(),
                caster=new{instance=Id(_caster),model=_caster.ModelPath,_caster.Dead,clip=_caster.CurrentClip,position=V(_caster.Position)},
                target=new{instance=Id(_target),model=_target.ModelPath,_target.Dead,clip=_target.CurrentClip,position=V(_target.Position)},
                adapter=new{instance=Id(adapter),pending,chant,impact,hurt,death,damageText,missText,active=adapter?.ActiveVisualCount??0,sounds=adapter?.HitSoundCount??0,
                    automaticAdvance=adapter?.AutomaticAdvance,diagnostic=adapter?.Diagnostic},
                module=Valid(module)?new{instance=Id(module),Owner=module!.CastOwner,module.Age,module.Active,module.CastDue,module.SoundCount,module.SoundPlaying,module.Diagnostic}:null,
                animation=Exists(sampler)?new{instance=Id(sampler),sampler!.Age,sampler.Finished,sampler.BoundTrackCount,trackPoses=poses,
                    maximumPositionError,maximumRotationError,maximumScaleError}:null,geometry,
                sound=new{instance=Id(_sound),nodeObserved=SoundNodeObserved,playing=Valid(_sound)&&_sound!.Playing,finished=_soundFinished,exited=_soundExited},
                lastResult=_view.LastCombatTestVisualResult is{} result?new{result.CastPlayed,result.ImpactPlayed,result.TargetReactionPlayed,result.TargetDeathPlayed,result.DamageTextShown,result.MissTextShown,
                    result.FeedbackDeferred,result.PresentationOwner,result.Coverage,result.Diagnostic,result.TargetFeedbackDiagnostic,operationId=result.Receipt.OperationId,sourceClientSkillId=result.Receipt.SourceClientSkillId}:null});
        }
        catch(Exception e){Failure??="zhanmo_frame_observer_"+e.GetType().Name;}
    }
    internal object Evidence()=>new{schema="gs24-native-wire-witness-v1",status=Complete?"PASS":Failure is null?"INCOMPLETE":"FAIL",error=Failure,
        frames=_frames,events=_events,frameCount=_frames.Count,complete=Complete,preCastPendingObserved=PreCastPendingObserved,preCastNoFeedback=PreCastNoFeedback,
        feedbackDueObserved=FeedbackDueObserved,canonicalUpdatedBeforeCast=CanonicalUpdatedBeforeCast,canonicalDeathHeldObserved=CanonicalDeathHeldObserved,nativeDeathAfterCastObserved=NativeDeathAfterCastObserved,poseMatchesSource=PoseMatchesSource,sourceGeometryObserved=SourceGeometryObserved,soundNodeObserved=SoundNodeObserved,
        animationNatural=_animationNatural,animationInvalid=_animationInvalid,trailNatural=Exists(_trail)&&_trail!.Finished&&_trail.Age>=1&&_trail.Diagnostic=="original_ready_duration_complete",
        soundFinished=_soundFinished,soundExited=_soundExited,limits=new{frames=2048,secondsAfterDown=8},
        claims=new{pixelsReviewed=false,audibilityTested=false,productionClockManuallyAdvanced=false,sourceClipNameClaimedFromActualSampler=true}};
    internal void Detach(){if(_detached)return;_detached=true;SetProcess(false);if(_started)GetTree().NodeAdded-=NodeAdded;foreach(var action in _detach)action();_detach.Clear();}
    public override void _ExitTree()=>Detach();
}
