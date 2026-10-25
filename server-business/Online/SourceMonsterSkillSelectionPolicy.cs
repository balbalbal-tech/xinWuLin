namespace Jianxia2.BusinessHost;

public enum SourceMonsterSkillSlotCopyStatus { SignedTemplateCopy, ClearedByZeroIdOrLevel, UnsupportedSourceInteger }

/// <summary>Distinct lexical, stored WORD/WORD/BYTE and initial actor signed-DWORD views.
/// Slot is one-based; no master existence or runtime admission test is applied.</summary>
public sealed record SourceMonsterSkillSelectionSlot(int Slot, SourceMonsterSkillInteger Id,
    SourceMonsterSkillInteger Level, SourceMonsterSkillInteger RawChance,
    SourceMonsterSkillSlotCopyStatus Status, int? InitialActorId, int? InitialActorLevel, int? InitialActorWeight)
{
    public bool RuntimeEnabled => false;
}

/// <summary>Immutable snapshot of ONLY the proven template-to-actor assignment domain.
/// No current actor, AI owner, random generator, source-load success or cast is observed.</summary>
public sealed class SourceMonsterSkillSelectionProjection
{
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public IReadOnlyList<SourceMonsterSkillSelectionSlot> Slots { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public bool RuntimeEnabled => false;
    public string PolicyVersion => "native_58b442_explicit_eax_v1";
    public string UnavailableInputs => "current_actor_arrays_and_owner;rand_return_observations_and_state;caller_continuation";
    public int? InitialSignedWeightTotal => Slots.All(s => s.InitialActorWeight.HasValue)
        ? Slots.Sum(s => s.InitialActorWeight!.Value) : null;

    private SourceMonsterSkillSelectionProjection(SourceMonsterSkillReferences source, bool imported)
    {
        SourceRevisionSha1 = source.Behavior.SourceRevisionSha1;
        SourceRowId = source.Behavior.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        Slots = Array.AsReadOnly(source.Slots.Select(s =>
        {
            // 5adc0a/5adc22 test stored WORDs for zero, not signed positivity.
            bool clear = s.Id.StoredValue == 0 || s.Level.StoredValue == 0;
            bool known = s.Id.StoredValue.HasValue && s.Level.StoredValue.HasValue && s.RawChance.StoredValue.HasValue;
            var status = clear ? SourceMonsterSkillSlotCopyStatus.ClearedByZeroIdOrLevel
                : known ? SourceMonsterSkillSlotCopyStatus.SignedTemplateCopy
                : SourceMonsterSkillSlotCopyStatus.UnsupportedSourceInteger;
            return new SourceMonsterSkillSelectionSlot(s.Slot, s.Id, s.Level, s.RawChance, status,
                clear ? 0 : known ? unchecked((short)s.Id.StoredValue!.Value) : null,
                clear ? 0 : known ? unchecked((short)s.Level.StoredValue!.Value) : null,
                clear ? 0 : known ? unchecked((sbyte)s.RawChance.StoredValue!.Value) : null);
        }).ToArray());
    }

    public static SourceMonsterSkillSelectionProjection ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.ReadTemplateSkills(sourceRowId), true);
    }

    /// <summary>Lexical input is not certified as an imported row. Existing validated parser
    /// derives values afresh; caller-constructed integer projections are not accepted.</summary>
    public static SourceMonsterSkillSelectionProjection ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior.ReadSkillReferences(), false);
    }
}

public enum SourceMonsterSkillSelectionState
{
    Unavailable,
    // Explicit counterfactual input, NOT a claim that a native actor currently has this state.
    AssumeInitialTemplateAssignmentsUnchanged
}
public enum SourceMonsterSkillSelectionDisposition
{
    ActorStateUnavailable, UnsupportedSourceProjection, RandReturnUnavailable,
    NonPositiveTotal, FirstStrictSuccess, EarliestLargestFallback
}
public sealed record SourceMonsterSkillSelectionAttempt(int NativeIndex, int Weight, int RandEax,
    int SignedRemainder, bool StrictSuccess);

/// <summary>NativeIndex is zero-based, -1 for the source nonpositive-total return, null
/// when required inputs are unavailable. Output values model non-null out pointers only.</summary>
public sealed record SourceMonsterSkillSelectionResult(SourceMonsterSkillSelectionDisposition Disposition,
    int? SignedWeightTotal, int? NativeIndex, int? OutputId, int? OutputLevel,
    int? NextRequiredDrawNativeIndex, IReadOnlyList<SourceMonsterSkillSelectionAttempt> Attempts)
{
    public bool RuntimeEnabled => false;
    public string Scope => "conditional_initial_assignment_leaf_only_not_current_actor_or_ai_selection";
}

public static class SourceMonsterSkillSelectionPolicy
{
    /// <summary>Pure 58b442 leaf. Caller supplies up to four signed EAX observations from
    /// the rand import call. No RNG is created, seeded or invoked. Negative observations
    /// preserve machine signed-remainder semantics, not a claim of standard rand reachability.
    /// Every attempted slot consumes one observation, INCLUDING zero/negative weights.</summary>
    public static SourceMonsterSkillSelectionResult Evaluate(SourceMonsterSkillSelectionProjection projection,
        SourceMonsterSkillSelectionState state = SourceMonsterSkillSelectionState.Unavailable,
        IReadOnlyList<int?>? randEaxObservations = null)
    {
        ArgumentNullException.ThrowIfNull(projection);
        if (state is not (SourceMonsterSkillSelectionState.Unavailable or SourceMonsterSkillSelectionState.AssumeInitialTemplateAssignmentsUnchanged))
            throw new ArgumentOutOfRangeException(nameof(state));
        var attempts = new List<SourceMonsterSkillSelectionAttempt>();
        int? total = projection.InitialSignedWeightTotal;
        if (state == SourceMonsterSkillSelectionState.Unavailable)
            return Result(SourceMonsterSkillSelectionDisposition.ActorStateUnavailable);
        if (!total.HasValue) return Result(SourceMonsterSkillSelectionDisposition.UnsupportedSourceProjection);
        // Proven projection weights are -128..127 or cleared zero: sum -512..508, no overflow.
        if (total.Value <= 0) return Result(SourceMonsterSkillSelectionDisposition.NonPositiveTotal, -1, 0, 0);
        // No observation access at all on unavailable-state or nonpositive-total branches.
        // Read at most four indexed values, and only for attempted slots; never enumerate a supplied list.
        int drawCount = randEaxObservations?.Count ?? 0;
        if (drawCount is < 0 or > 4) throw new ArgumentOutOfRangeException(nameof(randEaxObservations));
        int largest = 0, fallbackIndex = 0;
        for (int i = 0; i < 4; i++)
        {
            int weight = projection.Slots[i].InitialActorWeight!.Value;
            if (weight > largest) { largest = weight; fallbackIndex = i; }
            int? observation = i < drawCount ? randEaxObservations![i] : null;
            if (!observation.HasValue)
                return Result(SourceMonsterSkillSelectionDisposition.RandReturnUnavailable, next: i);
            int eax = observation.Value;
            int remainder = eax % total.Value; // C# truncates toward zero, like CDQ/IDIV here.
            bool success = weight > remainder;
            attempts.Add(new(i, weight, eax, remainder, success));
            if (success) return Selected(SourceMonsterSkillSelectionDisposition.FirstStrictSuccess, i);
        }
        return Selected(SourceMonsterSkillSelectionDisposition.EarliestLargestFallback, fallbackIndex);

        SourceMonsterSkillSelectionResult Selected(SourceMonsterSkillSelectionDisposition disposition, int i)
            => Result(disposition, i, projection.Slots[i].InitialActorId, projection.Slots[i].InitialActorLevel);
        SourceMonsterSkillSelectionResult Result(SourceMonsterSkillSelectionDisposition disposition, int? index = null,
            int? id = null, int? level = null, int? next = null)
            => new(disposition, total, index, id, level, next, Array.AsReadOnly(attempts.ToArray()));
    }
}
