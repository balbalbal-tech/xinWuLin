using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GsFoundation.CandidateMode0Setup.Tests")]
namespace Jianxia2.Server.GS;

/// <summary>Fixed NEW composition of an actual candidate with source mode0 setup.
/// Result1 means this setup operation sent its complete envelope; the same owner
/// remains uninstalled. No epoll registration, Async installation or readiness.
/// A repeat is an admission error that preserves a previously successful owner.</summary>
public static class NewLinuxCandidateMode0Setup
{
    public static int SendOnce(NewLinuxAcceptedCandidate candidate, out Recovered_SetupStatePair sourceOutputs)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return candidate.New_SendMode0SetupOnce(out sourceOutputs, null);
    }
}

public sealed partial class NewLinuxAcceptedCandidate
{
    private bool newSetupAttempted;
    private Recovered_SetupStatePair newSetupOutputs;
    private int? newSetupResult;

    internal int New_SendMode0SetupOnce(out Recovered_SetupStatePair sourceOutputs, NewCandidateSetupProbe? inspection)
    {
        lock (gate)
        {
            // Admission is deliberately outside the first-attempt catch/finally.
            // A repeat changes no output/RNG/socket state and does not close an
            // already successful connection still owned by the caller.
            ObjectDisposedException.ThrowIf(closed, this);
            if (newSetupAttempted) throw new InvalidOperationException("NEW candidate setup admits only one attempt.");
            newSetupAttempted = true;
            newSetupOutputs = default; // Source caller initializes both local outputs0.
            try
            {
                // The selector was copied from this candidate's actual acceptor+18,
                // under that acceptor's gate. No caller flag can fabricate mode0.
                if (sourceSetupMode != 0)
                    throw new InvalidOperationException("NEW fixed setup profile refuses a candidate whose source mode is not0.");
                if (socket is null) throw new InvalidOperationException("No privately owned candidate Socket.");
                inspection?.BeforeService();
                inspection?.Inject(NewCandidateSetupFault.BeforeService);
                // Fixed real process owner, actual KG_Buffer and existing native
                // poll/send/release path. Never replace it with a callback/model.
                int result = NewLinuxProcessMode0Setup.Recovered_SetupMode0(socket, ref newSetupOutputs);
                newSetupResult = result;
                inspection?.AfterService(result, newSetupOutputs);
                inspection?.Inject(NewCandidateSetupFault.AfterService);
                if (result != 1) Dispose(); // Source closes a failed accepted candidate.
                return result; // Setup0/1 only, never complete accept/install status.
            }
            catch
            {
                Dispose(); // Same actual owner; sender already released its borrow/buffer.
                throw; // NEW managed/refusal failures remain exceptions, not source0.
            }
            finally
            {
                sourceOutputs = newSetupOutputs; // Preserve actual committed prefix; no rollback or fabricated pair.
            }
        }
    }

    internal NewCandidateSetupSnapshot New_SetupSnapshotForTest
    { get { lock (gate) return new(sourceSetupMode, newSetupAttempted, newSetupOutputs, newSetupResult, closed); } }
}

internal readonly record struct NewCandidateSetupSnapshot(int SourceMode, bool Attempted,
    Recovered_SetupStatePair Outputs, int? ActualSetupReturn, bool Closed);
internal enum NewCandidateSetupFault { None, BeforeService, AfterService }
internal sealed class NewCandidateSetupProbe
{
    internal NewCandidateSetupFault Fault;
    internal bool PauseBeforeService, PauseAfterService;
    internal readonly ManualResetEventSlim BeforeReached = new(), ContinueBefore = new(), AfterReached = new(), ContinueAfter = new();
    internal int BeforeServiceVisits, ServiceReturns;
    internal int? ActualReturn;
    internal Recovered_SetupStatePair ActualOutputs;
    internal void BeforeService()
    {
        BeforeServiceVisits++;
        if (PauseBeforeService) { BeforeReached.Set(); if (!ContinueBefore.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW fixed setup observation barrier"); }
    }
    internal void AfterService(int result, Recovered_SetupStatePair outputs)
    {
        ServiceReturns++; ActualReturn = result; ActualOutputs = outputs;
        if (PauseAfterService) { AfterReached.Set(); if (!ContinueAfter.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW fixed setup observation barrier"); }
    }
    internal void Inject(NewCandidateSetupFault point) { if (Fault == point) throw new NewCandidateSetupInjectedException(point); }
}
internal sealed class NewCandidateSetupInjectedException(NewCandidateSetupFault point) : Exception("NEW candidate setup failure at " + point) { }
