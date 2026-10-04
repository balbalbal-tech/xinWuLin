namespace Jianxia2.Server.GS.LuaContextSelection;

/// <summary>Evidence for one held DWORD. These are managed observations, never a native pointer or VM certificate.</summary>
public enum New_WordEvidence
{
    Unobserved,
    ExplicitPriorObservation,
    SourceOldSelectionStoreAtF86d21,
    SourceRequestedSelectionStoreAtF86d2a,
    SourceOldSelectionStoreAtF86bb9,
    SourceNewContextSelectionStoreAtF86bc9,
    SourceContextCountStoreAtF86bd6,
    SourceNewContextOutputStoreAtF86cbf,
    SourceInitialContextCountStoreAtF8e4f4,
    SourceInitialContextSelectionStoreAtF8e502,
    SourceColdSelectionStoreAtF8e71b
}

public readonly record struct New_WordObservation(int? Value, New_WordEvidence Evidence);

/// <summary>
/// An owned scalar location with stable managed identity. Whole-word aliasing is represented by
/// passing the same object. Unaligned/partial overlap and native addresses are outside this API.
/// </summary>
public sealed class New_ObservedContextWord
{
    private int? _value;
    private New_WordEvidence _evidence;

    private New_ObservedContextWord(int? observedValue)
    {
        _value = observedValue;
        _evidence = observedValue.HasValue ? New_WordEvidence.ExplicitPriorObservation : New_WordEvidence.Unobserved;
    }

    public static New_ObservedContextWord NewFromObservation(int? observedValue) => new(observedValue);
    public New_WordObservation Observe() => new(_value, _evidence);

    internal void Write(int value, New_WordEvidence evidence)
    {
        _value = value;
        _evidence = evidence;
    }
}

/// <summary>
/// Exactly two separately owned words observed at a receiver's +d4 and +d8. Construction is a
/// NEW observation import, not f8e38b, f86a67, lua_open, a KLua constructor or a registry producer.
/// No table, Lua state, pointer, runtime token, or hidden default words are manufactured.
/// </summary>
public sealed partial class Recovered_ContextSelectionFragment
{
    private Recovered_ContextSelectionFragment(int? observedD4, int? observedD8)
    {
        CountAtD4 = New_ObservedContextWord.NewFromObservation(observedD4);
        SelectionAtD8 = New_ObservedContextWord.NewFromObservation(observedD8);
    }

    public static Recovered_ContextSelectionFragment NewFromObservedWords(int? observedD4, int? observedD8)
        => new(observedD4, observedD8);

    public New_ObservedContextWord CountAtD4 { get; }
    public New_ObservedContextWord SelectionAtD8 { get; }
}

public enum Recovered_SelectionOutcome
{
    SourceReturnedNegativeIndex,
    SourceReturnedIndexOutsideCount,
    SourceReturnedSelected,
    NewMissingReceiverBeforeCountRead,
    NewUnobservedCountBeforeRead,
    NewUnobservedSelectionBeforeRead
}

/// <summary>Local source-program result only. It is not accepted by any VM/registry/NPC readiness API.</summary>
public readonly struct Recovered_SelectionResult
{
    internal Recovered_SelectionResult(Recovered_SelectionOutcome outcome, int? originalReturn,
        bool countRead, bool selectionRead, bool oldOutputWritten, bool selectionWritten, uint? stoppedBefore, int? oldStoreValue = null)
    {
        Outcome = outcome;
        OriginalReturn = originalReturn;
        CountRead = countRead;
        SelectionRead = selectionRead;
        OldOutputWritten = oldOutputWritten;
        SelectionWritten = selectionWritten;
        NewStoppedBeforeInstruction = stoppedBefore;
        OldSelectionStoreValue = oldStoreValue;
    }

    public Recovered_SelectionOutcome Outcome { get; }
    public int? OriginalReturn { get; }
    public bool CountRead { get; }
    public bool SelectionRead { get; }
    public bool OldOutputWritten { get; }
    public bool SelectionWritten { get; }
    /// <summary>The value written at f86d21, which may differ from the output location after a later aliased store.</summary>
    public int? OldSelectionStoreValue { get; }
    public uint? NewStoppedBeforeInstruction { get; }
}

/// <summary>
/// Address-named recovery of the complete leaf f86ce1..f86d36, in an exclusive managed domain.
/// The original method has no recovered symbol. Calls mutate actual held locations, not detached
/// projections. Callers must serialize access; no implicit locks or native races are emulated.
/// </summary>
public static class Recovered_ContextSelection
{
    public static Recovered_SelectionResult Recovered_SelectAtF86ce1(
        Recovered_ContextSelectionFragment? receiver,
        int requestedIndex,
        New_ObservedContextWord? oldSelectionOutput = null)
    {
        // f86cf0/f86cf4: signed negative requests return before touching receiver or output.
        if (requestedIndex < 0)
            return new(Recovered_SelectionOutcome.SourceReturnedNegativeIndex, -1, false, false, false, false, null);

        // NEW admission stops exactly before the first unavailable native read, without writes.
        if (receiver is null)
            return new(Recovered_SelectionOutcome.NewMissingReceiverBeforeCountRead, null, false, false, false, false, 0xf86cfa);
        var count = receiver.CountAtD4.Observe().Value;
        if (!count.HasValue)
            return new(Recovered_SelectionOutcome.NewUnobservedCountBeforeRead, null, false, false, false, false, 0xf86cfa);

        // f86d00/f86d03: count > request is signed JG. There is no normalization or overflow arithmetic.
        if (count.Value <= requestedIndex)
            return new(Recovered_SelectionOutcome.SourceReturnedIndexOutsideCount, -1, true, false, false, false, null);

        bool outputWritten = false;
        int? oldStoreValue = null;
        if (oldSelectionOutput is not null)
        {
            var previous = receiver.SelectionAtD8.Observe().Value;
            if (!previous.HasValue)
                return new(Recovered_SelectionOutcome.NewUnobservedSelectionBeforeRead, null, true, false, false, false, 0xf86d17);

            // f86d21 occurs BEFORE f86d2a. This preserves aliasing to +d4 or +d8, including
            // a count changed by the output write: the source does not re-check the bound.
            oldSelectionOutput.Write(previous.Value, New_WordEvidence.SourceOldSelectionStoreAtF86d21);
            outputWritten = true;
            oldStoreValue = previous.Value;
        }

        // With null output, old +d8 is never read: overwriting an unobserved old word is valid.
        receiver.SelectionAtD8.Write(requestedIndex, New_WordEvidence.SourceRequestedSelectionStoreAtF86d2a);
        return new(Recovered_SelectionOutcome.SourceReturnedSelected, 0, true, outputWritten, outputWritten, true, null, oldStoreValue);
    }
}
