namespace Jianxia2.Server.GS.PassiveRegeneration1228;

public enum InputOrigin { OriginalSourceEstablished, ExistingHostInvariant, OracleFixture }
public enum ExecutionPurpose { SourceFaithfulHost, OracleFixture }

/// <summary>NEW explicit input envelope. A provenance label records a trusted
/// caller's evidence; it does not independently prove that evidence. No client
/// packet may create these facts. Missing inputs are null, never guessed zero.</summary>
public sealed record Known<T>(T Value, InputOrigin Origin, string Evidence);

public sealed class Unsupported1228Input(string code) : InvalidOperationException(code)
{
    public string Code { get; } = code;
}

internal static class Admission
{
    internal static T Read<T>(Known<T>? fact, ExecutionPurpose purpose, string name,
        bool needsOriginalSource = false)
    {
        if (fact is null || string.IsNullOrWhiteSpace(fact.Evidence) || !Enum.IsDefined(fact.Origin))
            throw new Unsupported1228Input("unknown_" + name);
        if (!Enum.IsDefined(purpose)) throw new Unsupported1228Input("invalid_execution_purpose");
        if (purpose == ExecutionPurpose.SourceFaithfulHost && fact.Origin == InputOrigin.OracleFixture)
            throw new Unsupported1228Input("fixture_is_not_host_evidence_" + name);
        if (needsOriginalSource && fact.Origin != InputOrigin.OriginalSourceEstablished &&
            !(purpose == ExecutionPurpose.OracleFixture && fact.Origin == InputOrigin.OracleFixture))
            throw new Unsupported1228Input("original_source_gate_unresolved_" + name);
        return fact.Value;
    }

    internal static void Require(Known<bool>? fact, ExecutionPurpose purpose, string name,
        bool needsOriginalSource = false)
    {
        if (!Read(fact, purpose, name, needsOriginalSource))
            throw new Unsupported1228Input("not_admitted_" + name);
    }
}

/// <summary>Source-unclosed activation policy is provided separately from the
/// recovered owner operations. Each fact must be observed at the operation's
/// current actor/equipment revision, not cached forever from an earlier learn.
/// StateEvaluationFiltersAdmitted asserts that the accepted evaluated list
/// contains exactly source ID6/ID4 values for the admitted level. A filtered,
/// dropped or additionally modified state list does not satisfy this gate.</summary>
public sealed record ActivationInputs(
    Known<bool>? EquipmentAndWeaponLimitAdmitted,
    Known<bool>? ActorReceiverAdmitted,
    Known<bool>? StateEvaluationFiltersAdmitted,
    Known<int>? EffectiveLevel,
    Known<int>? MaximumBaseLevel);

/// <summary>The first two facts can be supplied by a real existing server lock
/// and authenticated character/generation binding. Source-operation authority
/// includes the actual teacher/script or already-owned skill path, and native
/// learned-list capacity admission (up to64 entries) for a new entry. A server
/// permission to edit a field alone does not establish that source admission.</summary>
public sealed record OwnerInputs(
    Known<bool>? ExclusiveActorOwner,
    Known<bool>? CurrentActorBinding,
    Known<bool>? LearnedOperationAuthorized,
    Known<bool>? LifecycleHookAdmitted);

public sealed record HpInputs(
    Known<int>? Hp,
    Known<int>? MaxHp,
    Known<int>? PointSlot62,
    Known<int>? PercentSlot64,
    Known<int>? CantRestoreLifeSlotC6,
    Known<int>? Slot188,
    Known<int>? Slot189,
    Known<bool>? DeadFlag80,
    Known<int>? SharedFrame,
    Known<bool>? DeathQueueResolved,
    Known<bool>? EarlierHeartbeatEffectsResolved,
    Known<bool>? NoInterleavingHpOrMaxHpWrites,
    Known<bool>? SingleActorInvocationForFrame);
