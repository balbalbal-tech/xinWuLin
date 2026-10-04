using System.Net;
using System.Net.Sockets;

namespace Jianxia2.Server.GS;

public enum Recovered_RawIngressAcceptStatus { LocallyOwned, PoolFull, DuplicateStream, InvalidLoopbackStream, OwnerDisposed }
public enum Recovered_RawIngressIoStatus
{
    BytesBuffered, UnverifiedEnvelopesAvailable, Backpressure, ReadAlreadyInProgress,
    InvalidLease, CrossStreamLease, EndOfStreamClosed, MalformedClosed, CancelledClosed,
    TransportErrorClosed, LocallyClosed
}
public readonly record struct Recovered_RawIngressIoResult(Recovered_RawIngressIoStatus Status,
    int BytesReceived = 0, int PendingUnverifiedEnvelopes = 0, int DiscardedBufferedBytes = 0,
    Recovered_EnvelopeFault Fault = Recovered_EnvelopeFault.None);

/// <summary>NEW opaque local capability. Not a GS ticket, account or authenticated session.</summary>
public sealed class Recovered_RawIngressLease
{
    internal Recovered_LinkHandle Handle { get; }
    internal Recovered_RawIngressLease(Recovered_LinkHandle handle) => Handle = handle;
}

/// <summary>A detached origin plus a copied UNVERIFIED envelope. Never dispatchable.</summary>
public sealed record Recovered_OriginatedRawEnvelope(Recovered_LinkHandle LocalOrigin,
    Recovered_UnverifiedRawEnvelope UnverifiedEnvelope)
{
    public bool AuthenticationEstablished => false;
    public bool NativeDisconnectCompleted => false;
    public bool ServerReady => false;
}

/// <summary>
/// NEW loopback-only composition of unchanged recovered local pool and raw parser.
/// Owns managed accepted streams, local leases and buffers. Not the full native accept,
/// Recv, session router or native disconnect. No handshake or application code is called.
/// </summary>
public sealed class Recovered_RawIngressOwner : IDisposable
{
    private readonly object _gate = new();
    private readonly Recovered_LinkPool _pool = new();
    private readonly Dictionary<Recovered_RawIngressLease, Connection> _connections = new(ReferenceEqualityComparer.Instance);
    private bool _disposed;
    private sealed class Connection
    {
        internal readonly Socket Stream;
        internal readonly Recovered_EnvelopeBuffer Parser;
        internal readonly Queue<Recovered_OriginatedRawEnvelope> Queue;
        internal readonly byte[] ReceiveScratch;
        internal int QueuedBytes;
        internal bool Reading;
        internal Connection(Socket stream, Recovered_LoopbackIngressProfile profile)
        {
            Stream = stream;
            Parser = new(profile.EnvelopeCapacity, new(4, true));
            Queue = new(profile.QueuedEnvelopeLimit);
            ReceiveScratch = new byte[profile.EnvelopeCapacity];
        }
    }

    public Recovered_LoopbackIngressProfile Profile { get; }
    public int ActiveConnectionCount { get { lock (_gate) return _pool.UsedCount; } }
    public bool AuthenticationEstablished => false;
    public bool NativeDisconnectCompleted => false;
    public bool ServerReady => false;

    public Recovered_RawIngressOwner(Recovered_LoopbackIngressProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        Profile = profile;
        if (_pool.Recovered_Init(profile.ConnectionLimit) != Recovered_LinkResult.Success)
            throw new InvalidOperationException("Validated NEW profile was refused by the local pool.");
    }

    /// <summary>
    /// Takes ownership of a supplied connected TCP loopback socket on entry, including
    /// refusal/exception. Duplicate registration never closes the already owned socket.
    /// The caller must supply a socket obtained by its own accept operation; endpoint
    /// checks do not distinguish a connected client-side socket from an accepted one.
    /// </summary>
    public Recovered_RawIngressAcceptStatus Recovered_TakeAcceptedLoopbackStream(Socket stream,
        uint observedLogicalFrame, out Recovered_RawIngressLease? lease)
    {
        ArgumentNullException.ThrowIfNull(stream);
        lease = null;
        lock (_gate)
        {
            foreach (var current in _connections.Values)
                if (ReferenceEquals(current.Stream, stream)) return Recovered_RawIngressAcceptStatus.DuplicateStream;
            if (_disposed) { stream.Dispose(); return Recovered_RawIngressAcceptStatus.OwnerDisposed; }
            if (!IsLoopbackTcp(stream)) { stream.Dispose(); return Recovered_RawIngressAcceptStatus.InvalidLoopbackStream; }
            if (_pool.UsedCount == Profile.ConnectionLimit) { stream.Dispose(); return Recovered_RawIngressAcceptStatus.PoolFull; }
            Connection? connection = null;
            Recovered_LinkHandle handle = default;
            bool reserved = false;
            try
            {
                // NEW allocation-before-publication. Native accept/setup allocation order differs.
                connection = new(stream, Profile);
                var status = _pool.Recovered_OnConnected(stream, observedLogicalFrame, out handle);
                if (status != Recovered_LinkResult.Success)
                    throw new InvalidOperationException("Private pool registration failed: " + status);
                reserved = true;
                var result = new Recovered_RawIngressLease(handle);
                _connections.Add(result, connection);
                lease = result;
                return Recovered_RawIngressAcceptStatus.LocallyOwned;
            }
            catch
            {
                if (reserved) _pool.Recovered_ReleaseSlot(handle, out _);
                connection?.Parser.Recovered_Reset();
                if (connection is not null) Array.Clear(connection.ReceiveScratch);
                stream.Dispose();
                throw;
            }
        }
    }

    private static bool IsLoopbackTcp(Socket stream)
    {
        try
        {
            return stream.SocketType == SocketType.Stream && stream.ProtocolType == ProtocolType.Tcp && stream.Connected &&
                stream.LocalEndPoint is IPEndPoint local && IPAddress.IsLoopback(local.Address) &&
                stream.RemoteEndPoint is IPEndPoint remote && IPAddress.IsLoopback(remote.Address);
        }
        catch (ObjectDisposedException) { return false; }
        catch (SocketException) { return false; }
    }

    private Recovered_RawIngressIoStatus? Validate(Recovered_RawIngressLease? lease, Socket expectedStream, out Connection? connection)
    {
        connection = null;
        if (_disposed || lease is null || !_connections.TryGetValue(lease, out var found) ||
            _pool.Recovered_Read(lease.Handle, out _) != Recovered_LinkResult.Success)
            return Recovered_RawIngressIoStatus.InvalidLease;
        if (!ReferenceEquals(found.Stream, expectedStream)) return Recovered_RawIngressIoStatus.CrossStreamLease;
        connection = found;
        return null;
    }

    /// <summary>Actual managed ReceiveAsync, bounded by parser free space. No byte is read before NEW owner/stream/generation validation.</summary>
    public async ValueTask<Recovered_RawIngressIoResult> Recovered_ReceiveAsync(Recovered_RawIngressLease? lease,
        Socket expectedStream, CancellationToken cancellationToken = default)
    {
        Connection connection;
        int receiveLimit;
        lock (_gate)
        {
            var invalid = Validate(lease, expectedStream, out var found);
            if (invalid is not null) return new(invalid.Value);
            connection = found!;
            if (connection.Reading) return new(Recovered_RawIngressIoStatus.ReadAlreadyInProgress);
            if (cancellationToken.IsCancellationRequested)
                return CloseWithResult(lease!, connection, Recovered_RawIngressIoStatus.CancelledClosed);
            // NEW conservative backpressure: caller must drain existing observations before another socket read.
            if (connection.Queue.Count != 0) return new(Recovered_RawIngressIoStatus.Backpressure, PendingUnverifiedEnvelopes: connection.Queue.Count);
            Recovered_RawIngressIoResult? drained;
            try { drained = Drain(lease!, connection, 0); }
            catch { Close(lease!, connection); throw; }
            if (drained is not null) return drained.Value;
            receiveLimit = connection.Parser.FreeCapacity;
            if (receiveLimit <= 0) throw new InvalidOperationException("Unfaulted parser made no progress at capacity.");
            connection.Reading = true;
        }

        int received = 0;
        Recovered_RawIngressIoStatus? failure = null;
        try { received = await expectedStream.ReceiveAsync(connection.ReceiveScratch.AsMemory(0, receiveLimit), SocketFlags.None, cancellationToken).ConfigureAwait(false); }
        catch (OperationCanceledException) { failure = Recovered_RawIngressIoStatus.CancelledClosed; }
        catch (SocketException) { failure = Recovered_RawIngressIoStatus.TransportErrorClosed; }
        catch (ObjectDisposedException) { failure = Recovered_RawIngressIoStatus.LocallyClosed; }
        lock (_gate)
        {
            connection.Reading = false;
            if (Validate(lease, expectedStream, out var current) is not null || !ReferenceEquals(current, connection))
            {
                Array.Clear(connection.ReceiveScratch);
                return new(Recovered_RawIngressIoStatus.LocallyClosed);
            }
            if (failure is not null) return CloseWithResult(lease!, connection, failure.Value);
            if (received == 0) return CloseWithResult(lease!, connection, Recovered_RawIngressIoStatus.EndOfStreamClosed);
            try
            {
                int copied = connection.Parser.Recovered_Append(connection.ReceiveScratch.AsSpan(0, received));
                Array.Clear(connection.ReceiveScratch);
                if (copied != received) throw new InvalidOperationException("Bounded receive exceeded parser free space.");
                return Drain(lease!, connection, received) ?? new(Recovered_RawIngressIoStatus.BytesBuffered, received);
            }
            catch { Close(lease!, connection); throw; }
        }
    }

    // Always called under owner lock. Queue count and bytes are bounded; no unbounded background reader exists.
    private Recovered_RawIngressIoResult? Drain(Recovered_RawIngressLease lease, Connection connection, int received)
    {
        while (connection.Queue.Count < Profile.QueuedEnvelopeLimit)
        {
            var status = connection.Parser.Recovered_Read(out var envelope);
            if (status == Recovered_EnvelopeReadStatus.InvalidLength)
                return CloseWithResult(lease, connection, Recovered_RawIngressIoStatus.MalformedClosed, received, connection.Parser.Fault);
            if (status == Recovered_EnvelopeReadStatus.NeedMoreBytes) break;
            var observation = new Recovered_OriginatedRawEnvelope(lease.Handle, envelope!);
            connection.Queue.Enqueue(observation);
            connection.QueuedBytes = checked(connection.QueuedBytes + envelope!.TotalLength);
            if (connection.QueuedBytes > Profile.MaximumQueuedBytesPerConnection)
                throw new InvalidOperationException("Queue exceeded the derived NEW byte budget.");
        }
        return connection.Queue.Count == 0 ? null : new(Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable, received, connection.Queue.Count);
    }

    public Recovered_RawIngressIoStatus Recovered_TryDequeue(Recovered_RawIngressLease? lease, Socket expectedStream,
        out Recovered_OriginatedRawEnvelope? observation)
    {
        lock (_gate)
        {
            observation = null;
            var invalid = Validate(lease, expectedStream, out var found);
            if (invalid is not null) return invalid.Value;
            var connection = found!;
            if (!connection.Queue.TryDequeue(out observation)) return Recovered_RawIngressIoStatus.BytesBuffered;
            connection.QueuedBytes -= observation.UnverifiedEnvelope.TotalLength;
            return Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable;
        }
    }

    public bool Recovered_TryInspect(Recovered_RawIngressLease? lease, Socket expectedStream,
        out Recovered_LinkSnapshot snapshot, out int bufferedBytes, out int queuedCount, out int queuedBytes)
    {
        lock (_gate)
        {
            snapshot = default; bufferedBytes = queuedCount = queuedBytes = 0;
            if (Validate(lease, expectedStream, out var found) is not null) return false;
            _pool.Recovered_Read(lease!.Handle, out snapshot);
            bufferedBytes = found!.Parser.BufferedByteCount; queuedCount = found.Queue.Count; queuedBytes = found.QueuedBytes;
            return true;
        }
    }

    public Recovered_RawIngressIoStatus Recovered_CloseLocal(Recovered_RawIngressLease? lease, Socket expectedStream)
    {
        lock (_gate)
        {
            var invalid = Validate(lease, expectedStream, out var found);
            if (invalid is not null) return invalid.Value;
            Close(lease!, found!);
            return Recovered_RawIngressIoStatus.LocallyClosed;
        }
    }
    private Recovered_RawIngressIoResult CloseWithResult(Recovered_RawIngressLease lease, Connection connection,
        Recovered_RawIngressIoStatus status, int received = 0, Recovered_EnvelopeFault fault = Recovered_EnvelopeFault.None)
    {
        int dropped = connection.Parser.BufferedByteCount;
        Close(lease, connection);
        return new(status, received, DiscardedBufferedBytes: dropped, Fault: fault);
    }
    private void Close(Recovered_RawIngressLease lease, Connection connection)
    {
        _connections.Remove(lease);
        _pool.Recovered_ReleaseSlot(lease.Handle, out _); // Local bookkeeping only, never native49c00e.
        connection.Parser.Recovered_Reset();
        connection.Queue.Clear(); connection.QueuedBytes = 0;
        // An in-flight OS read owns scratch until it returns; do not clear that memory concurrently.
        if (!connection.Reading) Array.Clear(connection.ReceiveScratch);
        connection.Stream.Dispose();
    }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            while (_connections.Count != 0)
            {
                using var entries = _connections.GetEnumerator();
                if (!entries.MoveNext()) throw new InvalidOperationException("Private owner map changed while locked.");
                var pair = entries.Current;
                Close(pair.Key, pair.Value);
            }
            _pool.Recovered_ClearLocal();
        }
    }
}
