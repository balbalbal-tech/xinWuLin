using System;
using System.Threading;
using System.Threading.Tasks;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW local transport evidence for one already-issued immutable cast root.
// It cannot accept a cast, clear a pending root, grant a retry or change costs.
internal sealed class MobileSkillWriteObservation
{
    private const int Pending = 0, SocketWriteCompleted = 1, Unconfirmed = 2;
    private readonly object root;
    private int started, outcome;

    internal MobileSkillWriteObservation(object root)
    {
        ArgumentNullException.ThrowIfNull(root);
        this.root = root;
    }

    internal bool IsUnconfirmedFor(object? currentRoot) =>
        ReferenceEquals(root, currentRoot) && Volatile.Read(ref outcome) == Unconfirmed;

    // The actual GameConnection observer runs before its Task completes. Missing
    // observation, a failed Task or an unexpected synchronous exception remain
    // unknown. Task completion alone is never socket-write or server evidence.
    internal async Task ObserveSendAsync(Func<Action<bool>, Task> send)
    {
        if (Interlocked.CompareExchange(ref started, 1, 0) != 0)
        {
            Observe(false);
            return; // Never invoke the transport twice for this root.
        }
        try
        {
            ArgumentNullException.ThrowIfNull(send);
            await send(Observe).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Diagnostic only, not a successful negative business result.
            // Keep the caller's existing pending/authority state unchanged.
            Observe(false);
        }
        finally
        {
            Interlocked.CompareExchange(ref outcome, Unconfirmed, Pending);
        }
    }

    private void Observe(bool socketWriteCompleted)
    {
        if (socketWriteCompleted)
            Interlocked.CompareExchange(ref outcome, SocketWriteCompleted, Pending);
        else
            Interlocked.Exchange(ref outcome, Unconfirmed);
        // Failure is sticky even if a late or contradictory success arrives.
    }
}
