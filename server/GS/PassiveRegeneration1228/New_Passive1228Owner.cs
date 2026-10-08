using System.Text.Json.Serialization;
namespace Jianxia2.Server.GS.PassiveRegeneration1228;

public sealed record Learned1228([property: JsonRequired] int BaseLevel, [property: JsonRequired] int EffectiveLevel);
public sealed record Persistent1228([property: JsonRequired] int Level,
    [property: JsonRequired] Contributions Values, [property: JsonRequired] bool Active);
public sealed record OwnerState([property: JsonRequired] Learned1228? Learned,
    [property: JsonRequired] Persistent1228? Record, [property: JsonRequired] bool EffectsEnabled,
    [property: JsonRequired] Contributions Aggregate);
public sealed record RawOperation(string Operation, Contributions Snapshot);
public sealed record OwnerResult(bool? NativeApiSuccess, string Disposition, OwnerState State,
    IReadOnlyList<RawOperation> RawOperations);
public sealed record OwnerCheckpoint([property: JsonRequired] int Schema,
    [property: JsonRequired] string SourceLuaBlob, [property: JsonRequired] OwnerState State);

/// <summary>NEW managed owner for the finite recovered learned/record branches.
/// It is intended to live under the business server's existing actor lock.
/// Snapshot/removal ordering follows GS; JSON/storage and preflight rejection
/// are NEW integration policies, not the native login serializer or its ABI.</summary>
public sealed class New_Passive1228Owner
{
    public OwnerState State { get; private set; }
    public ExecutionPurpose Purpose { get; }
    private New_Passive1228Owner(OwnerState state, ExecutionPurpose purpose)
    { Validate(state); State = state; Purpose = purpose; }

    public static New_Passive1228Owner CreateEmpty(Known<Contributions>? observedAggregate,
        Known<bool>? effectsEnabled, OwnerInputs owner, ExecutionPurpose purpose)
    {
        RequireOwner(owner, purpose);
        Admission.Require(owner.LifecycleHookAdmitted, purpose, "initial_owner_lifecycle_hook", true);
        return new(new(null, null, Admission.Read(effectsEnabled, purpose, "effects_enabled"),
            Admission.Read(observedAggregate, purpose, "observed_aggregate")), purpose);
    }

    public OwnerCheckpoint Capture() => new(1, Recovered_RegenerationMath.SourceLuaBlob, State);

    // Restoring is a load of the exact saved state, never an implicit apply or
    // a guessed rebuild. The host must prove aggregate/active snapshot ownership
    // and its login ordering. No original relogin trigger is inferred here.
    public static New_Passive1228Owner Restore(OwnerCheckpoint checkpoint, OwnerInputs owner,
        Known<bool>? SavedAggregateContainsActiveSnapshotExactlyOnce, ExecutionPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);
        RequireOwner(owner, purpose);
        Admission.Require(owner.LifecycleHookAdmitted, purpose, "restore_lifecycle_hook", true);
        Admission.Require(SavedAggregateContainsActiveSnapshotExactlyOnce, purpose,
            "saved_aggregate_snapshot_ownership");
        if (checkpoint.Schema != 1 || checkpoint.SourceLuaBlob != Recovered_RegenerationMath.SourceLuaBlob)
            throw new Unsupported1228Input("checkpoint_source_binding");
        return new(checkpoint.State, purpose);
    }

    public OwnerResult Learn(OwnerInputs owner, ActivationInputs activation)
        => SetBaseLevel(1, owner, activation); // Original LearnSkill may downgrade.

    public OwnerResult LevelUp(OwnerInputs owner, ActivationInputs activation)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(owner.LearnedOperationAuthorized, Purpose, "learned_operation_authorized", true);
        if (State.Learned is null) return Result(false, "not_learned", []);
        return SetBaseLevel(State.Learned.BaseLevel + 1, owner, activation);
    }

    public OwnerResult SetBaseLevel(int requested, OwnerInputs owner, ActivationInputs activation)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(owner.LearnedOperationAuthorized, Purpose, "learned_operation_authorized", true);
        if (State.Learned?.BaseLevel == requested) return Result(true, "unchanged_base_level", []);
        if (requested <= 0) return Forget(owner);
        var levels = RequireActivation(activation);
        if (requested > levels.MaximumBase || requested > Recovered_RegenerationMath.MaximumSourceLevel)
            throw new Unsupported1228Input("requested_base_level_exceeds_known_maximum");
        bool initiallyAbsent = State.Learned is null;
        // Initial-new-entry applies requested level. Subsequent setter refresh
        // applies resolved EFFECTIVE level (base and effective are distinct).
        int recordLevel = initiallyAbsent ? requested : levels.Effective;
        Contributions values = Recovered_RegenerationMath.SourceValues(recordLevel);
        List<RawOperation> events = [];
        var aggregate = State.Aggregate;
        // A new learned entry does not run the setter's remove-old call. If an
        // independently restored record already exists, the ordinary container
        // refresh rule still rejects a lower incoming snapshot.
        if (initiallyAbsent && State.Record is { } existing && existing.Level > recordLevel)
        {
            State = State with { Learned = new(requested, levels.Effective) };
            return Result(true, "learned_new_record_refresh_rejected_lower_level", events);
        }
        if (State.Record is { Active: true } old) aggregate = Apply(aggregate, old.Values, true, events);
        if (State.EffectsEnabled) aggregate = Apply(aggregate, values, false, events);
        State = new(new(requested, levels.Effective), new(recordLevel, values, State.EffectsEnabled),
            State.EffectsEnabled, aggregate);
        return Result(true, initiallyAbsent ? "learned_new" : "learned_replaced_remove_before_apply", events);
    }

    public OwnerResult Forget(OwnerInputs owner)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(owner.LearnedOperationAuthorized, Purpose, "learned_operation_authorized", true);
        // Missing learned ID returns false; it is not an arbitrary persistent
        // record cleanup API. This distinction matters after direct record tests.
        if (State.Learned is null) return Result(false, "not_learned", []);
        List<RawOperation> events = [];
        var aggregate = State.Aggregate;
        if (State.Record is { Active: true } old) aggregate = Apply(aggregate, old.Values, true, events);
        State = new(null, null, State.EffectsEnabled, aggregate);
        return Result(true, "forgotten", events);
    }

    public OwnerResult Suspend(OwnerInputs owner) => SetEnabled(false, owner);
    public OwnerResult Resume(OwnerInputs owner) => SetEnabled(true, owner);
    private OwnerResult SetEnabled(bool enabled, OwnerInputs owner)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(owner.LifecycleHookAdmitted, Purpose, "suspend_resume_hook", true);
        List<RawOperation> events = [];
        var record = State.Record; var aggregate = State.Aggregate;
        if (record is not null && record.Active != enabled)
        {
            aggregate = Apply(aggregate, record.Values, !enabled, events);
            record = record with { Active = enabled };
        }
        State = State with { EffectsEnabled = enabled, Record = record, Aggregate = aggregate };
        return Result(null, enabled ? "effects_resumed" : "effects_suspended", events);
    }

    public OwnerResult RefreshRecord(int incomingLevel, OwnerInputs owner, ActivationInputs activation)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(owner.LifecycleHookAdmitted, Purpose, "record_refresh_hook", true);
        var levels = RequireActivation(activation);
        if (levels.Effective != incomingLevel)
            throw new Unsupported1228Input("incoming_record_level_not_admitted_level");
        Contributions values = Recovered_RegenerationMath.SourceValues(incomingLevel);
        if (State.Record is { } old && old.Level > incomingLevel)
            return Result(null, "incoming_discarded_lower_level", []);
        List<RawOperation> events = [];
        var aggregate = State.Aggregate;
        bool replaces = State.Record is not null;
        if (State.Record is { Active: true } active) aggregate = Apply(aggregate, active.Values, true, events);
        if (State.EffectsEnabled) aggregate = Apply(aggregate, values, false, events);
        State = State with { Record = new(incomingLevel, values, State.EffectsEnabled), Aggregate = aggregate };
        return Result(null, replaces ? "existing_replaced" : "new_record_inserted", events);
    }

    public OwnerResult Rebuild(OwnerInputs owner, ActivationInputs activation, Known<bool>? dirtyHookRequested)
    {
        RequireOwner(owner, Purpose);
        Admission.Require(dirtyHookRequested, Purpose, "source_dirty_rebuild_requested", true);
        if (State.Learned is null) return Result(null, "no_learned_passive", []);
        var levels = RequireActivation(activation);
        if (levels.Effective != State.Learned.EffectiveLevel)
            throw new Unsupported1228Input("rebuild_effective_level_not_current_learned_snapshot");
        return RefreshRecord(levels.Effective, owner, activation);
    }

    // Use when another admitted source changes shared contribution slots. No
    // recomputation from an imagined baseline: native saturation is lossy.
    public void ObserveCurrentAggregate(Known<Contributions>? aggregate, OwnerInputs owner)
    {
        RequireOwner(owner, Purpose);
        State = State with { Aggregate = Admission.Read(aggregate, Purpose, "observed_aggregate") };
    }

    private (int Effective, int MaximumBase) RequireActivation(ActivationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        Admission.Require(inputs.EquipmentAndWeaponLimitAdmitted, Purpose, "equipment_weapon_limit", true);
        Admission.Require(inputs.ActorReceiverAdmitted, Purpose, "actor_receiver", true);
        Admission.Require(inputs.StateEvaluationFiltersAdmitted, Purpose, "state_evaluation_filters", true);
        int effective = Admission.Read(inputs.EffectiveLevel, Purpose, "effective_level", true);
        int maximum = Admission.Read(inputs.MaximumBaseLevel, Purpose, "maximum_base_level", true);
        if (effective is < 1 or > 8 || maximum is < 1 or > 8)
            throw new Unsupported1228Input("resolved_level_outside_known_source_domain");
        return (effective, maximum);
    }

    private static void RequireOwner(OwnerInputs owner, ExecutionPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(owner);
        Admission.Require(owner.ExclusiveActorOwner, purpose, "exclusive_actor_owner");
        Admission.Require(owner.CurrentActorBinding, purpose, "current_actor_binding");
    }

    private static Contributions Apply(Contributions aggregate, Contributions values, bool remove, List<RawOperation> events)
    {
        events.Add(new(remove ? "remove" : "apply", values));
        return Recovered_RegenerationMath.SourceApply(aggregate, values, remove);
    }

    private OwnerResult Result(bool? success, string disposition, List<RawOperation> events)
        => new(success, disposition, State, events.AsReadOnly());

    private static void Validate(OwnerState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Learned is { } learned && (learned.BaseLevel is < 1 or > 8 || learned.EffectiveLevel is < 1 or > 8))
            throw new Unsupported1228Input("invalid_saved_learned_level");
        if (state.Record is { } record && (record.Values != Recovered_RegenerationMath.SourceValues(record.Level) ||
            record.Active && !state.EffectsEnabled))
            throw new Unsupported1228Input("invalid_saved_record_snapshot");
    }
}
