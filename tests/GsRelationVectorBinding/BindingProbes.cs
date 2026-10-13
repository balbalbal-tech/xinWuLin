using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

internal static class BindingProbes
{
    internal static JsonArray Run(Action<bool, string> require)
    {
        JsonArray results = [];
        void Pass(string name) => results.Add(name);
        void Reject(string name, Action action)
        {
            bool rejected = false;
            try { action(); }
            catch (ArgumentException) { rejected = true; }
            catch (InvalidOperationException) { rejected = true; }
            require(rejected, "NEW guard: " + name); Pass(name);
        }
        byte[] Entry(uint cache = 0)
        {
            byte[] b = new byte[132]; b[0] = 65; b[64] = 66;
            BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(128), cache); return b;
        }
        byte[] Header(ulong begin, ulong finish, ulong capacity, ulong owner = 1)
        {
            byte[] b = Enumerable.Repeat((byte)0xad, 448).ToArray();
            BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(0x150), begin);
            BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(0x158), finish);
            BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(0x160), capacity);
            BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(0x1a0), owner); return b;
        }
        uint Cache(New_RelationArena arena, int index)
            => BinaryPrimitives.ReadUInt32LittleEndian(arena.EntryAt(arena.BeginToken + (ulong)(index * 132)).Span[128..]);
        var records = new Dictionary<ulong, Recovered_RelationRecord> { [10] = new(1, 2), [20] = new(2, 3) };
        var store = new Recovered_RecordStore(new[] { (new byte[] { 65, 0 }, 0), (new byte[] { 66, 0 }, 1) }, 2,
            new ulong?[] { 10, 20 }, records);
        var owners = new Dictionary<ulong, Recovered_RelationOwner> { [1] = new(9), [2] = new(23) };
        var relation = new Recovered_RelationState();
        byte[] input = Entry(); var arena = new New_RelationArena(1000, 17, input);
        input[0] = 99;
        Memory<byte> first = arena.EntryAt(1000), again = arena.EntryAt(1000);
        require(MemoryMarshal.TryGetArray<byte>(first, out var a) && MemoryMarshal.TryGetArray<byte>(again, out var b) &&
            ReferenceEquals(a.Array, b.Array) && a.Offset == b.Offset && first.Span[0] == 65,
            "arena performs initial ownership copy then every access returns canonical same storage");
        Pass("persistent canonical byte identity, initial copy only");

        Reject("arena partial stride", () => new New_RelationArena(1000, 1, new byte[133]));
        Reject("arena nonempty null begin", () => new New_RelationArena(0, 1, Entry()));
        Reject("arena token wrap", () => new New_RelationArena(ulong.MaxValue - 100, 1, Entry()));
        Reject("arena zero generation", () => new New_RelationArena(1000, 0, Entry()));
        Reject("checker wrong length", () => new New_CheckerRelationBinding(new byte[449], 1, arena));
        Reject("checker zero generation", () => new New_CheckerRelationBinding(Header(1000, 1132, 1132), 0, arena));
        Reject("checker foreign begin", () => new New_CheckerRelationBinding(Header(1001, 1132, 1132), 1, arena));
        Reject("checker foreign capacity", () => new New_CheckerRelationBinding(Header(1000, 1132, 1264), 1, arena));
        Reject("finish misaligned", () => new New_CheckerRelationBinding(Header(1000, 1001, 1132), 1, arena));
        Reject("finish above capacity", () => new New_CheckerRelationBinding(Header(1000, 1264, 1132), 1, arena));
        Reject("finish below begin", () => new New_CheckerRelationBinding(Header(1000, 868, 1132), 1, arena));
        Reject("entry below begin", () => arena.EntryAt(999));
        Reject("entry misaligned", () => arena.EntryAt(1001));
        Reject("entry at capacity", () => arena.EntryAt(1132));
        var directRoute = new New_BoundSlot7Route(owners, () => null);
        Reject("unmapped live owner", () => directRoute.ReadOwnerLink2fc(3));
        Reject("null owner dereference", () => directRoute.ReadOwnerLink2fc(0));

        // Every early gate runs before checking vector validity. The malformed header
        // is introduced after a valid binding exists, outside the stable normal domain.
        foreach (string gate in new[] { "owner", "link", "sender" })
        {
            byte[] h = Header(1000, 1132, 1132); var binding = new New_CheckerRelationBinding(h, 1, arena);
            BinaryPrimitives.WriteUInt64LittleEndian(h.AsSpan(0x158), 1001);
            if (gate == "owner") BinaryPrimitives.WriteUInt64LittleEndian(h.AsSpan(0x1a0), 0);
            owners[1].Link2fc = gate == "link" ? -1 : 9;
            int senderReads = 0;
            var route = new New_BoundSlot7Route(owners, () => { senderReads++; return null; });
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(senderReads == (gate == "sender" ? 1 : 0), "original early gate order: " + gate);
            Pass("original " + gate + " gate precedes post-binding vector guard");
        }
        owners[1].Link2fc = 9;
        {
            byte[] h = Header(1000, 1132, 1132); var binding = new New_CheckerRelationBinding(h, 1, arena);
            BinaryPrimitives.WriteUInt64LittleEndian(h.AsSpan(0x158), 1001);
            var route = new New_BoundSlot7Route(owners, () => (_, _) => 1);
            Reject("active caller rejects post-binding malformed finish", () => Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route));
        }

        // Real sender, no operation observer: each call sees already-committed current
        // bytes and still-stale future entries. Normal return codes never truncate/retry.
        foreach (int code in new[] { 0, 1, -1, 33 })
        {
            byte[] bytes = Enumerable.Range(0, 7).SelectMany(_ => Entry()).ToArray();
            var many = new New_RelationArena(0x10000, 2, bytes);
            byte[] allocation = Enumerable.Repeat((byte)0x6d, 480).ToArray();
            Header(many.BeginToken, many.CapacityEndToken, many.CapacityEndToken).CopyTo(allocation, 16);
            var binding = new New_CheckerRelationBinding(allocation.AsMemory(16, 448), 3, many);
            byte[] checkerBefore = binding.CheckerBytes.ToArray(); int sends = 0;
            int Send(int link, ReadOnlySpan<byte> packet)
            {
                for (int i = 0; i < 7; i++) require(Cache(many, i) == (i <= sends ? 2u : 0u), "in-place per-entry prefix visible to actual sender");
                require(link == 9 && packet.Length == 13 && packet[0] == 0x88 && BinaryPrimitives.ReadUInt32LittleEndian(packet[9..]) == 2,
                    "actual sender receives bound identity and 13B current raw cache");
                sends++; return code;
            }
            var route = new New_BoundSlot7Route(owners, () => Send);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(sends == 7, "no five-entry capacity gate or retry for sender normal return " + code);
            require(binding.CheckerBytes.Span.SequenceEqual(checkerBefore), "slot7 preserves every one of 448 checker bytes");
            require(allocation.AsSpan(0, 16).ToArray().All(x => x == 0x6d) && allocation.AsSpan(464, 16).ToArray().All(x => x == 0x6d),
                "slot7 leaves bytes outside borrowed 448B untouched");
            byte[] arenaBefore = many.Bytes.ToArray();
            Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(binding.CheckerBytes.Span);
            require(many.Bytes.Span.SequenceEqual(arenaBefore) && binding.ReadFinishToken() == many.CapacityEndToken,
                "raw partial reset retains arena and active prefix");
            Recovered_CheckerDataReset.Recovered_ResetDataState(binding.CheckerBytes.Span, 2);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(sends == 7 && binding.ReadFinishToken() == binding.ReadBeginToken() && binding.ReadCapacityEndToken() == many.CapacityEndToken &&
                many.Bytes.Span.SequenceEqual(arenaBefore), "raw full reset naturally empties view, retains all stale canonical bytes and allocation");
            require(allocation.AsSpan(0, 16).ToArray().All(x => x == 0x6d) && allocation.AsSpan(464, 16).ToArray().All(x => x == 0x6d),
                "real reset and subsequent slot7 leave outside448 guards unchanged");
            Pass("normal sender " + code + ": seven immediate sends, repeat, partial/full raw reset, outer guards");
        }

        // Explicit shared arena: checker B sees checker A's canonical write without
        // receiving a copy or a synthetic synchronization operation.
        {
            var shared = new New_RelationArena(2000, 4, Entry());
            var left = new New_CheckerRelationBinding(Header(2000, 2132, 2132), 10, shared);
            var right = new New_CheckerRelationBinding(Header(2000, 2132, 2132), 11, shared);
            int sends = 0; var route = new New_BoundSlot7Route(owners, () => (_, _) => ++sends);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(left, store, relation, route);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(right, store, relation, route);
            require(sends == 1 && Cache(shared, 0) == 2, "explicit arena-sharing is genuine canonical storage");
            Recovered_CheckerDataReset.Recovered_ResetDataState(left.CheckerBytes.Span, 1);
            require(right.ReadFinishToken() == 2132 && Cache(shared, 0) == 2, "reset owns checker extent and does not erase shared arena bytes");
            Pass("explicit shared arena, independent checker active extents");
        }
        {
            var empty = new New_RelationArena(0, 1, Array.Empty<byte>());
            var binding = new New_CheckerRelationBinding(Header(0, 0, 0), 1, empty);
            int sends = 0; var route = new New_BoundSlot7Route(owners, () => (_, _) => ++sends);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(sends == 0, "unallocated null begin/finish/capacity is a normal empty vector");
            Pass("null empty vector");
        }
        // NEW diagnostic temporal-read stress only. These deliberate callback writes
        // are outside the stable/serialized normal-equivalence contract, and do not
        // grant general support for source mutation, reentrancy or concurrent access.
        {
            var live = new New_RelationArena(3000, 1, Entry());
            byte[] h = Header(3000, 3132, 3132); var binding = new New_CheckerRelationBinding(h, 1, live);
            int reads = 0, oldSenderCalls = 0, actualLink = -1;
            int GateSender(int _, ReadOnlySpan<byte> __) { oldSenderCalls++; return 1; }
            int FinalSender(int link, ReadOnlySpan<byte> _) { actualLink = link; return -1; }
            var route = new New_BoundSlot7Route(owners, () =>
            {
                if (++reads == 1) return GateSender;
                BinaryPrimitives.WriteUInt64LittleEndian(h.AsSpan(0x1a0), 2);
                owners[2].Link2fc = 31;
                return FinalSender;
            });
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(reads == 2 && oldSenderCalls == 0 && actualLink == 31,
                "actual final sender is reread before live checker owner token and identity-mapped link");
            owners[2].Link2fc = 23;
            Pass("NEW temporal-read stress: sender then owner token then identity link");
        }
        {
            var live = new New_RelationArena(4000, 1, Entry().Concat(Entry()).ToArray());
            byte[] h = Header(4000, 4132, 4264); var binding = new New_CheckerRelationBinding(h, 1, live);
            int sends = 0;
            int Send(int _, ReadOnlySpan<byte> __)
            {
                if (++sends == 1) BinaryPrimitives.WriteUInt64LittleEndian(h.AsSpan(0x158), 4264);
                return 1;
            }
            var route = new New_BoundSlot7Route(owners, () => Send);
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
            require(sends == 2 && Cache(live, 1) == 2, "finish really rereads same header after first normal sender return");
            Pass("NEW temporal-read stress: finish reread after actual send");
        }
        {
            var live = new New_RelationArena(5000, 1, Entry().Concat(Entry()).ToArray());
            var binding = new New_CheckerRelationBinding(Header(5000, 5264, 5264), 1, live);
            var route = new New_BoundSlot7Route(owners, () => (_, _) => throw new ApplicationException("NEW managed sender fault"));
            bool threw = false;
            try { Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route); }
            catch (ApplicationException) { threw = true; }
            require(threw && Cache(live, 0) == 2 && Cache(live, 1) == 0, "managed fault propagates after current commit, no invented rollback/advance");
            Pass("NEW managed abnormal-exit prefix, no native fault equivalence claim");
        }
        return results;
    }
}
