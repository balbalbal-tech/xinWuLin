namespace Jianxia2.Server.GS.LuaContextSelection;

public enum Recovered_ContextWordOutcome
{
    ReachedF86bdc,
    ReachedReturnZeroAtF86cc1,
    NewMissingReceiver,
    NewUnobservedSelection,
    NewUnobservedCount
}

public readonly record struct Recovered_ContextWordResult(
    Recovered_ContextWordOutcome Outcome,
    uint? NewStoppedBeforeInstruction,
    bool OldOutputWritten,
    int? OldOutputStoreValue,
    bool SelectionWritten,
    bool CountWritten,
    bool NewOutputWritten,
    int? NewOutputStoreValue,
    int? SelectedIndex);

/// <summary>
/// Two finite source-program blocks. No generic field writer, array allocation or VM readiness.
/// Values/knownness are mutated on the same actual held words used by f86ce1.
/// </summary>
public static class Recovered_ContextProducerWords
{
    public static Recovered_ContextWordResult Recovered_PublishAtF86ba4(
        Recovered_ContextSelectionFragment? receiver, New_ObservedContextWord? oldSelectionOutput = null)
    {
        bool oldWritten = false; int? oldValue = null;
        if (oldSelectionOutput is not null)
        {
            if (receiver is null) return new(Recovered_ContextWordOutcome.NewMissingReceiver, 0xf86baf, false, null, false, false, false, null, null);
            var current = receiver.SelectionAtD8.Observe().Value;
            if (!current.HasValue) return new(Recovered_ContextWordOutcome.NewUnobservedSelection, 0xf86baf, false, null, false, false, false, null, null);
            oldSelectionOutput.Write(current.Value, New_WordEvidence.SourceOldSelectionStoreAtF86bb9);
            oldWritten = true; oldValue = current.Value;
        }
        if (receiver is null) return new(Recovered_ContextWordOutcome.NewMissingReceiver, 0xf86bbf, oldWritten, oldValue, false, false, false, null, null);
        // Source reads count AFTER the optional output store. The output may alias this count word.
        var count = receiver.CountAtD4.Observe().Value;
        if (!count.HasValue) return new(Recovered_ContextWordOutcome.NewUnobservedCount, 0xf86bbf, oldWritten, oldValue, false, false, false, null, null);
        receiver.SelectionAtD8.Write(count.Value, New_WordEvidence.SourceNewContextSelectionStoreAtF86bc9);
        receiver.CountAtD4.Write(unchecked(count.Value + 1), New_WordEvidence.SourceContextCountStoreAtF86bd6);
        return new(Recovered_ContextWordOutcome.ReachedF86bdc, null, oldWritten, oldValue, true, true, false, null, count.Value);
    }

    public static Recovered_ContextWordResult Recovered_OutputAtF86caa(
        Recovered_ContextSelectionFragment? receiver, New_ObservedContextWord? newIndexOutput = null)
    {
        // Null output branches directly to the producer's literal return0; it never reads receiver.
        if (newIndexOutput is null) return new(Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1, null, false, null, false, false, false, null, null);
        if (receiver is null) return new(Recovered_ContextWordOutcome.NewMissingReceiver, 0xf86cb5, false, null, false, false, false, null, null);
        var current = receiver.SelectionAtD8.Observe().Value;
        if (!current.HasValue) return new(Recovered_ContextWordOutcome.NewUnobservedSelection, 0xf86cb5, false, null, false, false, false, null, null);
        newIndexOutput.Write(current.Value, New_WordEvidence.SourceNewContextOutputStoreAtF86cbf);
        return new(Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1, null, false, null, false, false, true, current.Value, null);
    }
}
