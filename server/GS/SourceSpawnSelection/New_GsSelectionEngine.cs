namespace Jianxia2.Server.GS.SourceSpawnSelection;

/// <summary>Static-consumer reconstruction. Not a map loader, NPC allocator, scheduler or visibility publisher.</summary>
public static class New_GsSelectionEngine
{
    public static New_GsSelectionReceipt Choose(New_GsSelectionState state, int datIndex,
        New_GsSelectionMode mode, INew_GsSelectionQueries queries, INew_GsSelectionRandom random)
    {
        ArgumentNullException.ThrowIfNull(state); ArgumentNullException.ThrowIfNull(queries); ArgumentNullException.ThrowIfNull(random);
        var result = new New_GsSelectionReceipt(New_GsSelectionStatus.InvalidInput, "", mode, datIndex);
        if (datIndex < 0 || datIndex >= state.Data.Dat.Count) return result with { Detail = "dat_index_out_of_range" };
        if (datIndex >= state.Data.Ini.Count) return result with { Detail = "native_anchor_ini_index_out_of_range" };
        if (mode != New_GsSelectionMode.Initial && mode != New_GsSelectionMode.Rebirth) return result with { Detail = "invalid_mode" };
        var dat = state.Data.Dat[datIndex];
        int count = dat.SignedPointCount;
        // NEW safety gates, NOT claims that native GS safely rejected these inputs.
        if (count <= 0) return result with { Detail = "native_nonpositive_point_count_unsafe" };
        if (count != dat.Anchors.Count) return result with { Detail = "point_count_storage_mismatch" };
        int threshold = state.Data.Ini[datIndex].Number; // Deliberately DAT-indexed, not outer INI.
        int picked = -1, baseQueries = 0;
        if (count <= threshold)
        {
            for (int j = 0; j < count; j++)
            {
                if (state.ReferenceAt(datIndex, j) != 0) continue;
                New_GsQueryObservation q = mode == New_GsSelectionMode.Initial
                    ? queries.InitialAndRay(dat.Anchors[j]) : queries.RebirthBase(dat.Anchors[j]);
                baseQueries++;
                if (!q.RawValue.HasValue)
                    return result with { Status = New_GsSelectionStatus.UnknownQuery, Detail = "unknown_base_query",
                        BaseQueries = baseQueries, StoppingQuery = q };
                int value = mode == New_GsSelectionMode.Initial ? unchecked((byte)q.RawValue.Value) : q.RawValue.Value;
                if (value != 0 && value != 4) continue;
                picked = j;
                result = result with { Branch = New_GsAnchorBranch.FirstEligibleUnreferenced };
                break;
            }
        }
        if (picked == -1)
        {
            uint draw = random.Next((uint)count);
            if (draw >= count) return result with { Status = New_GsSelectionStatus.InvalidRandomResult,
                Detail = "anchor_rng_out_of_range", BaseQueries = baseQueries };
            picked = (int)draw;
            result = result with { Branch = New_GsAnchorBranch.RandomFallback };
            // No base predicate, reference-count weighting or admission test here.
        }
        var origin = dat.Anchors[picked];
        int before = state.ReferenceAt(datIndex, picked), after = state.Increment(datIndex, picked);
        result = result with { AnchorIndex = picked, BasePoint = origin, BaseQueries = baseQueries,
            ReferenceBefore = before, ReferenceAfter = after };
        uint direction = random.Next(64); // Always after reference increment, even after scan success.
        if (direction >= 64) return result with { Status = New_GsSelectionStatus.InvalidRandomResult, Detail = "direction_rng_out_of_range" };
        result = result with { Direction = (int)direction };
        var last = new New_GsSelectionPoint(0, 0);
        for (int step = 1; step <= 249; step++)
        {
            var offset = New_GsSelectionDirections.Offset((int)direction, step);
            var candidate = Add(origin, offset); // Always original base, never accumulated movement.
            var query = queries.InitialAndRay(candidate); // Same ray predicate for both modes.
            result = result with { RayQueries = step };
            if (!query.RawValue.HasValue)
                return result with { Status = New_GsSelectionStatus.UnknownQuery, Detail = "unknown_ray_query", StoppingQuery = query };
            if (unchecked((byte)query.RawValue.Value) != 0)
                return result with { Status = New_GsSelectionStatus.Complete, Detail = "first_nonzero_ray_query",
                    FinalPoint = Add(origin, last), StoppingQuery = query };
            last = offset;
            result = result with { LastPassedStep = step };
        }
        return result with { Status = New_GsSelectionStatus.Complete, Detail = "all_249_ray_steps_passed", FinalPoint = Add(origin, last) };
    }

    /// <summary>Finite diagnostic replay. Creator callback supplies observations only; this library has no world binding.
    /// Unknown query or invalid data stops the replay, rather than guessing a native result. No rollback is attempted.
    /// Explicit attemptBudget is a NEW resource guard, not an original GS cap.</summary>
    public static New_GsInitialReplayReceipt ReplayInitial(New_GsSelectionState state, INew_GsSelectionQueries queries,
        INew_GsSelectionRandom random, int attemptBudget, Func<New_GsInitialAttempt, New_GsCreationReceipt> observeCreator)
    {
        ArgumentNullException.ThrowIfNull(state); ArgumentNullException.ThrowIfNull(queries);
        ArgumentNullException.ThrowIfNull(random); ArgumentNullException.ThrowIfNull(observeCreator);
        if (attemptBudget < 0) throw new ArgumentOutOfRangeException(nameof(attemptBudget));
        var receipts = new List<New_GsInitialAttemptReceipt>();
        for (int i = 0; i < state.Data.Ini.Count; i++)
        {
            var ini = state.Data.Ini[i];
            int d = state.Data.FindLastDat(ini.NameBytes, false); // strcmp, last hit retained.
            if (d < 0) continue;
            for (int attempt = 0; attempt < ini.Number; attempt++)
            {
                if (receipts.Count >= attemptBudget)
                    return new(false, receipts.AsReadOnly(), new(New_GsSelectionStatus.InvalidInput,
                        "new_replay_attempt_budget_exhausted", New_GsSelectionMode.Initial, d), state.Data.Diagnostics);
                var choice = Choose(state, d, New_GsSelectionMode.Initial, queries, random);
                if (choice.Status != New_GsSelectionStatus.Complete)
                    return new(false, receipts.AsReadOnly(), choice, state.Data.Diagnostics);
                var request = new New_GsInitialAttempt(i, attempt, ini.Number, state.Data.Ini[d].Number, choice);
                var creation = observeCreator(request) ?? throw new InvalidOperationException("null_creation_receipt");
                receipts.Add(new(request, creation));
                // Creator returning null, failed allocation, or missing membership do NOT undo refs or retry.
            }
        }
        return new(true, receipts.AsReadOnly(), null, state.Data.Diagnostics);
    }

    public static New_GsReleaseReceipt Release(New_GsSelectionState state, byte[]? nativeName, int anchorIndex)
    {
        if (nativeName is null || anchorIndex == -1) return new(false, false, "null_name_or_minus_one");
        int d = state.Data.FindLastDat(nativeName, true); // strncmp(name, displayName, 32), last match.
        if (d < 0) return new(false, false, "no_name_match");
        if (anchorIndex < 0 || anchorIndex >= state.Data.Dat[d].Anchors.Count)
            return new(false, true, "native_release_index_unsafe", d, anchorIndex); // NEW safety gate.
        int before = state.ReferenceAt(d, anchorIndex), after = state.DecrementClamp(d, anchorIndex);
        return new(true, false, "released_even_if_previous_zero", d, anchorIndex, before, after);
    }

    /// <summary>Only the release/reselect portion of the already-entered NPC rebirth path.
    /// Does not implement deadline/state gates, auxiliary NPC creation, init, movement or their side effects.
    /// An incomplete result cannot be applied to an NPC. State may already contain the release/increment.</summary>
    public static New_GsRebirthSelectionReceipt ReplayRebirthSelection(New_GsSelectionState state, byte[]? nativeName,
        int oldAnchorIndex, New_GsSelectionPoint savedPoint, INew_GsSelectionQueries queries, INew_GsSelectionRandom random)
    {
        var release = Release(state, nativeName, oldAnchorIndex);
        if (!release.Released) return new(!release.InvalidInput, release, null, oldAnchorIndex, savedPoint);
        int d = state.Data.FindLastDat(nativeName!, false); // Full strcmp here, NOT release's 32-byte compare.
        if (d < 0)
            return new(true, release, new(New_GsSelectionStatus.NoNameMatch, "reselect_no_exact_name_match",
                New_GsSelectionMode.Rebirth, -1), -1, savedPoint);
        var selection = Choose(state, d, New_GsSelectionMode.Rebirth, queries, random);
        if (selection.Status != New_GsSelectionStatus.Complete)
            return new(false, release, selection, oldAnchorIndex, savedPoint);
        return new(true, release, selection, selection.AnchorIndex, selection.FinalPoint!.Value);
    }

    private static New_GsSelectionPoint Add(New_GsSelectionPoint a, New_GsSelectionPoint b)
        => new(unchecked(a.X + b.X), unchecked(a.Y + b.Y));
}
