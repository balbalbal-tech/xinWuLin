using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Shared;

internal static class ReceiverTests
{
    private const uint A = 0x01020304, B = 0xa0b0c0d0;
    private static OriginalFragmentReceiver New(int groups = 8, int groupBytes = 1_000_000,
        long pendingBytes = 4_000_000, long liveBytes = 8_000_000) =>
        new(new OriginalFragmentLimits(groups, groupBytes, pendingBytes, liveBytes));
    private static OriginalFragmentMessage? Put(OriginalFragmentReceiver receiver, GoldenCorpus corpus, string fixture) =>
        Put(receiver, corpus.Fixture(fixture));
    private static OriginalFragmentMessage? Put(OriginalFragmentReceiver receiver, (ushort Opcode, byte[] Body) fixture) =>
        receiver.Receive(fixture.Opcode, fixture.Body);
    private static byte[] WithId(byte[] body, uint id)
    {
        byte[] result = (byte[])body.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(result, id);
        return result;
    }
    private static OriginalFragmentException Error(Action action, OriginalFragmentFailure reason, uint? id = null, int? sourcePosition = null)
    {
        var error = Check.Throws<OriginalFragmentException>(action, "expected " + reason);
        Check.Equal(reason, error.Failure, "failure reason");
        Check.That(error.GroupId == id, "failure group ID");
        Check.That(error.OriginalPacketReadPosition == sourcePosition, "failure original cursor mapping");
        bool sourceProtocol = reason is OriginalFragmentFailure.ShortGroupId or OriginalFragmentFailure.ShortAggregateLength
            or OriginalFragmentFailure.ShortAggregateOpcode or OriginalFragmentFailure.AggregateLengthBelowHeader
            or OriginalFragmentFailure.AggregateLengthMismatch;
        Check.Equal(sourceProtocol, error.IsSourceProtocolFailure, "source protocol versus NEW guard category");
        return error;
    }
    private static void Pending(OriginalFragmentReceiver receiver, uint id, int length, string context)
    {
        Check.That(receiver.TryGetPendingAggregateBytes(id, out int actual), context + " group present");
        Check.Equal(length, actual, context + " group bytes");
    }
    public static void Run(GoldenCorpus corpus)
    {
        SourceGoldenProjection(corpus);
        RawBoundaries(corpus);
        OwnershipAndReset(corpus);
        CompletionAndReuse(corpus);
        LimitBoundaries(corpus);
        AcceptedShapes();
    }
    private static void SourceGoldenProjection(GoldenCorpus corpus)
    {
        int count = 0;
        foreach (JsonElement scenario in corpus.Scenarios.EnumerateArray())
        {
            string name = scenario.GetProperty("id").GetString()!;
            // Session status is intentionally absent from this receive-only core.
            if (name is "base_disconnect_only_preserves_pending" or "ordinary_nonrunning_ignored") continue;
            var receiver = New();
            foreach (JsonElement step in scenario.GetProperty("steps").EnumerateArray())
            {
                OriginalFragmentMessage? output = null;
                OriginalFragmentException? error = null;
                if (step.TryGetProperty("event", out JsonElement evt))
                {
                    if (evt.GetString()!.StartsWith("Reset")) receiver.Reset();
                    else Check.That(evt.GetString()!.StartsWith("OnConnected"), "unknown event projection");
                }
                else
                {
                    SourcePacket packet = corpus.Input(step);
                    try { output = receiver.Receive(packet.Opcode, packet.Buffer); }
                    catch (OriginalFragmentException e) { error = e; }
                }
                if (step.TryGetProperty("exception", out JsonElement expectedError))
                {
                    string expected = expectedError.GetString()!;
                    OriginalFragmentFailure reason = expected.Contains("rpos=0,") ? OriginalFragmentFailure.ShortGroupId
                        : expected.Contains("rpos=4,") ? OriginalFragmentFailure.ShortAggregateLength
                        : expected.Contains("rpos=8,") ? OriginalFragmentFailure.ShortAggregateOpcode
                        : expected.Contains("NetPacket:56") ? OriginalFragmentFailure.AggregateLengthBelowHeader
                        : OriginalFragmentFailure.AggregateLengthMismatch;
                    Check.That(error is not null, name + " missing controlled error");
                    Check.Equal(reason, error!.Failure, name + " mapped source failure stage");
                    Check.That(error.IsSourceProtocolFailure, name + " source protocol category");
                    if (step.TryGetProperty("aggregate_rpos_at_exception", out JsonElement rpos)) Check.Equal(rpos.GetInt32(), error.OriginalPacketReadPosition!.Value, name + " original cursor evidence");
                }
                else Check.That(error is null, name + " unexpected error " + error);
                GoldenCorpus.AssertOutput(step, output?.Opcode, output?.Payload, name);
                JsonElement groups = step.GetProperty("groups_after");
                Check.Equal(groups.EnumerateObject().Count(), receiver.PendingGroupCount, name + " pending groups");
                long total = 0;
                foreach (JsonProperty group in groups.EnumerateObject())
                {
                    int length = group.Value.GetProperty("aggregate_bytes").GetInt32();
                    Pending(receiver, uint.Parse(group.Name), length, name);
                    total += length;
                }
                Check.Equal(total, receiver.PendingBufferBytes, name + " exact retained capacities");
            }
            Console.WriteLine("PASS candidate source projection: " + name);
            count++;
        }
        Check.Equal(27, count, "candidate source projection count");
    }
    private static void RawBoundaries(GoldenCorpus corpus)
    {
        for (int length = 0; length < 4; length++)
        {
            var receiver = New();
            Put(receiver, corpus, "exact_full");
            Error(() => receiver.Receive(65535, new byte[length]), OriginalFragmentFailure.ShortGroupId, sourcePosition: 0);
            Pending(receiver, A, 65527, "ID length " + length);
            Check.Equal(65527L, receiver.PendingBufferBytes, "short ID preserves byte accounting");
        }
        for (int length = 0; length < 6; length++)
        {
            var receiver = New();
            Put(receiver, corpus, "exact_full");
            byte[] body = new byte[4 + length];
            BinaryPrimitives.WriteUInt32LittleEndian(body, B);
            Error(() => receiver.Receive(65535, body), length < 4 ? OriginalFragmentFailure.ShortAggregateLength : OriginalFragmentFailure.ShortAggregateOpcode, B, length < 4 ? 4 : 8);
            Check.Equal(1, receiver.PendingGroupCount, "short header removed target only");
            Pending(receiver, A, 65527, "other group survives short header");
        }
        // Read opcode before checking a declared length below six.
        for (uint declared = 0; declared < 6; declared++)
        {
            byte[] body = new byte[9];
            BinaryPrimitives.WriteUInt32LittleEndian(body, A);
            BinaryPrimitives.WriteUInt32LittleEndian(body.AsSpan(4), declared);
            var receiver = New();
            Error(() => receiver.Receive(65535, body), OriginalFragmentFailure.ShortAggregateOpcode, A, 8);
            byte[] completeHeader = new byte[10];
            body.CopyTo(completeHeader, 0);
            Error(() => receiver.Receive(65535, completeHeader), OriginalFragmentFailure.AggregateLengthBelowHeader, A, 10);
        }
        var normal = New();
        byte[] bytes = Convert.FromHexString("00ff80007f010203fe");
        Check.Bytes(bytes, normal.Receive(42, bytes)!.Value.Payload, "ordinary body is uninterpreted binary");
        Check.Bytes(Array.Empty<byte>(), normal.Receive(0, Array.Empty<byte>())!.Value.Payload, "empty ordinary body");
        byte[] largest = new byte[65531];
        largest[^1] = 255;
        Check.Bytes(largest, normal.Receive(42, largest)!.Value.Payload, "max ordinary body");
        var outside = New();
        Put(outside, corpus, "exact_full");
        foreach (ushort opcode in new ushort[] { 42, 65535 })
            Error(() => outside.Receive(opcode, new byte[65532]), OriginalFragmentFailure.BodyExceedsOrdinaryFrame);
        Pending(outside, A, 65527, "outside-domain input preserves all groups");
        foreach (uint declared in new uint[] { 0, 5, 65526, 65528, uint.MaxValue })
        {
            byte[] body = corpus.Fixture("exact_full").Body;
            BinaryPrimitives.WriteUInt32LittleEndian(body.AsSpan(4), declared);
            var deferred = New();
            Check.That(deferred.Receive(65535, body) is null, "invalid full header remains unparsed");
            Pending(deferred, A, 65527, "invalid full header retained");
            Error(() => Put(deferred, corpus, "id_only"), declared < 6 ? OriginalFragmentFailure.AggregateLengthBelowHeader : OriginalFragmentFailure.AggregateLengthMismatch, A, 10);
            Check.Equal(0, deferred.PendingGroupCount, "deferred bad header group removed");
        }
        Console.WriteLine("PASS raw boundaries: short ID/header, field-read order, binary ordinary body, 65531/65532 domain");
    }
    private static void OwnershipAndReset(GoldenCorpus corpus)
    {
        var receiver = New();
        byte[] full = corpus.Fixture("exact_full").Body;
        Put(receiver, (65535, full));
        Array.Fill(full, (byte)0xee);
        byte[] terminator = corpus.Fixture("id_only").Body;
        OriginalFragmentMessage completed = receiver.Receive(65535, terminator)!.Value;
        Check.Equal((ushort)0x1234, completed.Opcode, "retained header is owned");
        Check.Equal(65521, completed.Payload.Length, "output contains only application bytes");
        Check.That(completed.Payload.All(x => x == 0x5a), "borrowed full input mutation cannot corrupt retained data");
        Array.Fill(terminator, (byte)0);
        completed.Payload[0] = 0x33;
        byte[] shortInput = corpus.Fixture("binary3").Body;
        var first = receiver.Receive(65535, shortInput)!.Value;
        Array.Fill(shortInput, (byte)0);
        Check.Bytes(Convert.FromHexString("aabbcc"), first.Payload, "short input not retained or returned");
        var second = Put(receiver, corpus, "binary3")!.Value;
        Check.That(!ReferenceEquals(first.Payload, second.Payload), "separate completions get separate owned arrays");
        first.Payload[0] = 0;
        Check.Bytes(Convert.FromHexString("aabbcc"), second.Payload, "output mutation independent");
        byte[] ordinaryInput = { 1, 2, 3 };
        var ordinary = receiver.Receive(4, ordinaryInput)!.Value;
        ordinaryInput[0] = 99;
        Check.Bytes(new byte[] { 1, 2, 3 }, ordinary.Payload, "ordinary output also owned");
        Put(receiver, corpus, "exact_full");
        receiver.Receive(65535, WithId(corpus.Fixture("exact_full").Body, B));
        var independent = New();
        Put(independent, corpus, "exact_full");
        receiver.Reset();
        receiver.Reset();
        Check.Equal(0, receiver.PendingGroupCount, "Reset releases only receiver groups");
        Check.Equal(0L, receiver.PendingBufferBytes, "Reset releases buffer accounting");
        Pending(independent, A, 65527, "Reset cannot affect other receiver");
        Check.Equal((byte)0x33, completed.Payload[0], "Reset cannot affect completed output");
        Error(() => Put(receiver, corpus, "id_only"), OriginalFragmentFailure.ShortAggregateLength, A, 4);
        Check.Bytes(Convert.FromHexString("aabbcc"), Put(receiver, corpus, "binary3")!.Value.Payload, "Reset allows same ID as fresh input");
        Console.WriteLine("PASS input/output ownership and receiver-local Reset");
    }
    private static void CompletionAndReuse(GoldenCorpus corpus)
    {
        var receiver = New();
        Put(receiver, corpus, "exact_full");
        receiver.Receive(65535, WithId(corpus.Fixture("two_first").Body, B));
        Check.Equal(2, receiver.PendingGroupCount, "two full groups pending");
        var b = receiver.Receive(65535, WithId(corpus.Fixture("two_tail").Body, B))!.Value;
        Check.Equal(65522, b.Payload.Length, "B completes first");
        Pending(receiver, A, 65527, "A preserved after B completion");
        Check.Equal(65521, Put(receiver, corpus, "id_only")!.Value.Payload.Length, "A completes second");
        // A source-compatible continuation of this pure NEW API after a controlled failure,
        // not a claim that original KConnection catches and continues.
        Error(() => Put(receiver, corpus, "declared5"), OriginalFragmentFailure.AggregateLengthBelowHeader, A, 10);
        Check.Bytes(Convert.FromHexString("aabbcc"), Put(receiver, corpus, "binary3")!.Value.Payload, "failed terminal ID is reusable");
        Put(receiver, corpus, "exact_full");
        receiver.Receive(65535, WithId(corpus.Fixture("full_bad_header").Body, B));
        Error(() => receiver.Receive(65535, WithId(corpus.Fixture("id_only").Body, B)), OriginalFragmentFailure.AggregateLengthBelowHeader, B, 10);
        Pending(receiver, A, 65527, "existing invalid target removed while other preserved");
        Check.That(!receiver.TryGetPendingAggregateBytes(B, out int absent) && absent == 0, "removed target lookup");
        Console.WriteLine("PASS two active interleaved groups, completion order, terminal failure/reuse");
    }
    private static void LimitBoundaries(GoldenCorpus corpus)
    {
        foreach (Action action in new Action[] {
            () => new OriginalFragmentLimits(-1, 0, 0, 0),
            () => new OriginalFragmentLimits(0, -1, 0, 0),
            () => new OriginalFragmentLimits(0, int.MaxValue, 0, 0),
            () => new OriginalFragmentLimits(0, 0, -1, 0),
            () => new OriginalFragmentLimits(0, 0, 0, -1),
            () => new OriginalFragmentReceiver(null!) })
            Check.Throws<ArgumentException>(action, "invalid NEW limits");
        var zero = New(0, 0, 0, 0);
        Check.That(zero.Receive(1, Array.Empty<byte>()).HasValue, "zero budget allows empty ordinary output");
        Error(() => Put(zero, corpus, "id_only"), OriginalFragmentFailure.PendingGroupLimit, A);
        var one = New(groups: 1);
        Put(one, corpus, "exact_full"); // equals one
        Error(() => Put(one, corpus, "b_short"), OriginalFragmentFailure.PendingGroupLimit, B); // plus one
        Pending(one, A, 65527, "group-count refusal preserves old group");
        Check.That(Put(one, corpus, "id_only").HasValue, "existing group needs no new slot");
        Check.That(Put(one, corpus, "b_short").HasValue, "completed slot is released");
        var groupEqual = New(groupBytes: 65528);
        Put(groupEqual, corpus, "two_first");
        Check.That(Put(groupEqual, corpus, "two_tail").HasValue, "single group byte limit equality");
        var groupOver = New(groupBytes: 65527);
        Put(groupOver, corpus, "two_first");
        Error(() => Put(groupOver, corpus, "two_tail"), OriginalFragmentFailure.GroupByteLimit, A);
        Pending(groupOver, A, 65527, "single group plus-one refusal before append");
        var groupFirst = New(groupBytes: 5);
        Error(() => Put(groupFirst, corpus, "empty"), OriginalFragmentFailure.GroupByteLimit, A);
        Check.Equal(0, groupFirst.PendingGroupCount, "first fragment group limit refusal preserves empty state");
        var pendingEqual = New(pendingBytes: 65534);
        Put(pendingEqual, corpus, "exact_full");
        Check.That(Put(pendingEqual, corpus, "b_short").HasValue, "total pending equality includes temporary short group");
        Check.Equal(65527L, pendingEqual.PendingBufferBytes, "temporary group capacities released");
        var pendingOver = New(pendingBytes: 65533);
        Put(pendingOver, corpus, "exact_full");
        Error(() => Put(pendingOver, corpus, "b_short"), OriginalFragmentFailure.PendingByteLimit, B);
        Pending(pendingOver, A, 65527, "total pending plus-one refusal preserves other group");
        Check.Equal(1, pendingOver.PendingGroupCount, "total pending refusal did not add target");
        var pendingAppend = New(pendingBytes: 65527);
        Put(pendingAppend, corpus, "two_first");
        Error(() => Put(pendingAppend, corpus, "two_tail"), OriginalFragmentFailure.PendingByteLimit, A);
        Pending(pendingAppend, A, 65527, "total pending append refusal preserves old array");
        var appendEqual = New(liveBytes: 131055);
        Put(appendEqual, corpus, "two_first");
        Check.That(Put(appendEqual, corpus, "two_tail").HasValue, "old+merged append live equality");
        var appendOver = New(liveBytes: 131054);
        Put(appendOver, corpus, "two_first");
        Error(() => Put(appendOver, corpus, "two_tail"), OriginalFragmentFailure.LiveBufferByteLimit, A);
        Pending(appendOver, A, 65527, "old+merged plus-one refusal before append");
        var firstPeakOver = New(liveBytes: 65526);
        Error(() => Put(firstPeakOver, corpus, "exact_full"), OriginalFragmentFailure.LiveBufferByteLimit, A);
        Check.Equal(0, firstPeakOver.PendingGroupCount, "first allocation peak refusal is atomic");
        var outputEqual = New(liveBytes: 12);
        Check.That(Put(outputEqual, corpus, "binary3").HasValue, "aggregate+output equality");
        var outputOver = New(liveBytes: 11);
        Error(() => Put(outputOver, corpus, "binary3"), OriginalFragmentFailure.LiveBufferByteLimit, A);
        Check.Equal(0, outputOver.PendingGroupCount, "output allocation refusal after removal");
        Check.Equal(0L, outputOver.PendingBufferBytes, "output refusal releases target accounting");
        Check.That(Put(outputOver, corpus, "empty").HasValue, "ID available after output refusal");
        var idOnlyEqual = New(liveBytes: 131048);
        Put(idOnlyEqual, corpus, "exact_full");
        Check.That(Put(idOnlyEqual, corpus, "id_only").HasValue, "ID-only no append allocation, output peak equality");
        var idOnlyOver = New(liveBytes: 131047);
        Put(idOnlyOver, corpus, "exact_full");
        Error(() => Put(idOnlyOver, corpus, "id_only"), OriginalFragmentFailure.LiveBufferByteLimit, A);
        Check.Equal(0, idOnlyOver.PendingGroupCount, "ID-only output peak plus-one target removed");
        var withOther = New(liveBytes: 65538); // other65527 + aggregate9 + output3 = 65539
        Put(withOther, corpus, "exact_full");
        Error(() => withOther.Receive(65535, WithId(corpus.Fixture("binary3").Body, B)), OriginalFragmentFailure.LiveBufferByteLimit, B);
        Pending(withOther, A, 65527, "output peak counts other groups and only removes target");
        var protocolFirst = New(liveBytes: 6);
        Error(() => Put(protocolFirst, corpus, "declared7"), OriginalFragmentFailure.AggregateLengthMismatch, A, 10);
        Error(() => Put(protocolFirst, corpus, "declared5"), OriginalFragmentFailure.AggregateLengthBelowHeader, A, 10);
        Error(() => Put(protocolFirst, corpus, "declared_u32max"), OriginalFragmentFailure.AggregateLengthMismatch, A, 10);
        var ordinaryEqual = New(liveBytes: 65529);
        Put(ordinaryEqual, corpus, "exact_full");
        Check.That(Put(ordinaryEqual, corpus, "ordinary").HasValue, "ordinary copy counts pending buffers equality");
        var ordinaryOver = New(liveBytes: 65528);
        Put(ordinaryOver, corpus, "exact_full");
        Error(() => Put(ordinaryOver, corpus, "ordinary"), OriginalFragmentFailure.LiveBufferByteLimit);
        Pending(ordinaryOver, A, 65527, "ordinary allocation refusal preserves all groups");
        Check.Equal(int.MaxValue, OriginalFragmentReceiver.CheckedAggregateLength(int.MaxValue - 1, 1, A), "checked arithmetic exact int boundary without allocation");
        Error(() => OriginalFragmentReceiver.CheckedAggregateLength(int.MaxValue, 1, A), OriginalFragmentFailure.LengthOverflow, A);
        Console.WriteLine("PASS NEW limits: constructor, group count/group bytes/total bytes/live append+output equality and plus-one, checked arithmetic");
    }
    private static void AcceptedShapes()
    {
        // Receivable shapes constructed in test code only. This is not a sender port.
        int[] lengths = { 6, 7, 255, 65526, 65527, 65528, 131054, 131055, 196581 };
        foreach (int length in lengths)
        {
            byte[] aggregate = new byte[length];
            BinaryPrimitives.WriteUInt32LittleEndian(aggregate, (uint)length);
            BinaryPrimitives.WriteUInt16LittleEndian(aggregate.AsSpan(4), 0xabcd);
            for (int i = 6; i < aggregate.Length; i++) aggregate[i] = (byte)((i * 73 + 19) & 255);
            var receiver = New();
            var oracle = new SourceOracle();
            int position = 0;
            while (true)
            {
                int count = Math.Min(65527, aggregate.Length - position);
                byte[] body = new byte[count + 4];
                BinaryPrimitives.WriteUInt32LittleEndian(body, A);
                aggregate.AsSpan(position, count).CopyTo(body.AsSpan(4));
                var actual = receiver.Receive(65535, body);
                var expected = oracle.Receive(new SourcePacket(65535, (byte[])body.Clone()));
                if (count == 65527)
                {
                    Check.That(actual is null && expected is null, "full fragment never finishes at " + length);
                    position += count;
                    continue;
                }
                Check.That(actual.HasValue && expected is not null, "short fragment finishes at " + length);
                Check.Equal((ushort)0xabcd, actual!.Value.Opcode, "raw two-byte opcode");
                Check.Bytes(aggregate[6..], actual.Value.Payload, "raw bytes survive seams at " + length);
                Check.Bytes(expected!.Unread(), actual.Value.Payload, "independent source transcript agreement at " + length);
                Check.Equal(0L, receiver.PendingBufferBytes, "completion releases buffers at " + length);
                break;
            }
        }
        Console.WriteLine("PASS nine accepted-shape binary boundary cases, including exact one/two/three full-fragment aggregates");
    }
}
