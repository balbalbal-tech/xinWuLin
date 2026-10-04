using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;
public sealed partial class Recovered_TableNodes
{
    internal void Recovered_ValueWordAtF92cd4(int index, New_NodeSourceWord source)
    {
        int at = index * 40 + 16;
        for (int i = 0; i < 8; i++)
        {
            bool known = (source.KnownMask & (1 << i)) != 0;
            if (known) _bytes![at + i] = unchecked((byte)(source.Bits >> (8 * i)));
            _known![at + i] = (byte)(known ? New_TableByteKind.SourceScalar : New_TableByteKind.Unknown);
        }
    }
    internal void Recovered_ValueReferenceAtF92cdb(int index, Recovered_ClosureAtF89ce4 closure)
    { NewDropStringValueForClosureWrite(index); _closureValues![index] = closure; _known!.AsSpan(index * 40 + 24, 8).Fill((byte)New_TableByteKind.ManagedReference); }
}
public static partial class Recovered_TableNodeStrings
{
    /// <summary>NEW admission validates the captured existing slot; caller must perform actual context/tag dispatch first.</summary>
    internal static New_TableNodeResult Recovered_CopyExistingClosureAtF92cc2(Recovered_TableOwner owner,
        Recovered_TableAtF8f6e8 table, Recovered_StringAtF8ed61 key, New_TableNodePosition expected,
        Recovered_StartupClosureOwner closures)
    {
        var admission = Admit(owner, table, key, out var nodes, out int index);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, expected);
        if (expected.Storage != nodes || expected.Index < 0 || expected.Index >= nodes.Count || !nodes.NewHasStringValueReferences)
            return new(New_TableNodeOutcome.TableStateUnavailable, null);
        var lookup = Lookup(nodes, index, key);
        if (lookup.Outcome != New_TableNodeOutcome.ValuePositionReturned) return lookup;
        if (lookup.Node != expected) return new(New_TableNodeOutcome.TableStateUnavailable, null);
        index = expected.Index;
        var unavailable = Capture(owner, closures, out var source);
        if (unavailable.HasValue) return new(unavailable.Value, expected);
        nodes.Recovered_ValueWordAtF92cd4(index, source.FirstWord);
        nodes.Recovered_ValueReferenceAtF92cdb(index, source.Closure);
        return new(New_TableNodeOutcome.NormalExistingValueCopied, expected, false, false, true, true);
    }
}
