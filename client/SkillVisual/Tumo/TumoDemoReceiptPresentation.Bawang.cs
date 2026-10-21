using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Bawang;
namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private sealed class BawangTail(long owner,ActorView target,Func<bool> current)
    {
        internal readonly long Owner=owner;
        internal readonly ActorView Target=target;
        internal readonly Func<bool> Current=current;
        internal BawangSphereHitEffect? Impact;
        internal AudioStreamPlayer? Sound;
        internal Action? TargetExit;
    }
    private byte[]? _bawangHit;
    private readonly List<BawangTail> _bawangTails=[];
    internal int BawangImpactCount{get;private set;}
    internal int BawangHitSoundCount{get;private set;}
    internal int BawangTailCount=>_bawangTails.Count;
    private bool PlayBawangImpact(long owner,ActorView target,Func<bool> current)
    {
        // Only exact, current, positive actual176 can reach this branch. This
        // visual seed is NEW receipt-derived variation, never gameplay RNG.
        if(_bawangTails.Count>=32)return false;
        var tail=new BawangTail(owner,target,current);_bawangTails.Add(tail);
        tail.TargetExit=()=>ReleaseBawangTail(tail);target.TreeExiting+=tail.TargetExit;
        bool shown=false;
        try
        {
            _bawangHit??=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Wubu/Source/wubu-hit-source.json",default,2_000_000);
            tail.Impact=new BawangSphereHitEffect();AddChild(tail.Impact);
            tail.Impact.Initialize(_bawangHit,target,owner,unchecked((uint)owner^(uint)_lastDamageReceipt));
            BawangImpactCount++;shown=true;
        }
        catch(Exception e){tail.Impact?.Retire(owner);tail.Impact=null;GD.PushWarning("bawang_original_Sphere_unavailable_once:"+e.Message);}
        try
        {
            var audio=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),BawangPresentationProfile.DamageSoundPath,default,100_000);
            if(Convert.ToHexString(SHA256.HashData(audio)).ToLowerInvariant()!="62c3a0ecc787b01e9216c5ef40c5d65798450c585bcffb77c0822e8d70410617")throw new InvalidDataException("bawang_bwqC_original_pin");
            tail.Sound=PlaySound(BawangPresentationProfile.DamageSoundPath);BawangHitSoundCount++;shown=true;
        }
        catch(Exception e){GD.PushWarning("bawang_original_bwqC_unavailable_once:"+e.Message);}
        return shown;
    }
    private void AdvanceBawang(double delta)
    {
        foreach(var tail in _bawangTails.ToArray())
        {
            if(!Valid(tail.Target)||!tail.Current()){ReleaseBawangTail(tail);continue;}
            if(tail.Impact is{Finished:false} impact&&Valid(impact))impact.Advance(tail.Owner,delta);
            if((tail.Impact is null||tail.Impact.Finished||!Valid(tail.Impact))&&!Valid(tail.Sound))ReleaseBawangTail(tail);
        }
    }
    private void ReleaseBawangTail(BawangTail tail)
    {
        _bawangTails.Remove(tail);
        if(tail.TargetExit is{} exit&&GodotObject.IsInstanceValid(tail.Target))tail.Target.TreeExiting-=exit;
        tail.TargetExit=null;
        if(tail.Impact is{} impact&&GodotObject.IsInstanceValid(impact))impact.Retire(tail.Owner);
        if(tail.Sound is{} sound&&GodotObject.IsInstanceValid(sound))
        {sound.Stop();_sounds.Remove(sound);if(!sound.IsQueuedForDeletion())sound.QueueFree();}
        tail.Impact=null;tail.Sound=null;
    }
    private void CancelBawangCast(long owner)
    {foreach(var tail in _bawangTails.Where(t=>t.Owner==owner).ToArray())ReleaseBawangTail(tail);}
    private void ClearBawang()
    {foreach(var tail in _bawangTails.ToArray())ReleaseBawangTail(tail);}
}
