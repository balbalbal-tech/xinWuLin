using System.Buffers.Binary;
using Jianxia2.Server.GS.Slot7RelationCaller;

namespace Jianxia2.Server.GS.RelationVectorBinding;

/// <summary>0x53159a synchronous caller over one live 448B checker/header and a
/// persistent arena. Lookup/evaluation/hash/erase are the unchanged recovered core.
/// Normal domain: serialized stable storage, names, owner identity and route; no
/// concurrent/reentrant callbacks, native pointer dereference or deferred copyback.</summary>
public static class Recovered_BoundSlot7RelationCaller
{
    public static void CheckSlot7(New_CheckerRelationBinding checker, Recovered_RecordStore store,
        Recovered_RelationState relation, IExternal_BoundSlot7Route route, INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(checker); ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(relation); ArgumentNullException.ThrowIfNull(route);
        ulong owner = checker.ReadOwnerToken1a0(); observer?.Observe("read_owner_gate", owner != 0);
        if (owner == 0) { observer?.Observe("return_owner_null"); return; }
        int link = route.ReadOwnerLink2fc(owner); observer?.Observe("read_link_gate", link);
        if (link < 0) { observer?.Observe("return_negative_link"); return; }
        Recovered_Slot7Sender? sender = route.ReadSender130b20(); observer?.Observe("read_sender_gate", sender is not null);
        if (sender is null) { observer?.Observe("return_sender_null"); return; }

        ulong iterator = checker.ReadBeginToken(); observer?.Observe("read_vector_begin", iterator);
        int index = 0;
        while (true)
        {
            ulong finish = checker.ReadFinishToken(); observer?.Observe("read_vector_end", finish);
            if (iterator == finish) break;
            Memory<byte> entry = checker.EntryAt(iterator);
            uint cached = ReadCache(entry); observer?.Observe("read_cache_gate", index, cached);
            if (unchecked((int)cached) >= 0)
            {
                // The old algorithms read the canonical name bytes directly; no
                // temporary RelationEntry objects, name-list rebuilding or value stub.
                ReadOnlySpan<byte> leftName = entry.Span[..64];
                ReadOnlySpan<byte> rightName = entry.Span.Slice(64, 64);
                ulong? left = Recovered_Slot7RelationCaller.ResolveRecordByName(store, leftName, observer);
                ulong? right = Recovered_Slot7RelationCaller.ResolveRecordByName(store, rightName, observer);
                uint value = left is not null && right is not null
                    ? Recovered_Slot7RelationCaller.EvaluateRelation(store, relation, left, right, observer) : 0;
                if (value == 0) { value = 1; observer?.Observe("normalize_to_one"); }
                cached = ReadCache(entry); observer?.Observe("read_cache_compare", index, cached);
                if (cached != value)
                {
                    BinaryPrimitives.WriteUInt32LittleEndian(entry.Span.Slice(128, 4), value);
                    observer?.Observe("write_cache", index, value);
                    // Preserve packet construction interleaving and immediate send.
                    byte[] packet = new byte[Recovered_Slot7RelationCaller.PacketLength];
                    packet[0] = 0x88; observer?.Observe("write_opcode", 136);
                    uint leftHash = Recovered_Slot7RelationCaller.HashNameBytes(entry.Span[..64]);
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(1, 4), leftHash);
                    observer?.Observe("hash_left", index, leftHash);
                    uint rightHash = Recovered_Slot7RelationCaller.HashNameBytes(entry.Span.Slice(64, 64));
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(5, 4), rightHash);
                    observer?.Observe("hash_right", index, rightHash);
                    uint current = ReadCache(entry);
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(9, 4), current);
                    observer?.Observe("read_cache_packet", index, current);
                    sender = route.ReadSender130b20(); observer?.Observe("read_sender_send", sender is not null);
                    owner = checker.ReadOwnerToken1a0(); observer?.Observe("read_owner_send", owner != 0);
                    link = route.ReadOwnerLink2fc(owner); observer?.Observe("read_link_send", link);
                    observer?.Observe("send13", index, link, Convert.ToHexString(packet).ToLowerInvariant());
                    int returnCode = sender!(link, packet);
                    observer?.Observe("sender_normal_return", returnCode);
                }
            }
            iterator = checker.Advance132(iterator); index++;
            observer?.Observe("advance_entry", index);
        }
        observer?.Observe("return_slot");
    }

    private static uint ReadCache(Memory<byte> entry)
        => BinaryPrimitives.ReadUInt32LittleEndian(entry.Span.Slice(128, 4));
}
