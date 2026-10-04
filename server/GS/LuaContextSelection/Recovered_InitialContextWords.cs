namespace Jianxia2.Server.GS.LuaContextSelection;

public readonly record struct Recovered_InitialContextWordResult(bool CountWritten, bool SelectionWritten);
public static class Recovered_InitialContextWords
{
    /// <summary>Only the two tail stores, in source order. A caller must separately establish actual array/table prerequisites.</summary>
    public static Recovered_InitialContextWordResult Recovered_PublishAtF8e4f4(Recovered_ContextSelectionFragment receiver)
    {
        ArgumentNullException.ThrowIfNull(receiver); // NEW managed admission before any source effect.
        receiver.CountAtD4.Write(1, New_WordEvidence.SourceInitialContextCountStoreAtF8e4f4);
        receiver.SelectionAtD8.Write(0, New_WordEvidence.SourceInitialContextSelectionStoreAtF8e502);
        return new(true, true);
    }
}
