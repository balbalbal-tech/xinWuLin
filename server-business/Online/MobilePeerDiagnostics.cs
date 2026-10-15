namespace Jianxia2.BusinessHost;

internal enum MobileCloseReason
{
    PeerClosed, EndOfStream, ServiceStop, ReadTimeout, TransportFailure,
    ProtocolInvalid, ScopeExpired, InputRejected, RateLimited, OutboundCapacity,
    TicketExpired, WriterStopped, InternalException
}
internal enum MobilePeerPhase { Connected, Authenticated, Loading, Ready }

/// <summary>NEW bounded console diagnostics only. No payload, identity secret or exception message.</summary>
internal sealed class MobilePeerDiagnostics
{
    private sealed record Failure(MobileCloseReason Reason, MobilePeerPhase Phase, string ExceptionType);
    private Failure? _failure;
    private int _reported, _admissions;
    private static string ExceptionType(Exception? error) => error switch
    {
        null => "none",
        System.Net.Sockets.SocketException => "SocketException",
        InvalidDataException => "InvalidDataException",
        IOException => "IOException",
        OperationCanceledException => "OperationCanceledException",
        ObjectDisposedException => "ObjectDisposedException",
        ArgumentException => "ArgumentException",
        InvalidOperationException => "InvalidOperationException",
        _ => "Exception"
    };
    internal void Record(MobileCloseReason reason, MobilePeerPhase phase, Exception? error = null)
        => Interlocked.CompareExchange(ref _failure, new(reason, phase, ExceptionType(error)), null);

    internal void ReportClose(long peer, MobilePeerPhase phase, TextWriter output)
    {
        if (Interlocked.Exchange(ref _reported, 1) != 0) return;
        var failure = Volatile.Read(ref _failure) ?? new(MobileCloseReason.PeerClosed, phase, "none");
        Write(output, $"[peer-close] peer={peer} phase={failure.Phase} reason={failure.Reason} exception={failure.ExceptionType}");
    }
    internal void ReportAdmission(long peer, MobilePeerPhase phase, Exception error, TextWriter output)
    {
        if (Interlocked.Increment(ref _admissions) > 3) return;
        Write(output, $"[peer-admission] peer={peer} phase={phase} reason=AdmissionRejected exception={ExceptionType(error)}");
    }
    private static void Write(TextWriter output, string value)
    {
        try { output.WriteLine(value); }
        catch (IOException) { } // Console failure must not change existing disconnect/cleanup policy.
        catch (ObjectDisposedException) { }
    }
}
