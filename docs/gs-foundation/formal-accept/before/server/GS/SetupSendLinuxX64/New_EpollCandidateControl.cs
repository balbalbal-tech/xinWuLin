using System.Runtime.InteropServices;

namespace Jianxia2.Server.GS;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct NewNativeEpollEvent { internal uint Events; internal ulong Key; }
internal readonly record struct NewEpollControlResult(int Result, int CapturedError);
internal static class NewNativeEpollControl
{
    [DllImport("libc.so.6", EntryPoint = "epoll_ctl", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int Control(int epoll, int operation, int descriptor, ref NewNativeEpollEvent item);
    internal static void ValidateAbi()
    {
        if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || !BitConverter.IsLittleEndian ||
            Marshal.SizeOf<NewNativeEpollEvent>() != 12 || Marshal.OffsetOf<NewNativeEpollEvent>(nameof(NewNativeEpollEvent.Key)).ToInt32() != 4)
            throw new PlatformNotSupportedException("NEW epoll profile requires packed12 Linux x64 event data at offset4.");
    }
    internal static NewEpollControlResult Add(int epoll, int descriptor, long key)
    {
        var item = new NewNativeEpollEvent { Events = 0x80000001, Key = checked((ulong)key) };
        int result = Control(epoll, 1, descriptor, ref item);
        int error = Marshal.GetLastPInvokeError();
        return new(result, error);
    }
    internal static NewEpollControlResult Delete(int epoll, int descriptor)
    {
        NewNativeEpollEvent unused = default;
        int result = Control(epoll, 2, descriptor, ref unused);
        int error = Marshal.GetLastPInvokeError();
        return new(result, error);
    }
}

public sealed partial class NewLinuxAcceptedCandidate
{
    private NewEpollRegistration? newEpollRegistration;
    internal sealed partial class NewAsyncCandidateAccess
    {
        internal bool NewEpollBindingIsLive(NewEpollRegistration record)
        {
            RequireActive();
            return !candidate.closed && !candidate.handle.IsClosed && ReferenceEquals(candidate.newEpollRegistration, record) &&
                (candidate.newAsyncBodyIdentity is null || ReferenceEquals(candidate.newAsyncBodyIdentity, record.Body));
        }
        internal void NewBindEpollRecord(NewEpollRegistration record)
        {
            RequireActive(); ObjectDisposedException.ThrowIf(candidate.closed, candidate);
            if (!ReferenceEquals(record.Candidate, candidate) || candidate.newEpollRegistration is not null)
                throw new InvalidOperationException("Candidate already has a registration or the actual binding differs.");
            candidate.newEpollRegistration = record;
        }
        internal void NewAddEpollRecord(NewEpollRegistration record)
        {
            RequireActive(); ObjectDisposedException.ThrowIf(candidate.closed, candidate);
            if (!ReferenceEquals(record.Candidate, candidate) || !ReferenceEquals(candidate.newEpollRegistration, record) || record.State != NewEpollRegistrationState.Prepared)
                throw new InvalidOperationException("Native ADD requires this candidate's actual prepared record.");
            bool epollHeld = false, candidateHeld = false;
            try
            {
                record.Registry.EpollOwner.DangerousAddRef(ref epollHeld);
                candidate.handle.DangerousAddRef(ref candidateHeld);
                int epollFd = checked((int)record.Registry.EpollOwner.DangerousGetHandle());
                int candidateFd = checked((int)candidate.handle.DangerousGetHandle());
                record.AddCallStarted = true;
                var actual = NewNativeEpollControl.Add(epollFd, candidateFd, record.Key);
                record.AddResult = actual.Result; record.AddError = actual.Result == -1 ? actual.CapturedError : 0;
                record.AddReturned = true;
                record.State = actual.Result == 0 ? NewEpollRegistrationState.AddedUnpublished : NewEpollRegistrationState.Prepared;
            }
            finally
            {
                if (candidateHeld) candidate.handle.DangerousRelease();
                if (epollHeld) record.Registry.EpollOwner.DangerousRelease();
            }
        }
    }
    internal void NewDeleteEpollRecord(NewEpollRegistration record)
    {
        lock (gate)
        {
            if (!ReferenceEquals(record.Candidate, this) || !ReferenceEquals(newEpollRegistration, record))
                throw new InvalidOperationException("DEL requires the actual original candidate association.");
            // No retry against an integer from a retired SafeHandle or source scalar.
            if (closed || handle.IsClosed) { record.Retirement = NewEpollRetirementReason.CandidateRetired; return; }
            if (record.Registry.EpollOwner.IsClosed || record.Registry.EpollOwner.IsInvalid)
            { record.Retirement = NewEpollRetirementReason.EpollRetired; return; }
            bool epollHeld = false, candidateHeld = false;
            try
            {
                record.Registry.EpollOwner.DangerousAddRef(ref epollHeld);
                handle.DangerousAddRef(ref candidateHeld);
                int epollFd = checked((int)record.Registry.EpollOwner.DangerousGetHandle());
                int candidateFd = checked((int)handle.DangerousGetHandle());
                record.DeleteCallStarted = true;
                var actual = NewNativeEpollControl.Delete(epollFd, candidateFd);
                record.DeleteResult = actual.Result; record.DeleteError = actual.Result == -1 ? actual.CapturedError : 0;
                record.DeleteReturned = true;
                record.State = actual.Result == 0 ? NewEpollRegistrationState.RetiredRemoved : NewEpollRegistrationState.RetiredUncertain;
                record.Retirement = actual.Result == 0 ? NewEpollRetirementReason.DeleteReturnedZero : NewEpollRetirementReason.DeleteFailed;
            }
            finally
            {
                if (candidateHeld) handle.DangerousRelease();
                if (epollHeld) record.Registry.EpollOwner.DangerousRelease();
            }
        }
    }
    internal void NewForgetEpollRecord(NewEpollRegistration record, bool uncertain)
    {
        lock (gate)
        {
            // An uncertain prior registration prevents re-registering the same
            // candidate with a new key; its record no longer owns this candidate.
            if (!uncertain && ReferenceEquals(newEpollRegistration, record)) newEpollRegistration = null;
        }
    }
}
