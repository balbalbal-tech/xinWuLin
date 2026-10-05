using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.AcceptBatch.Tests")]

namespace Jianxia2.Server.GS;

internal sealed partial class KG_AsyncSocketStream
{
    // Source0x4ac0a4/0x4ac0b6: one DWORD store. Its semantic field name and
    // ignored machine return are not inferred. No substitute success flag.
    internal void Recovered_StoreBatchValueAt98(int value)
    {
        Recovered_ValueAt98 = unchecked((uint)value);
        Wrote(0x98, 4, unchecked((uint)value));
    }
}

public sealed partial class NewUnpublishedAsyncArena
{
    internal sealed partial class NewAsyncResourceSession
    {
        internal object NewStoreInstalledBatchValue98(object actualCandidate, int sourceValue)
        {
            RequireActive(); RequireUnInitPair(actualCandidate);
            if (body.NewInstalledOwnership is null || !body.NewInstalledOwnership.Committed ||
                !ReferenceEquals(body.NewInstalledOwnership.CandidateIdentity, actualCandidate) ||
                body.NewResourcePhase != NewAsyncResourcePhase.Initialized ||
                body.NewResourceRelease != NewAsyncReleaseProgress.None || body.Recovered_ReferenceCountAt20 != 1)
                throw new InvalidOperationException("Batch field store requires the same installed sole-reference body.");
            body.Recovered_StoreBatchValueAt98(sourceValue);
            return body; // Actual managed binding; no fabricated numeric native pointer.
        }
    }
}
