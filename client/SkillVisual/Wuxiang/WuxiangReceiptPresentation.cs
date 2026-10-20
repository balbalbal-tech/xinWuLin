using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.Wuxiang;

// The owner-specific self stage lane never fakes an NPC hit, root attack definition,
// or buff duration. Owner-only source m1 action and Go sound; NEW1.25x timing, no shield mesh or observer claim.
internal partial class WuxiangReceiptPresentation:Node
{
    private ActorView? _actor;
    private Node? _parent;
    private uint _actorId;
    private MobileWuxiangVisualEvent? _root;
    private ZhanmoSourceAnimation? _animation;
    private AudioStreamPlayer? _sound;
    private long _lastReceipt;
    private int _stage;
    private Action? _ownerExit;
    private ZhanmoSourceData? _source;
    internal bool AutomaticAdvance{get;set;}=true;
    internal int ActionCount{get;private set;}
    internal int SoundCount{get;private set;}
    internal bool Active=>_root is not null;
    internal string Diagnostic{get;private set;}="waiting_for_accepted193";
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&n.IsInsideTree()&&!n.IsQueuedForDeletion();
    private bool Current=>Valid(_actor)&&!_actor!.Dead&&ReferenceEquals(_actor.GetParent(),_parent)&&_actor.EntityId==_actorId&&_actor.ModelPath==ZhanmoSourceData.MaleModelPath;
    private static bool Same(MobileWuxiangVisualEvent a,MobileWuxiangVisualEvent b)=>
        a.ScopeEpoch==b.ScopeEpoch&&ReferenceEquals(a.Hero,b.Hero)&&a.Caster==b.Caster&&a.Serial==b.Serial&&a.Instance==b.Instance;
    internal bool Observe(MobileWuxiangVisualEvent e,ActorView actor)
    {
        if(!Valid(this)||e.Sequence<=_lastReceipt||e.ScopeEpoch<=0||e.Serial==0||e.Instance==0)return false;
        if(e.Opcode==193)
        {
            if(!Valid(actor)||actor.Dead||actor.ModelPath!=ZhanmoSourceData.MaleModelPath)return false;
            if(_root is not null&&Same(_root,e))return false;
            Retire();_actor=actor;_parent=actor.GetParent();_actorId=actor.EntityId;_root=e;_stage=0;
            _ownerExit=Retire;actor.TreeExiting+=_ownerExit;
        }
        if(_root is null||!Same(_root,e)||!ReferenceEquals(_actor,actor)||!Current)return false;
        int expected=e.Opcode switch{193=>1,194=>2,195=>3,197=>4,_=>0};
        if(expected!=_stage+1)return false;
        _lastReceipt=e.Sequence;_stage=expected; // Once consumed, missing source cannot replay this receipt.
        try
        {
            switch(e.Opcode)
            {
                case 193:
                    _source??=WuxiangPresentationProfile.Load();
                    if(!actor.TryReserveZhanmoAnimationOwner(out long lease))throw new InvalidOperationException("wuxiang_animation_lease");
                    _animation=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(_animation);
                    if(!_animation.Initialize(actor,_source,lease))throw new InvalidDataException("wuxiang_original_binding");
                    ActionCount++;break;
                case 194:break;
                case 195:PlayGoSound();SoundCount++;break; // Source soundGo, never a local damage trigger.
                case 197:StopAnimation();if(e.Cancelled)StopSound();_root=null;break;
            }
            Diagnostic="source_wuxiang_"+e.Opcode;return true;
        }
        catch(Exception error)
        {Diagnostic="wuxiang_source_unavailable_once:"+error.GetType().Name+":"+error.Message;return true;}
    }
    private void PlayGoSound()
    {
        StopSound();
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WuxiangPresentationProfile.GoSoundPath,default,1_048_576);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!="be8651739a9479d1681197a1640b980ac1a74b3b26fc8e8efecc59984ccb791f")
            throw new InvalidDataException("wuxiang_original_audio_hash");
        using var stream=AudioStreamOggVorbis.LoadFromBuffer(bytes)??throw new InvalidDataException("wuxiang_original_audio_decode");
        // NEW mix: existing client Master bus, unspatialized 0 dB. Original clip is
        // selected once for body-size1 at delay0, not four repeated sounds.
        var sound=new AudioStreamPlayer{Stream=stream,Bus="Master",VolumeDb=0};_sound=sound;AddChild(sound);
        sound.Finished+=()=>{if(ReferenceEquals(_sound,sound))_sound=null;if(GodotObject.IsInstanceValid(sound))sound.QueueFree();};
        sound.Play();
    }
    private void StopAnimation(){if(_animation is{} a&&GodotObject.IsInstanceValid(a))a.Stop();_animation=null;}
    private void StopSound(){if(_sound is{} s&&GodotObject.IsInstanceValid(s)){s.Stop();s.QueueFree();}_sound=null;}
    internal void Retire()
    {
        StopAnimation();StopSound();
        if(_actor is{} a&&GodotObject.IsInstanceValid(a)&&_ownerExit is{} exit)a.TreeExiting-=exit;
        _root=null;_actor=null;_parent=null;_ownerExit=null;_stage=0;
    }
    internal void Advance(double delta)
    {
        if(!double.IsFinite(delta)||delta<0)throw new ArgumentOutOfRangeException(nameof(delta));
        if(_actor is not null&&!Current){Retire();return;}
        if(_animation is{} a&&GodotObject.IsInstanceValid(a)&&!a.Finished)a.Advance(delta*WuxiangPresentationProfile.NewPlaybackRate);
    }
    public override void _Process(double delta){if(AutomaticAdvance)Advance(delta);}
    public override void _ExitTree()=>Retire();
}
