using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using OriginalPlainFrameTests;

return await Suite.Run();

internal static class Suite
{
    private static int assertions;
    private static readonly List<string> passed = [];
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private static GoldenSet vectors = null!;
    private static readonly byte[] ShortBody = [0, 0xff, 0x80, 0x7f, 0, 0xaa, 0xbb, 0xcc, 1];
    private static readonly byte[] ShortFrame = Convert.FromHexString("0d00341200ff807f00aabbcc01");

    public static async Task<int> Run()
    {
        try
        {
            Check(BitConverter.IsLittleEndian, "This source equivalence claim is little-endian only");
            Check(RuntimeInformation.ProcessArchitecture == Architecture.X64, "Supported source-equivalence domain is x64");
            Check(OperatingSystem.IsWindows() || OperatingSystem.IsLinux(), "Supported source-equivalence domain is Windows/Linux");
            vectors = JsonSerializer.Deserialize<GoldenSet>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "source-golden.json")),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new Exception("Missing fixtures");
            await Group("F01_empty_body_opcode_golden", EmptyGoldens);
            await Group("F02_binary_body_source_golden", BinaryGoldens);
            await Group("F03_maximum_body_65531", MaximumBody);
            await Group("F04_oversized_encode_no_write", Oversized);
            await Group("F05_all_header_splits", HeaderSplits);
            await Group("F06_all_short_splits_and_large_body_boundaries", BodySplits);
            await Group("F07_maximum_frame_one_byte_short_reads", OneByteMaximum);
            await Group("F08_fixed_short_read_caps_mixed_sequence", FixedReadCaps);
            await Group("F09_coalesced_frames_no_overread", Coalesced);
            await Group("F10_partial_next_header_and_body_remainder", Remainders);
            await Group("F11_invalid_lengths_0_through_3", InvalidLengths);
            await Group("F12_clean_eof_returns_null", CleanEof);
            await Group("F13_partial_header_eof_throws", HeaderEof);
            await Group("F14_partial_body_eof_throws", BodyEof);
            await Group("F15_cancellation_aborts_read_session", Cancellation);
            await Group("F16_unread_source_only_unchanged", UnreadSource);
            await Group("F17_raw_and_buffer_unread_append", AppendedSources);
            await Group("F18_nested_frame_is_single_outer_payload", Nested);
            await Group("F19_nested_outer_length_limits", NestedLimits);
            await Group("F20_opcode65535_transparent_no_application_reassembly", Transparent65535);
            Check(passed.Count == 20, "All twenty planned ordinary-frame groups executed");
            Console.WriteLine(JsonSerializer.Serialize(new {
                passed = true, groups = passed.Count, assertions,
                platform = RuntimeInformation.OSDescription,
                architecture = RuntimeInformation.ProcessArchitecture.ToString(),
                littleEndian = BitConverter.IsLittleEndian,
                jsonCoverage = "Excluded; application JSON convenience paths are not called",
                shimUsed = false,
                covered = passed,
                scope = "Unmodified linked FrameCodec binary slice and source-derived vectors only",
                originalProgramExecuted = false, sockets = false, lz4 = false,
                applicationReassembly65535 = false, fullSharedAssembly = false
            }, new JsonSerializerOptions { WriteIndented = true }));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"FAIL after {passed.Count} groups / {assertions} assertions: {ex}");
            return 1;
        }
    }

    private static async Task Group(string name, Func<Task> test)
    {
        await test();
        passed.Add(name);
        Console.WriteLine($"PASS {name}");
    }
    private static void Check(bool condition, string message)
    {
        assertions++;
        if (!condition) throw new Exception(message);
    }
    private static void Equal(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> actual, string message)
        => Check(expected.SequenceEqual(actual), message);
    private static async Task<T> Throws<T>(Func<Task> action, string name) where T : Exception
    {
        try { await action(); }
        catch (T ex) { assertions++; return ex; }
        throw new Exception($"Expected {typeof(T).Name}: {name}");
    }
    private static async Task PacketEquals(Task<Packet?> task, ushort op, byte[] body, string name)
    {
        Packet? packet = await task.WaitAsync(Timeout);
        Check(packet is not null, name + ": packet missing");
        Check(packet!.Opcode == op, name + ": opcode");
        Equal(body, packet.Payload, name + ": payload");
    }
    private static byte[] Pattern(int count) => Enumerable.Range(0, count).Select(i => (byte)((i * 73 + 19) & 255)).ToArray();
    private static byte[] Join(params byte[][] parts) => parts.SelectMany(x => x).ToArray();
    private static Golden Vector(string name) => vectors.Vectors.Single(v => v.Name == name);
    private static byte[] GoldenBytes(string name) => Convert.FromHexString(Vector(name).FrameHex!);
    private static byte[] Unread(MemoryStream source) => source.ToArray().AsSpan((int)source.Position, (int)(source.Length - source.Position)).ToArray();
    private static MemoryStream Positioned(byte[] bytes, int position, int? writtenLength = null)
    {
        var stream = new MemoryStream(bytes, 0, writtenLength ?? bytes.Length, writable: false);
        stream.Position = position;
        return stream;
    }
    private static async Task ReadGolden(Golden vector)
    {
        byte[] body = Convert.FromHexString(vector.BodyHex!);
        byte[] expected = Convert.FromHexString(vector.FrameHex!);
        Equal(expected, FrameCodec.Encode(vector.Opcode, body), vector.Name + ": encode versus independent source golden");
        using var stream = new ControlledReadStream(expected, 2);
        await PacketEquals(FrameCodec.ReadAsync(stream), vector.Opcode, body, vector.Name);
        Check(stream.Consumed == expected.Length, vector.Name + ": exact consumption");
        Check(await FrameCodec.ReadAsync(stream) is null, vector.Name + ": clean EOF");
        using var written = new RecordingWriteStream();
        await FrameCodec.WriteAsync(written, vector.Opcode, body);
        Equal(expected, written.ToArray(), vector.Name + ": WriteAsync golden");
        Check(written.WriteCalls == 1, vector.Name + ": complete frame write");
    }
    private static async Task EmptyGoldens()
    {
        foreach (var vector in vectors.Vectors.Where(v => v.Name.StartsWith("empty_", StringComparison.Ordinal))) await ReadGolden(vector);
    }
    private static async Task BinaryGoldens()
    {
        foreach (var vector in vectors.Vectors.Where(v => v.Name.StartsWith("binary_", StringComparison.Ordinal))) await ReadGolden(vector);
    }
    private static async Task MaximumBody()
    {
        byte[] body = Pattern(65531);
        byte[] bytes = FrameCodec.Encode(ushort.MaxValue, body);
        Check(bytes.Length == 65535, "Maximum total includes four-byte header");
        Equal([255, 255, 255, 255], bytes.AsSpan(0, 4), "Maximum independent literal header");
        Check(Convert.ToHexString(SHA256.HashData(bytes)).Equals(Vector("max_pattern").FrameSha256, StringComparison.OrdinalIgnoreCase), "Maximum frame independent Python golden hash");
        using var input = new ControlledReadStream(bytes, 257);
        await PacketEquals(FrameCodec.ReadAsync(input), ushort.MaxValue, body, "Maximum binary payload");
    }
    private static async Task Oversized()
    {
        byte[] body = new byte[65532];
        await Throws<InvalidDataException>(() => { FrameCodec.Encode(1, body); return Task.CompletedTask; }, "Encode 65532");
        using var output = new RecordingWriteStream();
        await Throws<InvalidDataException>(() => FrameCodec.WriteAsync(output, 1, body), "WriteAsync 65532");
        Check(output.Length == 0 && output.WriteCalls == 0, "Oversized body rejected before Stream.WriteAsync");
    }
    private static async Task Split(byte[] frame, ushort op, byte[] body, int split)
    {
        using var stream = new ControlledReadStream(frame, availablePrefix: split);
        Task<Packet?> pending = FrameCodec.ReadAsync(stream);
        await stream.Blocked.WaitAsync(Timeout);
        Check(!pending.IsCompleted, $"No early packet at split {split}");
        Check(stream.Consumed == split, $"All available bytes consumed at split {split}");
        stream.ReleaseAll();
        await PacketEquals(pending, op, body, $"Split {split}");
        Check(stream.Consumed == frame.Length, $"Exact frame consumption at split {split}");
    }
    private static async Task HeaderSplits()
    {
        foreach (int split in new[] { 1, 2, 3 }) await Split(ShortFrame, 0x1234, ShortBody, split);
    }
    private static async Task BodySplits()
    {
        for (int split = 0; split < ShortFrame.Length; split++) await Split(ShortFrame, 0x1234, ShortBody, split);
        byte[] body = Pattern(65531), frame = FrameCodec.Encode(0x1234, body);
        foreach (int split in new[] { 4, 5, 6, 7, 255, 256, 257, 258, 1023, 1024, 4095, 4096, 32767, 32768, 65533, 65534 })
            await Split(frame, 0x1234, body, split);
    }
    private static async Task OneByteMaximum()
    {
        byte[] body = Pattern(65531), frame = FrameCodec.Encode(0x1234, body);
        using var stream = new ControlledReadStream(frame, 1);
        await PacketEquals(FrameCodec.ReadAsync(stream), 0x1234, body, "One byte reads maximum frame");
        Check(stream.ReadCalls == 65535 && stream.Consumed == 65535, "Exactly one successful read per wire byte");
    }
    private static (ushort op, byte[] body)[] Mixed() => [(0, []), (1, [0]), (0x1234, ShortBody), (65535, Pattern(65531)), (42, [255, 0, 1])];
    private static async Task MixedAtCap(int cap)
    {
        var packets = Mixed();
        byte[] all = Join(packets.Select(p => FrameCodec.Encode(p.op, p.body)).ToArray());
        using var stream = new ControlledReadStream(all, cap);
        int expectedConsumed = 0;
        foreach (var p in packets)
        {
            await PacketEquals(FrameCodec.ReadAsync(stream), p.op, p.body, $"Mixed cap {cap}");
            expectedConsumed += p.body.Length + 4;
            Check(stream.Consumed == expectedConsumed, "No read-ahead into next frame");
        }
        Check(await FrameCodec.ReadAsync(stream) is null, "Mixed sequence ends in clean EOF");
    }
    private static async Task FixedReadCaps()
    {
        foreach (int cap in new[] { 2, 3, 7, 257, 65536 }) await MixedAtCap(cap);
    }
    private static async Task Coalesced() => await MixedAtCap(int.MaxValue);
    private static async Task Remainders()
    {
        byte[] first = GoldenBytes("empty_1"), combined = Join(first, ShortFrame);
        foreach (int prefix in new[] { 1, 2, 3, 4, 5, 8, 12 })
        {
            using var stream = new ControlledReadStream(combined, availablePrefix: first.Length + prefix);
            await PacketEquals(FrameCodec.ReadAsync(stream), 1, [], "First coalesced frame preserved");
            Check(stream.Consumed == first.Length, "Partial next frame untouched by first read");
            Task<Packet?> second = FrameCodec.ReadAsync(stream);
            await stream.Blocked.WaitAsync(Timeout);
            Check(!second.IsCompleted, "Partial next frame not emitted");
            Check(stream.Consumed == first.Length + prefix, "Partial next bytes retained by pending read");
            stream.ReleaseAll();
            await PacketEquals(second, 0x1234, ShortBody, "Resumed partial next frame");
            Check(await FrameCodec.ReadAsync(stream) is null, "EOF after remainder completion");
        }
    }
    private static async Task InvalidLengths()
    {
        for (byte size = 0; size < 4; size++)
        {
            using var stream = new ControlledReadStream([size, 0, 0x34, 0x12, 0xaa], 1);
            var ex = await Throws<InvalidDataException>(async () => { await FrameCodec.ReadAsync(stream); }, "Invalid length " + size);
            Check(ex.Message == "invalid_frame_size", "Current engineering exception classification");
            Check(stream.Consumed == 4, "Invalid length rejected without consuming following byte");
        }
    }
    private static async Task CleanEof()
    {
        using var empty = new ControlledReadStream([]);
        Check(await FrameCodec.ReadAsync(empty) is null, "Empty stream returns null");
        Check(empty.Consumed == 0, "Empty stream consumes nothing");
        using var after = new ControlledReadStream(ShortFrame);
        await PacketEquals(FrameCodec.ReadAsync(after), 0x1234, ShortBody, "Frame before EOF");
        Check(await FrameCodec.ReadAsync(after) is null, "Boundary EOF returns null");
    }
    private static async Task HeaderEof()
    {
        foreach (int size in new[] { 1, 2, 3 })
        {
            using var stream = new ControlledReadStream(ShortFrame[..size], 1);
            await Throws<EndOfStreamException>(async () => { await FrameCodec.ReadAsync(stream); }, "Truncated header " + size);
            Check(stream.Consumed == size, "Partial header consumed before failure");
        }
    }
    private static async Task BodyEof()
    {
        for (int size = 4; size < ShortFrame.Length; size++)
        {
            using var stream = new ControlledReadStream(ShortFrame[..size], 2);
            await Throws<EndOfStreamException>(async () => { await FrameCodec.ReadAsync(stream); }, "Truncated body " + size);
            Check(stream.Consumed == size, "Partial body consumed before failure");
        }
    }
    private static async Task Cancellation()
    {
        foreach (int prefix in new[] { 0, 1, 2, 3, 4, 5, 12 })
        {
            using var cts = new CancellationTokenSource();
            var stream = new ControlledReadStream(ShortFrame, availablePrefix: prefix);
            try
            {
                Task<Packet?> pending = FrameCodec.ReadAsync(stream, cts.Token);
                await stream.Blocked.WaitAsync(Timeout);
                Check(!pending.IsCompleted && stream.Consumed == prefix, "Cancellation pending at expected boundary");
                cts.Cancel();
                var ex = await Throws<OperationCanceledException>(async () => { await pending.WaitAsync(Timeout); }, "Cancel pending read");
                Check(ex.CancellationToken == cts.Token, "Cancellation preserves token");
                Check(stream.Consumed == prefix, "Cancel does not invent unread data");
            }
            finally { stream.Dispose(); }
            Check(stream.Disposed, "Consumer discards canceled session; no same-stream resume promise");
        }
    }
    private static async Task UnreadSource()
    {
        byte[] bytes = [0xde, 0xad, 0xaa, 0xbb, 0xcc, 0xee];
        byte[] snapshot = bytes.ToArray();
        using var source = Positioned(bytes, 2, 5);
        byte[] encoded = FrameCodec.Encode(0x1234, Unread(source));
        Equal(GoldenBytes("unread_base"), encoded, "Only unread P encoded");
        Check(source.Position == 2 && source.Length == 5, "Source cursor and size unaffected");
        Equal(snapshot, bytes, "Source storage unaffected");
        using var stream = new ControlledReadStream(encoded);
        await PacketEquals(FrameCodec.ReadAsync(stream), 0x1234, [0xaa, 0xbb, 0xcc], "Unread body");
    }
    private static async Task AppendedSources()
    {
        using var primary = Positioned([0xde, 0xad, 0xaa, 0xbb, 0xcc, 0xee], 2, 5);
        byte[] raw = [0x99, 0xff, 0, 0x55, 0x88], rawCopy = raw.ToArray();
        byte[] fromRaw = FrameCodec.Encode(0x1234, Join(Unread(primary), raw.AsSpan(1, 3).ToArray()));
        Equal(GoldenBytes("append_raw_slice"), fromRaw, "Raw offset/count directly append to outer body");
        using var extra = Positioned([0x88, 0xff, 0, 0x55, 0xdd], 1, 4);
        byte[] extraCopy = extra.ToArray();
        byte[] fromBuffer = FrameCodec.Encode(0x1234, Join(Unread(primary), Unread(extra)));
        Equal(GoldenBytes("append_buffer_unread"), fromBuffer, "Buffer unread appended without extra header");
        Check(primary.Position == 2 && extra.Position == 1, "Assembly does not advance either source cursor");
        Equal(rawCopy, raw, "Raw append source untouched");
        Equal(extraCopy, extra.ToArray(), "Buffer append source untouched");
        using var stream = new ControlledReadStream(fromBuffer);
        await PacketEquals(FrameCodec.ReadAsync(stream), 0x1234, [0xaa, 0xbb, 0xcc, 0xff, 0, 0x55], "Appended body");
        Check(await FrameCodec.ReadAsync(stream) is null, "Append produces one frame");
    }
    private static async Task Nested()
    {
        using var primary = Positioned([0xde, 0xad, 0xaa, 0xbb, 0xcc, 0xee], 2, 5);
        using var inner = Positioned([9, 8, 0, 1, 255, 0xee], 2, 5);
        byte[] primaryCopy = primary.ToArray(), innerCopy = inner.ToArray();
        byte[] body = Join(Unread(primary), FrameCodec.Encode(0x5678, Unread(inner)));
        byte[] outer = FrameCodec.Encode(0x1234, body);
        Equal(GoldenBytes("nested_unread"), outer, "Independent source nested golden");
        Check(outer.Length == 8 + 3 + 3, "Nested total includes both headers");
        Check(primary.Position == 2 && inner.Position == 2, "Nested source cursors unchanged");
        Equal(primaryCopy, primary.ToArray(), "Nested primary storage unchanged");
        Equal(innerCopy, inner.ToArray(), "Nested inner storage unchanged");
        using var stream = new ControlledReadStream(outer, 1);
        await PacketEquals(FrameCodec.ReadAsync(stream), 0x1234, Convert.FromHexString("aabbcc070078560001ff"), "Nested bytes remain outer payload");
        Check(await FrameCodec.ReadAsync(stream) is null, "Nested frame is not emitted as second top-level packet");
    }
    private static async Task NestedLimits()
    {
        byte[] primary = [1, 2, 3], inner = Pattern(65524);
        byte[] body = Join(primary, FrameCodec.Encode(0x5678, inner));
        byte[] outer = FrameCodec.Encode(0x1234, body);
        Check(outer.Length == 65535 && body.Length == 65531, "P+I=65527 allowed");
        Check(Convert.ToHexString(SHA256.HashData(outer)).Equals(Vector("nested_max_pattern").FrameSha256, StringComparison.OrdinalIgnoreCase), "Nested maximum independent source hash");
        using var input = new ControlledReadStream(outer, 7);
        await PacketEquals(FrameCodec.ReadAsync(input), 0x1234, body, "Nested max roundtrip");
        byte[] oversizedBody = Join(primary, FrameCodec.Encode(0x5678, Pattern(65525)));
        using var output = new RecordingWriteStream();
        await Throws<InvalidDataException>(() => FrameCodec.WriteAsync(output, 0x1234, oversizedBody), "P+I=65528 rejects outer");
        Check(output.WriteCalls == 0 && output.Length == 0, "Nested oversize does not reach stream");
    }
    private static async Task Transparent65535()
    {
        // Includes bodies too short to be application fragments. Ordinary framing
        // must transport bytes without reading group IDs or 6-byte application headers.
        byte[][] bodies = [[], [0xff], [1, 2, 3], [0, 0, 0, 0], [9, 8, 7, 6, 5, 4], Pattern(65531)];
        byte[] all = Join(bodies.Select(b => FrameCodec.Encode(65535, b)).ToArray());
        using var stream = new ControlledReadStream(all, 3);
        foreach (byte[] body in bodies) await PacketEquals(FrameCodec.ReadAsync(stream), 65535, body, "65535 ordinary envelope only, no application reassembly");
        Check(await FrameCodec.ReadAsync(stream) is null, "65535 frames remain separate");
    }
}

internal sealed record GoldenSet(Golden[] Vectors);
internal sealed record Golden(string Name, ushort Opcode, string? BodyHex, string? FrameHex, string? FrameSha256);
