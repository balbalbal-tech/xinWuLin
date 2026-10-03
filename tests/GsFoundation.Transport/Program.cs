using System.Text.Json;
using Jianxia2.Server.GS;
using S = Jianxia2.Server.GS.Recovered_EnvelopeReadStatus;
using F = Jianxia2.Server.GS.Recovered_EnvelopeFault;

int assertions = 0, scenarios = 0;
void Check(bool condition, string message)
{
    assertions++;
    if (!condition) throw new Exception(message);
}
void Run(string name, Action test)
{
    int before = assertions;
    test();
    scenarios++;
    Console.WriteLine($"PASS {name}: {assertions - before:N0} assertions");
}
void Throws<T>(Action operation) where T : Exception
{
    bool caught = false;
    try { operation(); } catch (T) { caught = true; }
    Check(caught, $"Expected {typeof(T).Name}");
}
Recovered_EnvelopeMode[] Modes() => [new(2, false), new(2, true), new(4, false), new(4, true)];
byte[] Header(Recovered_EnvelopeMode mode, uint total, byte identify = 0xa7)
{
    byte[] header = new byte[mode.HeaderBytes];
    for (int i = 0; i < mode.LengthFieldBytes; i++) header[i] = (byte)((total >> (8 * i)) & 255);
    if (mode.HasIdentifyByte) header[mode.LengthFieldBytes] = identify;
    return header;
}
byte[] Frame(Recovered_EnvelopeMode mode, int payloadLength, byte seed = 0x20, byte identify = 0xa7)
{
    var header = Header(mode, (uint)(payloadLength + mode.HeaderBytes), identify);
    byte[] bytes = new byte[header.Length + payloadLength];
    header.CopyTo(bytes, 0);
    for (int i = 0; i < payloadLength; i++) bytes[header.Length + i] = (byte)((seed + i) & 255);
    return bytes;
}
Recovered_UnverifiedRawEnvelope ReadRaw(Recovered_EnvelopeBuffer buffer, byte[] expected)
{
    Check(buffer.Recovered_Read(out var output) == S.UnverifiedRawEnvelopeReady && output is not null, "raw envelope ready");
    Check(output!.UnverifiedEnvelopeBytes.SequenceEqual(expected), "complete original raw bytes");
    Check(output.UnverifiedPayloadBytes.SequenceEqual(expected.AsSpan(output.Mode.HeaderBytes)), "raw payload excludes whole header");
    Check(output.TotalLength == expected.Length && output.PayloadLength == expected.Length - output.Mode.HeaderBytes, "total and payload lengths");
    Check(output.UnverifiedIdentifyByte == (output.Mode.HasIdentifyByte ? expected[output.Mode.LengthFieldBytes] : null), "identify byte directly after prefix");
    Check(!output.IsIdentifyVerified && !output.IsPayloadDecoded && !output.IsApplicationDispatchAllowed, "no verification/decoding/dispatch success");
    return output;
}

Run("ELF evidence, exact identify positions and raw-only boundary", () =>
{
    using var proof = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "envelope-evidence.json")));
    var root = proof.RootElement;
    Check(root.GetProperty("elfSha256").GetString() == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf", "approved ELF pin");
    Check(root.GetProperty("originalClassSymbol").GetString() == "_ZTV20KG_AsyncSocketStream", "original class proven by symbol");
    Check(root.GetProperty("recv").GetProperty("exactDynamicMethodSymbols").GetArrayLength() == 0, "no fabricated original method symbol");
    var rules = root.GetProperty("envelopeRules");
    Check(rules.GetProperty("lengthFieldBytes").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 2, 4 }), "two proven widths");
    Check(rules.GetProperty("identifyOffsetsByWidth").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 2, 4 }), "identify offsets match prefix widths");
    Check(rules.GetProperty("lengthIncludesFullHeader").GetBoolean(), "includes identify header");
    Check(rules.GetProperty("requiresCompleteHeaderBeforeLengthCheck").GetBoolean(), "full header first");
    Check(!rules.GetProperty("nativeCallbackFailureRollsBackConsumedCursor").GetBoolean(), "native cursor not rolled back by callbacks");
    Check(root.GetProperty("boundaries").GetProperty("rawUnverifiedOutputOnly").GetBoolean(), "raw boundary");
    var references = typeof(Recovered_EnvelopeBuffer).Assembly.GetReferencedAssemblies();
    Check(references.All(x => x.Name!.StartsWith("System.", StringComparison.Ordinal)), "standalone managed BCL references only");
    Check(typeof(Recovered_UnverifiedRawEnvelope).GetConstructors().Length == 0, "no public caller-forged output constructor");
});

Run("explicit mode and NEW bounded allocation guards", () =>
{
    foreach (int bad in new[] { int.MinValue, -1, 0, 1, 3, 5, int.MaxValue })
        Throws<ArgumentOutOfRangeException>(() => new Recovered_EnvelopeMode(bad, false));
    foreach (var mode in Modes())
    {
        foreach (int bad in new[] { int.MinValue, -1, 0, mode.HeaderBytes, Recovered_EnvelopeBuffer.NewMaximumCapacity + 1, int.MaxValue })
            Throws<ArgumentOutOfRangeException>(() => new Recovered_EnvelopeBuffer(bad, mode));
        var minimum = new Recovered_EnvelopeBuffer(mode.HeaderBytes + 1, mode);
        Check(minimum.BufferedByteCount == 0 && minimum.FreeCapacity == minimum.Capacity && minimum.Fault == F.None, "empty initial state");
        Check(minimum.Recovered_Append([]) == 0 && minimum.Recovered_Read(out var empty) == S.NeedMoreBytes && empty is null, "empty input");
        var bytes = Frame(mode, 1);
        Check(minimum.Recovered_Append(bytes) == bytes.Length, "smallest allowed envelope");
        ReadRaw(minimum, bytes);
    }
    Throws<ArgumentNullException>(() => new Recovered_EnvelopeBuffer(10, null!));
    var maximum = new Recovered_EnvelopeBuffer(Recovered_EnvelopeBuffer.NewMaximumCapacity, new(4, true));
    Check(maximum.Capacity == 16 * 1024 * 1024, "NEW 16 MiB budget accepted exactly");
});

Run("every header truncation, including a complete prefix without identify", () =>
{
    foreach (var mode in Modes())
    foreach (uint total in new uint[] { 0, (uint)mode.HeaderBytes, (uint)mode.HeaderBytes + 1, 64, 65 })
    for (int cut = 0; cut < mode.HeaderBytes; cut++)
    {
        var p = new Recovered_EnvelopeBuffer(64, mode);
        byte[] header = Header(mode, total);
        p.Recovered_Append(header.AsSpan(0, cut));
        for (int repeat = 0; repeat < 3; repeat++)
            Check(p.Recovered_Read(out var absent) == S.NeedMoreBytes && absent is null && p.BufferedByteCount == cut && p.Fault == F.None, "truncated header does not examine length");
        p.Recovered_Append(header.AsSpan(cut));
        bool invalid = total <= mode.HeaderBytes || total > 64;
        Check(p.Recovered_Read(out var output) == (invalid ? S.InvalidLength : S.NeedMoreBytes) && output is null, "length checked only after full header");
        Check(p.BufferedByteCount == mode.HeaderBytes, "no cursor advance on missing body or invalid length");
    }
});

Run("all 65,536 u16 lengths and u32 unsigned/overflow boundaries", () =>
{
    foreach (bool identify in new[] { false, true })
    {
        var mode = new Recovered_EnvelopeMode(2, identify);
        var p = new Recovered_EnvelopeBuffer(257, mode);
        for (uint total = 0; total <= ushort.MaxValue; total++)
        {
            p.Recovered_Reset();
            p.Recovered_Append(Header(mode, total));
            F expected = total <= mode.HeaderBytes ? F.TotalNotGreaterThanHeader : total > 257 ? F.TotalExceedsCapacity : F.None;
            Check(p.Recovered_Read(out var output) == (expected == F.None ? S.NeedMoreBytes : S.InvalidLength), "u16 exhaustive boundary");
            Check(p.Fault == expected && output is null && p.BufferedByteCount == mode.HeaderBytes, "u16 fault and no partial consume");
        }
        var wide = new Recovered_EnvelopeBuffer(65536, mode);
        byte[] max16 = Frame(mode, ushort.MaxValue - mode.HeaderBytes);
        wide.Recovered_Append(max16);
        ReadRaw(wide, max16);
        Check(wide.BufferedByteCount == 0, "65535 is valid total, no ushort plus-one wrap");
    }
    foreach (bool identify in new[] { false, true })
    {
        var mode = new Recovered_EnvelopeMode(4, identify);
        foreach (uint total in new uint[] { 0, 1, 2, 3, 4, 5, 6, 256, 257, 258, 65535, 65536, int.MaxValue, 0x80000000, uint.MaxValue })
        {
            var p = new Recovered_EnvelopeBuffer(257, mode);
            p.Recovered_Append(Header(mode, total));
            F expected = total <= mode.HeaderBytes ? F.TotalNotGreaterThanHeader : total > 257 ? F.TotalExceedsCapacity : F.None;
            Check(p.Recovered_Read(out _) == (expected == F.None ? S.NeedMoreBytes : S.InvalidLength) && p.Fault == expected, "u32 unsigned, never negative/narrowed first");
        }
        var big = new Recovered_EnvelopeBuffer(65536, mode);
        byte[] exact = Frame(mode, 65536 - mode.HeaderBytes);
        big.Recovered_Append(exact);
        ReadRaw(big, exact);
    }
    foreach (var mode in Modes())
    foreach (int total in new[] { mode.HeaderBytes + 1, 63, 64 })
    {
        var p = new Recovered_EnvelopeBuffer(64, mode);
        var bytes = Frame(mode, total - mode.HeaderBytes);
        Check(p.Recovered_Append(bytes) == total, "total <= capacity accepted");
        ReadRaw(p, bytes);
    }
});

Run("every split point and every three-way split for all four shapes", () =>
{
    foreach (var mode in Modes())
    {
        byte[] bytes = Frame(mode, 40);
        for (int first = 0; first <= bytes.Length; first++)
        for (int second = first; second <= bytes.Length; second++)
        {
            var p = new Recovered_EnvelopeBuffer(bytes.Length, mode);
            p.Recovered_Append(bytes.AsSpan(0, first));
            if (first < bytes.Length) Check(p.Recovered_Read(out _) == S.NeedMoreBytes && p.BufferedByteCount == first, "first fragment retained");
            p.Recovered_Append(bytes.AsSpan(first, second - first));
            if (second < bytes.Length) Check(p.Recovered_Read(out _) == S.NeedMoreBytes && p.BufferedByteCount == second, "second fragment retained");
            p.Recovered_Append(bytes.AsSpan(second));
            ReadRaw(p, bytes);
            Check(p.BufferedByteCount == 0 && p.Recovered_Read(out _) == S.NeedMoreBytes, "consumed exactly once");
        }
    }
});

Run("multiple frames, tail half-frame and exact cursor progression", () =>
{
    foreach (var mode in Modes())
    {
        var first = Frame(mode, 3, 10, 11);
        var second = Frame(mode, 7, 20, 21);
        var third = Frame(mode, 11, 30, 31);
        for (int tail = 0; tail < third.Length; tail++)
        {
            var p = new Recovered_EnvelopeBuffer(128, mode);
            var joined = first.Concat(second).Concat(third.Take(tail)).ToArray();
            p.Recovered_Append(joined);
            ReadRaw(p, first);
            Check(p.BufferedByteCount == second.Length + tail, "consumed first total only");
            ReadRaw(p, second);
            Check(p.BufferedByteCount == tail && p.Recovered_Read(out _) == S.NeedMoreBytes, "trailing partial retained");
            p.Recovered_Append(third.AsSpan(tail));
            ReadRaw(p, third);
            Check(p.BufferedByteCount == 0, "third complete and no extra consumption");
        }
    }
});

Run("bounded append backpressure, compaction and caller retry", () =>
{
    var mode = new Recovered_EnvelopeMode(2, false);
    var p = new Recovered_EnvelopeBuffer(16, mode);
    var a = Frame(mode, 3, 10);
    var b = Frame(mode, 6, 20);
    var c = Frame(mode, 4, 30);
    var all = a.Concat(b).Concat(c).ToArray();
    Check(p.Recovered_Append(all) == 16 && p.FreeCapacity == 0, "oversized append reports partial copy");
    Check(p.Recovered_Append([99]) == 0, "full buffer refuses without overwrite");
    ReadRaw(p, a);
    Check(p.Recovered_Append(all.AsSpan(16)) == 3, "retry suffix after compaction");
    ReadRaw(p, b);
    ReadRaw(p, c);
    Check(p.BufferedByteCount == 0, "no dropped or duplicated suffix");
    p.Recovered_Append(a.Concat(b).ToArray()); // end=13, start=0
    ReadRaw(p, a); // end=13, start=5, remaining=8; tail=3
    Check(p.Recovered_Append(c) == 6 && p.BufferedByteCount == 14, "NEW compact before physical end is full");
    ReadRaw(p, b);
    ReadRaw(p, c);
});

Run("NEW sticky fault, no resynchronization, explicit discard/reset", () =>
{
    foreach (var mode in Modes())
    foreach (uint badTotal in new uint[] { 0, (uint)mode.HeaderBytes, 65 })
    {
        var p = new Recovered_EnvelopeBuffer(64, mode);
        var valid = Frame(mode, 4);
        p.Recovered_Append(Header(mode, badTotal).Concat(valid).ToArray());
        int count = p.BufferedByteCount;
        for (int i = 0; i < 5; i++) Check(p.Recovered_Read(out var result) == S.InvalidLength && result is null && p.BufferedByteCount == count, "fault preserves bytes; cannot skip to valid suffix");
        Throws<InvalidOperationException>(() => p.Recovered_Append(valid));
        Throws<InvalidOperationException>(() => p.Recovered_Append([]));
        Check(!p.Recovered_TryChangeMode(mode), "same-mode operation cannot clear fault");
        p.Recovered_Reset();
        p.Recovered_Reset();
        Check(p.Fault == F.None && p.BufferedByteCount == 0 && p.Mode == mode, "explicit reset discards all bytes, preserves mode");
        p.Recovered_Append(valid);
        ReadRaw(p, valid);
    }
    // A complete valid prefix can be read, but a later malformed envelope still faults.
    var q = new Recovered_EnvelopeBuffer(32, new(4, true));
    byte[] good = Frame(q.Mode, 2);
    q.Recovered_Append(good.Concat(Header(q.Mode, uint.MaxValue)).ToArray());
    ReadRaw(q, good);
    Check(q.Recovered_Read(out _) == S.InvalidLength && q.Fault == F.TotalExceedsCapacity, "later invalid length is not hidden by valid prefix");
});

Run("NEW mode switching only while empty/unfaulted and capacity permits", () =>
{
    foreach (var oldMode in Modes())
    foreach (var nextMode in Modes())
    {
        var p = new Recovered_EnvelopeBuffer(32, oldMode);
        byte[] bytes = Frame(oldMode, 3);
        p.Recovered_Append(bytes.AsSpan(0, 1));
        Check(!p.Recovered_TryChangeMode(nextMode) && p.Mode == oldMode && p.BufferedByteCount == 1, "partial header blocks switch");
        p.Recovered_Append(bytes.AsSpan(1));
        Check(!p.Recovered_TryChangeMode(nextMode), "complete unread frame blocks switch");
        var saved = ReadRaw(p, bytes);
        Check(p.Recovered_TryChangeMode(nextMode) && p.Mode == nextMode, "drained buffer allows explicit switch");
        Check(saved.Mode == oldMode && saved.UnverifiedEnvelopeBytes.SequenceEqual(bytes), "output retains original mode and bytes");
        var next = Frame(nextMode, 1);
        p.Recovered_Append(next);
        ReadRaw(p, next);
        Throws<ArgumentNullException>(() => p.Recovered_TryChangeMode(null!));
    }
    var small = new Recovered_EnvelopeBuffer(3, new(2, false));
    Check(!small.Recovered_TryChangeMode(new(2, true)) && !small.Recovered_TryChangeMode(new(4, false)) && small.Mode == new Recovered_EnvelopeMode(2, false), "empty switch still requires nonempty payload room");
});

Run("input/output ownership and retained spans survive all parser mutations", () =>
{
    foreach (var mode in Modes())
    {
        var p = new Recovered_EnvelopeBuffer(64, mode);
        byte[] original = Frame(mode, 7);
        byte[] supplied = (byte[])original.Clone();
        p.Recovered_Append(supplied);
        Array.Fill(supplied, (byte)0);
        var raw = ReadRaw(p, original);
        var span = raw.UnverifiedEnvelopeBytes;
        var payloadSpan = raw.UnverifiedPayloadBytes;
        var copy = raw.Recovered_CopyUnverifiedEnvelopeBytes();
        var copyPayload = raw.Recovered_CopyUnverifiedPayloadBytes();
        Array.Fill(copy, (byte)0xff);
        Array.Fill(copyPayload, (byte)0xff);
        p.Recovered_Append(Frame(mode, 50));
        p.Recovered_Reset();
        p.Recovered_TryChangeMode(new(4, !mode.HasIdentifyByte));
        Check(span.SequenceEqual(original) && payloadSpan.SequenceEqual(original.AsSpan(mode.HeaderBytes)), "output storage has independent stable lifetime");
        Check(raw.UnverifiedEnvelopeBytes.SequenceEqual(original), "copy mutation cannot change object");
        Check(!ReferenceEquals(raw.Recovered_CopyUnverifiedEnvelopeBytes(), raw.Recovered_CopyUnverifiedEnvelopeBytes()), "every copy is owned by caller");
    }
});

Run("all 256 identify/payload first-byte values remain unverified", () =>
{
    foreach (var mode in Modes())
    for (int b = 0; b <= 255; b++)
    {
        var p = new Recovered_EnvelopeBuffer(16, mode);
        var frame = Frame(mode, 1, (byte)b, (byte)b);
        p.Recovered_Append(frame);
        ReadRaw(p, frame); // Includes non-application opcodes and arbitrary identify values.
    }
});

Run("100,000 mixed random operations against independent list oracle", () =>
{
    var random = new Random(0x4aab84);
    const int capacity = 67;
    var p = new Recovered_EnvelopeBuffer(capacity, new(2, true));
    var oracle = new Oracle(capacity, 2, true);
    for (int step = 0; step < 100000; step++)
    {
        int action = random.Next(10);
        if (action < 5)
        {
            byte[] input;
            if (action < 2) { input = new byte[random.Next(0, 100)]; random.NextBytes(input); }
            else { input = Frame(p.Mode, random.Next(1, 35), (byte)random.Next(256), (byte)random.Next(256)); }
            if (oracle.Fault != 0) Throws<InvalidOperationException>(() => p.Recovered_Append(input));
            else Check(p.Recovered_Append(input) == oracle.Append(input), "random append count");
        }
        else if (action < 8)
        {
            var expected = oracle.Read();
            var status = p.Recovered_Read(out var output);
            Check((int)status == expected.Status, "random read status");
            Check((output is null) == (expected.Bytes is null), "random output presence");
            if (output is not null) Check(output.UnverifiedEnvelopeBytes.SequenceEqual(expected.Bytes), "oracle raw bytes");
        }
        else if (action == 8)
        {
            p.Recovered_Reset();
            oracle.Reset();
        }
        else
        {
            var mode = Modes()[random.Next(4)];
            Check(p.Recovered_TryChangeMode(mode) == oracle.Change(mode.LengthFieldBytes, mode.HasIdentifyByte), "random mode gate");
        }
        Check(p.BufferedByteCount == oracle.Bytes.Count && p.FreeCapacity == capacity - oracle.Bytes.Count, "oracle buffer accounting");
        Check((int)p.Fault == oracle.Fault && p.Mode.LengthFieldBytes == oracle.Width && p.Mode.HasIdentifyByte == oracle.Identify, "oracle fault and mode");
    }
});

Run("5,000 randomly fragmented valid streams with independent expected envelopes", () =>
{
    var random = new Random(20261003);
    for (int trial = 0; trial < 5000; trial++)
    {
        var mode = Modes()[trial % 4];
        int capacity = random.Next(mode.HeaderBytes + 1, 100);
        var p = new Recovered_EnvelopeBuffer(capacity, mode);
        var expected = Enumerable.Range(0, random.Next(1, 9)).Select(_ => Frame(mode, random.Next(1, capacity - mode.HeaderBytes + 1), (byte)random.Next(256), (byte)random.Next(256))).ToArray();
        var input = expected.SelectMany(x => x).ToArray();
        int offset = 0, next = 0;
        while (offset < input.Length)
        {
            int chunk = Math.Min(input.Length - offset, random.Next(1, capacity * 3));
            int copied = p.Recovered_Append(input.AsSpan(offset, chunk));
            offset += copied;
            bool consumed = false;
            while (true)
            {
                var state = p.Recovered_Read(out var raw);
                if (state == S.NeedMoreBytes) break;
                Check(state == S.UnverifiedRawEnvelopeReady && raw is not null && next < expected.Length, "stream emits raw only");
                Check(raw!.UnverifiedEnvelopeBytes.SequenceEqual(expected[next++]), "stream preserves order/bytes");
                consumed = true;
            }
            Check(copied > 0 || consumed, "valid stream makes progress under backpressure");
        }
        Check(next == expected.Length && p.BufferedByteCount == 0 && p.Fault == F.None, "all expected envelopes exactly once");
    }
});
Console.WriteLine($"PASS {scenarios}/{scenarios} scenarios; {assertions:N0} assertions. Raw envelope boundaries only; no socket, transform, identify verification, application dispatch, authentication or original GS execution.");

// Test-only independent model: list storage, manual LE arithmetic, remove-prefix.
sealed class Oracle(int capacity, int width, bool identify)
{
    public List<byte> Bytes { get; } = [];
    public int Width { get; private set; } = width;
    public bool Identify { get; private set; } = identify;
    public int Fault { get; private set; }
    public int Append(byte[] input)
    {
        int copied = 0;
        foreach (byte b in input) { if (Bytes.Count == capacity) break; Bytes.Add(b); copied++; }
        return copied;
    }
    public (int Status, byte[]? Bytes) Read()
    {
        if (Fault != 0) return (2, null);
        int header = Width + (Identify ? 1 : 0);
        if (Bytes.Count < header) return (0, null);
        ulong total = 0, multiplier = 1;
        for (int i = 0; i < Width; i++) { total += Bytes[i] * multiplier; multiplier *= 256; }
        if (total <= (ulong)header) { Fault = 1; return (2, null); }
        if (total > (ulong)capacity) { Fault = 2; return (2, null); }
        if (total > (ulong)Bytes.Count) return (0, null);
        var output = Bytes.GetRange(0, (int)total).ToArray();
        Bytes.RemoveRange(0, (int)total);
        return (1, output);
    }
    public bool Change(int nextWidth, bool nextIdentify)
    {
        if (Bytes.Count != 0 || Fault != 0 || capacity <= nextWidth + (nextIdentify ? 1 : 0)) return false;
        Width = nextWidth; Identify = nextIdentify; return true;
    }
    public void Reset() { Bytes.Clear(); Fault = 0; }
}
