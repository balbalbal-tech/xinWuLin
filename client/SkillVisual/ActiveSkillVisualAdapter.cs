using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Presentation identity supplied by the validated network ingress. This is not
/// a network packet or proof of authority; callers must authenticate and validate first.</summary>
public readonly record struct SkillVisualActor(uint EntityId, long Generation);
public enum ActiveSkillVisualPhase { CastAccepted, DamageApplied, TargetHurt, TargetDied, LogicalStage, StageRejected, CastMissed, CastInterrupted, CastCompleted }
public sealed record ActiveSkillVisualEvent(SkillVisualFence Fence, string CastId, long EventId,
    int GsSkillId, int StageSkillId, int UnityPresentationId, string CompatibilityContract,
    SkillVisualActor Caster, SkillVisualActor Target, ActiveSkillVisualPhase Phase,
    string ImpactId = "", int StageSlot = 0, bool Lethal = false);

/// <summary>NEW bounded GS35/Unity11069 and ordinary GS36/Unity11070 compatibility adapter. It never
/// calculates damage, HP or cast timing. Damage and death require their own server events.
/// Child actions have no verified binding. Root action/effect reuse for dispatched/hit child stages is temporary and configurable.</summary>
public partial class ActiveSkillVisualAdapter : Node
{
    public const string Contract = "new-gs35-l1-primary-type1-fetter-host-v1";
    public const string WholeContract = "new-gs35-seven-whole-cast-v1";
    public const string OrdinaryContract = Jianxia2.Shared.OrdinaryCombatContract.Policy;
    private static bool Whole(string contract)=>contract is WholeContract or OrdinaryContract;
    private sealed record Cast(ActiveSkillVisualEvent Start, ActorView Caster, ActorView Target, long LocalOrdinal)
    {
        public bool Hit { get; set; }
        public bool AwaitingHurt { get; set; }
        public long LastEvent { get; set; } = Start.EventId;
        public bool Dead { get; set; }
        public bool Completed { get; set; }
        public bool Interrupted { get; set; }
        public int ChildStage { get; set; }
        public int LastSlot { get; set; }
        public string PendingImpact { get; set; } = "";
        public string LastImpact { get; set; } = "";
        public bool LastImpactLethal { get; set; }
        public HashSet<string> Impacts { get; } = new();
    }
    private readonly Dictionary<SkillVisualActor, ActorView> _actors = new();
    private readonly Dictionary<string, Cast> _casts = new();
    private readonly HashSet<long> _events = new();
    private readonly HashSet<string> _cancelled = new();
    private LuohanUnityVisuals? _visual;
    private JiayeUnityVisuals? _jiayeVisual;
    public int JiayeHitSoundCount=>_jiayeVisual?.HitSoundCount??0;
    private SkillVisualFence _fence;
    private bool _active;
    private long _nextLocalCastOrdinal;
    public string Diagnostic { get; private set; } = "inactive";
    public int ChantCount { get; private set; }
    public int ImpactCount { get; private set; }
    public int HurtCount { get; private set; }
    public int DeathCount { get; private set; }
    public int LogicalStageCount { get; private set; }
    public int CompletedCount { get; private set; }
    public int AcceptedEventCount => _events.Count;
    public bool AutomaticAdvance { get; set; } = true;
    public bool ReuseRootImpactForConfirmedChildStage { get; set; } = true;
    public bool ReplayRootActionForDispatchedChildStage { get; set; } = true;
    public LuohanImpactPlacement ImpactPlacement { get; set; } = LuohanImpactPlacement.Raw;
    public int ActiveVisualCount => (_visual?.ActiveCount ?? 0)+(_jiayeVisual?.ActiveCount ?? 0);

    public bool Activate(SkillVisualFence fence)
    {
        if (!IsInsideTree()) return Reject("adapter_not_in_tree");
        _visual ??= CreateVisual();
        if (!_visual.Activate(fence)) return Reject(_visual.Diagnostic);
        if(_jiayeVisual is null){_jiayeVisual=new JiayeUnityVisuals{AutomaticAdvance=false,ApplyWorldOrderCompatibility=true,ApplyRabbitAnchorCompatibility=true};AddChild(_jiayeVisual);}
        if(!_jiayeVisual.Activate(fence))return Reject(_jiayeVisual.Diagnostic);
        if (_active && fence == _fence) return true;
        _actors.Clear(); _casts.Clear(); _events.Clear(); _cancelled.Clear();
        _fence = fence; _active = true; Diagnostic = "ready";
        return true;
    }
    private LuohanUnityVisuals CreateVisual()
    {
        var visual = new LuohanUnityVisuals { AutomaticAdvance = false, ApplyWorldOrderCompatibility = true, ImpactPlacement = ImpactPlacement };
        AddChild(visual); return visual;
    }
    public bool BindActor(SkillVisualActor key, ActorView actor)
    {
        if (!_active || key.EntityId == 0 || key.Generation <= 0 || !Valid(actor) || actor.EntityId != key.EntityId)
            return Reject("invalid_actor_identity");
        if (_actors.TryGetValue(key, out var old))
            return old == actor || Reject("same_generation_actor_replacement_requires_retirement");
        if (_actors.Any(a => a.Key.EntityId == key.EntityId)) return Reject("old_generation_requires_retirement");
        if (_actors.Count >= 64) return Reject("actor_capacity");
        _actors.Add(key, actor); return true;
    }
    /// <summary>Seed only the still-pending server cast from a validated snapshot.
    /// This establishes context for future real impact events without replaying Chant.</summary>
    public bool SeedPendingCast(ActiveSkillVisualEvent message, IReadOnlyList<ActiveSkillVisualEvent>? history = null)
    {
        if (!_active || message.Fence != _fence || message.Phase != ActiveSkillVisualPhase.CastAccepted || !Supported(message))
            return Reject("invalid_pending_cast_context");
        if (!_actors.TryGetValue(message.Caster, out var caster) || !_actors.TryGetValue(message.Target, out var target) ||
            message.Caster.EntityId != _fence.CharacterId || caster == target || !Valid(caster) || !Valid(target) || caster.Dead || target.Dead)
            return Reject("invalid_pending_cast_actors");
        if (_cancelled.Contains(message.CastId) || _casts.ContainsKey(message.CastId) || _events.Contains(message.EventId))
            return Reject("retired_or_duplicate_pending_cast");
        if (_casts.Count >= LuohanUnityVisuals.MaximumEventsPerContext || _events.Count + (history?.Count ?? 0) + 1 > LuohanUnityVisuals.MaximumEventsPerContext)
            return Reject("pending_cast_capacity");
        var cast = new Cast(message, caster, target, checked(++_nextLocalCastOrdinal));
        var seeded = new List<long> { message.EventId };
        // Record already-observed receipts only. Never run visual methods for history.
        foreach (var prior in history ?? Array.Empty<ActiveSkillVisualEvent>())
        {
            if (prior.EventId == message.EventId && prior == message) continue;
            if (!Supported(prior) || prior.GsSkillId!=message.GsSkillId||prior.CastId != message.CastId || prior.Caster != message.Caster || prior.Target != message.Target ||
                prior.Fence != message.Fence || prior.CompatibilityContract != message.CompatibilityContract || prior.EventId <= cast.LastEvent ||
                prior.Phase is ActiveSkillVisualPhase.CastAccepted or ActiveSkillVisualPhase.TargetDied or ActiveSkillVisualPhase.CastCompleted or ActiveSkillVisualPhase.CastInterrupted or ActiveSkillVisualPhase.StageRejected ||
                !ApplyReceipt(cast, prior, false)) return Reject("invalid_pending_history");
            cast.LastEvent = prior.EventId; seeded.Add(prior.EventId);
        }
        _casts.Add(message.CastId, cast);
        foreach (long id in seeded) _events.Add(id);
        Diagnostic = "pending_context_seeded_without_historical_replay"; return true;
    }
    private static bool Supported(ActiveSkillVisualEvent message)
    {
        if (string.IsNullOrWhiteSpace(message.CastId) || message.CastId.Length > 128 || message.EventId <= 0 || message.GsSkillId is not(35 or 36)) return false;
        int root=message.GsSkillId,presentation=root==36?11070:11069;
        bool child=root==36?message.StageSkillId is 179 or 180:message.StageSkillId is 177 or 178;
        if(root==36&&message.CompatibilityContract!=OrdinaryContract)return false;
        if (message.CompatibilityContract == Contract)
            return message.StageSkillId == 35 && message.UnityPresentationId == 11069 && message.ImpactId == "" && message.StageSlot == 0 &&
                message.Phase is ActiveSkillVisualPhase.CastAccepted or ActiveSkillVisualPhase.DamageApplied or ActiveSkillVisualPhase.TargetHurt or ActiveSkillVisualPhase.TargetDied;
        if (!Whole(message.CompatibilityContract) || message.ImpactId is null) return false;
        if (message.Phase == ActiveSkillVisualPhase.CastAccepted)
            return message.StageSkillId == root && message.UnityPresentationId == presentation && message.StageSlot == 0 && message.ImpactId == "";
        if (message.StageSkillId == root ? message.UnityPresentationId != presentation || message.StageSlot<0||message.StageSlot>(root==36?1:2) :
            !child || message.UnityPresentationId != 0 || message.StageSlot != 3) return false;
        if (message.Phase is ActiveSkillVisualPhase.DamageApplied or ActiveSkillVisualPhase.TargetHurt or ActiveSkillVisualPhase.TargetDied or ActiveSkillVisualPhase.CastMissed)
            return message.StageSlot > 0 && message.ImpactId == $"{message.CastId}:{message.StageSlot}";
        if (message.Phase is ActiveSkillVisualPhase.LogicalStage or ActiveSkillVisualPhase.StageRejected)
            return child && message.StageSlot == 3 && message.ImpactId == $"{message.CastId}:3";
        return (message.Phase is ActiveSkillVisualPhase.CastInterrupted or ActiveSkillVisualPhase.CastCompleted) && message.StageSkillId == root && message.StageSlot == 0 && message.ImpactId == "";
    }
    public bool Apply(ActiveSkillVisualEvent message)
    {
        if (!_active || message.Fence != _fence) return Reject("stale_context");
        if (!Supported(message))
            return Reject("unsupported_skill_stage_or_compatibility_contract");
        if (!_actors.TryGetValue(message.Caster, out var caster) || !_actors.TryGetValue(message.Target, out var target) ||
            message.Caster.EntityId != _fence.CharacterId || caster == target || !Valid(caster) || !Valid(target))
            return Reject("stale_or_missing_actor_generation");
        if (_cancelled.Contains(message.CastId)) return Reject("cancelled_cast");
        if (_events.Contains(message.EventId)) return Reject("duplicate_event");
        if (_events.Count >= LuohanUnityVisuals.MaximumEventsPerContext) return Reject("event_capacity");
        if (message.Phase == ActiveSkillVisualPhase.CastAccepted)
        {
            if (_casts.ContainsKey(message.CastId)) return Reject("duplicate_cast");
            if (_casts.Count >= LuohanUnityVisuals.MaximumEventsPerContext) return Reject("cast_capacity");
            if (caster.Dead || target.Dead) return Reject("dead_actor_cast");
            // A missing real anchor or original reaction clip cannot silently become a fake hit.
            if (target.ResolveSourceSocket(message.GsSkillId==36?JiayeSourceData.HitSocket:LuohanSourceData.HitSocket) is null) return Reject("original_target_hit_socket_missing");
            try { target.TrainingClipLength("hurt"); target.TrainingClipLength("death"); }
            catch (InvalidDataException) { return Reject("original_target_reaction_clip_missing"); }
            caster.FacePoint(target.Position);
            long ordinal = checked(++_nextLocalCastOrdinal);
            if(message.GsSkillId==36){if(!_jiayeVisual!.PlayChant(_fence,ordinal,message.EventId,caster))return Reject(_jiayeVisual.Diagnostic);}
            else if (!_visual!.PlayChant(_fence, ordinal, message.EventId, caster)) return Reject(_visual.Diagnostic);
            _casts.Add(message.CastId, new Cast(message, caster, target, ordinal)); ChantCount++;
        }
        else
        {
            if (!_casts.TryGetValue(message.CastId, out var cast) || message.Caster != cast.Start.Caster || message.Target != cast.Start.Target ||
                message.EventId <= cast.LastEvent || cast.Caster != caster || cast.Target != target)
                return Reject("damage_or_death_without_matching_accepted_cast");
            if (message.GsSkillId!=cast.Start.GsSkillId||message.CompatibilityContract != cast.Start.CompatibilityContract || !ApplyReceipt(cast, message, true)) return false;
            cast.LastEvent = message.EventId;
        }
        _events.Add(message.EventId);
        Diagnostic = message.Phase == ActiveSkillVisualPhase.LogicalStage ? $"{message.StageSkillId} logical stage; child original binding absent, optional root motion replayed" : message.Phase.ToString();
        return true;
    }
    private bool ApplyReceipt(Cast cast, ActiveSkillVisualEvent message, bool play)
    {
        bool whole = Whole(message.CompatibilityContract);
        string impact = whole ? message.ImpactId : message.CastId;
        if (cast.Completed) return Reject("event_after_cast_completed");
        if (message.Phase == ActiveSkillVisualPhase.CastCompleted)
        {
            if (cast.AwaitingHurt) return Reject("completion_before_hurt");
            cast.Completed = true; if (play) CompletedCount++; return true;
        }
        if (cast.Interrupted) return Reject("event_after_cast_interrupted");
        if (message.Phase == ActiveSkillVisualPhase.CastInterrupted || message.Phase == ActiveSkillVisualPhase.StageRejected)
        {
            if (cast.AwaitingHurt) return Reject("terminal_before_hurt");
            cast.Interrupted = true;
            if (play && message.Phase == ActiveSkillVisualPhase.CastInterrupted) { _visual?.CancelCast(cast.LocalOrdinal);_jiayeVisual?.CancelCast(cast.LocalOrdinal); }
            return true;
        }
        if (cast.Dead) return Reject("event_after_target_death");
        if (message.Phase == ActiveSkillVisualPhase.LogicalStage)
        {
            if (cast.ChildStage != 0 || cast.AwaitingHurt || cast.LastSlot == 0) return Reject("duplicate_or_out_of_order_child_stage");
            cast.ChildStage = message.StageSkillId;
            if(play)
            {
                LogicalStageCount++;
                if(OrdinaryChildActionRule.ReplayRootAction(ReplayRootActionForDispatchedChildStage,message.CompatibilityContract,
                    cast.Start.GsSkillId,message.StageSkillId,cast.ChildStage))
                {
                    bool replayed=cast.Start.GsSkillId==36
                        ?_jiayeVisual!.PlayChant(_fence,cast.LocalOrdinal,message.EventId,cast.Caster)
                        :_visual!.PlayChant(_fence,cast.LocalOrdinal,message.EventId,cast.Caster);
                    if(!replayed)return Reject(cast.Start.GsSkillId==36?_jiayeVisual!.Diagnostic:_visual!.Diagnostic);
                }
            }
            return true;
        }
        if (whole && message.StageSkillId != cast.Start.GsSkillId && cast.ChildStage != message.StageSkillId) return Reject("child_event_without_matching_dispatch");
        if (whole && message.StageSkillId == cast.Start.GsSkillId && cast.ChildStage != 0) return Reject("main_event_after_child_dispatch");
        if (message.Phase == ActiveSkillVisualPhase.CastMissed)
        {
            if (cast.AwaitingHurt || message.StageSlot <= cast.LastSlot || !cast.Impacts.Add(impact)) return Reject("duplicate_or_unpaired_miss");
            cast.LastSlot = message.StageSlot; return true;
        }
        if (message.Phase == ActiveSkillVisualPhase.DamageApplied)
        {
            if (play && cast.Target.Dead) return Reject("damage_after_target_death");
            if (!whole && cast.Hit) return Reject("primary_cast_already_resolved");
            if (cast.AwaitingHurt) return Reject("damage_before_previous_hurt_event");
            if (whole && message.StageSlot <= cast.LastSlot || !cast.Impacts.Add(impact)) return Reject("duplicate_or_out_of_order_impact");
            cast.LastSlot = message.StageSlot;
            cast.PendingImpact = impact; cast.LastImpact = impact; cast.LastImpactLethal = message.Lethal;
            cast.AwaitingHurt = true; return true;
        }
        if (message.Phase == ActiveSkillVisualPhase.TargetHurt)
        {
            if (!cast.AwaitingHurt || cast.PendingImpact != impact || whole && cast.LastImpactLethal != message.Lethal || play && cast.Target.Dead)
                return Reject("hurt_without_matching_damage_event");
            if (play)
            {
                // Only an admitted Damage/Hurt pair may trigger an impact. Exact
                // child Unity mappings are unavailable, so a configurable whole-
                // contract fallback may reuse the verified root presentation.
                bool playRootPresentation=message.StageSkillId==cast.Start.GsSkillId||
                    OrdinaryChildImpactRule.ReuseRootImpact(ReuseRootImpactForConfirmedChildStage,message.CompatibilityContract,
                        cast.Start.GsSkillId,message.StageSkillId,cast.ChildStage);
                if (playRootPresentation)
                {
                    if(message.GsSkillId==36){if(!_jiayeVisual!.PlayImpact(_fence,cast.LocalOrdinal,message.EventId,cast.Caster,cast.Target))return Reject(_jiayeVisual.Diagnostic);}
                    else
                    if (!_visual!.PlayImpact(_fence, cast.LocalOrdinal, message.EventId, cast.Caster, cast.Target)) return Reject(_visual.Diagnostic);
                    ImpactCount++;
                }
                cast.Target.PlayActiveSkillReaction("hurt"); HurtCount++;
            }
            cast.Hit = true; cast.AwaitingHurt = false; cast.PendingImpact = ""; return true;
        }
        if (message.Phase == ActiveSkillVisualPhase.TargetDied)
        {
            if (!cast.Hit || cast.AwaitingHurt || whole && (cast.LastImpact != impact || !cast.LastImpactLethal))
                return Reject("death_without_matching_lethal_damage_and_hurt_event");
            if (play) { cast.Target.PlayActiveSkillReaction("death"); DeathCount++; }
            cast.Dead = true; return true;
        }
        return Reject("unsupported_event_phase");
    }
    public void RetireActor(SkillVisualActor key)
    {
        if (!_actors.Remove(key, out var actor)) return;
        foreach (var cast in _casts.Where(p => p.Value.Start.Caster == key || p.Value.Start.Target == key).Select(p => p.Key).ToArray()) CancelCast(cast);
        _visual?.Despawn(actor);_jiayeVisual?.Despawn(actor);
    }
    public void CancelCast(string castId)
    {
        if (string.IsNullOrEmpty(castId)) return;
        if (_cancelled.Count >= LuohanUnityVisuals.MaximumEventsPerContext) { Invalidate(); return; }
        _cancelled.Add(castId);
        if (_casts.TryGetValue(castId, out var cast)) { _visual?.CancelCast(cast.LocalOrdinal);_jiayeVisual?.CancelCast(cast.LocalOrdinal); }
    }
    public void Invalidate()
    {
        _visual?.Invalidate();_jiayeVisual?.Invalidate(); _active = false; _actors.Clear(); _casts.Clear(); Diagnostic = "retired_context";
    }
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        foreach (var pair in _actors.Where(p => !Valid(p.Value)).ToArray()) RetireActor(pair.Key);
        _visual?.Advance(delta);_jiayeVisual?.Advance(delta);
    }
    public override void _ExitTree() => Invalidate();
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() && !actor.IsQueuedForDeletion();
    private bool Reject(string reason) { Diagnostic = reason; return false; }
}
