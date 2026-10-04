using System.Runtime.InteropServices;

namespace Jianxia2.Server.GS;

// NEW ABI adapter around source0x4a7188 and direction1 of0x4a7244.
// No original executable/library is loaded. Native inputs are our own descriptor
// and a synchronously pinned44-byte span owned by our reconstructed producer.
internal static class NewLinuxSend44
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct PollFd { internal int Descriptor; internal short Events; internal short Returned; }

    [DllImport("libc.so.6", EntryPoint = "poll", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern int Poll(ref PollFd descriptors, nuint count, int timeoutMilliseconds);
    [DllImport("libc.so.6", EntryPoint = "send", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern unsafe nint Send(int descriptor, byte* bytes, nuint length, int flags);

    internal static unsafe int Run(int descriptor, ReadOnlySpan<byte> bytes, NewSendTrace? trace,
        NewSendScript? model, byte[]? expectedBacking = null)
    {
        if (descriptor < 0 || bytes.Length != 44) throw new ArgumentOutOfRangeException(nameof(bytes));
        int offset = 0;
        fixed (byte* start = bytes)
        {
            if (expectedBacking is not null)
            {
                fixed (byte* expected = expectedBacking)
                {
                    if (expectedBacking.Length != 50 || start != expected + 6) throw new InvalidOperationException("Send must pin the actual KG_Buffer backing, not a copied envelope.");
                    if (trace is not null) trace.ActualBackingIdentityProved = true;
                }
            }
            while (offset < bytes.Length)
            {
                var descriptorSet = new PollFd { Descriptor = descriptor, Events = 4, Returned = 0 };
                int pollResult, error;
                if (model is null)
                {
                    pollResult = Poll(ref descriptorSet, 1, 1);
                    error = pollResult < 0 ? Marshal.GetLastPInvokeError() : 0;
                }
                else { var step = model.Take(NewSyscallKind.Poll, offset, bytes.Length - offset); pollResult = checked((int)step.Result); error = step.Error; descriptorSet.Returned = step.Returned; }
                trace?.Record(new(NewSyscallKind.Poll, offset, bytes.Length - offset, pollResult, error, descriptorSet.Returned));
                if (pollResult == 0) return 0;
                if (pollResult < 0) { if (error == 4) continue; return -1; }
                // Source deliberately does not inspect revents after a positive poll.
                nint sent;
                if (model is null)
                {
                    sent = Send(descriptor, start + offset, (nuint)(bytes.Length - offset), 0);
                    error = sent < 0 ? Marshal.GetLastPInvokeError() : 0;
                }
                else { var step = model.Take(NewSyscallKind.Send, offset, bytes.Length - offset); sent = step.Result; error = step.Error; }
                trace?.Record(new(NewSyscallKind.Send, offset, bytes.Length - offset, sent, error, 0));
                if (sent == 0) return -1;
                if (sent < 0) { if (error == 4) continue; return -1; }
                if (sent > bytes.Length - offset) throw new InvalidOperationException("Impossible send progress outside requested bytes.");
                offset += checked((int)sent);
            }
        }
        return 1;
    }
}

internal enum NewSyscallKind { Poll, Send }
internal readonly record struct NewSyscallObservation(NewSyscallKind Kind, int Offset, int Remaining, nint Result, int Error, short Returned);
internal sealed class NewSendTrace
{
    internal readonly NewSyscallObservation[] Steps = new NewSyscallObservation[128];
    internal int Count;
    internal bool Overflow;
    internal bool ActualBackingIdentityProved;
    internal void Record(NewSyscallObservation step) { if (Count == Steps.Length) { Overflow = true; return; } Steps[Count++] = step; }
}
// NEW friend-only deterministic model responses. No public entry accepts them;
// modeled success is never presented as a syscall observation or live setup.
internal sealed class NewSendScript(params NewSyscallObservation[] steps)
{
    private int next;
    internal int Consumed => next;
    internal NewSyscallObservation Take(NewSyscallKind kind, int offset, int remaining)
    {
        if (next >= steps.Length) throw new InvalidOperationException("NEW syscall model exhausted.");
        var step = steps[next++];
        if (step.Kind != kind || step.Offset != offset || step.Remaining != remaining) throw new InvalidOperationException("NEW model diverged from exact poll/send order or partial offset.");
        return step;
    }
}
