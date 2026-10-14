using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;

internal static class Program
{
    private static int _checks;
    private static async Task Main()
    {
        await SplitAndCoalesced();
        await Boundaries();
        await TruncatedFrames();
        await ReconnectIsolation();
        await QueueBound();
        Console.WriteLine($"PASS PacketFraming: {_checks} checks; real loopback TCP, no GS execution");
    }
    private static void Check(bool value, string label)
    { if (!value) throw new InvalidOperationException(label); _checks++; }
    private static async Task Until(Func<bool> condition, string label)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        while (!condition())
        { try { await Task.Delay(1, deadline.Token); } catch (OperationCanceledException) { throw new TimeoutException(label); } }
    }
    private static byte[] Payload(int length) => Enumerable.Range(0, length).Select(i => unchecked((byte)(i * 37))).ToArray();
    private static void Same(Packet? packet, ushort opcode, byte[] payload, string label) =>
        Check(packet is not null && packet.Opcode == opcode && packet.Payload.SequenceEqual(payload), label);

    private static async Task SplitAndCoalesced()
    {
        // TCP may merge writes. Observing bytes actually read is what proves each
        // incomplete prefix has reached ReadAsync while the next write is withheld.
        byte[] payload = Payload(19), frame = FrameCodec.Encode(0x1234, payload);
        for (int split = 1; split < frame.Length; split++)
        {
            using var wire = await Wire.Create();
            using var observed = new ObservedStream(wire.Reader.GetStream());
            var pending = FrameCodec.ReadAsync(observed, wire.Deadline.Token);
            await wire.Writer.GetStream().WriteAsync(frame.AsMemory(0, split), wire.Deadline.Token);
            await Until(() => observed.BytesRead == split, $"prefix consumed at {split}");
            Check(!pending.IsCompleted, $"incomplete prefix must wait at {split}");
            await wire.Writer.GetStream().WriteAsync(frame.AsMemory(split), wire.Deadline.Token);
            Same(await pending, 0x1234, payload, $"split {split}");
        }
        using var combined = await Wire.Create();
        var packets = new[] { new Packet(0, []), new Packet(65535, Payload(7)), new Packet(47, Payload(512)) };
        byte[] batch = packets.SelectMany(p => FrameCodec.Encode(p.Opcode, p.Payload)).ToArray();
        await combined.Writer.GetStream().WriteAsync(batch, combined.Deadline.Token);
        combined.Writer.Client.Shutdown(SocketShutdown.Send);
        foreach (var expected in packets)
            Same(await FrameCodec.ReadAsync(combined.Reader.GetStream(), combined.Deadline.Token), expected.Opcode, expected.Payload, "coalesced order and exact boundary");
        Check(await FrameCodec.ReadAsync(combined.Reader.GetStream(), combined.Deadline.Token) is null, "clean EOF after combined frames");
    }
    private static async Task Boundaries()
    {
        foreach (int size in new[] { 0, FrameCodec.MaxPayload })
        {
            using var wire = await Wire.Create();
            byte[] payload = Payload(size), encoded = FrameCodec.Encode(65535, payload);
            Check(BinaryPrimitives.ReadUInt16LittleEndian(encoded) == size + 4, "inclusive u16 frame size");
            var read = FrameCodec.ReadAsync(wire.Reader.GetStream(), wire.Deadline.Token);
            await wire.Writer.GetStream().WriteAsync(encoded, wire.Deadline.Token);
            Same(await read, 65535, payload, "minimum/maximum frame roundtrip");
        }
        try { _ = FrameCodec.Encode(1, new byte[FrameCodec.MaxPayload + 1]); throw new Exception("oversize accepted"); }
        catch (InvalidDataException) { Check(true, "oversize rejected before framing"); }
        for (ushort size = 0; size < 4; size++)
        {
            using var wire = await Wire.Create();
            byte[] malformed = [unchecked((byte)size), 0, 0x34, 0x12];
            await wire.Writer.GetStream().WriteAsync(malformed, wire.Deadline.Token);
            try { _ = await FrameCodec.ReadAsync(wire.Reader.GetStream(), wire.Deadline.Token); throw new Exception("undersize accepted"); }
            catch (InvalidDataException) { Check(true, $"invalid length {size}"); }
        }
    }
    private static async Task TruncatedFrames()
    {
        byte[] frame = FrameCodec.Encode(0x1234, Payload(9));
        for (int cut = 0; cut < frame.Length; cut++)
        {
            using var wire = await Wire.Create();
            await wire.Writer.GetStream().WriteAsync(frame.AsMemory(0, cut), wire.Deadline.Token);
            wire.Writer.Client.Shutdown(SocketShutdown.Send);
            if (cut == 0) Check(await FrameCodec.ReadAsync(wire.Reader.GetStream(), wire.Deadline.Token) is null, "empty stream is clean EOF");
            else
            {
                try { _ = await FrameCodec.ReadAsync(wire.Reader.GetStream(), wire.Deadline.Token); throw new Exception($"truncated frame accepted at {cut}"); }
                catch (EndOfStreamException) { Check(true, $"EOF after byte {cut} is truncation, never packet"); }
            }
        }
    }
    private static async Task ReconnectIsolation()
    {
        using var connection = new GameConnection();
        using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        byte[] frame = FrameCodec.Encode(99, Payload(11));
        // Both partial header and partial body, with local reconnect and remote EOF.
        foreach (int cut in new[] { 1, 2, 3, 4, frame.Length - 1 })
        foreach (bool remoteEof in new[] { false, true })
        {
            Check(await connection.ConnectAsync("127.0.0.1", port), "old connect");
            using var old = await listener.AcceptTcpClientAsync();
            await old.GetStream().WriteAsync(FrameCodec.Encode(98, [42]));
            await Until(() => connection.Incoming.Count == 1, "old complete frame queued");
            await old.GetStream().WriteAsync(frame.AsMemory(0, cut));
            if (remoteEof)
            {
                old.Client.Shutdown(SocketShutdown.Send);
                await Until(() => !connection.Connected, "truncated remote EOF closes connection");
                Check(connection.CloseReason == "receive_io_error", "truncated EOF classification");
            }
            Check(await connection.ConnectAsync("127.0.0.1", port), "new connect");
            using var fresh = await listener.AcceptTcpClientAsync();
            Check(connection.Incoming.IsEmpty, "old complete queue cleared by reconnect");
            byte[] expected = Payload(23);
            await fresh.GetStream().WriteAsync(FrameCodec.Encode(100, expected));
            await Until(() => !connection.Incoming.IsEmpty, "new packet arrives");
            Check(connection.Incoming.TryDequeue(out var received), "new dequeue");
            Same(received, 100, expected, "old partial prefix never contaminates new frame");
            Check(connection.Incoming.IsEmpty && connection.Connected && connection.CloseReason == "connected", "no ghost packet or stale close");
            connection.Disconnect(false);
        }
    }
    private static async Task QueueBound()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
        using var connection = new GameConnection();
        Check(await connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "queue connect");
        using var peer = await listener.AcceptTcpClientAsync();
        byte[] batch = Enumerable.Range(0, 513).SelectMany(i => FrameCodec.Encode((ushort)i, [])).ToArray();
        await peer.GetStream().WriteAsync(batch);
        await Until(() => connection.CloseReason == "receive_queue_full" && !connection.Connected, "queue bound closes connection");
        Check(connection.Incoming.Count == 512 && connection.ReceiveQueuePeak == 512, "coalesced flood cannot exceed bounded queue");
        for (ushort i = 0; i < 512; i++)
        { Check(connection.Incoming.TryDequeue(out var packet) && packet.Opcode == i, "accepted packets preserve FIFO"); }
    }
    private sealed class Wire : IDisposable
    {
        public TcpClient Reader { get; } = new() { NoDelay = true };
        public TcpClient Writer { get; private set; } = null!;
        public CancellationTokenSource Deadline { get; } = new(TimeSpan.FromSeconds(5));
        public static async Task<Wire> Create()
        {
            var wire = new Wire();
            using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
            await wire.Reader.ConnectAsync(IPAddress.Loopback, ((IPEndPoint)listener.LocalEndpoint).Port, wire.Deadline.Token);
            wire.Writer = await listener.AcceptTcpClientAsync(wire.Deadline.Token); wire.Writer.NoDelay = true;
            return wire;
        }
        public void Dispose() { Reader.Dispose(); Writer.Dispose(); Deadline.Dispose(); }
    }
    private sealed class ObservedStream(Stream inner) : Stream
    {
        private int _bytesRead;
        public int BytesRead => Volatile.Read(ref _bytesRead);
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        { int n = await inner.ReadAsync(buffer, cancellationToken); Interlocked.Add(ref _bytesRead, n); return n; }
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override void Flush() => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
