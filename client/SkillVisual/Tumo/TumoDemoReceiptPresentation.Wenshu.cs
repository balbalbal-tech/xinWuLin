using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wenshu;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private sealed class WenshuTail(long owner,ActorView target,Func<bool> current)
    {
        internal readonly long Owner=owner;
        internal readonly ActorView Target=target;
        internal readonly Func<bool> Current=current;
        internal WenshuMeshImpact? Impact;
        internal AudioStreamPlayer? Sound;
        internal Action? TargetExit;
    }
    private WenshuSourceData? _wenshuSource;
    private WenshuSourceAnimation? _wenshuAnimation;
    private readonly List<WenshuTail> _wenshuTails=[];
    internal int WenshuImpactCount {get;private set;}
    internal int WenshuHitSoundCount {get;private set;}
    internal int WenshuActiveCount => (_wenshuAnimation is {Finished:false}?1:0)+
        _wenshuTails.Sum(t=>(t.Impact is {Finished:false}?1:0)+(Valid(t.Sound)?1:0));

    private void StartWenshuChant()
    {
        _wenshuSource ??= WenshuSourceData.Load();
        if(!_caster!.TryReserveWenshuAnimationOwner(out long lease))throw new InvalidOperationException("root_wenshu_actor_lease");
        _wenshuAnimation=new WenshuSourceAnimation{AutomaticAdvance=false};_caster.AddChild(_wenshuAnimation);
        if(!_wenshuAnimation.Initialize(_caster,_wenshuSource,lease))throw new InvalidDataException("root_wenshu_original123_binding");
        // Original Ready/Go/Channel are empty. The independent123 source curves
        // use their own0.43333337s key extent and serialized1s envelope.
    }
    private bool PlayWenshuImpact(long owner,ActorView target,Func<bool> current)
    {
        // Only the exact outer current-root positive176 gate calls this. An action
        // resource failure cannot withdraw an independently confirmed damage receipt.
        if(_wenshuTails.Count>=32)return false;
        var tail=new WenshuTail(owner,target,current);_wenshuTails.Add(tail);
        tail.TargetExit=()=>ReleaseWenshuTail(tail);target.TreeExiting+=tail.TargetExit;
        bool shown=false;
        try
        {
            _wenshuSource ??= WenshuSourceData.Load();
            tail.Impact=new WenshuMeshImpact{AutomaticAdvance=false};AddChild(tail.Impact);
            tail.Impact.Initialize(_wenshuSource,target,owner);WenshuImpactCount++;shown=true;
        }
        catch(Exception error)
        {
            tail.Impact?.Retire(owner);tail.Impact=null;
            GD.PushWarning("root_wenshu_hit_unavailable_once:"+error.GetType().Name+":"+error.Message);
        }
        try
        {
            tail.Sound=PlaySound(WenshuUnityVisuals.HitSoundPath);WenshuHitSoundCount++;shown=true;
        }
        catch(Exception error){GD.PushWarning("root_wenshu_wscyt_unavailable_once:"+error.GetType().Name);}
        return shown;
    }
    private void RetireWenshuChant()
    {
        if(_wenshuAnimation is { } animation&&GodotObject.IsInstanceValid(animation))animation.Stop();
        _wenshuAnimation=null; // Normal197 keeps independently aged confirmed Hit/audio tails.
    }
    private void CancelWenshuCast(long owner)
    {foreach(var tail in _wenshuTails.Where(t=>t.Owner==owner).ToArray())ReleaseWenshuTail(tail);}
    private void AdvanceWenshu(double delta)
    {
        if(_wenshuAnimation is {Finished:false} animation&&Valid(animation))animation.Advance(delta);
        foreach(var tail in _wenshuTails.ToArray())
        {
            if(!Valid(tail.Target)||!tail.Current()){ReleaseWenshuTail(tail);continue;}
            if(tail.Impact is {Finished:false} impact&&Valid(impact))impact.Advance(tail.Owner,delta);
            if((tail.Impact is null||tail.Impact.Finished||!Valid(tail.Impact))&&!Valid(tail.Sound))ReleaseWenshuTail(tail);
        }
    }
    private void ReleaseWenshuTail(WenshuTail tail)
    {
        _wenshuTails.Remove(tail);
        if(tail.TargetExit is { } exit&&GodotObject.IsInstanceValid(tail.Target))tail.Target.TreeExiting-=exit;
        tail.TargetExit=null;
        if(tail.Impact is { } impact&&GodotObject.IsInstanceValid(impact))impact.Retire(tail.Owner);
        if(tail.Sound is { } sound&&GodotObject.IsInstanceValid(sound))
        {sound.Stop();_sounds.Remove(sound);if(!sound.IsQueuedForDeletion())sound.QueueFree();}
        tail.Impact=null;tail.Sound=null;
    }
    private void ClearWenshu()
    {RetireWenshuChant();foreach(var tail in _wenshuTails.ToArray())ReleaseWenshuTail(tail);}
}
