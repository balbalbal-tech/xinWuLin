using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Meihua;
namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private sealed class MeihuaTail(long owner,ActorView target,Func<bool> current)
    {
        internal readonly long Owner=owner;
        internal readonly ActorView Target=target;
        internal readonly Func<bool> Current=current;
        internal LuohanMeshImpact? Impact;
        internal AudioStreamPlayer? Sound;
        internal Action? TargetExit;
    }
    private LuohanSourceData? _meihuaSharedHit;
    private readonly List<MeihuaTail> _meihuaTails=[];
    internal int MeihuaImpactCount{get;private set;}
    internal int MeihuaHitSoundCount{get;private set;}
    internal int MeihuaTailCount=>_meihuaTails.Count;
    private bool PlayMeihuaImpact(long owner,ActorView target,Func<bool> current)
    {
        // Only this root's exact current positive176 reaches here. Original
        //11063 names the same sfx_sl_skr3003_hit prefab as Luohan, not its action.
        if(_meihuaTails.Count>=32)return false;
        var tail=new MeihuaTail(owner,target,current);_meihuaTails.Add(tail);
        tail.TargetExit=()=>ReleaseMeihuaTail(tail);target.TreeExiting+=tail.TargetExit;
        bool shown=false;
        try
        {
            _meihuaSharedHit??=LuohanSourceData.Load();
            tail.Impact=new LuohanMeshImpact{AutomaticAdvance=false,Placement=LuohanImpactPlacement.Humanoid};
            AddChild(tail.Impact);tail.Impact.Initialize(_meihuaSharedHit,target,true);
            MeihuaImpactCount++;shown=true;
        }
        catch(Exception e){tail.Impact?.Stop();tail.Impact=null;GD.PushWarning("meihua_original_hit_unavailable_once:"+e.Message);}
        try{tail.Sound=PlaySound(MeihuaPresentationProfile.DamageSoundPath);MeihuaHitSoundCount++;shown=true;}
        catch(Exception e){GD.PushWarning("meihua_original_wtq_unavailable_once:"+e.Message);}
        return shown;
    }
    private void AdvanceMeihua(double delta)
    {
        foreach(var tail in _meihuaTails.ToArray())
        {
            if(!Valid(tail.Target)||!tail.Current()){ReleaseMeihuaTail(tail);continue;}
            if(tail.Impact is{Finished:false} impact&&Valid(impact))impact.Advance(delta);
            if((tail.Impact is null||tail.Impact.Finished||!Valid(tail.Impact))&&!Valid(tail.Sound))ReleaseMeihuaTail(tail);
        }
    }
    private void ReleaseMeihuaTail(MeihuaTail tail)
    {
        _meihuaTails.Remove(tail);
        if(tail.TargetExit is{} exit&&GodotObject.IsInstanceValid(tail.Target))tail.Target.TreeExiting-=exit;
        tail.TargetExit=null;
        if(tail.Impact is{} impact&&GodotObject.IsInstanceValid(impact))impact.Stop();
        if(tail.Sound is{} sound&&GodotObject.IsInstanceValid(sound))
        {sound.Stop();_sounds.Remove(sound);if(!sound.IsQueuedForDeletion())sound.QueueFree();}
        tail.Impact=null;tail.Sound=null;
    }
    private void CancelMeihuaCast(long owner)
    {foreach(var tail in _meihuaTails.Where(t=>t.Owner==owner).ToArray())ReleaseMeihuaTail(tail);}
    private void ClearMeihua()
    {foreach(var tail in _meihuaTails.ToArray())ReleaseMeihuaTail(tail);}
}
