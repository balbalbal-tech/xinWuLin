using System.Buffers.Binary;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

internal static class CompositionProbe
{
    private sealed class ExternalNpc(uint id) { public readonly uint RawId = id; }
    public static JsonObject Run(Action<bool, string> require, JsonNode input)
    {
        // These three real recovered cores are composed, while the outer NPC resolver
        // and final route remain explicit boundaries. This is not ten-slot integration.
        byte[] allocation = Enumerable.Repeat((byte)0xda, 512).ToArray();
        Memory<byte> checker = allocation.AsMemory(32, 448);
        JsonNode spec = input["checkers"]![0]!;
        Convert.FromHexString(spec["checker_hex"]!.GetValue<string>()).CopyTo(checker.Span);
        var arena = new New_RelationArena(spec["begin_token"]!.GetValue<ulong>(), spec["generation"]!.GetValue<ulong>(),
            Convert.FromHexString(spec["arena_hex"]!.GetValue<string>()));
        byte[] pairs = checker.Span.Slice(0x1a8, 20).ToArray();
        byte[] before = checker.ToArray();
        var binding = new New_CheckerRelationBinding(checker, 2, arena);
        ulong ownerToken = input["owners"]![0]!["token"]!.GetValue<ulong>();
        int ownerLink = input["owners"]![0]!["link"]!.GetValue<int>();
        var owners = new Dictionary<ulong, Recovered_RelationOwner> { [ownerToken] = new(ownerLink) };
        var store = new Recovered_RecordStore(new[] { (new byte[] { 65, 0 }, 0), (new byte[] { 66, 0 }, 1) }, 2,
            new ulong?[] { 1, 2 }, new Dictionary<ulong, Recovered_RelationRecord> { [1] = new(1, 2), [2] = new(2, 3) });
        var relation = new Recovered_RelationState();
        var npc = new ExternalNpc(0x12345678); JsonArray order = [];
        JsonObject sendSnapshot = [], dispatchSnapshot = [];
        int directSends = 0;
        int Send88(int link, ReadOnlySpan<byte> packet)
        {
            require(BinaryPrimitives.ReadInt32LittleEndian(checker.Span[0xa0..]) == 7 && checker.Span[0x1bc] == 5,
                "real direct88 happens while drain is still executing slot7 with original pending");
            require(link == ownerLink && packet.Length == 13 && packet[0] == 0x88, "real slot7 packet boundary");
            require(BinaryPrimitives.ReadUInt32LittleEndian(arena.EntryAt(arena.BeginToken + (ulong)directSends * 132).Span[128..]) == 2,
                "actual direct88 sees canonical current cache already committed");
            order.Add("send88");
            sendSnapshot = new() { ["packet_hex"] = Convert.ToHexString(packet).ToLowerInvariant(), ["link"] = link,
                ["checker_hex"] = Convert.ToHexString(checker.Span).ToLowerInvariant(), ["arena_hex"] = Convert.ToHexString(arena.Bytes.Span).ToLowerInvariant() };
            directSends++; return -1;
        }
        var route = new New_BoundSlot7Route(owners, () => Send88);
        int ReadLink(ReadOnlySpan<byte> view) => route.ReadOwnerLink2fc(BinaryPrimitives.ReadUInt64LittleEndian(view[0x1a0..]));
        void Execute(int slot, ExternalNpc resolved, Span<byte> view)
        {
            require(slot == 7 && ReferenceEquals(resolved, npc) && view.Overlaps(checker.Span, out int offset) && offset == 0,
                "execute adapter receives exact same backing448 and resolved NPC");
            Recovered_BoundSlot7RelationCaller.CheckSlot7(binding, store, relation, route);
        }
        void Dispatch(ExternalNpc resolved, int count, CheckerDrainRoute chosenRoute, ReadOnlySpan<byte> active)
        {
            require(directSends == 1 && order.Count == 1, "all real direct88 sends precede real34 builder boundary");
            require(ReferenceEquals(resolved, npc) && count == 5 && chosenRoute == CheckerDrainRoute.Self &&
                BinaryPrimitives.ReadInt32LittleEndian(checker.Span[0xa0..]) == 8 && checker.Span[0x1bc] == 5,
                "drain advances 7 to8 before34, retains count until normal builder return");
            require(active.SequenceEqual(pairs), "34 source is original ordered pending bytes");
            var rawPairs = new Recovered_RawAttributePair[count];
            for (int i = 0; i < count; i++) rawPairs[i] = new(BinaryPrimitives.ReadUInt16LittleEndian(active[(4 * i)..]),
                BinaryPrimitives.ReadUInt16LittleEndian(active[(4 * i + 2)..]));
            byte[] encoded = Recovered_S2C34Encoder.Recovered_EncodePending(resolved.RawId, rawPairs);
            require(Convert.ToHexString(encoded).ToLowerInvariant() == "341c000000785634120700110022003300440055006600770088009900", "real34 encoder complete expected bytes");
            order.Add("dispatch34");
            dispatchSnapshot = new() { ["packet_hex"] = Convert.ToHexString(encoded).ToLowerInvariant(),
                ["checker_hex"] = Convert.ToHexString(checker.Span).ToLowerInvariant(), ["arena_hex"] = Convert.ToHexString(arena.Bytes.Span).ToLowerInvariant() };
        }
        var drain = new Recovered_CheckerDrain<ExternalNpc>(ReadLink, _ => npc, Execute, Dispatch,
            _ => throw new InvalidOperationException("unexpected excess count"));
        require(drain.Recovered_RunOnce(checker.Span) == CheckerTickOutcome.Completed, "real drain completes");
        BinaryPrimitives.WriteInt32LittleEndian(before.AsSpan(0xa0), 8); before[0x1bc] = 0;
        require(checker.Span.SequenceEqual(before), "whole checker diff is exactly slot7 to8/count5 to0; stale20 pending and padding preserved");
        require(allocation.AsSpan(0, 32).ToArray().All(x => x == 0xda) && allocation.AsSpan(480, 32).ToArray().All(x => x == 0xda),
            "three-core composition touches no bytes outside448");
        return new() { ["source_case_id"] = input["id"]!.GetValue<string>(), ["raw_npc_id"] = npc.RawId,
            ["route"] = "Self", ["order"] = order, ["send88"] = sendSnapshot, ["dispatch34"] = dispatchSnapshot,
            ["final_checker_hex"] = Convert.ToHexString(checker.Span).ToLowerInvariant(),
            ["final_arena_hex"] = Convert.ToHexString(arena.Bytes.Span).ToLowerInvariant(), ["outcome"] = "Completed" };
    }
}
