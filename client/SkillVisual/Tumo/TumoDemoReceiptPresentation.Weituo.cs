using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Weituo;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private sealed class WeituoTail(long owner)
    {
        internal readonly long Owner=owner;
        internal WeituoReadyEffect? Ready;
        internal WeituoMeshImpact? Impact;
        internal AudioStreamPlayer? Sound;
        internal ActorView? Target;
        internal Func<bool>? Current;
        internal Action? TargetExit;
    }
    private WeituoSourceData? _weituoSource;
    private WeituoHitSourceData? _weituoHitSource;
    private WeituoSourceAnimation? _weituoAnimation;
    private readonly List<WeituoTail> _weituoTails=[];
    internal int WeituoImpactCount {get;private set;}
    internal int WeituoHitSoundCount {get;private set;}
    internal int WeituoReadyCount {get;private set;}
    internal int WeituoActiveCount => (_weituoAnimation is {Finished:false}?1:0)+
        _weituoTails.Sum(t=>(t.Ready is {Finished:false}?1:0)+(t.Impact is {Finished:false}?1:0)+(Valid(t.Sound)?1:0));

    private void StartWeituoChant(long owner)
    {
        _weituoSource ??= WeituoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
            WeituoSourceData.Root+"weituo-ready-source.json",default,1_500_000));
        if(!_caster!.TryReserveWeituoAnimationOwner(out long lease))throw new InvalidOperationException("root_weituo_actor_lease");
        _weituoAnimation=new WeituoSourceAnimation{AutomaticAdvance=false};_caster.AddChild(_weituoAnimation);
        if(!_weituoAnimation.Initialize(_caster,_weituoSource,lease))throw new InvalidDataException("root_weituo_original123_binding");
        if(_weituoTails.Count>=32)throw new InvalidDataException("root_weituo_visual_capacity");
        var tail=new WeituoTail(owner);_weituoTails.Add(tail);
        // Original Ready has a1.5s root with a single.3s visible particle. Its
        // lifetime is independent from the NEW1000ms normal197 and source clip.
        try
        {
            tail.Ready=new WeituoReadyEffect();AddChild(tail.Ready);tail.Ready.Initialize(_caster,_weituoSource,owner);
            WeituoReadyCount++;
        }
        catch(Exception error)
        {
            tail.Ready?.Retire(owner);tail.Ready=null;
            GD.PushWarning("root_weituo_ready_unavailable_once:"+error.GetType().Name+":"+error.Message);
        }
    }
    private void BindWeituoTarget(long owner,ActorView target,Func<bool> current)
    {
        var tail=_weituoTails.SingleOrDefault(t=>t.Owner==owner);
        if(tail is null)return;
        tail.Target=target;tail.Current=current;
        tail.TargetExit=()=>ReleaseWeituoTail(tail);target.TreeExiting+=tail.TargetExit;
    }
    private bool PlayWeituoImpact(long owner,ActorView target,Func<bool> current)
    {
        var tail=_weituoTails.SingleOrDefault(t=>t.Owner==owner);
        // An optional action/Ready failure does not withdraw a confirmed damage
        // receipt. Geometry/audio retain the exact outer identity and ordinal gate.
        if(tail is null)
        {
            if(_weituoTails.Count>=32)return false;
            tail=new WeituoTail(owner);_weituoTails.Add(tail);BindWeituoTarget(owner,target,current);
        }
        bool shown=false;
        try
        {
            _weituoHitSource ??= WeituoHitSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                WeituoHitSourceData.Root+"weituo-hit-source.json",default,1_500_000));
            tail.Impact=new WeituoMeshImpact();AddChild(tail.Impact);
            tail.Impact.Initialize(_weituoHitSource,target,owner,WeituoUnityVisuals.PresentationSeed);
            WeituoImpactCount++;shown=true;
        }
        catch(Exception error)
        {
            tail.Impact?.Retire(owner);tail.Impact=null;
            GD.PushWarning("root_weituo_hit_unavailable_once:"+error.GetType().Name+":"+error.Message);
        }
        try
        {
            tail.Sound=PlaySound(WeituoUnityVisuals.HitSoundPath);WeituoHitSoundCount++;shown=true;
        }
        catch(Exception error){GD.PushWarning("root_weituo_wtq_unavailable_once:"+error.GetType().Name);}
        return shown;
    }
    private void RetireWeituoChant()
    {
        if(_weituoAnimation is { } animation&&GodotObject.IsInstanceValid(animation))animation.Stop();
        _weituoAnimation=null; // Normal197 leaves independently aged Ready and confirmed Hit/audio.
    }
    private void CancelWeituoCast(long owner)
    {foreach(var tail in _weituoTails.Where(t=>t.Owner==owner).ToArray())ReleaseWeituoTail(tail);}
    private void AdvanceWeituo(double delta)
    {
        if(_weituoAnimation is {Finished:false} animation&&Valid(animation))animation.Advance(delta);
        foreach(var tail in _weituoTails.ToArray())
        {
            if(tail.Current is { } current&&(!Valid(tail.Target)||!current())){ReleaseWeituoTail(tail);continue;}
            if(tail.Ready is {Finished:false} ready&&Valid(ready))ready.Advance(tail.Owner,delta);
            if(tail.Impact is {Finished:false} impact&&Valid(impact))impact.Advance(tail.Owner,delta);
            if((tail.Ready is null||tail.Ready.Finished||!Valid(tail.Ready))&&
                (tail.Impact is null||tail.Impact.Finished||!Valid(tail.Impact))&&!Valid(tail.Sound))ReleaseWeituoTail(tail);
        }
    }
    private void ReleaseWeituoTail(WeituoTail tail)
    {
        _weituoTails.Remove(tail);
        if(tail.TargetExit is { } exit&&tail.Target is { } target&&GodotObject.IsInstanceValid(target))target.TreeExiting-=exit;
        tail.TargetExit=null;tail.Current=null;tail.Target=null;
        if(tail.Ready is { } ready&&GodotObject.IsInstanceValid(ready))ready.Retire(tail.Owner);
        if(tail.Impact is { } impact&&GodotObject.IsInstanceValid(impact))impact.Retire(tail.Owner);
        if(tail.Sound is { } sound&&GodotObject.IsInstanceValid(sound))
        {sound.Stop();_sounds.Remove(sound);if(!sound.IsQueuedForDeletion())sound.QueueFree();}
        tail.Ready=null;tail.Impact=null;tail.Sound=null;
    }
    private void ClearWeituo()
    {RetireWeituoChant();foreach(var tail in _weituoTails.ToArray())ReleaseWeituoTail(tail);}
}
