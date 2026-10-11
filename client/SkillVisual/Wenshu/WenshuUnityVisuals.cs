using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>Standalone source39 presentation experiment. This is not a receipt adapter.
/// The caller supplies strictly increasing local owners and explicit impact permission.
/// It accepts no HP, random hit roll, saved state, RPC, or original combo/rage authority.</summary>
public partial class WenshuUnityVisuals:Node
{
    private ActorView? _caster,_target;
    private Node? _casterParent,_targetParent;
    private WenshuSourceData? _data;
    private WenshuSourceAnimation? _animation;
    private WenshuMeshImpact? _impact;
    private long _highWater,_owner,_animationLease;
    private bool _active,_exited,_impactAttempted;
    public bool AutomaticAdvance {get;set;}=true;
    public string Diagnostic {get;private set;}="inactive";
    public long LogicalOwner=>_owner;
    public int ChantCount {get;private set;}
    public int ImpactCount {get;private set;}
    public bool Active=>_active;
    // Eligible owned presentation roots, not the persistent command context or all mesh children.
    public int ActiveNodeCount=>!Live?0:
        (Valid(_animation)&&!_animation!.Finished?1:0)+(Valid(_impact)&&!_impact!.Finished?1:0);
    internal long AnimationLeaseForInspection=>_animationLease;
    internal WenshuSourceAnimation? AnimationForInspection=>_animation;
    internal WenshuMeshImpact? ImpactForInspection=>_impact;
    private bool Live=>!_exited&&GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree();
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private bool BindingValid=>Valid(_caster)&&Valid(_target)&&_caster!.GetParent()==_casterParent&&_target!.GetParent()==_targetParent;
    public bool Begin(long owner,ActorView caster,ActorView target)
    {
        if(!Live||owner<=_highWater||!Valid(caster)||!Valid(target)||caster.Dead||ReferenceEquals(caster,target))return Reject("stale_or_invalid_owner");
        Clear();_highWater=owner;_owner=owner;_caster=caster;_target=target;
        _casterParent=caster.GetParent();_targetParent=target.GetParent();_impactAttempted=false;
        try
        {
            _data??=WenshuSourceData.Load();
            if(!caster.TryReserveWenshuAnimationOwner(out _animationLease)){Clear();return Reject("source_actor_lease_unavailable");}
            _animation=new WenshuSourceAnimation{AutomaticAdvance=false};caster.AddChild(_animation);
            if(!_animation.Initialize(caster,_data,_animationLease)){Clear();return Reject("unsupported_source_actor");}
            _active=true;ChantCount++;Diagnostic="standalone_original123_tracks_new_endpoint";return true;
        }
        catch(Exception e){Clear();return Reject("source_animation_failed:"+e.Message);}
    }
    public bool ShowImpact(long owner)
    {
        if(!Live||!_active||owner!=_owner||_impactAttempted||!BindingValid||_caster!.Dead)return Reject("stale_duplicate_or_retired_impact");
        // One attempt per owner, even if original asset admission fails. No later automatic replay.
        _impactAttempted=true;
        try
        {
            _impact=new WenshuMeshImpact{AutomaticAdvance=false};AddChild(_impact);_impact.Initialize(_data!,_target!,owner);
            ImpactCount++;Diagnostic="standalone_original_assets_"+WenshuParticleTimeline.Policy;return true;
        }
        catch(Exception e)
        {if(_impact is not null&&GodotObject.IsInstanceValid(_impact)){_impact.Retire(owner);if(!_impact.IsQueuedForDeletion())_impact.QueueFree();}_impact=null;return Reject("source_impact_failed:"+e.Message);}
    }
    public override void _Process(double delta){if(AutomaticAdvance)Advance(_owner,delta);}
    public bool Advance(long owner,double delta)
    {
        if(!Live||!_active||owner!=_owner||!double.IsFinite(delta)||delta<0||delta>60)return false;
        if(!BindingValid){Clear();return Reject("actor_instance_or_parent_retired");}
        // Canonical death must retire the caster clip. It never schedules/changes target HP.
        if(_caster!.Dead){_animation?.Stop();_animation=null;}
        else _animation?.Advance(delta);
        _impact?.Advance(owner,delta);
        return true;
    }
    // Current Saved PlayerDeath retires the exact chant without cancelling target
    // impact admission or a target effect already confirmed by that same receipt.
    public bool RetireChant(long owner)
    {
        if(!Live||!_active||owner!=_owner)return false;
        if(!BindingValid){Clear();return Reject("actor_instance_or_parent_retired");}
        bool hadChant=Valid(_animation)&&!_animation!.Finished;
        _animation?.Stop();_animation=null;return hadChant;
    }
    public bool Retire(long owner)
    {if(!Live||owner!=_owner||!_active)return false;Clear();Diagnostic="retired";return true;}
    private void Clear()
    {
        _animation?.Stop();_animation=null;
        if(_impact is not null&&GodotObject.IsInstanceValid(_impact)){_impact.Retire(_owner);if(!_impact.IsQueuedForDeletion())_impact.QueueFree();}
        _impact=null;_active=false;_animationLease=0;_caster=null;_target=null;_casterParent=null;_targetParent=null;
    }
    private bool Reject(string message){Diagnostic=message;return false;}
    public override void _ExitTree(){_exited=true;Clear();_data=null;if(!IsQueuedForDeletion())QueueFree();}
}
