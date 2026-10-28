using System.Buffers.Binary;

namespace GsAiStaticRecovery;

// Pure, isolated translations. NOT a production AI, native-state observation,
// network client, or replacement for unknown command/skill validation callees.
public static class RecoveredCommandLeaves
{
    // 5daa0c: signed byte comparison and signed remainder, including invalid
    // native states. Negative offsets are deliberately not sanitized here.
    public static int? AppendByteOffset(sbyte count, sbyte head, out sbyte newCount)
    {
        newCount = count;
        if (count > 4) return null;
        int index = (head + count) % 5;
        newCount = unchecked((sbyte)(count + 1));
        return index * 24;
    }

    // 5daa8e; nonpositive count yields null, not an empty manufactured slot.
    public static int? PeekByteOffset(sbyte count, sbyte head) => count > 0 ? head * 24 : null;

    // 5dab44 increments in BYTE first, then signed-remainders by five.
    public static sbyte AdvanceHead(sbyte head) => (sbyte)(unchecked((sbyte)(head + 1)) % 5);

    // 5af4fa..5af538. ID/level are truncated to their actual storage width.
    public static uint EncodeActualSkill(short id, sbyte level, byte opaque13c0) =>
        unchecked((uint)(ushort)id + ((uint)(byte)level << 16) + ((uint)opaque13c0 << 24));

    // 5c005b..5c0129 ONLY: the first matching, nonzero From/To pair wins.
    // Original .dynsym names establish SkillConvertFrom1..4 / To1..4;
    // this is runtime attribute conversion, NOT a Unity ID bridge.
    public static (int id, int level)? FirstAttributeConversion(
        int requestedId, ReadOnlySpan<uint> from, ReadOnlySpan<uint> to)
    {
        if (from.Length != 4 || to.Length != 4) throw new ArgumentException("Four native slots required");
        for (int i = 0; i < 4; ++i)
            if (from[i] != 0 && to[i] != 0 &&
                ((from[i] & 65535) == requestedId || (from[i] >> 16) == requestedId))
                return ((int)(to[i] >> 16), (int)(to[i] & 65535));
        return null;
    }

    // 6493ef..6494a0 payload writes after owner resolution. Returns transmitted
    // length, not delivery/success. Caller supplies scratch to preserve bytes
    // the original does NOT initialize. Byte 0x16 has no write in this FDE!
    public static int FillCommandPacketKnownBytes(Span<byte> scratch, uint uid, byte command,
        int p1, int p2, int p3, int p4, int p5)
    {
        bool extended = command is 3 or 25;
        int length = extended ? 31 : 23;
        if (scratch.Length < length) throw new ArgumentException("Native packet length");
        scratch[0] = 0x26;
        BinaryPrimitives.WriteInt32LittleEndian(scratch[1..], length - 1);
        BinaryPrimitives.WriteUInt32LittleEndian(scratch[5..], uid);
        scratch[9] = command;
        BinaryPrimitives.WriteInt32LittleEndian(scratch[10..], p1);
        BinaryPrimitives.WriteInt32LittleEndian(scratch[14..], p2);
        BinaryPrimitives.WriteInt32LittleEndian(scratch[18..], p3);
        if (extended)
        {
            BinaryPrimitives.WriteInt32LittleEndian(scratch[23..], p4);
            BinaryPrimitives.WriteInt32LittleEndian(scratch[27..], p5);
        }
        return length;
    }
}
