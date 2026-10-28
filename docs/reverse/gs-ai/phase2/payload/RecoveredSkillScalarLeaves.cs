using System.Buffers.Binary;

namespace GsAiStaticRecovery;

// Pure translations only. No native object lifetime, packets sent, engine,
// target validation, activation, hit or damage implementation is supplied.
public static class RecoveredSkillScalarLeaves
{
    // 6a4197..6a41dc: wrap each 32-bit multiply BEFORE arithmetic shift.
    // Trig input is the unknown native helper's result, not a guessed sine.
    public static int FormationAxis(int origin, int spacing, int index, int nativeTrig) =>
        unchecked(origin + ((spacing * index * nativeTrig) >> 10));

    // 6a514c..6a5169: delay1 stays1; negatives are not clamped here.
    public static int FinalizeDelay(int calculated) => calculated > 1 ? calculated - 1 : calculated;

    // 64aed7..64af5f fields only, AFTER native identity/state/recipient gates.
    // skillId is virtual10(0) on the object's referenced skill, not a remapping.
    public static void FillMisslePacketFields(Span<byte> packet, byte state, byte level,
        ushort skillId, int x, int y, int nativeWireObjectId, uint ownerUid)
    {
        if (packet.Length < 21) throw new ArgumentException("Native packet length");
        packet[0] = 0x2b;
        packet[1] = state;
        packet[2] = level;
        BinaryPrimitives.WriteUInt16LittleEndian(packet[3..], skillId);
        BinaryPrimitives.WriteInt32LittleEndian(packet[5..], x);
        BinaryPrimitives.WriteInt32LittleEndian(packet[9..], y);
        BinaryPrimitives.WriteInt32LittleEndian(packet[13..], nativeWireObjectId);
        BinaryPrimitives.WriteUInt32LittleEndian(packet[17..], ownerUid);
    }
}
