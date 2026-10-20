using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Jingang;

public enum JingangReceiptOrigin { Owner188, Observer2964 }
public sealed record JingangVisualIdentity(object Session, object Scope, object TargetCreation,
    string DefinitionId, int SourceSkill, int DisplaySkill, uint CasterId,
    uint TargetId, long CastSequence, uint Serial);
// SourcePhase is supplied by a future admitted definition/commit adapter, not
// fabricated from a 195 packet, elapsed animation time, or client-side damage.
public sealed record JingangPrimaryVisualReceipt(JingangVisualIdentity Identity,
    long EventSequence, int Ordinal, int SourcePhase, bool Hit, long Amount, bool TargetIsNpc);

// Dedicated candidate presentation, not a registered ordinary root. Owner 188
// and observer 2964 must first be validated in their real dispatchers. Observer
// stage 2965 is normalized there to the same existing 193/194/195/197 stages.
public partial class JingangReceiptPresentation : Node
{
    public const string CandidateDefinitionId = "gs2376-mobile11065-l1-cleanup-primary-candidate-v1";
    private JingangVisualIdentity? _identity;
    private ActorView? _caster;
    private Func<bool>? _sameCreation;
    private ZhanmoSourceAnimation? _action;
    private ZhanmoSourceData? _source;
    private long _highWater, _lastEvent;
    private int _phase;
    private bool _consumed, _exited;
    public bool AutomaticAdvance { get; set; } = true;
    public bool Active { get; private set; }
    public JingangReceiptOrigin? Origin { get; private set; }
    public int ActionCount { get; private set; }
    public int ConfirmedPrimaryCount { get; private set; }
    public int PositivePrimaryCount { get; private set; }
    public int HitVisualCount => 0;
    public int SoundCount => 0;
    public string Diagnostic { get; private set; } = "inactive";
    public ZhanmoSourceAnimation? ActionForInspection => _action;
    public bool BindAccepted188(JingangVisualIdentity id, ActorView caster, Func<bool> sameCreation) => Bind(id,caster,sameCreation,JingangReceiptOrigin.Owner188);
    public bool BindObserver2964(JingangVisualIdentity id, ActorView caster, Func<bool> sameCreation) => Bind(id,caster,sameCreation,JingangReceiptOrigin.Observer2964);
    private bool Bind(JingangVisualIdentity id, ActorView caster, Func<bool> sameCreation, JingangReceiptOrigin origin)
    {
        if (_exited || !Valid(this) || id is null || id.DefinitionId != CandidateDefinitionId ||
            id.SourceSkill != 2376 || id.DisplaySkill != 11065 || id.Session is null || id.Scope is null ||
            id.TargetCreation is null || id.CasterId == 0 || id.TargetId == 0 || id.CasterId == id.TargetId ||
            id.CastSequence <= _highWater || id.Serial == 0 || !Valid(caster) || caster.Dead ||
            caster.EntityId != id.CasterId || caster.ModelPath != ZhanmoSourceData.MaleModelPath ||
            sameCreation is null || !sameCreation()) return Reject("jingang_invalid_admitted_identity");
        StopAction();
        _identity=id;_caster=caster;_sameCreation=sameCreation;Origin=origin;
        _highWater=id.CastSequence;_lastEvent=0;_phase=188;_consumed=false;Active=true;
        Diagnostic=origin==JingangReceiptOrigin.Owner188?"owner188_no_prediction":"observer2964_no_prediction";
        return true;
    }
    private bool Matches(JingangVisualIdentity id) => !_exited && Active && Valid(this) && _identity is { } current &&
        current==id && ReferenceEquals(current.Session,id.Session) && ReferenceEquals(current.Scope,id.Scope) &&
        ReferenceEquals(current.TargetCreation,id.TargetCreation) && Valid(_caster) && !_caster!.Dead &&
        _caster.EntityId==current.CasterId && _sameCreation is not null && _sameCreation();
    public bool ObserveStage(JingangVisualIdentity id,long eventSequence,int opcode,bool cancelled=false)
    {
        if (!Matches(id)||eventSequence<=_lastEvent||eventSequence<=0)return Reject("jingang_stale_stage");
        if(opcode==197)
        {
            if(!cancelled&&_phase!=195)return Reject("jingang_out_of_order197");
            _lastEvent=eventSequence;Active=false;StopAction();
            Diagnostic=cancelled?"actual197_cancelled":"actual197_normal_no_empty_source_tail";return true;
        }
        if(cancelled||(opcode,_phase)is not((193,188)or(194,193)or(195,194)))return Reject("jingang_out_of_order_stage");
        _lastEvent=eventSequence;_phase=opcode;
        if(opcode==193)
        {
            try
            {
                _source??=JingangPresentationProfile.Load();
                if(!_caster!.TryReserveZhanmoAnimationOwner(out long lease))throw new InvalidOperationException("jingang_animation_lease");
                _action=new ZhanmoSourceAnimation{AutomaticAdvance=false};_caster.AddChild(_action);
                if(!_action.Initialize(_caster,_source,lease))throw new InvalidDataException("jingang_original123_binding");
                ActionCount++;
            }
            catch(Exception e){StopAction();Diagnostic="jingang_source_action_unavailable:"+e.Message;return false;}
        }
        Diagnostic=opcode switch{193=>"actual193_original3002_action",194=>"actual194_empty_channel_sound",_=>"actual195_Cast_not_Cleanup_no_local_primary"};
        return true;
    }
    public bool ObserveCommitted176(JingangPrimaryVisualReceipt receipt,ActorView target)
    {
        if(receipt is not { } r||!Matches(r.Identity)||_phase!=195||r.EventSequence<=_lastEvent||r.EventSequence<=0||
            _consumed||r.Ordinal!=1||r.SourcePhase!=3||!r.TargetIsNpc||r.Amount<0||(!r.Hit&&r.Amount!=0)||
            !Valid(target)||ReferenceEquals(target,_caster)||target.EntityId!=r.Identity.TargetId)
            return Reject("jingang_invalid_committed_Cleanup_primary");
        // Lethal target may already be projected dead. The same creation callback,
        // not its new HP, proves this receipt still belongs to that actor instance.
        _lastEvent=r.EventSequence;_consumed=true;ConfirmedPrimaryCount++;
        if(r.Hit&&r.Amount>0)PositivePrimaryCount++;
        // Source Hit is empty. fhqgA is missile-only and no missile is restored.
        // Do not borrow Meihua/Luohan Hit, sound, damage or resource callbacks.
        Diagnostic=r.Hit&&r.Amount>0?"actual176_positive_empty_Hit_and_no_missile_sound":"actual176_miss_or_zero_consumed_silently";
        return true;
    }
    public override void _Process(double delta){if(AutomaticAdvance)Advance(delta);}
    public void Advance(double delta)
    {
        if(!double.IsFinite(delta)||delta<0||delta>60)throw new ArgumentOutOfRangeException(nameof(delta));
        if(_caster is not null&&(!Valid(_caster)||_caster.Dead||_sameCreation is null||!_sameCreation())){Retire();return;}
        if(Valid(_action)&&!_action!.Finished)_action.Advance(delta);
        // Natural source action completion is never a server stage/HP update.
    }
    private void StopAction(){if(GodotObject.IsInstanceValid(_action))_action!.Stop();_action=null;}
    public void Retire(){Active=false;StopAction();_identity=null;_caster=null;_sameCreation=null;Origin=null;Diagnostic="scope_retired";}
    private bool Reject(string reason){Diagnostic=reason;return false;}
    private static bool Valid(GodotObject? obj)=>obj is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    public override void _ExitTree(){_exited=true;Retire();}
}
